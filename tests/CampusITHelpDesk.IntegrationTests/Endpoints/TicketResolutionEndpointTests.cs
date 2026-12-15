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

public sealed class TicketResolutionEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Resolution-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-resolution-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;
    private DateTimeOffset now = DateTimeOffset.UtcNow;

    private sealed class FixedTimeProvider(Func<DateTimeOffset> getNow) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => getNow();
    }

    public TicketResolutionEndpointTests(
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

    private static string ResolveRoute(Guid id) =>
        $"/Tickets/Resolve/{id}";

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
        TicketStatus status = TicketStatus.InProgress)
    {
        using var scope = factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts.ToDictionaryAsync(
            account => account.UserName,
            account => account.Id);

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Resolution workflow test ticket",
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

            if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
            {
                db.TicketHistoryEntries.AddRange(ticket.StartWork(current, ticket.CreatedAtUtc.AddMinutes(30)));
            }

            var entry = db.Entry(ticket);
            entry.Property(x => x.Status).CurrentValue = status;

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
        ["ResolutionNote"] = ValidNote,
        ["__RequestVerificationToken"] = token
    };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client, Guid id, IEnumerable<KeyValuePair<string, string>> fields)
    {
        using var form = new FormUrlEncodedContent(fields);
        return await client.PostAsync(ResolveRoute(id), form);
    }


    private const string ValidNote = "Campus network configuration restored.";

    [Fact]
    public async Task ShortNote_ShouldPreserveEncodedInputAndAllowOneSuccessfulRetry()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
        var before = await SnapshotAsync();
        const string note = "  </textarea>\n& <b>  ";
        var fields = Fields(Token(html), seed.Version);
        fields["ResolutionNote"] = note;
        using var invalid = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, invalid.StatusCode);
        Assert.True(invalid.Headers.CacheControl?.NoStore);
        Assert.Equal(before, await SnapshotAsync());
        var form = await invalid.Content.ReadAsStringAsync();
        var textarea = Regex.Match(form, @"<textarea\b([^>]*)>(.*?)</textarea>", RegexOptions.Singleline);
        Assert.True(textarea.Success);
        Assert.Contains("autofocus", textarea.Groups[1].Value);
        Assert.Contains("aria-invalid=\"true\"", textarea.Groups[1].Value);
        Assert.Contains("aria-describedby=\"resolution-error resolution-help\"", textarea.Groups[1].Value);
        Assert.Equal(note, WebUtility.HtmlDecode(textarea.Groups[2].Value.TrimStart('\r', '\n')));
        Assert.Contains("20 non-whitespace", form);
        Assert.Contains("Spaces, tabs and line breaks do not count", form);
        Assert.DoesNotContain("Ticket resolved.", form);
        var version = Guid.Parse(InputValue(form, "ExpectedVersion"));
        Assert.Equal(seed.Version, version);

        using var retry = await PostAsync(client, seed.TicketId, Fields(Token(form), version));
        Assert.Equal(HttpStatusCode.Redirect, retry.StatusCode);
        var route = DetailsRoute(seed.TicketId);
        var result = await GetPageAsync(client, route);
        Assert.Contains("role=\"status\"", result);
        Assert.Contains("Ticket resolved.", result);
        Assert.DoesNotContain("Ticket resolved.", await GetPageAsync(client, route));
        Assert.Equal(ValidNote, (await ReadTicketAsync(seed.TicketId)).ResolutionNote);
        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
        Assert.Equal(1, await db.TicketHistoryEntries.CountAsync(
            entry => entry.TicketId == seed.TicketId && entry.OperationType == "ResolveTicket"));
    }

    [Theory]
    [InlineData("other-ticket")]
    [InlineData("other-account")]
    [InlineData("new-session")]
    [InlineData("failed-post")]
    public async Task PendingConfirmation_ShouldNotSurviveUnrelatedOrFailedActions(string scenario)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);

        if (scenario == "other-ticket")
        {
            var other = await SeedAsync();
            var unrelated = await GetPageAsync(client, DetailsRoute(other.TicketId));
            Assert.DoesNotContain("Ticket resolved.", unrelated);
        }
        else if (scenario == "failed-post")
        {
            using var stale = await PostAsync(client, seed.TicketId, fields);
            Assert.Equal(HttpStatusCode.Conflict, stale.StatusCode);
        }
        else
        {
            using var logoutForm = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = Token(html)
            });
            using var logout = await client.PostAsync("/Account/Logout", logoutForm);
            Assert.Equal(HttpStatusCode.Redirect, logout.StatusCode);
            await SignInAsync(client, scenario == "other-account" ? "requester" : "technician");
        }

        var details = await GetPageAsync(client, DetailsRoute(seed.TicketId));
        Assert.DoesNotContain("Ticket resolved.", details);
    }

    [Theory]
    [InlineData("requester", "My tickets")]
    [InlineData("technician", "Assigned tickets")]
    [InlineData("coordinator", "All tickets")]
    public async Task Navigation_ShouldMatchAuthorizedRole(string account, string heading)
    {
        using var client = CreateClient();
        await SignInAsync(client, account);
        var list = await GetPageAsync(client, "/Tickets");
        var nav = Regex.Match(list, @"<nav\b.*?</nav>", RegexOptions.Singleline).Value;
        Assert.Contains("Campus IT Help Desk", nav);
        Assert.Contains(heading, nav);
        Assert.DoesNotContain("Privacy", nav);
        Assert.Contains("Privacy", list);
        Assert.Equal(account == "coordinator", nav.Contains("Operations Dashboard"));
        Assert.Equal(account == "requester", nav.Contains("/Tickets/Create"));
        using var operations = await client.GetAsync("/Operations/Dashboard");
        Assert.Equal(account == "coordinator" ? HttpStatusCode.OK : HttpStatusCode.Forbidden,
            operations.StatusCode);

        if (account == "requester")
        {
            var create = await GetPageAsync(client, "/Tickets/Create");
            Assert.Contains("aria-describedby=\"location-help\"", create);
            Assert.Contains("B-204", create);
            Assert.Contains("remote setup", create);
            Assert.Contains("1 to 200 characters after trimming", create);
        }
    }

    [Fact]
    public async Task AssignedTechnician_ShouldResolveAndIgnoreOverposting()
    {
        using var technician = CreateClient();
        using var requester = CreateClient();
        var seed = await SeedAsync();
        var actorId = await AccountIdAsync("technician");
        await SignInAsync(technician, "technician");
        await SignInAsync(requester, "requester");
        var details = await GetPageAsync(technician, DetailsRoute(seed.TicketId));
        Assert.Contains(ResolveRoute(seed.TicketId), details);
        Assert.DoesNotContain(ResolveRoute(seed.TicketId), await GetPageAsync(requester, DetailsRoute(seed.TicketId)));
        var before = await ReadTicketAsync(seed.TicketId);
        using var get = await technician.GetAsync(ResolveRoute(seed.TicketId));
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.True(get.Headers.CacheControl?.NoStore == true);
        var html = await get.Content.ReadAsStringAsync();
        Assert.Equal(seed.Version, Guid.Parse(InputValue(html, "ExpectedVersion")));
        const string note = "  Network restored successfully.\n<script>alert(1)</script>  ";
        var fields = Fields(Token(html), seed.Version);
        fields["ResolutionNote"] = note;
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TicketId"] = Guid.NewGuid().ToString();
        fields["ActorId"] = seed.CoordinatorId.ToString();
        fields["TechnicianId"] = seed.RequesterId.ToString();
        fields["Status"] = "Closed";
        fields["Priority"] = "Critical";
        fields["LatestResolvedAtUtc"] = now.AddDays(-10).ToString("O");
        fields["InitialResponseAtUtc"] = now.AddDays(-10).ToString("O");
        fields["ResponseDeadlineUtc"] = now.AddDays(10).ToString("O");
        using var post = await PostAsync(technician, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, post.StatusCode);
        Assert.Contains(DetailsRoute(seed.TicketId), post.Headers.Location!.OriginalString);
        var saved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Resolved, saved.Status);
        Assert.Equal(note, saved.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(now, saved.LatestResolvedAtUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(seed.Deadline, saved.ResponseDeadlineUtc);
        Assert.Equal<Guid?>(actorId, saved.TechnicianId);
        Assert.Equal(seed.RequesterId, saved.RequesterId);
        Assert.Equal(TicketPriority.Medium, saved.Priority);
        Assert.NotEqual(seed.Version, saved.Version);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var history = await db.TicketHistoryEntries.AsNoTracking().Where(x => x.TicketId == seed.TicketId).ToListAsync();
            Assert.Equal(6, history.Count);
            var transition = Assert.Single(history, x => x.OperationType == "ResolveTicket");
            var noteEntry = Assert.Single(history, x => x.OperationType == "ResolutionNote");
            Assert.Equal(actorId, transition.ActorId);
            Assert.Equal(now, transition.TimestampUtc);
            Assert.Equal("InProgress", transition.PreviousValue);
            Assert.Equal("Resolved", transition.NewValue);
            Assert.Equal(actorId, noteEntry.ActorId);
            Assert.Equal(now, noteEntry.TimestampUtc);
            Assert.Equal(note, noteEntry.NewValue);
        }
        var updated = await GetPageAsync(requester, DetailsRoute(seed.TicketId));
        Assert.Contains("Resolved", updated);
        Assert.Contains("ResolveTicket", updated);
        Assert.Contains("ResolutionNote", updated);
        Assert.Contains("&lt;script&gt;alert(1)&lt;/script&gt;", updated);
        Assert.DoesNotContain("<script>alert(1)</script>", updated);
        Assert.DoesNotContain(ResolveRoute(seed.TicketId), await GetPageAsync(technician, DetailsRoute(seed.TicketId)));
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
        using var get = await client.GetAsync(ResolveRoute(seed.TicketId));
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
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public async Task InvalidLifecycle_ShouldNotMutate(TicketStatus status)
    {
        using var client = CreateClient();
        var seed = await SeedAsync(status);
        await SignInAsync(client, "technician");
        var token = Token(await GetPageAsync(client, "/Dashboard"));
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(ResolveRoute(seed.TicketId));
        using var post = await PostAsync(client, seed.TicketId, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(status == TicketStatus.Open ? HttpStatusCode.NotFound : HttpStatusCode.Conflict, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("empty")]
    [InlineData("short")]
    [InlineData("whitespace")]
    [InlineData("duplicate")]
    public async Task InvalidResolutionNote_ShouldNotMutate(string scenario)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version).ToList();
        if (scenario == "duplicate")
        {
            fields.Add(new("ResolutionNote", ValidNote));
        }
        else
        {
            fields.RemoveAll(x => x.Key == "ResolutionNote");
            if (scenario != "missing")
            {
                var note = scenario switch
                {
                    "empty" => "",
                    "short" => "1234567890123456789 \t\u00A0",
                    _ => " \t\r\n\u2003"
                };
                fields.Add(new("ResolutionNote", note));
            }
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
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
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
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
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        fields.Remove("__RequestVerificationToken");
        var before = await SnapshotAsync();
        using var post = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task StaleForm_ShouldNotOverwriteResolution()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
        var fields = Fields(Token(html), seed.Version);
        using var first = await PostAsync(client, seed.TicketId, fields);
        Assert.Equal(HttpStatusCode.Redirect, first.StatusCode);
        var before = await SnapshotAsync();
        fields["ResolutionNote"] = "Different configuration restored.";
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
        var html = await GetPageAsync(client, ResolveRoute(seed.TicketId));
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
        var html = await GetPageAsync(former, ResolveRoute(seed.TicketId));
        var replacementId = await AccountIdAsync("technician-two");
        using (var scope = factory.Services.CreateScope())
        {
            var reassignment = scope.ServiceProvider.GetRequiredService<TicketReassignmentService>();
            var coordinator = new AuthorizationActor(seed.CoordinatorId, OperationalRoles.Coordinator, true, true);
            Assert.Equal(TicketAssignmentOutcome.Success, await reassignment.ReassignAsync(coordinator, seed.TicketId, replacementId, seed.Version));
        }
        var before = await SnapshotAsync();
        using var post = await PostAsync(former, seed.TicketId, Fields(Token(html), seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        var shortNote = Fields(Token(html), seed.Version);
        shortNote["ResolutionNote"] = "short";
        using var rejected = await PostAsync(former, seed.TicketId, shortNote);
        Assert.Equal(HttpStatusCode.NotFound, rejected.StatusCode);
        Assert.DoesNotContain("resolution-error", await rejected.Content.ReadAsStringAsync());
        Assert.Equal(before, await SnapshotAsync());
        await SignInAsync(replacement, "technician-two");
        var newForm = await GetPageAsync(replacement, ResolveRoute(seed.TicketId));
        Assert.NotEqual(seed.Version, Guid.Parse(InputValue(newForm, "ExpectedVersion")));
    }

    [Fact]
    public async Task MissingTicket_ShouldNotDiscloseOrMutate()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        await SignInAsync(client, "technician");
        var token = Token(await GetPageAsync(client, ResolveRoute(seed.TicketId)));
        var missing = Guid.NewGuid();
        var before = await SnapshotAsync();
        using var get = await client.GetAsync(ResolveRoute(missing));
        using var post = await PostAsync(client, missing, Fields(token, seed.Version));
        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    private static async Task SubmitWorkflowAsync(HttpClient client, string route, Guid ticketId,
        Dictionary<string, string>? values = null)
    {
        var html = await GetPageAsync(client, route);
        var fields = values ?? new Dictionary<string, string>();
        fields["ExpectedVersion"] = InputValue(html, "ExpectedVersion");
        fields["__RequestVerificationToken"] = Token(html);
        using var form = new FormUrlEncodedContent(fields);
        using var response = await client.PostAsync(route, form);
        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(DetailsRoute(ticketId), response.Headers.Location!.OriginalString);
    }

    [Fact]
    public async Task AT02_CompleteTechnicianAssignmentAndResolutionWorkflow()
    {
        using var coordinator = CreateClient();
        using var technician = CreateClient();
        using var requester = CreateClient();
        // SRS AT-02 precondition: an Open ticket exists. All subsequent operations are real HTTP commands.
        var seed = await SeedAsync(TicketStatus.Open);
        var technicianId = await AccountIdAsync("technician");
        await SignInAsync(coordinator, "coordinator");
        await SignInAsync(technician, "technician");
        await SignInAsync(requester, "requester");
        var original = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Open, original.Status);
        Assert.Null(original.InitialResponseAtUtc);
        Assert.Null(original.TechnicianId);
        Assert.Equal(original.CreatedAtUtc.AddHours(12), original.ResponseDeadlineUtc);
        Assert.Equal(seed.Deadline, original.ResponseDeadlineUtc);
        var highDeadline = original.CreatedAtUtc.AddHours(4);

        now = now.AddMinutes(1);
        var classifiedAt = now;
        await SubmitWorkflowAsync(coordinator, $"/Tickets/Classify/{seed.TicketId}", seed.TicketId,
            new() { ["Category"] = ((int)TicketCategory.AccountAndAccess).ToString(), ["Priority"] = ((int)TicketPriority.High).ToString() });
        var classified = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Open, classified.Status);
        Assert.Equal(TicketCategory.AccountAndAccess, classified.Category);
        Assert.Equal(TicketPriority.High, classified.Priority);
        Assert.Equal(highDeadline, classified.ResponseDeadlineUtc);
        Assert.NotEqual(original.Version, classified.Version);

        now = now.AddMinutes(1);
        var assignedAt = now;
        await SubmitWorkflowAsync(coordinator, $"/Tickets/Assign/{seed.TicketId}", seed.TicketId,
            new() { ["TechnicianId"] = technicianId.ToString() });
        var assigned = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Assigned, assigned.Status);
        Assert.Equal<Guid?>(technicianId, assigned.TechnicianId);
        Assert.Null(assigned.InitialResponseAtUtc);
        Assert.Equal(highDeadline, assigned.ResponseDeadlineUtc);
        Assert.NotEqual(classified.Version, assigned.Version);

        now = now.AddMinutes(1);
        var startedAt = now;
        await SubmitWorkflowAsync(technician, $"/Tickets/StartWork/{seed.TicketId}", seed.TicketId);
        var started = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.InProgress, started.Status);
        Assert.Equal<DateTimeOffset?>(startedAt, started.InitialResponseAtUtc);
        Assert.Equal(highDeadline, started.ResponseDeadlineUtc);
        Assert.NotEqual(assigned.Version, started.Version);

        now = now.AddMinutes(5);
        var resolvedAt = now;
        await SubmitWorkflowAsync(technician, ResolveRoute(seed.TicketId), seed.TicketId,
            new() { ["ResolutionNote"] = ValidNote });
        var resolved = await ReadTicketAsync(seed.TicketId);
        Assert.Equal(TicketStatus.Resolved, resolved.Status);
        Assert.Equal(ValidNote, resolved.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(startedAt, resolved.InitialResponseAtUtc);
        Assert.Equal<DateTimeOffset?>(resolvedAt, resolved.LatestResolvedAtUtc);
        Assert.Equal(highDeadline, resolved.ResponseDeadlineUtc);
        Assert.Equal<Guid?>(technicianId, resolved.TechnicianId);
        Assert.Equal(seed.RequesterId, resolved.RequesterId);
        Assert.Equal(TicketPriority.High, resolved.Priority);
        Assert.Equal(TicketCategory.AccountAndAccess, resolved.Category);
        Assert.NotEqual(started.Version, resolved.Version);
        Assert.Null(resolved.ClosedAtUtc);
        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<HelpDeskDbContext>();
            var history = await db.TicketHistoryEntries.AsNoTracking().Where(x => x.TicketId == seed.TicketId).ToListAsync();
            Assert.Equal(9, history.Count);
            var creation = Assert.Single(history, x => x.OperationType == "CreateTicket");
            Assert.Equal(seed.RequesterId, creation.ActorId);
            Assert.Equal(original.CreatedAtUtc, creation.TimestampUtc);
            var category = Assert.Single(history, x => x.OperationType == "ModifyCategory");
            Assert.Equal(seed.CoordinatorId, category.ActorId);
            Assert.Equal(classifiedAt, category.TimestampUtc);
            Assert.Equal("NetworkAndConnectivity", category.PreviousValue);
            Assert.Equal("AccountAndAccess", category.NewValue);
            var priority = Assert.Single(history, x => x.OperationType == "ModifyPriority");
            Assert.Equal(seed.CoordinatorId, priority.ActorId);
            Assert.Equal(classifiedAt, priority.TimestampUtc);
            Assert.Equal("Medium", priority.PreviousValue);
            Assert.Equal("High", priority.NewValue);
            var deadline = Assert.Single(history, x => x.OperationType == "ModifyResponseDeadline");
            Assert.Equal(seed.CoordinatorId, deadline.ActorId);
            Assert.Equal(classifiedAt, deadline.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, deadline.TimestampUtc.Offset);
            Assert.Equal(original.ResponseDeadlineUtc.ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadline.PreviousValue);
            Assert.Equal(highDeadline.ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadline.NewValue);
            var assignment = Assert.Single(history, x => x.OperationType == "AssignTechnician");
            Assert.Equal(seed.CoordinatorId, assignment.ActorId);
            Assert.Equal(assignedAt, assignment.TimestampUtc);
            Assert.Equal(technicianId.ToString(), assignment.NewValue);
            var assignedTransition = Assert.Single(history, x => x.OperationType == "ChangeStatus");
            Assert.Equal("Open", assignedTransition.PreviousValue);
            Assert.Equal("Assigned", assignedTransition.NewValue);
            Assert.Equal(assignedAt, assignedTransition.TimestampUtc);
            Assert.Equal(seed.CoordinatorId, assignedTransition.ActorId);
            var start = Assert.Single(history, x => x.OperationType == "StartWork");
            Assert.Equal(technicianId, start.ActorId);
            Assert.Equal(startedAt, start.TimestampUtc);
            Assert.Equal("Assigned", start.PreviousValue);
            Assert.Equal("InProgress", start.NewValue);
            var resolution = Assert.Single(history, x => x.OperationType == "ResolveTicket");
            Assert.Equal(technicianId, resolution.ActorId);
            Assert.Equal(resolvedAt, resolution.TimestampUtc);
            Assert.Equal("InProgress", resolution.PreviousValue);
            Assert.Equal("Resolved", resolution.NewValue);
            var noteEntry = Assert.Single(history, x => x.OperationType == "ResolutionNote");
            Assert.Equal(technicianId, noteEntry.ActorId);
            Assert.Equal(resolvedAt, noteEntry.TimestampUtc);
            Assert.Null(noteEntry.PreviousValue);
            Assert.Equal(ValidNote, noteEntry.NewValue);
        }
        var ownerDetails = await GetPageAsync(requester, DetailsRoute(seed.TicketId));
        Assert.Contains("Resolved", ownerDetails);
        Assert.Contains(ValidNote, ownerDetails);
        Assert.Contains("ResolveTicket", ownerDetails);
        Assert.Contains("ModifyResponseDeadline", ownerDetails);
        Assert.Contains("On Time", ownerDetails);
        Assert.DoesNotContain(ResolveRoute(seed.TicketId), ownerDetails);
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
