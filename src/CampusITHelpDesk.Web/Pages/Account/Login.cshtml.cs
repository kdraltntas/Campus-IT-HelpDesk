using System.ComponentModel.DataAnnotations;
using System.Security.Claims;
using CampusITHelpDesk.Application.Identity;
using CampusITHelpDesk.Web.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CampusITHelpDesk.Web.Pages.Account;

[AllowAnonymous]
[ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
public sealed class LoginModel(
    ILocalAuthentication authentication) : PageModel
{
    [BindProperty]
    public LoginInput Input { get; set; } = new();

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync(
        CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        var session = await authentication.AuthenticateAsync(
            Input.UserName,
            Input.Password,
            cancellationToken);

        if (session is null)
        {
            ModelState.AddModelError(
                string.Empty,
                "Invalid username or password.");

            return Page();
        }

        var claims = new[]
        {
            new Claim(
                ClaimTypes.NameIdentifier,
                session.AccountId.ToString()),

            new Claim(
                ClaimTypes.Name,
                session.DisplayName),

            new Claim(
                ClaimTypes.Role,
                session.Role),

            new Claim(
                LocalCookieEvents.SessionClaim,
                session.SessionId.ToString())
        };

        var identity = new ClaimsIdentity(
            claims,
            CookieAuthenticationDefaults.AuthenticationScheme);

        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity),
            new AuthenticationProperties
            {
                IsPersistent = false,
                AllowRefresh = false,
                ExpiresUtc = session.ExpiresAtUtc
            });

        return RedirectToPage("/Dashboard");
    }

    public sealed class LoginInput
    {
        [Required]
        [Display(Name = "Username")]
        public string UserName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
    }
}
