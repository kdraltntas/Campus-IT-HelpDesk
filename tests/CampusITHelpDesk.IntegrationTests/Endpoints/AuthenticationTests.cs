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

    private readonly string _databasePath;
    private readonly WebApplicationFactory<Program> _factory;

    public AuthenticationTests(WebApplicationFactory<Program> factory)
    {
        _databasePath = Path.Combine(
            Path.GetTempPath(),
            $"cihd-auth-{Guid.NewGuid():N}.db");

        var configuration = new Dictionary<string, string?>
        {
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

        var html = await response.Content.ReadAsStringAsync();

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
    [InlineData("requester-test", "Incorrect-Test-Password")]
    [InlineData("unknown-test", TestPassword)]
    [InlineData("inactive-test", TestPassword)]
    public async Task Login_InvalidOrInactiveAccount_ShouldDenyAccess(
        string userName,
        string password)
    {
        using var client = CreateClient();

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
