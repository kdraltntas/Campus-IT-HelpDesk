using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.RequesterOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class CloseModel(TicketLifecycleService lifecycleService) : PageModel
{
    public Guid TicketId { get; private set; }
    public string? TicketTitle { get; private set; }
    public string? ResolutionNote { get; private set; }

    [BindProperty]
    public Guid ExpectedVersion { get; set; }

    public async Task<IActionResult> OnGetAsync(
        [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var actor = OperationalAuthorizationPolicies.ReadValidatedActor(User);
        if (actor is null)
        {
            return Forbid();
        }

        var details = await lifecycleService.GetClosureAsync(actor, id, cancellationToken);
        if (details is null)
        {
            return NotFound();
        }

        TicketId = details.Id;
        TicketTitle = details.Title;
        ResolutionNote = details.ResolutionNote;
        ExpectedVersion = details.Version;
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(
        [FromRoute] Guid id, CancellationToken cancellationToken)
    {
        var actor = OperationalAuthorizationPolicies.ReadValidatedActor(User);
        if (actor is null)
        {
            return Forbid();
        }

        if (!ModelState.IsValid || !Request.HasFormContentType ||
            Request.Form[nameof(ExpectedVersion)].Count != 1 ||
            ExpectedVersion == Guid.Empty)
        {
            return BadRequest();
        }

        var outcome = await lifecycleService.CloseAsync(
            actor, id, ExpectedVersion, cancellationToken);

        return outcome switch
        {
            TicketLifecycleOutcome.Success => RedirectToPage("./Details", new { id }),
            TicketLifecycleOutcome.Forbidden => Forbid(),
            TicketLifecycleOutcome.NotFound => NotFound(),
            TicketLifecycleOutcome.InvalidInput => BadRequest(),
            TicketLifecycleOutcome.InvalidStatus or TicketLifecycleOutcome.Conflict =>
                new ObjectResult("This ticket changed or cannot be closed. Reload its details.")
                { StatusCode = StatusCodes.Status409Conflict },
            TicketLifecycleOutcome.PersistenceFailure =>
                new ObjectResult("The operation could not be saved. Reload the ticket before retrying.")
                { StatusCode = StatusCodes.Status503ServiceUnavailable },
            _ => throw new InvalidOperationException("Unexpected lifecycle result.")
        };
    }
}
