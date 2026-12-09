namespace CampusITHelpDesk.Domain.Tickets;

public sealed class Ticket
{
    private Ticket()
    {
    }

    public Guid Id { get; private set; }

    public string Title { get; private set; } = string.Empty;

    public string Description { get; private set; } = string.Empty;

    public string Location { get; private set; } = string.Empty;

    public TicketCategory Category { get; private set; }

    public TicketImpact Impact { get; private set; }

    public TicketPriority Priority { get; private set; }

    public TicketStatus Status { get; private set; }

    public Guid RequesterId { get; private set; }

    public Guid? TechnicianId { get; private set; }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset ResponseDeadlineUtc { get; private set; }

    public DateTimeOffset? InitialResponseAtUtc { get; private set; }

    public string? ResolutionNote { get; private set; }

    public DateTimeOffset? LatestResolvedAtUtc { get; private set; }

    public DateTimeOffset? ClosedAtUtc { get; private set; }

    public Guid Version { get; private set; }

    public static Ticket Create(
        TicketCreationInput input,
        Guid requesterId,
        DateTimeOffset createdAt)
    {
        if (requesterId == Guid.Empty)
        {
            throw new ArgumentException(
                "A requester identifier is required.",
                nameof(requesterId));
        }

        var errors = TicketInputValidator.Validate(input);

        if (errors.Count != 0)
        {
            throw new ArgumentException(
                "Ticket input contains invalid fields.",
                nameof(input));
        }

        var utc = createdAt.ToUniversalTime();

        return new Ticket
        {
            Id = Guid.NewGuid(),
            Title = input.Title!.Trim(),
            Description = input.Description!.Trim(),
            Location = input.Location!.Trim(),
            Category = input.Category!.Value,
            Impact = input.Impact!.Value,
            Priority = TicketPriority.Medium,
            Status = TicketStatus.Open,
            RequesterId = requesterId,
            TechnicianId = null,
            CreatedAtUtc = utc,
            ResponseDeadlineUtc = utc.AddHours(24),
            Version = Guid.NewGuid()
        };
    }

    public static bool CanChangeClassification(TicketStatus status) =>
        false;

    public IReadOnlyList<TicketHistoryEntry> ChangeClassification(
        TicketCategory category,
        TicketPriority priority,
        Guid actorId,
        DateTimeOffset changedAt) =>
        Array.Empty<TicketHistoryEntry>();
}
