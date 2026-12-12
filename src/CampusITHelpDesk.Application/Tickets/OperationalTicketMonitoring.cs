namespace CampusITHelpDesk.Application.Tickets;

public sealed record DashboardTechnician(
    Guid Id,
    string DisplayName,
    bool IsActive);

public sealed record TechnicianWorkload(
    Guid TechnicianId,
    string DisplayName,
    bool IsActive,
    int ActiveTicketCount);

public static class OperationalTicketMonitoring
{
    public static IReadOnlyList<TicketListItem> SelectUrgentTickets(
        IReadOnlyList<TicketListItem> tickets)
    {
        // RED scaffold: priority filtering and ordering are not implemented.
        return [];
    }

    public static IReadOnlyList<TechnicianWorkload> CalculateWorkloads(
        IReadOnlyList<TicketListItem> tickets,
        IReadOnlyList<DashboardTechnician> technicians)
    {
        // RED scaffold: technician workload aggregation is not implemented.
        return [];
    }
}
