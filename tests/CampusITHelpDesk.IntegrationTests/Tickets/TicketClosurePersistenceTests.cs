using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketClosurePersistenceTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ResolvedAt = CreatedAt.AddHours(3);
    private static readonly DateTimeOffset ClosedAt = ResolvedAt.AddHours(1);
    private const string Note = "Campus network configuration restored.";

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static AuthorizationActor Actor(Fixture fixture) =>
        new(fixture.RequesterId, OperationalRoles.Requester, true, true);

    private static TicketLifecycleService Service(HelpDeskDbContext db, DateTimeOffset? time = null) =>
        new(new TicketLifecycleStore(db), new FixedTimeProvider(time ?? ClosedAt));

    [Theory]
    [InlineData(true, 1)]
    [InlineData(false, 73)]
    public async Task OwnerConfirmation_ShouldPersistClosureAndPreserveResolution(bool activeTechnician, int hours)
    {
        await using var fixture = await Fixture.CreateAsync(currentActive: activeTechnician);
        await using var db = fixture.Open();
        var before = await db.Tickets.AsNoTracking().SingleAsync();
        var time = ResolvedAt.AddHours(hours);
        var service = Service(db, time);
        var actor = Actor(fixture);
        var details = await service.GetClosureAsync(actor, fixture.TicketId);
        Assert.NotNull(details);
        Assert.Equal(Note, details.ResolutionNote);
        Assert.Equal(fixture.Version, details.Version);
        Assert.Equal(TicketLifecycleOutcome.Success, await service.CloseAsync(actor, fixture.TicketId, fixture.Version));
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.AsNoTracking().SingleAsync();
        var history = await verification.TicketHistoryEntries.AsNoTracking().ToListAsync();
        Assert.Equal(TicketStatus.Closed, saved.Status);
        Assert.Equal<DateTimeOffset?>(time, saved.ClosedAtUtc);
        Assert.Equal(before.ResolutionNote, saved.ResolutionNote);
        Assert.Equal(before.LatestResolvedAtUtc, saved.LatestResolvedAtUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.TechnicianId, saved.TechnicianId);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.NotEqual(before.Version, saved.Version);
        Assert.Equal(7, history.Count);
        var entry = Assert.Single(history, x => x.OperationType == "CloseTicket");
        Assert.Equal(actor.AccountId, entry.ActorId);
        Assert.Equal(saved.Id, entry.TicketId);
        Assert.Equal(time, entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("Closed", entry.NewValue);
        Assert.Null(await Service(verification).GetClosureAsync(actor, fixture.TicketId));
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public async Task InvalidState_ShouldNotPersist(TicketStatus status)
    {
        await using var fixture = await Fixture.CreateAsync(status);
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var service = Service(db);
        Assert.Null(await service.GetClosureAsync(Actor(fixture), fixture.TicketId));
        Assert.Equal(TicketLifecycleOutcome.InvalidStatus, await service.CloseAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("anonymous", TicketLifecycleOutcome.Forbidden)]
    [InlineData("unauthenticated", TicketLifecycleOutcome.Forbidden)]
    [InlineData("inactive-claim", TicketLifecycleOutcome.Forbidden)]
    [InlineData("technician", TicketLifecycleOutcome.Forbidden)]
    [InlineData("coordinator", TicketLifecycleOutcome.Forbidden)]
    [InlineData("other-requester", TicketLifecycleOutcome.NotFound)]
    [InlineData("persisted-inactive", TicketLifecycleOutcome.Forbidden)]
    [InlineData("persisted-role", TicketLifecycleOutcome.Forbidden)]
    public async Task InvalidActor_ShouldNotPersist(string scenario, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync();
        if (scenario is "persisted-inactive" or "persisted-role")
        {
            await using var change = fixture.Open();
            var owner = await change.UserAccounts.SingleAsync(x => x.Id == fixture.RequesterId);
            if (scenario == "persisted-inactive") owner.IsActive = false;
            else owner.Role = OperationalRoles.Technician;
            await change.SaveChangesAsync();
        }
        var actor = Actor(fixture);
        AuthorizationActor? candidate = scenario switch
        {
            "anonymous" => null,
            "unauthenticated" => actor with { IsAuthenticated = false },
            "inactive-claim" => actor with { IsActive = false },
            "technician" => new(fixture.CurrentId, OperationalRoles.Technician, true, true),
            "coordinator" => fixture.Coordinator,
            "other-requester" => actor with { AccountId = fixture.AlternativeId },
            _ => actor
        };
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var service = Service(db);
        Assert.Null(await service.GetClosureAsync(candidate, fixture.TicketId));
        Assert.Equal(expected, await service.CloseAsync(candidate, fixture.TicketId, fixture.Version));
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
        var id = scenario == "empty-ticket" ? Guid.Empty : scenario == "missing-ticket" ? Guid.NewGuid() : fixture.TicketId;
        var version = scenario == "empty-version" ? Guid.Empty : scenario == "stale-version" ? Guid.NewGuid() : fixture.Version;
        Assert.Equal(expected, await Service(db).CloseAsync(Actor(fixture), id, version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task CompetingClosures_ShouldCommitOnlyOne()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var first = fixture.Open();
        await using var second = fixture.Open();
        var a = new TicketLifecycleStore(first);
        var b = new TicketLifecycleStore(second);
        var ticketA = (await a.LoadAsync(fixture.TicketId))!;
        var ticketB = (await b.LoadAsync(fixture.TicketId))!;
        var historyA = ticketA.Close(await a.LoadAccountAsync(fixture.RequesterId), ClosedAt);
        var historyB = ticketB.Close(await b.LoadAccountAsync(fixture.RequesterId), ClosedAt.AddMinutes(1));
        Assert.Equal(TicketLifecycleOutcome.Success, await a.SaveClosureAsync(ticketA, historyA, fixture.RequesterId));
        var committed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict, await b.SaveClosureAsync(ticketB, historyB, fixture.RequesterId));
        Assert.Equal(EntityState.Detached, second.Entry(ticketB).State);
        Assert.All(historyB, entry => Assert.Equal(EntityState.Detached, second.Entry(entry).State));
        Assert.Equal(0, await second.SaveChangesAsync());
        Assert.Equal(committed, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task OwnerAccountChangeBeforeCommit_ShouldReject(bool roleChange)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.Close(await store.LoadAccountAsync(fixture.RequesterId), ClosedAt);
        await using (var change = fixture.Open())
        {
            var owner = await change.UserAccounts.SingleAsync(x => x.Id == fixture.RequesterId);
            if (roleChange) owner.Role = OperationalRoles.Technician;
            else owner.IsActive = false;
            await change.SaveChangesAsync();
        }
        Assert.Equal(TicketLifecycleOutcome.Forbidden, await store.SaveClosureAsync(ticket, history, fixture.RequesterId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.All(history, entry => Assert.Equal(EntityState.Detached, db.Entry(entry).State));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task PersistedOwnerMismatchBeforeCommit_ShouldReject()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.Close(await store.LoadAccountAsync(fixture.RequesterId), ClosedAt);
        // Controlled test-only database alteration: no product ownership-transfer command exists.
        await using (var change = fixture.Open())
        {
            var live = await change.Tickets.SingleAsync();
            change.Entry(live).Property(x => x.RequesterId).CurrentValue = fixture.AlternativeId;
            await change.SaveChangesAsync();
        }
        var changed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict, await store.SaveClosureAsync(ticket, history, fixture.RequesterId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(changed, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackClosure()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_closure_history
            BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'CloseTicket'
            BEGIN
                SELECT RAISE(ABORT, 'Synthetic closure history failure');
            END;
            """);
        Assert.Equal(TicketLifecycleOutcome.PersistenceFailure, await Service(db).CloseAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(
            Path.GetTempPath(),
            $"cihd-closure-{Guid.NewGuid():N}.db");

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
            TicketStatus status = TicketStatus.Resolved,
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
                        OperationalRoles.Requester),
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

                if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
                {
                    database.TicketHistoryEntries.AddRange(ticket.StartWork(current, CreatedAt.AddHours(2)));
                }

                if (status is TicketStatus.Resolved or TicketStatus.Closed)
                {
                    database.TicketHistoryEntries.AddRange(ticket.Resolve(current, Note, ResolvedAt));
                }

                if (status == TicketStatus.Closed)
                {
                    // Seed an actual closed ticket for rejection tests.
                    var owner = await database.UserAccounts.SingleAsync(x => x.Id == fixture.RequesterId);
                    database.TicketHistoryEntries.AddRange(ticket.Close(owner, ClosedAt));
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
