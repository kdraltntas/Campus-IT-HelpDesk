using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Identity;

public sealed class LocalAccountProvisioner(
    HelpDeskDbContext database,
    IPasswordHasher<UserAccount> passwordHasher)
{
    public async Task<bool> CreateAsync(
        string userName,
        string displayName,
        string role,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrWhiteSpace(displayName) ||
            string.IsNullOrEmpty(password) ||
            !OperationalRoles.IsSupported(role))
        {
            throw new ArgumentException(
                "Invalid account provisioning input.");
        }

        var normalizedName =
            UserAccount.NormalizeUserName(userName);

        if (await database.UserAccounts.AnyAsync(
            x => x.NormalizedUserName == normalizedName,
            cancellationToken))
        {
            return false;
        }

        var account = new UserAccount
        {
            Id = Guid.NewGuid(),
            UserName = userName.Trim(),
            NormalizedUserName = normalizedName,
            DisplayName = displayName.Trim(),
            Role = role,
            IsActive = true,
            PasswordHash = string.Empty
        };

        account.PasswordHash =
            passwordHasher.HashPassword(account, password);

        database.UserAccounts.Add(account);

        await database.SaveChangesAsync(cancellationToken);

        return true;
    }
}
