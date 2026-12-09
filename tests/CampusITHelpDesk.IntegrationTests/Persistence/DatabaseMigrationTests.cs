using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.IntegrationTests.Persistence;

public sealed class DatabaseMigrationTests : IDisposable
{
    private readonly string _databasePath = Path.Combine(
        Path.GetTempPath(),
        $"cihd-migration-{Guid.NewGuid():N}.db");

    private readonly Guid _accountId = Guid.NewGuid();
    private readonly Guid _sessionId = Guid.NewGuid();

    private static readonly DateTimeOffset Expiration =
        new(2026, 12, 31, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public async Task FreshDatabase_ShouldApplyMigrationsAndRestart()
    {
        await using (var database = CreateContext())
        {
            await DatabaseSchemaInitializer.InitializeAsync(database);

            await AssertMigrationsAsync(database);

            await SeedIdentityAsync(database);
        }

        await using (var restarted = CreateContext())
        {
            await DatabaseSchemaInitializer.InitializeAsync(restarted);

            await AssertMigrationsAsync(restarted);
            await AssertIdentityPreservedAsync(restarted);
        }
    }

    [Fact]
    public async Task LegacyDatabase_WithoutConsent_ShouldRemainUnchanged()
    {
        await using var database = CreateContext();

        await CreateLegacySchemaAsync(database);
        await SeedIdentityAsync(database);

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseSchemaInitializer.InitializeAsync(database));

        Assert.Contains("unversioned database", error.Message);

        Assert.Empty(
            await database.Database.GetAppliedMigrationsAsync());

        database.ChangeTracker.Clear();

        await AssertIdentityPreservedAsync(database);
    }

    [Fact]
    public async Task LegacyDatabase_WithMatchingSchema_ShouldPreserveIdentity()
    {
        await using (var database = CreateContext())
        {
            await CreateLegacySchemaAsync(database);
            await SeedIdentityAsync(database);

            Assert.Empty(
                await database.Database.GetAppliedMigrationsAsync());

            await DatabaseSchemaInitializer.InitializeAsync(
                database,
                allowLegacyAdoption: true);
        }

        await using (var restarted = CreateContext())
        {
            // Consent is no longer required after versioned adoption.
            await DatabaseSchemaInitializer.InitializeAsync(restarted);

            await AssertMigrationsAsync(restarted);
            await AssertIdentityPreservedAsync(restarted);
        }
    }

    [Fact]
    public async Task UnexpectedLegacySchema_ShouldRejectWithoutDataLoss()
    {
        await using var database = CreateContext();

        await CreateLegacySchemaAsync(database);
        await SeedIdentityAsync(database);

        await database.Database.ExecuteSqlRawAsync(
            "CREATE TABLE UnexpectedData (Id INTEGER PRIMARY KEY);");

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => DatabaseSchemaInitializer.InitializeAsync(
                database,
                allowLegacyAdoption: true));

        Assert.Contains("does not match", error.Message);

        Assert.Empty(
            await database.Database.GetAppliedMigrationsAsync());

        database.ChangeTracker.Clear();

        await AssertIdentityPreservedAsync(database);

        await database.Database.OpenConnectionAsync();

        try
        {
            using var command =
                database.Database.GetDbConnection().CreateCommand();

            command.CommandText = """
                SELECT COUNT(*)
                FROM sqlite_master
                WHERE type = 'table' AND name = 'UnexpectedData';
                """;

            Assert.Equal(
                1L,
                Convert.ToInt64(await command.ExecuteScalarAsync()));
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }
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

    private static async Task CreateLegacySchemaAsync(
        HelpDeskDbContext database)
    {
        // Frozen pre-versioning identity schema.
        // Do not use the evolving model to create this fixture.
        await database.Database.ExecuteSqlRawAsync("""
            CREATE TABLE "UserAccounts" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_UserAccounts" PRIMARY KEY,
                "UserName" TEXT NOT NULL,
                "NormalizedUserName" TEXT NOT NULL,
                "DisplayName" TEXT NOT NULL,
                "PasswordHash" TEXT NOT NULL,
                "Role" TEXT NOT NULL,
                "IsActive" INTEGER NOT NULL
            );

            CREATE TABLE "AuthenticationSessions" (
                "Id" TEXT NOT NULL CONSTRAINT "PK_AuthenticationSessions" PRIMARY KEY,
                "AccountId" TEXT NOT NULL,
                "ExpiresAtUtc" TEXT NOT NULL,
                CONSTRAINT "FK_AuthenticationSessions_UserAccounts_AccountId" FOREIGN KEY ("AccountId") REFERENCES "UserAccounts" ("Id") ON DELETE CASCADE
            );

            CREATE INDEX "IX_AuthenticationSessions_AccountId" ON "AuthenticationSessions" ("AccountId");
            CREATE UNIQUE INDEX "IX_UserAccounts_NormalizedUserName" ON "UserAccounts" ("NormalizedUserName");
            """);
    }

    private async Task SeedIdentityAsync(
        HelpDeskDbContext database)
    {
        var account = new UserAccount
        {
            Id = _accountId,
            UserName = "migration-test-user",
            NormalizedUserName = "MIGRATION-TEST-USER",
            DisplayName = "Migration Test User",
            PasswordHash = "synthetic-test-hash",
            Role = OperationalRoles.Requester,
            IsActive = true
        };

        database.UserAccounts.Add(account);

        database.AuthenticationSessions.Add(
            new AuthenticationSession
            {
                Id = _sessionId,
                AccountId = account.Id,
                Account = account,
                ExpiresAtUtc = Expiration
            });

        await database.SaveChangesAsync();
    }

    private async Task AssertIdentityPreservedAsync(
        HelpDeskDbContext database)
    {
        var account = await database.UserAccounts
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(_accountId, account.Id);
        Assert.Equal("migration-test-user", account.UserName);
        Assert.Equal("MIGRATION-TEST-USER", account.NormalizedUserName);
        Assert.Equal("Migration Test User", account.DisplayName);
        Assert.Equal("synthetic-test-hash", account.PasswordHash);
        Assert.Equal(OperationalRoles.Requester, account.Role);
        Assert.True(account.IsActive);

        var session = await database.AuthenticationSessions
            .AsNoTracking()
            .SingleAsync();

        Assert.Equal(_sessionId, session.Id);
        Assert.Equal(_accountId, session.AccountId);
        Assert.Equal(Expiration, session.ExpiresAtUtc);
    }

    private static async Task AssertMigrationsAsync(
        HelpDeskDbContext database)
    {
        Assert.Contains(
            DatabaseSchemaInitializer.InitialMigration,
            await database.Database.GetAppliedMigrationsAsync());

        Assert.Empty(
            await database.Database.GetPendingMigrationsAsync());
    }

    public void Dispose()
    {
        // Only the synthetic database owned by this test is removed.
        foreach (var suffix in new[] { "", "-wal", "-shm", "-journal" })
        {
            var path = _databasePath + suffix;

            if (File.Exists(path))
            {
                File.Delete(path);
            }
        }
    }
}
