using System.Security.Claims;
using CampusITHelpDesk.Application.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;

namespace CampusITHelpDesk.Web.Identity;

public sealed class LocalCookieEvents(
    ILocalAuthentication authentication)
    : CookieAuthenticationEvents
{
    public const string SessionClaim = "cihd_session_id";

    public static bool TryGetSessionIdentifiers(
        ClaimsPrincipal? principal,
        out Guid accountId,
        out Guid sessionId)
    {
        var validAccount = Guid.TryParse(
            principal?.FindFirstValue(ClaimTypes.NameIdentifier),
            out accountId);

        var validSession = Guid.TryParse(
            principal?.FindFirstValue(SessionClaim),
            out sessionId);

        return validAccount && validSession;
    }

    public override async Task ValidatePrincipal(
        CookieValidatePrincipalContext context)
    {
        var principal = context.Principal;

        if (principal is null ||
            !TryGetSessionIdentifiers(
                principal, out var accountId, out var sessionId))
        {
            await RejectAsync(context);
            return;
        }

        var session = await authentication.ValidateSessionAsync(
            accountId,
            sessionId,
            context.HttpContext.RequestAborted);

        if (session is null ||
            principal.FindFirstValue(ClaimTypes.Role) != session.Role)
        {
            await RejectAsync(context);
        }
    }

    public override Task RedirectToAccessDenied(
        RedirectContext<CookieAuthenticationOptions> context)
    {
        context.Response.StatusCode =
            StatusCodes.Status403Forbidden;

        return Task.CompletedTask;
    }

    private static async Task RejectAsync(
        CookieValidatePrincipalContext context)
    {
        context.RejectPrincipal();

        await context.HttpContext.SignOutAsync(
            CookieAuthenticationDefaults.AuthenticationScheme);
    }
}
