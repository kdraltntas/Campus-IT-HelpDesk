namespace CampusITHelpDesk.Domain.Identity;

public static class OperationalRoles
{
    public const string Requester = "Requester";
    public const string Technician = "Technician";
    public const string Coordinator = "Coordinator";

    public static bool IsSupported(string? role)
    {
        return role is Requester or Technician or Coordinator;
    }
}
