using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketReassignmentPersistenceTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 6, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ReassignedAt =
        CreatedAt.AddHours(8);

    private sealed class FixedTimeProvider : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => ReassignedAt;
    }

    private static TicketReassignmentService Service(
        HelpDeskDbContext database) =>
        new(new TicketAssignmentStore(database),
            new FixedTimeProvider());

    private static string PreservedState(Ticket ticket) =>
        JsonSerializer.Serialize(new
        {
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Location,
            ticket.Category,
            ticket.Impact,
            ticket.Priority,
            ticket.Status,
            ticket.RequesterId,
            ticket.CreatedAtUtc,
            ticket.ResponseDeadlineUtc,
            ticket.InitialResponseAtUtc,
            ticket.ResolutionNote,
            ticket.LatestResolvedAtUtc,
            ticket.ClosedAtUtc
        });

    [Theory]
    [InlineData(TicketStatus.Assigned, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Assigned, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.InProgress, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, false, OperationalRoles.Requester)]
    public async Task ValidReassignment_ShouldPersistAndAudit(
        TicketStatus status, bool active, string role)
    {
        await using var fixture = await Fixture.CreateAsync(
            status, active, role);

        await using var database = fixture.Open();

        var before = await database.Tickets
            .AsNoTracking().SingleAsync();

        var historyCount = await database.TicketHistoryEntries
            .CountAsync();

        var result = await Service(database).ReassignAsync(
            fixture.Coordinator, fixture.TicketId,
            fixture.ReplacementId, fixture.Version);

        Assert.Equal(TicketAssignmentOutcome.Success, result);

        await using var verification = fixture.Open();

        var saved = await verification.Tickets.SingleAsync();
        var history = await verification.TicketHistoryEntries
            .AsNoTracking().ToListAsync();

        Assert.Equal<Guid?>(
            fixture.ReplacementId, saved.TechnicianId);

        Assert.Equal(PreservedState(before), PreservedState(saved));
        Assert.NotEqual(before.Version, saved.Version);
        Assert.NotEqual(Guid.Empty, saved.Version);
        Assert.Equal(historyCount + 1, history.Count);

        var entry = Assert.Single(history,
            x => x.OperationType == "ReassignTechnician");

        Assert.Equal(saved.Id, entry.TicketId);
        Assert.Equal(fixture.Coordinator.AccountId, entry.ActorId);
        Assert.Equal(fixture.CurrentId.ToString(), entry.PreviousValue);
        Assert.Equal(fixture.ReplacementId.ToString(), entry.NewValue);
        Assert.Equal(ReassignedAt, entry.TimestampUtc);
    }

    [Theory]
    [InlineData(TicketStatus.Open, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Closed, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Requester)]
    public async Task InvalidState_ShouldRejectWithoutMutation(
        TicketStatus status, bool active, string role)
    {
        await using var fixture = await Fixture.CreateAsync(
            status, active, role);

        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();
        var service = Service(database);

        Assert.Null(await service.GetAsync(
            fixture.Coordinator, fixture.TicketId));

        Assert.Equal(TicketAssignmentOutcome.InvalidStatus,
            await service.ReassignAsync(
                fixture.Coordinator, fixture.TicketId,
                fixture.ReplacementId, fixture.Version));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("same")]
    [InlineData("inactive")]
    [InlineData("requester")]
    [InlineData("coordinator")]
    [InlineData("missing")]
    public async Task InvalidReplacement_ShouldNotPersist(string target)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        var replacement = target switch
        {
            "same" => fixture.CurrentId,
            "inactive" => fixture.InactiveId,
            "requester" => fixture.RequesterId,
            "coordinator" => fixture.Coordinator.AccountId,
            _ => Guid.NewGuid()
        };

        await using var database = fixture.Open();

        var outcome = await Service(database).ReassignAsync(
            fixture.Coordinator, fixture.TicketId,
            replacement, fixture.Version);

        Assert.Equal(
            target == "same"
                ? TicketAssignmentOutcome.InvalidInput
                : TicketAssignmentOutcome.IneligibleTechnician,
            outcome);

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("anonymous")]
    [InlineData("requester")]
    [InlineData("technician")]
    [InlineData("inactive")]
    [InlineData("unauthenticated")]
    public async Task UnauthorizedActor_ShouldNotReadOrReassign(
        string scenario)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        AuthorizationActor? actor = scenario switch
        {
            "anonymous" => null,
            "requester" => new(
                fixture.RequesterId,
                OperationalRoles.Requester, true, true),
            "technician" => new(
                fixture.CurrentId,
                OperationalRoles.Technician, true, true),
            "inactive" => fixture.Coordinator with { IsActive = false },
            _ => fixture.Coordinator with { IsAuthenticated = false }
        };

        await using var database = fixture.Open();
        var service = Service(database);

        Assert.Null(await service.GetAsync(actor, fixture.TicketId));

        Assert.Equal(TicketAssignmentOutcome.Forbidden,
            await service.ReassignAsync(
                actor, fixture.TicketId,
                fixture.ReplacementId, fixture.Version));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("ticket")]
    [InlineData("version")]
    [InlineData("null-replacement")]
    [InlineData("empty-replacement")]
    public async Task InvalidInput_ShouldNotPersist(string field)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();

        Guid? replacement = field switch
        {
            "null-replacement" => null,
            "empty-replacement" => Guid.Empty,
            _ => fixture.ReplacementId
        };

        await using var database = fixture.Open();

        Assert.Equal(TicketAssignmentOutcome.InvalidInput,
            await Service(database).ReassignAsync(
                fixture.Coordinator,
                field == "ticket" ? Guid.Empty : fixture.TicketId,
                replacement,
                field == "version" ? Guid.Empty : fixture.Version));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task StaleVersion_ShouldReject()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var database = fixture.Open();

        Assert.Equal(TicketAssignmentOutcome.Conflict,
            await Service(database).ReassignAsync(
                fixture.Coordinator, fixture.TicketId,
                fixture.ReplacementId, Guid.NewGuid()));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task MissingTicket_ShouldReturnNotFound()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var database = fixture.Open();
        var service = Service(database);
        var missing = Guid.NewGuid();

        Assert.Null(await service.GetAsync(
            fixture.Coordinator, missing));

        Assert.Equal(TicketAssignmentOutcome.NotFound,
            await service.ReassignAsync(
                fixture.Coordinator, missing,
                fixture.ReplacementId, fixture.Version));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task Selection_ShouldExcludeCurrentAndIneligibleAccounts()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var database = fixture.Open();

        var details = await Service(database).GetAsync(
            fixture.Coordinator, fixture.TicketId);

        Assert.NotNull(details);
        Assert.Equal(fixture.CurrentId, details.CurrentTechnicianId);
        Assert.Equal(fixture.Version, details.Version);
        Assert.Equal(2, details.Technicians.Count);

        Assert.Contains(details.Technicians,
            x => x.Id == fixture.ReplacementId);

        Assert.Contains(details.Technicians,
            x => x.Id == fixture.AlternativeId);

        Assert.DoesNotContain(details.Technicians,
            x => x.Id == fixture.CurrentId ||
                 x.Id == fixture.InactiveId ||
                 x.Id == fixture.RequesterId ||
                 x.Id == fixture.Coordinator.AccountId);
    }

    [Fact]
    public async Task Reassignment_ShouldTransferTechnicianReadAccess()
    {
        await using var fixture = await Fixture.CreateAsync();

        var former = new AuthorizationActor(
            fixture.CurrentId, OperationalRoles.Technician, true, true);

        var replacement = new AuthorizationActor(
            fixture.ReplacementId, OperationalRoles.Technician, true, true);

        await using var database = fixture.Open();

        var tracking = new TicketTrackingService(
            new TicketReadStore(database), new FixedTimeProvider());

        Assert.NotNull(await tracking.GetAsync(former, fixture.TicketId));
        Assert.Null(await tracking.GetAsync(replacement, fixture.TicketId));

        Assert.Equal(TicketAssignmentOutcome.Success,
            await Service(database).ReassignAsync(
                fixture.Coordinator, fixture.TicketId,
                fixture.ReplacementId, fixture.Version));

        Assert.Null(await tracking.GetAsync(former, fixture.TicketId));
        Assert.Empty(await tracking.ListAsync(former));

        var details = await tracking.GetAsync(
            replacement, fixture.TicketId);

        Assert.NotNull(details);

        Assert.Contains(details.History,
            x => x.OperationType == "ReassignTechnician");

        Assert.Single(await tracking.ListAsync(replacement));
    }

    [Fact]
    public async Task CompetingReassignments_ShouldCommitOnlyOne()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var firstDb = fixture.Open();
        await using var secondDb = fixture.Open();

        var firstStore = new TicketAssignmentStore(firstDb);
        var secondStore = new TicketAssignmentStore(secondDb);

        var first = await firstStore.LoadAsync(fixture.TicketId);
        var second = await secondStore.LoadAsync(fixture.TicketId);

        Assert.NotNull(first);
        Assert.NotNull(second);
        Assert.Equal(first.Version, second.Version);

        var firstHistory = first.ReassignTechnician(
            await firstStore.LoadTechnicianAsync(fixture.CurrentId),
            await firstStore.LoadTechnicianAsync(fixture.ReplacementId),
            fixture.Coordinator.AccountId, ReassignedAt);

        var secondHistory = second.ReassignTechnician(
            await secondStore.LoadTechnicianAsync(fixture.CurrentId),
            await secondStore.LoadTechnicianAsync(fixture.AlternativeId),
            fixture.Coordinator.AccountId, ReassignedAt);

        Assert.Equal(TicketAssignmentOutcome.Success,
            await firstStore.SaveReassignmentAsync(
                first, firstHistory, fixture.Coordinator.AccountId));

        var winner = await fixture.SnapshotAsync();

        Assert.Equal(TicketAssignmentOutcome.Conflict,
            await secondStore.SaveReassignmentAsync(
                second, secondHistory, fixture.Coordinator.AccountId));

        Assert.Equal(EntityState.Detached, secondDb.Entry(second).State);
        Assert.Equal(0, await secondDb.SaveChangesAsync());
        Assert.Equal(winner, await fixture.SnapshotAsync());

        await using var verification = fixture.Open();

        var saved = await verification.Tickets.SingleAsync();

        Assert.Equal<Guid?>(fixture.ReplacementId, saved.TechnicianId);

        Assert.Single(await verification.TicketHistoryEntries
            .Where(x => x.OperationType == "ReassignTechnician")
            .ToListAsync());
    }

    [Fact]
    public async Task ClassificationChange_ShouldInvalidateReassignmentSnapshot()
    {
        await using var fixture = await Fixture.CreateAsync();

        await using var database = fixture.Open();
        await using var otherDatabase = fixture.Open();

        var store = new TicketAssignmentStore(database);
        var ticket = await store.LoadAsync(fixture.TicketId);

        Assert.NotNull(ticket);

        var history = ticket.ReassignTechnician(
            await store.LoadTechnicianAsync(fixture.CurrentId),
            await store.LoadTechnicianAsync(fixture.ReplacementId),
            fixture.Coordinator.AccountId, ReassignedAt);

        var classification = new TicketClassificationService(
            new TicketClassificationStore(otherDatabase),
            new FixedTimeProvider());

        Assert.Equal(TicketClassificationOutcome.Success,
            await classification.ChangeAsync(
                fixture.Coordinator, fixture.TicketId,
                TicketCategory.AccountAndAccess,
                TicketPriority.Critical,
                fixture.Version));

        var before = await fixture.SnapshotAsync();

        Assert.Equal(TicketAssignmentOutcome.Conflict,
            await store.SaveReassignmentAsync(
                ticket, history, fixture.Coordinator.AccountId));

        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("reactivate-current", TicketAssignmentOutcome.InvalidStatus)]
    [InlineData("deactivate-replacement", TicketAssignmentOutcome.IneligibleTechnician)]
    [InlineData("change-replacement-role", TicketAssignmentOutcome.IneligibleTechnician)]
    [InlineData("revoke-coordinator", TicketAssignmentOutcome.Forbidden)]
    public async Task AccountChangeBeforeCommit_ShouldRejectAtomically(
        string scenario, TicketAssignmentOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync(
            TicketStatus.Resolved, false);

        var before = await fixture.SnapshotAsync();

        await using var database = fixture.Open();
        var store = new TicketAssignmentStore(database);
        var ticket = await store.LoadAsync(fixture.TicketId);

        Assert.NotNull(ticket);

        var history = ticket.ReassignTechnician(
            await store.LoadTechnicianAsync(fixture.CurrentId),
            await store.LoadTechnicianAsync(fixture.ReplacementId),
            fixture.Coordinator.AccountId, ReassignedAt);

        await using (var accountDatabase = fixture.Open())
        {
            var accountId = scenario switch
            {
                "reactivate-current" => fixture.CurrentId,
                "revoke-coordinator" => fixture.Coordinator.AccountId,
                _ => fixture.ReplacementId
            };

            var account = await accountDatabase.UserAccounts
                .SingleAsync(x => x.Id == accountId);

            switch (scenario)
            {
                case "reactivate-current":
                    account.IsActive = true;
                    break;

                case "change-replacement-role":
                    account.Role = OperationalRoles.Requester;
                    break;

                default:
                    account.IsActive = false;
                    break;
            }

            await accountDatabase.SaveChangesAsync();
        }

        Assert.Equal(expected,
            await store.SaveReassignmentAsync(
                ticket, history, fixture.Coordinator.AccountId));

        Assert.Equal(EntityState.Detached, database.Entry(ticket).State);
        Assert.Equal(0, await database.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackTicketMutation()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var database = fixture.Open();

        await database.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_reassignment_history
            BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'ReassignTechnician'
            BEGIN
                SELECT RAISE(ABORT, 'Synthetic reassignment failure');
            END;
            """);

        Assert.Equal(TicketAssignmentOutcome.PersistenceFailure,
            await Service(database).ReassignAsync(
                fixture.Coordinator, fixture.TicketId,
                fixture.ReplacementId, fixture.Version));

        Assert.Equal(0, await database.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(
            Path.GetTempPath(),
            $"cihd-reassignment-{Guid.NewGuid():N}.db");

        public Guid RequesterId { get; } = Guid.NewGuid();
        public Guid CurrentId { get; } = Guid.NewGuid();
        public Guid ReplacementId { get; } = Guid.NewGuid();
        public Guid AlternativeId { get; } = Guid.NewGuid();
        public Guid InactiveId { get; } = Guid.NewGuid();

        public AuthorizationActor Coordinator { get; } =
            new(Guid.NewGuid(), OperationalRoles.Coordinator, true, true);

        public Guid TicketId { get; private set; }
        public Guid Version { get; private set; }

        public HelpDeskDbContext Open() =>
            new(new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseSqlite(
                    $"Data Source={path};Pooling=False;Foreign Keys=True")
                .Options);

        public static async Task<Fixture> CreateAsync(
            TicketStatus status = TicketStatus.Assigned,
            bool currentActive = true,
            string currentRole = OperationalRoles.Technician)
        {
            var fixture = new Fixture();

            try
            {
                await using var database = fixture.Open();

                await database.Database.EnsureCreatedAsync();

                var current = Account(
                    fixture.CurrentId, "current",
                    OperationalRoles.Technician);

                database.UserAccounts.AddRange(
                    current,
                    Account(fixture.RequesterId, "requester",
                        OperationalRoles.Requester),
                    Account(fixture.ReplacementId, "replacement",
                        OperationalRoles.Technician),
                    Account(fixture.AlternativeId, "alternative",
                        OperationalRoles.Technician),
                    Account(fixture.InactiveId, "inactive",
                        OperationalRoles.Technician, false),
                    Account(fixture.Coordinator.AccountId, "coordinator",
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

                ticket = await database.Tickets.SingleAsync();

                if (status != TicketStatus.Open)
                {
                    var history = ticket.AssignTechnician(
                        current, fixture.Coordinator.AccountId,
                        CreatedAt.AddHours(1));

                    database.TicketHistoryEntries.AddRange(history);
                }

                // Synthetic lifecycle fixtures, not future use cases.
                database.Entry(ticket).Property(x => x.Status)
                    .CurrentValue = status;

                if (status is TicketStatus.InProgress
                    or TicketStatus.Resolved
                    or TicketStatus.Closed)
                {
                    database.Entry(ticket)
                        .Property(x => x.InitialResponseAtUtc)
                        .CurrentValue = CreatedAt.AddHours(2);
                }

                if (status is TicketStatus.Resolved or TicketStatus.Closed)
                {
                    database.Entry(ticket)
                        .Property(x => x.ResolutionNote)
                        .CurrentValue = "Network configuration corrected.";

                    database.Entry(ticket)
                        .Property(x => x.LatestResolvedAtUtc)
                        .CurrentValue = CreatedAt.AddHours(4);
                }

                if (status == TicketStatus.Closed)
                {
                    database.Entry(ticket)
                        .Property(x => x.ClosedAtUtc)
                        .CurrentValue = CreatedAt.AddHours(5);
                }

                current.IsActive = currentActive;
                current.Role = currentRole;

                await database.SaveChangesAsync();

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
            Guid id, string name, string role, bool active = true) =>
            new()
            {
                Id = id,
                UserName = name,
                NormalizedUserName = UserAccount.NormalizeUserName(name),
                DisplayName = name,
                PasswordHash = "Integration-test-placeholder",
                Role = role,
                IsActive = active
            };

        public async Task<string> SnapshotAsync()
        {
            await using var database = Open();

            return JsonSerializer.Serialize(new
            {
                Tickets = await database.Tickets.AsNoTracking()
                    .OrderBy(x => x.Id).ToListAsync(),

                History = await database.TicketHistoryEntries.AsNoTracking()
                    .OrderBy(x => x.Id).ToListAsync()
            });
        }

        public ValueTask DisposeAsync()
        {
            foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
            {
                var file = path + suffix;

                if (File.Exists(file))
                {
                    File.Delete(file);
                }
            }

            return ValueTask.CompletedTask;
        }
    }
}
