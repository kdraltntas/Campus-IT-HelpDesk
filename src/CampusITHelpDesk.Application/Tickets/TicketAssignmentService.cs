using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public enum TicketAssignmentOutcome
{
    Success,
    Forbidden,
    NotFound,
    InvalidInput,
    InvalidStatus,
    IneligibleTechnician,
    Conflict,
    PersistenceFailure
}

public sealed record TicketAssignmentDetails(
    Guid Id,
    string Title,
    Guid Version,
    IReadOnlyList<EligibleTechnician> Technicians);

public sealed class TicketAssignmentService(
    ITicketAssignmentStore store,
    TimeProvider timeProvider)
{
    private static bool IsCoordinator(AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) &&
        actor!.Role == OperationalRoles.Coordinator;

    private static bool CanAssign(
        AuthorizationActor? actor,
        Ticket ticket) =>
        TicketAuthorization.IsAllowed(
            actor,
            TicketOperation.AssignTechnician,
            new TicketAccessContext(
                ticket.RequesterId,
                ticket.TechnicianId));

    public async Task<TicketAssignmentDetails?> GetAsync(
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
            !CanAssign(actor, ticket) ||
            !Ticket.CanAssignTechnician(
                ticket.Status, ticket.TechnicianId))
        {
            return null;
        }

        var technicians = await store.ListEligibleAsync(
            cancellationToken);

        return new TicketAssignmentDetails(
            ticket.Id,
            ticket.Title,
            ticket.Version,
            technicians);
    }

    public async Task<TicketAssignmentOutcome> AssignAsync(
        AuthorizationActor? actor,
        Guid ticketId,
        Guid? technicianId,
        Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        if (!IsCoordinator(actor))
        {
            return TicketAssignmentOutcome.Forbidden;
        }

        if (ticketId == Guid.Empty ||
            expectedVersion == Guid.Empty ||
            technicianId is null ||
            technicianId == Guid.Empty)
        {
            return TicketAssignmentOutcome.InvalidInput;
        }

        var ticket = await store.LoadAsync(
            ticketId, cancellationToken);

        if (ticket is null)
        {
            return TicketAssignmentOutcome.NotFound;
        }

        if (!CanAssign(actor, ticket))
        {
            return TicketAssignmentOutcome.Forbidden;
        }

        // Reject stale forms before attempting a mutation.
        if (ticket.Version != expectedVersion)
        {
            return TicketAssignmentOutcome.Conflict;
        }

        if (!Ticket.CanAssignTechnician(
                ticket.Status, ticket.TechnicianId))
        {
            return TicketAssignmentOutcome.InvalidStatus;
        }

        var technician = await store.LoadTechnicianAsync(
            technicianId.Value, cancellationToken);

        if (!Ticket.IsEligibleTechnician(technician))
        {
            return TicketAssignmentOutcome.IneligibleTechnician;
        }

        var history = ticket.AssignTechnician(
            technician,
            actor!.AccountId,
            timeProvider.GetUtcNow());

        return await store.SaveAsync(
            ticket,
            history,
            actor.AccountId,
            cancellationToken);
    }
}
