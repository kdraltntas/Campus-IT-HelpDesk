using Microsoft.AspNetCore.Mvc;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages;

[Authorize(Policy = OperationalAuthorizationPolicies.OperationalUser)]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class DashboardModel : PageModel
{
    public Guid? CreatedTicketId { get; private set; }

    public void OnGet()
    {
        // Consume both values even when the confirmation
        // belongs to another session or an obsolete cookie.
        var pendingTicket = TempData["CreatedTicketId"];
        var pendingSession = TempData["CreatedTicketSessionId"];

        var actor =
            OperationalAuthorizationPolicies.ReadValidatedActor(User);

        if (actor?.Role != OperationalRoles.Requester ||
            !LocalCookieEvents.TryGetSessionIdentifiers(
                User, out _, out var currentSessionId) ||
            currentSessionId == Guid.Empty)
        {
            return;
        }

        if (pendingTicket is Guid ticketId &&
            ticketId != Guid.Empty &&
            pendingSession is Guid originatingSessionId &&
            originatingSessionId == currentSessionId)
        {
            CreatedTicketId = ticketId;
        }
    }
}
