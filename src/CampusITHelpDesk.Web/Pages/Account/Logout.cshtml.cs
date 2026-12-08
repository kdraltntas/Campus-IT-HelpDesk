using System.Security.Claims;
using CampusITHelpDesk.Application.Identity;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Account;

[Authorize]
public sealed class LogoutModel(
    ILocalAuthentication authentication) : PageModel
{
    public IActionResult OnGet()
    {
        return RedirectToPage("/Dashboard");
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (Guid.TryParse(
                User.FindFirstValue(ClaimTypes.NameIdentifier),
                out var accountId) &&
            Guid.TryParse(
                User.FindFirstValue(LocalCookieEvents.SessionClaim),
                out var sessionId))
        {
            await authentication.RevokeSessionAsync(
                accountId,
                sessionId,
                cancellationToken);
        }

        await HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);

        return RedirectToPage("/Account/Login");
    }
}
