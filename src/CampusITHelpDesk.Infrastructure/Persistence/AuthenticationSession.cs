using CampusITHelpDesk.Domain.Identity;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class AuthenticationSession
{
    public Guid Id { get; init; }

    public Guid AccountId { get; init; }

    public required UserAccount Account { get; init; }

    public DateTimeOffset ExpiresAtUtc { get; init; }
}
