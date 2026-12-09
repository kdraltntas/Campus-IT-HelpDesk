using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public interface ITicketClassificationStore
{
    Task<Ticket?> LoadAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<bool> SaveAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        CancellationToken cancellationToken = default);
}
