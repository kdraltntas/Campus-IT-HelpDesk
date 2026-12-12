using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record TicketStartWorkDetails(
    Guid Id, string Title, Guid Version);

public sealed record TicketResolutionDetails(
    Guid Id, string Title, Guid Version);

public sealed record TicketClosureDetails(
    Guid Id, string Title, Guid Version, string? ResolutionNote);

public sealed record TicketReopeningDetails(
    Guid Id, string Title, Guid Version, string? ResolutionNote, DateTimeOffset LatestResolvedAtUtc);

public sealed class TicketLifecycleService(
    ITicketLifecycleStore store, TimeProvider timeProvider)
{
    private static bool IsRequester(AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) &&
        actor!.Role == OperationalRoles.Requester;

    private static bool CanAccessForClosure(AuthorizationActor actor, Ticket ticket) =>
        TicketAuthorization.IsAllowed(actor, TicketOperation.CloseTicket,
            new TicketAccessContext(ticket.RequesterId, ticket.TechnicianId));

    public async Task<TicketClosureDetails?> GetClosureAsync(
        AuthorizationActor? actor, Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (!IsRequester(actor) || ticketId == Guid.Empty)
            return null;

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanAccessForClosure(actor!, ticket) ||
            !Ticket.CanClose(ticket.Status, ticket.RequesterId, actor!.AccountId))
            return null;

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        return Ticket.IsEligibleRequester(account) && account!.Id == actor!.AccountId
            ? new TicketClosureDetails(ticket.Id, ticket.Title, ticket.Version, ticket.ResolutionNote)
            : null;
    }

    public async Task<TicketLifecycleOutcome> CloseAsync(
        AuthorizationActor? actor, Guid ticketId, Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        if (!IsRequester(actor))
            return TicketLifecycleOutcome.Forbidden;

        if (ticketId == Guid.Empty || expectedVersion == Guid.Empty)
            return TicketLifecycleOutcome.InvalidInput;

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanAccessForClosure(actor!, ticket))
            return TicketLifecycleOutcome.NotFound;

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleRequester(account) || account!.Id != actor!.AccountId)
            return TicketLifecycleOutcome.Forbidden;

        if (ticket.Version != expectedVersion)
            return TicketLifecycleOutcome.Conflict;

        if (!Ticket.CanClose(ticket.Status, ticket.RequesterId, actor!.AccountId))
            return TicketLifecycleOutcome.InvalidStatus;

        var history = ticket.Close(account, timeProvider.GetUtcNow());
        return await store.SaveClosureAsync(ticket, history, actor!.AccountId, cancellationToken);
    }

    private static bool CanAccessForReopening(AuthorizationActor actor, Ticket ticket) =>
        TicketAuthorization.IsAllowed(actor, TicketOperation.ReopenTicket,
            new TicketAccessContext(ticket.RequesterId, null));

    public async Task<TicketReopeningDetails?> GetReopeningAsync(
        AuthorizationActor? actor, Guid ticketId, CancellationToken cancellationToken = default)
    {
        if (!IsRequester(actor) || ticketId == Guid.Empty)
            return null;
        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleRequester(account) || account!.Id != actor!.AccountId)
            return null;
        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanAccessForReopening(actor!, ticket) ||
            !Ticket.CanReopen(ticket.Status, ticket.RequesterId, actor!.AccountId) ||
            !Ticket.IsReopeningPeriodValid(ticket.LatestResolvedAtUtc, timeProvider.GetUtcNow()))
            return null;
        var assignee = ticket.TechnicianId is Guid id && id != Guid.Empty
            ? await store.LoadAccountAsync(id, cancellationToken) : null;
        return Ticket.IsCurrentAssigneeEligible(ticket.TechnicianId, assignee)
            ? new TicketReopeningDetails(ticket.Id, ticket.Title, ticket.Version,
                ticket.ResolutionNote, ticket.LatestResolvedAtUtc!.Value)
            : null;
    }

    public async Task<TicketLifecycleOutcome> ReopenAsync(
        AuthorizationActor? actor, Guid ticketId, Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        // C1: authenticate and revalidate the acting account before resource access.
        if (!IsRequester(actor))
            return TicketLifecycleOutcome.Forbidden;
        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleRequester(account) || account!.Id != actor!.AccountId)
            return TicketLifecycleOutcome.Forbidden;
        if (ticketId == Guid.Empty || expectedVersion == Guid.Empty)
            return TicketLifecycleOutcome.InvalidInput;

        // C2: ownership before exposing state, timing or assignment information.
        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !CanAccessForReopening(actor!, ticket))
            return TicketLifecycleOutcome.NotFound;
        // C3-C6: approved first-failure order.
        if (!Ticket.CanReopen(ticket.Status, ticket.RequesterId, actor!.AccountId))
            return TicketLifecycleOutcome.InvalidStatus;
        // Evaluate one trusted command-time snapshot consistently through persistence.
        var now = timeProvider.GetUtcNow();
        if (!Ticket.IsReopeningPeriodValid(ticket.LatestResolvedAtUtc, now))
            return TicketLifecycleOutcome.InvalidReopeningPeriod;
        var assignee = ticket.TechnicianId is Guid id && id != Guid.Empty
            ? await store.LoadAccountAsync(id, cancellationToken) : null;
        if (!Ticket.IsCurrentAssigneeEligible(ticket.TechnicianId, assignee))
            return TicketLifecycleOutcome.IneligibleAssignee;
        if (ticket.Version != expectedVersion)
            return TicketLifecycleOutcome.Conflict;

        var history = ticket.Reopen(account, assignee, now);
        return await store.SaveReopeningAsync(ticket, history, actor!.AccountId, now, cancellationToken);
    }

    private static bool IsTechnician(AuthorizationActor? actor) =>
        TicketAuthorization.IsOperationalActor(actor) &&
        actor!.Role == OperationalRoles.Technician;

    private static bool IsAssigned(AuthorizationActor actor, Ticket ticket,
        TicketOperation operation = TicketOperation.StartWork) =>
        TicketAuthorization.IsAllowed(actor, operation,
            new TicketAccessContext(ticket.RequesterId, ticket.TechnicianId));

    public async Task<TicketResolutionDetails?> GetResolutionAsync(
        AuthorizationActor? actor, Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor) || ticketId == Guid.Empty)
        {
            return null;
        }

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !IsAssigned(actor!, ticket, TicketOperation.ResolveTicket) ||
            !Ticket.CanResolve(ticket.Status, ticket.TechnicianId, actor!.AccountId))
        {
            return null;
        }

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        return Ticket.IsEligibleTechnician(account) && account!.Id == actor!.AccountId
            ? new TicketResolutionDetails(ticket.Id, ticket.Title, ticket.Version)
            : null;
    }

    public async Task<TicketLifecycleOutcome> ResolveAsync(
        AuthorizationActor? actor, Guid ticketId, Guid expectedVersion,
        string? resolutionNote, CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor))
        {
            return TicketLifecycleOutcome.Forbidden;
        }

        if (ticketId == Guid.Empty || expectedVersion == Guid.Empty)
        {
            return TicketLifecycleOutcome.InvalidInput;
        }

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !IsAssigned(actor!, ticket, TicketOperation.ResolveTicket))
        {
            return TicketLifecycleOutcome.NotFound;
        }

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleTechnician(account) || account!.Id != actor!.AccountId)
        {
            return TicketLifecycleOutcome.Forbidden;
        }

        if (ticket.Version != expectedVersion)
        {
            return TicketLifecycleOutcome.Conflict;
        }

        if (!Ticket.CanResolve(ticket.Status, ticket.TechnicianId, actor!.AccountId))
        {
            return TicketLifecycleOutcome.InvalidStatus;
        }

        if (!TicketInputValidator.IsValidResolutionNote(resolutionNote))
        {
            return TicketLifecycleOutcome.InvalidInput;
        }

        var history = ticket.Resolve(account, resolutionNote, timeProvider.GetUtcNow());
        return await store.SaveResolutionAsync(ticket, history, actor!.AccountId, cancellationToken);
    }

    public async Task<TicketStartWorkDetails?> GetStartWorkAsync(
        AuthorizationActor? actor, Guid ticketId,
        CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor) || ticketId == Guid.Empty)
        {
            return null;
        }

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !IsAssigned(actor!, ticket) ||
            !Ticket.CanStartWork(ticket.Status, ticket.TechnicianId, actor!.AccountId))
        {
            return null;
        }

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        return Ticket.IsEligibleTechnician(account) && account!.Id == actor!.AccountId
            ? new TicketStartWorkDetails(ticket.Id, ticket.Title, ticket.Version)
            : null;
    }

    public async Task<TicketLifecycleOutcome> StartWorkAsync(
        AuthorizationActor? actor, Guid ticketId, Guid expectedVersion,
        CancellationToken cancellationToken = default)
    {
        if (!IsTechnician(actor))
        {
            return TicketLifecycleOutcome.Forbidden;
        }

        if (ticketId == Guid.Empty || expectedVersion == Guid.Empty)
        {
            return TicketLifecycleOutcome.InvalidInput;
        }

        var ticket = await store.LoadAsync(ticketId, cancellationToken);
        if (ticket is null || !IsAssigned(actor!, ticket))
        {
            // Do not reveal the existence of another technician's ticket.
            return TicketLifecycleOutcome.NotFound;
        }

        var account = await store.LoadAccountAsync(actor!.AccountId, cancellationToken);
        if (!Ticket.IsEligibleTechnician(account) || account!.Id != actor!.AccountId)
        {
            return TicketLifecycleOutcome.Forbidden;
        }

        if (ticket.Version != expectedVersion)
        {
            return TicketLifecycleOutcome.Conflict;
        }

        if (!Ticket.CanStartWork(ticket.Status, ticket.TechnicianId, actor!.AccountId))
        {
            return TicketLifecycleOutcome.InvalidStatus;
        }

        var history = ticket.StartWork(account, timeProvider.GetUtcNow());
        return await store.SaveStartWorkAsync(
            ticket, history, actor!.AccountId, cancellationToken);
    }
}
