using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record EligibleTechnician(
    Guid Id,
    string DisplayName,
    string UserName);

public interface ITicketAssignmentStore
{
    Task<Ticket?> LoadAsync(
        Guid ticketId,
        CancellationToken cancellationToken = default);

    Task<UserAccount?> LoadTechnicianAsync(
        Guid technicianId,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<EligibleTechnician>> ListEligibleAsync(
        CancellationToken cancellationToken = default);

    Task<TicketAssignmentOutcome> SaveAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId,
        CancellationToken cancellationToken = default);

    Task<TicketAssignmentOutcome> SaveReassignmentAsync(
        Ticket ticket,
        IReadOnlyList<TicketHistoryEntry> history,
        Guid actorId,
        CancellationToken cancellationToken = default);
}
