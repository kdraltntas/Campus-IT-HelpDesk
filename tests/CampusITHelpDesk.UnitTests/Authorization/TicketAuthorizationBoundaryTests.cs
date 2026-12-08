using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;

namespace CampusITHelpDesk.UnitTests.Authorization;

public sealed class TicketAuthorizationBoundaryTests
{
    private static readonly Guid OwnerId = Guid.NewGuid();
    private static readonly Guid AssigneeId = Guid.NewGuid();
    private static readonly Guid OtherId = Guid.NewGuid();

    [Theory]
    [InlineData(OperationalRoles.Requester, true, true, false)]
    [InlineData(OperationalRoles.Requester, false, false, false)]
    [InlineData(OperationalRoles.Technician, false, false, false)]
    [InlineData(OperationalRoles.Coordinator, false, true, true)]
    public void UnassignedTicket_EnforcesAccessRules(
        string role,
        bool isOwner,
        bool canView,
        bool canAssign)
    {
        var actor = new AuthorizationActor(
            isOwner ? OwnerId : OtherId,
            role,
            true,
            true);

        var ticket = new TicketAccessContext(
            OwnerId, null);

        Assert.Equal(canView,
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.ViewTicket, ticket));

        Assert.Equal(canView,
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.ViewHistory, ticket));

        Assert.Equal(canAssign,
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.AssignTechnician, ticket));

        Assert.False(
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.StartWork, ticket));

        Assert.False(
            TicketAuthorization.IsAllowed(
                actor, TicketOperation.ResolveTicket, ticket));
    }

    [Theory]
    [InlineData(OperationalRoles.Requester)]
    [InlineData(OperationalRoles.Technician)]
    public void MatchingIdentifierWithWrongRole_ShouldNotGrantAccess(
        string role)
    {
        var accountId = role == OperationalRoles.Requester
            ? AssigneeId
            : OwnerId;

        var actor = new AuthorizationActor(
            accountId, role, true, true);

        var ticket = new TicketAccessContext(
            OwnerId, AssigneeId);

        foreach (var operation in new[]
        {
            TicketOperation.ViewTicket,
            TicketOperation.ViewHistory,
            TicketOperation.StartWork,
            TicketOperation.ResolveTicket,
            TicketOperation.CloseTicket,
            TicketOperation.ReopenTicket
        })
        {
            Assert.False(
                TicketAuthorization.IsAllowed(
                    actor, operation, ticket));
        }
    }
}
