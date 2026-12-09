namespace CampusITHelpDesk.Domain.Tickets;

public sealed class TicketHistoryEntry
{
    private TicketHistoryEntry()
    {
    }

    public Guid Id { get; private set; }

    public Guid TicketId { get; private set; }

    public Guid ActorId { get; private set; }

    public string OperationType { get; private set; } = string.Empty;

    public DateTimeOffset TimestampUtc { get; private set; }

    public string? PreviousValue { get; private set; }

    public string? NewValue { get; private set; }

    public static TicketHistoryEntry ForCreation(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        return new TicketHistoryEntry
        {
            Id = Guid.NewGuid(),
            TicketId = ticket.Id,
            ActorId = ticket.RequesterId,
            OperationType = "CreateTicket",
            TimestampUtc = ticket.CreatedAtUtc,
            PreviousValue = null,
            NewValue = TicketStatus.Open.ToString()
        };
    }

    internal static TicketHistoryEntry ForClassificationChange(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset changedAt,
        string operationType,
        string previousValue,
        string newValue)
    {
        return new TicketHistoryEntry
        {
            Id = Guid.NewGuid(),
            TicketId = ticket.Id,
            ActorId = actorId,
            OperationType = operationType,
            TimestampUtc = changedAt.ToUniversalTime(),
            PreviousValue = previousValue,
            NewValue = newValue
        };
    }

    internal static TicketHistoryEntry ForAssignment(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset assignedAt,
        Guid technicianId)
    {
        return new TicketHistoryEntry
        {
            Id = Guid.NewGuid(),
            TicketId = ticket.Id,
            ActorId = actorId,
            OperationType = "AssignTechnician",
            TimestampUtc = assignedAt.ToUniversalTime(),
            PreviousValue = null,
            NewValue = technicianId.ToString()
        };
    }

    internal static TicketHistoryEntry ForStatusChange(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset changedAt,
        TicketStatus previousStatus,
        TicketStatus newStatus)
    {
        return new TicketHistoryEntry
        {
            Id = Guid.NewGuid(),
            TicketId = ticket.Id,
            ActorId = actorId,
            OperationType = "ChangeStatus",
            TimestampUtc = changedAt.ToUniversalTime(),
            PreviousValue = previousStatus.ToString(),
            NewValue = newStatus.ToString()
        };
    }
}
