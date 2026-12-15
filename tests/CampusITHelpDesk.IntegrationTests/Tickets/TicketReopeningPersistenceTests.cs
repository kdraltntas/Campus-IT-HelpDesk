using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketReopeningPersistenceTests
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
    [InlineData(0L)]
    [InlineData(1L)]
    [InlineData(72L * TimeSpan.TicksPerHour - 1)]
    [InlineData(72L * TimeSpan.TicksPerHour)]
    public async Task EligibleReopening_ShouldPersistAndPreserveInformation(long ticks)
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var before = await db.Tickets.AsNoTracking().SingleAsync();
        var priorHistory = await db.TicketHistoryEntries.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        var time = ResolvedAt.AddTicks(ticks);
        var service = Service(db, time);
        var details = await service.GetReopeningAsync(Actor(fixture), fixture.TicketId);
        Assert.NotNull(details);
        Assert.Equal(fixture.Version, details.Version);
        Assert.Equal(TicketLifecycleOutcome.Success, await service.ReopenAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.AsNoTracking().SingleAsync();
        Assert.Equal(TicketStatus.InProgress, saved.Status);
        Assert.NotEqual(before.Version, saved.Version);
        Assert.Equal(before.CreatedAtUtc, saved.CreatedAtUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.ResolutionNote, saved.ResolutionNote);
        Assert.Equal(before.LatestResolvedAtUtc, saved.LatestResolvedAtUtc);
        Assert.Equal(before.TechnicianId, saved.TechnicianId);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.Null(saved.ClosedAtUtc);
        var history = await verification.TicketHistoryEntries.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
        var entry = Assert.Single(history, x => x.OperationType == "ReopenTicket");
        Assert.Equal(fixture.RequesterId, entry.ActorId);
        Assert.Equal(time, entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("InProgress", entry.NewValue);
        Assert.Equal(JsonSerializer.Serialize(priorHistory), JsonSerializer.Serialize(history.Where(x => x.Id != entry.Id).ToList()));
    }

    // DT-01--06: multiple failed guards demonstrate ordered first-failure handling.
    [Theory]
    [InlineData("anonymous", TicketLifecycleOutcome.Forbidden)]
    [InlineData("inactive-owner", TicketLifecycleOutcome.Forbidden)]
    [InlineData("wrong-role", TicketLifecycleOutcome.Forbidden)]
    [InlineData("non-owner", TicketLifecycleOutcome.NotFound)]
    [InlineData("closed", TicketLifecycleOutcome.InvalidStatus)]
    [InlineData("open", TicketLifecycleOutcome.InvalidStatus)]
    [InlineData("assigned", TicketLifecycleOutcome.InvalidStatus)]
    [InlineData("in-progress", TicketLifecycleOutcome.InvalidStatus)]
    [InlineData("negative", TicketLifecycleOutcome.InvalidReopeningPeriod)]
    [InlineData("expired", TicketLifecycleOutcome.InvalidReopeningPeriod)]
    [InlineData("missing-timestamp", TicketLifecycleOutcome.InvalidReopeningPeriod)]
    [InlineData("inactive-assignee", TicketLifecycleOutcome.IneligibleAssignee)]
    [InlineData("role-ineligible", TicketLifecycleOutcome.IneligibleAssignee)]
    [InlineData("unassigned", TicketLifecycleOutcome.IneligibleAssignee)]
    [InlineData("stale", TicketLifecycleOutcome.Conflict)]
    public async Task FirstFailedCondition_ShouldDetermineOutcome(string scenario, TicketLifecycleOutcome expected)
    {
        var status = scenario switch
        {
            "closed" => TicketStatus.Closed, "open" => TicketStatus.Open,
            "assigned" => TicketStatus.Assigned, "in-progress" => TicketStatus.InProgress,
            _ => TicketStatus.Resolved
        };
        var validPeriod = scenario is "inactive-assignee" or "role-ineligible" or "unassigned" or "stale" or "missing-timestamp";
        var now = validPeriod ? ClosedAt : scenario == "negative" ? ResolvedAt.AddTicks(-1) : ResolvedAt.AddHours(72).AddTicks(1);
        await using var fixture = await Fixture.CreateAsync(status,
            currentActive: scenario is "stale" or "role-ineligible" or "unassigned",
            currentRole: scenario == "role-ineligible" ? OperationalRoles.Coordinator : OperationalRoles.Technician);
        await using (var edit = fixture.Open())
        {
            if (scenario == "inactive-owner")
                (await edit.UserAccounts.SingleAsync(x => x.Id == fixture.RequesterId)).IsActive = false;
            // Test-only inconsistent persisted snapshots; no product mutation creates these.
            if (scenario == "missing-timestamp")
                edit.Entry(await edit.Tickets.SingleAsync()).Property(x => x.LatestResolvedAtUtc).CurrentValue = null;
            if (scenario == "unassigned")
                edit.Entry(await edit.Tickets.SingleAsync()).Property(x => x.TechnicianId).CurrentValue = null;
            await edit.SaveChangesAsync();
        }
        var owner = Actor(fixture);
        AuthorizationActor? actor = scenario switch
        {
            "anonymous" => null,
            "wrong-role" => fixture.Coordinator,
            "non-owner" => owner with { AccountId = fixture.AlternativeId },
            _ => owner
        };
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        Assert.Equal(expected, await Service(db, now).ReopenAsync(actor, fixture.TicketId, Guid.NewGuid()));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData("empty-ticket", TicketLifecycleOutcome.InvalidInput)]
    [InlineData("empty-version", TicketLifecycleOutcome.InvalidInput)]
    [InlineData("missing-ticket", TicketLifecycleOutcome.NotFound)]
    public async Task InvalidCommand_ShouldNotPersist(string scenario, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var id = scenario == "empty-ticket" ? Guid.Empty : scenario == "missing-ticket" ? Guid.NewGuid() : fixture.TicketId;
        var version = scenario == "empty-version" ? Guid.Empty : fixture.Version;
        Assert.Equal(expected, await Service(db).ReopenAsync(Actor(fixture), id, version));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task CompetingClosureAndReopening_ShouldCommitOnlyWinner(bool reopenWins) =>
        VerifyClosureAndReopeningAsync(ClosedAt, reopenWins);

    [Trait("Reliability", "REL-04")]
    [Theory]
    [MemberData(nameof(Reliability.Runs), MemberType = typeof(Reliability))]
    public Task ConcurrentClosureAndReopening_ShouldCommitOnlyOneWinner(int run) =>
        VerifyClosureAndReopeningAsync(ClosedAt.AddMinutes(run), reopenFirst: null);

    private static async Task VerifyClosureAndReopeningAsync(DateTimeOffset time, bool? reopenFirst)
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var closeDb = fixture.Open();
        await using var reopenDb = fixture.Open();
        var closeStore = new TicketLifecycleStore(closeDb);
        var reopenStore = new TicketLifecycleStore(reopenDb);
        var closing = (await closeStore.LoadAsync(fixture.TicketId))!;
        var reopening = (await reopenStore.LoadAsync(fixture.TicketId))!;
        Assert.Equal(closing.Version, reopening.Version);
        Assert.Equal(fixture.Version, closing.Version);
        var originalHistory = await closeDb.TicketHistoryEntries.AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
        var closeHistory = closing.Close(await closeStore.LoadAccountAsync(fixture.RequesterId), time);
        var reopenHistory = reopening.Reopen(await reopenStore.LoadAccountAsync(fixture.RequesterId),
            await reopenStore.LoadAccountAsync(fixture.CurrentId), time);
        Task<TicketLifecycleOutcome> Close() => closeStore.SaveClosureAsync(closing, closeHistory, fixture.RequesterId);
        Task<TicketLifecycleOutcome> Reopen() => reopenStore.SaveReopeningAsync(reopening, reopenHistory, fixture.RequesterId, time);

        bool reopenWins;
        if (reopenFirst is bool ordered)
        {
            reopenWins = ordered;
            Assert.Equal(TicketLifecycleOutcome.Success, await (ordered ? Reopen() : Close()));
            var committed = await fixture.SnapshotAsync();
            Assert.Equal(TicketLifecycleOutcome.Conflict, await (ordered ? Close() : Reopen()));
            Assert.Equal(committed, await fixture.SnapshotAsync());
        }
        else
        {
            var (close, reopen) = await Reliability.SaveTogetherAsync(Close, Reopen);
            reopenWins = reopen == TicketLifecycleOutcome.Success;
            Assert.Equal(TicketLifecycleOutcome.Success, reopenWins ? reopen : close);
            Assert.Equal(TicketLifecycleOutcome.Conflict, reopenWins ? close : reopen);
        }

        var loser = reopenWins ? closeDb : reopenDb;
        Assert.Equal(EntityState.Detached, loser.Entry(reopenWins ? closing : reopening).State);
        Assert.Equal(0, await loser.SaveChangesAsync());
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        Assert.Equal(reopenWins ? TicketStatus.InProgress : TicketStatus.Closed, saved.Status);
        Assert.NotEqual(fixture.Version, saved.Version);
        Assert.Equal(fixture.CurrentId, saved.TechnicianId);
        Assert.Equal(CreatedAt.AddHours(2), saved.InitialResponseAtUtc);
        Assert.Equal(CreatedAt.AddHours(12), saved.ResponseDeadlineUtc);
        Assert.Equal(JsonSerializer.Serialize(reopenWins ? reopening : closing), JsonSerializer.Serialize(saved));
        var history = await verification.TicketHistoryEntries.AsNoTracking()
            .OrderBy(x => x.Id).ToListAsync();
        var entry = Assert.Single(history, x => x.OperationType == "CloseTicket" || x.OperationType == "ReopenTicket");
        var expected = Assert.Single(reopenWins ? reopenHistory : closeHistory);
        Assert.Equal(JsonSerializer.Serialize(expected), JsonSerializer.Serialize(entry));
        Assert.Equal(JsonSerializer.Serialize(originalHistory),
            JsonSerializer.Serialize(history.Where(x => x.Id != entry.Id)));
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(true, true)]
    [InlineData(false, false)]
    [InlineData(false, true)]
    public async Task AccountChangeBeforeCommit_ShouldReject(bool owner, bool roleChange)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.Reopen(await store.LoadAccountAsync(fixture.RequesterId), await store.LoadAccountAsync(fixture.CurrentId), ClosedAt);
        await using (var change = fixture.Open())
        {
            var account = await change.UserAccounts.SingleAsync(x => x.Id == (owner ? fixture.RequesterId : fixture.CurrentId));
            if (roleChange) account.Role = OperationalRoles.Coordinator;
            else account.IsActive = false;
            await change.SaveChangesAsync();
        }
        Assert.Equal(owner ? TicketLifecycleOutcome.Forbidden : TicketLifecycleOutcome.IneligibleAssignee,
            await store.SaveReopeningAsync(ticket, history, fixture.RequesterId, ClosedAt));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.All(history, x => Assert.Equal(EntityState.Detached, db.Entry(x).State));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task InactiveAssignmentRecovery_ShouldPermitReopeningWithReplacement()
    {
        await using var fixture = await Fixture.CreateAsync(currentActive: false);
        await using (var db = fixture.Open())
        {
            Assert.Equal(TicketLifecycleOutcome.IneligibleAssignee, await Service(db).ReopenAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        }
        // Exercise the existing application service and transactional recovery store.
        await using (var db = fixture.Open())
        {
            var service = new TicketReassignmentService(new TicketAssignmentStore(db), new FixedTimeProvider(ClosedAt));
            Assert.Equal(TicketAssignmentOutcome.Success, await service.ReassignAsync(fixture.Coordinator,
                fixture.TicketId, fixture.ReplacementId, fixture.Version));
        }
        await using (var recoveryVerification = fixture.Open())
        {
            var recovered = await recoveryVerification.Tickets.AsNoTracking().SingleAsync();
            Assert.Equal(TicketStatus.Resolved, recovered.Status);
            Assert.Equal(CreatedAt.AddHours(12), recovered.ResponseDeadlineUtc);
            Assert.Equal<DateTimeOffset?>(ResolvedAt, recovered.LatestResolvedAtUtc);
            Assert.Equal<Guid?>(fixture.ReplacementId, recovered.TechnicianId);
        }
        await using var reopened = fixture.Open();
        var version = await reopened.Tickets.Select(x => x.Version).SingleAsync();
        Assert.Equal(TicketLifecycleOutcome.Success, await Service(reopened).ReopenAsync(Actor(fixture), fixture.TicketId, version));
        await using var verification = fixture.Open();
        var saved = await verification.Tickets.SingleAsync();
        Assert.Equal<Guid?>(fixture.ReplacementId, saved.TechnicianId);
        Assert.Equal(TicketStatus.InProgress, saved.Status);
    }

    [Fact]
    public async Task ActiveRoleIneligibleAssignee_ShouldRemainBlockedUnderCLR01()
    {
        await using var fixture = await Fixture.CreateAsync(currentRole: OperationalRoles.Coordinator);
        var before = await fixture.SnapshotAsync();
        await using (var db = fixture.Open())
        {
            Assert.Equal(TicketLifecycleOutcome.IneligibleAssignee,
                await Service(db).ReopenAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        }
        await using (var db = fixture.Open())
        {
            var recovery = new TicketReassignmentService(new TicketAssignmentStore(db), new FixedTimeProvider(ClosedAt));
            Assert.Null(await recovery.GetAsync(fixture.Coordinator, fixture.TicketId));
            Assert.Equal(TicketAssignmentOutcome.InvalidStatus, await recovery.ReassignAsync(fixture.Coordinator,
                fixture.TicketId, fixture.ReplacementId, fixture.Version));
        }
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SameTargetState_ShouldNotConfuseStartWorkAndReopening(bool startWork)
    {
        await using var fixture = await Fixture.CreateAsync(startWork ? TicketStatus.Assigned : TicketStatus.Resolved);
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = startWork
            ? ticket.StartWork(await store.LoadAccountAsync(fixture.CurrentId), ClosedAt)
            : ticket.Reopen(await store.LoadAccountAsync(fixture.RequesterId), await store.LoadAccountAsync(fixture.CurrentId), ClosedAt);
        var result = startWork
            ? await store.SaveReopeningAsync(ticket, history, fixture.RequesterId, ClosedAt)
            : await store.SaveStartWorkAsync(ticket, history, fixture.CurrentId);
        Assert.Equal(TicketLifecycleOutcome.InvalidStatus, result);
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task ResolutionTimestampChangedWithoutVersion_ShouldRejectPreparedReopening()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var store = new TicketLifecycleStore(db);
        var ticket = (await store.LoadAsync(fixture.TicketId))!;
        var history = ticket.Reopen(await store.LoadAccountAsync(fixture.RequesterId),
            await store.LoadAccountAsync(fixture.CurrentId), ClosedAt);
        // Test-only inconsistent direct write: ordinary resolution renews the version.
        await using (var edit = fixture.Open())
        {
            var live = await edit.Tickets.SingleAsync();
            edit.Entry(live).Property(x => x.LatestResolvedAtUtc).CurrentValue = ResolvedAt.AddHours(-1);
            await edit.SaveChangesAsync();
        }
        var changed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict,
            await store.SaveReopeningAsync(ticket, history, fixture.RequesterId, ClosedAt));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(changed, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackReopening()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_reopening_history BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'ReopenTicket'
            BEGIN SELECT RAISE(ABORT, 'Synthetic reopening history failure'); END;
            """);
        Assert.Equal(TicketLifecycleOutcome.PersistenceFailure, await Service(db).ReopenAsync(Actor(fixture), fixture.TicketId, fixture.Version));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(
            Path.GetTempPath(),
            $"cihd-reopening-{Guid.NewGuid():N}.db");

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
