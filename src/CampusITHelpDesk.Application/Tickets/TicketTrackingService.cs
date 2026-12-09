using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed class TicketTrackingService(
    ITicketReadStore store,
    TimeProvider timeProvider)
{
    public async Task<IReadOnlyList<TicketListItem>> ListAsync(
        AuthorizationActor? actor,
        CancellationToken cancellationToken = default)
    {
        if (actor is null ||
            !TicketAuthorization.IsOperationalActor(actor))
        {
            return [];
        }

        var tickets = await store.ListAsync(
            actor, cancellationToken);

        var now = timeProvider.GetUtcNow();

        return tickets
            .Where(ticket => TicketAuthorization.IsAllowed(
                actor,
                TicketOperation.ViewTicket,
                AccessContext(ticket)))
            .Select(ticket => WithResponseOutcome(ticket, now))
            .OrderByDescending(ticket => ticket.CreatedAtUtc)
            .ThenBy(ticket => ticket.Id)
            .ToArray();
    }

    public async Task<TicketDetails?> GetAsync(
        AuthorizationActor? actor,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (actor is null ||
            !TicketAuthorization.IsOperationalActor(actor) ||
            ticketId == Guid.Empty)
        {
            return null;
        }

        var details = await store.GetAsync(
            actor, ticketId, cancellationToken);

        if (details is null || details.Ticket.Id != ticketId)
        {
            return null;
        }

        var context = AccessContext(details.Ticket);

        if (!TicketAuthorization.IsAllowed(
                actor, TicketOperation.ViewTicket, context) ||
            !TicketAuthorization.IsAllowed(
                actor, TicketOperation.ViewHistory, context))
        {
            return null;
        }

        return details with
        {
            Ticket = WithResponseOutcome(
                details.Ticket,
                timeProvider.GetUtcNow())
        };
    }

    private static TicketAccessContext AccessContext(
        TicketListItem ticket) =>
        new(ticket.RequesterId, ticket.TechnicianId);

    private static TicketListItem WithResponseOutcome(
        TicketListItem ticket,
        DateTimeOffset now) =>
        ticket with
        {
            ResponseOutcome = TicketResponseEvaluator.Evaluate(
                ticket.ResponseDeadlineUtc,
                ticket.InitialResponseAtUtc,
                now)
        };
}
