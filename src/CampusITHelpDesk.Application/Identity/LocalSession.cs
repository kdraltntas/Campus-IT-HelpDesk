namespace CampusITHelpDesk.Application.Identity;

public sealed record LocalSession(
    Guid AccountId,
    Guid SessionId,
    string DisplayName,
    string Role,
    DateTimeOffset ExpiresAtUtc);
