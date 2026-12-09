namespace CampusITHelpDesk.Domain.Tickets;

public enum TicketResponseOutcome
{
    AwaitingResponse = 1,
    Overdue = 2,
    OnTime = 3,
    Late = 4
}
