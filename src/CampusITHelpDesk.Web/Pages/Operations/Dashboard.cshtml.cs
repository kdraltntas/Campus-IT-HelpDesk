using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Operations;

[Authorize(Policy = OperationalAuthorizationPolicies.CoordinatorOnly)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class DashboardModel(
    OperationalDashboardService dashboardService) : PageModel
{
    public OperationalTicketStatistics Statistics { get; private set; } = null!;

    public async Task<IActionResult> OnGetAsync(
        CancellationToken cancellationToken)
    {
        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        var statistics = await dashboardService.GetAsync(
            actor, cancellationToken);

        if (statistics is null)
        {
            return Forbid();
        }

        Statistics = statistics;

        return Page();
    }
}
