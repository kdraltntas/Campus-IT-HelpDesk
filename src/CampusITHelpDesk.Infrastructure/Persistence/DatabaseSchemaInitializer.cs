using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public static class DatabaseSchemaInitializer
{
    public const string InitialMigration =
        "20261209163200_InitialIdentitySchema";

    private const string InitialProductVersion = "10.0.15";

    public static async Task InitializeAsync(
        HelpDeskDbContext database,
        bool allowLegacyAdoption = false)
    {
        ArgumentNullException.ThrowIfNull(database);

        await database.Database.OpenConnectionAsync();

        try
        {
            var connection = (SqliteConnection)
                database.Database.GetDbConnection();

            await PrepareLegacyDatabaseAsync(
                connection,
                allowLegacyAdoption);

            // EF Core manages migration transactions and locking.
            await database.Database.MigrateAsync();
        }
        finally
        {
            await database.Database.CloseConnectionAsync();
        }
    }

    private static async Task PrepareLegacyDatabaseAsync(
        SqliteConnection connection,
        bool allowLegacyAdoption)
    {
        // Serialize schema inspection and baseline adoption.
        using var transaction =
            connection.BeginTransaction(deferred: false);

        var actual = await ReadSchemaAsync(
            connection, transaction);

        var hasHistory = actual.Any(x =>
            x.Type == "table" &&
            x.Name == "__EFMigrationsHistory");

        if (actual.Count == 0 || hasHistory)
        {
            transaction.Commit();
            return;
        }

        if (!allowLegacyAdoption)
        {
            throw new InvalidOperationException(
                "An unversioned database was detected. Back up the " +
                "database before explicitly enabling legacy schema adoption.");
        }

        var expected = await ReadInitialSchemaAsync();

        if (!actual.SequenceEqual(expected))
        {
            throw new InvalidOperationException(
                "Legacy database schema does not match the supported " +
                "initial identity schema. No baseline was recorded.");
        }

        using (var integrityCommand = connection.CreateCommand())
        {
            integrityCommand.Transaction = transaction;
            integrityCommand.CommandText = "PRAGMA foreign_key_check;";

            await using var reader =
                await integrityCommand.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                throw new InvalidOperationException(
                    "Legacy database contains foreign key violations.");
            }
        }

        using (var command = connection.CreateCommand())
        {
            command.Transaction = transaction;

            command.CommandText = """
                CREATE TABLE "__EFMigrationsHistory" (
                    "MigrationId" TEXT NOT NULL
                        CONSTRAINT "PK___EFMigrationsHistory" PRIMARY KEY,
                    "ProductVersion" TEXT NOT NULL
                );

                INSERT INTO "__EFMigrationsHistory"
                    ("MigrationId", "ProductVersion")
                VALUES ($migration, $version);
                """;

            command.Parameters.AddWithValue(
                "$migration", InitialMigration);

            command.Parameters.AddWithValue(
                "$version", InitialProductVersion);

            await command.ExecuteNonQueryAsync();
        }

        transaction.Commit();
    }

    private static async Task<List<SchemaObject>>
        ReadInitialSchemaAsync()
    {
        await using var connection =
            new SqliteConnection("Data Source=:memory:");

        await connection.OpenAsync();

        var options =
            new DbContextOptionsBuilder<HelpDeskDbContext>()
                .UseSqlite(connection)
                .Options;

        await using var reference =
            new HelpDeskDbContext(options);

        // Use the frozen initial migration, not the evolving model.
        var migrator = reference.GetService<IMigrator>();

        await migrator.MigrateAsync(InitialMigration);

        var schema = await ReadSchemaAsync(connection);

        return schema
            .Where(x =>
                x.Name != "__EFMigrationsHistory" &&
                x.Name != "__EFMigrationsLock" &&
                x.TableName != "__EFMigrationsHistory" &&
                x.TableName != "__EFMigrationsLock")
            .ToList();
    }

    private static async Task<List<SchemaObject>> ReadSchemaAsync(
        SqliteConnection connection,
        SqliteTransaction? transaction = null)
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = """
            SELECT type, name, tbl_name, sql
            FROM sqlite_master
            WHERE substr(name, 1, 7) <> 'sqlite_'
            ORDER BY type, name;
            """;

        var result = new List<SchemaObject>();

        await using var reader =
            await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            var sql = reader.IsDBNull(3)
                ? null
                : reader.GetString(3)
                    .Replace("\r\n", "\n")
                    .Trim();

            result.Add(new SchemaObject(
                reader.GetString(0),
                reader.GetString(1),
                reader.GetString(2),
                sql));
        }

        return result;
    }

    private sealed record SchemaObject(
        string Type,
        string Name,
        string TableName,
        string? Sql);
}
