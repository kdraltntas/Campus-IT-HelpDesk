using CampusITHelpDesk.Application.Authorization;

namespace CampusITHelpDesk.Application.Tickets;

public interface IDashboardTechnicianReadStore
{
    Task<IReadOnlyList<DashboardTechnician>> ListAsync(
        AuthorizationActor? actor,
        CancellationToken cancellationToken = default);
}
