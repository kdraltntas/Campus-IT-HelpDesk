using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketAssignmentPersistenceTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 5, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset AssignedAt =
        CreatedAt.AddHours(2);

    private sealed class FixedTimeProvider(int minuteOffset = 0) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => AssignedAt.AddMinutes(minuteOffset);
    }

    private static TicketAssignmentService Service(
        HelpDeskDbContext database) =>
        new(new TicketAssignmentStore(database),
            new FixedTimeProvider());

    [Fact]
    public async Task ValidAssignment_ShouldPersistTicketAndBothHistoryEntries()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var before = await database.Tickets.AsNoTracking().SingleAsync();

        var result = await Service(database).AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            fixture.TechnicianId,
            fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.Success, result);

        await using var verification = fixture.Open();

        var ticket = await verification.Tickets.SingleAsync();
        var history = await verification.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Equal<Guid?>(fixture.TechnicianId, ticket.TechnicianId);

        Assert.Equal(before.Id, ticket.Id);
        Assert.Equal(before.RequesterId, ticket.RequesterId);
        Assert.Equal(before.Title, ticket.Title);
        Assert.Equal(before.Description, ticket.Description);
        Assert.Equal(before.Location, ticket.Location);
        Assert.Equal(before.Category, ticket.Category);
        Assert.Equal(before.Priority, ticket.Priority);
        Assert.Equal(before.Impact, ticket.Impact);
        Assert.Equal(before.CreatedAtUtc, ticket.CreatedAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, ticket.ResponseDeadlineUtc);
        Assert.Equal(CreatedAt.AddHours(12), ticket.ResponseDeadlineUtc);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.Null(ticket.ResolutionNote);
        Assert.Null(ticket.LatestResolvedAtUtc);
        Assert.Null(ticket.ClosedAtUtc);
        Assert.NotEqual(before.Version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);

        Assert.Equal(3, history.Count);

        var assignment = Assert.Single(history,
            x => x.OperationType == "AssignTechnician");

        var status = Assert.Single(history,
            x => x.OperationType == "ChangeStatus");

        Assert.Null(assignment.PreviousValue);
        Assert.Equal(
            fixture.TechnicianId.ToString(), assignment.NewValue);

        Assert.Equal("Open", status.PreviousValue);
        Assert.Equal("Assigned", status.NewValue);

        Assert.NotEqual(assignment.Id, status.Id);

        foreach (var entry in new[] { assignment, status })
        {
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(fixture.Coordinator.AccountId, entry.ActorId);
            Assert.Equal(AssignedAt, entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        }
    }

    [Fact]
    public async Task Selection_ShouldContainOnlyEligibleTechnicians()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var database = fixture.Open();

        var details = await Service(database).GetAsync(
            fixture.Coordinator, fixture.TicketId);

        Assert.NotNull(details);
        Assert.Equal(fixture.Version, details.Version);
        Assert.Equal(2, details.Technicians.Count);

        Assert.Contains(details.Technicians,
            x => x.Id == fixture.TechnicianId);

        Assert.Contains(details.Technicians,
            x => x.Id == fixture.SecondTechnicianId);

        Assert.DoesNotContain(details.Technicians,
            x => x.Id == fixture.InactiveTechnicianId);

        Assert.DoesNotContain(details.Technicians,
            x => x.Id == fixture.RequesterId);

        Assert.DoesNotContain(details.Technicians,
            x => x.Id == fixture.Coordinator.AccountId);
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("inactive")]
    [InlineData("requester")]
    [InlineData("coordinator")]
    public async Task IneligibleTechnician_ShouldNotModifyStoredData(
        string target)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        var technicianId = target switch
        {
            "inactive" => fixture.InactiveTechnicianId,
            "requester" => fixture.RequesterId,
            "coordinator" => fixture.Coordinator.AccountId,
            _ => Guid.NewGuid()
        };

        var outcome = await Service(database).AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            technicianId,
            fixture.Version);

        Assert.Equal(
            TicketAssignmentOutcome.IneligibleTechnician, outcome);

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Trait("Reliability", "REL-02")]
    [Theory]
    [InlineData(null, true, true)]
    [InlineData(OperationalRoles.Requester, true, true)]
    [InlineData(OperationalRoles.Technician, true, true)]
    [InlineData(OperationalRoles.Requester, true, true, true)]
    [InlineData(OperationalRoles.Requester, true, false)]
    [InlineData(OperationalRoles.Technician, true, true, true)]
    [InlineData(OperationalRoles.Technician, true, false)]
    [InlineData(OperationalRoles.Coordinator, false, true)]
    [InlineData(OperationalRoles.Coordinator, true, false)]
    [InlineData("Unsupported", true, true)]
    public async Task UnauthorizedActor_ShouldNotReadOrAssign(
        string? role, bool authenticated, bool active, bool useCoordinatorId = false)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        // Include mismatched role claims for a real coordinator as well as ordinary users.
        var actorId = useCoordinatorId ? fixture.Coordinator.AccountId : role switch
        {
            OperationalRoles.Requester => fixture.RequesterId,
            OperationalRoles.Technician => fixture.TechnicianId,
            _ => fixture.Coordinator.AccountId
        };
        var actor = role is null
            ? null
            : new AuthorizationActor(
                actorId,
                role, authenticated, active);

        var service = Service(database);

        Assert.Null(await service.GetAsync(
            actor, fixture.TicketId));

        var outcome = await service.AssignAsync(
            actor,
            fixture.TicketId,
            fixture.TechnicianId,
            fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.Forbidden, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("empty-ticket")]
    [InlineData("empty-version")]
    [InlineData("empty-technician")]
    [InlineData("null-technician")]
    public async Task InvalidInput_ShouldNotModifyStoredData(
        string field)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        Guid? technicianId = field switch
        {
            "empty-technician" => Guid.Empty,
            "null-technician" => null,
            _ => fixture.TechnicianId
        };

        var outcome = await Service(database).AssignAsync(
            fixture.Coordinator,
            field == "empty-ticket" ? Guid.Empty : fixture.TicketId,
            technicianId,
            field == "empty-version" ? Guid.Empty : fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.InvalidInput, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public async Task AlreadyAssignedOrIneligibleState_ShouldReject(
        TicketStatus status)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();

        // Synthetic persisted states, including a malformed Open
        // ticket with an assignee, exercise the lifecycle guard.
        await using (var setup = fixture.Open())
        {
            var ticket = await setup.Tickets.SingleAsync();

            setup.Entry(ticket).Property(x => x.Status)
                .CurrentValue = status;

            setup.Entry(ticket).Property(x => x.TechnicianId)
                .CurrentValue = fixture.TechnicianId;

            await setup.SaveChangesAsync();
        }

        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        var service = Service(database);

        Assert.Null(await service.GetAsync(
            fixture.Coordinator, fixture.TicketId));

        var outcome = await service.AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            fixture.SecondTechnicianId,
            fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.InvalidStatus, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        var service = Service(database);
        var missingId = Guid.NewGuid();

        Assert.Null(await service.GetAsync(
            fixture.Coordinator, missingId));

        var outcome = await service.AssignAsync(
            fixture.Coordinator,
            missingId,
            fixture.TechnicianId,
            fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.NotFound, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task StaleVersion_ShouldNotModifyStoredData()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        var outcome = await Service(database).AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            fixture.TechnicianId,
            Guid.NewGuid());

        Assert.Equal(TicketAssignmentOutcome.Conflict, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public Task CompetingAssignments_ShouldCommitOnlyOneWinner() =>
        VerifyAssignmentsAsync(AssignedAt, together: false);

    [Trait("Reliability", "REL-03")]
    [Theory]
    [MemberData(nameof(Reliability.Runs), MemberType = typeof(Reliability))]
    public Task ConcurrentAssignments_ShouldCommitOnlyOneWinner(int run) =>
        VerifyAssignmentsAsync(AssignedAt.AddMinutes(run), together: true);

    private static async Task VerifyAssignmentsAsync(DateTimeOffset time, bool together)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();

        // Independent contexts and connections observe the same
        // original version before either assignment is persisted.
        await using var firstDatabase = fixture.Open();
        await using var secondDatabase = fixture.Open();

        var firstStore = new TicketAssignmentStore(firstDatabase);
        var secondStore = new TicketAssignmentStore(secondDatabase);

        var first = await firstStore.LoadAsync(fixture.TicketId);
        var second = await secondStore.LoadAsync(fixture.TicketId);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(fixture.Version, first.Version);
        Assert.Equal(first.Version, second.Version);
        var creation = await firstDatabase.TicketHistoryEntries.AsNoTracking().SingleAsync();

        var firstTechnician = await firstStore.LoadTechnicianAsync(
            fixture.TechnicianId);

        var secondTechnician = await secondStore.LoadTechnicianAsync(
            fixture.SecondTechnicianId);

        var firstHistory = first.AssignTechnician(
            firstTechnician,
            fixture.Coordinator.AccountId,
            time);

        var secondHistory = second.AssignTechnician(
            secondTechnician,
            fixture.Coordinator.AccountId,
            time);

        Task<TicketAssignmentOutcome> SaveFirst() => firstStore.SaveAsync(
            first, firstHistory, fixture.Coordinator.AccountId);

        Task<TicketAssignmentOutcome> SaveSecond() => secondStore.SaveAsync(
            second, secondHistory, fixture.Coordinator.AccountId);

        var (left, right) = together
            ? await Reliability.SaveTogetherAsync(SaveFirst, SaveSecond)
            : (await SaveFirst(), await SaveSecond());
        var firstWon = left == TicketAssignmentOutcome.Success;
        if (!together)
            Assert.True(firstWon);
        Assert.Equal(TicketAssignmentOutcome.Success, firstWon ? left : right);
        Assert.Equal(TicketAssignmentOutcome.Conflict, firstWon ? right : left);
        var winner = firstWon ? first : second;
        var loser = firstWon ? secondDatabase : firstDatabase;
        Assert.Equal(EntityState.Detached, loser.Entry(firstWon ? second : first).State);
        Assert.Equal(0, await loser.SaveChangesAsync());

        await using var verification = fixture.Open();

        var saved = await verification.Tickets.SingleAsync();

        var history = await verification.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal<Guid?>(firstWon ? fixture.TechnicianId : fixture.SecondTechnicianId, saved.TechnicianId);
        Assert.Equal(TicketStatus.Assigned, saved.Status);
        Assert.NotEqual(fixture.Version, saved.Version);
        Assert.Equal(winner.Version, saved.Version);
        Assert.Equal(fixture.RequesterId, saved.RequesterId);
        Assert.Equal(CreatedAt.AddHours(12), saved.ResponseDeadlineUtc);
        Assert.Equal(JsonSerializer.Serialize(winner), JsonSerializer.Serialize(saved));
        Assert.Equal(3, history.Count);
        Assert.Equal(JsonSerializer.Serialize(creation),
            JsonSerializer.Serialize(Assert.Single(history, x => x.Id == creation.Id)));

        foreach (var entry in firstWon ? firstHistory : secondHistory)
        {
            var stored = Assert.Single(history, x => x.Id == entry.Id);
            Assert.Equal(JsonSerializer.Serialize(entry), JsonSerializer.Serialize(stored));
        }

        foreach (var entry in firstWon ? secondHistory : firstHistory)
        {
            Assert.DoesNotContain(history, x => x.Id == entry.Id);
        }
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task TechnicianEligibilityChangedBeforeSave_ShouldReject(
        bool changeRole)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        var store = new TicketAssignmentStore(database);
        var ticket = await store.LoadAsync(fixture.TicketId);
        var technician = await store.LoadTechnicianAsync(
            fixture.TechnicianId);

        Assert.NotNull(ticket);
        Assert.NotNull(technician);

        var history = ticket.AssignTechnician(
            technician,
            fixture.Coordinator.AccountId,
            AssignedAt);

        // Eligibility changes after the initial read but before save.
        await using (var accountDatabase = fixture.Open())
        {
            var account = await accountDatabase.UserAccounts
                .SingleAsync(x => x.Id == fixture.TechnicianId);

            if (changeRole)
            {
                account.Role = OperationalRoles.Requester;
            }
            else
            {
                account.IsActive = false;
            }

            await accountDatabase.SaveChangesAsync();
        }

        var outcome = await store.SaveAsync(
            ticket, history, fixture.Coordinator.AccountId);

        Assert.Equal(
            TicketAssignmentOutcome.IneligibleTechnician, outcome);

        Assert.Equal(before, await fixture.SnapshotAsync());

        Assert.Equal(EntityState.Detached,
            database.Entry(ticket).State);
    }

    [Fact]
    public async Task RevokedCoordinator_ShouldNotCommitAssignment()
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using (var accountDatabase = fixture.Open())
        {
            var account = await accountDatabase.UserAccounts
                .SingleAsync(
                    x => x.Id == fixture.Coordinator.AccountId);

            account.IsActive = false;
            await accountDatabase.SaveChangesAsync();
        }

        await using var database = fixture.Open();

        // The previously valid actor snapshot is no longer current.
        var outcome = await Service(database).AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            fixture.TechnicianId,
            fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.Forbidden, outcome);
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Trait("Reliability", "REL-06")]
    [Theory]
    [MemberData(nameof(Reliability.Runs), MemberType = typeof(Reliability))]
    public async Task HistoryInsertFailure_ShouldRollbackEntireAssignment(int run)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();

        // Test-only SQLite failure injection.
        await database.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_assignment_status_history
            BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'ChangeStatus'
            BEGIN
                SELECT RAISE(ABORT, 'Synthetic history failure');
            END;
            """);

        var service = new TicketAssignmentService(
            new TicketAssignmentStore(database), new FixedTimeProvider(run));
        var outcome = await service.AssignAsync(
            fixture.Coordinator,
            fixture.TicketId,
            fixture.TechnicianId,
            fixture.Version);

        Assert.Equal(
            TicketAssignmentOutcome.PersistenceFailure, outcome);

        Assert.Equal(0, await database.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());

        // With the fault removed, the same original version must still be usable.
        await database.Database.ExecuteSqlRawAsync("DROP TRIGGER fail_assignment_status_history;");
        Assert.Equal(TicketAssignmentOutcome.Success, await service.AssignAsync(
            fixture.Coordinator, fixture.TicketId, fixture.TechnicianId, fixture.Version));
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        Assert.Equal(fixture.TechnicianId, saved.TechnicianId);
        Assert.Equal(TicketStatus.Assigned, saved.Status);
        Assert.NotEqual(fixture.Version, saved.Version);
        Assert.Equal(3, await verification.TicketHistoryEntries.CountAsync());
    }

    [Trait("Reliability", "REL-05")]
    [Theory]
    [MemberData(nameof(Reliability.Runs), MemberType = typeof(Reliability))]
    public async Task ClassificationAfterAssignmentSnapshot_ShouldCauseConflict(int run)
    {
        await using var fixture = await DatabaseFixture.CreateAsync();
        await using var assignmentDatabase = fixture.Open();
        await using var classificationDatabase = fixture.Open();

        var assignmentStore =
            new TicketAssignmentStore(assignmentDatabase);

        var ticket = await assignmentStore.LoadAsync(
            fixture.TicketId);

        var technician = await assignmentStore.LoadTechnicianAsync(
            fixture.TechnicianId);

        Assert.NotNull(ticket);

        var history = ticket.AssignTechnician(
            technician,
            fixture.Coordinator.AccountId,
            AssignedAt);

        var classificationService = new TicketClassificationService(
            new TicketClassificationStore(classificationDatabase),
            new FixedTimeProvider(run));

        var classification = await classificationService.ChangeAsync(
            fixture.Coordinator,
            fixture.TicketId,
            TicketCategory.AccountAndAccess,
            TicketPriority.High,
            fixture.Version);

        Assert.Equal(
            TicketClassificationOutcome.Success, classification);

        await using var verification = fixture.Open();
        var winner = await verification.Tickets.AsNoTracking().SingleAsync();
        Assert.NotEqual(fixture.Version, winner.Version);
        Assert.Equal(TicketStatus.Open, winner.Status);
        Assert.Null(winner.TechnicianId);
        Assert.Equal(TicketCategory.AccountAndAccess, winner.Category);
        Assert.Equal(TicketPriority.High, winner.Priority);
        Assert.Equal(CreatedAt.AddHours(4), winner.ResponseDeadlineUtc);
        var operations = await verification.TicketHistoryEntries
            .Select(entry => entry.OperationType).ToListAsync();
        Assert.Equal(new[] { "CreateTicket", "ModifyCategory", "ModifyPriority", "ModifyResponseDeadline" },
            operations.Order(StringComparer.Ordinal));
        var afterClassification = await fixture.SnapshotAsync();

        var assignment = await assignmentStore.SaveAsync(
            ticket, history, fixture.Coordinator.AccountId);

        Assert.Equal(TicketAssignmentOutcome.Conflict, assignment);

        Assert.Equal(
            afterClassification, await fixture.SnapshotAsync());
    }

    private sealed class DatabaseFixture : IAsyncDisposable
    {
        private readonly string databasePath = Path.Combine(
            Path.GetTempPath(),
            $"cihd-assignment-{Guid.NewGuid():N}.db");

        public Guid RequesterId { get; } = Guid.NewGuid();

        public Guid TechnicianId { get; } = Guid.NewGuid();

        public Guid SecondTechnicianId { get; } = Guid.NewGuid();

        public Guid InactiveTechnicianId { get; } = Guid.NewGuid();

        public AuthorizationActor Coordinator { get; } =
            new(Guid.NewGuid(), OperationalRoles.Coordinator,
                true, true);

        public Guid TicketId { get; private set; }

        public Guid Version { get; private set; }

        public HelpDeskDbContext Open() =>
            new(new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseSqlite(
                    $"Data Source={databasePath};Pooling=False;Foreign Keys=True")
                .Options);

        public static async Task<DatabaseFixture> CreateAsync()
        {
            var fixture = new DatabaseFixture();

            try
            {
                await using var database = fixture.Open();

                await database.Database.EnsureCreatedAsync();

                database.UserAccounts.AddRange(
                    Account(fixture.RequesterId,
                        "requester", OperationalRoles.Requester),

                    Account(fixture.TechnicianId,
                        "technician-one", OperationalRoles.Technician),

                    Account(fixture.SecondTechnicianId,
                        "technician-two", OperationalRoles.Technician),

                    Account(fixture.InactiveTechnicianId,
                        "technician-inactive",
                        OperationalRoles.Technician, false),

                    Account(fixture.Coordinator.AccountId,
                        "coordinator", OperationalRoles.Coordinator));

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

        private static UserAccount Account(
            Guid id,
            string userName,
            string role,
            bool active = true) =>
            new()
            {
                Id = id,
                UserName = userName,
                NormalizedUserName =
                    UserAccount.NormalizeUserName(userName),
                DisplayName = userName,
                PasswordHash = "Integration-test-placeholder",
                Role = role,
                IsActive = active
            };

        public async Task<string> SnapshotAsync()
        {
            await using var database = Open();

            return JsonSerializer.Serialize(new
            {
                Tickets = await database.Tickets
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToListAsync(),

                History = await database.TicketHistoryEntries
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToListAsync()
            });
        }

        public ValueTask DisposeAsync()
        {
            foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
            {
                var path = databasePath + suffix;

                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }

            return ValueTask.CompletedTask;
        }
    }
}
