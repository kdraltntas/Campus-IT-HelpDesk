using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.OperationalUser)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class DetailsModel(
    TicketTrackingService trackingService) : PageModel
{
    public TicketDetails? Details { get; private set; }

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

        Details = await trackingService.GetAsync(
            actor, id, cancellationToken);

        return Details is null
            ? NotFound()
            : Page();
    }
}
