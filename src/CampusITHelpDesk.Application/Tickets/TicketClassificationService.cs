using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public enum TicketClassificationOutcome
{
    Success,
    Forbidden,
    NotFound,
    InvalidInput,
    InvalidStatus,
    Conflict
}

public sealed record TicketClassificationDetails(
    Guid Id,
    string Title,
    TicketCategory Category,
    TicketPriority Priority,
    TicketStatus Status,
    Guid Version);

public sealed class TicketClassificationService(
    ITicketClassificationStore store,
    TimeProvider timeProvider)
{
    private static bool IsCoordinator(
        AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) &&
        actor!.Role == OperationalRoles.Coordinator;

    private static bool CanModify(
        AuthorizationActor? actor,
        Ticket ticket)
    {
        var context = new TicketAccessContext(
            ticket.RequesterId, ticket.TechnicianId);

        return TicketAuthorization.IsAllowed(
                   actor, TicketOperation.ModifyCategory, context) &&
               TicketAuthorization.IsAllowed(
                   actor, TicketOperation.ModifyPriority, context);
    }

    public async Task<TicketClassificationDetails?> GetAsync(
        AuthorizationActor? actor,
        Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (!IsCoordinator(actor) || ticketId == Guid.Empty)
        {
            return null;
        }

        var ticket = await store.LoadAsync(
            ticketId, cancellationToken);

        if (ticket is null ||
            !CanModify(actor, ticket) ||
            !Ticket.CanChangeClassification(ticket.Status))
        {
            return null;
        }

        return new TicketClassificationDetails(
            ticket.Id,
            ticket.Title,
            ticket.Category,
            ticket.Priority,
            ticket.Status,
            ticket.Version);
    }

    public async Task<TicketClassificationOutcome> ChangeAsync(
        AuthorizationActor? actor,
        Guid ticketId,
        TicketCategory? category,
        TicketPriority? priority,
        Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        if (!IsCoordinator(actor))
        {
            return TicketClassificationOutcome.Forbidden;
        }

        if (ticketId == Guid.Empty ||
            expectedVersion == Guid.Empty ||
            category is null ||
            priority is null ||
            !Enum.IsDefined(category.Value) ||
            !Enum.IsDefined(priority.Value))
        {
            return TicketClassificationOutcome.InvalidInput;
        }

        var ticket = await store.LoadAsync(
            ticketId, cancellationToken);

        if (ticket is null)
        {
            return TicketClassificationOutcome.NotFound;
        }

        if (!CanModify(actor, ticket))
        {
            return TicketClassificationOutcome.Forbidden;
        }

        if (ticket.Version != expectedVersion)
        {
            return TicketClassificationOutcome.Conflict;
        }

        if (!Ticket.CanChangeClassification(ticket.Status))
        {
            return TicketClassificationOutcome.InvalidStatus;
        }

        var history = ticket.ChangeClassification(
            category.Value,
            priority.Value,
            actor!.AccountId,
            timeProvider.GetUtcNow());

        if (history.Count == 0)
        {
            return TicketClassificationOutcome.Success;
        }

        return await store.SaveAsync(
            ticket, history, cancellationToken)
            ? TicketClassificationOutcome.Success
            : TicketClassificationOutcome.Conflict;
    }
}
