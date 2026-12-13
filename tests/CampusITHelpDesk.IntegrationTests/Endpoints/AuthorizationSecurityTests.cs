using System.Net;
using System.Security.Claims;
using System.Text.RegularExpressions;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

public sealed class AuthorizationSecurityTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Scheme =
        CookieAuthenticationDefaults.AuthenticationScheme;

    private const string SessionClaim = "cihd_session_id";

    private const string Password =
        "Synthetic-Authorization-Test!42";

    private readonly string _databasePath;
    private readonly WebApplicationFactory<Program> _factory;

    public AuthorizationSecurityTests(
        WebApplicationFactory<Program> factory)
    {
        _databasePath = Path.Combine(
            Path.GetTempPath(),
            $"cihd-authz-security-{Guid.NewGuid():N}.db");

        var configuration = new Dictionary<string, string?>
        {
            ["AutomaticClosure:Enabled"] = "false",
            ["ConnectionStrings:CampusITHelpDesk"] =
                $"Data Source={_databasePath};Pooling=False"
        };

        var roles = new[]
        {
            OperationalRoles.Requester,
            OperationalRoles.Technician,
            OperationalRoles.Coordinator
        };

        var hasher = new PasswordHasher<object>();

        for (var i = 0; i < roles.Length; i++)
        {
            var prefix =
                $"Authentication:BootstrapAccounts:{i}";

            configuration[$"{prefix}:UserName"] =
                roles[i].ToLowerInvariant() + "-authz-test";

            configuration[$"{prefix}:Role"] = roles[i];

            configuration[$"{prefix}:PasswordHash"] =
                hasher.HashPassword(new object(), Password);

            configuration[$"{prefix}:IsActive"] = "true";
        }

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(configuration);
            });

            builder.ConfigureServices(services =>
            {
                services.AddSingleton<IStartupFilter>(
                    new AuthorizationProbeStartupFilter());
            });
        });
    }

    private static List<Claim> ValidClaims(
        string role = OperationalRoles.Requester)
    {
        return
        [
            new Claim(
                ClaimTypes.NameIdentifier,
                Guid.NewGuid().ToString()),

            new Claim(ClaimTypes.Role, role),

            new Claim(
                SessionClaim,
                Guid.NewGuid().ToString())
        ];
    }

    private async Task<bool> IsAuthorizedAsync(
        ClaimsPrincipal principal,
        string policyName)
    {
        using var scope = _factory.Services.CreateScope();

        var authorization = scope.ServiceProvider
            .GetRequiredService<IAuthorizationService>();

        var result = await authorization.AuthorizeAsync(
            principal, null, policyName);

        return result.Succeeded;
    }

    [Fact]
    public async Task MissingSessionClaim_ShouldBeDenied()
    {
        var claims = ValidClaims();

        claims.RemoveAll(x => x.Type == SessionClaim);

        var principal = new ClaimsPrincipal(
            new ClaimsIdentity(claims, Scheme));

        Assert.False(
            await IsAuthorizedAsync(
                principal, "RequesterOnly"));
    }

    [Fact]
    public async Task MultipleIdentities_ShouldNotCombineRoles()
    {
        var principal = new ClaimsPrincipal(new[]
        {
            new ClaimsIdentity(
                ValidClaims(), Scheme),

            new ClaimsIdentity(
                new[]
                {
                    new Claim(
                        ClaimTypes.Role,
                        OperationalRoles.Coordinator)
                },
                Scheme)
        });

        Assert.False(
            await IsAuthorizedAsync(
                principal, "CoordinatorOnly"));
    }

    [Theory]
    [InlineData("anonymous")]
    [InlineData("missing-account")]
    [InlineData("empty-account")]
    [InlineData("duplicate-account")]
    [InlineData("duplicate-role")]
    [InlineData("unsupported-role")]
    [InlineData("invalid-session")]
    [InlineData("duplicate-session")]
    [InlineData("other-scheme")]
    [InlineData("wrong-role-type")]
    public async Task InvalidIdentity_ShouldBeDenied(
        string variant)
    {
        var claims = ValidClaims();
        string? authenticationType = Scheme;
        var roleType = ClaimTypes.Role;

        switch (variant)
        {
            case "anonymous":
                authenticationType = null;
                break;

            case "missing-account":
                claims.RemoveAll(
                    x => x.Type == ClaimTypes.NameIdentifier);
                break;

            case "empty-account":
                claims.RemoveAll(
                    x => x.Type == ClaimTypes.NameIdentifier);

                claims.Add(new Claim(
                    ClaimTypes.NameIdentifier,
                    Guid.Empty.ToString()));
                break;

            case "duplicate-account":
                claims.Add(new Claim(
                    ClaimTypes.NameIdentifier,
                    Guid.NewGuid().ToString()));
                break;

            case "duplicate-role":
                claims.Add(new Claim(
                    ClaimTypes.Role,
                    OperationalRoles.Coordinator));
                break;

            case "unsupported-role":
                claims.RemoveAll(
                    x => x.Type == ClaimTypes.Role);

                claims.Add(new Claim(
                    ClaimTypes.Role, "Unsupported"));
                break;

            case "invalid-session":
                claims.RemoveAll(
                    x => x.Type == SessionClaim);

                claims.Add(new Claim(
                    SessionClaim, "invalid"));
                break;

            case "duplicate-session":
                claims.Add(new Claim(
                    SessionClaim,
                    Guid.NewGuid().ToString()));
                break;

            case "other-scheme":
                authenticationType = "OtherScheme";
                break;

            case "wrong-role-type":
                roleType = "custom_role";
                break;

            default:
                throw new InvalidOperationException(
                    "Unsupported test variant.");
        }

        var identity = new ClaimsIdentity(
            claims,
            authenticationType,
            ClaimTypes.Name,
            roleType);

        Assert.False(
            await IsAuthorizedAsync(
                new ClaimsPrincipal(identity),
                "OperationalUser"));
    }

    private HttpClient CreateClient()
    {
        return _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });
    }

    private static async Task SignInAsync(
        HttpClient client,
        string userName)
    {
        using var page = await client.GetAsync(
            "/Account/Login");

        Assert.Equal(
            HttpStatusCode.OK, page.StatusCode);

        var html = await page.Content.ReadAsStringAsync();

        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*" +
            "value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);

        Assert.True(token.Success);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = Password,
                ["__RequestVerificationToken"] =
                    WebUtility.HtmlDecode(
                        token.Groups[1].Value)
            });

        using var response = await client.PostAsync(
            "/Account/Login", form);

        Assert.Equal(
            HttpStatusCode.Redirect,
            response.StatusCode);

        Assert.NotNull(response.Headers.Location);

        Assert.Contains(
            "/Dashboard",
            response.Headers.Location!.OriginalString);
    }

    // Actual cookie authentication and named policy evaluation
    // through an isolated test-only HTTP probe.

    [Theory]
    [InlineData("requester-authz-test", "OperationalUser", 204)]
    [InlineData("requester-authz-test", "RequesterOnly", 204)]
    [InlineData("requester-authz-test", "TechnicianOnly", 403)]
    [InlineData("requester-authz-test", "CoordinatorOnly", 403)]
    [InlineData("technician-authz-test", "OperationalUser", 204)]
    [InlineData("technician-authz-test", "RequesterOnly", 403)]
    [InlineData("technician-authz-test", "TechnicianOnly", 204)]
    [InlineData("technician-authz-test", "CoordinatorOnly", 403)]
    [InlineData("coordinator-authz-test", "OperationalUser", 204)]
    [InlineData("coordinator-authz-test", "RequesterOnly", 403)]
    [InlineData("coordinator-authz-test", "TechnicianOnly", 403)]
    [InlineData("coordinator-authz-test", "CoordinatorOnly", 204)]
    [InlineData(null, "OperationalUser", 302)]
    [InlineData(null, "RequesterOnly", 302)]
    [InlineData(null, "TechnicianOnly", 302)]
    [InlineData(null, "CoordinatorOnly", 302)]
    public async Task HttpPolicy_EnforcesRoleAccess(
        string? userName,
        string policyName,
        int expectedStatus)
    {
        using var client = CreateClient();

        if (userName is not null)
        {
            await SignInAsync(client, userName);
        }

        using var response = await client.GetAsync(
            $"/__test/authorization/{policyName}");

        Assert.Equal(
            expectedStatus,
            (int)response.StatusCode);

        if (expectedStatus == 302)
        {
            Assert.NotNull(response.Headers.Location);

            Assert.Contains(
                "/Account/Login",
                response.Headers.Location!.OriginalString);
        }

        if (expectedStatus == 403)
        {
            Assert.Null(response.Headers.Location);

            Assert.Equal(
                string.Empty,
                await response.Content.ReadAsStringAsync());
        }
    }

    [Fact]
    public async Task HttpPolicy_DeactivatedAccount_ShouldBeChallenged()
    {
        using var client = CreateClient();

        await SignInAsync(
            client, "requester-authz-test");

        using var before = await client.GetAsync(
            "/__test/authorization/RequesterOnly");

        Assert.Equal(
            HttpStatusCode.NoContent, before.StatusCode);

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var account = await database.UserAccounts
                .SingleAsync(x =>
                    x.UserName == "requester-authz-test");

            account.IsActive = false;

            await database.SaveChangesAsync();
        }

        using var after = await client.GetAsync(
            "/__test/authorization/RequesterOnly");

        Assert.Equal(
            HttpStatusCode.Redirect, after.StatusCode);

        Assert.NotNull(after.Headers.Location);

        Assert.Contains(
            "/Account/Login",
            after.Headers.Location!.OriginalString);
    }

    // This middleware exists only inside the test host.
    // It adds no production routes or ticket operations.

    private sealed class AuthorizationProbeStartupFilter
        : IStartupFilter
    {
        public Action<IApplicationBuilder> Configure(
            Action<IApplicationBuilder> next)
        {
            return app =>
            {
                app.Use(nextRequest => async context =>
                {
                    var policyName = context.Request.Path.Value
                        switch
                    {
                        "/__test/authorization/OperationalUser" =>
                            "OperationalUser",

                        "/__test/authorization/RequesterOnly" =>
                            "RequesterOnly",

                        "/__test/authorization/TechnicianOnly" =>
                            "TechnicianOnly",

                        "/__test/authorization/CoordinatorOnly" =>
                            "CoordinatorOnly",

                        _ => null
                    };

                    if (policyName is null)
                    {
                        await nextRequest(context);
                        return;
                    }

                    var authentication =
                        await context.AuthenticateAsync(Scheme);

                    if (!authentication.Succeeded ||
                        authentication.Principal is null)
                    {
                        await context.ChallengeAsync(Scheme);
                        return;
                    }

                    context.User = authentication.Principal;

                    var authorization =
                        context.RequestServices
                            .GetRequiredService<IAuthorizationService>();

                    var result =
                        await authorization.AuthorizeAsync(
                            context.User, null, policyName);

                    if (!result.Succeeded)
                    {
                        await context.ForbidAsync(Scheme);
                        return;
                    }

                    context.Response.StatusCode =
                        StatusCodes.Status204NoContent;
                });

                next(app);
            };
        }
    }

    public void Dispose()
    {
        _factory.Dispose();

        foreach (var path in new[]
        {
            _databasePath,
            _databasePath + "-wal",
            _databasePath + "-shm",
            _databasePath + "-journal"
        })
        {
            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
