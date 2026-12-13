using CampusITHelpDesk.Domain.Identity;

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
            ResponseDeadlineUtc = CalculateResponseDeadline(utc, TicketPriority.Medium),
            Version = Guid.NewGuid()
        };
    }

    private static DateTimeOffset CalculateResponseDeadline(
        DateTimeOffset createdAt, TicketPriority priority) =>
        priority switch
        {
            TicketPriority.Low => createdAt.ToUniversalTime().AddHours(24),
            TicketPriority.Medium => createdAt.ToUniversalTime().AddHours(12),
            TicketPriority.High => createdAt.ToUniversalTime().AddHours(4),
            TicketPriority.Critical => createdAt.ToUniversalTime().AddMinutes(30),
            _ => throw new ArgumentOutOfRangeException(nameof(priority))
        };

    public static bool CanChangeClassification(TicketStatus status) =>
        status is TicketStatus.Open
            or TicketStatus.Assigned
            or TicketStatus.InProgress;

    public IReadOnlyList<TicketHistoryEntry> ChangeClassification(
        TicketCategory category,
        TicketPriority priority,
        Guid actorId,
        DateTimeOffset changedAt)
    {
        if (!CanChangeClassification(Status))
        {
            throw new InvalidOperationException(
                "The ticket status does not permit classification changes.");
        }

        if (!Enum.IsDefined(category))
        {
            throw new ArgumentOutOfRangeException(nameof(category));
        }

        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        if (actorId == Guid.Empty)
        {
            throw new ArgumentException(
                "An actor identifier is required.",
                nameof(actorId));
        }

        var entries = new List<TicketHistoryEntry>();
        var deadline = ResponseDeadlineUtc;

        if (Category != category)
        {
            entries.Add(
                TicketHistoryEntry.ForClassificationChange(
                    this,
                    actorId,
                    changedAt,
                    "ModifyCategory",
                    Category.ToString(),
                    category.ToString()));
        }

        if (Priority != priority)
        {
            entries.Add(
                TicketHistoryEntry.ForClassificationChange(
                    this,
                    actorId,
                    changedAt,
                    "ModifyPriority",
                    Priority.ToString(),
                    priority.ToString()));

            if (InitialResponseAtUtc is null)
            {
                deadline = CalculateResponseDeadline(CreatedAtUtc, priority);

                if (deadline != ResponseDeadlineUtc)
                {
                    entries.Add(
                        TicketHistoryEntry.ForClassificationChange(
                            this,
                            actorId,
                            changedAt,
                            "ModifyResponseDeadline",
                            ResponseDeadlineUtc.ToUniversalTime().ToString("O", System.Globalization.CultureInfo.InvariantCulture),
                            deadline.ToString("O", System.Globalization.CultureInfo.InvariantCulture)));
                }
            }
        }

        if (entries.Count == 0)
        {
            return entries;
        }

        Category = category;
        Priority = priority;
        ResponseDeadlineUtc = deadline;
        Version = Guid.NewGuid();

        return entries;
    }

    public IReadOnlyList<TicketHistoryEntry> EscalatePriority(
        UserAccount? technician,
        TicketPriority priority,
        DateTimeOffset changedAt)
    {
        if (!Enum.IsDefined(priority))
        {
            throw new ArgumentOutOfRangeException(nameof(priority));
        }

        if (!IsEligibleTechnician(technician) ||
            TechnicianId != technician!.Id ||
            Status is not (TicketStatus.Assigned or TicketStatus.InProgress))
        {
            throw new InvalidOperationException(
                "Only the assigned active technician can escalate an Assigned or In Progress ticket.");
        }

        if ((int)priority <= (int)Priority)
        {
            throw new InvalidOperationException(
                "Priority escalation requires a strictly higher priority.");
        }

        return ChangeClassification(Category, priority, technician.Id, changedAt);
    }

    public static bool CanAssignTechnician(
        TicketStatus status,
        Guid? technicianId) =>
        status == TicketStatus.Open &&
        technicianId is null;

    public static bool IsEligibleTechnician(
        UserAccount? technician) =>
        technician is not null &&
        technician.Id != Guid.Empty &&
        technician.IsActive &&
        technician.Role == OperationalRoles.Technician;

    public IReadOnlyList<TicketHistoryEntry> AssignTechnician(
        UserAccount? technician,
        Guid actorId,
        DateTimeOffset assignedAt)
    {
        if (actorId == Guid.Empty)
        {
            throw new ArgumentException(
                "An actor identifier is required.",
                nameof(actorId));
        }

        if (!CanAssignTechnician(Status, TechnicianId))
        {
            throw new InvalidOperationException(
                "Initial assignment requires an Open ticket without an assignee.");
        }

        if (!IsEligibleTechnician(technician))
        {
            throw new InvalidOperationException(
                "The selected technician is not eligible for assignment.");
        }

        var technicianId = technician!.Id;

        var entries = new[]
        {
            TicketHistoryEntry.ForAssignment(
                this,
                actorId,
                assignedAt,
                technicianId),

            TicketHistoryEntry.ForStatusChange(
                this,
                actorId,
                assignedAt,
                TicketStatus.Open,
                TicketStatus.Assigned)
        };

        TechnicianId = technicianId;
        Status = TicketStatus.Assigned;
        Version = Guid.NewGuid();

        return entries;
    }

    public static bool CanStartWork(
        TicketStatus status, Guid? technicianId, Guid actorId) =>
        status == TicketStatus.Assigned &&
        actorId != Guid.Empty &&
        technicianId == actorId;

    public IReadOnlyList<TicketHistoryEntry> StartWork(
        UserAccount? technician,
        DateTimeOffset startedAt)
    {
        if (!IsEligibleTechnician(technician) ||
            !CanStartWork(Status, TechnicianId, technician!.Id))
        {
            throw new InvalidOperationException(
                "Only the assigned active technician can start an Assigned ticket.");
        }

        var utc = startedAt.ToUniversalTime();
        var entry = TicketHistoryEntry.ForStartWork(
            this, technician!.Id, utc);

        Status = TicketStatus.InProgress;
        InitialResponseAtUtc ??= utc;
        Version = Guid.NewGuid();

        return new[] { entry };
    }


    public static bool CanResolve(
        TicketStatus status, Guid? technicianId, Guid actorId) =>
        status == TicketStatus.InProgress &&
        actorId != Guid.Empty &&
        technicianId == actorId;

    public IReadOnlyList<TicketHistoryEntry> Resolve(
        UserAccount? technician,
        string? resolutionNote,
        DateTimeOffset resolvedAt)
    {
        if (!IsEligibleTechnician(technician) ||
            !CanResolve(Status, TechnicianId, technician!.Id))
        {
            throw new InvalidOperationException(
                "Only the assigned active technician can resolve an In Progress ticket.");
        }

        if (!TicketInputValidator.IsValidResolutionNote(resolutionNote))
        {
            throw new ArgumentException(
                "A resolution note must contain at least 20 non-whitespace characters.",
                nameof(resolutionNote));
        }

        var utc = resolvedAt.ToUniversalTime();
        var entries = TicketHistoryEntry.ForResolution(
            this, technician!.Id, utc, resolutionNote!);

        Status = TicketStatus.Resolved;
        ResolutionNote = resolutionNote;
        LatestResolvedAtUtc = utc;
        Version = Guid.NewGuid();
        return entries;
    }

    public static bool IsEligibleRequester(UserAccount? requester) =>
        requester is not null && requester.Id != Guid.Empty &&
        requester.IsActive && requester.Role == OperationalRoles.Requester;

    public static bool CanClose(TicketStatus status, Guid requesterId, Guid actorId) =>
        status == TicketStatus.Resolved &&
        actorId != Guid.Empty && requesterId == actorId;

    public IReadOnlyList<TicketHistoryEntry> Close(
        UserAccount? requester,
        DateTimeOffset closedAt)
    {
        if (!IsEligibleRequester(requester) ||
            !CanClose(Status, RequesterId, requester!.Id))
        {
            throw new InvalidOperationException(
                "Only the active ticket owner can confirm resolution of a Resolved ticket.");
        }

        var utc = closedAt.ToUniversalTime();
        var entry = TicketHistoryEntry.ForClosure(this, requester!.Id, utc);
        Status = TicketStatus.Closed;
        ClosedAtUtc = utc;
        Version = Guid.NewGuid();
        return new[] { entry };
    }

    public static bool CanAutoClose(TicketStatus status, DateTimeOffset? latestResolvedAt, DateTimeOffset now) =>
        status == TicketStatus.Resolved && latestResolvedAt.HasValue &&
        now - latestResolvedAt.Value > TimeSpan.FromHours(72);

    public IReadOnlyList<TicketHistoryEntry> AutoClose(DateTimeOffset closedAt)
    {
        if (!CanAutoClose(Status, LatestResolvedAtUtc, closedAt))
            throw new InvalidOperationException("Automatic closure requires a Resolved ticket with an expired reopening period.");

        var utc = closedAt.ToUniversalTime();
        var entry = TicketHistoryEntry.ForAutomaticClosure(this, utc);
        Status = TicketStatus.Closed;
        ClosedAtUtc = utc;
        Version = Guid.NewGuid();
        return new[] { entry };
    }

    public static bool CanReopen(TicketStatus status, Guid requesterId, Guid actorId) =>
        status == TicketStatus.Resolved && actorId != Guid.Empty && requesterId == actorId;

    public static bool IsReopeningPeriodValid(DateTimeOffset? latestResolvedAt, DateTimeOffset now)
    {
        if (latestResolvedAt is null)
            return false;
        var elapsed = now - latestResolvedAt.Value;
        return elapsed >= TimeSpan.Zero && elapsed <= TimeSpan.FromHours(72);
    }

    public static bool IsCurrentAssigneeEligible(Guid? assignedId, UserAccount? assignee) =>
        IsEligibleTechnician(assignee) && assignedId == assignee!.Id;

    public IReadOnlyList<TicketHistoryEntry> Reopen(
        UserAccount? requester,
        UserAccount? currentAssignee,
        DateTimeOffset reopenedAt)
    {
        if (!IsEligibleRequester(requester) || !CanReopen(Status, RequesterId, requester!.Id))
            throw new InvalidOperationException("Only the active owner can reopen a Resolved ticket.");
        if (!IsReopeningPeriodValid(LatestResolvedAtUtc, reopenedAt))
            throw new InvalidOperationException("The reopening period is invalid or expired.");
        if (!IsCurrentAssigneeEligible(TechnicianId, currentAssignee))
            throw new InvalidOperationException("The current technician is not eligible for reopening.");

        var entry = TicketHistoryEntry.ForReopening(this, requester!.Id, reopenedAt);
        Status = TicketStatus.InProgress;
        Version = Guid.NewGuid();
        return new[] { entry };
    }

    public static bool IsReassignmentStateAllowed(
        TicketStatus status,
        bool currentAssigneeIsActive) =>
        status is TicketStatus.Assigned
            or TicketStatus.InProgress ||
        (status == TicketStatus.Resolved &&
            !currentAssigneeIsActive);

    public IReadOnlyList<TicketHistoryEntry> ReassignTechnician(
        UserAccount? currentAssignee,
        UserAccount? replacement,
        Guid actorId,
        DateTimeOffset reassignedAt)
    {
        if (actorId == Guid.Empty)
        {
            throw new ArgumentException(
                "An actor identifier is required.",
                nameof(actorId));
        }

        if (TechnicianId is null ||
            TechnicianId == Guid.Empty ||
            currentAssignee is null ||
            currentAssignee.Id != TechnicianId.Value)
        {
            throw new InvalidOperationException(
                "A matching current assignee is required.");
        }

        if (!IsReassignmentStateAllowed(
                Status, currentAssignee.IsActive))
        {
            throw new InvalidOperationException(
                "The ticket does not permit reassignment.");
        }

        if (!IsEligibleTechnician(replacement))
        {
            throw new InvalidOperationException(
                "The replacement technician is not eligible.");
        }

        var replacementId = replacement!.Id;

        if (replacementId == TechnicianId.Value)
        {
            throw new InvalidOperationException(
                "The replacement must differ from the current assignee.");
        }

        var entry = TicketHistoryEntry.ForReassignment(
            this,
            actorId,
            reassignedAt,
            TechnicianId.Value,
            replacementId);

        TechnicianId = replacementId;
        Version = Guid.NewGuid();

        return new[] { entry };
    }
}
