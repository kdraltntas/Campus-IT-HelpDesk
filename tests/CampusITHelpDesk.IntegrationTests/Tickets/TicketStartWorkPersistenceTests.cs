using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketStartWorkPersistenceTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 7, 9, 0, 0, TimeSpan.Zero);

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static AuthorizationActor Actor(Fixture fixture) =>
        new(fixture.CurrentId, OperationalRoles.Technician, true, true);

    private static TicketLifecycleService Service(HelpDeskDbContext db, DateTimeOffset? now = null) =>
        new(new TicketLifecycleStore(db), new FixedTimeProvider(now ?? CreatedAt.AddHours(2)));

    [Theory]
    [InlineData(-1, TicketResponseOutcome.OnTime)]
    [InlineData(0, TicketResponseOutcome.OnTime)]
    [InlineData(1, TicketResponseOutcome.Late)]
    public async Task StartWork_ShouldPersistControlledResponseAndAudit(
        int seconds, TicketResponseOutcome expectedOutcome)
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var before = await db.Tickets.AsNoTracking().SingleAsync();
        var now = before.ResponseDeadlineUtc.AddSeconds(seconds);
        var service = Service(db, now);
        var actor = Actor(fixture);
        var details = await service.GetStartWorkAsync(actor, fixture.TicketId);
        Assert.NotNull(details);
        Assert.Equal(fixture.Version, details!.Version);
        Assert.Equal(TicketLifecycleOutcome.Success,
            await service.StartWorkAsync(actor, fixture.TicketId, fixture.Version));

        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        var history = await verification.TicketHistoryEntries.ToListAsync();
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.Equal<DateTimeOffset?>(now, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.TechnicianId, saved.TechnicianId);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.NotEqual(before.Version, saved.Version);
        Assert.Equal(expectedOutcome, TicketResponseEvaluator.Evaluate(
            saved.ResponseDeadlineUtc, saved.InitialResponseAtUtc, now.AddHours(1)));
        Assert.Equal(4, history.Count);
        var entry = Assert.Single(history, x => x.OperationType == "StartWork");
        Assert.Equal(actor.AccountId, entry.ActorId);
        Assert.Equal(saved.Id, entry.TicketId);
        Assert.Equal(now, entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Assigned", entry.PreviousValue);
        Assert.Equal("InProgress", entry.NewValue);
        Assert.Null(await Service(verification).GetStartWorkAsync(actor, fixture.TicketId));
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketLifecycleOutcome.NotFound)]
    [InlineData(TicketStatus.InProgress, TicketLifecycleOutcome.InvalidStatus)]
    [InlineData(TicketStatus.Resolved, TicketLifecycleOutcome.InvalidStatus)]
    [InlineData(TicketStatus.Closed, TicketLifecycleOutcome.InvalidStatus)]
    public async Task InvalidState_ShouldNotPersist(TicketStatus status, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync(status);
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var service = Service(db);
        Assert.Null(await service.GetStartWorkAsync(Actor(fixture), fixture.TicketId));
        Assert.Equal(expected, await service.StartWorkAsync(
            Actor(fixture), fixture.TicketId, fixture.Version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("anonymous", TicketLifecycleOutcome.Forbidden)]
    [InlineData("inactive-claim", TicketLifecycleOutcome.Forbidden)]
    [InlineData("unauthenticated", TicketLifecycleOutcome.Forbidden)]
    [InlineData("requester", TicketLifecycleOutcome.Forbidden)]
    [InlineData("coordinator", TicketLifecycleOutcome.Forbidden)]
    [InlineData("different-technician", TicketLifecycleOutcome.NotFound)]
    [InlineData("persisted-inactive", TicketLifecycleOutcome.Forbidden)]
    [InlineData("persisted-role", TicketLifecycleOutcome.Forbidden)]
    public async Task UnauthorizedActor_ShouldNotPersist(string scenario, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync(
            currentActive: scenario != "persisted-inactive",
            currentRole: scenario == "persisted-role" ? OperationalRoles.Requester : OperationalRoles.Technician);
        var actor = Actor(fixture);
        AuthorizationActor? candidate = scenario switch
        {
            "anonymous" => null,
            "inactive-claim" => actor with { IsActive = false },
            "unauthenticated" => actor with { IsAuthenticated = false },
            "requester" => new(fixture.RequesterId, OperationalRoles.Requester, true, true),
            "coordinator" => fixture.Coordinator,
            "different-technician" => actor with { AccountId = fixture.ReplacementId },
            _ => actor
        };
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var service = Service(db);
        Assert.Null(await service.GetStartWorkAsync(candidate, fixture.TicketId));
        Assert.Equal(expected, await service.StartWorkAsync(candidate, fixture.TicketId, fixture.Version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("empty-ticket", TicketLifecycleOutcome.InvalidInput)]
    [InlineData("empty-version", TicketLifecycleOutcome.InvalidInput)]
    [InlineData("missing-ticket", TicketLifecycleOutcome.NotFound)]
    [InlineData("stale-version", TicketLifecycleOutcome.Conflict)]
    public async Task InvalidCommand_ShouldNotPersist(string scenario, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var id = scenario switch
        {
            "empty-ticket" => Guid.Empty,
            "missing-ticket" => Guid.NewGuid(),
            _ => fixture.TicketId
        };
        var version = scenario switch
        {
            "empty-version" => Guid.Empty,
            "stale-version" => Guid.NewGuid(),
            _ => fixture.Version
        };
        Assert.Equal(expected, await Service(db).StartWorkAsync(Actor(fixture), id, version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task CompetingStartWorkSnapshots_ShouldCommitOnlyOne()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var first = fixture.Open();
        await using var second = fixture.Open();
        var a = new TicketLifecycleStore(first);
        var b = new TicketLifecycleStore(second);
        var ticketA = (await a.LoadAsync(fixture.TicketId))!;
        var ticketB = (await b.LoadAsync(fixture.TicketId))!;
        var accountA = await a.LoadAccountAsync(fixture.CurrentId);
        var accountB = await b.LoadAccountAsync(fixture.CurrentId);
        var time = CreatedAt.AddHours(2);
        var historyA = ticketA.StartWork(accountA, time);
        var historyB = ticketB.StartWork(accountB, time.AddMinutes(1));
        Assert.Equal(TicketLifecycleOutcome.Success,
            await a.SaveStartWorkAsync(ticketA, historyA, fixture.CurrentId));
        var committed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict,
            await b.SaveStartWorkAsync(ticketB, historyB, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, second.Entry(ticketB).State);
        Assert.Equal(0, await second.SaveChangesAsync());
        Assert.Equal(committed, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task AccountChangeBeforeCommit_ShouldRejectAndDetach(bool roleChange)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.StartWork(await store.LoadAccountAsync(fixture.CurrentId), CreatedAt.AddHours(2));
        await using (var change = fixture.Open())
        {
            var account = await change.UserAccounts.SingleAsync(x => x.Id == fixture.CurrentId);
            if (roleChange) account.Role = OperationalRoles.Requester;
            else account.IsActive = false;
            await change.SaveChangesAsync();
        }
        Assert.Equal(TicketLifecycleOutcome.Forbidden,
            await store.SaveStartWorkAsync(ticket, history, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task ReassignmentBeforeCommit_ShouldRejectFormerAssignee()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.StartWork(await store.LoadAccountAsync(fixture.CurrentId), CreatedAt.AddHours(2));
        await using (var change = fixture.Open())
        {
            var reassignment = new TicketReassignmentService(new TicketAssignmentStore(change),
                new FixedTimeProvider(CreatedAt.AddHours(2)));
            Assert.Equal(TicketAssignmentOutcome.Success, await reassignment.ReassignAsync(
                fixture.Coordinator, fixture.TicketId, fixture.ReplacementId, fixture.Version));
        }
        var committed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict,
            await store.SaveStartWorkAsync(ticket, history, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(committed, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackStartWork()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_start_work_history
            BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'StartWork'
            BEGIN
                SELECT RAISE(ABORT, 'Synthetic start-work history failure');
            END;
            """);
        Assert.Equal(TicketLifecycleOutcome.PersistenceFailure,
            await Service(db).StartWorkAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(
            Path.GetTempPath(),
            $"cihd-start-work-{Guid.NewGuid():N}.db");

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
