using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.TechnicianOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class EscalateModel(TicketClassificationService service) : PageModel
{
    public Guid TicketId { get; private set; }
    public string? TicketTitle { get; private set; }
    public TicketPriority CurrentPriority { get; private set; }
    public bool CanSubmit { get; private set; }
    [BindProperty] public TicketPriority? Priority { get; set; }
    [BindProperty] public Guid ExpectedVersion { get; set; }
    public IEnumerable<SelectListItem> Priorities => Enum.GetValues<TicketPriority>()
        .Where(x => (int)x > (int)CurrentPriority)
        .Select(x => new SelectListItem(x.ToString(), ((int)x).ToString()));

    public async Task<IActionResult> OnGetAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var actor = OperationalAuthorizationPolicies.ReadValidatedActor(User);
        if (actor is null) return Forbid();
        var ticket = await service.GetEscalationAsync(actor, id, cancellationToken);
        if (ticket is null) return NotFound();
        TicketId = ticket.Id;
        TicketTitle = ticket.Title;
        CurrentPriority = ticket.Priority;
        ExpectedVersion = ticket.Version;
        CanSubmit = true;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync([FromRoute] Guid id, CancellationToken cancellationToken)
    {
        TicketId = id;
        var actor = OperationalAuthorizationPolicies.ReadValidatedActor(User);
        if (actor is null) return Forbid();
        if (!ModelState.IsValid)
        {
            if (await service.GetEscalationAsync(actor, id, cancellationToken) is null) return NotFound();
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return Page();
        }
        var result = await service.EscalateAsync(actor, id, Priority, ExpectedVersion, cancellationToken);
        switch (result)
        {
            case TicketClassificationOutcome.Success: return RedirectToPage("./Details", new { id });
            case TicketClassificationOutcome.NotFound: return NotFound();
            case TicketClassificationOutcome.Forbidden: return Forbid();
            case TicketClassificationOutcome.InvalidInput:
                ModelState.AddModelError(string.Empty, "Select a strictly higher priority and reload before retrying.");
                Response.StatusCode = StatusCodes.Status400BadRequest;
                break;
            case TicketClassificationOutcome.InvalidStatus:
            case TicketClassificationOutcome.Conflict:
                ModelState.AddModelError(string.Empty, "The ticket changed or no longer permits escalation. Reload before retrying.");
                Response.StatusCode = StatusCodes.Status409Conflict;
                break;
            case TicketClassificationOutcome.PersistenceFailure:
                ModelState.AddModelError(string.Empty, "The change could not be saved. Reload before retrying.");
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                break;
            default: throw new InvalidOperationException("Unexpected escalation result.");
        }
        return Page();
    }
}
