using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Tickets;

[Authorize(Policy = OperationalAuthorizationPolicies.OperationalUser)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class IndexModel(
    TicketTrackingService trackingService) : PageModel
{
    public IReadOnlyList<TicketListItem> Tickets { get; private set; } = [];

    public string Heading { get; private set; } = "Tickets";

    public async Task<IActionResult> OnGetAsync(
        CancellationToken cancellationToken)
    {
        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        if (actor is null)
        {
            return Forbid();
        }

        Heading = actor.Role switch
        {
            OperationalRoles.Requester => "My tickets",
            OperationalRoles.Technician => "Assigned tickets",
            _ => "All tickets"
        };

        Tickets = await trackingService.ListAsync(
            actor, cancellationToken);

        return Page();
    }
}
