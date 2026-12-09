using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.RequesterOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class CreateModel(
    TicketCreationService creationService,
    ILogger<CreateModel> logger) : PageModel
{
    [BindProperty]
    public TicketForm Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        if (actor is null ||
            !LocalCookieEvents.TryGetSessionIdentifiers(
                User, out _, out var sessionId) ||
            sessionId == Guid.Empty)
        {
            return Forbid();
        }

        if (!Request.HasFormContentType)
        {
            return BadRequest();
        }

        var form = await Request.ReadFormAsync(cancellationToken);

        foreach (var field in new[]
        {
            nameof(Input.Category),
            nameof(Input.Impact)
        })
        {
            if (form[$"Input.{field}"].Count != 1)
            {
                ModelState.AddModelError(
                    $"Input.{field}",
                    "Select exactly one supported value.");
            }
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        var input = new TicketCreationInput(
            Input.Title,
            Input.Description,
            Input.Location,
            Input.Category,
            Input.Impact);

        TicketCreationResult result;

        try
        {
            result = await creationService.CreateAsync(
                actor, input, cancellationToken);
        }
        catch (DbUpdateException)
        {
            logger.LogWarning(
                "Ticket creation failed during persistence.");

            ModelState.AddModelError(
                string.Empty,
                "The ticket could not be saved. Please try again.");

            Response.StatusCode =
                StatusCodes.Status500InternalServerError;

            return Page();
        }

        if (result.IsForbidden)
        {
            return Forbid();
        }

        foreach (var field in result.InvalidFields)
        {
            ModelState.AddModelError(
                $"Input.{field}",
                GetValidationMessage(field));
        }

        if (!ModelState.IsValid)
        {
            return Page();
        }

        if (result.TicketId is not Guid ticketId)
        {
            throw new InvalidOperationException(
                "Ticket creation returned an invalid result.");
        }

        TempData["CreatedTicketId"] = ticketId;
        TempData["CreatedTicketSessionId"] = sessionId;

        return RedirectToPage("/Dashboard");
    }

    private static string GetValidationMessage(string field) =>
        field switch
        {
            nameof(TicketForm.Title) =>
                $"Title must contain {TicketInputValidator.MinimumTitleLength} " +
                $"to {TicketInputValidator.MaximumTitleLength} characters after trimming.",

            nameof(TicketForm.Description) =>
                $"Description must contain {TicketInputValidator.MinimumDescriptionLength} " +
                $"to {TicketInputValidator.MaximumDescriptionLength} characters after trimming.",

            nameof(TicketForm.Location) =>
                $"Location must contain {TicketInputValidator.MinimumLocationLength} " +
                $"to {TicketInputValidator.MaximumLocationLength} characters after trimming.",

            nameof(TicketForm.Category) =>
                "Select a supported category.",

            nameof(TicketForm.Impact) =>
                "Select a supported impact level.",

            _ => "An invalid field was supplied."
        };

    public sealed class TicketForm
    {
        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? Location { get; set; }

        public TicketCategory? Category { get; set; }

        public TicketImpact? Impact { get; set; }
    }
}
