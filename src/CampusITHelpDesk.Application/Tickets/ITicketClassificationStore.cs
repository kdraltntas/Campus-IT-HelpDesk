using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public interface ITicketClassificationStore
{
    Task<Ticket?> LoadAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<UserAccount?> LoadAccountAsync(Guid accountId, CancellationToken cancellationToken = default);

    Task<TicketClassificationOutcome> SaveAuthorizedAsync(
        Ticket ticket, IReadOnlyList<TicketHistoryEntry> history,
        AuthorizationActor actor, TicketOperation operation,
        CancellationToken cancellationToken = default);

    Task<bool> SaveAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        CancellationToken cancellationToken = default);
}
