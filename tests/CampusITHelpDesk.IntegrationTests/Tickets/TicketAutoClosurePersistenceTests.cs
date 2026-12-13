using System.Text.Json;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CampusITHelpDesk.IntegrationTests.Tickets;

public sealed class TicketAutoClosurePersistenceTests
{
    private static readonly DateTimeOffset Created = new(2026, 12, 1, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset Resolved = Created.AddHours(3);
    private static readonly DateTimeOffset Expired = Resolved.AddHours(72).AddTicks(1);
    private const string PreviousMigration = "20261209164510_AddTicketCreationSchema";

    private sealed class FixedClock(DateTimeOffset now) : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => now;
    }

    private static TicketAutoClosureService Service(HelpDeskDbContext db, DateTimeOffset now) =>
        new(new TicketAutoClosureStore(db, new FixedClock(now)), new FixedClock(now));

    [Theory]
    [InlineData(-1, false)]
    [InlineData(0, false)]
    [InlineData(1, true)]
    public async Task Sweep_ShouldRespectExactBoundaryAndBeIdempotent(int ticks, bool eligible)
    {
        await using var f = await Fixture.CreateAsync();
        var now = Resolved.AddHours(72).AddTicks(ticks);
        var before = await f.SnapshotAsync();
        await using var db = f.Open();
        var service = Service(db, now);
        var result = await service.RunOnceAsync();
        Assert.Equal(eligible ? 1 : 0, result.Closed);
        Assert.Equal(eligible ? 0 : 1, result.Ineligible);
        Assert.Equal(0, result.Failures + result.Conflicts);
        if (!eligible) Assert.Equal(before, await f.SnapshotAsync());
        else await f.AssertClosedAsync(now);
        var after = await f.SnapshotAsync();
        Assert.Equal(0, (await service.RunOnceAsync()).Closed);
        Assert.Equal(after, await f.SnapshotAsync());
    }

    [Fact]
    public async Task Sweep_ShouldCloseDespiteInactiveOwnerAndTechnician()
    {
        await using var f = await Fixture.CreateAsync();
        await using (var change = f.Open())
        {
            var accounts = await change.UserAccounts.ToListAsync();
            foreach (var account in accounts) account.IsActive = false;
            await change.SaveChangesAsync();
        }
        await using var db = f.Open();
        Assert.Equal(1, (await Service(db, Expired).RunOnceAsync()).Closed);
        await f.AssertClosedAsync(Expired);
    }

    [Theory]
    [InlineData("manual-close")]
    [InlineData("reopen")]
    [InlineData("reassign")]
    public async Task StaleCandidate_ShouldPreserveWinningRevision(string operation)
    {
        await using var f = await Fixture.CreateAsync();
        await using var first = f.Open();
        var store = new TicketAutoClosureStore(first, new FixedClock(Expired));
        var candidate = Assert.Single(await store.ListResolvedAsync());
        await using (var winner = f.Open())
        {
            var ticket = await winner.Tickets.SingleAsync();
            var owner = await winner.UserAccounts.SingleAsync(x => x.Id == f.OwnerId);
            var technician = await winner.UserAccounts.SingleAsync(x => x.Id == f.TechnicianId);
            IReadOnlyList<TicketHistoryEntry> history;
            if (operation == "manual-close") history = ticket.Close(owner, Expired);
            else if (operation == "reopen") history = ticket.Reopen(owner, technician, Resolved.AddHours(72));
            else
            {
                technician.IsActive = false;
                var replacement = await winner.UserAccounts.SingleAsync(x => x.Id == f.ReplacementId);
                history = ticket.ReassignTechnician(technician, replacement, f.CoordinatorId, Expired);
            }
            winner.TicketHistoryEntries.AddRange(history);
            await winner.SaveChangesAsync();
        }
        var expected = await f.SnapshotAsync();
        Assert.Equal(AutoClosureOutcome.Conflict, await store.TryCloseAsync(candidate));
        Assert.Equal(expected, await f.SnapshotAsync());
        Assert.Equal(0, await first.SaveChangesAsync());
    }

    [Fact]
    public async Task CompetingWorkers_ShouldCreateOnlyOneSystemEntry()
    {
        await using var f = await Fixture.CreateAsync();
        await using var first = f.Open();
        await using var second = f.Open();
        var a = new TicketAutoClosureStore(first, new FixedClock(Expired));
        var b = new TicketAutoClosureStore(second, new FixedClock(Expired));
        var ca = Assert.Single(await a.ListResolvedAsync());
        var cb = Assert.Single(await b.ListResolvedAsync());
        Assert.Equal(AutoClosureOutcome.Closed, await a.TryCloseAsync(ca));
        Assert.Equal(AutoClosureOutcome.Conflict, await b.TryCloseAsync(cb));
        await f.AssertClosedAsync(Expired);
    }

    [Fact]
    public async Task HistoryFailure_ShouldRollbackAndPermitLaterRetry()
    {
        await using var f = await Fixture.CreateAsync();
        var before = await f.SnapshotAsync();
        await using var db = f.Open();
        await db.Database.ExecuteSqlRawAsync("""
            CREATE TRIGGER fail_auto_closure BEFORE INSERT ON TicketHistoryEntries
            WHEN NEW.OperationType = 'AutoCloseTicket'
            BEGIN SELECT RAISE(ABORT, 'Synthetic audit failure'); END;
            """);
        var service = Service(db, Expired);
        Assert.Equal(1, (await service.RunOnceAsync()).Failures);
        Assert.Equal(before, await f.SnapshotAsync());
        Assert.Equal(0, await db.SaveChangesAsync());
        await db.Database.ExecuteSqlRawAsync("DROP TRIGGER fail_auto_closure;");
        var later = Expired.AddMinutes(1);
        Assert.Equal(1, (await Service(db, later).RunOnceAsync()).Closed);
        await f.AssertClosedAsync(later);
    }

    [Fact]
    public async Task MissingResolution_ShouldNotClose()
    {
        await using var f = await Fixture.CreateAsync();
        await using (var change = f.Open())
        {
            var t = await change.Tickets.SingleAsync();
            change.Entry(t).Property(x => x.LatestResolvedAtUtc).CurrentValue = null;
            await change.SaveChangesAsync();
        }
        var before = await f.SnapshotAsync();
        await using var db = f.Open();
        Assert.Equal(1, (await Service(db, Expired).RunOnceAsync()).Ineligible);
        Assert.Equal(before, await f.SnapshotAsync());
    }

    [Theory]
    [InlineData("CloseTicket", "null")]
    [InlineData("AutoCloseTicket", "valid")]
    [InlineData("CloseTicket", "empty")]
    [InlineData("CloseTicket", "unknown")]
    public async Task Database_ShouldRejectInvalidAuditActor(string operation, string actorKind)
    {
        await using var f = await Fixture.CreateAsync();
        await using var db = f.Open();
        Guid? actor = actorKind switch { "null" => null, "valid" => f.OwnerId, "empty" => Guid.Empty, _ => Guid.NewGuid() };
        var before = await f.SnapshotAsync();
        await Assert.ThrowsAsync<SqliteException>(() => db.Database.ExecuteSqlInterpolatedAsync($"""
            INSERT INTO TicketHistoryEntries (Id, TicketId, ActorId, OperationType, TimestampUtc, PreviousValue, NewValue)
            VALUES ({Guid.NewGuid()}, {f.TicketId}, {actor}, {operation}, {Expired}, {"Resolved"}, {"Closed"});
            """));
        Assert.Equal(before, await f.SnapshotAsync());
    }

    [Fact]
    public async Task UpgradeFromPreviousSchema_ShouldPreserveExistingRowsAndAllowSystemActor()
    {
        await using var f = await Fixture.CreateAsync(previousSchema: true);
        var before = await f.SnapshotAsync();
        await using (var db = f.Open())
        {
            await DatabaseSchemaInitializer.InitializeAsync(db);
            Assert.Empty(await db.Database.GetPendingMigrationsAsync());
            Assert.Equal(3, (await db.Database.GetAppliedMigrationsAsync()).Count());
            Assert.Equal(before, await f.SnapshotAsync());
            await db.Database.OpenConnectionAsync();
            try
            {
                using var command = db.Database.GetDbConnection().CreateCommand();
                command.CommandText = "PRAGMA foreign_key_check;";
                await using var reader = await command.ExecuteReaderAsync();
                Assert.False(await reader.ReadAsync());
            }
            finally { await db.Database.CloseConnectionAsync(); }
        }
        await using var restarted = f.Open();
        Assert.Equal(1, (await Service(restarted, Expired).RunOnceAsync()).Closed);
        await f.AssertClosedAsync(Expired);
    }

    private sealed class Fixture : IAsyncDisposable
    {
        private readonly string path = Path.Combine(Path.GetTempPath(), $"cihd-auto-close-{Guid.NewGuid():N}.db");
        public Guid OwnerId { get; } = Guid.NewGuid();
        public Guid TechnicianId { get; } = Guid.NewGuid();
        public Guid CoordinatorId { get; } = Guid.NewGuid();
        public Guid ReplacementId { get; } = Guid.NewGuid();
        public Guid TicketId { get; private set; }
        private Guid version;
        private string preserved = string.Empty;
        private string originalHistory = string.Empty;

        public HelpDeskDbContext Open() => new(new DbContextOptionsBuilder<HelpDeskDbContext>()
            .UseSqlite($"Data Source={path};Pooling=False;Foreign Keys=True").Options);

        public static async Task<Fixture> CreateAsync(bool previousSchema = false)
        {
            var f = new Fixture();
            try
            {
                await using var db = f.Open();
                if (previousSchema) await db.GetService<IMigrator>().MigrateAsync(PreviousMigration);
                else await DatabaseSchemaInitializer.InitializeAsync(db);
                var owner = Account(f.OwnerId, "requester", OperationalRoles.Requester);
                var technician = Account(f.TechnicianId, "technician", OperationalRoles.Technician);
                db.UserAccounts.AddRange(owner, technician, Account(f.CoordinatorId, "coordinator", OperationalRoles.Coordinator),
                    Account(f.ReplacementId, "replacement", OperationalRoles.Technician));
                await db.SaveChangesAsync();
                var ticket = Ticket.Create(new TicketCreationInput("Campus network issue", "Unable to access the campus network.",
                    "Engineering Building", TicketCategory.NetworkAndConnectivity, TicketImpact.MultipleUsers), owner.Id, Created);
                db.Tickets.Add(ticket);
                db.TicketHistoryEntries.Add(TicketHistoryEntry.ForCreation(ticket));
                db.TicketHistoryEntries.AddRange(ticket.AssignTechnician(technician, f.CoordinatorId, Created.AddHours(1)));
                db.TicketHistoryEntries.AddRange(ticket.StartWork(technician, Created.AddHours(2)));
                db.TicketHistoryEntries.AddRange(ticket.Resolve(technician, "Campus network connectivity restored.", Resolved));
                await db.SaveChangesAsync();
                f.TicketId = ticket.Id;
                f.version = ticket.Version;
                f.preserved = Preserved(ticket);
                f.originalHistory = JsonSerializer.Serialize(await db.TicketHistoryEntries.AsNoTracking().OrderBy(x => x.Id).ToListAsync());
                return f;
            }
            catch { await f.DisposeAsync(); throw; }
        }

        private static UserAccount Account(Guid id, string name, string role) => new()
        {
            Id = id, UserName = name, NormalizedUserName = UserAccount.NormalizeUserName(name),
            DisplayName = name, PasswordHash = "synthetic-test-placeholder", Role = role, IsActive = true
        };

        private static string Preserved(Ticket t) => JsonSerializer.Serialize(new
        {
            t.Id, t.Title, t.Description, t.Location, t.Category, t.Priority, t.Impact, t.RequesterId, t.TechnicianId,
            t.CreatedAtUtc, t.ResponseDeadlineUtc, t.InitialResponseAtUtc, t.ResolutionNote, t.LatestResolvedAtUtc
        });

        public async Task<string> SnapshotAsync()
        {
            await using var db = Open();
            return JsonSerializer.Serialize(new
            {
                Tickets = await db.Tickets.AsNoTracking().OrderBy(x => x.Id).ToListAsync(),
                History = await db.TicketHistoryEntries.AsNoTracking().OrderBy(x => x.Id).ToListAsync()
            });
        }

        public async Task AssertClosedAsync(DateTimeOffset now)
        {
            await using var db = Open();
            var t = await db.Tickets.AsNoTracking().SingleAsync();
            Assert.Equal(TicketStatus.Closed, t.Status);
            Assert.Equal<DateTimeOffset?>(now, t.ClosedAtUtc);
            Assert.NotEqual(version, t.Version);
            Assert.Equal(preserved, Preserved(t));
            var history = await db.TicketHistoryEntries.AsNoTracking().OrderBy(x => x.Id).ToListAsync();
            var e = Assert.Single(history, x => x.OperationType == "AutoCloseTicket");
            Assert.Null(e.ActorId);
            Assert.Equal(t.Id, e.TicketId);
            Assert.Equal(now, e.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, e.TimestampUtc.Offset);
            Assert.Equal("Resolved", e.PreviousValue);
            Assert.Equal("Closed", e.NewValue);
            Assert.Equal(originalHistory, JsonSerializer.Serialize(history.Where(x => x.OperationType != "AutoCloseTicket").ToList()));
        }

        public ValueTask DisposeAsync()
        {
            foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
                if (File.Exists(path + suffix)) File.Delete(path + suffix);
            return ValueTask.CompletedTask;
        }
    }
}
