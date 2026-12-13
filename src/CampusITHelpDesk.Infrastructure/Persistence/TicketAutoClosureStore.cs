using System.Data;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

// Dedicated scoped store for the internal scheduler. The clock is sampled again inside the write transaction.
public sealed class TicketAutoClosureStore(HelpDeskDbContext database, TimeProvider clock) : ITicketAutoClosureStore
{
    public async Task<IReadOnlyList<AutoClosureCandidate>> ListResolvedAsync(CancellationToken cancellationToken = default) =>
        await database.Tickets.AsNoTracking().Where(x => x.Status == TicketStatus.Resolved)
            .OrderBy(x => x.Id)
            .Select(x => new AutoClosureCandidate(x.Id, x.Version, x.LatestResolvedAtUtc))
            .ToListAsync(cancellationToken);

    public async Task<AutoClosureOutcome> TryCloseAsync(AutoClosureCandidate candidate, CancellationToken cancellationToken = default)
    {
        Ticket? ticket = null;
        IReadOnlyList<TicketHistoryEntry> history = Array.Empty<TicketHistoryEntry>();
        try
        {
            await using var transaction = await database.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken);
            ticket = await database.Tickets.SingleOrDefaultAsync(x => x.Id == candidate.TicketId, cancellationToken);
            if (ticket is null || ticket.Version != candidate.Version || ticket.Status != TicketStatus.Resolved ||
                ticket.LatestResolvedAtUtc != candidate.LatestResolvedAtUtc)
                return AutoClosureOutcome.Conflict;

            var now = clock.GetUtcNow();
            if (!Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now))
                return AutoClosureOutcome.Ineligible;

            history = ticket.AutoClose(now);
            database.TicketHistoryEntries.AddRange(history);
            await database.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);
            return AutoClosureOutcome.Closed;
        }
        catch (DbUpdateConcurrencyException) { return AutoClosureOutcome.Conflict; }
        catch (DbUpdateException) { return AutoClosureOutcome.PersistenceFailure; }
        catch (SqliteException) { return AutoClosureOutcome.PersistenceFailure; }
        finally
        {
            // Each attempt has a fresh persisted read; failed or committed tracked entities cannot leak into the next attempt.
            if (ticket is not null) database.Entry(ticket).State = EntityState.Detached;
            foreach (var entry in history) database.Entry(entry).State = EntityState.Detached;
        }
    }
}
