using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Performance;

internal sealed record Participant(string Name, string Role, Guid[] Tickets);

internal static class ReferenceData
{
    internal static HelpDeskDbContext Open(string path) =>
        new(new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite($"Data Source={path};Pooling=False").Options);

    internal static Participant[] Seed(string path, string password)
    {
        using var db = Open(path);
        db.Database.Migrate();
        var hasher = new PasswordHasher<UserAccount>();
        UserAccount Account(string role, int index)
        {
            var name = $"synthetic-{role}-{index}";
            var account = new UserAccount
            {
                Id = Guid.NewGuid(), UserName = name, DisplayName = name,
                NormalizedUserName = UserAccount.NormalizeUserName(name),
                Role = role, IsActive = name != "synthetic-Requester-39", PasswordHash = ""
            };
            account.PasswordHash = hasher.HashPassword(account, password);
            db.UserAccounts.Add(account);
            return account;
        }

        var owners = Enumerable.Range(0, 40).Select(i => Account(OperationalRoles.Requester, i)).ToArray();
        var techs = Enumerable.Range(0, 8).Select(i => Account(OperationalRoles.Technician, i)).ToArray();
        var admins = Enumerable.Range(0, 2).Select(i => Account(OperationalRoles.Coordinator, i)).ToArray();
        var now = DateTimeOffset.UtcNow;
        var tickets = new List<Ticket>();
        var history = new List<TicketHistoryEntry>();
        for (int i = 0; i < 1000; i++)
        {
            // 150 Open, 500 Assigned, 100 In Progress, 150 Resolved, 100 Closed.
            var owner = owners[i % 39];
            var tech = techs[i is >= 150 and < 590 ? i % 4 : i % 8];
            var actor = admins[i % 2].Id;
            var created = now.AddHours(i is >= 825 and < 900 ? -120 : -40).AddMinutes(-i);
            var ticket = Ticket.Create(new($"Synthetic request {i}", "Network connection needs technical support.",
                $"Lab {i % 20}", (TicketCategory)(1 + i % 6), (TicketImpact)(1 + i % 3)), owner.Id, created);
            tickets.Add(ticket);
            history.Add(TicketHistoryEntry.ForCreation(ticket));
            // Exactly 675 priority changes, each with a corresponding deadline change.
            if (i % 40 < 27)
            {
                var priority = (i % 3) switch { 0 => TicketPriority.Low, 1 => TicketPriority.High, _ => TicketPriority.Critical };
                history.AddRange(ticket.ChangeClassification(ticket.Category, priority, actor, created.AddMinutes(1)));
            }
            if (i >= 150)
                history.AddRange(ticket.AssignTechnician(tech, actor, created.AddMinutes(2)));
            if (i >= 650)
                history.AddRange(ticket.StartWork(tech, created.AddMinutes(i % 2 == 0 ? 5 : 1500)));
            if (i >= 750)
                history.AddRange(ticket.Resolve(tech, "Verified network connection after repair.", created.AddHours(26)));
            if (i >= 900)
                history.AddRange(ticket.Close(owner, created.AddHours(27)));
        }

        db.Tickets.AddRange(tickets);
        db.TicketHistoryEntries.AddRange(history);
        db.SaveChanges();
        if (db.Tickets.Count() != 1000 || db.UserAccounts.Count() != 50 || db.TicketHistoryEntries.Count() != 5000)
            throw new InvalidDataException("Unexpected seed counts.");

        // Four independent coordinator sessions across the two reference accounts.
        return owners.Take(12).Select(a => new Participant(a.UserName, a.Role,
                tickets.Where(t => t.RequesterId == a.Id).Select(t => t.Id).ToArray()))
            .Concat(techs.Take(4).Select(a => new Participant(a.UserName, a.Role,
                tickets.Where(t => t.TechnicianId == a.Id && t.Status == TicketStatus.Assigned)
                    .Select(t => t.Id).ToArray())))
            .Concat(admins.Concat(admins).Select(a => new Participant(a.UserName, a.Role, [])))
            .ToArray();
    }
}
