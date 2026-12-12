using CampusITHelpDesk.Domain.Tickets;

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
        return tickets
            .Where(ticket =>
                (ticket.Status is
                    TicketStatus.Open or
                    TicketStatus.Assigned or
                    TicketStatus.InProgress) &&
                (ticket.Priority is
                    TicketPriority.High or
                    TicketPriority.Critical))
            .OrderByDescending(ticket => ticket.Priority)
            .ThenBy(ticket => ticket.CreatedAtUtc)
            .ThenBy(ticket => ticket.Id)
            .ToArray();
    }

    public static IReadOnlyList<TechnicianWorkload> CalculateWorkloads(
        IReadOnlyList<TicketListItem> tickets,
        IReadOnlyList<DashboardTechnician> technicians)
    {
        var counts = new Dictionary<Guid, int>();

        foreach (var ticket in tickets)
        {
            if ((ticket.Status is
                    TicketStatus.Assigned or
                    TicketStatus.InProgress) &&
                ticket.TechnicianId is Guid technicianId)
            {
                counts[technicianId] =
                    counts.GetValueOrDefault(technicianId) + 1;
            }
        }

        return technicians
            .Select(technician => new TechnicianWorkload(
                technician.Id,
                technician.DisplayName,
                technician.IsActive,
                counts.GetValueOrDefault(technician.Id)))
            .OrderBy(
                workload => workload.DisplayName,
                StringComparer.OrdinalIgnoreCase)
            .ThenBy(workload => workload.TechnicianId)
            .ToArray();
    }
}
