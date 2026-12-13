using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;

namespace CampusITHelpDesk.UnitTests.Authorization;

public sealed class TicketAuthorizationTests
{
    private static readonly Guid OwnerId =
        Guid.Parse("10000000-0000-0000-0000-000000000001");

    private static readonly Guid AssigneeId =
        Guid.Parse("20000000-0000-0000-0000-000000000001");

    private static readonly Guid OtherId =
        Guid.Parse("30000000-0000-0000-0000-000000000001");

    private static readonly TicketAccessContext Ticket =
        new(OwnerId, AssigneeId);

    private static AuthorizationActor Active(
        Guid id,
        string role)
    {
        return new AuthorizationActor(
            id, role, true, true);
    }

    private static bool RequiresTicket(
        TicketOperation operation)
    {
        return operation is not (
            TicketOperation.CreateTicket or
            TicketOperation.ViewAllTickets or
            TicketOperation.ViewCoordinatorDashboard);
    }

    // DOC-004 Section 7.2; SR-02; AC-US-02A-02.
    // Columns: owner, other requester, assigned technician,
    // other technician, coordinator.

    [Theory]
    [InlineData(TicketOperation.CreateTicket,
        true, true, false, false, false)]
    [InlineData(TicketOperation.ViewTicket,
        true, false, true, false, true)]
    [InlineData(TicketOperation.ViewHistory,
        true, false, true, false, true)]
    [InlineData(TicketOperation.ViewAllTickets,
        false, false, false, false, true)]
    [InlineData(TicketOperation.ModifyCategory,
        false, false, false, false, true)]
    [InlineData(TicketOperation.ModifyPriority,
        false, false, false, false, true)]
    [InlineData(TicketOperation.EscalatePriority,
        false, false, true, false, false)]
    [InlineData(TicketOperation.AssignTechnician,
        false, false, false, false, true)]
    [InlineData(TicketOperation.ReassignTechnician,
        false, false, false, false, true)]
    [InlineData(TicketOperation.StartWork,
        false, false, true, false, false)]
    [InlineData(TicketOperation.ResolveTicket,
        false, false, true, false, false)]
    [InlineData(TicketOperation.CloseTicket,
        true, false, false, false, false)]
    [InlineData(TicketOperation.ReopenTicket,
        true, false, false, false, false)]
    [InlineData(TicketOperation.ViewCoordinatorDashboard,
        false, false, false, false, true)]
    public void Matrix_EnforcesRoleAndRelationship(
        TicketOperation operation,
        bool ownerAllowed,
        bool otherRequesterAllowed,
        bool assignedTechnicianAllowed,
        bool otherTechnicianAllowed,
        bool coordinatorAllowed)
    {
        var context = RequiresTicket(operation)
            ? Ticket
            : null;

        var cases = new[]
        {
            (Actor: Active(
                OwnerId, OperationalRoles.Requester),
                Expected: ownerAllowed),

            (Actor: Active(
                OtherId, OperationalRoles.Requester),
                Expected: otherRequesterAllowed),

            (Actor: Active(
                AssigneeId, OperationalRoles.Technician),
                Expected: assignedTechnicianAllowed),

            (Actor: Active(
                OtherId, OperationalRoles.Technician),
                Expected: otherTechnicianAllowed),

            (Actor: Active(
                OtherId, OperationalRoles.Coordinator),
                Expected: coordinatorAllowed)
        };

        foreach (var item in cases)
        {
            var actual = TicketAuthorization.IsAllowed(
                item.Actor, operation, context);

            Assert.Equal(item.Expected, actual);
        }
    }

    [Fact]
    public void InvalidActors_ShouldAlwaysBeDenied()
    {
        AuthorizationActor?[] actors =
        [
            null,
            new(Guid.Empty,
                OperationalRoles.Requester, true, true),
            new(OwnerId,
                OperationalRoles.Requester, false, true),
            new(OwnerId,
                OperationalRoles.Requester, true, false),
            new(OtherId,
                OperationalRoles.Coordinator, true, false),
            new(OwnerId, "Unsupported", true, true),
            new(OwnerId, null, true, true),
            new(OwnerId, "", true, true)
        ];

        foreach (var actor in actors)
        {
            foreach (var operation in
                Enum.GetValues<TicketOperation>())
            {
                Assert.False(
                    TicketAuthorization.IsAllowed(
                        actor,
                        operation,
                        RequiresTicket(operation)
                            ? Ticket
                            : null));
            }
        }
    }

    [Fact]
    public void MissingOrInvalidTicketContext_ShouldBeDenied()
    {
        var actor = Active(
            OtherId, OperationalRoles.Coordinator);

        TicketAccessContext?[] invalidContexts =
        [
            null,
            new(Guid.Empty, AssigneeId),
            new(OwnerId, Guid.Empty)
        ];

        foreach (var operation in
            Enum.GetValues<TicketOperation>())
        {
            if (!RequiresTicket(operation))
            {
                continue;
            }

            foreach (var context in invalidContexts)
            {
                Assert.False(
                    TicketAuthorization.IsAllowed(
                        actor, operation, context));
            }
        }
    }

    [Fact]
    public void EscalatePriority_InvalidActorOrAssignment_ShouldBeDenied()
    {
        AuthorizationActor?[] actors =
        [
            null,
            new(AssigneeId, OperationalRoles.Technician, false, true),
            new(AssigneeId, OperationalRoles.Technician, true, false),
            new(Guid.Empty, OperationalRoles.Technician, true, true),
            Active(OtherId, OperationalRoles.Technician),
            Active(AssigneeId, OperationalRoles.Requester),
            Active(AssigneeId, OperationalRoles.Coordinator)
        ];

        foreach (var actor in actors)
        {
            Assert.False(TicketAuthorization.IsAllowed(
                actor, TicketOperation.EscalatePriority, Ticket));
        }

        var assigned = Active(AssigneeId, OperationalRoles.Technician);
        Assert.False(TicketAuthorization.IsAllowed(
            assigned, TicketOperation.EscalatePriority, null));
        Assert.False(TicketAuthorization.IsAllowed(
            assigned, TicketOperation.EscalatePriority, new(OwnerId, null)));
        Assert.False(TicketAuthorization.IsAllowed(
            assigned, TicketOperation.EscalatePriority, new(Guid.Empty, AssigneeId)));
    }

    [Fact]
    public void UnsupportedOperation_ShouldBeDenied()
    {
        var actors = new[]
        {
            Active(OwnerId, OperationalRoles.Requester),
            Active(AssigneeId, OperationalRoles.Technician),
            Active(OtherId, OperationalRoles.Coordinator)
        };

        foreach (var actor in actors)
        {
            Assert.False(
                TicketAuthorization.IsAllowed(
                    actor, (TicketOperation)999, Ticket));
        }
    }
}
