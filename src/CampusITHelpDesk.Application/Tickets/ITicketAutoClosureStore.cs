using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record AutoClosureCandidate(Guid TicketId, Guid Version, DateTimeOffset? LatestResolvedAtUtc);

public enum AutoClosureOutcome
{
    Closed,
    Conflict,
    Ineligible,
    PersistenceFailure
}

public interface ITicketAutoClosureStore
{
    Task<IReadOnlyList<AutoClosureCandidate>> ListResolvedAsync(CancellationToken cancellationToken = default);

    Task<AutoClosureOutcome> TryCloseAsync(AutoClosureCandidate candidate, CancellationToken cancellationToken = default);
}
