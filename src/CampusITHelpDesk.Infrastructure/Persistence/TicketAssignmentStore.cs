using System.Data;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class TicketAssignmentStore(
    HelpDeskDbContext database) : ITicketAssignmentStore
{
    public Task<Ticket?> LoadAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default) =>
        database.Tickets.SingleOrDefaultAsync(
            ticket => ticket.Id == ticketId,
            cancellationToken);

    public Task<UserAccount?> LoadTechnicianAsync(
        Guid technicianId,
        CancellationToken cancellationToken = default) =>
        database.UserAccounts
            .AsNoTracking()
            .SingleOrDefaultAsync(
                account => account.Id == technicianId,
                cancellationToken);

    public async Task<IReadOnlyList<EligibleTechnician>> ListEligibleAsync(
        CancellationToken cancellationToken = default) =>
        await database.UserAccounts
            .AsNoTracking()
            .Where(account =>
                account.Id != Guid.Empty &&
                account.IsActive &&
                account.Role == OperationalRoles.Technician)
            .OrderBy(account => account.DisplayName)
            .ThenBy(account => account.UserName)
            .Select(account => new EligibleTechnician(
                account.Id,
                account.DisplayName,
                account.UserName))
            .ToListAsync(cancellationToken);

    public async Task<TicketAssignmentOutcome> SaveAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(history);

        var committed = false;

        try
        {
            await using var transaction =
                await database.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable,
                    cancellationToken);

            // Revalidate persisted account eligibility inside the
            // same transaction that commits the assignment.
            var coordinatorEligible = await database.UserAccounts
                .AnyAsync(account =>
                    account.Id == actorId &&
                    account.IsActive &&
                    account.Role == OperationalRoles.Coordinator,
                    cancellationToken);

            if (!coordinatorEligible)
            {
                return TicketAssignmentOutcome.Forbidden;
            }

            var technicianEligible = await database.UserAccounts
                .AnyAsync(account =>
                    account.Id == ticket.TechnicianId &&
                    account.Id != Guid.Empty &&
                    account.IsActive &&
                    account.Role == OperationalRoles.Technician,
                    cancellationToken);

            if (!technicianEligible)
            {
                return TicketAssignmentOutcome.IneligibleTechnician;
            }

            database.TicketHistoryEntries.AddRange(history);

            // EF Core checks the tracked original Version value.
            // Ticket changes and all history inserts are atomic.
            await database.SaveChangesAsync(cancellationToken);

            await transaction.CommitAsync(cancellationToken);

            committed = true;

            return TicketAssignmentOutcome.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return TicketAssignmentOutcome.Conflict;
        }
        catch (DbUpdateException)
        {
            return TicketAssignmentOutcome.PersistenceFailure;
        }
        catch (SqliteException)
        {
            return TicketAssignmentOutcome.PersistenceFailure;
        }
        finally
        {
            if (!committed)
            {
                // Do not retain rejected changes for a later save.
                database.Entry(ticket).State = EntityState.Detached;

                foreach (var entry in history)
                {
                    database.Entry(entry).State =
                        EntityState.Detached;
                }
            }
        }
    }
}
