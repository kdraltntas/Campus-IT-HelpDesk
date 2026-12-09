using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class TicketReadStore(
    HelpDeskDbContext database) : ITicketReadStore
{
    private IQueryable<Ticket> ScopedTickets(
        AuthorizationActor actor)
    {
        var tickets = database.Tickets.AsNoTracking();

        if (!TicketAuthorization.IsOperationalActor(actor))
        {
            return tickets.Where(ticket => false);
        }

        return actor.Role switch
        {
            OperationalRoles.Requester =>
                tickets.Where(ticket =>
                    ticket.RequesterId == actor.AccountId),

            OperationalRoles.Technician =>
                tickets.Where(ticket =>
                    ticket.TechnicianId == actor.AccountId),

            OperationalRoles.Coordinator => tickets,

            _ => tickets.Where(ticket => false)
        };
    }

    public async Task<IReadOnlyList<TicketListItem>> ListAsync(
        AuthorizationActor actor,
        CancellationToken cancellationToken = default)
    {
        return await ScopedTickets(actor)
            .Select(ticket => new TicketListItem(
                ticket.Id,
                ticket.Title,
                ticket.Category,
                ticket.Status,
                ticket.Priority,
                ticket.RequesterId,
                ticket.TechnicianId,
                database.UserAccounts
                    .Where(account =>
                        account.Id == ticket.TechnicianId)
                    .Select(account => account.DisplayName)
                    .FirstOrDefault(),
                ticket.CreatedAtUtc,
                ticket.ResponseDeadlineUtc,
                ticket.InitialResponseAtUtc))
            .ToListAsync(cancellationToken);
    }

    public async Task<TicketDetails?> GetAsync(
        AuthorizationActor actor,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        // The resource scope and its history are read together
        // in one SQL statement.
        var rows = await (
            from ticket in ScopedTickets(actor)
                .Where(ticket => ticket.Id == ticketId)
            join entry in database.TicketHistoryEntries.AsNoTracking()
                on ticket.Id equals entry.TicketId into entries
            from entry in entries.DefaultIfEmpty()
            select new
            {
                Ticket = ticket,
                TechnicianName = database.UserAccounts
                    .Where(account =>
                        account.Id == ticket.TechnicianId)
                    .Select(account => account.DisplayName)
                    .FirstOrDefault(),
                History = entry
            })
            .ToListAsync(cancellationToken);

        if (rows.Count == 0)
        {
            return null;
        }

        var first = rows[0];
        var selectedTicket = first.Ticket;

        var summary = new TicketListItem(
            selectedTicket.Id,
            selectedTicket.Title,
            selectedTicket.Category,
            selectedTicket.Status,
            selectedTicket.Priority,
            selectedTicket.RequesterId,
            selectedTicket.TechnicianId,
            first.TechnicianName,
            selectedTicket.CreatedAtUtc,
            selectedTicket.ResponseDeadlineUtc,
            selectedTicket.InitialResponseAtUtc);

        var history = rows
            .Where(row => row.History is not null)
            .Select(row => row.History!)
            .OrderBy(entry => entry.TimestampUtc)
            .ThenBy(entry => entry.Id)
            .Select(entry => new TicketHistoryItem(
                entry.Id,
                entry.ActorId,
                entry.OperationType,
                entry.TimestampUtc,
                entry.PreviousValue,
                entry.NewValue))
            .ToArray();

        return new TicketDetails(
            summary,
            selectedTicket.Description,
            selectedTicket.Location,
            selectedTicket.Impact,
            selectedTicket.ResolutionNote,
            selectedTicket.LatestResolvedAtUtc,
            selectedTicket.ClosedAtUtc,
            history);
    }
}
