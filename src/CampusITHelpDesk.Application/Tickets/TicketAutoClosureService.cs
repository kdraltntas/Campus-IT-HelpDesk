using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record AutoClosureBatchResult(int Closed, int Conflicts, int Ineligible, int Failures);

// Internal scheduled operation. No request actor, HTTP command or user-facing authority.
public sealed class TicketAutoClosureService(ITicketAutoClosureStore store, TimeProvider clock)
{
    public async Task<AutoClosureBatchResult> RunOnceAsync(CancellationToken cancellationToken = default)
    {
        var candidates = await store.ListResolvedAsync(cancellationToken);
        var closed = 0;
        var conflicts = 0;
        var ineligible = 0;
        var failures = 0;

        foreach (var candidate in candidates)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!Ticket.CanAutoClose(TicketStatus.Resolved, candidate.LatestResolvedAtUtc, clock.GetUtcNow()))
            {
                ineligible++;
                continue;
            }

            switch (await store.TryCloseAsync(candidate, cancellationToken))
            {
                case AutoClosureOutcome.Closed: closed++; break;
                case AutoClosureOutcome.Conflict: conflicts++; break;
                case AutoClosureOutcome.Ineligible: ineligible++; break;
                case AutoClosureOutcome.PersistenceFailure: failures++; break;
                default: throw new InvalidOperationException("Unsupported automatic closure outcome.");
            }
        }

        return new AutoClosureBatchResult(closed, conflicts, ineligible, failures);
    }
}
