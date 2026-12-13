using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CampusITHelpDesk.IntegrationTests.Persistence;

public sealed class TicketCreationPersistenceTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-ticket-{Guid.NewGuid():N}.db");

    private readonly Guid _requesterId = Guid.NewGuid();

    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task SaveCreatedAsync_ShouldPersistTicketAndHistory()
    {
        Guid ticketId;

        await using (var database = CreateContext())
        {
            await DatabaseSchemaInitializer.InitializeAsync(database);
            await SeedRequesterAsync(database);

            var ticket = CreateTicket();
            ticketId = ticket.Id;

            var store = new TicketCreationStore(database);

            await store.SaveCreatedAsync(ticket);
        }

        await using var verification = CreateContext();

        var saved = await verification.Tickets
            .AsNoTracking()
            .SingleAsync();

        var history = await verification.TicketHistoryEntries
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(ticketId, saved.Id);
        Assert.Equal(_requesterId, saved.RequesterId);
        Assert.Equal("Network issue", saved.Title);
        Assert.Equal(TicketStatus.Open, saved.Status);
        Assert.Equal(TicketPriority.Medium, saved.Priority);
        Assert.Null(saved.TechnicianId);
        Assert.Equal(CreatedAt, saved.CreatedAtUtc);
        Assert.Equal(CreatedAt.AddHours(12), saved.ResponseDeadlineUtc);
        Assert.NotEqual(Guid.Empty, saved.Version);

        Assert.Equal(saved.Id, history.TicketId);
        Assert.Equal(_requesterId, history.ActorId);
        Assert.Equal("CreateTicket", history.OperationType);
        Assert.Equal(CreatedAt, history.TimestampUtc);
        Assert.Null(history.PreviousValue);
        Assert.Equal("Open", history.NewValue);
    }

    [Fact]
    public async Task SaveCreatedAsync_WhenHistoryInsertFails_ShouldRollBack()
    {
        await using (var database = CreateContext())
        {
            await DatabaseSchemaInitializer.InitializeAsync(database);
            await SeedRequesterAsync(database);

            // Force a real database failure during history insertion.
            await database.Database.ExecuteSqlRawAsync("""
                CREATE TRIGGER RejectTicketHistory
                BEFORE INSERT ON TicketHistoryEntries
                BEGIN
                    SELECT RAISE(ABORT, 'Synthetic history failure');
                END;
                """);

            var store = new TicketCreationStore(database);

            var exception = await Assert.ThrowsAsync<DbUpdateException>(
                () => store.SaveCreatedAsync(CreateTicket()));

            Assert.Contains(
                "Synthetic history failure",
                exception.InnerException?.Message ?? string.Empty);
        }

        await using var verification = CreateContext();

        Assert.Empty(await verification.Tickets.ToListAsync());

        Assert.Empty(
            await verification.TicketHistoryEntries.ToListAsync());

        Assert.Equal(
            _requesterId,
            (await verification.UserAccounts.SingleAsync()).Id);
    }

    [Fact]
    public async Task IdentitySchema_ShouldUpgradeWithoutLosingIdentity()
    {
        var sessionId = Guid.NewGuid();

        await using (var database = CreateContext())
        {
            var migrator = database.GetService<IMigrator>();

            await migrator.MigrateAsync(
                DatabaseSchemaInitializer.InitialMigration);

            await SeedRequesterAsync(database);

            var account = await database.UserAccounts.SingleAsync();

            database.AuthenticationSessions.Add(
                new AuthenticationSession
                {
                    Id = sessionId,
                    AccountId = account.Id,
                    Account = account,
                    ExpiresAtUtc = CreatedAt.AddHours(8)
                });

            await database.SaveChangesAsync();
        }

        await using var upgraded = CreateContext();

        await DatabaseSchemaInitializer.InitializeAsync(upgraded);

        Assert.Empty(
            await upgraded.Database.GetPendingMigrationsAsync());

        Assert.Equal(
            _requesterId,
            (await upgraded.UserAccounts.SingleAsync()).Id);

        Assert.Equal(
            sessionId,
            (await upgraded.AuthenticationSessions.SingleAsync()).Id);

        Assert.Empty(await upgraded.Tickets.ToListAsync());

        Assert.Empty(
            await upgraded.TicketHistoryEntries.ToListAsync());
    }

    private HelpDeskDbContext CreateContext()
    {
        var connection = new SqliteConnectionStringBuilder
        {
            DataSource = _databasePath,
            Pooling = false,
            ForeignKeys = true
        };

        var options =
            new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseSqlite(connection.ToString())
                .Options;

        return new HelpDeskDbContext(options);
    }

    private Ticket CreateTicket() =>
        Ticket.Create(
            new TicketCreationInput(
                "Network issue",
                "Unable to connect to the campus network.",
                "Engineering Building",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.Individual),
            _requesterId,
            CreatedAt);

    private async Task SeedRequesterAsync(
        HelpDeskDbContext database)
    {
        database.UserAccounts.Add(
            new UserAccount
            {
                Id = _requesterId,
                UserName = "ticket-test-user",
                NormalizedUserName = "TICKET-TEST-USER",
                DisplayName = "Ticket Test User",
                PasswordHash = "synthetic-test-hash",
                Role = OperationalRoles.Requester,
                IsActive = true
            });

        await database.SaveChangesAsync();
    }

    public void Dispose()
    {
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
