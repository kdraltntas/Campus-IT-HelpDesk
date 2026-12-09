namespace CampusITHelpDesk.Domain.Tickets;

public static class TicketInputValidator
{
    public static IReadOnlyList<string> Validate(
        TicketCreationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<string>();

        if (input.Title is null ||
            input.Title.Trim().Length is < 5 or > 100)
        {
            errors.Add(nameof(TicketCreationInput.Title));
        }

        if (input.Description is null ||
            input.Description.Trim().Length is < 20 or > 2000)
        {
            errors.Add(nameof(TicketCreationInput.Description));
        }

        if (input.Location is null ||
            input.Location.Trim().Length is < 1 or > 200)
        {
            errors.Add(nameof(TicketCreationInput.Location));
        }

        if (!input.Category.HasValue ||
            !Enum.IsDefined(input.Category.Value))
        {
            errors.Add(nameof(TicketCreationInput.Category));
        }

        if (!input.Impact.HasValue ||
            !Enum.IsDefined(input.Impact.Value))
        {
            errors.Add(nameof(TicketCreationInput.Impact));
        }

        return errors;
    }
}
