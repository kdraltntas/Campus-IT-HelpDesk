using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;
using Microsoft.EntityFrameworkCore;

namespace CampusITHelpDesk.Infrastructure.Persistence;

public sealed class DashboardTechnicianReadStore(
    HelpDeskDbContext database) : IDashboardTechnicianReadStore
{
    public async Task<IReadOnlyList<DashboardTechnician>> ListAsync(
        AuthorizationActor? actor,
        CancellationToken cancellationToken = default)
    {
        if (!TicketAuthorization.IsAllowed(
                actor,
                TicketOperation.ViewCoordinatorDashboard))
        {
            return [];
        }

        return await database.UserAccounts
            .AsNoTracking()
            .Where(account =>
                account.Role == OperationalRoles.Technician)
            .Select(account => new DashboardTechnician(
                account.Id,
                account.DisplayName,
                account.IsActive))
            .ToListAsync(cancellationToken);
    }
}
