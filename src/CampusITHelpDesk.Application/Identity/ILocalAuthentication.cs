namespace CampusITHelpDesk.Application.Identity;

public interface ILocalAuthentication
{
    Task<LocalSession?> AuthenticateAsync(
        string userName,
        string password,
        CancellationToken cancellationToken = default);

    Task<LocalSession?> ValidateSessionAsync(
        Guid accountId,
        Guid sessionId,
        CancellationToken cancellationToken = default);

    Task RevokeSessionAsync(
        Guid accountId,
        Guid sessionId,
        CancellationToken cancellationToken = default);
}
