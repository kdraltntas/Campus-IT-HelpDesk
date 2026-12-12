using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record OperationalTicketStatistics(
    IReadOnlyDictionary<TicketStatus, int> StatusCounts,
    IReadOnlyDictionary<TicketPriority, int> PriorityCounts,
    IReadOnlyList<TicketListItem> OverdueTickets)
{
    public int OverdueCount => OverdueTickets.Count;

    public IReadOnlyList<TicketListItem> UrgentTickets { get; init; } = [];

    public IReadOnlyList<TechnicianWorkload> TechnicianWorkloads
        { get; init; } = [];

    public static OperationalTicketStatistics Calculate(
        IReadOnlyList<TicketListItem> tickets)
    {
        var statusCounts = Enum.GetValues<TicketStatus>()
            .ToDictionary(status => status, _ => 0);

        var priorityCounts = Enum.GetValues<TicketPriority>()
            .ToDictionary(priority => priority, _ => 0);

        var overdueTickets = new List<TicketListItem>();

        foreach (var ticket in tickets)
        {
            statusCounts[ticket.Status]++;
            priorityCounts[ticket.Priority]++;

            if (ticket.ResponseOutcome == TicketResponseOutcome.Overdue)
            {
                overdueTickets.Add(ticket);
            }
        }

        return new OperationalTicketStatistics(
            statusCounts,
            priorityCounts,
            overdueTickets.ToArray());
    }
}
