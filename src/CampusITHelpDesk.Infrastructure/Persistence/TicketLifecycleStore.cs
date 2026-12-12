using System.Data;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class TicketLifecycleStore(HelpDeskDbContext database)
    : ITicketLifecycleStore
{
    public Task<Ticket?> LoadAsync(
        Guid ticketId, CancellationToken cancellationToken = default) =>
        database.Tickets.SingleOrDefaultAsync(x => x.Id == ticketId, cancellationToken);

    public Task<UserAccount?> LoadAccountAsync(
        Guid accountId, CancellationToken cancellationToken = default) =>
        database.UserAccounts.AsNoTracking()
            .SingleOrDefaultAsync(x => x.Id == accountId, cancellationToken);

    public Task<TicketLifecycleOutcome> SaveStartWorkAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default) =>
        SaveTransitionAsync(ticket, history, actorId,
            TicketOperation.StartWork, cancellationToken);

    public Task<TicketLifecycleOutcome> SaveResolutionAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default) =>
        SaveTransitionAsync(ticket, history, actorId,
            TicketOperation.ResolveTicket, cancellationToken);

    public Task<TicketLifecycleOutcome> SaveClosureAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default) =>
        SaveTransitionAsync(ticket, history, actorId,
            TicketOperation.CloseTicket, cancellationToken);

    public Task<TicketLifecycleOutcome> SaveReopeningAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, DateTimeOffset reopenedAt, CancellationToken cancellationToken = default) =>
        SaveTransitionAsync(ticket, history, actorId,
            TicketOperation.ReopenTicket, cancellationToken, reopenedAt);

    private async Task<TicketLifecycleOutcome> SaveTransitionAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, TicketOperation operation, CancellationToken cancellationToken,
        DateTimeOffset? reopenedAt = null)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        ArgumentNullException.ThrowIfNull(history);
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

            // Confirm the exact persisted revision, owner and assignment before writing.
            var currentRevision = await database.Tickets.AsNoTracking().AnyAsync(x =>
                x.Id == ticket.Id && x.Version == originalVersion &&
                x.Status == originalStatus && x.TechnicianId == originalAssignee &&
                x.RequesterId == originalOwner,
                cancellationToken);

            if (!currentRevision)
            {
                return TicketLifecycleOutcome.Conflict;
            }

            var targetStatus = operation switch
            {
                TicketOperation.StartWork or TicketOperation.ReopenTicket => TicketStatus.InProgress,
                TicketOperation.ResolveTicket => TicketStatus.Resolved,
                TicketOperation.CloseTicket => TicketStatus.Closed,
                _ => throw new InvalidOperationException("Unsupported lifecycle operation.")
            };
            var allowed = operation switch
            {
                TicketOperation.StartWork => Ticket.CanStartWork(originalStatus, originalAssignee, actorId),
                TicketOperation.ResolveTicket => Ticket.CanResolve(originalStatus, originalAssignee, actorId),
                TicketOperation.CloseTicket => Ticket.CanClose(originalStatus, originalOwner, actorId),
                TicketOperation.ReopenTicket => Ticket.CanReopen(originalStatus, originalOwner, actorId),
                _ => false
            };

            if (!allowed || ticket.Status != targetStatus ||
                ticket.TechnicianId != originalAssignee ||
                ticket.RequesterId != originalOwner ||
                ticket.Version == originalVersion)
            {
                return TicketLifecycleOutcome.InvalidStatus;
            }

            // Account eligibility can change without changing the ticket version.
            var requiredRole = operation is TicketOperation.CloseTicket or TicketOperation.ReopenTicket
                ? OperationalRoles.Requester : OperationalRoles.Technician;
            var eligible = await database.UserAccounts.AnyAsync(x =>
                x.Id == actorId && x.IsActive && x.Role == requiredRole,
                cancellationToken);

            if (!eligible)
            {
                return TicketLifecycleOutcome.Forbidden;
            }

            if (operation == TicketOperation.ReopenTicket)
            {
                // Compare the original resolution timestamp with the persisted value in memory;
                // SQLite does not need to translate DateTimeOffset arithmetic.
                var originalResolution = tracked.Property(x => x.LatestResolvedAtUtc).OriginalValue;
                var persistedResolution = await database.Tickets.AsNoTracking()
                    .Where(x => x.Id == ticket.Id).Select(x => x.LatestResolvedAtUtc)
                    .SingleAsync(cancellationToken);
                if (persistedResolution != originalResolution || ticket.LatestResolvedAtUtc != originalResolution)
                    return TicketLifecycleOutcome.Conflict;
                if (reopenedAt is null || !Ticket.IsReopeningPeriodValid(persistedResolution, reopenedAt.Value))
                    return TicketLifecycleOutcome.InvalidReopeningPeriod;
                var assignee = originalAssignee is Guid id && id != Guid.Empty
                    ? await database.UserAccounts.AsNoTracking().SingleOrDefaultAsync(x => x.Id == id, cancellationToken)
                    : null;
                if (!Ticket.IsCurrentAssigneeEligible(originalAssignee, assignee))
                    return TicketLifecycleOutcome.IneligibleAssignee;
            }

            database.TicketHistoryEntries.AddRange(history);
            await database.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            committed = true;
            return TicketLifecycleOutcome.Success;
        }
        catch (DbUpdateConcurrencyException)
        {
            return TicketLifecycleOutcome.Conflict;
        }
        catch (DbUpdateException)
        {
            return TicketLifecycleOutcome.PersistenceFailure;
        }
        catch (SqliteException)
        {
            return TicketLifecycleOutcome.PersistenceFailure;
        }
        finally
        {
            if (!committed)
            {
                database.Entry(ticket).State = EntityState.Detached;
                foreach (var entry in history)
                {
                    database.Entry(entry).State = EntityState.Detached;
                }
            }
        }
    }
}
