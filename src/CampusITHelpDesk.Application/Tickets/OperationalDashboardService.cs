using CampusITHelpDesk.Application.Authorization;

namespace CampusITHelpDesk.Application.Tickets;

public sealed class OperationalDashboardService(
    TicketTrackingService trackingService,
    IDashboardTechnicianReadStore technicianReadStore)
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

        // All ticket-derived values use one authorized ticket snapshot
        // and the existing response evaluation time.
        var tickets = await trackingService.ListAsync(
            actor, cancellationToken);

        var technicians = await technicianReadStore.ListAsync(
            actor, cancellationToken);

        return OperationalTicketStatistics.Calculate(tickets) with
        {
            UrgentTickets =
                OperationalTicketMonitoring.SelectUrgentTickets(tickets),

            TechnicianWorkloads =
                OperationalTicketMonitoring.CalculateWorkloads(
                    tickets, technicians)
        };
    }
}
