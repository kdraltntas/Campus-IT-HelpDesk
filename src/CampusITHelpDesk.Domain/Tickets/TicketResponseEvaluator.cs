namespace CampusITHelpDesk.Domain.Tickets;

public static class TicketResponseEvaluator
{
    public static TicketResponseOutcome Evaluate(
        DateTimeOffset deadlineUtc,
        DateTimeOffset? initialResponseAtUtc,
        DateTimeOffset nowUtc)
    {
        if (initialResponseAtUtc is { } response)
        {
            return response <= deadlineUtc
                ? TicketResponseOutcome.OnTime
                : TicketResponseOutcome.Late;
        }

        return nowUtc > deadlineUtc
            ? TicketResponseOutcome.Overdue
            : TicketResponseOutcome.AwaitingResponse;
    }
}
