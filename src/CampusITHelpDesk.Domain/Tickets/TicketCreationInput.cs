namespace CampusITHelpDesk.Domain.Tickets;

public sealed record TicketCreationInput(
    string? Title,
    string? Description,
    string? Location,
    TicketCategory? Category,
    TicketImpact? Impact);
