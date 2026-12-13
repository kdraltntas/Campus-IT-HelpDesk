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
    Conflict,
    PersistenceFailure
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

        return await store.SaveAuthorizedAsync(ticket, history, actor!,
            TicketOperation.ModifyPriority, cancellationToken);
    }

    private static bool IsTechnician(AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) && actor!.Role == OperationalRoles.Technician;

    private static bool CanEscalate(AuthorizationActor? actor, Ticket ticket) =>
        TicketAuthorization.IsAllowed(actor, TicketOperation.EscalatePriority,
            new TicketAccessContext(ticket.RequesterId, ticket.TechnicianId));

    public async Task<TicketClassificationDetails?> GetEscalationAsync(
        AuthorizationActor? actor, Guid ticketId, CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor) || ticketId == Guid.Empty) return null;
        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanEscalate(actor, ticket) ||
            ticket.Status is not (TicketStatus.Assigned or TicketStatus.InProgress) ||
            ticket.Priority == TicketPriority.Critical) return null;
        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleTechnician(account)) return null;
        return new(ticket.Id, ticket.Title, ticket.Category, ticket.Priority, ticket.Status, ticket.Version);
    }

    public async Task<TicketClassificationOutcome> EscalateAsync(
        AuthorizationActor? actor, Guid ticketId, TicketPriority? priority,
        Guid expectedVersion, CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor)) return TicketClassificationOutcome.Forbidden;
        if (ticketId == Guid.Empty || expectedVersion == Guid.Empty || priority is null ||
            !Enum.IsDefined(priority.Value)) return TicketClassificationOutcome.InvalidInput;
        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanEscalate(actor, ticket)) return TicketClassificationOutcome.NotFound;
        if (ticket.Version != expectedVersion) return TicketClassificationOutcome.Conflict;
        if (ticket.Status is not (TicketStatus.Assigned or TicketStatus.InProgress))
            return TicketClassificationOutcome.InvalidStatus;
        if ((int)priority.Value <= (int)ticket.Priority) return TicketClassificationOutcome.InvalidInput;
        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleTechnician(account)) return TicketClassificationOutcome.Forbidden;
        var history = ticket.EscalatePriority(account, priority.Value, timeProvider.GetUtcNow());
        return await store.SaveAuthorizedAsync(ticket, history, actor!,
            TicketOperation.EscalatePriority, cancellationToken);
    }
}
