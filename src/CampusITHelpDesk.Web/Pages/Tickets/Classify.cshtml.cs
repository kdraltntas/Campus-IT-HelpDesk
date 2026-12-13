using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.CoordinatorOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class ClassifyModel(
    TicketClassificationService classificationService) : PageModel
{
    public Guid TicketId { get; private set; }

    public string? TicketTitle { get; private set; }

    public bool CanSubmit { get; private set; } = true;

    [BindProperty]
    public TicketCategory? Category { get; set; }

    [BindProperty]
    public TicketPriority? Priority { get; set; }

    [BindProperty]
    public Guid ExpectedVersion { get; set; }

    public IEnumerable<SelectListItem> Categories =>
        Enum.GetValues<TicketCategory>()
            .Select(category => new SelectListItem(
                TicketDisplay.Category(category),
                ((int)category).ToString()));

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

        var ticket = await classificationService.GetAsync(
            actor, id, cancellationToken);

        if (ticket is null)
        {
            return NotFound();
        }

        TicketId = ticket.Id;
        TicketTitle = ticket.Title;
        Category = ticket.Category;
        Priority = ticket.Priority;
        ExpectedVersion = ticket.Version;

        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        [FromRoute] Guid id,
        CancellationToken cancellationToken)
    {
        TicketId = id;

        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        if (actor is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid)
        {
            Response.StatusCode = StatusCodes.Status400BadRequest;
            return Page();
        }

        var outcome = await classificationService.ChangeAsync(
            actor,
            id,
            Category,
            Priority,
            ExpectedVersion,
            cancellationToken);

        switch (outcome)
        {
            case TicketClassificationOutcome.Success:
                return RedirectToPage("./Details", new { id });

            case TicketClassificationOutcome.Forbidden:
                return Forbid();

            case TicketClassificationOutcome.NotFound:
                return NotFound();

            case TicketClassificationOutcome.InvalidInput:
                ModelState.AddModelError(
                    string.Empty,
                    "Select a valid category and priority.");

                Response.StatusCode = StatusCodes.Status400BadRequest;
                break;

            case TicketClassificationOutcome.InvalidStatus:
                ModelState.AddModelError(
                    string.Empty,
                    "This ticket no longer permits classification changes.");

                CanSubmit = false;
                Response.StatusCode = StatusCodes.Status409Conflict;
                break;

            case TicketClassificationOutcome.Conflict:
                ModelState.AddModelError(
                    string.Empty,
                    "The ticket was changed. Reload it before trying again.");

                CanSubmit = false;
                Response.StatusCode = StatusCodes.Status409Conflict;
                break;

            case TicketClassificationOutcome.PersistenceFailure:
                ModelState.AddModelError(string.Empty, "The change could not be saved. Reload before retrying.");
                CanSubmit = false;
                Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                break;

            default:
                throw new InvalidOperationException(
                    "Unexpected classification result.");
        }

        return Page();
    }
}
