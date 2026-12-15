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

public sealed class TicketClosureEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Closure-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-closure-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;
    private DateTimeOffset now = DateTimeOffset.UtcNow;

    private sealed class FixedTimeProvider(Func<DateTimeOffset> getNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => getNow();
    }

    public TicketClosureEndpointTests(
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

    private static string CloseRoute(Guid id) =>
        $"/Tickets/Close/{id}";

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
        TicketStatus status = TicketStatus.Resolved,
        string ownerName = "requester",
        string title = "Closure workflow test ticket",
        string resolutionNote = ValidNote)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName,
            account => account.Id);

        var ticket = Ticket.Create(
            new TicketCreationInput(
                title,
                "Synthetic campus connectivity request.",
                "Engineering laboratory",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            accounts[ownerName],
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
                db.TicketHistoryEntries.AddRange(ticket.Resolve(current, resolutionNote, ticket.CreatedAtUtc.AddHours(1)));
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
        return await client.PostAsync(CloseRoute(id), form);
    }


    private const string ValidNote = "Campus network configuration restored. <script>alert(1)</script>";

    [Fact]
    public async Task OwnerConfirmation_ShouldCloseAndIgnoreOverposting()
    {
        using var requester = CreateClient();
        using var technician = CreateClient();
        using var coordinator = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(requester, "requester");
        await SignInAsync(technician, "technician");
        await SignInAsync(coordinator, "coordinator");
        Assert.Contains(CloseRoute(seed.TicketId), await GetPageAsync(requester, DetailsRoute(seed.TicketId)));
        Assert.DoesNotContain(CloseRoute(seed.TicketId), await GetPageAsync(technician, DetailsRoute(seed.TicketId)));
        Assert.DoesNotContain(CloseRoute(seed.TicketId), await GetPageAsync(coordinator, DetailsRoute(seed.TicketId)));
        var before = await ReadTicketAsync(seed.TicketId);
        var snapshot = await SnapshotAsync();
        using var get = await requester.GetAsync(CloseRoute(seed.TicketId));
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.True(get.Headers.CacheControl?.NoStore == true);
        var html = await get.Content.ReadAsStringAsync();
        Assert.Contains("Confirm resolution and close", html);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", html);
        Assert.DoesNotContain("<script>alert(1)</script>", html);
        Assert.Equal(snapshot, await SnapshotAsync());
        Assert.Equal(seed.Version, Guid.Parse(InputValue(html, "ExpectedVersion")));
        var fields = Fields(Token(html), seed.Version);
        fields["Id"] = Guid.NewGuid().ToString();
        fields["RequesterId"] = seed.CoordinatorId.ToString();
        fields["ActorId"] = seed.CoordinatorId.ToString();
        fields["Status"] = "InProgress";
        fields["ResolutionNote"] = "Tampered note";
        fields["ClosedAtUtc"] = now.AddDays(-10).ToString("O");
        fields["ResponseDeadlineUtc"] = now.AddDays(10).ToString("O");
        fields["TechnicianId"] = Guid.NewGuid().ToString();
        using var post = await PostAsync(requester, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        Assert.Contains(DetailsRoute(seed.TicketId), post.Headers.Location!.OriginalString);
        var saved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Closed, saved.Status);
        Assert.Equal<DateTimeOffset?>(now, saved.ClosedAtUtc);
        Assert.Equal(before.ResolutionNote, saved.ResolutionNote);
        Assert.Equal(before.LatestResolvedAtUtc, saved.LatestResolvedAtUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.TechnicianId, saved.TechnicianId);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.NotEqual(before.Version, saved.Version);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var history = await db.TicketHistoryEntries.AsNoTracking().ToListAsync();
            Assert.Equal(7, history.Count);
            var entry = Assert.Single(history, x => x.OperationType == "CloseTicket");
            Assert.Equal(seed.RequesterId, entry.ActorId);
            Assert.Equal(now, entry.TimestampUtc);
            Assert.Equal("Resolved", entry.PreviousValue);
            Assert.Equal("Closed", entry.NewValue);
        }
        var updated = await GetPageAsync(requester, DetailsRoute(seed.TicketId));
        Assert.Contains("Closed", updated);
        Assert.Contains("CloseTicket", updated);
        Assert.DoesNotContain(CloseRoute(seed.TicketId), updated);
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
        using var get = await client.GetAsync(CloseRoute(seed.TicketId));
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
        using var get = await client.GetAsync(CloseRoute(seed.TicketId));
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
        var html = await GetPageAsync(client, CloseRoute(seed.TicketId));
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
        var html = await GetPageAsync(client, CloseRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task StaleForm_ShouldNotOverwriteClosure()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "requester");
        var html = await GetPageAsync(client, CloseRoute(seed.TicketId));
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
        var html = await GetPageAsync(client, CloseRoute(seed.TicketId));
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
        var token = Token(await GetPageAsync(client, CloseRoute(seed.TicketId)));
        var missing = Guid.NewGuid();
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(CloseRoute(missing));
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
        var html = await GetPageAsync(client, CloseRoute(seed.TicketId));
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            await db.Database.ExecuteSqlRawAsync(
                """
                CREATE TRIGGER fail_http_closure
                BEFORE INSERT ON TicketHistoryEntries
                WHEN NEW.OperationType = 'CloseTicket'
                BEGIN
                    SELECT RAISE(ABORT, 'Synthetic closure failure');
                END;
                """);
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.ServiceUnavailable, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }
    // CIHD-24 / US-02 / AT-05:
    // Verify actual resource authorization with valid session,
    // antiforgery token, lifecycle state, and concurrency version.
    [Fact]
    public async Task AT05_UnauthorizedOperationRejection()
    {
        const string ownTitle =
            "AT-05 own support request";

        const string targetTitle =
            "AT-05 restricted support request";

        const string targetNote =
            "AT05-RESTRICTED: private resolution information.";

        var own = await SeedAsync(
            ownerName: "requester",
            title: ownTitle);

        var target = await SeedAsync(
            ownerName: "requester-two",
            title: targetTitle,
            resolutionNote: targetNote);

        Assert.NotEqual(own.TicketId, target.TicketId);
        Assert.NotEqual(own.RequesterId, target.RequesterId);

        using var requester = CreateClient();
        using var targetOwner = CreateClient();

        await SignInAsync(requester, "requester");
        await SignInAsync(targetOwner, "requester-two");

        var before = await SnapshotAsync();

        var targetBefore = await ReadTicketAsync(target.TicketId);

        Assert.Equal(TicketStatus.Resolved, targetBefore.Status);
        Assert.Equal(target.Version, targetBefore.Version);

        // Establish positive controls: each requester can
        // access their own ticket and its eligible owner forms.
        var ownDetails = await GetPageAsync(
            requester, DetailsRoute(own.TicketId));

        Assert.Contains(ownTitle, ownDetails);
        Assert.DoesNotContain(targetTitle, ownDetails);
        Assert.DoesNotContain(targetNote, ownDetails);

        var targetDetails = await GetPageAsync(
            targetOwner, DetailsRoute(target.TicketId));

        Assert.Contains(targetTitle, targetDetails);
        Assert.Contains(targetNote, targetDetails);
        Assert.DoesNotContain(ownTitle, targetDetails);

        var ownForm = await GetPageAsync(
            requester, CloseRoute(own.TicketId));

        Assert.Equal(
            own.Version,
            Guid.Parse(InputValue(ownForm, "ExpectedVersion")));

        var targetForm = await GetPageAsync(
            targetOwner, CloseRoute(target.TicketId));

        Assert.Equal(
            target.Version,
            Guid.Parse(InputValue(targetForm, "ExpectedVersion")));

        await GetPageAsync(
            targetOwner,
            $"/Tickets/Reopen/{target.TicketId}");

        var token = Token(ownForm);

        async Task AssertDeniedAsync(HttpResponseMessage response)
        {
            Assert.Equal(
                HttpStatusCode.NotFound, response.StatusCode);

            var body = await response.Content.ReadAsStringAsync();

            Assert.DoesNotContain(targetTitle, body);
            Assert.DoesNotContain(targetNote, body);
            Assert.DoesNotContain(
                target.Version.ToString(), body);

            Assert.Equal(before, await SnapshotAsync());
        }

        // Manipulated query parameters cannot expand list scope.
        var spoofedIdentity =
            $"?Role=Coordinator&RequesterId={target.RequesterId}" +
            $"&ActorId={target.RequesterId}" +
            $"&id={own.TicketId}";

        var list = await GetPageAsync(
            requester, "/Tickets" + spoofedIdentity);

        Assert.Contains(ownTitle, list);
        Assert.DoesNotContain(targetTitle, list);
        Assert.DoesNotContain(targetNote, list);

        // A direct resource identifier remains authoritative;
        // conflicting query identifiers cannot change authorization.
        using (var response = await requester.GetAsync(
            DetailsRoute(target.TicketId) + spoofedIdentity))
        {
            await AssertDeniedAsync(response);
        }

        foreach (var operation in new[] { "Close", "Reopen" })
        {
            var route =
                $"/Tickets/{operation}/{target.TicketId}";

            using (var response = await requester.GetAsync(
                route + spoofedIdentity))
            {
                await AssertDeniedAsync(response);
            }

            // Use the target's current version, but the actual
            // requester's valid antiforgery token. Submitted
            // ownership and role values must not grant access.
            var fields = Fields(token, target.Version);

            fields["Id"] = own.TicketId.ToString();
            fields["TicketId"] = own.TicketId.ToString();
            fields["RequesterId"] = target.RequesterId.ToString();
            fields["ActorId"] = target.RequesterId.ToString();
            fields["Role"] = "Coordinator";
            fields["Status"] = "Closed";

            using var form = new FormUrlEncodedContent(fields);

            using var post = await requester.PostAsync(
                route + spoofedIdentity, form);

            await AssertDeniedAsync(post);
        }

        var targetAfter = await ReadTicketAsync(target.TicketId);

        Assert.Equal(targetBefore.Status, targetAfter.Status);
        Assert.Equal(targetBefore.Version, targetAfter.Version);
        Assert.Equal(targetBefore.RequesterId, targetAfter.RequesterId);
        Assert.Equal(targetBefore.TechnicianId, targetAfter.TechnicianId);
        Assert.Equal(targetBefore.ResolutionNote, targetAfter.ResolutionNote);
        Assert.Equal(targetBefore.ClosedAtUtc, targetAfter.ClosedAtUtc);
        Assert.Equal(
            targetBefore.ResponseDeadlineUtc,
            targetAfter.ResponseDeadlineUtc);

        Assert.Equal(before, await SnapshotAsync());

        // The legitimate owner retains access after rejection.
        var finalDetails = await GetPageAsync(
            targetOwner, DetailsRoute(target.TicketId));

        Assert.Contains(targetTitle, finalDetails);
        Assert.Contains(targetNote, finalDetails);

        Assert.Equal(before, await SnapshotAsync());
    }

    // The existing fixture disables scheduling explicitly. These cases start the real hosted worker
    // on the same isolated persisted database, with a manually advanced clock and timer.
    private sealed class SweepClock(DateTimeOffset initial) : TimeProvider
    {
        private long ticks = initial.UtcTicks;
        private readonly TaskCompletionSource<ManualTimer> ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

        public override DateTimeOffset GetUtcNow() => new(Interlocked.Read(ref ticks), TimeSpan.Zero);
        public void Set(DateTimeOffset value) => Interlocked.Exchange(ref ticks, value.UtcTicks);
        public Task<ManualTimer> Ready => ready.Task;

        public override ITimer CreateTimer(TimerCallback callback, object? state, TimeSpan dueTime, TimeSpan period)
        {
            if (dueTime != TimeSpan.FromSeconds(60) || period != TimeSpan.FromSeconds(60))
                return base.CreateTimer(callback, state, dueTime, period);
            var timer = new ManualTimer(callback, state);
            ready.TrySetResult(timer);
            return timer;
        }

        public sealed class ManualTimer(TimerCallback callback, object? state) : ITimer
        {
            private int disposed;
            public bool Change(TimeSpan dueTime, TimeSpan period) => Volatile.Read(ref disposed) == 0;
            public void Fire()
            {
                if (Volatile.Read(ref disposed) != 0) throw new ObjectDisposedException(nameof(ManualTimer));
                callback(state);
            }
            public void Dispose() => Interlocked.Exchange(ref disposed, 1);
            public ValueTask DisposeAsync() { Dispose(); return ValueTask.CompletedTask; }
        }
    }

    private WebApplicationFactory<Program> WorkerHost(SweepClock clock) => factory.WithWebHostBuilder(builder =>
    {
        builder.ConfigureAppConfiguration((_, configuration) => configuration.AddInMemoryCollection(
            new Dictionary<string, string?> { ["AutomaticClosure:Enabled"] = "true" }));
        builder.ConfigureServices(services => services.AddSingleton<TimeProvider>(clock));
    });

    private static async Task<SweepClock.ManualTimer> StartWorkerAsync(WebApplicationFactory<Program> host, SweepClock clock)
    {
        _ = host.Services;
        // Timer creation follows the initial completed sweep. Timeout is only a test synchronization guard.
        return await clock.Ready.WaitAsync(TimeSpan.FromSeconds(15));
    }

    private async Task<Ticket> WaitForClosedAsync(Guid id)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(15));
        while (true)
        {
            var ticket = await ReadTicketAsync(id);
            if (ticket.Status == TicketStatus.Closed) return ticket;
            await Task.Delay(25, timeout.Token);
        }
    }

    private async Task AssertSystemHistoryAsync(Guid id, DateTimeOffset time)
    {
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        var entries = await db.TicketHistoryEntries.AsNoTracking().Where(x => x.TicketId == id).ToListAsync();
        var entry = Assert.Single(entries, x => x.OperationType == "AutoCloseTicket");
        Assert.Null(entry.ActorId);
        Assert.Equal(time, entry.TimestampUtc);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("Closed", entry.NewValue);
    }

    [Fact]
    public async Task AutomaticClosureWorker_ExactBoundaryAndNextTick_ShouldCloseOnlyAfterExpiration()
    {
        now = DateTimeOffset.UtcNow.AddHours(-71);
        var seed = await SeedAsync();
        var resolved = (await ReadTicketAsync(seed.TicketId)).LatestResolvedAtUtc!.Value;
        var boundary = resolved.AddHours(72);
        var clock = new SweepClock(boundary);
        await using var host = WorkerHost(clock);
        var before = await SnapshotAsync();
        var timer = await StartWorkerAsync(host, clock);
        Assert.Equal(before, await SnapshotAsync());
        Assert.Equal(TicketStatus.Resolved, (await ReadTicketAsync(seed.TicketId)).Status);
        var after = boundary.AddTicks(1);
        clock.Set(after);
        timer.Fire();
        var saved = await WaitForClosedAsync(seed.TicketId);
        Assert.Equal<DateTimeOffset?>(after, saved.ClosedAtUtc);
        await AssertSystemHistoryAsync(seed.TicketId, after);
    }

    [Fact]
    public async Task AutomaticClosureWorker_Restart_ShouldCatchUpAndExposeOnlyAuthorizedReadBehavior()
    {
        now = DateTimeOffset.UtcNow.AddHours(-73);
        var seed = await SeedAsync();
        var resolved = (await ReadTicketAsync(seed.TicketId)).LatestResolvedAtUtc!.Value;
        var boundary = resolved.AddHours(72);
        var firstClock = new SweepClock(boundary);
        await using (var first = WorkerHost(firstClock))
        {
            await StartWorkerAsync(first, firstClock);
            Assert.Equal(TicketStatus.Resolved, (await ReadTicketAsync(seed.TicketId)).Status);
        }

        var restartedAt = DateTimeOffset.UtcNow;
        Assert.True(restartedAt > boundary);
        var clock = new SweepClock(restartedAt);
        await using var restarted = WorkerHost(clock);
        await StartWorkerAsync(restarted, clock);
        var saved = await WaitForClosedAsync(seed.TicketId);
        var endpointDataSource = restarted.Services.GetRequiredService<Microsoft.AspNetCore.Routing.EndpointDataSource>();
        Assert.DoesNotContain(endpointDataSource.Endpoints.OfType<Microsoft.AspNetCore.Routing.RouteEndpoint>(),
            endpoint => endpoint.RoutePattern.RawText?.Contains("AutoClose", StringComparison.OrdinalIgnoreCase) == true);
        Assert.Equal<DateTimeOffset?>(restartedAt, saved.ClosedAtUtc);
        Assert.NotEqual(seed.Version, saved.Version);
        await AssertSystemHistoryAsync(seed.TicketId, restartedAt);
        var before = await SnapshotAsync();
        var options = new WebApplicationFactoryClientOptions
        {
            BaseAddress = new Uri("https://localhost"), AllowAutoRedirect = false, HandleCookies = true
        };
        using var requester = restarted.CreateClient(options);
        using var technician = restarted.CreateClient(options);
        using var coordinator = restarted.CreateClient(options);
        using var other = restarted.CreateClient(options);
        await SignInAsync(requester, "requester");
        await SignInAsync(technician, "technician");
        await SignInAsync(coordinator, "coordinator");
        await SignInAsync(other, "requester-two");
        foreach (var client in new[] { requester, technician, coordinator })
        {
            var html = await GetPageAsync(client, DetailsRoute(seed.TicketId));
            Assert.Contains("Automatically closed", html);
            Assert.Contains("<td data-label=\"Actor ID\" class=\"text-break\">System</td>", html);
            Assert.DoesNotContain(CloseRoute(seed.TicketId), html);
            Assert.DoesNotContain($"/Tickets/Reopen/{seed.TicketId}", html);
            using var get = await client.GetAsync($"/Tickets/AutoClose/{seed.TicketId}");
            Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
            using var form = new FormUrlEncodedContent(new Dictionary<string, string> { ["ExpectedVersion"] = saved.Version.ToString() });
            using var post = await client.PostAsync($"/Tickets/AutoClose/{seed.TicketId}", form);
            // An unmapped or method-rejected POST must not reach a mutation command.
            Assert.Contains(post.StatusCode, new[] { HttpStatusCode.NotFound, HttpStatusCode.MethodNotAllowed });
        }
        using var denied = await other.GetAsync(DetailsRoute(seed.TicketId));
        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);
        var dashboard = await GetPageAsync(coordinator, "/Operations/Dashboard");
        Assert.Contains("id=\"status-Closed\" class=\"text-end\">1</td>", dashboard);
        Assert.Contains("id=\"status-Resolved\" class=\"text-end\">0</td>", dashboard);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task AutomaticClosureWorker_FailedAudit_ShouldRetryOnNextTick()
    {
        now = DateTimeOffset.UtcNow.AddHours(-73);
        var seed = await SeedAsync();
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            await db.Database.ExecuteSqlRawAsync("""
                CREATE TRIGGER fail_worker_history BEFORE INSERT ON TicketHistoryEntries
                WHEN NEW.OperationType = 'AutoCloseTicket'
                BEGIN SELECT RAISE(ABORT, 'Synthetic worker audit failure'); END;
                """);
        }
        var before = await SnapshotAsync();
        var clock = new SweepClock(DateTimeOffset.UtcNow);
        await using var host = WorkerHost(clock);
        var timer = await StartWorkerAsync(host, clock);
        Assert.Equal(before, await SnapshotAsync());
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            await db.Database.ExecuteSqlRawAsync("DROP TRIGGER fail_worker_history;");
        }
        var retryAt = clock.GetUtcNow().AddSeconds(60);
        clock.Set(retryAt);
        timer.Fire();
        var saved = await WaitForClosedAsync(seed.TicketId);
        Assert.Equal<DateTimeOffset?>(retryAt, saved.ClosedAtUtc);
        await AssertSystemHistoryAsync(seed.TicketId, retryAt);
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
