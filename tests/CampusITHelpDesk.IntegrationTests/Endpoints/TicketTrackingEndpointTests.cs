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

public sealed class TicketTrackingEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>, IDisposable
{
    private const string ListRoute = "/Tickets";
    private const string Password = "Synthetic-Tracking-Test!42";

    private const string TicketA = "Tracking marker Alpha";
    private const string TicketB = "Tracking marker Bravo";
    private const string TicketC = "Tracking marker Charlie";

    private const string Note =
        "Synthetic resolution note for the Alpha ticket.";

    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-tracking-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> _factory;

    public TicketTrackingEndpointTests(
        WebApplicationFactory<Program> factory)
    {
        var configuration = new Dictionary<string, string?>
        {
            ["AutomaticClosure:Enabled"] = "false",
            ["ConnectionStrings:CampusITHelpDesk"] =
                $"Data Source={_databasePath};Pooling=False"
        };

        var accounts = new[]
        {
            ("requester-a", OperationalRoles.Requester),
            ("requester-b", OperationalRoles.Requester),
            ("requester-empty", OperationalRoles.Requester),
            ("technician-a", OperationalRoles.Technician),
            ("technician-b", OperationalRoles.Technician),
            ("technician-empty", OperationalRoles.Technician),
            ("coordinator", OperationalRoles.Coordinator)
        };

        var hasher = new PasswordHasher<object>();

        for (var i = 0; i < accounts.Length; i++)
        {
            var prefix = $"Authentication:BootstrapAccounts:{i}";

            configuration[$"{prefix}:UserName"] =
                accounts[i].Item1;

            configuration[$"{prefix}:DisplayName"] =
                accounts[i].Item1;

            configuration[$"{prefix}:Role"] =
                accounts[i].Item2;

            configuration[$"{prefix}:PasswordHash"] =
                hasher.HashPassword(new object(), Password);

            configuration[$"{prefix}:IsActive"] = "true";
        }

        _factory = factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureAppConfiguration((_, config) =>
            {
                config.AddInMemoryCollection(configuration);
            });
        });
    }

    private HttpClient CreateClient() =>
        _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false,
                HandleCookies = true
            });

    private static string DetailsRoute(Guid id) =>
        $"/Tickets/Details/{id}";

    private static async Task SignInAsync(
        HttpClient client,
        string userName)
    {
        using var page = await client.GetAsync("/Account/Login");

        Assert.Equal(HttpStatusCode.OK, page.StatusCode);

        var html = await page.Content.ReadAsStringAsync();

        var token = Regex.Match(
            html,
            "name=\"__RequestVerificationToken\"[^>]*" +
            "value=\"([^\"]+)\"",
            RegexOptions.IgnoreCase);

        Assert.True(token.Success);

        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.UserName"] = userName,
                ["Input.Password"] = Password,
                ["__RequestVerificationToken"] =
                    WebUtility.HtmlDecode(token.Groups[1].Value)
            });

        using var response = await client.PostAsync(
            "/Account/Login", form);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Dashboard",
            response.Headers.Location!.OriginalString);
    }

    private sealed record SeededTickets(
        Guid AlphaId,
        Guid BravoId,
        Guid CharlieId,
        Guid AlphaRequesterId,
        Guid AlphaTechnicianId,
        DateTimeOffset AlphaCreatedAtUtc,
        DateTimeOffset AlphaDeadlineUtc);

    private async Task<SeededTickets> SeedAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var accounts = await db.UserAccounts
            .ToDictionaryAsync(x => x.UserName, x => x.Id);

        var now = DateTimeOffset.UtcNow;

        Ticket Create(
            string title,
            string owner,
            DateTimeOffset createdAt) =>
            Ticket.Create(
                new TicketCreationInput(
                    title,
                    $"Synthetic description for {title}.",
                    "Engineering laboratory",
                    TicketCategory.NetworkAndConnectivity,
                    TicketImpact.Individual),
                accounts[owner],
                createdAt);

        var alpha = Create(
            TicketA, "requester-a", now.AddDays(-2));

        var bravo = Create(
            TicketB, "requester-b", now.AddHours(-2));

        var charlie = Create(
            TicketC, "requester-b", now.AddHours(-3));

        db.Tickets.AddRange(alpha, bravo, charlie);

        db.TicketHistoryEntries.AddRange(
            TicketHistoryEntry.ForCreation(alpha),
            TicketHistoryEntry.ForCreation(bravo),
            TicketHistoryEntry.ForCreation(charlie));

        await db.SaveChangesAsync();

        // Prepare synthetic persisted states only.
        // These are not executions of future lifecycle commands.
        var alphaEntry = db.Entry(alpha);

        alphaEntry.Property(x => x.TechnicianId)
            .CurrentValue = accounts["technician-a"];

        alphaEntry.Property(x => x.Status)
            .CurrentValue = TicketStatus.Resolved;

        alphaEntry.Property(x => x.Priority)
            .CurrentValue = TicketPriority.High;

        alphaEntry.Property(x => x.InitialResponseAtUtc)
            .CurrentValue = alpha.ResponseDeadlineUtc.AddHours(1);

        alphaEntry.Property(x => x.LatestResolvedAtUtc)
            .CurrentValue = now.AddHours(-1);

        alphaEntry.Property(x => x.ResolutionNote)
            .CurrentValue = Note;

        var charlieEntry = db.Entry(charlie);

        charlieEntry.Property(x => x.TechnicianId)
            .CurrentValue = accounts["technician-b"];

        charlieEntry.Property(x => x.Status)
            .CurrentValue = TicketStatus.Assigned;

        await db.SaveChangesAsync();

        return new SeededTickets(
            alpha.Id,
            bravo.Id,
            charlie.Id,
            alpha.RequesterId,
            accounts["technician-a"],
            alpha.CreatedAtUtc,
            alpha.ResponseDeadlineUtc);
    }

    private async Task<string> SnapshotAsync()
    {
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var tickets = await db.Tickets
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();

        var histories = await db.TicketHistoryEntries
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToListAsync();

        return JsonSerializer.Serialize(new
        {
            Tickets = tickets,
            History = histories
        });
    }

    [Theory]
    [InlineData("requester-a", 1)]
    [InlineData("requester-b", 6)]
    [InlineData("technician-a", 1)]
    [InlineData("technician-b", 4)]
    [InlineData("coordinator", 7)]
    [InlineData("requester-empty", 0)]
    [InlineData("technician-empty", 0)]
    public async Task List_ShouldReturnOnlyPermittedTickets(
        string userName,
        int expectedMask)
    {
        using var client = CreateClient();

        await SeedAsync();
        await SignInAsync(client, userName);

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(ListRoute);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Equal(
            (expectedMask & 1) != 0,
            html.Contains(TicketA, StringComparison.Ordinal));

        Assert.Equal(
            (expectedMask & 2) != 0,
            html.Contains(TicketB, StringComparison.Ordinal));

        Assert.Equal(
            (expectedMask & 4) != 0,
            html.Contains(TicketC, StringComparison.Ordinal));

        if (expectedMask == 0)
        {
            Assert.Contains("No tickets available", html);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("requester-a")]
    [InlineData("technician-a")]
    [InlineData("coordinator")]
    public async Task Details_ShouldDisplayAuthorizedPersistedData(
        string userName)
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        await SignInAsync(client, userName);

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(
            DetailsRoute(seeded.AlphaId));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.Contains(seeded.AlphaId.ToString(), html);
        Assert.Contains(TicketA, html);
        Assert.Contains("Synthetic description", html);
        Assert.Contains("Engineering laboratory", html);
        Assert.Contains("Resolved", html);
        Assert.Contains("High", html);
        Assert.Contains("Individual", html);
        Assert.Contains("technician-a", html);

        Assert.Contains("Late", html);
        Assert.Contains(Note, html);
        Assert.Contains("Ticket created", html);
        Assert.Contains(seeded.AlphaRequesterId.ToString(), html);

        Assert.DoesNotContain(TicketB, html);
        Assert.DoesNotContain(TicketC, html);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData("requester-b", "alpha")]
    [InlineData("technician-b", "alpha")]
    [InlineData("technician-a", "bravo")]
    [InlineData("coordinator", "missing")]
    public async Task InaccessibleDetails_ShouldNotDiscloseOrMutate(
        string userName,
        string target)
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        await SignInAsync(client, userName);

        var id = target switch
        {
            "alpha" => seeded.AlphaId,
            "bravo" => seeded.BravoId,
            _ => Guid.NewGuid()
        };

        var before = await SnapshotAsync();

        using var response = await client.GetAsync(
            DetailsRoute(id));

        Assert.Equal(
            HttpStatusCode.NotFound, response.StatusCode);

        var html = await response.Content.ReadAsStringAsync();

        Assert.DoesNotContain(TicketA, html);
        Assert.DoesNotContain(TicketB, html);
        Assert.DoesNotContain(TicketC, html);
        Assert.DoesNotContain(Note, html);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AnonymousAccess_ShouldRedirectToLogin(
        bool details)
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        var before = await SnapshotAsync();

        var route = details
            ? DetailsRoute(seeded.AlphaId)
            : ListRoute;

        using var response = await client.GetAsync(route);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Account/Login",
            response.Headers.Location!.OriginalString);

        Assert.Equal(before, await SnapshotAsync());
    }

    public void Dispose()
    {
        _factory.Dispose();

        // Remove only this test's isolated database.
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
