using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.OperationalUser)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class DetailsModel(
    TicketTrackingService trackingService,
    TicketReassignmentService reassignmentService,
    TicketLifecycleService lifecycleService) : PageModel
{
    public TicketDetails? Details { get; private set; }

    public string? Confirmation { get; private set; }

    public bool CanClassify { get; private set; }
    public bool CanEscalate { get; private set; }

    public bool CanAssign { get; private set; }

    public bool CanReassign { get; private set; }

    public bool CanStartWork { get; private set; }

    public bool CanResolve { get; private set; }

    public bool CanClose { get; private set; }
    public bool CanReopen { get; private set; }

    public async Task<IActionResult> OnGetAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        if (actor is null)
        {
            return Forbid();
        }

        var confirmation = TicketActionPage.TakeConfirmation(this, id);
        Details = await trackingService.GetAsync(
            actor, id, cancellationToken);

        if (Details is null)
        {
            return NotFound();
        }

        Confirmation = confirmation;
        var ticket = Details.Ticket;
        var context = new TicketAccessContext(
            ticket.RequesterId, ticket.TechnicianId);

        CanStartWork =
            Ticket.CanStartWork(ticket.Status, ticket.TechnicianId, actor.AccountId) &&
            TicketAuthorization.IsAllowed(actor, TicketOperation.StartWork, context);

        CanResolve =
            Ticket.CanResolve(ticket.Status, ticket.TechnicianId, actor.AccountId) &&
            TicketAuthorization.IsAllowed(actor, TicketOperation.ResolveTicket, context);

        CanClose =
            Ticket.CanClose(ticket.Status, ticket.RequesterId, actor.AccountId) &&
            TicketAuthorization.IsAllowed(actor, TicketOperation.CloseTicket, context);

        if (Ticket.CanReopen(ticket.Status, ticket.RequesterId, actor!.AccountId) &&
            TicketAuthorization.IsAllowed(actor, TicketOperation.ReopenTicket, context))
        {
            CanReopen = await lifecycleService.GetReopeningAsync(actor, id, cancellationToken) is not null;
        }

        CanEscalate = ticket.Status is (TicketStatus.Assigned or TicketStatus.InProgress) &&
            ticket.Priority != TicketPriority.Critical &&
            TicketAuthorization.IsAllowed(actor, TicketOperation.EscalatePriority, context);

        CanClassify =
            Ticket.CanChangeClassification(ticket.Status) &&
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.ModifyCategory, context) &&
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.ModifyPriority, context);

        CanAssign =
            Ticket.CanAssignTechnician(
                ticket.Status, ticket.TechnicianId) &&
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.AssignTechnician, context);

        if (TicketAuthorization.IsAllowed(
                actor, TicketOperation.ReassignTechnician, context))
        {
            CanReassign = await reassignmentService.GetAsync(
                actor, id, cancellationToken) is not null;
        }

        return Page();
    }
}
