using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class OperationalTicketMonitoringTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);

    private static readonly Guid TechnicianA =
        Guid.Parse("00000000-0000-0000-0000-000000000101");

    private static readonly Guid TechnicianB =
        Guid.Parse("00000000-0000-0000-0000-000000000102");

    private static readonly Guid TechnicianC =
        Guid.Parse("00000000-0000-0000-0000-000000000103");

    private static readonly Guid Requester =
        Guid.Parse("00000000-0000-0000-0000-000000000201");

    [Fact]
    public void SelectUrgentTickets_FiltersStatusAndPriority()
    {
        var tickets = (
            from status in Enum.GetValues<TicketStatus>()
            from priority in Enum.GetValues<TicketPriority>()
            select Create(status, priority)
        ).ToArray();

        var expected = tickets
            .Where(ticket =>
                (ticket.Status is
                    TicketStatus.Open or
                    TicketStatus.Assigned or
                    TicketStatus.InProgress) &&
                (ticket.Priority is
                    TicketPriority.High or
                    TicketPriority.Critical))
            .Select(ticket => ticket.Id)
            .OrderBy(id => id)
            .ToArray();

        var actual =
            OperationalTicketMonitoring.SelectUrgentTickets(tickets);

        Assert.Equal(6, actual.Count);

        Assert.Equal(
            expected,
            actual.Select(ticket => ticket.Id).OrderBy(id => id));
    }

    [Fact]
    public void SelectUrgentTickets_OrdersByPriorityCreationAndIdentifier()
    {
        var earlier = Now.AddHours(-5);
        var later = Now.AddHours(-2);

        var criticalFirst = Create(
            TicketStatus.Open,
            TicketPriority.Critical,
            createdAt: earlier,
            id: Guid.Parse("00000000-0000-0000-0000-000000000001"));

        var criticalSecond = Create(
            TicketStatus.Assigned,
            TicketPriority.Critical,
            createdAt: earlier.ToOffset(TimeSpan.FromHours(3)),
            id: Guid.Parse("00000000-0000-0000-0000-000000000002"));

        var criticalThird = Create(
            TicketStatus.InProgress,
            TicketPriority.Critical,
            createdAt: later);

        var highFirst = Create(
            TicketStatus.Open,
            TicketPriority.High,
            createdAt: Now.AddHours(-10));

        var highSecond = Create(
            TicketStatus.Assigned,
            TicketPriority.High,
            createdAt: Now.AddHours(-1));

        TicketListItem[] tickets =
        [
            highSecond,
            criticalThird,
            criticalSecond,
            highFirst,
            criticalFirst
        ];

        var expected = new[]
        {
            criticalFirst.Id,
            criticalSecond.Id,
            criticalThird.Id,
            highFirst.Id,
            highSecond.Id
        };

        var actual =
            OperationalTicketMonitoring.SelectUrgentTickets(tickets);

        Assert.Equal(
            expected,
            actual.Select(ticket => ticket.Id));

        var reversed =
            OperationalTicketMonitoring.SelectUrgentTickets(
                tickets.Reverse().ToArray());

        Assert.Equal(
            expected,
            reversed.Select(ticket => ticket.Id));
    }

    [Fact]
    public void CalculateWorkloads_CountsOnlyAssignedAndInProgress()
    {
        DashboardTechnician[] technicians =
        [
            new(TechnicianA, "Shared display name", true),
            new(TechnicianB, "Shared display name", false),
            new(TechnicianC, "Idle technician", true)
        ];

        TicketListItem[] tickets =
        [
            Create(TicketStatus.Open, TicketPriority.High),

            Create(TicketStatus.Assigned, TicketPriority.Low, TechnicianA),
            Create(TicketStatus.InProgress, TicketPriority.Medium, TechnicianA),

            Create(TicketStatus.Resolved, TicketPriority.Critical, TechnicianA),
            Create(TicketStatus.Closed, TicketPriority.High, TechnicianA),

            Create(TicketStatus.Assigned, TicketPriority.Critical, TechnicianB),
            Create(TicketStatus.Closed, TicketPriority.Low, TechnicianB),

            Create(TicketStatus.Resolved, TicketPriority.High, TechnicianC)
        ];

        var result =
            OperationalTicketMonitoring.CalculateWorkloads(
                tickets, technicians);

        Assert.Equal(3, result.Count);

        var byId = result.ToDictionary(
            workload => workload.TechnicianId);

        Assert.Equal(2, byId[TechnicianA].ActiveTicketCount);
        Assert.Equal(1, byId[TechnicianB].ActiveTicketCount);
        Assert.Equal(0, byId[TechnicianC].ActiveTicketCount);

        Assert.True(byId[TechnicianA].IsActive);
        Assert.False(byId[TechnicianB].IsActive);
        Assert.True(byId[TechnicianC].IsActive);

        Assert.Equal(
            "Shared display name",
            byId[TechnicianA].DisplayName);

        Assert.Equal(
            "Shared display name",
            byId[TechnicianB].DisplayName);

        Assert.Equal(
            3,
            result.Sum(workload => workload.ActiveTicketCount));
    }

    [Fact]
    public void CalculateWorkloads_ReassignmentMovesCurrentWorkload()
    {
        DashboardTechnician[] technicians =
        [
            new(TechnicianA, "Previous technician", false),
            new(TechnicianB, "Replacement technician", true)
        ];

        var ticket = Create(
            TicketStatus.InProgress,
            TicketPriority.High,
            TechnicianA);

        var before =
            OperationalTicketMonitoring.CalculateWorkloads(
                [ticket], technicians);

        Assert.Equal(2, before.Count);

        var beforeById = before.ToDictionary(
            workload => workload.TechnicianId);

        Assert.Equal(1, beforeById[TechnicianA].ActiveTicketCount);
        Assert.Equal(0, beforeById[TechnicianB].ActiveTicketCount);

        var reassigned = ticket with
        {
            TechnicianId = TechnicianB
        };

        var after =
            OperationalTicketMonitoring.CalculateWorkloads(
                [reassigned], technicians);

        var afterById = after.ToDictionary(
            workload => workload.TechnicianId);

        Assert.Equal(0, afterById[TechnicianA].ActiveTicketCount);
        Assert.Equal(1, afterById[TechnicianB].ActiveTicketCount);

        Assert.Equal(
            before.Sum(workload => workload.ActiveTicketCount),
            after.Sum(workload => workload.ActiveTicketCount));

        Assert.Equal(TechnicianA, ticket.TechnicianId);
        Assert.Equal(TicketStatus.InProgress, reassigned.Status);
    }

    [Fact]
    public void CalculateWorkloads_NoTickets_ReturnsZeroForEachTechnician()
    {
        DashboardTechnician[] technicians =
        [
            new(TechnicianA, "Available technician", true),
            new(TechnicianB, "Inactive technician", false)
        ];

        var result =
            OperationalTicketMonitoring.CalculateWorkloads(
                [], technicians);

        Assert.Equal(2, result.Count);

        Assert.All(
            result,
            workload => Assert.Equal(0, workload.ActiveTicketCount));

        Assert.Contains(
            result,
            workload =>
                workload.TechnicianId == TechnicianB &&
                !workload.IsActive);
    }

    [Fact]
    public void Monitoring_EmptyInputs_ReturnEmptyCollections()
    {
        Assert.Empty(
            OperationalTicketMonitoring.SelectUrgentTickets([]));

        Assert.Empty(
            OperationalTicketMonitoring.CalculateWorkloads([], []));
    }

    private static TicketListItem Create(
        TicketStatus status,
        TicketPriority priority,
        Guid? technicianId = null,
        DateTimeOffset? createdAt = null,
        Guid? id = null)
    {
        var created = createdAt ?? Now.AddHours(-6);

        Guid? assignedTechnician =
            status == TicketStatus.Open
                ? null
                : technicianId ?? TechnicianA;

        DateTimeOffset? response =
            status is TicketStatus.InProgress
                or TicketStatus.Resolved
                or TicketStatus.Closed
                    ? created.AddMinutes(30)
                    : null;

        return new TicketListItem(
            id ?? Guid.NewGuid(),
            "Synthetic dashboard monitoring ticket",
            TicketCategory.NetworkAndConnectivity,
            status,
            priority,
            Requester,
            assignedTechnician,
            null,
            created,
            created.AddHours(24),
            response)
        {
            ResponseOutcome = TicketResponseEvaluator.Evaluate(
                created.AddHours(24),
                response,
                Now)
        };
    }
}
