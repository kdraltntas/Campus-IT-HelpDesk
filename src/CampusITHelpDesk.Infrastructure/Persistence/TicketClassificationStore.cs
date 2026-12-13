using System.Data;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using Microsoft.Data.Sqlite;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class TicketClassificationStore(
    HelpDeskDbContext database) : ITicketClassificationStore
{
    public Task<Ticket?> LoadAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default) =>
        database.Tickets.SingleOrDefaultAsync(
            ticket => ticket.Id == ticketId,
            cancellationToken);

    public Task<UserAccount?> LoadAccountAsync(Guid accountId, CancellationToken cancellationToken = default) =>
        database.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == accountId, cancellationToken);

    public async Task<TicketClassificationOutcome> SaveAuthorizedAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        AuthorizationActor actor, TicketOperation operation,
        CancellationToken cancellationToken = default)
    {
        var committed = false;
        try
        {
            await using var transaction = await database.Database.BeginTransactionAsync(
                IsolationLevel.Serializable, cancellationToken);
            var tracked = database.Entry(ticket);
            var originalVersion = tracked.Property(x => x.Version).OriginalValue;
            var originalStatus = tracked.Property(x => x.Status).OriginalValue;
            var originalAssignee = tracked.Property(x => x.TechnicianId).OriginalValue;
            var originalOwner = tracked.Property(x => x.RequesterId).OriginalValue;
            var originalPriority = tracked.Property(x => x.Priority).OriginalValue;
            var originalCategory = tracked.Property(x => x.Category).OriginalValue;
            var persisted = await database.Tickets.AsNoTracking().SingleOrDefaultAsync(
                x => x.Id == ticket.Id, cancellationToken);
            if (persisted is null || persisted.Version != originalVersion ||
                persisted.Status != originalStatus || persisted.TechnicianId != originalAssignee ||
                persisted.RequesterId != originalOwner || persisted.Priority != originalPriority ||
                persisted.Category != originalCategory ||
                persisted.ResponseDeadlineUtc != tracked.Property(x => x.ResponseDeadlineUtc).OriginalValue ||
                persisted.InitialResponseAtUtc != tracked.Property(x => x.InitialResponseAtUtc).OriginalValue)
                return TicketClassificationOutcome.Conflict;

            var context = new TicketAccessContext(originalOwner, originalAssignee);
            if (operation is not (TicketOperation.ModifyPriority or TicketOperation.EscalatePriority) ||
                !TicketAuthorization.IsAllowed(actor, operation, context))
                return TicketClassificationOutcome.Forbidden;
            var role = operation == TicketOperation.EscalatePriority
                ? OperationalRoles.Technician : OperationalRoles.Coordinator;
            if (!await database.UserAccounts.AnyAsync(x => x.Id == actor.AccountId &&
                x.IsActive && x.Role == role, cancellationToken))
                return TicketClassificationOutcome.Forbidden;
            if (!Ticket.CanChangeClassification(originalStatus) || ticket.Status != originalStatus ||
                ticket.TechnicianId != originalAssignee || ticket.RequesterId != originalOwner ||
                ticket.InitialResponseAtUtc != persisted.InitialResponseAtUtc)
                return TicketClassificationOutcome.InvalidStatus;
            if (operation == TicketOperation.EscalatePriority &&
                (originalStatus is not (TicketStatus.Assigned or TicketStatus.InProgress) ||
                 ticket.Category != originalCategory || (int)ticket.Priority <= (int)originalPriority))
                return TicketClassificationOutcome.InvalidInput;
            if (history.Count == 0)
            {
                if (ticket.Version != originalVersion || ticket.Priority != originalPriority ||
                    ticket.Category != originalCategory || ticket.ResponseDeadlineUtc != persisted.ResponseDeadlineUtc)
                    return TicketClassificationOutcome.InvalidInput;
            }
            else
            {
                if (ticket.Version == originalVersion || history.Any(x => x.ActorId != actor.AccountId || x.TicketId != ticket.Id))
                    return TicketClassificationOutcome.InvalidInput;
                if (!await SaveAsync(ticket, history, cancellationToken)) return TicketClassificationOutcome.Conflict;
            }
            await transaction.CommitAsync(cancellationToken);
            committed = true;
            return TicketClassificationOutcome.Success;
        }
        catch (DbUpdateConcurrencyException) { return TicketClassificationOutcome.Conflict; }
        catch (DbUpdateException) { return TicketClassificationOutcome.PersistenceFailure; }
        catch (SqliteException) { return TicketClassificationOutcome.PersistenceFailure; }
        finally
        {
            if (!committed)
            {
                database.Entry(ticket).State = EntityState.Detached;
                foreach (var entry in history) database.Entry(entry).State = EntityState.Detached;
            }
        }
    }

    public async Task<bool> SaveAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(history);

        database.TicketHistoryEntries.AddRange(history);

        try
        {
            // The tracked ticket update and history inserts
            // are persisted within one relational transaction.
            await database.SaveChangesAsync(cancellationToken);
            return true;
        }
        catch (DbUpdateConcurrencyException)
        {
            database.Entry(ticket).State = EntityState.Detached;

            foreach (var entry in history)
            {
                database.Entry(entry).State = EntityState.Detached;
            }

            return false;
        }
    }
}
