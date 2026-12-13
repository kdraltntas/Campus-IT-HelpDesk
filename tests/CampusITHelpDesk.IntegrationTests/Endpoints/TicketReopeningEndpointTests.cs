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

public sealed class TicketReopeningEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Reopening-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-reopening-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;
    private DateTimeOffset now = DateTimeOffset.UtcNow;

    private sealed class FixedTimeProvider(Func<DateTimeOffset> getNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => getNow();
    }

    public TicketReopeningEndpointTests(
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
            ("requester-two", OperationalRoles.Requester),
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
                services.AddSingleton<TimeProvider>(new FixedTimeProvider(() => now)));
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

    private static string ReopenRoute(Guid id) =>
        $"/Tickets/Reopen/{id}";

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
        TicketStatus status = TicketStatus.Resolved)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName,
            account => account.Id);

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Reopening workflow test ticket",
                "Synthetic campus connectivity request.",
                "Engineering laboratory",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            accounts["requester"],
            now.AddHours(-2));

        await new TicketCreationStore(db).SaveCreatedAsync(ticket);

        // Establish the requested precondition through domain operations.
        if (status != TicketStatus.Open)
        {
            var current = await db.UserAccounts.SingleAsync(
                x => x.Id == accounts["technician"]);

            var history = ticket.AssignTechnician(
                current, accounts["coordinator"],
                ticket.CreatedAtUtc.AddMinutes(10));

            db.TicketHistoryEntries.AddRange(history);

            if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
            {
                db.TicketHistoryEntries.AddRange(ticket.StartWork(current, ticket.CreatedAtUtc.AddMinutes(30)));
            }

            if (status is TicketStatus.Resolved or TicketStatus.Closed)
            {
                db.TicketHistoryEntries.AddRange(ticket.Resolve(current, ValidNote, ticket.CreatedAtUtc.AddHours(1)));
            }

            if (status == TicketStatus.Closed)
            {
                var owner = await db.UserAccounts.SingleAsync(x => x.Id == ticket.RequesterId);
                db.TicketHistoryEntries.AddRange(ticket.Close(owner, ticket.CreatedAtUtc.AddMinutes(90)));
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
        return await client.PostAsync(ReopenRoute(id), form);
    }


    private const string ValidNote = "Campus network configuration restored. <script>alert(1)</script>";

    // CIHD-34: reuse this lifecycle fixture's real SQLite store and controlled clock.
    [Theory]
    [InlineData(-1, "Awaiting Response", "On Time")]
    [InlineData(0, "Awaiting Response", "On Time")]
    [InlineData(1, "Overdue", "Late")]
    public async Task ResponseBoundary_RealStartWork_ShouldClassifyAndPreserveOutcome(
        int offsetTicks, string pendingOutcome, string recordedOutcome)
    {
        var seed = await SeedAsync(TicketStatus.Assigned);
        now = seed.Deadline.AddTicks(offsetTicks);
        using var coordinator = CreateClient();
        using var technician = CreateClient();
        await SignInAsync(coordinator, "coordinator");
        await SignInAsync(technician, "technician");
        var detailsRoute = DetailsRoute(seed.TicketId);
        var before = await SnapshotAsync();
        var list = await GetPageAsync(coordinator, "/Tickets");
        Assert.Contains(seed.TicketId.ToString(), list);
        Assert.Contains(">Assigned</td>", list);
        Assert.Contains($">{pendingOutcome}</td>", list);
        var details = await GetPageAsync(coordinator, detailsRoute);
        Assert.Contains(">Assigned</dd>", details);
        Assert.Matches(@"<dd\b[^>]*>\s*" + Regex.Escape(pendingOutcome) + @"\s*</dd>", details);
        Assert.Equal(before, await SnapshotAsync());
        var startRoute = $"/Tickets/StartWork/{seed.TicketId}";
        var formHtml = await GetPageAsync(technician, startRoute);
        Assert.Equal(seed.Version, Guid.Parse(InputValue(formHtml, "ExpectedVersion")));
        using (var form = new FormUrlEncodedContent(Fields(Token(formHtml), seed.Version)))
        using (var response = await technician.PostAsync(startRoute, form))
        {
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
            Assert.Contains(detailsRoute, response.Headers.Location!.OriginalString);
        }
        var saved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.Equal<DateTimeOffset?>(seed.Deadline.AddTicks(offsetTicks), saved.InitialResponseAtUtc);
        Assert.Equal(seed.Deadline, saved.ResponseDeadlineUtc);
        Assert.NotEqual(seed.Version, saved.Version);
        var after = await SnapshotAsync();
        for (var i = 0; i < 2; i++)
        {
            now = now.AddMinutes(30);
            var updatedList = await GetPageAsync(coordinator, "/Tickets");
            Assert.Contains(">In Progress</td>", updatedList);
            Assert.Contains($">{recordedOutcome}</td>", updatedList);
            Assert.DoesNotContain(">Overdue</td>", updatedList);
            var updated = await GetPageAsync(coordinator, detailsRoute);
            Assert.Contains(">In Progress</dd>", updated);
            Assert.Matches(@"<dd\b[^>]*>\s*" + Regex.Escape(recordedOutcome) + @"\s*</dd>", updated);
            Assert.DoesNotMatch(@"<dd\b[^>]*>\s*Overdue\s*</dd>", updated);
            Assert.Equal(after, await SnapshotAsync());
        }
    }

    [Fact]
    public async Task ResponseBoundary_OpenTicketOverdue_ShouldRemainReadOnly()
    {
        var seed = await SeedAsync(TicketStatus.Open);
        now = seed.Deadline;
        using var coordinator = CreateClient();
        await SignInAsync(coordinator, "coordinator");
        var before = await SnapshotAsync();
        var exactList = await GetPageAsync(coordinator, "/Tickets");
        Assert.Contains(">Open</td>", exactList);
        Assert.Contains(">Awaiting Response</td>", exactList);
        var exactDetails = await GetPageAsync(coordinator, DetailsRoute(seed.TicketId));
        Assert.Matches(@"<dd\b[^>]*>\s*Awaiting Response\s*</dd>", exactDetails);
        Assert.Equal(before, await SnapshotAsync());
        now = seed.Deadline.AddTicks(1);
        var overdueList = await GetPageAsync(coordinator, "/Tickets");
        Assert.Contains(seed.TicketId.ToString(), overdueList);
        Assert.Contains(">Open</td>", overdueList);
        Assert.Contains(">Overdue</td>", overdueList);
        var overdueDetails = await GetPageAsync(coordinator, DetailsRoute(seed.TicketId));
        Assert.Contains(">Open</dd>", overdueDetails);
        Assert.Matches(@"<dd\b[^>]*>\s*Overdue\s*</dd>", overdueDetails);
        Assert.Equal(before, await SnapshotAsync());
        var saved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Open, saved.Status);
        Assert.Null(saved.InitialResponseAtUtc);
        Assert.Null(saved.TechnicianId);
        Assert.Equal(seed.Version, saved.Version);
        Assert.Equal(seed.Deadline, saved.ResponseDeadlineUtc);
    }

    [Fact]
    public async Task AT03_RequesterClosureAndReopeningWorkflow()
    {
        using var owner = CreateClient();
        using var technician = CreateClient();
        var seed = await SeedAsync();
        var initial = await ReadTicketAsync(seed.TicketId);
        await SignInAsync(owner, "requester");
        await SignInAsync(technician, "technician");
        var detailsRoute = DetailsRoute(seed.TicketId);
        Assert.Contains(ReopenRoute(seed.TicketId), await GetPageAsync(owner, detailsRoute));
        Assert.DoesNotContain(ReopenRoute(seed.TicketId), await GetPageAsync(technician, detailsRoute));
        var snapshot = await SnapshotAsync();
        using var get = await owner.GetAsync(ReopenRoute(seed.TicketId));
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.True(get.Headers.CacheControl?.NoStore == true);
        var html = await get.Content.ReadAsStringAsync();
        Assert.Contains("Confirm reopening", html);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Equal(snapshot, await SnapshotAsync());
        Assert.Equal(seed.Version, Guid.Parse(InputValue(html, "ExpectedVersion")));
        var fields = Fields(Token(html), seed.Version);
        fields["RequesterId"] = seed.CoordinatorId.ToString();
        fields["ActorId"] = seed.CoordinatorId.ToString();
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TechnicianId"] = Guid.NewGuid().ToString();
        fields["Status"] = "Closed";
        fields["ResolutionNote"] = "Tampered note";
        fields["LatestResolvedAtUtc"] = now.AddDays(10).ToString("O");
        fields["ResponseDeadlineUtc"] = now.AddDays(10).ToString("O");
        var firstReopenedAt = now;
        using var reopen = await PostAsync(owner, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, reopen.StatusCode);
        Assert.Contains(detailsRoute, reopen.Headers.Location!.OriginalString);
        var resumed = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.InProgress, resumed.Status);
        Assert.NotEqual(initial.Version, resumed.Version);
        Assert.Equal(initial.ResolutionNote, resumed.ResolutionNote);
        Assert.Equal(initial.LatestResolvedAtUtc, resumed.LatestResolvedAtUtc);
        Assert.Equal(initial.InitialResponseAtUtc, resumed.InitialResponseAtUtc);
        Assert.Equal(initial.ResponseDeadlineUtc, resumed.ResponseDeadlineUtc);
        Assert.Equal(initial.TechnicianId, resumed.TechnicianId);
        Assert.Equal(initial.RequesterId, resumed.RequesterId);
        Assert.Equal(initial.CreatedAtUtc, resumed.CreatedAtUtc);

        now = now.AddMinutes(20);
        var resolvedAt = now;
        const string secondNote = "The recurring network issue has been corrected.";
        var resolveRoute = $"/Tickets/Resolve/{seed.TicketId}";
        var resolveHtml = await GetPageAsync(technician, resolveRoute);
        var resolutionFields = Fields(Token(resolveHtml), resumed.Version);
        resolutionFields["ResolutionNote"] = secondNote;
        using (var form = new FormUrlEncodedContent(resolutionFields))
        using (var response = await technician.PostAsync(resolveRoute, form))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var resolved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Resolved, resolved.Status);
        Assert.Equal(secondNote, resolved.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(resolvedAt, resolved.LatestResolvedAtUtc);
        Assert.NotEqual(resumed.Version, resolved.Version);
        now = now.AddMinutes(20);
        var closeRoute = $"/Tickets/Close/{seed.TicketId}";
        var closeHtml = await GetPageAsync(owner, closeRoute);
        Assert.Contains(secondNote, closeHtml);
        using (var form = new FormUrlEncodedContent(Fields(Token(closeHtml), resolved.Version)))
        using (var response = await owner.PostAsync(closeRoute, form))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var closed = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Closed, closed.Status);
        Assert.Equal<DateTimeOffset?>(now, closed.ClosedAtUtc);
        Assert.Equal(secondNote, closed.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(resolvedAt, closed.LatestResolvedAtUtc);
        Assert.Equal(initial.CreatedAtUtc, closed.CreatedAtUtc);
        Assert.Equal(initial.InitialResponseAtUtc, closed.InitialResponseAtUtc);
        Assert.Equal(initial.ResponseDeadlineUtc, closed.ResponseDeadlineUtc);
        Assert.Equal(initial.TechnicianId, closed.TechnicianId);
        Assert.Equal(initial.RequesterId, closed.RequesterId);
        Assert.NotEqual(resolved.Version, closed.Version);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var history = await db.TicketHistoryEntries.AsNoTracking().ToListAsync();
            Assert.Equal(10, history.Count);
            var reopenEntry = Assert.Single(history, x => x.OperationType == "ReopenTicket");
            Assert.Equal(firstReopenedAt, reopenEntry.TimestampUtc);
            Assert.Equal(seed.RequesterId, reopenEntry.ActorId);
            Assert.Equal("Resolved", reopenEntry.PreviousValue);
            Assert.Equal("InProgress", reopenEntry.NewValue);
            var notes = history.Where(x => x.OperationType == "ResolutionNote").OrderBy(x => x.TimestampUtc).ToList();
            Assert.Equal(2, notes.Count);
            Assert.Equal(ValidNote, notes[0].NewValue);
            Assert.Equal(ValidNote, notes[1].PreviousValue);
            Assert.Equal(secondNote, notes[1].NewValue);
            Assert.Equal(resolvedAt, notes[1].TimestampUtc);
            var closeEntry = Assert.Single(history, x => x.OperationType == "CloseTicket");
            Assert.Equal(now, closeEntry.TimestampUtc);
            Assert.Equal(seed.RequesterId, closeEntry.ActorId);
        }
        var finalHtml = await GetPageAsync(owner, detailsRoute);
        Assert.Contains(secondNote, finalHtml);
        Assert.DoesNotContain(ReopenRoute(seed.TicketId), finalHtml);
        var beforeRejection = await SnapshotAsync();
        using var rejected = await PostAsync(owner, seed.TicketId, Fields(Token(await GetPageAsync(owner, "/Dashboard")), closed.Version));
        Assert.Equal(HttpStatusCode.Conflict, rejected.StatusCode);
        Assert.Equal(beforeRejection, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AssigneeChangeAfterFormLoad_ShouldReject(bool roleChange)
    {
        using var owner = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(owner, "requester");
        var html = await GetPageAsync(owner, ReopenRoute(seed.TicketId));
        if (roleChange) await SetAccountStateAsync("technician", true, OperationalRoles.Coordinator);
        else await DeactivateAsync("technician");
        var before = await SnapshotAsync();
        using var post = await PostAsync(owner, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
        Assert.Contains("not eligible", await post.Content.ReadAsStringAsync());
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(0L, true)]
    [InlineData(1L, false)]
    public async Task ExactHttpBoundary_ShouldRespectFullPrecision(long extraTicks, bool allowed)
    {
        using var owner = CreateClient();
        var seed = await SeedAsync();
        var ticket = await ReadTicketAsync(seed.TicketId);
        // Authenticate at the target instant, not before the eight-hour session lifetime.
        now = ticket.LatestResolvedAtUtc!.Value.AddHours(72).AddTicks(extraTicks);
        await SignInAsync(owner, "requester");
        var token = Token(await GetPageAsync(owner, "/Dashboard"));
        var before = await SnapshotAsync();
        using var response = await PostAsync(owner, seed.TicketId, Fields(token, seed.Version));
        Assert.Equal(allowed ? HttpStatusCode.Redirect : HttpStatusCode.Conflict, response.StatusCode);
        if (!allowed) Assert.Equal(before, await SnapshotAsync());
        else Assert.Equal(TicketStatus.InProgress, (await ReadTicketAsync(seed.TicketId)).Status);
    }

    [Fact]
    public async Task SecondResolution_ShouldOpenNewPersistedWindow()
    {
        using var owner = CreateClient();
        using var technician = CreateClient();
        var seed = await SeedAsync();
        var initial = await ReadTicketAsync(seed.TicketId);
        now = initial.LatestResolvedAtUtc!.Value.AddHours(72);
        await SignInAsync(owner, "requester");
        var html = await GetPageAsync(owner, ReopenRoute(seed.TicketId));
        using var first = await PostAsync(owner, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        var resumed = await ReadTicketAsync(seed.TicketId);
        now = now.AddMinutes(30);
        await SignInAsync(technician, "technician");
        var resolveRoute = $"/Tickets/Resolve/{seed.TicketId}";
        var fields = Fields(Token(await GetPageAsync(technician, resolveRoute)), resumed.Version);
        fields["ResolutionNote"] = "A second valid solution has been recorded.";
        using (var form = new FormUrlEncodedContent(fields))
        using (var response = await technician.PostAsync(resolveRoute, form))
            Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        var resolved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal<DateTimeOffset?>(now, resolved.LatestResolvedAtUtc);
        now = now.AddHours(72);
        using var freshOwner = CreateClient();
        await SignInAsync(freshOwner, "requester");
        var secondHtml = await GetPageAsync(freshOwner, ReopenRoute(seed.TicketId));
        using var second = await PostAsync(freshOwner, seed.TicketId, Fields(Token(secondHtml), resolved.Version));
        Assert.Equal(HttpStatusCode.Redirect, second.StatusCode);
        var final = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.InProgress, final.Status);
        Assert.Equal(resolved.LatestResolvedAtUtc, final.LatestResolvedAtUtc);
        Assert.Equal(initial.ResponseDeadlineUtc, final.ResponseDeadlineUtc);
        Assert.Equal(initial.InitialResponseAtUtc, final.InitialResponseAtUtc);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("requester-two")]
    [InlineData("technician")]
    [InlineData("coordinator")]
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
        using var get = await client.GetAsync(ReopenRoute(seed.TicketId));
        using var post = await PostAsync(client, seed.TicketId, Fields(token, seed.Version));
        if (userName is null)
        {
            AssertLoginRedirect(get);
            AssertLoginRedirect(post);
        }
        else
        {
            var expected = userName == "requester-two" ? HttpStatusCode.NotFound : HttpStatusCode.Forbidden;
            Assert.Equal(expected, get.StatusCode);
            Assert.Equal(expected, post.StatusCode);
        }
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public async Task InvalidLifecycle_ShouldNotMutate(TicketStatus status)
    {
        using var client = CreateClient();
        var seed = await SeedAsync(status);
        await SignInAsync(client, "requester");
        var token = Token(await GetPageAsync(client, "/Dashboard"));
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(ReopenRoute(seed.TicketId));
        using var post = await PostAsync(client, seed.TicketId, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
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
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, ReopenRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version).ToList();
        if (scenario == "duplicate") fields.Add(new("ExpectedVersion", seed.Version.ToString()));
        else
        {
            fields.RemoveAll(x => x.Key == "ExpectedVersion");
            if (scenario != "missing") fields.Add(new("ExpectedVersion", scenario == "empty" ? Guid.Empty.ToString() : "not-a-guid"));
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingAntiforgeryToken_ShouldReject()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, ReopenRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task StaleForm_ShouldNotOverwriteReopening()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, ReopenRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        using var first = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        var before = await SnapshotAsync();
        now = now.AddMinutes(1);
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
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, ReopenRoute(seed.TicketId));
        if (roleChange) await SetAccountStateAsync("requester", true, OperationalRoles.Technician);
        else await DeactivateAsync("requester");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, Fields(Token(html), seed.Version));
        AssertLoginRedirect(post);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingTicket_ShouldNotDiscloseOrMutate()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "requester");
        var token = Token(await GetPageAsync(client, ReopenRoute(seed.TicketId)));
        var missing = Guid.NewGuid();
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(ReopenRoute(missing));
        using var post = await PostAsync(client, missing, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldReturnServiceUnavailableAndRollback()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, ReopenRoute(seed.TicketId));
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            await db.Database.ExecuteSqlRawAsync(
                """
                CREATE TRIGGER fail_http_reopening
                BEFORE INSERT ON TicketHistoryEntries
                WHEN NEW.OperationType = 'ReopenTicket'
                BEGIN
                    SELECT RAISE(ABORT, 'Synthetic reopening failure');
                END;
                """);
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    // CIHD-35: reuse the controlled clock, authenticated HTTP clients,
    // isolated SQLite database, and complete persistence snapshots.
    private const string OperationalDashboardRoute =
        "/Operations/Dashboard";

    private static void AssertDashboardCount(
        string html, string elementId, int expected)
    {
        Assert.Matches(
            $@"id=""{Regex.Escape(elementId)}""[^>]*>\s*{expected}\s*<",
            html);
    }

    private static void AssertDashboardTicket(
        string html, Guid ticketId, bool expected)
    {
        var marker = $"data-ticket-id=\"{ticketId}\"";

        if (expected)
            Assert.Contains(marker, html);
        else
            Assert.DoesNotContain(marker, html);
    }

    private async Task<Guid[]> SeedOperationalDashboardAsync()
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName);

        var owner = accounts["requester"];
        var secondOwner = accounts["requester-two"];
        var technician = accounts["technician"];
        var coordinator = accounts["coordinator"];

        async Task<Guid> CreateAsync(
            string title,
            TicketStatus status,
            TicketPriority priority,
            DateTimeOffset deadline,
            bool lateResponse,
            UserAccount requester)
        {
            var duration = priority switch
            {
                TicketPriority.Low => TimeSpan.FromHours(24),
                TicketPriority.Medium => TimeSpan.FromHours(12),
                TicketPriority.High => TimeSpan.FromHours(4),
                TicketPriority.Critical => TimeSpan.FromMinutes(30),
                _ => throw new ArgumentOutOfRangeException(nameof(priority))
            };
            var createdAt = deadline - duration;

            var ticket = Ticket.Create(
                new TicketCreationInput(
                    title,
                    "Synthetic operational dashboard support request.",
                    "Engineering laboratory",
                    TicketCategory.NetworkAndConnectivity,
                    TicketImpact.MultipleUsers),
                requester.Id,
                createdAt);

            await new TicketCreationStore(db).SaveCreatedAsync(ticket);

            db.TicketHistoryEntries.AddRange(
                ticket.ChangeClassification(
                    ticket.Category,
                    priority,
                    coordinator.Id,
                    createdAt.AddMinutes(5)));

            Assert.Equal(deadline, ticket.ResponseDeadlineUtc);

            if (status != TicketStatus.Open)
            {
                db.TicketHistoryEntries.AddRange(
                    ticket.AssignTechnician(
                        technician,
                        coordinator.Id,
                        createdAt.AddMinutes(10)));
            }

            if (status is TicketStatus.InProgress
                or TicketStatus.Resolved
                or TicketStatus.Closed)
            {
                var startedAt = lateResponse
                    ? deadline.AddHours(1)
                    : createdAt.AddMinutes(30);

                db.TicketHistoryEntries.AddRange(
                    ticket.StartWork(technician, startedAt));

                if (status is TicketStatus.Resolved or TicketStatus.Closed)
                {
                    db.TicketHistoryEntries.AddRange(
                        ticket.Resolve(
                            technician,
                            ValidNote,
                            startedAt.AddMinutes(30)));
                }

                if (status == TicketStatus.Closed)
                {
                    db.TicketHistoryEntries.AddRange(
                        ticket.Close(
                            requester,
                            startedAt.AddHours(1)));
                }
            }

            await db.SaveChangesAsync();

            return ticket.Id;
        }

        return
        [
            await CreateAsync(
                "Dashboard overdue open",
                TicketStatus.Open,
                TicketPriority.Low,
                now.AddHours(-1),
                false,
                owner),

            await CreateAsync(
                "Dashboard overdue assigned",
                TicketStatus.Assigned,
                TicketPriority.High,
                now.AddHours(-2),
                false,
                secondOwner),

            await CreateAsync(
                "Dashboard exact deadline",
                TicketStatus.Open,
                TicketPriority.Medium,
                now,
                false,
                owner),

            await CreateAsync(
                "Dashboard before deadline",
                TicketStatus.Assigned,
                TicketPriority.Medium,
                now.AddHours(1),
                false,
                secondOwner),

            await CreateAsync(
                "Dashboard late response",
                TicketStatus.InProgress,
                TicketPriority.Critical,
                now.AddHours(-2),
                true,
                owner),

            await CreateAsync(
                "Dashboard resolved",
                TicketStatus.Resolved,
                TicketPriority.High,
                now.AddHours(-24),
                false,
                secondOwner),

            await CreateAsync(
                "Dashboard closed",
                TicketStatus.Closed,
                TicketPriority.Medium,
                now.AddHours(-24),
                false,
                owner)
        ];
    }

    [Fact]
    public async Task OperationalDashboard_MixedTickets_AccurateReadOnlyStatistics()
    {
        var ids = await SeedOperationalDashboardAsync();

        using var client = CreateClient();

        await SignInAsync(client, "coordinator");

        var landing = await GetPageAsync(client, "/Dashboard");

        Assert.Contains(OperationalDashboardRoute, landing);

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(OperationalDashboardRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore == true);

        var html = await response.Content.ReadAsStringAsync();

        AssertDashboardCount(html, "status-Open", 2);
        AssertDashboardCount(html, "status-Assigned", 2);
        AssertDashboardCount(html, "status-InProgress", 1);
        AssertDashboardCount(html, "status-Resolved", 1);
        AssertDashboardCount(html, "status-Closed", 1);

        AssertDashboardCount(html, "priority-Low", 1);
        AssertDashboardCount(html, "priority-Medium", 3);
        AssertDashboardCount(html, "priority-High", 2);
        AssertDashboardCount(html, "priority-Critical", 1);

        AssertDashboardCount(html, "overdue-count", 2);

        for (var i = 0; i < ids.Length; i++)
        {
            AssertDashboardTicket(html, ids[i], i < 2);
        }

        Assert.Equal(before, await SnapshotAsync());

        // Exact-deadline ticket becomes overdue immediately afterward.
        now = now.AddTicks(1);

        var refreshed = await GetPageAsync(
            client, OperationalDashboardRoute);

        AssertDashboardCount(refreshed, "overdue-count", 3);

        for (var i = 0; i < ids.Length; i++)
        {
            AssertDashboardTicket(refreshed, ids[i], i < 3);
        }

        AssertDashboardCount(refreshed, "status-Open", 2);
        AssertDashboardCount(refreshed, "status-Assigned", 2);
        AssertDashboardCount(refreshed, "status-InProgress", 1);
        AssertDashboardCount(refreshed, "status-Resolved", 1);
        AssertDashboardCount(refreshed, "status-Closed", 1);

        AssertDashboardCount(refreshed, "priority-Low", 1);
        AssertDashboardCount(refreshed, "priority-Medium", 3);
        AssertDashboardCount(refreshed, "priority-High", 2);
        AssertDashboardCount(refreshed, "priority-Critical", 1);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task OperationalDashboard_EmptyDatabase_ShowsAllZeroCounts()
    {
        using var client = CreateClient();

        await SignInAsync(client, "coordinator");

        var before = await SnapshotAsync();

        var html = await GetPageAsync(
            client, OperationalDashboardRoute);

        foreach (var status in Enum.GetValues<TicketStatus>())
        {
            AssertDashboardCount(html, $"status-{status}", 0);
        }

        foreach (var priority in Enum.GetValues<TicketPriority>())
        {
            AssertDashboardCount(html, $"priority-{priority}", 0);
        }

        AssertDashboardCount(html, "overdue-count", 0);

        Assert.Contains("No currently overdue tickets.", html);
        Assert.DoesNotContain("data-ticket-id=", html);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("requester")]
    [InlineData("technician")]
    public async Task OperationalDashboard_NonCoordinator_DeniedWithoutDisclosure(
        string userName)
    {
        var ids = await SeedOperationalDashboardAsync();

        using var client = CreateClient();

        await SignInAsync(client, userName);

        var landing = await GetPageAsync(client, "/Dashboard");

        Assert.DoesNotContain(OperationalDashboardRoute, landing);
        Assert.DoesNotContain("id=\"overdue-count\"", landing);

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(
            OperationalDashboardRoute + "?role=Coordinator");

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);

        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("id=\"overdue-count\"", body);
        Assert.DoesNotContain("data-urgent-ticket-id=", body);
        Assert.DoesNotContain("data-technician-id=", body);

        foreach (var id in ids)
        {
            Assert.DoesNotContain(id.ToString(), body);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task OperationalDashboard_AnonymousUser_RequiresAuthentication()
    {
        var ids = await SeedOperationalDashboardAsync();

        using var client = CreateClient();

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(
            OperationalDashboardRoute);

        AssertLoginRedirect(response);

        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("id=\"overdue-count\"", body);
        Assert.DoesNotContain("data-urgent-ticket-id=", body);
        Assert.DoesNotContain("data-technician-id=", body);

        foreach (var id in ids)
        {
            Assert.DoesNotContain(id.ToString(), body);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OperationalDashboard_InvalidatedCoordinatorSession_Denied(
        bool roleChange)
    {
        var ids = await SeedOperationalDashboardAsync();

        using var client = CreateClient();

        await SignInAsync(client, "coordinator");

        await GetPageAsync(client, OperationalDashboardRoute);

        if (roleChange)
        {
            await SetAccountStateAsync(
                "coordinator", true, OperationalRoles.Technician);
        }
        else
        {
            await DeactivateAsync("coordinator");
        }

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(
            OperationalDashboardRoute);

        AssertLoginRedirect(response);

        var body = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain("id=\"overdue-count\"", body);
        Assert.DoesNotContain("data-urgent-ticket-id=", body);
        Assert.DoesNotContain("data-technician-id=", body);

        foreach (var id in ids)
        {
            Assert.DoesNotContain(id.ToString(), body);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    // CIHD-36: complete AT-04 using the existing authenticated
    // SQLite fixture and actual reassignment endpoint.
    private async Task<Guid> CreateUrgentOpenAsync(
        string title,
        TicketPriority priority,
        DateTimeOffset createdAt)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var requester = await db.UserAccounts.SingleAsync(
            account => account.UserName == "requester");

        var coordinator = await db.UserAccounts.SingleAsync(
            account => account.UserName == "coordinator");

        var ticket = Ticket.Create(
            new TicketCreationInput(
                title,
                "Synthetic urgent dashboard support request.",
                "Engineering laboratory",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            requester.Id,
            createdAt);

        await new TicketCreationStore(db).SaveCreatedAsync(ticket);

        db.TicketHistoryEntries.AddRange(
            ticket.ChangeClassification(
                ticket.Category,
                priority,
                coordinator.Id,
                createdAt.AddMinutes(5)));

        await db.SaveChangesAsync();

        return ticket.Id;
    }

    private static Guid[] ReadUrgentTicketIds(string html) =>
        Regex.Matches(
                html,
                @"data-urgent-ticket-id=""([^""]+)""")
            .Cast<Match>()
            .Select(match => Guid.Parse(match.Groups[1].Value))
            .ToArray();

    private static void AssertTechnicianWorkload(
        string html,
        Guid technicianId,
        int expectedCount,
        bool active)
    {
        Assert.Contains(
            $"data-technician-id=\"{technicianId}\"",
            html);

        AssertDashboardCount(
            html,
            $"workload-{technicianId}",
            expectedCount);

        var state = active ? "Active" : "Inactive";

        Assert.Matches(
            $@"id=""technician-state-{technicianId}""[^>]*>\s*{state}\s*<",
            html);
    }

    [Fact]
    public async Task AT04_OperationalDashboardWorkflow()
    {
        var ids = await SeedOperationalDashboardAsync();

        // Same UTC creation instant as the existing Critical
        // In Progress ticket: force the identifier tie-breaker.
        var criticalTime = now.AddMinutes(-150);

        var criticalA = await CreateUrgentOpenAsync(
            "Dashboard critical tie A",
            TicketPriority.Critical,
            criticalTime);

        var criticalB = await CreateUrgentOpenAsync(
            "Dashboard critical tie B",
            TicketPriority.Critical,
            criticalTime);

        var olderHigh = await CreateUrgentOpenAsync(
            "Dashboard older high",
            TicketPriority.High,
            now.AddHours(-27));

        var expectedUrgentOrder = new[]
            {
                ids[4],
                criticalA,
                criticalB
            }
            .OrderBy(id => id)
            .Concat(new[] { olderHigh, ids[1] })
            .ToArray();

        var previousTechnician = await AccountIdAsync("technician");

        var replacementTechnician =
            await AccountIdAsync("technician-two");

        var requesterId = await AccountIdAsync("requester");
        var coordinatorId = await AccountIdAsync("coordinator");

        await DeactivateAsync("technician");

        using var client = CreateClient();

        await SignInAsync(client, "coordinator");

        var beforeRead = await SnapshotAsync();

        using var response = await client.GetAsync(
            OperationalDashboardRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(response.Headers.CacheControl?.NoStore == true);

        var html = await response.Content.ReadAsStringAsync();

        // Full US-13 and US-14 dashboard acceptance scope.
        AssertDashboardCount(html, "status-Open", 5);
        AssertDashboardCount(html, "status-Assigned", 2);
        AssertDashboardCount(html, "status-InProgress", 1);
        AssertDashboardCount(html, "status-Resolved", 1);
        AssertDashboardCount(html, "status-Closed", 1);

        AssertDashboardCount(html, "priority-Low", 1);
        AssertDashboardCount(html, "priority-Medium", 3);
        AssertDashboardCount(html, "priority-High", 3);
        AssertDashboardCount(html, "priority-Critical", 3);

        AssertDashboardCount(html, "overdue-count", 5);

        var expectedOverdue = new[]
        {
            ids[0], ids[1], criticalA, criticalB, olderHigh
        };

        foreach (var id in ids.Concat(
            new[] { criticalA, criticalB, olderHigh }))
        {
            AssertDashboardTicket(
                html,
                id,
                expectedOverdue.Contains(id));
        }

        Assert.Equal(
            expectedUrgentOrder,
            ReadUrgentTicketIds(html));

        AssertTechnicianWorkload(
            html, previousTechnician, 3, false);

        AssertTechnicianWorkload(
            html, replacementTechnician, 0, true);

        Assert.Equal(
            2,
            Regex.Matches(html, "data-technician-id=").Count);

        Assert.DoesNotContain(
            $"data-technician-id=\"{requesterId}\"", html);

        Assert.DoesNotContain(
            $"data-technician-id=\"{coordinatorId}\"", html);

        Assert.Equal(beforeRead, await SnapshotAsync());

        // A clock-only refresh changes overdue information,
        // without altering the urgent ordering or workload.
        now = now.AddTicks(1);

        var refreshed = await GetPageAsync(
            client, OperationalDashboardRoute);

        AssertDashboardCount(refreshed, "overdue-count", 6);
        AssertDashboardTicket(refreshed, ids[2], true);

        Assert.Equal(
            expectedUrgentOrder,
            ReadUrgentTicketIds(refreshed));

        AssertTechnicianWorkload(
            refreshed, previousTechnician, 3, false);

        AssertTechnicianWorkload(
            refreshed, replacementTechnician, 0, true);

        Assert.Equal(beforeRead, await SnapshotAsync());

        // Reassign one real persisted Assigned ticket using
        // the existing coordinator workflow and antiforgery token.
        var ticketBefore = await ReadTicketAsync(ids[1]);

        var route = $"/Tickets/Reassign/{ids[1]}";

        var formHtml = await GetPageAsync(client, route);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["ReplacementId"] =
                    replacementTechnician.ToString(),

                ["ExpectedVersion"] =
                    InputValue(formHtml, "ExpectedVersion"),

                ["__RequestVerificationToken"] =
                    Token(formHtml)
            });

        using var reassignment = await client.PostAsync(
            route, form);

        Assert.Equal(
            HttpStatusCode.Redirect,
            reassignment.StatusCode);

        Assert.Contains(
            DetailsRoute(ids[1]),
            reassignment.Headers.Location!.OriginalString);

        var ticketAfter = await ReadTicketAsync(ids[1]);

        Assert.Equal(
            replacementTechnician,
            ticketAfter.TechnicianId);

        Assert.Equal(ticketBefore.Status, ticketAfter.Status);

        Assert.Equal(
            ticketBefore.ResponseDeadlineUtc,
            ticketAfter.ResponseDeadlineUtc);

        Assert.Equal(
            ticketBefore.InitialResponseAtUtc,
            ticketAfter.InitialResponseAtUtc);

        Assert.NotEqual(ticketBefore.Version, ticketAfter.Version);

        var afterReassignment = await SnapshotAsync();

        Assert.NotEqual(beforeRead, afterReassignment);

        var updated = await GetPageAsync(
            client, OperationalDashboardRoute);

        AssertTechnicianWorkload(
            updated, previousTechnician, 2, false);

        AssertTechnicianWorkload(
            updated, replacementTechnician, 1, true);

        Assert.Equal(
            expectedUrgentOrder,
            ReadUrgentTicketIds(updated));

        AssertDashboardCount(updated, "overdue-count", 6);

        AssertDashboardCount(updated, "status-Assigned", 2);

        Assert.Equal(
            afterReassignment,
            await SnapshotAsync());
    }

    [Fact]
    public async Task OperationalMonitoring_EmptyTicketSet_ShowsZeroWorkloads()
    {
        var activeTechnician =
            await AccountIdAsync("technician");

        var inactiveTechnician =
            await AccountIdAsync("technician-two");

        await DeactivateAsync("technician-two");

        using var client = CreateClient();

        await SignInAsync(client, "coordinator");

        var before = await SnapshotAsync();

        var html = await GetPageAsync(
            client, OperationalDashboardRoute);

        Assert.Empty(ReadUrgentTicketIds(html));

        Assert.Contains(
            "No unresolved High or Critical tickets.",
            html);

        AssertTechnicianWorkload(
            html, activeTechnician, 0, true);

        AssertTechnicianWorkload(
            html, inactiveTechnician, 0, false);

        Assert.Equal(
            2,
            Regex.Matches(html, "data-technician-id=").Count);

        AssertDashboardCount(html, "overdue-count", 0);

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
