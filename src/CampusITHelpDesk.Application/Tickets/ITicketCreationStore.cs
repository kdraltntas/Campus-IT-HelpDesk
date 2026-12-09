using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public interface ITicketCreationStore
{
    Task SaveCreatedAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default);
}
