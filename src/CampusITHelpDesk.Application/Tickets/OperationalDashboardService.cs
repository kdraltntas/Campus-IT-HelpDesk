using CampusITHelpDesk.Application.Authorization;

namespace CampusITHelpDesk.Application.Tickets;

public sealed class OperationalDashboardService(
    TicketTrackingService trackingService)
{
    public async Task<OperationalTicketStatistics?> GetAsync(
        AuthorizationActor? actor,
        CancellationToken cancellationToken = default)
    {
        if (!TicketAuthorization.IsAllowed(
                actor,
                TicketOperation.ViewCoordinatorDashboard))
        {
            return null;
        }

        // Counts and overdue tickets originate from the same
        // authorized snapshot and response evaluation time.
        var tickets = await trackingService.ListAsync(
            actor, cancellationToken);

        return OperationalTicketStatistics.Calculate(tickets);
    }
}
