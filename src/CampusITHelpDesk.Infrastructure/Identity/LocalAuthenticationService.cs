using CampusITHelpDesk.Application.Identity;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Identity;

public sealed class LocalAuthenticationService(
    HelpDeskDbContext database,
    IPasswordHasher<UserAccount> passwordHasher,
    TimeProvider timeProvider) : ILocalAuthentication
{
    public static readonly TimeSpan SessionLifetime =
        TimeSpan.FromHours(8);

    public async Task<LocalSession?> AuthenticateAsync(
        string userName,
        string password,
        CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(userName) ||
            string.IsNullOrEmpty(password))
        {
            return null;
        }

        var normalizedUserName =
            UserAccount.NormalizeUserName(userName);

        var account = await database.UserAccounts
            .SingleOrDefaultAsync(
                x => x.NormalizedUserName == normalizedUserName,
                cancellationToken);

        if (account is null || !account.CanAuthenticate)
        {
            return null;
        }

        PasswordVerificationResult verification;

        try
        {
            verification = passwordHasher.VerifyHashedPassword(
                account,
                account.PasswordHash,
                password);
        }
        catch (FormatException)
        {
            return null;
        }

        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (verification ==
            PasswordVerificationResult.SuccessRehashNeeded)
        {
            account.PasswordHash =
                passwordHasher.HashPassword(account, password);
        }

        var session = new AuthenticationSession
        {
            Id = Guid.NewGuid(),
            AccountId = account.Id,
            Account = account,
            ExpiresAtUtc =
                timeProvider.GetUtcNow().Add(SessionLifetime)
        };

        database.AuthenticationSessions.Add(session);

        await database.SaveChangesAsync(cancellationToken);

        return ToLocalSession(session);
    }

    public async Task<LocalSession?> ValidateSessionAsync(
        Guid accountId,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        var session = await database.AuthenticationSessions
            .AsNoTracking()
            .Include(x => x.Account)
            .SingleOrDefaultAsync(
                x => x.Id == sessionId &&
                     x.AccountId == accountId,
                cancellationToken);

        if (session is null ||
            !session.Account.CanAuthenticate ||
            session.ExpiresAtUtc <= timeProvider.GetUtcNow())
        {
            return null;
        }

        return ToLocalSession(session);
    }

    public async Task RevokeSessionAsync(
        Guid accountId,
        Guid sessionId,
        CancellationToken cancellationToken = default)
    {
        await database.AuthenticationSessions
            .Where(x => x.Id == sessionId &&
                        x.AccountId == accountId)
            .ExecuteDeleteAsync(cancellationToken);
    }

    private static LocalSession ToLocalSession(
        AuthenticationSession session)
    {
        return new LocalSession(
            session.AccountId,
            session.Id,
            session.Account.DisplayName,
            session.Account.Role,
            session.ExpiresAtUtc);
    }
}
