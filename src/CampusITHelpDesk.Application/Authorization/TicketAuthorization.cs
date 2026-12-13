using CampusITHelpDesk.Domain.Identity;

namespace CampusITHelpDesk.Application.Authorization;

public enum TicketOperation
{
    CreateTicket,
    ViewTicket,
    ViewHistory,
    ViewAllTickets,
    ModifyCategory,
    ModifyPriority,
    AssignTechnician,
    ReassignTechnician,
    StartWork,
    ResolveTicket,
    CloseTicket,
    ReopenTicket,
    ViewCoordinatorDashboard,
    EscalatePriority
}

public sealed record AuthorizationActor(
    Guid AccountId,
    string? Role,
    bool IsAuthenticated,
    bool IsActive);

public sealed record TicketAccessContext(
    Guid RequesterId,
    Guid? TechnicianId);

public static class TicketAuthorization
{
    public static bool IsOperationalActor(AuthorizationActor? actor) =>
        actor is not null &&
        actor.AccountId != Guid.Empty &&
        actor.IsAuthenticated &&
        actor.IsActive &&
        OperationalRoles.IsSupported(actor.Role);

    /// <summary>
    /// Evaluates role and resource relationship permissions.
    /// Actor and ticket context must originate from trusted
    /// server-side authentication and persistence.
    /// Lifecycle, timing, validation, technician eligibility,
    /// and concurrency guards must also be enforced separately.
    /// </summary>
    public static bool IsAllowed(
        AuthorizationActor? actor,
        TicketOperation operation,
        TicketAccessContext? ticket = null)
    {
        if (actor is null || !IsOperationalActor(actor))
        {
            return false;
        }

        if (operation == TicketOperation.CreateTicket)
        {
            return actor.Role == OperationalRoles.Requester;
        }

        if (operation is TicketOperation.ViewAllTickets
            or TicketOperation.ViewCoordinatorDashboard)
        {
            return actor.Role == OperationalRoles.Coordinator;
        }

        if (ticket is null ||
            ticket.RequesterId == Guid.Empty ||
            ticket.TechnicianId == Guid.Empty)
        {
            return false;
        }

        var isOwner =
            actor.Role == OperationalRoles.Requester &&
            actor.AccountId == ticket.RequesterId;

        var isAssignedTechnician =
            actor.Role == OperationalRoles.Technician &&
            actor.AccountId == ticket.TechnicianId;

        var isCoordinator =
            actor.Role == OperationalRoles.Coordinator;

        return operation switch
        {
            TicketOperation.ViewTicket or
            TicketOperation.ViewHistory =>
                isOwner || isAssignedTechnician || isCoordinator,

            TicketOperation.ModifyCategory or
            TicketOperation.ModifyPriority or
            TicketOperation.AssignTechnician or
            TicketOperation.ReassignTechnician =>
                isCoordinator,

            TicketOperation.StartWork or
            TicketOperation.ResolveTicket or
            TicketOperation.EscalatePriority =>
                isAssignedTechnician,

            TicketOperation.CloseTicket or
            TicketOperation.ReopenTicket =>
                isOwner,

            _ => false
        };
    }
}
