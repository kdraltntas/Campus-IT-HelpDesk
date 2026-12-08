using Microsoft.AspNetCore.Mvc;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages;

[Authorize(Policy = OperationalAuthorizationPolicies.OperationalUser)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class DashboardModel : PageModel
{
    public void OnGet()
    {
    }
}
