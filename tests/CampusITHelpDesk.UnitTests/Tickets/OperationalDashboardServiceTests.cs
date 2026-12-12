using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Identity;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class OperationalDashboardServiceTests
{
    [Theory]
    [InlineData(OperationalRoles.Requester, true, true, false)]
    [InlineData(OperationalRoles.Technician, true, true, false)]
    [InlineData(OperationalRoles.Coordinator, false, true, false)]
    [InlineData(OperationalRoles.Coordinator, true, false, false)]
    [InlineData(OperationalRoles.Coordinator, true, true, true)]
    [InlineData("UnsupportedRole", true, true, false)]
    public async Task GetAsync_UnauthorizedActor_DoesNotReadTickets(
        string role,
        bool authenticated,
        bool active,
        bool emptyId)
    {
        var store = new CountingReadStore();
        var service = CreateService(store);

        var actor = new AuthorizationActor(
            emptyId ? Guid.Empty : Guid.NewGuid(),
            role,
            authenticated,
            active);

        Assert.Null(await service.GetAsync(actor));
        Assert.Equal(0, store.ListCalls);
        Assert.Equal(0, store.RosterCalls);
    }

    [Fact]
    public async Task GetAsync_MissingActor_DoesNotReadTickets()
    {
        var store = new CountingReadStore();
        var service = CreateService(store);

        Assert.Null(await service.GetAsync(null));
        Assert.Equal(0, store.ListCalls);
        Assert.Equal(0, store.RosterCalls);
    }

    [Fact]
    public async Task GetAsync_ActiveCoordinator_ReadsOneSnapshot()
    {
        var store = new CountingReadStore();
        var service = CreateService(store);

        var actor = new AuthorizationActor(
            Guid.NewGuid(),
            OperationalRoles.Coordinator,
            true,
            true);

        var result = await service.GetAsync(actor);

        Assert.NotNull(result);
        Assert.Equal(1, store.ListCalls);
        Assert.Equal(1, store.RosterCalls);
        Assert.Empty(result.UrgentTickets);

        var workload = Assert.Single(result.TechnicianWorkloads);
        Assert.Equal(0, workload.ActiveTicketCount);
        Assert.True(workload.IsActive);
        Assert.Equal(5, result.StatusCounts.Count);
        Assert.Equal(4, result.PriorityCounts.Count);
        Assert.Equal(0, result.OverdueCount);
        Assert.All(result.StatusCounts.Values, count => Assert.Equal(0, count));
        Assert.All(result.PriorityCounts.Values, count => Assert.Equal(0, count));
    }

    private static OperationalDashboardService CreateService(
        CountingReadStore store) =>
        new(new TicketTrackingService(store, TimeProvider.System), store);

    private sealed class CountingReadStore :
        ITicketReadStore, IDashboardTechnicianReadStore
    {
        public int ListCalls { get; private set; }

        public int RosterCalls { get; private set; }

        Task<IReadOnlyList<DashboardTechnician>>
            IDashboardTechnicianReadStore.ListAsync(
                AuthorizationActor? actor,
                CancellationToken cancellationToken)
        {
            RosterCalls++;

            return Task.FromResult<IReadOnlyList<DashboardTechnician>>(
                [new(Guid.NewGuid(), "Available technician", true)]);
        }

        public Task<IReadOnlyList<TicketListItem>> ListAsync(
            AuthorizationActor actor,
            CancellationToken cancellationToken = default)
        {
            ListCalls++;

            return Task.FromResult<IReadOnlyList<TicketListItem>>([]);
        }

        public Task<TicketDetails?> GetAsync(
            AuthorizationActor actor,
            Guid ticketId,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();
    }
}
