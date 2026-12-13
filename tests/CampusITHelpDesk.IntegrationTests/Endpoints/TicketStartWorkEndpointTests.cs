using System.Net;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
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

public sealed class TicketStartWorkEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-StartWork-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-start-work-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;
    private readonly DateTimeOffset now = DateTimeOffset.UtcNow;

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    public TicketStartWorkEndpointTests(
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
            ("technician-two", OperationalRoles.Technician),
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
            builder.ConfigureServices(services =>
                services.AddSingleton<TimeProvider>(new FixedTimeProvider(now)));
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

    private static string StartRoute(Guid id) =>
        $"/Tickets/StartWork/{id}";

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
        TicketStatus status = TicketStatus.Assigned)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName,
            account => account.Id);

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Start-work workflow test ticket",
                "Synthetic campus connectivity request.",
                "Engineering laboratory",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            accounts["requester"],
            now.AddHours(-2));

        await new TicketCreationStore(db).SaveCreatedAsync(ticket);

        // Seed synthetic lifecycle states without implementing
        // or executing future lifecycle commands.
        if (status != TicketStatus.Open)
        {
            var current = await db.UserAccounts.SingleAsync(
                x => x.Id == accounts["technician"]);

            var history = ticket.AssignTechnician(
                current, accounts["coordinator"],
                ticket.CreatedAtUtc.AddMinutes(10));

            db.TicketHistoryEntries.AddRange(history);

            var entry = db.Entry(ticket);
            entry.Property(x => x.Status).CurrentValue = status;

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

    private static void AssertLoginRedirect(
        HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.OriginalString);
    }

    private async Task<Guid> AccountIdAsync(string userName)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        return await db.UserAccounts
            .Where(x => x.UserName == userName)
            .Select(x => x.Id)
            .SingleAsync();
    }

    private async Task DeactivateAsync(string userName)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var account = await db.UserAccounts.SingleAsync(
            x => x.UserName == userName);

        account.IsActive = false;
        await db.SaveChangesAsync();
    }

    private async Task SetAccountStateAsync(
        string userName, bool active, string? role = null)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var account = await db.UserAccounts.SingleAsync(
            x => x.UserName == userName);

        account.IsActive = active;

        if (role is not null)
        {
            account.Role = role;
        }

        await db.SaveChangesAsync();
    }

    private async Task<Ticket> ReadTicketAsync(Guid id)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        return await db.Tickets.AsNoTracking()
            .SingleAsync(x => x.Id == id);
    }

    private static Dictionary<string, string> Fields(string token, Guid version) => new()
    {
        ["ExpectedVersion"] = version.ToString(),
        ["__RequestVerificationToken"] = token
    };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client, Guid id, IEnumerable<KeyValuePair<string, string>> fields)
    {
        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(StartRoute(id), form);
    }

    [Fact]
    public async Task AssignedTechnician_ShouldStartWorkAndIgnoreOverposting()
    {
        using var technician = CreateClient();
        using var requester = CreateClient();
        var seed = await SeedAsync();
        var actorId = await AccountIdAsync("technician");
        await SignInAsync(technician, "technician");
        await SignInAsync(requester, "requester");
        var details = await GetPageAsync(technician, DetailsRoute(seed.TicketId));
        Assert.Contains(StartRoute(seed.TicketId), details);
        Assert.DoesNotContain(StartRoute(seed.TicketId),
            await GetPageAsync(requester, DetailsRoute(seed.TicketId)));

        using var get = await technician.GetAsync(StartRoute(seed.TicketId));
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.True(get.Headers.CacheControl?.NoStore == true);
        var html = await get.Content.ReadAsStringAsync();
        Assert.Equal(seed.Version, Guid.Parse(InputValue(html, "ExpectedVersion")));
        var fields = Fields(Token(html), seed.Version);
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TicketId"] = Guid.NewGuid().ToString();
        fields["ActorId"] = seed.CoordinatorId.ToString();
        fields["TechnicianId"] = seed.RequesterId.ToString();
        fields["Status"] = "Closed";
        fields["Priority"] = "Critical";
        fields["InitialResponseAtUtc"] = now.AddDays(-10).ToString("O");
        fields["ResponseDeadlineUtc"] = now.AddDays(10).ToString("O");
        using var post = await PostAsync(technician, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        Assert.Contains(DetailsRoute(seed.TicketId), post.Headers.Location!.OriginalString);
        var saved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.Equal<DateTimeOffset?>(now, saved.InitialResponseAtUtc);
        Assert.Equal(seed.Deadline, saved.ResponseDeadlineUtc);
        Assert.Equal<Guid?>(actorId, saved.TechnicianId);
        Assert.Equal(seed.RequesterId, saved.RequesterId);
        Assert.Equal(TicketPriority.Medium, saved.Priority);
        Assert.NotEqual(seed.Version, saved.Version);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var history = await db.TicketHistoryEntries.AsNoTracking()
                .Where(x => x.TicketId == seed.TicketId).ToListAsync();
            Assert.Equal(4, history.Count);
            var entry = Assert.Single(history, x => x.OperationType == "StartWork");
            Assert.Equal(actorId, entry.ActorId);
            Assert.Equal(now, entry.TimestampUtc);
            Assert.Equal("Assigned", entry.PreviousValue);
            Assert.Equal("InProgress", entry.NewValue);
        }
        var updated = await GetPageAsync(requester, DetailsRoute(seed.TicketId));
        Assert.Contains("In Progress", updated);
        Assert.Contains("On Time", updated);
        Assert.Contains("StartWork", updated);
        Assert.DoesNotContain(StartRoute(seed.TicketId),
            await GetPageAsync(technician, DetailsRoute(seed.TicketId)));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("requester")]
    [InlineData("coordinator")]
    [InlineData("technician-two")]
    public async Task UnauthorizedActor_ShouldNotAccessOrModify(string? userName)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        var token = Token(await GetPageAsync(client, "/Account/Login"));
        if (userName is not null)
        {
            await SignInAsync(client, userName);
            token = Token(await GetPageAsync(client, "/Dashboard"));
        }
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(StartRoute(seed.TicketId));
        using var post = await PostAsync(client, seed.TicketId, Fields(token, seed.Version));
        if (userName is null)
        {
            AssertLoginRedirect(get);
            AssertLoginRedirect(post);
        }
        else
        {
            var expected = userName == "technician-two" ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden;
            Assert.Equal(expected, get.StatusCode);
            Assert.Equal(expected, post.StatusCode);
        }
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public async Task InvalidLifecycle_ShouldNotMutate(TicketStatus status)
    {
        using var client = CreateClient();
        var seed = await SeedAsync(status);
        await SignInAsync(client, "technician");
        var token = Token(await GetPageAsync(client, "/Dashboard"));
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(StartRoute(seed.TicketId));
        using var post = await PostAsync(client, seed.TicketId, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(status == TicketStatus.Open ? HttpStatusCode.NotFound : HttpStatusCode.Conflict,
            post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("malformed")]
    [InlineData("empty")]
    [InlineData("duplicate")]
    public async Task InvalidVersion_ShouldNotMutate(string scenario)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, StartRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        if (scenario == "missing") fields.Remove("ExpectedVersion");
        if (scenario == "malformed") fields["ExpectedVersion"] = "invalid-guid";
        if (scenario == "empty") fields["ExpectedVersion"] = Guid.Empty.ToString();
        var submitted = fields.ToList();
        if (scenario == "duplicate") submitted.Add(new("ExpectedVersion", seed.Version.ToString()));
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, submitted);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingAntiforgeryToken_ShouldReject()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, StartRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task StaleForm_ShouldNotOverwriteFirstResponse()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, StartRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        using var first = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        var before = await SnapshotAsync();
        using var stale = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AccountChangeAfterFormLoad_ShouldReject(bool roleChange)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, StartRoute(seed.TicketId));
        if (roleChange) await SetAccountStateAsync("technician", true, OperationalRoles.Requester);
        else await DeactivateAsync("technician");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, Fields(Token(html), seed.Version));
        AssertLoginRedirect(post);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task ReassignmentAfterFormLoad_ShouldRejectFormerAssignee()
    {
        using var former = CreateClient();
        using var replacement = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(former, "technician");
        var html = await GetPageAsync(former, StartRoute(seed.TicketId));
        var replacementId = await AccountIdAsync("technician-two");
        using (var scope = factory.Services.CreateScope())
        {
            var reassignment = scope.ServiceProvider.GetRequiredService<TicketReassignmentService>();
            var coordinator = new AuthorizationActor(seed.CoordinatorId, OperationalRoles.Coordinator, true, true);
            Assert.Equal(TicketAssignmentOutcome.Success, await reassignment.ReassignAsync(
                coordinator, seed.TicketId, replacementId, seed.Version));
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(former, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
        await SignInAsync(replacement, "technician-two");
        var newForm = await GetPageAsync(replacement, StartRoute(seed.TicketId));
        Assert.NotEqual(seed.Version, Guid.Parse(InputValue(newForm, "ExpectedVersion")));
    }

    [Fact]
    public async Task MissingTicket_ShouldNotDiscloseOrMutate()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var token = Token(await GetPageAsync(client, StartRoute(seed.TicketId)));
        var missing = Guid.NewGuid();
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(StartRoute(missing));
        using var post = await PostAsync(client, missing, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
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
