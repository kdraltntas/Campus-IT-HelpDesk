using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record TicketListItem(
    Guid Id,
    string Title,
    TicketCategory Category,
    TicketStatus Status,
    TicketPriority Priority,
    Guid RequesterId,
    Guid? TechnicianId,
    string? TechnicianName,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset ResponseDeadlineUtc,
    DateTimeOffset? InitialResponseAtUtc)
{
    public TicketResponseOutcome ResponseOutcome { get; init; } =
        TicketResponseOutcome.AwaitingResponse;
}

public sealed record TicketHistoryItem(
    Guid Id,
    Guid? ActorId,
    string OperationType,
    DateTimeOffset TimestampUtc,
    string? PreviousValue,
    string? NewValue);

public sealed record TicketDetails(
    TicketListItem Ticket,
    string Description,
    string Location,
    TicketImpact Impact,
    string? ResolutionNote,
    DateTimeOffset? LatestResolvedAtUtc,
    DateTimeOffset? ClosedAtUtc,
    IReadOnlyList<TicketHistoryItem> History);

public interface ITicketReadStore
{
    Task<IReadOnlyList<TicketListItem>> ListAsync(
        AuthorizationActor actor,
        CancellationToken cancellationToken = default);

    Task<TicketDetails?> GetAsync(
        AuthorizationActor actor,
        Guid ticketId,
        CancellationToken cancellationToken = default);
}
