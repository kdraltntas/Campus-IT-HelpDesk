namespace CampusITHelpDesk.Domain.Tickets;

public sealed class TicketHistoryEntry
{
    private TicketHistoryEntry()
    {
    }

    public Guid Id { get; private set; }

    public Guid TicketId { get; private set; }

    public Guid? ActorId { get; private set; }

    public string OperationType { get; private set; } = string.Empty;

    public DateTimeOffset TimestampUtc { get; private set; }

    public string? PreviousValue { get; private set; }

    public string? NewValue { get; private set; }

    public static TicketHistoryEntry ForCreation(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);

        return CreateEntry(
            ticket.Id,
            ticket.RequesterId,
            "CreateTicket",
            ticket.CreatedAtUtc,
            null,
            TicketStatus.Open.ToString());
    }

    internal static TicketHistoryEntry ForClassificationChange(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset changedAt,
        string operationType,
        string previousValue,
        string newValue) =>
        CreateEntry(
            ticket.Id,
            actorId,
            operationType,
            changedAt.ToUniversalTime(),
            previousValue,
            newValue);

    internal static TicketHistoryEntry ForAssignment(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset assignedAt,
        Guid technicianId) =>
        CreateEntry(
            ticket.Id,
            actorId,
            "AssignTechnician",
            assignedAt.ToUniversalTime(),
            null,
            technicianId.ToString());

    internal static TicketHistoryEntry ForStatusChange(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset changedAt,
        TicketStatus previousStatus,
        TicketStatus newStatus) =>
        CreateEntry(
            ticket.Id,
            actorId,
            "ChangeStatus",
            changedAt.ToUniversalTime(),
            previousStatus.ToString(),
            newStatus.ToString());

    internal static TicketHistoryEntry ForReassignment(
        Ticket ticket,
        Guid actorId,
        DateTimeOffset reassignedAt,
        Guid previousTechnicianId,
        Guid replacementTechnicianId) =>
        CreateEntry(
            ticket.Id,
            actorId,
            "ReassignTechnician",
            reassignedAt.ToUniversalTime(),
            previousTechnicianId.ToString(),
            replacementTechnicianId.ToString());

    internal static TicketHistoryEntry ForStartWork(
        Ticket ticket, Guid actorId, DateTimeOffset startedAt) =>
        CreateEntry(
            ticket.Id,
            actorId,
            "StartWork",
            startedAt.ToUniversalTime(),
            TicketStatus.Assigned.ToString(),
            TicketStatus.InProgress.ToString());

    internal static IReadOnlyList<TicketHistoryEntry> ForResolution(
        Ticket ticket, Guid actorId, DateTimeOffset resolvedAt, string note) =>
        new[]
        {
            CreateEntry(ticket.Id, actorId, "ResolveTicket", resolvedAt.ToUniversalTime(),
                TicketStatus.InProgress.ToString(), TicketStatus.Resolved.ToString()),
            CreateEntry(ticket.Id, actorId, "ResolutionNote", resolvedAt.ToUniversalTime(),
                ticket.ResolutionNote, note)
        };

    internal static TicketHistoryEntry ForClosure(
        Ticket ticket, Guid actorId, DateTimeOffset closedAt) =>
        CreateEntry(ticket.Id, actorId, "CloseTicket", closedAt.ToUniversalTime(),
            TicketStatus.Resolved.ToString(), TicketStatus.Closed.ToString());

    internal static TicketHistoryEntry ForAutomaticClosure(
        Ticket ticket, DateTimeOffset closedAt) =>
        CreateEntry(ticket.Id, null, "AutoCloseTicket", closedAt.ToUniversalTime(),
            TicketStatus.Resolved.ToString(), TicketStatus.Closed.ToString());

    internal static TicketHistoryEntry ForReopening(
        Ticket ticket, Guid actorId, DateTimeOffset reopenedAt) =>
        CreateEntry(ticket.Id, actorId, "ReopenTicket", reopenedAt.ToUniversalTime(),
            TicketStatus.Resolved.ToString(), TicketStatus.InProgress.ToString());

    private static TicketHistoryEntry CreateEntry(
        Guid ticketId,
        Guid? actorId,
        string operationType,
        DateTimeOffset timestampUtc,
        string? previousValue,
        string newValue)
    {
        if (operationType == "AutoCloseTicket" ? actorId.HasValue : !actorId.HasValue || actorId == Guid.Empty)
            throw new ArgumentException("Automatic closure requires a system actor; other operations require a valid user identifier.", nameof(actorId));

        return new TicketHistoryEntry
        {
            Id = Guid.NewGuid(),
            TicketId = ticketId,
            ActorId = actorId,
            OperationType = operationType,
            TimestampUtc = timestampUtc,
            PreviousValue = previousValue,
            NewValue = newValue
        };
    }
}
