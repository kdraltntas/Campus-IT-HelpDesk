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
        var deadlineChanged = allowed && original.InitialResponseAtUtc is null;
        Assert.Equal(deadlineChanged ? CreatedAt.AddMinutes(30) : original.ResponseDeadlineUtc,
            ticket.ResponseDeadlineUtc);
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
        Assert.Equal(deadlineChanged ? 4 : 3, history.Count);
        if (deadlineChanged)
        {
            var deadline = Assert.Single(history, x => x.OperationType == "ModifyResponseDeadline");
            Assert.Equal(original.ResponseDeadlineUtc.ToString("O"), deadline.PreviousValue);
            Assert.Equal(ticket.ResponseDeadlineUtc.ToString("O"), deadline.NewValue);
            Assert.Equal(fixture.Coordinator.AccountId, deadline.ActorId);
        }
        else Assert.DoesNotContain(history, x => x.OperationType == "ModifyResponseDeadline");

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
        Assert.Equal(4, entries.Count);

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
        Assert.Equal(4,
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

    [Theory]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    public async Task AssignedTechnicianEscalation_ShouldPersistApplicableDeadlineAndHistory(TicketStatus status)
    {
        await using var fixture = await DatabaseFixture.CreateAsync(status);
        await using var database = fixture.Open();
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        var before = await database.Tickets.AsNoTracking().SingleAsync();
        var service = Service(database);
        Assert.NotNull(await service.GetEscalationAsync(actor, before.Id));
        Assert.Equal(TicketClassificationOutcome.Success,
            await service.EscalateAsync(actor, before.Id, TicketPriority.Critical, before.Version));
        database.ChangeTracker.Clear();
        var saved = await database.Tickets.SingleAsync();
        var history = await database.TicketHistoryEntries.ToListAsync();
        Assert.Equal(TicketPriority.Critical, saved.Priority);
        Assert.Equal(before.Category, saved.Category);
        Assert.Equal(before.Status, saved.Status);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(status == TicketStatus.Assigned ? CreatedAt.AddMinutes(30) : before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.NotEqual(before.Version, saved.Version);
        Assert.Equal(status == TicketStatus.Assigned ? 3 : 2, history.Count);
        Assert.All(history.Where(x => x.OperationType != "CreateTicket"), x => Assert.Equal(actor.AccountId, x.ActorId));
    }

    [Theory]
    [InlineData(TicketPriority.Low)]
    [InlineData(TicketPriority.Medium)]
    [InlineData((TicketPriority)999)]
    public async Task Escalation_InvalidTarget_ShouldPreserveTicket(TicketPriority priority)
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var database = fixture.Open();
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        Assert.Equal(TicketClassificationOutcome.InvalidInput,
            await Service(database).EscalateAsync(actor, fixture.TicketId, priority, fixture.Version));
        await AssertUnchangedAsync(database, fixture);
    }

    [Fact]
    public async Task Escalation_ActorDeactivatedAfterLoad_ShouldRejectAtomically()
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var database = fixture.Open();
        var store = new TicketClassificationStore(database);
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var account = await store.LoadAccountAsync(actor.AccountId);
        var history = ticket.EscalatePriority(account, TicketPriority.High, ChangedAt);
        await using (var other = fixture.Open())
        {
            var live = await other.UserAccounts.SingleAsync(x => x.Id == actor.AccountId);
            live.IsActive = false;
            await other.SaveChangesAsync();
        }
        Assert.Equal(TicketClassificationOutcome.Forbidden,
            await store.SaveAuthorizedAsync(ticket, history, actor, TicketOperation.EscalatePriority));
        await AssertUnchangedAsync(database, fixture);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Escalation_CompetingStartWork_ShouldPersistOnlyWinningRevision(bool escalationWins)
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var first = fixture.Open();
        await using var second = fixture.Open();
        var escalationStore = new TicketClassificationStore(first);
        var lifecycleStore = new TicketLifecycleStore(second);
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        var escalation = (await escalationStore.LoadAsync(fixture.TicketId))!;
        var start = (await lifecycleStore.LoadAsync(fixture.TicketId))!;
        var account = await escalationStore.LoadAccountAsync(actor.AccountId);
        var escalationHistory = escalation.EscalatePriority(account, TicketPriority.Critical, ChangedAt);
        var startHistory = start.StartWork(account, ChangedAt);
        if (escalationWins)
        {
            Assert.Equal(TicketClassificationOutcome.Success,
                await escalationStore.SaveAuthorizedAsync(escalation, escalationHistory, actor, TicketOperation.EscalatePriority));
            Assert.Equal(TicketLifecycleOutcome.Conflict,
                await lifecycleStore.SaveStartWorkAsync(start, startHistory, actor.AccountId));
        }
        else
        {
            Assert.Equal(TicketLifecycleOutcome.Success,
                await lifecycleStore.SaveStartWorkAsync(start, startHistory, actor.AccountId));
            Assert.Equal(TicketClassificationOutcome.Conflict,
                await escalationStore.SaveAuthorizedAsync(escalation, escalationHistory, actor, TicketOperation.EscalatePriority));
        }
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        var entries = await verification.TicketHistoryEntries.ToListAsync();
        Assert.Equal(escalationWins ? escalation.Version : start.Version, saved.Version);
        Assert.Equal(escalationWins ? TicketStatus.Assigned : TicketStatus.InProgress, saved.Status);
        Assert.Equal(escalationWins ? TicketPriority.Critical : TicketPriority.Medium, saved.Priority);
        Assert.Equal(escalationWins ? CreatedAt.AddMinutes(30) : CreatedAt.AddHours(12), saved.ResponseDeadlineUtc);
        Assert.Equal<DateTimeOffset?>(escalationWins ? null : ChangedAt, saved.InitialResponseAtUtc);
        Assert.Equal(escalationWins ? 3 : 2, entries.Count);
        foreach (var entry in escalationWins ? escalationHistory : startHistory)
            Assert.Contains(entries, x => x.Id == entry.Id);
        foreach (var entry in escalationWins ? startHistory : escalationHistory)
            Assert.DoesNotContain(entries, x => x.Id == entry.Id);
    }

    [Fact]
    public async Task Escalation_ReassignmentWins_ShouldRejectFormerAssigneeAndStaleHistory()
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var first = fixture.Open();
        await using var second = fixture.Open();
        var store = new TicketClassificationStore(first);
        var assignment = new TicketAssignmentStore(second);
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        var stale = (await store.LoadAsync(fixture.TicketId))!;
        var current = (await store.LoadAccountAsync(actor.AccountId))!;
        var staleHistory = stale.EscalatePriority(current, TicketPriority.High, ChangedAt);
        var replacement = new UserAccount
        {
            Id = Guid.NewGuid(), UserName = "replacement", NormalizedUserName = "REPLACEMENT",
            DisplayName = "Replacement", PasswordHash = "Integration-test-placeholder",
            Role = OperationalRoles.Technician, IsActive = true
        };
        second.UserAccounts.Add(replacement);
        await second.SaveChangesAsync();
        var winner = (await assignment.LoadAsync(fixture.TicketId))!;
        var winningHistory = winner.ReassignTechnician(current, replacement, fixture.Coordinator.AccountId, ChangedAt);
        Assert.Equal(TicketAssignmentOutcome.Success,
            await assignment.SaveReassignmentAsync(winner, winningHistory, fixture.Coordinator.AccountId));
        Assert.Equal(TicketClassificationOutcome.Conflict,
            await store.SaveAuthorizedAsync(stale, staleHistory, actor, TicketOperation.EscalatePriority));
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        Assert.Equal<Guid?>(replacement.Id, saved.TechnicianId);
        Assert.Equal(TicketPriority.Medium, saved.Priority);
        Assert.Equal(CreatedAt.AddHours(12), saved.ResponseDeadlineUtc);
        Assert.Equal(winner.Version, saved.Version);
        Assert.Equal(TicketClassificationOutcome.NotFound,
            await Service(verification).EscalateAsync(actor, saved.Id, TicketPriority.High, saved.Version));
        var entries = await verification.TicketHistoryEntries.ToListAsync();
        Assert.Equal(2, entries.Count);
        Assert.DoesNotContain(entries, x => x.OperationType == "ModifyPriority" || x.OperationType == "ModifyResponseDeadline");
    }

    [Fact]
    public async Task Escalation_DeadlineAuditInsertFailure_ShouldRollbackAllChanges()
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var database = fixture.Open();
        await database.Database.ExecuteSqlRawAsync("CREATE TRIGGER reject_deadline_audit BEFORE INSERT ON TicketHistoryEntries WHEN NEW.OperationType = 'ModifyResponseDeadline' BEGIN SELECT RAISE(ABORT, 'Synthetic deadline audit failure'); END;");
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        Assert.Equal(TicketClassificationOutcome.PersistenceFailure,
            await Service(database).EscalateAsync(actor, fixture.TicketId, TicketPriority.High, fixture.Version));
        await AssertUnchangedAsync(database, fixture);
    }

    [Fact]
    public async Task LegacyDeadline_ShouldSurviveNoOpAndRecalculateOnActualPriorityChange()
    {
        await using var fixture = await DatabaseFixture.CreateAsync(TicketStatus.Assigned);
        await using var database = fixture.Open();
        var ticket = await database.Tickets.SingleAsync();
        database.Entry(ticket).Property(x => x.ResponseDeadlineUtc).CurrentValue = CreatedAt.AddHours(24);
        await database.SaveChangesAsync();
        var service = Service(database);
        Assert.Equal(TicketClassificationOutcome.Success,
            await service.ChangeAsync(fixture.Coordinator, ticket.Id, ticket.Category, ticket.Priority, ticket.Version));
        Assert.Equal(CreatedAt.AddHours(24), ticket.ResponseDeadlineUtc);
        Assert.Equal(1, await database.TicketHistoryEntries.CountAsync());
        var actor = new AuthorizationActor(fixture.TechnicianId, OperationalRoles.Technician, true, true);
        Assert.Equal(TicketClassificationOutcome.Success,
            await service.EscalateAsync(actor, ticket.Id, TicketPriority.High, ticket.Version));
        database.ChangeTracker.Clear();
        var saved = await database.Tickets.SingleAsync();
        Assert.Equal(CreatedAt.AddHours(4), saved.ResponseDeadlineUtc);
        var deadline = await database.TicketHistoryEntries.SingleAsync(x => x.OperationType == "ModifyResponseDeadline");
        Assert.Equal(CreatedAt.AddHours(24).ToString("O"), deadline.PreviousValue);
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
        Assert.Equal(CreatedAt.AddHours(12), ticket.ResponseDeadlineUtc);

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
