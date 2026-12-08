using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages;

[Authorize]
public sealed class DashboardModel : PageModel
{
    public void OnGet()
    {
    }
}
