using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record TicketReassignmentDetails(
    Guid Id,
    string Title,
    Guid Version,
    TicketStatus Status,
    Guid CurrentTechnicianId,
    string CurrentTechnicianName,
    bool CurrentTechnicianIsActive,
    IReadOnlyList<EligibleTechnician> Technicians);

public sealed class TicketReassignmentService(
    ITicketAssignmentStore store,
    TimeProvider timeProvider)
{
    private static bool IsCoordinator(AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) &&
        actor!.Role == OperationalRoles.Coordinator;

    private static bool IsAllowed(
        AuthorizationActor? actor, Ticket ticket) =>
        TicketAuthorization.IsAllowed(
            actor,
            TicketOperation.ReassignTechnician,
            new TicketAccessContext(
                ticket.RequesterId, ticket.TechnicianId));

    private async Task<UserAccount?> LoadCurrentAsync(
        Ticket ticket,
        CancellationToken cancellationToken)
    {
        if (ticket.TechnicianId is not Guid currentId ||
            currentId == Guid.Empty)
        {
            return null;
        }

        var current = await store.LoadTechnicianAsync(
            currentId, cancellationToken);

        return current is not null && current.Id == currentId
            ? current
            : null;
    }

    private static bool CanReassign(
        Ticket ticket, UserAccount? current) =>
        current is not null &&
        Ticket.IsReassignmentStateAllowed(
            ticket.Status, current.IsActive);

    public async Task<TicketReassignmentDetails?> GetAsync(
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

        if (ticket is null || !IsAllowed(actor, ticket))
        {
            return null;
        }

        var current = await LoadCurrentAsync(
            ticket, cancellationToken);

        if (!CanReassign(ticket, current))
        {
            return null;
        }

        var technicians = await store.ListEligibleAsync(
            cancellationToken);

        return new TicketReassignmentDetails(
            ticket.Id,
            ticket.Title,
            ticket.Version,
            ticket.Status,
            current!.Id,
            current.DisplayName,
            current.IsActive,
            technicians
                .Where(x => x.Id != current.Id)
                .ToArray());
    }

    public async Task<TicketAssignmentOutcome> ReassignAsync(
        AuthorizationActor? actor,
        Guid ticketId,
        Guid? replacementId,
        Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        if (!IsCoordinator(actor))
        {
            return TicketAssignmentOutcome.Forbidden;
        }

        if (ticketId == Guid.Empty ||
            expectedVersion == Guid.Empty ||
            replacementId is null ||
            replacementId == Guid.Empty)
        {
            return TicketAssignmentOutcome.InvalidInput;
        }

        var ticket = await store.LoadAsync(
            ticketId, cancellationToken);

        if (ticket is null)
        {
            return TicketAssignmentOutcome.NotFound;
        }

        if (!IsAllowed(actor, ticket))
        {
            return TicketAssignmentOutcome.Forbidden;
        }

        if (ticket.Version != expectedVersion)
        {
            return TicketAssignmentOutcome.Conflict;
        }

        var current = await LoadCurrentAsync(
            ticket, cancellationToken);

        if (!CanReassign(ticket, current))
        {
            return TicketAssignmentOutcome.InvalidStatus;
        }

        if (replacementId.Value == current!.Id)
        {
            return TicketAssignmentOutcome.InvalidInput;
        }

        var replacement = await store.LoadTechnicianAsync(
            replacementId.Value, cancellationToken);

        if (!Ticket.IsEligibleTechnician(replacement) ||
            replacement!.Id != replacementId.Value)
        {
            return TicketAssignmentOutcome.IneligibleTechnician;
        }

        var history = ticket.ReassignTechnician(
            current,
            replacement,
            actor!.AccountId,
            timeProvider.GetUtcNow());

        return await store.SaveReassignmentAsync(
            ticket,
            history,
            actor.AccountId,
            cancellationToken);
    }
}
