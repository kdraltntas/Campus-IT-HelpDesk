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
    ViewCoordinatorDashboard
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
    public static bool IsAllowed(
        AuthorizationActor? actor,
        TicketOperation operation,
        TicketAccessContext? ticket = null)
    {
        // Initial deny-by-default contract.
        return false;
    }
}
