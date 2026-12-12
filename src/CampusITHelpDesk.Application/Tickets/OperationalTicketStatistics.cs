using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record OperationalTicketStatistics(
    IReadOnlyDictionary<TicketStatus, int> StatusCounts,
    IReadOnlyDictionary<TicketPriority, int> PriorityCounts,
    IReadOnlyList<TicketListItem> OverdueTickets)
{
    public int OverdueCount => OverdueTickets.Count;

    public static OperationalTicketStatistics Calculate(
        IReadOnlyList<TicketListItem> tickets)
    {
        // RED scaffold: aggregation behavior is not implemented.
        return new OperationalTicketStatistics(
            Enum.GetValues<TicketStatus>()
                .ToDictionary(status => status, _ => 0),
            Enum.GetValues<TicketPriority>()
                .ToDictionary(priority => priority, _ => 0),
            []);
    }
}
