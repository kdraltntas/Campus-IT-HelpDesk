namespace CampusITHelpDesk.Domain.Tickets;

public static class TicketResponseEvaluator
{
    public static TicketResponseOutcome Evaluate(
        DateTimeOffset deadlineUtc,
        DateTimeOffset? initialResponseAtUtc,
        DateTimeOffset nowUtc)
    {
        // Minimal RED-stage implementation.
        return TicketResponseOutcome.AwaitingResponse;
    }
}
