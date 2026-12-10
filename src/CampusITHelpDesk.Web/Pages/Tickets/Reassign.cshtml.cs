using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.CoordinatorOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class ReassignModel(
    TicketReassignmentService reassignmentService) : PageModel
{
    public Guid TicketId { get; private set; }

    public string? TicketTitle { get; private set; }

    public bool CanSubmit { get; private set; }

    public Guid CurrentTechnicianId { get; private set; }

    public string? CurrentTechnicianName { get; private set; }

    public bool CurrentTechnicianIsActive { get; private set; }

    public string? CurrentStatus { get; private set; }

    [BindProperty]
    public Guid? ReplacementId { get; set; }

    [BindProperty]
    public Guid ExpectedVersion { get; set; }

    public IReadOnlyList<SelectListItem> Technicians
        { get; private set; } = Array.Empty<SelectListItem>();

    private void Populate(
        TicketReassignmentDetails details,
        bool initializeVersion)
    {
        TicketId = details.Id;
        TicketTitle = details.Title;
        CurrentTechnicianId = details.CurrentTechnicianId;
        CurrentTechnicianName = details.CurrentTechnicianName;
        CurrentTechnicianIsActive = details.CurrentTechnicianIsActive;
        CurrentStatus = TicketDisplay.Status(details.Status);

        Technicians = details.Technicians
            .Select(technician => new SelectListItem(
                $"{technician.DisplayName} ({technician.UserName})",
                technician.Id.ToString()))
            .ToList();

        CanSubmit = Technicians.Count != 0;

        if (initializeVersion)
        {
            ExpectedVersion = details.Version;
        }
    }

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

        var details = await reassignmentService.GetAsync(
            actor, id, cancellationToken);

        if (details is null)
        {
            return NotFound();
        }

        Populate(details, initializeVersion: true);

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

        if (!ModelState.IsValid ||
            !Request.HasFormContentType ||
            Request.Form[nameof(ReplacementId)].Count != 1 ||
            Request.Form[nameof(ExpectedVersion)].Count != 1)
        {
            return BadRequest();
        }

        var outcome = await reassignmentService.ReassignAsync(
            actor,
            id,
            ReplacementId,
            ExpectedVersion,
            cancellationToken);

        switch (outcome)
        {
            case TicketAssignmentOutcome.Success:
                return RedirectToPage("./Details", new { id });

            case TicketAssignmentOutcome.Forbidden:
                return Forbid();

            case TicketAssignmentOutcome.NotFound:
                return NotFound();

            case TicketAssignmentOutcome.InvalidInput:
            case TicketAssignmentOutcome.IneligibleTechnician:
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Select a different eligible active technician.");

                var details = await reassignmentService.GetAsync(
                    actor, id, cancellationToken);

                if (details is not null)
                {
                    Populate(details, initializeVersion: false);

                    if (details.Version != ExpectedVersion)
                    {
                        CanSubmit = false;
                    }
                }

                Response.StatusCode = StatusCodes.Status400BadRequest;
                return Page();
            }

            case TicketAssignmentOutcome.InvalidStatus:
                ModelState.AddModelError(
                    string.Empty,
                    "This ticket no longer permits reassignment.");

                Response.StatusCode = StatusCodes.Status409Conflict;
                return Page();

            case TicketAssignmentOutcome.Conflict:
                ModelState.AddModelError(
                    string.Empty,
                    "The ticket was changed. Reload it before trying again.");

                Response.StatusCode = StatusCodes.Status409Conflict;
                return Page();

            case TicketAssignmentOutcome.PersistenceFailure:
                ModelState.AddModelError(
                    string.Empty,
                    "The reassignment could not be saved. Reload the ticket before retrying.");

                Response.StatusCode =
                    StatusCodes.Status503ServiceUnavailable;
                return Page();

            default:
                throw new InvalidOperationException(
                    "Unexpected reassignment result.");
        }
    }
}
