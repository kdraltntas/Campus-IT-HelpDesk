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

public sealed class TicketAssignmentEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string Password = "Synthetic-Assignment-Test!42";

    private readonly string databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-assignment-http-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> factory;

    public TicketAssignmentEndpointTests(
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

    private static string AssignRoute(Guid id) =>
        $"/Tickets/Assign/{id}";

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
                "Assignment workflow test ticket",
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
        string token, Guid version, Guid technicianId) =>
        new()
        {
            ["TechnicianId"] = technicianId.ToString(),
            ["ExpectedVersion"] = version.ToString(),
            ["__RequestVerificationToken"] = token
        };

    private static async Task<HttpResponseMessage> PostAsync(
        HttpClient client,
        Guid id,
        Dictionary<string, string> fields)
    {
        using var form = new FormUrlEncodedContent(fields);

        return await client.PostAsync(AssignRoute(id), form);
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

    [Fact]
    public async Task ValidAssignment_ShouldPersistAndGrantTechnicianAccess()
    {
        var seed = await SeedAsync();

        var technicianId = await AccountIdAsync("technician");
        var otherTechnicianId = await AccountIdAsync("technician-two");

        using var coordinator = CreateClient();
        using var technician = CreateClient();
        using var otherTechnician = CreateClient();
        using var requester = CreateClient();

        await SignInAsync(coordinator, "coordinator");
        await SignInAsync(technician, "technician");
        await SignInAsync(otherTechnician, "technician-two");
        await SignInAsync(requester, "requester");

        using (var beforeAccess = await technician.GetAsync(
            DetailsRoute(seed.TicketId)))
        {
            Assert.Equal(
                HttpStatusCode.NotFound, beforeAccess.StatusCode);
        }

        var details = await GetPageAsync(
            coordinator, DetailsRoute(seed.TicketId));

        Assert.Contains(AssignRoute(seed.TicketId), details);

        var html = await GetPageAsync(
            coordinator, AssignRoute(seed.TicketId));

        Assert.Contains("Assign technician", html);
        Assert.Contains("Select technician", html);
        Assert.Contains($"value=\"{technicianId}\"", html);
        Assert.Contains($"value=\"{otherTechnicianId}\"", html);
        Assert.DoesNotContain($"value=\"{seed.RequesterId}\"", html);
        Assert.DoesNotContain($"value=\"{seed.CoordinatorId}\"", html);

        Assert.Equal(
            seed.Version,
            Guid.Parse(InputValue(html, "ExpectedVersion")));

        var fields = Fields(Token(html), seed.Version, technicianId);

        // Unrelated fields must not affect the assignment.
        fields["Id"] = Guid.NewGuid().ToString();
        fields["TicketId"] = Guid.NewGuid().ToString();
        fields["RequesterId"] = otherTechnicianId.ToString();
        fields["ActorId"] = seed.RequesterId.ToString();
        fields["Status"] = "Closed";
        fields["Priority"] = "Critical";
        fields["InitialResponseAtUtc"] = DateTimeOffset.UtcNow.ToString("O");
        fields["ResponseDeadlineUtc"] =
            DateTimeOffset.UtcNow.AddDays(10).ToString("O");

        using var response = await PostAsync(
            coordinator, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.Redirect, response.StatusCode);
        Assert.Contains(
            DetailsRoute(seed.TicketId),
            response.Headers.Location!.OriginalString);

        var destination = DetailsRoute(seed.TicketId);
        Assert.Contains("Technician assigned.", await GetPageAsync(coordinator, destination));
        Assert.DoesNotContain("Technician assigned.", await GetPageAsync(coordinator, destination));

        using (var scope = factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var ticket = await db.Tickets.AsNoTracking().SingleAsync();

            Assert.Equal(seed.TicketId, ticket.Id);
            Assert.Equal(seed.RequesterId, ticket.RequesterId);
            Assert.Equal(TicketStatus.Assigned, ticket.Status);
            Assert.Equal<Guid?>(technicianId, ticket.TechnicianId);
            Assert.Equal(TicketPriority.Medium, ticket.Priority);
            Assert.Equal(TicketCategory.NetworkAndConnectivity,
                ticket.Category);
            Assert.Equal(seed.Deadline, ticket.ResponseDeadlineUtc);
            Assert.Null(ticket.InitialResponseAtUtc);
            Assert.NotEqual(seed.Version, ticket.Version);

            var history = await db.TicketHistoryEntries
                .AsNoTracking().ToListAsync();

            Assert.Equal(3, history.Count);

            var assignment = Assert.Single(history,
                x => x.OperationType == "AssignTechnician");

            var status = Assert.Single(history,
                x => x.OperationType == "ChangeStatus");

            Assert.Null(assignment.PreviousValue);
            Assert.Equal(technicianId.ToString(), assignment.NewValue);
            Assert.Equal("Open", status.PreviousValue);
            Assert.Equal("Assigned", status.NewValue);

            foreach (var entry in new[] { assignment, status })
            {
                Assert.Equal(seed.TicketId, entry.TicketId);
                Assert.Equal(seed.CoordinatorId, entry.ActorId);
                Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
            }

            Assert.Equal(assignment.TimestampUtc, status.TimestampUtc);
        }

        var technicianDetails = await GetPageAsync(
            technician, DetailsRoute(seed.TicketId));

        Assert.Contains("Assigned", technicianDetails);
        Assert.Contains("AssignTechnician", technicianDetails);
        Assert.DoesNotContain(AssignRoute(seed.TicketId),
            technicianDetails);

        var requesterDetails = await GetPageAsync(
            requester, DetailsRoute(seed.TicketId));

        Assert.Contains("Assigned", requesterDetails);
        Assert.DoesNotContain(AssignRoute(seed.TicketId),
            requesterDetails);

        var coordinatorDetails = await GetPageAsync(
            coordinator, DetailsRoute(seed.TicketId));

        Assert.DoesNotContain(AssignRoute(seed.TicketId),
            coordinatorDetails);

        using var otherAccess = await otherTechnician.GetAsync(
            DetailsRoute(seed.TicketId));

        Assert.Equal(HttpStatusCode.NotFound, otherAccess.StatusCode);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("requester")]
    [InlineData("technician")]
    public async Task UnauthorizedAccess_ShouldRejectGetAndPost(
        string? userName)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        var loginHtml = await GetPageAsync(client, "/Account/Login");
        var token = Token(loginHtml);

        if (userName is not null)
        {
            await SignInAsync(client, userName);

            var dashboard = await GetPageAsync(client, "/Dashboard");
            token = Token(dashboard);
        }

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(AssignRoute(seed.TicketId));

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(token, seed.Version, technicianId));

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
    [InlineData("missing")]
    [InlineData("inactive")]
    [InlineData("requester")]
    [InlineData("coordinator")]
    public async Task IneligibleTechnician_ShouldRejectSubmission(
        string selection)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();

        await DeactivateAsync("technician-two");

        var selected = selection switch
        {
            "inactive" => await AccountIdAsync("technician-two"),
            "requester" => seed.RequesterId,
            "coordinator" => seed.CoordinatorId,
            _ => Guid.NewGuid()
        };

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        Assert.DoesNotContain($"value=\"{selected}\"", html);

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(html), seed.Version, selected));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("malformed-technician")]
    [InlineData("malformed-version")]
    [InlineData("missing-technician")]
    [InlineData("missing-version")]
    [InlineData("duplicate-technician")]
    public async Task InvalidForm_ShouldRejectWithoutMutation(
        string invalidField)
    {
        using var client = CreateClient();
        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version, technicianId);

        switch (invalidField)
        {
            case "malformed-technician":
                fields["TechnicianId"] = "invalid-guid";
                break;
            case "malformed-version":
                fields["ExpectedVersion"] = "invalid-guid";
                break;
            case "missing-technician":
                fields.Remove("TechnicianId");
                break;
            case "missing-version":
                fields.Remove("ExpectedVersion");
                break;
        }

        var submitted = fields.ToList();

        if (invalidField == "duplicate-technician")
        {
            submitted.Add(new KeyValuePair<string, string>(
                "TechnicianId",
                Guid.NewGuid().ToString()));
        }

        var before = await SnapshotAsync();

        using var form = new FormUrlEncodedContent(submitted);

        using var response = await client.PostAsync(
            AssignRoute(seed.TicketId), form);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task MissingAntiforgeryToken_ShouldRejectSubmission()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        var fields = Fields(Token(html), seed.Version, technicianId);
        fields.Remove("__RequestVerificationToken");

        var before = await SnapshotAsync();

        using var response = await PostAsync(
            client, seed.TicketId, fields);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task CompetingForms_ShouldRejectStaleAssignment()
    {
        using var first = CreateClient();
        using var second = CreateClient();

        var seed = await SeedAsync();
        var firstTechnician = await AccountIdAsync("technician");
        var secondTechnician = await AccountIdAsync("technician-two");

        await SignInAsync(first, "coordinator");
        await SignInAsync(second, "coordinator");

        var firstHtml = await GetPageAsync(
            first, AssignRoute(seed.TicketId));

        var secondHtml = await GetPageAsync(
            second, AssignRoute(seed.TicketId));

        Assert.Equal(seed.Version,
            Guid.Parse(InputValue(firstHtml, "ExpectedVersion")));

        Assert.Equal(seed.Version,
            Guid.Parse(InputValue(secondHtml, "ExpectedVersion")));

        using var winner = await PostAsync(
            first,
            seed.TicketId,
            Fields(Token(firstHtml), seed.Version, firstTechnician));

        Assert.Equal(HttpStatusCode.Redirect, winner.StatusCode);

        var winningState = await SnapshotAsync();

        using var loser = await PostAsync(
            second,
            seed.TicketId,
            Fields(Token(secondHtml), seed.Version, secondTechnician));

        Assert.Equal(HttpStatusCode.Conflict, loser.StatusCode);

        var error = await loser.Content.ReadAsStringAsync();

        Assert.Contains("Reload assignment", error);
        Assert.DoesNotContain("type=\"submit\" class=\"btn btn-primary\"",
            error);

        Assert.Equal(winningState, await SnapshotAsync());

        using var scope = factory.Services.CreateScope();
        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var saved = await db.Tickets.SingleAsync();

        Assert.Equal<Guid?>(firstTechnician, saved.TechnicianId);
        Assert.Equal(TicketStatus.Assigned, saved.Status);
        Assert.Equal(3, await db.TicketHistoryEntries.CountAsync());
    }

    [Theory]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public async Task IneligibleLifecycle_ShouldRejectGetAndPost(
        TicketStatus status)
    {
        using var client = CreateClient();

        var seed = await SeedAsync(status);
        var eligible = await SeedAsync();
        var technicianId = await AccountIdAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var eligibleHtml = await GetPageAsync(
            client, AssignRoute(eligible.TicketId));

        var details = await GetPageAsync(
            client, DetailsRoute(seed.TicketId));

        Assert.DoesNotContain(AssignRoute(seed.TicketId), details);

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            AssignRoute(seed.TicketId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(eligibleHtml), seed.Version, technicianId));

        Assert.Equal(HttpStatusCode.Conflict, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task TechnicianDeactivatedAfterFormLoad_ShouldReject()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        Assert.Contains($"value=\"{technicianId}\"", html);

        await DeactivateAsync("technician");

        var before = await SnapshotAsync();

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(html), seed.Version, technicianId));

        Assert.Equal(HttpStatusCode.BadRequest, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task NoEligibleTechnicians_ShouldDisableSubmission()
    {
        using var client = CreateClient();
        var seed = await SeedAsync();

        await DeactivateAsync("technician");
        await DeactivateAsync("technician-two");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        Assert.Contains("No eligible technicians are available.", html);
        Assert.DoesNotContain("name=\"TechnicianId\"", html);
        Assert.Contains("Reload assignment", html);
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        var missingId = Guid.NewGuid();
        var before = await SnapshotAsync();

        using var get = await client.GetAsync(AssignRoute(missingId));

        Assert.Equal(HttpStatusCode.NotFound, get.StatusCode);

        using var post = await PostAsync(
            client,
            missingId,
            Fields(Token(html), seed.Version, technicianId));

        Assert.Equal(HttpStatusCode.NotFound, post.StatusCode);
        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task DeactivatedCoordinator_ShouldLoseAssignmentAccess()
    {
        using var client = CreateClient();

        var seed = await SeedAsync();
        var technicianId = await AccountIdAsync("technician");

        await SignInAsync(client, "coordinator");

        var html = await GetPageAsync(
            client, AssignRoute(seed.TicketId));

        await DeactivateAsync("coordinator");

        var before = await SnapshotAsync();

        using var get = await client.GetAsync(
            AssignRoute(seed.TicketId));

        AssertLoginRedirect(get);

        using var post = await PostAsync(
            client,
            seed.TicketId,
            Fields(Token(html), seed.Version, technicianId));

        AssertLoginRedirect(post);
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
