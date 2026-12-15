using System.Text.Json;
using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketResolutionPersistenceTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ResolvedAt = CreatedAt.AddHours(3);
    private const string Note = "Campus network configuration restored.";

    private sealed class FixedTimeProvider(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static AuthorizationActor Actor(Fixture fixture) =>
        new(fixture.CurrentId, OperationalRoles.Technician, true, true);

    private static TicketLifecycleService Service(HelpDeskDbContext db, DateTimeOffset? time = null) =>
        new(new TicketLifecycleStore(db), new FixedTimeProvider(time ?? ResolvedAt));

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Resolve_ShouldPersistNoteTimestampAndBothAuditEntries(bool longNote)
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var db = fixture.Open();
        var before = await db.Tickets.AsNoTracking().SingleAsync();
        var service = Service(db);
        var actor = Actor(fixture);
        var note = longNote ? new string('x', 2501) : " \t" + new string('x', 20) + "\n ";
        var details = await service.GetResolutionAsync(actor, fixture.TicketId);
        Assert.NotNull(details);
        Assert.Equal(fixture.Version, details!.Version);
        Assert.Equal(TicketLifecycleOutcome.Success,
            await service.ResolveAsync(actor, fixture.TicketId, fixture.Version, note));

        await using var verification = fixture.Open();
        var saved = await verification.Tickets.AsNoTracking().SingleAsync();
        var history = await verification.TicketHistoryEntries.AsNoTracking().ToListAsync();
        Assert.Equal(TicketStatus.Resolved, saved.Status);
        Assert.Equal(note, saved.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(ResolvedAt, saved.LatestResolvedAtUtc);
        Assert.Equal(before.InitialResponseAtUtc, saved.InitialResponseAtUtc);
        Assert.Equal(before.ResponseDeadlineUtc, saved.ResponseDeadlineUtc);
        Assert.Equal(before.TechnicianId, saved.TechnicianId);
        Assert.Equal(before.RequesterId, saved.RequesterId);
        Assert.NotEqual(before.Version, saved.Version);
        Assert.Equal(6, history.Count);
        var transition = Assert.Single(history, x => x.OperationType == "ResolveTicket");
        var noteEntry = Assert.Single(history, x => x.OperationType == "ResolutionNote");
        Assert.Equal("InProgress", transition.PreviousValue);
        Assert.Equal("Resolved", transition.NewValue);
        Assert.Null(noteEntry.PreviousValue);
        Assert.Equal(note, noteEntry.NewValue);
        foreach (var entry in new[] { transition, noteEntry })
        {
            Assert.Equal(actor.AccountId, entry.ActorId);
            Assert.Equal(saved.Id, entry.TicketId);
            Assert.Equal(ResolvedAt, entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        }
        Assert.Null(await Service(verification).GetResolutionAsync(actor, fixture.TicketId));
    }

    [Theory]
    [InlineData(TicketStatus.Open, TicketLifecycleOutcome.NotFound)]
    [InlineData(TicketStatus.Assigned, TicketLifecycleOutcome.InvalidStatus)]
    [InlineData(TicketStatus.Resolved, TicketLifecycleOutcome.InvalidStatus)]
    [InlineData(TicketStatus.Closed, TicketLifecycleOutcome.InvalidStatus)]
    public async Task InvalidState_ShouldNotPersist(TicketStatus status, TicketLifecycleOutcome expected)
    {
        await using var fixture = await Fixture.CreateAsync(status);
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        var service = Service(db);
        Assert.Null(await service.GetResolutionAsync(Actor(fixture), fixture.TicketId));
        Assert.Equal(expected, await service.ResolveAsync(Actor(fixture), fixture.TicketId, fixture.Version, Note));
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
        Assert.Null(await service.GetResolutionAsync(candidate, fixture.TicketId));
        Assert.Equal(expected, await service.ResolveAsync(candidate, fixture.TicketId, fixture.Version, Note));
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
        Assert.Equal(expected, await Service(db).ResolveAsync(Actor(fixture), id, version, Note));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Trait("Reliability", "REL-07")]
    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("Incomplete")]
    [InlineData("1234567890123456789")]
    [InlineData("1234567890 123456789")]
    [InlineData("123456789012345678\U0001F527")]
    [InlineData("1234567890123456789\u3000")]
    [InlineData(" \t\r\n\u00A0")]
    [InlineData("1234567890123456789 \t\u2003")]
    public async Task InvalidNote_ShouldNotPersist(string? note)
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        Assert.Equal(TicketLifecycleOutcome.InvalidInput,
            await Service(db).ResolveAsync(Actor(fixture), fixture.TicketId, fixture.Version, note));
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task CompetingResolutionSnapshots_ShouldCommitOnlyOne()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using var first = fixture.Open();
        await using var second = fixture.Open();
        var a = new TicketLifecycleStore(first);
        var b = new TicketLifecycleStore(second);
        var ticketA = (await a.LoadAsync(fixture.TicketId))!;
        var ticketB = (await b.LoadAsync(fixture.TicketId))!;
        var historyA = ticketA.Resolve(await a.LoadAccountAsync(fixture.CurrentId), Note, ResolvedAt);
        var historyB = ticketB.Resolve(await b.LoadAccountAsync(fixture.CurrentId), "Different configuration restored.", ResolvedAt.AddMinutes(1));
        Assert.Equal(TicketLifecycleOutcome.Success, await a.SaveResolutionAsync(ticketA, historyA, fixture.CurrentId));
        var committed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict, await b.SaveResolutionAsync(ticketB, historyB, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, second.Entry(ticketB).State);
        Assert.All(historyB, entry => Assert.Equal(EntityState.Detached, second.Entry(entry).State));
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
        var history = ticket.Resolve(await store.LoadAccountAsync(fixture.CurrentId), Note, ResolvedAt);
        await using (var change = fixture.Open())
        {
            var account = await change.UserAccounts.SingleAsync(x => x.Id == fixture.CurrentId);
            if (roleChange) account.Role = OperationalRoles.Requester;
            else account.IsActive = false;
            await change.SaveChangesAsync();
        }
        Assert.Equal(TicketLifecycleOutcome.Forbidden, await store.SaveResolutionAsync(ticket, history, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.All(history, entry => Assert.Equal(EntityState.Detached, db.Entry(entry).State));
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
        var history = ticket.Resolve(await store.LoadAccountAsync(fixture.CurrentId), Note, ResolvedAt);
        await using (var change = fixture.Open())
        {
            var reassignment = new TicketReassignmentService(new TicketAssignmentStore(change), new FixedTimeProvider(ResolvedAt));
            Assert.Equal(TicketAssignmentOutcome.Success, await reassignment.ReassignAsync(
                fixture.Coordinator, fixture.TicketId, fixture.ReplacementId, fixture.Version));
        }
        var committed = await fixture.SnapshotAsync();
        Assert.Equal(TicketLifecycleOutcome.Conflict, await store.SaveResolutionAsync(ticket, history, fixture.CurrentId));
        Assert.Equal(EntityState.Detached, db.Entry(ticket).State);
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(committed, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackResolution()
    {
        await using var fixture = await Fixture.CreateAsync();
        var before = await fixture.SnapshotAsync();
        await using var db = fixture.Open();
        await db.Database.ExecuteSqlRawAsync(
            """
            CREATE TRIGGER fail_resolution_note_history
            BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'ResolutionNote'
            BEGIN
                SELECT RAISE(ABORT, 'Synthetic resolution history failure');
            END;
            """);
        Assert.Equal(TicketLifecycleOutcome.PersistenceFailure,
            await Service(db).ResolveAsync(Actor(fixture), fixture.TicketId, fixture.Version, Note));
        Assert.Equal(0, await db.SaveChangesAsync());
        Assert.Equal(before, await fixture.SnapshotAsync());
    }

    [Fact]
    public async Task SyntheticReopenedState_ShouldRetainBothResolutions()
    {
        await using var fixture = await Fixture.CreateAsync();
        await using (var first = fixture.Open())
        {
            Assert.Equal(TicketLifecycleOutcome.Success, await Service(first).ResolveAsync(Actor(fixture), fixture.TicketId, fixture.Version, Note));
        }
        Guid version;
        DateTimeOffset? initialResponse;
        DateTimeOffset deadline;
        // Test re-resolution only. Actual reopening remains CIHD-33 scope.
        await using (var reopened = fixture.Open())
        {
            var ticket = await reopened.Tickets.SingleAsync();
            initialResponse = ticket.InitialResponseAtUtc;
            deadline = ticket.ResponseDeadlineUtc;
            version = Guid.NewGuid();
            reopened.Entry(ticket).Property(x => x.Status).CurrentValue = TicketStatus.InProgress;
            reopened.Entry(ticket).Property(x => x.Version).CurrentValue = version;
            await reopened.SaveChangesAsync();
        }
        var nextTime = ResolvedAt.AddHours(1);
        const string newNote = "Second resolution verified by technician.";
        await using (var second = fixture.Open())
        {
            Assert.Equal(TicketLifecycleOutcome.Success, await Service(second, nextTime).ResolveAsync(Actor(fixture), fixture.TicketId, version, newNote));
        }
        await using var verify = fixture.Open();
        var saved = await verify.Tickets.SingleAsync();
        var notes = (await verify.TicketHistoryEntries.Where(x => x.OperationType == "ResolutionNote").ToListAsync()).OrderBy(x => x.TimestampUtc).ToArray();
        Assert.Equal(2, notes.Length);
        Assert.Equal(Note, notes[0].NewValue);
        Assert.Equal(ResolvedAt, notes[0].TimestampUtc);
        Assert.Equal(Note, notes[1].PreviousValue);
        Assert.Equal(newNote, notes[1].NewValue);
        Assert.Equal(nextTime, notes[1].TimestampUtc);
        Assert.Equal(newNote, saved.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(nextTime, saved.LatestResolvedAtUtc);
        Assert.Equal(initialResponse, saved.InitialResponseAtUtc);
        Assert.Equal(deadline, saved.ResponseDeadlineUtc);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(
            Path.GetTempPath(),
            $"cihd-resolution-{Guid.NewGuid():N}.db");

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
            TicketStatus status = TicketStatus.InProgress,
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

                if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
                {
                    database.TicketHistoryEntries.AddRange(ticket.StartWork(current, CreatedAt.AddHours(2)));
                }

                // Synthetic later-state fixtures isolate forbidden resolution transitions.
                database.Entry(ticket).Property(x => x.Status).CurrentValue = status;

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
