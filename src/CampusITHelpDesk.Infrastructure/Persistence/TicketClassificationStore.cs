using CampusITHelpDesk.Application.Tickets;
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
