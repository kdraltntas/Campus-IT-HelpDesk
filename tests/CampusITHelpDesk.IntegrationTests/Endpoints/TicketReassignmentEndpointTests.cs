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

public sealed class TicketReassignmentEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Reassignment-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-reassignment-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;

    public TicketReassignmentEndpointTests(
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

    private static string ReassignRoute(Guid id) =>
        $"/Tickets/Reassign/{id}";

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
                "Reassignment workflow test ticket",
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

    private static Dictionary<string, string> Fields(
        string token, Guid version, Guid technicianId) =>
        new()
        {
            ["ReplacementId"] = technicianId.ToString(),
            ["ExpectedVersion"] = version.ToString(),
            ["__RequestVerificationToken"] = token
        };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client,
        Guid id,
        Dictionary<string, string> fields)
    {
        using var form = new FormUrlEncodedContent(fields);

        return await client.PostAsync(ReassignRoute(id), form);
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

    [Theory]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    public async Task ValidReassignment_ShouldPersistAndTransferAccess(
        TicketStatus status)
    {
        using var coordinator = CreateClient();
        using var former = CreateClient();
        using var replacement = CreateClient();
        using var requester = CreateClient();

        var seed = await SeedAsync(status);
        var currentId = await AccountIdAsync("technician");
        var replacementId = await AccountIdAsync("technician-two");

        var currentActive = status != TicketStatus.Resolved;

        if (!currentActive)
        {
            await DeactivateAsync("technician");
        }

        await SignInAsync(coordinator, "coordinator");
        await SignInAsync(replacement, "technician-two");
        await SignInAsync(requester, "requester");

        if (currentActive)
        {
            await SignInAsync(former, "technician");

            var oldDetails = await GetPageAsync(
                former, DetailsRoute(seed.TicketId));

            Assert.DoesNotContain(
                ReassignRoute(seed.TicketId), oldDetails);
        }

        using (var beforeAccess = await replacement.GetAsync(
            DetailsRoute(seed.TicketId)))
        {
            Assert.Equal(
                HttpStatusCode.NotFound, beforeAccess.StatusCode);
        }

        var before = await ReadTicketAsync(seed.TicketId);

        var details = await GetPageAsync(
            coordinator, DetailsRoute(seed.TicketId));

        Assert.Contains(ReassignRoute(seed.TicketId), details);
        Assert.DoesNotContain(
            $"/Tickets/Assign/{seed.TicketId}", details);

        using var get = await coordinator.GetAsync(
            ReassignRoute(seed.TicketId));

        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
        Assert.True(get.Headers.CacheControl?.NoStore == true);

        var html = await get.Content.ReadAsStringAsync();

        Assert.Contains("Reassign technician", html);
        Assert.Contains("Select replacement technician", html);
        Assert.Contains(currentId.ToString(), html);
        Assert.Contains($"value=\"{replacementId}\"", html);

        Assert.DoesNotContain($"value=\"{currentId}\"", html);
        Assert.DoesNotContain($"value=\"{seed.RequesterId}\"", html);
        Assert.DoesNotContain($"value=\"{seed.CoordinatorId}\"", html);

        if (!currentActive)
        {
            Assert.Contains("Inactive", html);
        }

        Assert.Equal(seed.Version,
            Guid.Parse(InputValue(html, "ExpectedVersion")));

        var fields = Fields(Token(html), seed.Version, replacementId);

        // Overposted fields must not alter trusted ticket data.
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TicketId"] = Guid.NewGuid().ToString();
        fields["ActorId"] = seed.RequesterId.ToString();
        fields["RequesterId"] = replacementId.ToString();
        fields["TechnicianId"] = currentId.ToString();
        fields["Status"] = "Closed";
        fields["Priority"] = "Critical";
        fields["ResolutionNote"] = "Injected resolution";
        fields["ResponseDeadlineUtc"] =
            DateTimeOffset.UtcNow.AddDays(10).ToString("O");
        fields["InitialResponseAtUtc"] =
            DateTimeOffset.UtcNow.ToString("O");

        using var response = await PostAsync(
            coordinator, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(DetailsRoute(seed.TicketId),
            response.Headers.Location!.OriginalString);

        var destination = DetailsRoute(seed.TicketId);
        Assert.Contains("Ticket reassigned.", await GetPageAsync(coordinator, destination));
        Assert.DoesNotContain("Ticket reassigned.", await GetPageAsync(coordinator, destination));

        var saved = await ReadTicketAsync(seed.TicketId);

        Assert.Equal<Guid?>(replacementId, saved.TechnicianId);
        Assert.NotEqual(seed.Version, saved.Version);

        Assert.Equal(before.Status, saved.Status);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.Equal(before.Title, saved.Title);
        Assert.Equal(before.Description, saved.Description);
        Assert.Equal(before.Location, saved.Location);
        Assert.Equal(before.Category, saved.Category);
        Assert.Equal(before.Impact, saved.Impact);
        Assert.Equal(before.Priority, saved.Priority);
        Assert.Equal(before.CreatedAtUtc, saved.CreatedAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResolutionNote, saved.ResolutionNote);
        Assert.Equal(before.LatestResolvedAtUtc, saved.LatestResolvedAtUtc);
        Assert.Equal(before.ClosedAtUtc, saved.ClosedAtUtc);

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var history = await db.TicketHistoryEntries
                .AsNoTracking()
                .Where(x => x.TicketId == seed.TicketId)
                .ToListAsync();

            Assert.Equal(4, history.Count);

            var entry = Assert.Single(history,
                x => x.OperationType == "ReassignTechnician");

            Assert.Equal(seed.CoordinatorId, entry.ActorId);
            Assert.Equal(currentId.ToString(), entry.PreviousValue);
            Assert.Equal(replacementId.ToString(), entry.NewValue);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        }

        if (currentActive)
        {
            using var formerAccess = await former.GetAsync(
                DetailsRoute(seed.TicketId));

            Assert.Equal(
                HttpStatusCode.NotFound, formerAccess.StatusCode);
        }

        var newDetails = await GetPageAsync(
            replacement, DetailsRoute(seed.TicketId));

        Assert.Contains("ReassignTechnician", newDetails);
        Assert.DoesNotContain(ReassignRoute(seed.TicketId), newDetails);

        var requesterDetails = await GetPageAsync(
            requester, DetailsRoute(seed.TicketId));

        Assert.Contains("ReassignTechnician", requesterDetails);

        Assert.DoesNotContain(
            ReassignRoute(seed.TicketId), requesterDetails);
    }

    [Theory]
    [InlineData(TicketStatus.Open, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Closed, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Requester)]
    public async Task InvalidLifecycle_ShouldRejectGetAndPost(
        TicketStatus status, bool active, string role)
    {
        using var client = CreateClient();
        var seed = await SeedAsync(status);
        var eligible = await SeedAsync();

        await SetAccountStateAsync("technician", active, role);
        await SignInAsync(client, "coordinator");

        var replacementId = await AccountIdAsync("technician-two");

        var eligibleHtml = await GetPageAsync(
            client, ReassignRoute(eligible.TicketId));

        var details = await GetPageAsync(
            client, DetailsRoute(seed.TicketId));

        Assert.DoesNotContain(ReassignRoute(seed.TicketId), details);

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ReassignRoute(seed.TicketId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client, seed.TicketId,
            Fields(Token(eligibleHtml), seed.Version, replacementId));

        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(null)]
    [InlineData("requester")]
    [InlineData("technician")]
    public async Task UnauthorizedActor_ShouldRejectGetAndPost(
        string? userName)
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        var html = await GetPageAsync(client, "/Account/Login");
        var token = Token(html);

        if (userName is not null)
        {
            await SignInAsync(client, userName);
            token = Token(await GetPageAsync(client, "/Dashboard"));
        }

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ReassignRoute(seed.TicketId));

        using var post = await PostAsync(
            client, seed.TicketId,
            Fields(token, seed.Version, replacementId));

        if (userName is null)
        {
            AssertLoginRedirect(get);
            AssertLoginRedirect(post);
        }
        else
        {
            Assert.Equal(HttpStatusCode.Forbidden, get.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, post.StatusCode);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("same")]
    [InlineData("inactive")]
    [InlineData("requester")]
    [InlineData("coordinator")]
    [InlineData("missing")]
    public async Task InvalidReplacement_ShouldRejectWithoutMutation(
        string selection)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();

        if (selection == "inactive")
        {
            await DeactivateAsync("technician-two");
        }

        var selected = selection switch
        {
            "same" => await AccountIdAsync("technician"),
            "inactive" => await AccountIdAsync("technician-two"),
            "requester" => seed.RequesterId,
            "coordinator" => seed.CoordinatorId,
            _ => Guid.NewGuid()
        };

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        Assert.DoesNotContain($"value=\"{selected}\"", html);

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId,
            Fields(Token(html), seed.Version, selected));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("malformed-replacement")]
    [InlineData("malformed-version")]
    [InlineData("missing-replacement")]
    [InlineData("missing-version")]
    [InlineData("duplicate-replacement")]
    [InlineData("duplicate-version")]
    public async Task InvalidForm_ShouldRejectWithoutMutation(
        string invalidField)
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version, replacementId);

        switch (invalidField)
        {
            case "malformed-replacement":
                fields["ReplacementId"] = "invalid-guid";
                break;

            case "malformed-version":
                fields["ExpectedVersion"] = "invalid-guid";
                break;

            case "missing-replacement":
                fields.Remove("ReplacementId");
                break;

            case "missing-version":
                fields.Remove("ExpectedVersion");
                break;
        }

        var submitted = fields.ToList();

        if (invalidField == "duplicate-replacement")
        {
            submitted.Add(new(
                "ReplacementId", Guid.NewGuid().ToString()));
        }

        if (invalidField == "duplicate-version")
        {
            submitted.Add(new(
                "ExpectedVersion", Guid.NewGuid().ToString()));
        }

        var before = await SnapshotAsync();

        using var form = new FormUrlEncodedContent(submitted);

        using var response = await client.PostAsync(
            ReassignRoute(seed.TicketId), form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingAntiforgeryToken_ShouldReject()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version, replacementId);

        fields.Remove("__RequestVerificationToken");

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task CompetingForms_ShouldRejectStaleReassignment()
    {
        using var first = CreateClient();
        using var second = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(first, "coordinator");
        await SignInAsync(second, "coordinator");

        var firstHtml = await GetPageAsync(
            first, ReassignRoute(seed.TicketId));

        var secondHtml = await GetPageAsync(
            second, ReassignRoute(seed.TicketId));

        Assert.Equal(seed.Version,
            Guid.Parse(InputValue(firstHtml, "ExpectedVersion")));

        Assert.Equal(seed.Version,
            Guid.Parse(InputValue(secondHtml, "ExpectedVersion")));

        using var winner = await PostAsync(
            first, seed.TicketId,
            Fields(Token(firstHtml), seed.Version, replacementId));

        Assert.Equal(HttpStatusCode.Redirect, winner.StatusCode);

        var winningState = await SnapshotAsync();

        using var loser = await PostAsync(
            second, seed.TicketId,
            Fields(Token(secondHtml), seed.Version, replacementId));

        Assert.Equal(HttpStatusCode.Conflict, loser.StatusCode);

        var error = await loser.Content.ReadAsStringAsync();

        Assert.Contains("Reload reassignment", error);
        Assert.DoesNotContain("name=\"ReplacementId\"", error);

        Assert.Equal(winningState, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AccountStateChangedAfterFormLoad_ShouldReject(
        bool reactivateCurrent)
    {
        using var client = CreateClient();

        var seed = await SeedAsync(
            reactivateCurrent
                ? TicketStatus.Resolved
                : TicketStatus.Assigned);

        if (reactivateCurrent)
        {
            await DeactivateAsync("technician");
        }

        await SignInAsync(client, "coordinator");

        var replacementId = await AccountIdAsync("technician-two");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        if (reactivateCurrent)
        {
            await SetAccountStateAsync("technician", true);
        }
        else
        {
            await DeactivateAsync("technician-two");
        }

        var before = await SnapshotAsync();

        using var post = await PostAsync(
            client, seed.TicketId,
            Fields(Token(html), seed.Version, replacementId));

        Assert.Equal(
            reactivateCurrent
                ? HttpStatusCode.Conflict
                : HttpStatusCode.BadRequest,
            post.StatusCode);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task NoEligibleReplacement_ShouldDisableSubmission()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();

        await DeactivateAsync("technician-two");
        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        Assert.Contains("No eligible technicians are available.", html);
        Assert.DoesNotContain("name=\"ReplacementId\"", html);
        Assert.Contains("Reload reassignment", html);
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        var missingId = Guid.NewGuid();
        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ReassignRoute(missingId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client, missingId,
            Fields(Token(html), seed.Version, replacementId));

        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task DeactivatedCoordinator_ShouldLoseReassignmentAccess()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        await DeactivateAsync("coordinator");

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            ReassignRoute(seed.TicketId));

        AssertLoginRedirect(get);

        using var post = await PostAsync(
            client, seed.TicketId,
            Fields(Token(html), seed.Version, replacementId));

        AssertLoginRedirect(post);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldReturn503AndRollback()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var replacementId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, ReassignRoute(seed.TicketId));

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            await db.Database.ExecuteSqlRawAsync(
                """
                CREATE TRIGGER fail_reassignment_http_history
                BEFORE INSERT ON TicketHistoryEntries
                WHEN NEW.OperationType = 'ReassignTechnician'
                BEGIN
                    SELECT RAISE(ABORT, 'Synthetic HTTP history failure');
                END;
                """);
        }

        var before = await SnapshotAsync();

        using var post = await PostAsync(
            client, seed.TicketId,
            Fields(Token(html), seed.Version, replacementId));

        Assert.Equal(
            HttpStatusCode.ServiceUnavailable, post.StatusCode);

        var error = await post.Content.ReadAsStringAsync();

        Assert.Contains("Reload reassignment", error);
        Assert.DoesNotContain("name=\"ReplacementId\"", error);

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
