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

public sealed class TicketTrackingSecurityTests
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
        $"cihd-tracking-security-{Guid.NewGuid():N}.db");

    private readonly WebApplicationFactory<Program> _factory;

    public TicketTrackingSecurityTests(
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

    private static async Task SubmitAsync(
        HttpClient client,
        string token,
        string title)
    {
        using var form = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["Input.Title"] = title,
                ["Input.Description"] =
                    "Synthetic request for network support.",
                ["Input.Location"] = "Engineering laboratory",
                ["Input.Category"] = "NetworkAndConnectivity",
                ["Input.Impact"] = "Individual",
                ["__RequestVerificationToken"] = token
            });

        using var response = await client.PostAsync(
            "/Tickets/Create", form);

        Assert.Equal(
            HttpStatusCode.Redirect, response.StatusCode);

        Assert.Contains(
            "/Dashboard",
            response.Headers.Location!.OriginalString);
    }

    private async Task<Ticket> ReadCreatedTicketAsync(
        string title)
    {
        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        return await db.Tickets.AsNoTracking()
            .SingleAsync(ticket => ticket.Title == title);
    }

    [Fact]
    public async Task CompleteSubmissionWorkflow_ShouldRetrieveCreatedTicket()
    {
        using var client = CreateClient();

        await SignInAsync(client, "requester-a");

        const string title = "AT-01 network support request";

        var token = await GetTokenAsync(
            client, "/Tickets/Create");

        await SubmitAsync(client, token, title);

        var ticket = await ReadCreatedTicketAsync(title);

        using var scope = _factory.Services.CreateScope();

        var db = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var owner = await db.UserAccounts.SingleAsync(
            account => account.UserName == "requester-a");

        Assert.Equal(1, await db.Tickets.CountAsync());
        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal(owner.Id, ticket.RequesterId);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Null(ticket.TechnicianId);

        Assert.Equal(
            ticket.CreatedAtUtc.AddHours(12),
            ticket.ResponseDeadlineUtc);

        var history = await db.TicketHistoryEntries
            .SingleAsync(entry => entry.TicketId == ticket.Id);

        Assert.Equal(owner.Id, history.ActorId);
        Assert.Equal("CreateTicket", history.OperationType);

        var before = await SnapshotAsync();

        using var dashboard = await client.GetAsync("/Dashboard");

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);

        var dashboardHtml =
            await dashboard.Content.ReadAsStringAsync();

        Assert.Contains("Ticket submitted successfully", dashboardHtml);
        Assert.Contains(ticket.Id.ToString(), dashboardHtml);
        Assert.Contains("View tickets", dashboardHtml);
        Assert.True(dashboardHtml.IndexOf("Ticket submitted successfully", StringComparison.Ordinal) <
          dashboardHtml.IndexOf("Your session", StringComparison.Ordinal));
        Assert.DoesNotContain("Ticket submitted successfully", await client.GetStringAsync("/Dashboard"));

        using var list = await client.GetAsync(ListRoute);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);

        var listHtml = await list.Content.ReadAsStringAsync();

        Assert.Contains(title, listHtml);
        Assert.Contains(ticket.Id.ToString(), listHtml);
        Assert.Contains(DetailsRoute(ticket.Id), listHtml);

        using var details = await client.GetAsync(
            DetailsRoute(ticket.Id));

        Assert.Equal(HttpStatusCode.OK, details.StatusCode);

        var detailsHtml =
            await details.Content.ReadAsStringAsync();

        Assert.Contains(title, detailsHtml);
        Assert.Contains(ticket.Id.ToString(), detailsHtml);
        Assert.Contains("Open", detailsHtml);
        Assert.Contains("Medium", detailsHtml);
        Assert.Contains("Unassigned", detailsHtml);
        Assert.Contains("Awaiting Response", detailsHtml);
        Assert.Contains("Ticket created", detailsHtml);
        Assert.Contains(history.Id.ToString(), detailsHtml);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task TamperedQueryParameters_ShouldNotExpandAccess()
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        await SignInAsync(client, "requester-a");

        var before = await SnapshotAsync();

        var query =
            $"?Role=Coordinator&RequesterId={seeded.AlphaRequesterId}" +
            $"&TechnicianId={seeded.AlphaTechnicianId}";

        using var list = await client.GetAsync(ListRoute + query);

        Assert.Equal(HttpStatusCode.OK, list.StatusCode);

        var listHtml = await list.Content.ReadAsStringAsync();

        Assert.Contains(TicketA, listHtml);
        Assert.DoesNotContain(TicketB, listHtml);
        Assert.DoesNotContain(TicketC, listHtml);

        using var denied = await client.GetAsync(
            DetailsRoute(seeded.BravoId) +
            query + $"&id={seeded.AlphaId}");

        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);

        var deniedHtml =
            await denied.Content.ReadAsStringAsync();

        Assert.DoesNotContain(TicketB, deniedHtml);

        using var allowed = await client.GetAsync(
            DetailsRoute(seeded.AlphaId) +
            $"?id={seeded.BravoId}");

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);

        var allowedHtml =
            await allowed.Content.ReadAsStringAsync();

        Assert.Contains(TicketA, allowedHtml);
        Assert.DoesNotContain(TicketB, allowedHtml);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task DeactivatedAccount_ShouldLoseTrackingAccess()
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        await SignInAsync(client, "requester-a");

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var account = await db.UserAccounts.SingleAsync(
                item => item.Id == seeded.AlphaRequesterId);

            account.IsActive = false;

            await db.SaveChangesAsync();
        }

        var before = await SnapshotAsync();

        foreach (var route in new[]
        {
            ListRoute,
            DetailsRoute(seeded.AlphaId)
        })
        {
            using var response = await client.GetAsync(route);

            Assert.Equal(
                HttpStatusCode.Redirect, response.StatusCode);

            Assert.Contains(
                "/Account/Login",
                response.Headers.Location!.OriginalString);

            var html = await response.Content.ReadAsStringAsync();

            Assert.DoesNotContain(TicketA, html);
            Assert.DoesNotContain(Note, html);
        }

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task RefreshedDetails_ShouldShowLatestDataAndIsolatedHistory()
    {
        using var client = CreateClient();

        var seeded = await SeedAsync();

        await SignInAsync(client, "requester-a");

        using var initial = await client.GetAsync(
            DetailsRoute(seeded.AlphaId));

        Assert.Equal(HttpStatusCode.OK, initial.StatusCode);

        Assert.Contains(
            "High",
            await initial.Content.ReadAsStringAsync());

        Guid newHistoryId;
        Guid otherHistoryId;

        using (var scope = _factory.Services.CreateScope())
        {
            var db = scope.ServiceProvider
                .GetRequiredService<HelpDeskDbContext>();

            var ticket = await db.Tickets.SingleAsync(
                item => item.Id == seeded.AlphaId);

            var coordinator = await db.UserAccounts.SingleAsync(
                item => item.UserName == "coordinator");

            // Synthetic persisted update, not a lifecycle command.
            db.Entry(ticket).Property(item => item.Priority)
                .CurrentValue = TicketPriority.Critical;

            db.Entry(ticket).Property(item => item.Version)
                .CurrentValue = Guid.NewGuid();

            var history = TicketHistoryEntry.ForCreation(ticket);

            db.TicketHistoryEntries.Add(history);

            var entry = db.Entry(history);

            entry.Property(item => item.ActorId)
                .CurrentValue = coordinator.Id;

            entry.Property(item => item.OperationType)
                .CurrentValue = "ModifyPriority";

            entry.Property(item => item.PreviousValue)
                .CurrentValue = "High";

            entry.Property(item => item.NewValue)
                .CurrentValue = "Critical";

            entry.Property(item => item.TimestampUtc)
                .CurrentValue = DateTimeOffset.UtcNow;

            await db.SaveChangesAsync();

            newHistoryId = history.Id;

            otherHistoryId = await db.TicketHistoryEntries
                .Where(item => item.TicketId == seeded.BravoId)
                .Select(item => item.Id)
                .SingleAsync();
        }

        var before = await SnapshotAsync();

        using var refreshed = await client.GetAsync(
            DetailsRoute(seeded.AlphaId));

        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);

        var html = await refreshed.Content.ReadAsStringAsync();

        Assert.Contains("Critical", html);
        Assert.Contains("ModifyPriority", html);
        Assert.Contains("Ticket created", html);
        Assert.Contains(newHistoryId.ToString(), html);
        Assert.DoesNotContain(otherHistoryId.ToString(), html);

        Assert.Equal(before, await SnapshotAsync());
    }

    [Fact]
    public async Task UserSuppliedText_ShouldBeHtmlEncoded()
    {
        using var client = CreateClient();

        await SignInAsync(client, "requester-a");

        const string title =
            "<script>alert('tracking-marker')</script>";

        var token = await GetTokenAsync(
            client, "/Tickets/Create");

        await SubmitAsync(client, token, title);

        var ticket = await ReadCreatedTicketAsync(title);

        foreach (var route in new[]
        {
            ListRoute,
            DetailsRoute(ticket.Id)
        })
        {
            using var response = await client.GetAsync(route);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var html = await response.Content.ReadAsStringAsync();

            Assert.DoesNotContain(title, html);
            Assert.Contains("&lt;script&gt;", html);
            Assert.Contains(title, WebUtility.HtmlDecode(html));
        }
    }

    [Fact]
    public async Task PendingConfirmation_ShouldNotDiscloseAnotherRequestersTicket()
    {
        using var client = CreateClient();

        await SignInAsync(client, "requester-a");

        const string title =
            "Confirmation isolation synthetic ticket";

        var token = await GetTokenAsync(
            client, "/Tickets/Create");

        await SubmitAsync(client, token, title);

        var ticket = await ReadCreatedTicketAsync(title);

        // Do not follow the creation redirect to Dashboard.
        // Change account in the same browser cookie context.
        using (var logoutForm = new FormUrlEncodedContent(
            new Dictionary<string, string>
            {
                ["__RequestVerificationToken"] = token
            }))
        {
            using var logout = await client.PostAsync(
                "/Account/Logout", logoutForm);

            Assert.Equal(
                HttpStatusCode.Redirect, logout.StatusCode);
        }

        await SignInAsync(client, "requester-b");

        var before = await SnapshotAsync();

        using var dashboard = await client.GetAsync("/Dashboard");

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);

        var html = await dashboard.Content.ReadAsStringAsync();

        Assert.DoesNotContain(ticket.Id.ToString(), html);
        Assert.DoesNotContain("Ticket submitted successfully", html);

        using var denied = await client.GetAsync(
            DetailsRoute(ticket.Id));

        Assert.Equal(HttpStatusCode.NotFound, denied.StatusCode);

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
