using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class TicketCreationStore(
    HelpDeskDbContext database) : ITicketCreationStore
{
    public async Task SaveCreatedAsync(
        Ticket ticket,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        database.Tickets.Add(ticket);

        database.TicketHistoryEntries.Add(
            TicketHistoryEntry.ForCreation(ticket));

        // The relational provider persists both inserts atomically.
        await database.SaveChangesAsync(cancellationToken);
    }
}
