using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Web.Identity;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();

        var database = scope.ServiceProvider
            .GetRequiredService<HelpDeskDbContext>();

        var configuration = scope.ServiceProvider
            .GetRequiredService<IConfiguration>();

        await DatabaseSchemaInitializer.InitializeAsync(
            database,
            configuration.GetValue<bool>(
                "Database:AdoptLegacyIdentitySchema"));

        var configuredNames =
            new HashSet<string>(StringComparer.Ordinal);

        foreach (var entry in configuration
            .GetSection("Authentication:BootstrapAccounts")
            .GetChildren())
        {
            var userName = entry["UserName"]?.Trim();
            var role = entry["Role"];
            var passwordHash = entry["PasswordHash"];

            if (string.IsNullOrWhiteSpace(userName) ||
                !OperationalRoles.IsSupported(role) ||
                string.IsNullOrWhiteSpace(passwordHash) ||
                !bool.TryParse(entry["IsActive"], out var isActive) ||
                !HasSupportedHashFormat(passwordHash))
            {
                throw new InvalidOperationException(
                    "Invalid bootstrap account configuration.");
            }

            var normalizedUserName =
                UserAccount.NormalizeUserName(userName);

            if (!configuredNames.Add(normalizedUserName))
            {
                throw new InvalidOperationException(
                    "Duplicate bootstrap account configuration.");
            }

            var alreadyExists = await database.UserAccounts
                .AnyAsync(x =>
                    x.NormalizedUserName == normalizedUserName);

            if (alreadyExists)
            {
                // Never overwrite existing account state or credentials.
                continue;
            }

            var displayName = entry["DisplayName"]?.Trim();

            database.UserAccounts.Add(new UserAccount
            {
                Id = Guid.NewGuid(),
                UserName = userName,
                NormalizedUserName = normalizedUserName,
                DisplayName = string.IsNullOrWhiteSpace(displayName)
                    ? userName
                    : displayName,
                PasswordHash = passwordHash,
                Role = role!,
                IsActive = isActive
            });
        }

        await database.SaveChangesAsync();
    }

    private static bool HasSupportedHashFormat(string value)
    {
        try
        {
            var bytes = Convert.FromBase64String(value);

            // Validate the expected Identity password hash envelope.
            // Password verification remains delegated to PasswordHasher.
            return (bytes.Length == 49 && bytes[0] == 0x00) ||
                   (bytes.Length >= 45 && bytes[0] == 0x01);
        }
        catch (FormatException)
        {
            return false;
        }
    }
}
