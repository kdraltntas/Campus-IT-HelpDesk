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

public sealed class TicketClassificationEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Classification-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-classification-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;

    public TicketClassificationEndpointTests(
        WebApplicationFactory<Program> baseFactory)
    {
        var configuration = new Dictionary<string, string?>
        {
            ["AutomaticClosure:Enabled"] = "false",
            ["ConnectionStrings:CampusITHelpDesk"] =
                $"Data Source={databasePath};Pooling=False"
        };

        var accounts = new[]
        {
            ("requester", OperationalRoles.Requester),
            ("technician", OperationalRoles.Technician),
            ("coordinator", OperationalRoles.Coordinator)
        };

        var hasher = new PasswordHasher<object>();

        for (var i = 0; i < accounts.Length; i++)
        {
            var prefix = $"Authentication:BootstrapAccounts:{i}";

            configuration[$"{prefix}:UserName"] = accounts[i].Item1;
            configuration[$"{prefix}:DisplayName"] = accounts[i].Item1;
            configuration[$"{prefix}:Role"] = accounts[i].Item2;
            configuration[$"{prefix}:PasswordHash"] =
                hasher.HashPassword(new object(), Password);
            configuration[$"{prefix}:IsActive"] = "true";
        }

        factory = baseFactory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(configuration);
            });
        });
    }

    private HttpClient CreateClient() =>
        factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"),
            AllowAutoRedirect = false,
            HandleCookies = true
        });

    private static string ClassifyRoute(Guid id) =>
        $"/Tickets/Classify/{id}";

    private static string DetailsRoute(Guid id) =>
        $"/Tickets/Details/{id}";

    private static string InputValue(string html, string name)
    {
        var input = Regex.Match(
            html,
            $@"<input\b[^>]*\bname=""{Regex.Escape(name)}""[^>]*>",
            RegexOptions.IgnoreCase);

        Assert.True(input.Success, $"Missing input: {name}");

        var value = Regex.Match(
            input.Value,
            @"\bvalue=""([^""]*)""",
            RegexOptions.IgnoreCase);

        Assert.True(value.Success, $"Missing input value: {name}");

        return WebUtility.HtmlDecode(value.Groups[1].Value);
    }

    private static string Token(string html) =>
        InputValue(html, "__RequestVerificationToken");

    private static async Task<string> GetPageAsync(
        HttpClient client, string route)
    {
        using var response = await client.GetAsync(route);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        return await response.Content.ReadAsStringAsync();
    }

    private static async Task SignInAsync(
        HttpClient client, string userName)
    {
        var html = await GetPageAsync(client, "/Account/Login");

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = Password,
                ["__RequestVerificationToken"] = Token(html)
            });

        using var response = await client.PostAsync(
            "/Account/Login", form);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            "/Dashboard",
            response.Headers.Location!.OriginalString);
    }

    private sealed record Seed(
        Guid TicketId,
        Guid Version,
        Guid RequesterId,
        Guid CoordinatorId,
        DateTimeOffset Deadline);

    private async Task<Seed> SeedAsync(
        TicketStatus status = TicketStatus.Open)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName,
            account => account.Id);

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Classification workflow test ticket",
                "Synthetic campus connectivity request.",
                "Engineering laboratory",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            accounts["requester"],
            DateTimeOffset.UtcNow.AddHours(-2));

        await new TicketCreationStore(db).SaveCreatedAsync(ticket);

        // Seed synthetic lifecycle states without implementing
        // or executing future lifecycle commands.
        if (status != TicketStatus.Open)
        {
            var entry = db.Entry(ticket);

            entry.Property(x => x.Status).CurrentValue = status;

            entry.Property(x => x.TechnicianId).CurrentValue =
                accounts["technician"];

            if (status is TicketStatus.InProgress
                or TicketStatus.Resolved or TicketStatus.Closed)
            {
                entry.Property(x => x.InitialResponseAtUtc)
                    .CurrentValue = ticket.CreatedAtUtc.AddMinutes(30);
            }

            if (status is TicketStatus.Resolved or TicketStatus.Closed)
            {
                entry.Property(x => x.ResolutionNote)
                    .CurrentValue = "Synthetic resolution.";

                entry.Property(x => x.LatestResolvedAtUtc)
                    .CurrentValue = ticket.CreatedAtUtc.AddHours(1);
            }

            if (status == TicketStatus.Closed)
            {
                entry.Property(x => x.ClosedAtUtc)
                    .CurrentValue = ticket.CreatedAtUtc.AddMinutes(90);
            }

            await db.SaveChangesAsync();
        }

        return new Seed(
            ticket.Id,
            ticket.Version,
            ticket.RequesterId,
            accounts["coordinator"],
            ticket.ResponseDeadlineUtc);
    }

    private async Task<string> SnapshotAsync()
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        return JsonSerializer.Serialize(new
        {
            Tickets = await db.Tickets.AsNoTracking()
                .OrderBy(x => x.Id).ToListAsync(),

            History = await db.TicketHistoryEntries.AsNoTracking()
                .OrderBy(x => x.Id).ToListAsync()
        });
    }

    private static Dictionary<string, string> Fields(
        string token, Guid version) =>
        new()
        {
            ["Category"] = ((int)TicketCategory.AccountAndAccess).ToString(),
            ["Priority"] = ((int)TicketPriority.Critical).ToString(),
            ["ExpectedVersion"] = version.ToString(),
            ["__RequestVerificationToken"] = token
        };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client,
        Guid id,
        Dictionary<string, string> fields)
    {
        using var form = new FormUrlEncodedContent(fields);

        return await client.PostAsync(ClassifyRoute(id), form);
    }

    private static void AssertLoginRedirect(
        HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task ValidSubmission_ShouldPersistClassificationAndAudit()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var details = await GetPageAsync(
            client, DetailsRoute(seed.TicketId));

        Assert.Contains(ClassifyRoute(seed.TicketId), details);

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        Assert.Contains("Classify ticket", html);
        Assert.Contains("Save classification", html);
        Assert.Contains("Network &amp; Connectivity", html);

        Assert.Equal(
            seed.Version,
            Guid.Parse(InputValue(html, "ExpectedVersion")));

        var fields = Fields(Token(html), seed.Version);

        // Attempt to overpost unrelated ticket and actor fields.
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TicketId"] = Guid.NewGuid().ToString();
        fields["ActorId"] = seed.RequesterId.ToString();
        fields["RequesterId"] = Guid.NewGuid().ToString();
        fields["TechnicianId"] = Guid.NewGuid().ToString();
        fields["Status"] = "Closed";
        fields["ResponseDeadlineUtc"] =
            DateTimeOffset.UtcNow.AddDays(10).ToString("O");

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            DetailsRoute(seed.TicketId),
            response.Headers.Location!.OriginalString);

        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var ticket = await db.Tickets.AsNoTracking().SingleAsync();

        Assert.Equal(seed.TicketId, ticket.Id);
        Assert.Equal(seed.RequesterId, ticket.RequesterId);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Null(ticket.TechnicianId);
        Assert.Equal(TicketImpact.MultipleUsers, ticket.Impact);
        Assert.Equal(ticket.CreatedAtUtc.AddMinutes(30), ticket.ResponseDeadlineUtc);
        Assert.Equal(TicketCategory.AccountAndAccess, ticket.Category);
        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.NotEqual(seed.Version, ticket.Version);

        var history = await db.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal(4, history.Count);

        var category = Assert.Single(history,
            x => x.OperationType == "ModifyCategory");

        var priority = Assert.Single(history,
            x => x.OperationType == "ModifyPriority");

        Assert.Equal(seed.CoordinatorId, category.ActorId);
        Assert.Equal(seed.CoordinatorId, priority.ActorId);

        Assert.Equal("NetworkAndConnectivity", category.PreviousValue);
        Assert.Equal("AccountAndAccess", category.NewValue);
        Assert.Equal("Medium", priority.PreviousValue);
        Assert.Equal("Critical", priority.NewValue);

        var updated = await GetPageAsync(
            client, DetailsRoute(seed.TicketId));

        Assert.Contains("Account &amp; Access", updated);
        Assert.Contains("Critical", updated);
        Assert.Contains("ModifyCategory", updated);
        Assert.Contains("ModifyPriority", updated);
        Assert.Contains(category.Id.ToString(), updated);
        Assert.Contains(priority.Id.ToString(), updated);

        // The requester can observe the update but cannot classify.
        using var requester = CreateClient();

        await SignInAsync(requester, "requester");

        var requesterDetails = await GetPageAsync(
            requester, DetailsRoute(seed.TicketId));

        Assert.Contains("Critical", requesterDetails);
        Assert.Contains("ModifyPriority", requesterDetails);
        Assert.DoesNotContain(
            ClassifyRoute(seed.TicketId), requesterDetails);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("requester")]
    [InlineData("technician")]
    public async Task UnauthorizedAccess_ShouldRejectGetAndPost(
        string? userName)
    {
        using var client = CreateClient();

        var seed = await SeedAsync(TicketStatus.Assigned);

        var loginHtml = await GetPageAsync(client, "/Account/Login");
        var token = Token(loginHtml);

        if (userName is not null)
        {
            await SignInAsync(client, userName);

            var details = await GetPageAsync(
                client, DetailsRoute(seed.TicketId));

            Assert.DoesNotContain(
                ClassifyRoute(seed.TicketId), details);

            var dashboard = await GetPageAsync(client, "/Dashboard");
            token = Token(dashboard);
        }

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ClassifyRoute(seed.TicketId));

        if (userName is null)
        {
            AssertLoginRedirect(get);
        }
        else
        {
            Assert.Equal(HttpStatusCode.Forbidden, get.StatusCode);
        }

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(token, seed.Version));

        if (userName is null)
        {
            AssertLoginRedirect(post);
        }
        else
        {
            Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("Category", "999")]
    [InlineData("Priority", "999")]
    [InlineData("Category", "")]
    [InlineData("ExpectedVersion", "invalid-version")]
    public async Task InvalidForm_ShouldNotModifyTicket(
        string field, string value)
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version);
        fields[field] = value;

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingAntiforgeryToken_ShouldRejectSubmission()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task StaleForm_ShouldReturnConflictWithoutMutation()
    {
        using var first = CreateClient();
        using var second = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(first, "coordinator");
        await SignInAsync(second, "coordinator");

        var firstHtml = await GetPageAsync(
            first, ClassifyRoute(seed.TicketId));

        var secondHtml = await GetPageAsync(
            second, ClassifyRoute(seed.TicketId));

        using var winner = await PostAsync(
            first,
            seed.TicketId,
            Fields(Token(firstHtml), seed.Version));

        Assert.Equal(HttpStatusCode.Redirect, winner.StatusCode);

        var before = await SnapshotAsync();

        var stale = Fields(Token(secondHtml), seed.Version);
        stale["Priority"] = ((int)TicketPriority.Low).ToString();

        using var response = await PostAsync(
            second, seed.TicketId, stale);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains("The ticket was changed", html);
        Assert.Contains("Reload classification", html);
        Assert.DoesNotContain("Save classification", html);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public async Task IneligibleLifecycle_ShouldRejectClassification(
        TicketStatus status)
    {
        using var client = CreateClient();

        var seed = await SeedAsync(status);

        // A separate eligible ticket supplies a valid authenticated
        // antiforgery token for a forged direct POST.
        var eligible = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var eligibleHtml = await GetPageAsync(
            client, ClassifyRoute(eligible.TicketId));

        var details = await GetPageAsync(
            client, DetailsRoute(seed.TicketId));

        Assert.DoesNotContain(
            ClassifyRoute(seed.TicketId), details);

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ClassifyRoute(seed.TicketId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(eligibleHtml), seed.Version));

        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task DeactivatedCoordinator_ShouldLoseClassificationAccess()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var account = await db.UserAccounts.SingleAsync(
                x => x.Id == seed.CoordinatorId);

            account.IsActive = false;

            await db.SaveChangesAsync();
        }

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ClassifyRoute(seed.TicketId));

        AssertLoginRedirect(get);

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(html), seed.Version));

        AssertLoginRedirect(post);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        var missingId = Guid.NewGuid();
        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ClassifyRoute(missingId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client,
            missingId,
            Fields(Token(html), seed.Version));

        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task UnchangedSubmission_ShouldNotCreateHistory()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ClassifyRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version);

        fields["Category"] =
            ((int)TicketCategory.NetworkAndConnectivity).ToString();

        fields["Priority"] =
            ((int)TicketPriority.Medium).ToString();

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task AssignedTechnicianEscalation_ShouldPersistWithoutCategoryOverpost()
    {
        using var client = CreateClient();
        var seed = await SeedAsync(TicketStatus.Assigned);
        await SignInAsync(client, "technician");
        var route = $"/Tickets/Escalate/{seed.TicketId}";
        var details = await GetPageAsync(client, DetailsRoute(seed.TicketId));
        Assert.Contains(route, details);
        Assert.DoesNotContain(ClassifyRoute(seed.TicketId), details);
        var html = await GetPageAsync(client, route);
        var fields = Fields(Token(html), seed.Version);
        using var form = new FormUrlEncodedContent(fields);
        using var response = await client.PostAsync(route, form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        var ticket = await db.Tickets.AsNoTracking().SingleAsync();
        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.Equal(TicketCategory.NetworkAndConnectivity, ticket.Category);
        Assert.Equal(ticket.CreatedAtUtc.AddMinutes(30), ticket.ResponseDeadlineUtc);
        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.NotEqual(seed.Version, ticket.Version);
        var history = await db.TicketHistoryEntries.ToListAsync();
        Assert.Equal(3, history.Count);
        Assert.All(history.Where(x => x.OperationType != "CreateTicket"), x => Assert.Equal<Guid?>(ticket.TechnicianId, x.ActorId));
        var updated = await GetPageAsync(client, DetailsRoute(seed.TicketId));
        Assert.Contains("ModifyResponseDeadline", updated);
        Assert.Contains("Overdue", updated);
        Assert.DoesNotContain(route, updated);
    }

    [Theory]
    [InlineData("requester")]
    [InlineData("coordinator")]
    public async Task Escalation_WrongRole_ShouldRejectDirectRequest(string userName)
    {
        using var client = CreateClient();
        var seed = await SeedAsync(TicketStatus.Assigned);
        await SignInAsync(client, userName);
        var route = $"/Tickets/Escalate/{seed.TicketId}";
        var before = await SnapshotAsync();
        var html = await GetPageAsync(client, "/Dashboard");
        using var get = await client.GetAsync(route);
        Assert.Equal(HttpStatusCode.Forbidden, get.StatusCode);
        using var form = new FormUrlEncodedContent(Fields(Token(html), seed.Version));
        using var post = await client.PostAsync(route, form);
        Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task Escalation_MissingAntiforgeryToken_ShouldRejectSubmission()
    {
        using var client = CreateClient();
        var seed = await SeedAsync(TicketStatus.Assigned);
        await SignInAsync(client, "technician");
        var route = $"/Tickets/Escalate/{seed.TicketId}";
        var html = await GetPageAsync(client, route);
        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");
        var before = await SnapshotAsync();
        using var form = new FormUrlEncodedContent(fields);
        using var response = await client.PostAsync(route, form);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    public void Dispose()
    {
        factory.Dispose();

        foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
        {
            var path = databasePath + suffix;

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
