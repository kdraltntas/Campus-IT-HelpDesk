using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public enum TicketLifecycleOutcome
{
    Success,
    Forbidden,
    NotFound,
    InvalidInput,
    InvalidStatus,
    Conflict,
    PersistenceFailure,
    InvalidReopeningPeriod,
    IneligibleAssignee
}

public interface ITicketLifecycleStore
{
    Task<Ticket?> LoadAsync(
        Guid ticketId, CancellationToken cancellationToken = default);

    Task<UserAccount?> LoadAccountAsync(
        Guid accountId, CancellationToken cancellationToken = default);

    Task<TicketLifecycleOutcome> SaveStartWorkAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default);

    Task<TicketLifecycleOutcome> SaveResolutionAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default);

    Task<TicketLifecycleOutcome> SaveClosureAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, CancellationToken cancellationToken = default);

    Task<TicketLifecycleOutcome> SaveReopeningAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId, DateTimeOffset reopenedAt, CancellationToken cancellationToken = default);
}
