namespace CampusITHelpDesk.Domain.Identity;

public sealed class UserAccount
{
    public Guid Id { get; init; }

    public required string UserName { get; init; }

    public required string NormalizedUserName { get; init; }

    public required string DisplayName { get; set; }

    public required string PasswordHash { get; set; }

    public required string Role { get; set; }

    public bool IsActive { get; set; }

    public bool CanAuthenticate =>
        IsActive && OperationalRoles.IsSupported(Role);

    public static string NormalizeUserName(string userName)
    {
        return userName.Trim().ToUpperInvariant();
    }
}
