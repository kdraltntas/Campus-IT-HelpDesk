using System.Text;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

public sealed class AuthenticationTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string LoginPath = "/Account/Login";
    private const string LogoutPath = "/Account/Logout";
    private const string DashboardPath = "/Dashboard";

    // Synthetic credentials used exclusively by automated tests.
    private const string TestPassword = "Synthetic-Test-Password!42";

    private readonly AuthenticationLogCapture _logs = new();
    private readonly string _databasePath;
    private readonly WebApplicationFactory<Program> _factory;

    public AuthenticationTests(WebApplicationFactory<Program> factory)
    {
        _databasePath = Path.Combine(
            Path.GetTempPath(),
            $"cihd-auth-{Guid.NewGuid():N}.db");

        var configuration = new Dictionary<string, string?>
        {
            ["AutomaticClosure:Enabled"] = "false",
            ["ConnectionStrings:CampusITHelpDesk"] =
                $"Data Source={_databasePath};Pooling=False"
        };

        var hasher = new PasswordHasher<object>();

        var accounts = new[]
        {
            (UserName: "requester-test",
                Role: "Requester", IsActive: true),
            (UserName: "technician-test",
                Role: "Technician", IsActive: true),
            (UserName: "coordinator-test",
                Role: "Coordinator", IsActive: true),
            (UserName: "inactive-test",
                Role: "Requester", IsActive: false)
        };

        for (var index = 0; index < accounts.Length; index++)
        {
            var account = accounts[index];

            var prefix =
                $"Authentication:BootstrapAccounts:{index}";

            configuration[$"{prefix}:UserName"] =
                account.UserName;

            configuration[$"{prefix}:PasswordHash"] =
                hasher.HashPassword(new object(), TestPassword);

            configuration[$"{prefix}:Role"] =
                account.Role;

            configuration[$"{prefix}:IsActive"] =
                account.IsActive.ToString();
        }

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureLogging(logging =>
            {
                logging.ClearProviders();
                logging.AddProvider(_logs);

                logging.AddFilter<AuthenticationLogCapture>(
                    null, LogLevel.Information);
            });

            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(configuration);
            });
        });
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

    private static async Task<string> ReadAntiForgeryTokenAsync(
        HttpClient client,
        string path)
    {
        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return ExtractAntiForgeryToken(await response.Content.ReadAsStringAsync(), path);
    }

    private static string ExtractAntiForgeryToken(string html, string path)
    {
        var match = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*" +
            "value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);

        Assert.True(
            match.Success,
            $"Anti-forgery token was not found at {path}.");

        return WebUtility.HtmlDecode(match.Groups[1].Value);
    }

    private static async Task<HttpResponseMessage> LoginAsync(
        HttpClient client,
        string userName,
        string password)
    {
        var token = await ReadAntiForgeryTokenAsync(
            client, LoginPath);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = password,
                ["__RequestVerificationToken"] = token
            });

        return await client.PostAsync(LoginPath, form);
    }

    private static void AssertRedirect(
        HttpClient client,
        HttpResponseMessage response,
        string expectedPath)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var destination = new Uri(
            client.BaseAddress!,
            response.Headers.Location!);

        Assert.Equal(expectedPath, destination.AbsolutePath);
    }

    // Authentication prerequisite.
    [Fact]
    public async Task LoginPage_ShouldBeAvailableAnonymously()
    {
        using var client = CreateClient();
        using var response = await client.GetAsync(LoginPath);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.DoesNotContain(LogoutPath, await response.Content.ReadAsStringAsync());
    }

    // CIHD-52, AC-US-01-05. Exercise the header form even on pages with another POST.
    [Theory]
    [InlineData("requester-test", "/Tickets/Create")]
    [InlineData("technician-test", "/Tickets")]
    [InlineData("coordinator-test", "/Operations/Dashboard")]
    public async Task HeaderSignOut_ShouldBeUniqueAndTerminateSession(
        string userName, string path)
    {
        using var client = CreateClient();
        using var login = await LoginAsync(client, userName, TestPassword);
        AssertRedirect(client, login, DashboardPath);

        var dashboard = await client.GetStringAsync(DashboardPath);
        AssertHeaderSignOut(dashboard);
        var page = await client.GetStringAsync(path);
        var signOut = AssertHeaderSignOut(page);
        using var form = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            ["__RequestVerificationToken"] = ExtractAntiForgeryToken(signOut, path)
        });

        using var logout = await client.PostAsync(LogoutPath, form);
        AssertRedirect(client, logout, LoginPath);
        using var protectedPage = await client.GetAsync(path);
        AssertRedirect(client, protectedPage, LoginPath);
    }

    private static string AssertHeaderSignOut(string html)
    {
        var action = $"action=\"{LogoutPath}\"";
        Assert.Single(Regex.Matches(html, Regex.Escape(action)));
        var header = Regex.Match(html, @"<header\b.*?</header>", RegexOptions.Singleline);
        var form = Assert.Single(
            Regex.Matches(header.Value, @"<form\b.*?</form>", RegexOptions.Singleline),
            match => match.Value.Contains(action));
        Assert.Contains("method=\"post\"", form.Value);
        Assert.Contains("Sign out", form.Value);
        return form.Value;
    }

    // AC-US-01-04, AC-SR-01-04, SEC-04.
    [Fact]
    public async Task Dashboard_AnonymousUser_ShouldRedirectToLogin()
    {
        using var client = CreateClient();
        using var response = await client.GetAsync(DashboardPath);

        AssertRedirect(client, response, LoginPath);
    }

    // AC-US-01-01, AC-SR-01-01, SEC-01.
    [Theory]
    [InlineData("requester-test")]
    [InlineData("technician-test")]
    [InlineData("coordinator-test")]
    public async Task Login_ActiveSupportedAccount_ShouldGrantAccess(
        string userName)
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, userName, TestPassword);

        AssertRedirect(client, login, DashboardPath);

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    // AC-US-01-02, AC-US-01-03, SEC-02, SEC-03.
    [Theory]
    [InlineData("requester-test", false)]
    [InlineData("unknown-test", true)]
    [InlineData("inactive-test", true)]
    public async Task Login_InvalidOrInactiveAccount_ShouldDenyAccess(
        string userName,
        bool useCorrectPassword)
    {
        using var client = CreateClient();

        // xUnit includes theory arguments in report names.
        var password = useCorrectPassword ? TestPassword : "Incorrect-Test-Password";
        using var login = await LoginAsync(
            client, userName, password);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        using var dashboard = await client.GetAsync(DashboardPath);

        AssertRedirect(client, dashboard, LoginPath);
    }

    // AC-US-01-05, SEC-15.
    [Fact]
    public async Task Logout_ShouldTerminateAuthenticatedSession()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        var token = await ReadAntiForgeryTokenAsync(
            client, DashboardPath);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            });

        using var logout = await client.PostAsync(
            LogoutPath, form);

        AssertRedirect(client, logout, LoginPath);

        using var dashboard = await client.GetAsync(DashboardPath);

        AssertRedirect(client, dashboard, LoginPath);
    }

    // SEC-12.
    [Fact]
    public async Task Login_WithoutAntiForgeryToken_ShouldBeRejected()
    {
        using var client = CreateClient();

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = "requester-test",
                ["Input.Password"] = TestPassword
            });

        using var response = await client.PostAsync(
            LoginPath, form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    // SEC-12.
    [Fact]
    public async Task Logout_WithoutAntiForgeryToken_ShouldBeRejected()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>());

        using var logout = await client.PostAsync(
            LogoutPath, form);

        Assert.Equal(HttpStatusCode.BadRequest, logout.StatusCode);

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    private async Task UpdateAccountAsync(
        Action<UserAccount> update)
    {
        await using var scope = _factory.Services.CreateAsyncScope();

        var database = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var account = await database.UserAccounts.SingleAsync(
            x => x.UserName == "requester-test");

        update(account);

        await database.SaveChangesAsync();
    }

    private static string ReadAuthenticationCookie(
        HttpResponseMessage response)
    {
        return response.Headers.GetValues("Set-Cookie")
            .Single(x => x.StartsWith(
                "CIHD.Auth=", StringComparison.Ordinal));
    }

    // SR-01: Unsupported operational roles cannot authenticate.
    [Fact]
    public async Task Login_UnsupportedRole_ShouldDenyAccess()
    {
        await UpdateAccountAsync(
            x => x.Role = "Unsupported");

        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        using var dashboard = await client.GetAsync(DashboardPath);

        AssertRedirect(client, dashboard, LoginPath);
    }

    // SEC-18: Active status must be checked after authentication.
    [Fact]
    public async Task Session_DeactivatedAccount_ShouldDenyAccess()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        await UpdateAccountAsync(x => x.IsActive = false);

        using var dashboard = await client.GetAsync(DashboardPath);

        AssertRedirect(client, dashboard, LoginPath);
    }

    // SR-01, SR-02: Reject stale role claims.
    [Fact]
    public async Task Session_ChangedRole_ShouldDenyStaleSession()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        await UpdateAccountAsync(
            x => x.Role = OperationalRoles.Technician);

        using var dashboard = await client.GetAsync(DashboardPath);

        AssertRedirect(client, dashboard, LoginPath);
    }

    // SEC-15: A revoked session cannot be replayed.
    [Fact]
    public async Task Logout_RevokedCookie_ShouldNotBeReusable()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        var cookie = ReadAuthenticationCookie(login)
            .Split(';', 2)[0];

        using var replayClient = _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = false
            });

        using var beforeLogout =
            new HttpRequestMessage(HttpMethod.Get, DashboardPath);

        beforeLogout.Headers.TryAddWithoutValidation(
            "Cookie", cookie);

        using var activeResponse =
            await replayClient.SendAsync(beforeLogout);

        Assert.Equal(
            HttpStatusCode.OK,
            activeResponse.StatusCode);

        var token = await ReadAntiForgeryTokenAsync(
            client, DashboardPath);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            });

        using var logout =
            await client.PostAsync(LogoutPath, form);

        AssertRedirect(client, logout, LoginPath);

        using var afterLogout =
            new HttpRequestMessage(HttpMethod.Get, DashboardPath);

        afterLogout.Headers.TryAddWithoutValidation(
            "Cookie", cookie);

        using var revokedResponse =
            await replayClient.SendAsync(afterLogout);

        AssertRedirect(
            replayClient, revokedResponse, LoginPath);
    }

    // NFR-02: Cookie security and response cache protection.
    [Fact]
    public async Task Authentication_ShouldProtectCookiesAndCache()
    {
        using var client = CreateClient();

        using var loginPage = await client.GetAsync(LoginPath);

        Assert.Equal(HttpStatusCode.OK, loginPage.StatusCode);
        Assert.True(loginPage.Headers.CacheControl?.NoStore == true);

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        var attributes = ReadAuthenticationCookie(login)
            .Split(';', StringSplitOptions.TrimEntries)
            .Skip(1)
            .ToArray();

        Assert.Contains(attributes, x =>
            x.Equals(
                "secure", StringComparison.OrdinalIgnoreCase));

        Assert.Contains(attributes, x =>
            x.Equals(
                "httponly", StringComparison.OrdinalIgnoreCase));

        Assert.Contains(attributes, x =>
            x.Equals(
                "samesite=lax", StringComparison.OrdinalIgnoreCase));

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);

        Assert.True(
            dashboard.Headers.CacheControl?.NoStore == true);
    }

    // SEC-13: Persisted passwords must be salted hashes.
    [Fact]
    public async Task PasswordStorage_ShouldContainDistinctSaltedHashes()
    {
        await using var scope = _factory.Services.CreateAsyncScope();

        var database = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var hasher = scope.ServiceProvider
            .GetRequiredService<IPasswordHasher<UserAccount>>();

        var accounts = await database.UserAccounts
            .AsNoTracking()
            .ToListAsync();

        Assert.Equal(4, accounts.Count);

        Assert.Equal(
            accounts.Count,
            accounts.Select(x => x.PasswordHash).Distinct().Count());

        foreach (var account in accounts)
        {
            Assert.False(
                account.PasswordHash == TestPassword,
                "Plaintext password found in account storage.");

            Assert.Equal(
                PasswordVerificationResult.Success,
                hasher.VerifyHashedPassword(
                    account,
                    account.PasswordHash,
                    TestPassword));
        }

        var databaseContent = Encoding.UTF8.GetString(
            await File.ReadAllBytesAsync(_databasePath));

        Assert.False(
            databaseContent.Contains(
                TestPassword, StringComparison.Ordinal),
            "Plaintext test password found in SQLite storage.");
    }

    // SEC-14: Authentication secrets must not appear in
    // ordinary HTML responses or captured application logs.
    [Fact]
    public async Task Authentication_ShouldNotExposeSecrets()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);

        using var invalidClient = CreateClient();

        const string wrongPassword =
            "Synthetic-Invalid-Secret!42";

        using var rejected = await LoginAsync(
            invalidClient, "requester-test", wrongPassword);

        Assert.Equal(HttpStatusCode.OK, rejected.StatusCode);

        await using var scope = _factory.Services.CreateAsyncScope();

        var database = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var hashes = await database.UserAccounts
            .Select(x => x.PasswordHash)
            .ToListAsync();

        var cookie = ReadAuthenticationCookie(login)
            .Split(';', 2)[0];

        var cookieValue = cookie[(cookie.IndexOf('=') + 1)..];

        var secrets = hashes
            .Append(TestPassword)
            .Append(wrongPassword)
            .Append(cookieValue)
            .ToArray();

        var dashboardHtml =
            await dashboard.Content.ReadAsStringAsync();

        var rejectedHtml =
            await rejected.Content.ReadAsStringAsync();

        Assert.NotEmpty(_logs.Messages);

        foreach (var secret in secrets)
        {
            Assert.False(
                dashboardHtml.Contains(
                    secret, StringComparison.Ordinal),
                "Authentication secret exposed in protected HTML.");

            Assert.False(
                rejectedHtml.Contains(
                    secret, StringComparison.Ordinal),
                "Authentication secret exposed in login HTML.");

            Assert.False(
                _logs.Messages.Any(x =>
                    x.Contains(
                        secret, StringComparison.Ordinal)),
                "Authentication secret exposed in application logs.");
        }
    }

    // US-01: Provisioned local accounts are usable.
    [Fact]
    public async Task ProvisionedAccount_ShouldAuthenticateAndRejectDuplicate()
    {
        const string userName = "provisioned-test";

        await using (var scope =
            _factory.Services.CreateAsyncScope())
        {
            var provisioner = scope.ServiceProvider
                .GetRequiredService<LocalAccountProvisioner>();

            Assert.True(await provisioner.CreateAsync(
                userName,
                "Provisioned Test Account",
                OperationalRoles.Requester,
                TestPassword));

            Assert.False(await provisioner.CreateAsync(
                userName.ToUpperInvariant(),
                "Duplicate Account",
                OperationalRoles.Coordinator,
                "Different-Synthetic-Password!42"));

            var database = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var account = await database.UserAccounts
                .AsNoTracking()
                .SingleAsync(x => x.UserName == userName);

            Assert.False(
                account.PasswordHash == TestPassword,
                "Plaintext password found in provisioned account.");

            Assert.True(account.IsActive);

            Assert.Equal(
                OperationalRoles.Requester, account.Role);
        }

        using var client = CreateClient();

        using var login = await LoginAsync(
            client, userName, TestPassword);

        AssertRedirect(client, login, DashboardPath);

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    // NFR-02: GET must not revoke the active session.
    [Fact]
    public async Task Logout_GetRequest_ShouldNotTerminateSession()
    {
        using var client = CreateClient();

        using var login = await LoginAsync(
            client, "requester-test", TestPassword);

        AssertRedirect(client, login, DashboardPath);

        using var logout = await client.GetAsync(LogoutPath);

        AssertRedirect(client, logout, DashboardPath);

        using var dashboard = await client.GetAsync(DashboardPath);

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
    }

    public void Dispose()
    {
        _factory.Dispose();

        foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
        {
            var path = _databasePath + suffix;

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
