using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketClassificationPersistenceTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 4, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ChangedAt =
        CreatedAt.AddHours(2);

    [Theory]
    [InlineData(TicketStatus.Open, true)]
    [InlineData(TicketStatus.Assigned, true)]
    [InlineData(TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.Resolved, false)]
    [InlineData(TicketStatus.Closed, false)]
    public async Task Classification_ShouldRespectPersistedLifecycle(
        TicketStatus status, bool allowed)
    {
        await using var fixture = await DatabaseFixture.CreateAsync(status);
        await using var database = fixture.Open();

        var original = await database.Tickets.AsNoTracking().SingleAsync();

        if (!allowed)
        {
            var domainTicket = await database.Tickets.SingleAsync();

            Assert.Throws<InvalidOperationException>(() =>
                domainTicket.ChangeClassification(
                    TicketCategory.AccountAndAccess,
                    TicketPriority.Critical,
                    fixture.Coordinator.AccountId,
                    ChangedAt));
        }

        var outcome = await Service(database).ChangeAsync(
            fixture.Coordinator,
            original.Id,
            TicketCategory.AccountAndAccess,
            TicketPriority.Critical,
            original.Version);

        Assert.Equal(
            allowed
                ? TicketClassificationOutcome.Success
                : TicketClassificationOutcome.InvalidStatus,
            outcome);

        database.ChangeTracker.Clear();

        var ticket = await database.Tickets.SingleAsync();
        var history = await database.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal(original.Status, ticket.Status);
        Assert.Equal(original.RequesterId, ticket.RequesterId);
        Assert.Equal(original.TechnicianId, ticket.TechnicianId);
        Assert.Equal(original.Impact, ticket.Impact);
        Assert.Equal(original.Title, ticket.Title);
        Assert.Equal(original.Description, ticket.Description);
        Assert.Equal(original.Location, ticket.Location);
        Assert.Equal(original.CreatedAtUtc, ticket.CreatedAtUtc);
        Assert.Equal(original.ResponseDeadlineUtc, ticket.ResponseDeadlineUtc);
        Assert.Equal(original.InitialResponseAtUtc, ticket.InitialResponseAtUtc);
        Assert.Equal(original.ResolutionNote, ticket.ResolutionNote);
        Assert.Equal(original.LatestResolvedAtUtc, ticket.LatestResolvedAtUtc);
        Assert.Equal(original.ClosedAtUtc, ticket.ClosedAtUtc);

        if (!allowed)
        {
            Assert.Equal(original.Version, ticket.Version);
            Assert.Equal(original.Category, ticket.Category);
            Assert.Equal(original.Priority, ticket.Priority);
            Assert.Single(history);
            return;
        }

        Assert.Equal(TicketCategory.AccountAndAccess, ticket.Category);
        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.NotEqual(original.Version, ticket.Version);
        Assert.Equal(3, history.Count);

        var category = Assert.Single(history,
            entry => entry.OperationType == "ModifyCategory");

        var priority = Assert.Single(history,
            entry => entry.OperationType == "ModifyPriority");

        Assert.Equal(original.Category.ToString(), category.PreviousValue);
        Assert.Equal(ticket.Category.ToString(), category.NewValue);
        Assert.Equal(original.Priority.ToString(), priority.PreviousValue);
        Assert.Equal(ticket.Priority.ToString(), priority.NewValue);

        foreach (var entry in new[] { category, priority })
        {
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(fixture.Coordinator.AccountId, entry.ActorId);
            Assert.Equal(ChangedAt, entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        }
    }

    [Theory]
    [InlineData(OperationalRoles.Requester, true, true)]
    [InlineData(OperationalRoles.Technician, true, true)]
    [InlineData(OperationalRoles.Coordinator, false, true)]
    [InlineData(OperationalRoles.Coordinator, true, false)]
    [InlineData("Unsupported", true, true)]
    [InlineData(null, true, true)]
    public async Task UnauthorizedActor_ShouldNotReadOrModify(
        string? role, bool authenticated, bool active)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var actor = role is null ? null : new AuthorizationActor(
            role == OperationalRoles.Requester
                ? fixture.RequesterId
                : role == OperationalRoles.Technician
                    ? fixture.TechnicianId
                    : fixture.Coordinator.AccountId,
            role, authenticated, active);

        var service = Service(database);

        Assert.Null(await service.GetAsync(actor, fixture.TicketId));

        var outcome = await service.ChangeAsync(
            actor,
            fixture.TicketId,
            TicketCategory.AccountAndAccess,
            TicketPriority.High,
            fixture.Version);

        Assert.Equal(TicketClassificationOutcome.Forbidden, outcome);
        await AssertUnchangedAsync(database, fixture);
    }

    [Theory]
    [InlineData(null, TicketPriority.High)]
    [InlineData(TicketCategory.AccountAndAccess, null)]
    [InlineData((TicketCategory)0, TicketPriority.High)]
    [InlineData(TicketCategory.AccountAndAccess, (TicketPriority)0)]
    public async Task InvalidInput_ShouldNotModifyTicket(
        TicketCategory? category, TicketPriority? priority)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var outcome = await Service(database).ChangeAsync(
            fixture.Coordinator,
            fixture.TicketId,
            category,
            priority,
            fixture.Version);

        Assert.Equal(TicketClassificationOutcome.InvalidInput, outcome);
        await AssertUnchangedAsync(database, fixture);
    }

    [Fact]
    public async Task StaleAndUnchangedRequests_ShouldNotCreateHistory()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var service = Service(database);

        var details = await service.GetAsync(
            fixture.Coordinator, fixture.TicketId);

        Assert.NotNull(details);
        Assert.Equal(fixture.Version, details.Version);

        var stale = await service.ChangeAsync(
            fixture.Coordinator,
            fixture.TicketId,
            TicketCategory.NetworkAndConnectivity,
            TicketPriority.Medium,
            Guid.NewGuid());

        Assert.Equal(TicketClassificationOutcome.Conflict, stale);

        var unchanged = await service.ChangeAsync(
            fixture.Coordinator,
            fixture.TicketId,
            TicketCategory.NetworkAndConnectivity,
            TicketPriority.Medium,
            fixture.Version);

        Assert.Equal(TicketClassificationOutcome.Success, unchanged);
        await AssertUnchangedAsync(database, fixture);
    }

    [Fact]
    public async Task CompetingUpdates_ShouldPersistOnlyWinningHistory()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var firstDatabase = fixture.Open();
        await using var secondDatabase = fixture.Open();

        var firstStore = new TicketClassificationStore(firstDatabase);
        var secondStore = new TicketClassificationStore(secondDatabase);

        var first = await firstStore.LoadAsync(fixture.TicketId);
        var second = await secondStore.LoadAsync(fixture.TicketId);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(first.Version, second.Version);

        var firstHistory = first.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.High,
            fixture.Coordinator.AccountId,
            ChangedAt);

        var secondHistory = second.ChangeClassification(
            TicketCategory.SoftwareAndLicensing,
            TicketPriority.Critical,
            fixture.Coordinator.AccountId,
            ChangedAt);

        Assert.True(await firstStore.SaveAsync(first, firstHistory));
        Assert.False(await secondStore.SaveAsync(second, secondHistory));

        await using var verification = fixture.Open();

        var ticket = await verification.Tickets.SingleAsync();
        var entries = await verification.TicketHistoryEntries.ToListAsync();

        Assert.Equal(first.Version, ticket.Version);
        Assert.Equal(TicketCategory.AccountAndAccess, ticket.Category);
        Assert.Equal(TicketPriority.High, ticket.Priority);
        Assert.Equal(3, entries.Count);

        foreach (var entry in firstHistory)
        {
            Assert.Contains(entries, saved => saved.Id == entry.Id);
        }

        foreach (var entry in secondHistory)
        {
            Assert.DoesNotContain(entries, saved => saved.Id == entry.Id);
        }

        var stale = await Service(verification).ChangeAsync(
            fixture.Coordinator,
            fixture.TicketId,
            ticket.Category,
            ticket.Priority,
            fixture.Version);

        Assert.Equal(TicketClassificationOutcome.Conflict, stale);
        Assert.Equal(3,
            await verification.TicketHistoryEntries.CountAsync());
    }

    [Fact]
    public async Task FailedHistoryInsert_ShouldRollbackTicketUpdate()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var store = new TicketClassificationStore(database);
        var ticket = await store.LoadAsync(fixture.TicketId);

        Assert.NotNull(ticket);

        // A nonexistent history actor deliberately violates the FK.
        var history = ticket.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.High,
            Guid.NewGuid(),
            ChangedAt);

        await Assert.ThrowsAsync<DbUpdateException>(
            () => store.SaveAsync(ticket, history));

        await using var verification = fixture.Open();
        await AssertUnchangedAsync(verification, fixture);
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var service = Service(database);
        var missingId = Guid.NewGuid();

        Assert.Null(await service.GetAsync(
            fixture.Coordinator, missingId));

        var outcome = await service.ChangeAsync(
            fixture.Coordinator,
            missingId,
            TicketCategory.AccountAndAccess,
            TicketPriority.High,
            fixture.Version);

        Assert.Equal(TicketClassificationOutcome.NotFound, outcome);
        await AssertUnchangedAsync(database, fixture);
    }

    private static TicketClassificationService Service(
        HelpDeskDbContext database) =>
        new(
            new TicketClassificationStore(database),
            new FixedTimeProvider());

    private static async Task AssertUnchangedAsync(
        HelpDeskDbContext database, DatabaseFixture fixture)
    {
        database.ChangeTracker.Clear();

        var ticket = await database.Tickets.SingleAsync();

        Assert.Equal(fixture.Version, ticket.Version);
        Assert.Equal(TicketCategory.NetworkAndConnectivity, ticket.Category);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(CreatedAt.AddHours(24), ticket.ResponseDeadlineUtc);

        Assert.Equal(1, await database.TicketHistoryEntries.CountAsync());
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ChangedAt;
    }

    private sealed class DatabaseFixture : IAsyncDisposable
    {
        private readonly SqliteConnection connection =
            new("Data Source=:memory:;Foreign Keys=True");

        public Guid TicketId { get; private set; }
        public Guid Version { get; private set; }

        public Guid RequesterId { get; } = Guid.NewGuid();
        public Guid TechnicianId { get; } = Guid.NewGuid();

        public AuthorizationActor Coordinator { get; } =
            new(Guid.NewGuid(), OperationalRoles.Coordinator, true, true);

        public HelpDeskDbContext Open() =>
            new(new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseSqlite(connection)
                .Options);

        public static async Task<DatabaseFixture> CreateAsync(
            TicketStatus status = TicketStatus.Open)
        {
            var fixture = new DatabaseFixture();

            try
            {
                await fixture.connection.OpenAsync();

                await using var database = fixture.Open();

                await database.Database.EnsureCreatedAsync();

                database.UserAccounts.AddRange(
                    Account(fixture.RequesterId, OperationalRoles.Requester),
                    Account(fixture.TechnicianId, OperationalRoles.Technician),
                    Account(fixture.Coordinator.AccountId,
                        OperationalRoles.Coordinator));

                await database.SaveChangesAsync();

                var ticket = Ticket.Create(
                    new TicketCreationInput(
                        "Campus network issue",
                        "Unable to access the campus network.",
                        "Engineering Building",
                        TicketCategory.NetworkAndConnectivity,
                        TicketImpact.MultipleUsers),
                    fixture.RequesterId,
                    CreatedAt);

                await new TicketCreationStore(database)
                    .SaveCreatedAsync(ticket);

                // Seed lifecycle states without introducing future
                // assignment or resolution application functionality.
                if (status != TicketStatus.Open)
                {
                    database.Entry(ticket)
                        .Property(x => x.Status).CurrentValue = status;

                    database.Entry(ticket)
                        .Property(x => x.TechnicianId).CurrentValue =
                            fixture.TechnicianId;

                    if (status is TicketStatus.InProgress
                        or TicketStatus.Resolved or TicketStatus.Closed)
                    {
                        database.Entry(ticket)
                            .Property(x => x.InitialResponseAtUtc)
                            .CurrentValue = CreatedAt.AddMinutes(30);
                    }

                    if (status is TicketStatus.Resolved or TicketStatus.Closed)
                    {
                        database.Entry(ticket)
                            .Property(x => x.ResolutionNote)
                            .CurrentValue = "Resolved test fixture.";

                        database.Entry(ticket)
                            .Property(x => x.LatestResolvedAtUtc)
                            .CurrentValue = CreatedAt.AddHours(1);
                    }

                    if (status == TicketStatus.Closed)
                    {
                        database.Entry(ticket)
                            .Property(x => x.ClosedAtUtc)
                            .CurrentValue = CreatedAt.AddMinutes(90);
                    }

                    await database.SaveChangesAsync();
                }

                fixture.TicketId = ticket.Id;
                fixture.Version = ticket.Version;

                return fixture;
            }
            catch
            {
                await fixture.DisposeAsync();
                throw;
            }
        }

        private static UserAccount Account(Guid id, string role) =>
            new()
            {
                Id = id,
                UserName = role,
                NormalizedUserName = UserAccount.NormalizeUserName(role),
                DisplayName = role,
                PasswordHash = "Integration-test-placeholder",
                Role = role,
                IsActive = true
            };

        public ValueTask DisposeAsync() => connection.DisposeAsync();
    }
}
