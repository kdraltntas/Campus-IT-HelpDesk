using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketResponseEvaluatorTests
{
    private static readonly DateTimeOffset Deadline =
        new(2026, 1, 1, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(-1)]
    [InlineData(0)]
    public void Evaluate_UnansweredAtOrBeforeDeadline_ShouldAwaitResponse(
        int nowOffsetSeconds)
    {
        var actual = TicketResponseEvaluator.Evaluate(
            Deadline,
            null,
            Deadline.AddSeconds(nowOffsetSeconds));

        Assert.Equal(
            TicketResponseOutcome.AwaitingResponse,
            actual);
    }

    [Fact]
    public void Evaluate_UnansweredAfterDeadline_ShouldBeOverdue()
    {
        var actual = TicketResponseEvaluator.Evaluate(
            Deadline,
            null,
            Deadline.AddSeconds(1));

        Assert.Equal(
            TicketResponseOutcome.Overdue,
            actual);
    }

    [Theory]
    [InlineData(-1, TicketResponseOutcome.OnTime)]
    [InlineData(0, TicketResponseOutcome.OnTime)]
    [InlineData(1, TicketResponseOutcome.Late)]
    public void Evaluate_RecordedResponse_ShouldClassifyAgainstDeadline(
        int responseOffsetSeconds,
        TicketResponseOutcome expected)
    {
        var actual = TicketResponseEvaluator.Evaluate(
            Deadline,
            Deadline.AddSeconds(responseOffsetSeconds),
            Deadline.AddHours(2));

        Assert.Equal(expected, actual);
    }

    [Fact]
    public void Evaluate_LateResponseAtLaterTime_ShouldRemainLate()
    {
        var response = Deadline.AddSeconds(1);

        var first = TicketResponseEvaluator.Evaluate(
            Deadline,
            response,
            Deadline.AddHours(1));

        var later = TicketResponseEvaluator.Evaluate(
            Deadline,
            response,
            Deadline.AddDays(30));

        Assert.Equal(TicketResponseOutcome.Late, first);
        Assert.Equal(TicketResponseOutcome.Late, later);
    }

    [Fact]
    public void Evaluate_EquivalentTimestampOffsets_ShouldBeOnTime()
    {
        var response = Deadline.ToOffset(TimeSpan.FromHours(3));

        var actual = TicketResponseEvaluator.Evaluate(
            Deadline,
            response,
            Deadline.AddHours(1));

        Assert.Equal(
            TicketResponseOutcome.OnTime,
            actual);
    }
}
