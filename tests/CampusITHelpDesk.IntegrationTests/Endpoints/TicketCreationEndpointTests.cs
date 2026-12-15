using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

public sealed class TicketCreationEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Route = "/Tickets/Create";
    private const string Password = "Synthetic-Ticket-Test!42";

    private const string Requester = "requester-creation-test";

    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-creation-endpoint-{Guid.NewGuid():N}.db");

    private readonly Func<WebApplicationFactory<Program>> _startHost;
    private WebApplicationFactory<Program> _factory;

    public TicketCreationEndpointTests(
        WebApplicationFactory<Program> factory)
    {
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
            var prefix = $"Authentication:BootstrapAccounts:{i}";

            configuration[$"{prefix}:UserName"] =
                roles[i].ToLowerInvariant() + "-creation-test";

            configuration[$"{prefix}:Role"] = roles[i];

            configuration[$"{prefix}:PasswordHash"] =
                hasher.HashPassword(new object(), Password);

            configuration[$"{prefix}:IsActive"] = "true";
        }

        _startHost = () => factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(configuration);
            });
        });
        _factory = _startHost();
    }

    private HttpClient CreateClient() =>
        _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });

    private static async Task<string> GetTokenAsync(
        HttpClient client,
        string path)
    {
        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*" +
            "value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);

        Assert.True(token.Success);

        return WebUtility.HtmlDecode(token.Groups[1].Value);
    }

    private static async Task SignInAsync(
        HttpClient client,
        string userName)
    {
        var token = await GetTokenAsync(client, "/Account/Login");

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = Password,
                ["__RequestVerificationToken"] = token
            });

        using var response = await client.PostAsync(
            "/Account/Login", form);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Dashboard",
            response.Headers.Location!.OriginalString);
    }

    private static Dictionary<string, string> ValidFields(
        string token) =>
        new()
        {
            ["Input.Title"] = "  Network issue  ",
            ["Input.Description"] =
                "  Unable to connect to the campus network.  ",
            ["Input.Location"] = "  Engineering Building  ",
            ["Input.Category"] = "NetworkAndConnectivity",
            ["Input.Impact"] = "TeachingOrServiceDisruption",
            ["__RequestVerificationToken"] = token
        };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client,
        IEnumerable<KeyValuePair<string, string>> fields)
    {
        using var form = new FormUrlEncodedContent(fields);

        return await client.PostAsync(Route, form);
    }

    private async Task AssertNoTicketsAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var database = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        Assert.Empty(await database.Tickets.ToListAsync());

        Assert.Empty(
            await database.TicketHistoryEntries.ToListAsync());
    }

    [Fact]
    public async Task ValidSubmission_ShouldUseAuthenticatedOwnerAndDefaults()
    {
        using var client = CreateClient();

        await SignInAsync(client, Requester);

        Guid requesterId;
        Guid otherAccountId;

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            requesterId = await database.UserAccounts
                .Where(x => x.UserName == Requester)
                .Select(x => x.Id)
                .SingleAsync();

            otherAccountId = await database.UserAccounts
                .Where(x => x.Role == OperationalRoles.Coordinator)
                .Select(x => x.Id)
                .SingleAsync();
        }

        using (var dashboard = await client.GetAsync("/Dashboard"))
        {
            Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);

            Assert.Contains(
                Route,
                await dashboard.Content.ReadAsStringAsync());
        }

        var confirmations = new List<string>();
        var before = DateTimeOffset.UtcNow;

        for (var i = 0; i < 2; i++)
        {
            var token = await GetTokenAsync(client, Route);
            var fields = ValidFields(token);

            // Attempt to overpost server-owned ticket attributes.
            fields["Input.RequesterId"] = otherAccountId.ToString();
            fields["RequesterId"] = otherAccountId.ToString();
            fields["Input.Status"] = "Closed";
            fields["Input.Priority"] = "Critical";
            fields["Input.TechnicianId"] = otherAccountId.ToString();
            fields["Input.Version"] = Guid.Empty.ToString();

            using var response = await PostAsync(client, fields);

            Assert.Equal(
                HttpStatusCode.Redirect, response.StatusCode);

            Assert.Contains(
                "/Dashboard",
                response.Headers.Location!.OriginalString);

            using var dashboard = await client.GetAsync("/Dashboard");

            var html = await dashboard.Content.ReadAsStringAsync();

            Assert.Contains("Ticket submitted successfully", html);

            confirmations.Add(html);
        }

        var after = DateTimeOffset.UtcNow;

        // Refreshing the destination must not create another ticket.
        using (var refreshed = await client.GetAsync("/Dashboard"))
        {
            Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        }

        using var verification = _factory.Services.CreateScope();

        var db = verification.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var tickets = await db.Tickets.AsNoTracking().ToListAsync();
        var histories = await db.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal(2, tickets.Count);
        Assert.Equal(2, histories.Count);

        Assert.NotEqual(tickets[0].Id, tickets[1].Id);

        foreach (var ticket in tickets)
        {
            Assert.NotEqual(Guid.Empty, ticket.Id);
            Assert.NotEqual(Guid.Empty, ticket.Version);

            Assert.Equal(requesterId, ticket.RequesterId);
            Assert.Equal("Network issue", ticket.Title);

            Assert.Equal(
                "Unable to connect to the campus network.",
                ticket.Description);

            Assert.Equal(
                "Engineering Building", ticket.Location);

            Assert.Equal(
                TicketCategory.NetworkAndConnectivity,
                ticket.Category);

            Assert.Equal(
                TicketImpact.TeachingOrServiceDisruption,
                ticket.Impact);

            Assert.Equal(TicketStatus.Open, ticket.Status);
            Assert.Equal(TicketPriority.Medium, ticket.Priority);

            Assert.Null(ticket.TechnicianId);
            Assert.Null(ticket.InitialResponseAtUtc);
            Assert.Null(ticket.ResolutionNote);
            Assert.Null(ticket.LatestResolvedAtUtc);
            Assert.Null(ticket.ClosedAtUtc);

            Assert.Equal(
                TimeSpan.Zero, ticket.CreatedAtUtc.Offset);

            Assert.InRange(ticket.CreatedAtUtc, before, after);

            Assert.Equal(
                ticket.CreatedAtUtc.AddHours(12),
                ticket.ResponseDeadlineUtc);

            var history = Assert.Single(
                histories, x => x.TicketId == ticket.Id);

            Assert.Equal(requesterId, history.ActorId);
            Assert.Equal("CreateTicket", history.OperationType);
            Assert.Equal(ticket.CreatedAtUtc, history.TimestampUtc);

            Assert.Contains(
                ticket.Id.ToString(),
                string.Join("\n", confirmations));
        }
    }

    [Trait("Reliability", "REL-01")]
    [Theory]
    [InlineData("title")]
    [InlineData("title-missing")]
    [InlineData("description")]
    [InlineData("location")]
    [InlineData("category-missing")]
    [InlineData("category-unsupported")]
    [InlineData("impact-missing")]
    [InlineData("impact-unsupported")]
    [InlineData("category-duplicate")]
    [InlineData("impact-duplicate")]
    public async Task InvalidInput_ShouldRejectWithoutPersistence(
        string variant)
    {
        using var client = CreateClient();

        await SignInAsync(client, Requester);

        var fields = ValidFields(
            await GetTokenAsync(client, Route));

        switch (variant)
        {
            case "title":
                fields["Input.Title"] = "abcd";
                break;
            case "title-missing":
                fields.Remove("Input.Title");
                break;
            case "description":
                fields["Input.Description"] = new string('x', 19);
                break;
            case "location":
                fields["Input.Location"] = "   ";
                break;
            case "category-missing":
                fields.Remove("Input.Category");
                break;
            case "category-unsupported":
                fields["Input.Category"] = "999";
                break;
            case "impact-missing":
                fields.Remove("Input.Impact");
                break;
            case "impact-unsupported":
                fields["Input.Impact"] = "999";
                break;
        }

        var submitted = fields.ToList();

        if (variant == "category-duplicate")
        {
            submitted.Add(new KeyValuePair<string, string>(
                "Input.Category", "AccountAndAccess"));
        }

        if (variant == "impact-duplicate")
        {
            submitted.Add(new KeyValuePair<string, string>(
                "Input.Impact", "Individual"));
        }

        using var response = await PostAsync(client, submitted);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        Assert.Contains(
            "validation-summary-errors",
            await response.Content.ReadAsStringAsync());

        await AssertNoTicketsAsync();
    }

    [Theory]
    [InlineData(null, 302)]
    [InlineData("technician-creation-test", 403)]
    [InlineData("coordinator-creation-test", 403)]
    public async Task UnauthorizedActor_ShouldBeDeniedOnGetAndPost(
        string? userName,
        int expectedStatus)
    {
        using var client = CreateClient();

        if (userName is not null)
        {
            await SignInAsync(client, userName);
        }

        using var page = await client.GetAsync(Route);

        Assert.Equal(expectedStatus, (int)page.StatusCode);

        var token = await GetTokenAsync(
            client,
            userName is null ? "/Account/Login" : "/Dashboard");

        using var response = await PostAsync(
            client, ValidFields(token));

        Assert.Equal(expectedStatus, (int)response.StatusCode);

        if (expectedStatus == 302)
        {
            Assert.Contains(
                "/Account/Login",
                response.Headers.Location!.OriginalString);
        }

        await AssertNoTicketsAsync();
    }

    [Theory]
    [InlineData("deactivated")]
    [InlineData("revoked")]
    public async Task InvalidatedSession_ShouldRejectSubmission(
        string variant)
    {
        using var client = CreateClient();

        await SignInAsync(client, Requester);

        var token = await GetTokenAsync(client, Route);

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var account = await database.UserAccounts
                .SingleAsync(x => x.UserName == Requester);

            if (variant == "deactivated")
            {
                account.IsActive = false;
                await database.SaveChangesAsync();
            }
            else
            {
                await database.AuthenticationSessions
                    .Where(x => x.AccountId == account.Id)
                    .ExecuteDeleteAsync();
            }
        }

        using var response = await PostAsync(
            client, ValidFields(token));

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.OriginalString);

        await AssertNoTicketsAsync();
    }

    // SEC-12 covers both an absent field and a present but invalid token.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task MissingOrInvalidAntiforgeryToken_ShouldRejectSubmission(
        bool includeInvalidToken)
    {
        using var client = CreateClient();

        await SignInAsync(client, Requester);

        var fields = ValidFields(
            await GetTokenAsync(client, Route));

        if (includeInvalidToken)
        {
            fields["__RequestVerificationToken"] = "invalid-token";
        }
        else
        {
            fields.Remove("__RequestVerificationToken");
        }

        using var response = await PostAsync(client, fields);

        Assert.Equal(
            HttpStatusCode.BadRequest, response.StatusCode);

        await AssertNoTicketsAsync();
    }

    [Fact]
    public async Task HistoryFailure_ShouldReturnSafeErrorAndRollBack()
    {
        using var client = CreateClient();

        await SignInAsync(client, Requester);

        var token = await GetTokenAsync(client, Route);

        using (var scope = _factory.Services.CreateScope())
        {
            var database = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            await database.Database.ExecuteSqlRawAsync("""
                CREATE TRIGGER RejectEndpointHistory
                BEFORE INSERT ON TicketHistoryEntries
                BEGIN
                    SELECT RAISE(ABORT, 'Synthetic history failure');
                END;
                """);
        }

        using var response = await PostAsync(
            client, ValidFields(token));

        Assert.Equal(
            HttpStatusCode.InternalServerError,
            response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains(
            "The ticket could not be saved.", html);

        Assert.DoesNotContain(
            "Synthetic history failure", html);

        await AssertNoTicketsAsync();
    }

    [Trait("Reliability", "REL-08")]
    [Theory]
    [MemberData(nameof(Reliability.Runs), MemberType = typeof(Reliability))]
    public async Task Restart_ShouldRetainCommittedTicketAndHistory(int run)
    {
        var title = $"Campus network issue {run}";
        using (var client = CreateClient())
        {
            await SignInAsync(client, Requester);
            var fields = ValidFields(await GetTokenAsync(client, Route));
            fields["Input.Title"] = title;
            using var created = await PostAsync(client, fields);
            Assert.Equal(HttpStatusCode.Redirect, created.StatusCode);
        }

        async Task<(Guid Id, string State)> ReadCommittedAsync()
        {
            using var scope = _factory.Services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var ticket = await db.Tickets.AsNoTracking().SingleAsync();
            var entry = await db.TicketHistoryEntries.AsNoTracking().SingleAsync();
            var owner = await db.UserAccounts.SingleAsync(x => x.UserName == Requester);
            Assert.Equal(owner.Id, ticket.RequesterId);
            Assert.Equal(title, ticket.Title);
            Assert.NotEqual(Guid.Empty, ticket.Id);
            Assert.NotEqual(Guid.Empty, ticket.Version);
            Assert.Equal(TicketStatus.Open, ticket.Status);
            Assert.Null(ticket.TechnicianId);
            Assert.Equal(TicketPriority.Medium, ticket.Priority);
            Assert.Equal(TicketCategory.NetworkAndConnectivity, ticket.Category);
            Assert.Equal(ticket.CreatedAtUtc.AddHours(12), ticket.ResponseDeadlineUtc);
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(owner.Id, entry.ActorId);
            Assert.Equal("CreateTicket", entry.OperationType);
            Assert.Equal(ticket.CreatedAtUtc, entry.TimestampUtc);
            return (ticket.Id, JsonSerializer.Serialize(new { ticket, entry }));
        }

        var before = await ReadCommittedAsync();
        await _factory.DisposeAsync();
        _factory = _startHost();

        using var restarted = CreateClient();
        await SignInAsync(restarted, Requester);
        using var response = await restarted.GetAsync($"/Tickets/Details/{before.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var html = await response.Content.ReadAsStringAsync();
        Assert.Contains(title, html);
        Assert.Contains(before.Id.ToString(), html);
        Assert.Contains("Ticket history", html);
        Assert.Equal(before, await ReadCommittedAsync());
    }

    public void Dispose()
    {
        _factory.Dispose();

        // Delete only this test's isolated database.
        foreach (var suffix in new[]
        {
            "", "-wal", "-shm", "-journal"
        })
        {
            var path = _databasePath + suffix;

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
