using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class OperationalTicketStatisticsTests
{
    private static readonly DateTimeOffset Now =
        new(2026, 12, 12, 12, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Calculate_MixedTickets_CountsEachTicketExactlyOnce()
    {
        TicketListItem[] tickets =
        [
            Create(TicketStatus.Open, TicketPriority.Low),
            Create(TicketStatus.Open, TicketPriority.Medium),
            Create(TicketStatus.Assigned, TicketPriority.High),
            Create(TicketStatus.InProgress, TicketPriority.Critical),
            Create(TicketStatus.Resolved, TicketPriority.High),
            Create(TicketStatus.Closed, TicketPriority.Medium)
        ];

        var result = OperationalTicketStatistics.Calculate(tickets);

        Assert.Equal(5, result.StatusCounts.Count);
        Assert.Equal(4, result.PriorityCounts.Count);

        Assert.Equal(2, result.StatusCounts[TicketStatus.Open]);
        Assert.Equal(1, result.StatusCounts[TicketStatus.Assigned]);
        Assert.Equal(1, result.StatusCounts[TicketStatus.InProgress]);
        Assert.Equal(1, result.StatusCounts[TicketStatus.Resolved]);
        Assert.Equal(1, result.StatusCounts[TicketStatus.Closed]);

        Assert.Equal(1, result.PriorityCounts[TicketPriority.Low]);
        Assert.Equal(2, result.PriorityCounts[TicketPriority.Medium]);
        Assert.Equal(2, result.PriorityCounts[TicketPriority.High]);
        Assert.Equal(1, result.PriorityCounts[TicketPriority.Critical]);

        Assert.Equal(tickets.Length, result.StatusCounts.Values.Sum());
        Assert.Equal(tickets.Length, result.PriorityCounts.Values.Sum());
    }

    [Fact]
    public void Calculate_ResponseOutcomes_SelectsOnlyCurrentOverdueTickets()
    {
        var overdueOpen = Create(
            TicketStatus.Open,
            TicketPriority.Low,
            TicketResponseOutcome.Overdue);

        var overdueAssigned = Create(
            TicketStatus.Assigned,
            TicketPriority.High,
            TicketResponseOutcome.Overdue);

        TicketListItem[] tickets =
        [
            overdueOpen,
            overdueAssigned,
            Create(
                TicketStatus.Open,
                TicketPriority.Critical,
                TicketResponseOutcome.AwaitingResponse),
            Create(
                TicketStatus.InProgress,
                TicketPriority.High,
                TicketResponseOutcome.Late),
            Create(
                TicketStatus.Resolved,
                TicketPriority.Medium,
                TicketResponseOutcome.OnTime)
        ];

        var result = OperationalTicketStatistics.Calculate(tickets);

        Assert.Equal(2, result.OverdueCount);

        Assert.Equal(
            new[] { overdueOpen.Id, overdueAssigned.Id }.OrderBy(id => id),
            result.OverdueTickets.Select(ticket => ticket.Id).OrderBy(id => id));

        Assert.Equal(2, result.StatusCounts[TicketStatus.Open]);
        Assert.Equal(1, result.StatusCounts[TicketStatus.Assigned]);
    }

    [Fact]
    public void Calculate_EmptyCollection_ReturnsAllZeroCounts()
    {
        var result = OperationalTicketStatistics.Calculate([]);

        Assert.Equal(5, result.StatusCounts.Count);
        Assert.Equal(4, result.PriorityCounts.Count);

        foreach (var status in Enum.GetValues<TicketStatus>())
        {
            Assert.Equal(0, result.StatusCounts[status]);
        }

        foreach (var priority in Enum.GetValues<TicketPriority>())
        {
            Assert.Equal(0, result.PriorityCounts[priority]);
        }

        Assert.Equal(0, result.OverdueCount);
        Assert.Empty(result.OverdueTickets);
    }

    private static TicketListItem Create(
        TicketStatus status,
        TicketPriority priority,
        TicketResponseOutcome? outcome = null)
    {
        var hasResponse = status is
            TicketStatus.InProgress or
            TicketStatus.Resolved or
            TicketStatus.Closed;

        var expectedOutcome = outcome ??
            (hasResponse
                ? TicketResponseOutcome.OnTime
                : TicketResponseOutcome.AwaitingResponse);

        var deadline = expectedOutcome ==
            TicketResponseOutcome.AwaitingResponse
                ? Now
                : Now.AddHours(-1);

        DateTimeOffset? response = expectedOutcome switch
        {
            TicketResponseOutcome.OnTime => deadline,
            TicketResponseOutcome.Late => deadline.AddMinutes(1),
            _ => null
        };

        return new TicketListItem(
            Guid.NewGuid(),
            "Synthetic support ticket",
            TicketCategory.NetworkAndConnectivity,
            status,
            priority,
            Guid.NewGuid(),
            status == TicketStatus.Open ? null : Guid.NewGuid(),
            null,
            deadline.AddHours(-24),
            deadline,
            response)
        {
            ResponseOutcome = TicketResponseEvaluator.Evaluate(
                deadline, response, Now)
        };
    }
}
