using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Tickets;

public abstract class TicketActionPage : PageModel
{
    private const string TicketKey = "ActionTicketId";
    private const string SessionKey = "ActionSessionId";
    private const string MessageKey = "ActionConfirmation";

    public override void OnPageHandlerExecuting(PageHandlerExecutingContext context)
    {
        // A new action replaces any unvisited redirect, even if this attempt fails.
        TempData.Remove("CreatedTicketId");
        TempData.Remove("CreatedTicketSessionId");
        TempData.Remove(TicketKey);
        TempData.Remove(SessionKey);
        TempData.Remove(MessageKey);
    }

    protected RedirectToPageResult Confirm(Guid id, string message)
    {
        if (LocalCookieEvents.TryGetSessionIdentifiers(User, out _, out var sessionId)
            && sessionId != Guid.Empty)
        {
            TempData[TicketKey] = id;
            TempData[SessionKey] = sessionId;
            TempData[MessageKey] = message;
        }

        return RedirectToPage("./Details", new { id });
    }

    internal static string? TakeConfirmation(PageModel page, Guid id)
    {
        // Consume all three values together, including on a mismatched redirect.
        var ticket = page.TempData[TicketKey];
        var session = page.TempData[SessionKey];
        var message = page.TempData[MessageKey];

        return ticket is Guid ticketId && ticketId == id &&
            session is Guid original && original != Guid.Empty &&
            LocalCookieEvents.TryGetSessionIdentifiers(page.User, out _, out var current) &&
            original == current ? message as string : null;
    }
}
