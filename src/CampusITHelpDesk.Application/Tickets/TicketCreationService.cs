using CampusITHelpDesk.Application.Authorization;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Application.Tickets;

public sealed record TicketCreationResult(
    Guid? TicketId,
    bool IsForbidden,
    IReadOnlyList<string> InvalidFields);

public sealed class TicketCreationService(
    ITicketCreationStore store,
    TimeProvider timeProvider)
{
    public async Task<TicketCreationResult> CreateAsync(
        AuthorizationActor? actor,
        TicketCreationInput input,
        CancellationToken cancellationToken = default)
    {
        if (!TicketAuthorization.IsAllowed(
                actor, TicketOperation.CreateTicket))
        {
            return new TicketCreationResult(
                null, true, Array.Empty<string>());
        }

        var errors = TicketInputValidator.Validate(input);

        if (errors.Count != 0)
        {
            return new TicketCreationResult(
                null, false, errors);
        }

        var ticket = Ticket.Create(
            input,
            actor!.AccountId,
            timeProvider.GetUtcNow());

        await store.SaveCreatedAsync(
            ticket, cancellationToken);

        return new TicketCreationResult(
            ticket.Id, false, Array.Empty<string>());
    }
}
