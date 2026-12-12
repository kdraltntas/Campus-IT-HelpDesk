using System.Text;

namespace CampusITHelpDesk.Domain.Tickets;

public static class TicketInputValidator
{
    public const int MinimumTitleLength = 5;
    public const int MaximumTitleLength = 100;

    public const int MinimumDescriptionLength = 20;
    public const int MaximumDescriptionLength = 2000;

    public const int MinimumLocationLength = 1;
    public const int MaximumLocationLength = 200;

    public static IReadOnlyList<string> Validate(
        TicketCreationInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        var errors = new List<string>();

        if (!HasValidLength(
                input.Title,
                MinimumTitleLength,
                MaximumTitleLength))
        {
            errors.Add(nameof(TicketCreationInput.Title));
        }

        if (!HasValidLength(
                input.Description,
                MinimumDescriptionLength,
                MaximumDescriptionLength))
        {
            errors.Add(nameof(TicketCreationInput.Description));
        }

        if (!HasValidLength(
                input.Location,
                MinimumLocationLength,
                MaximumLocationLength))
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

    public const int MinimumResolutionNoteLength = 20;

    public static bool IsValidResolutionNote(string? note)
    {
        if (note is null)
        {
            return false;
        }

        var count = 0;
        foreach (var character in note.EnumerateRunes())
        {
            if (!Rune.IsWhiteSpace(character) && ++count >= MinimumResolutionNoteLength)
            {
                return true;
            }
        }

        return false;
    }

    private static bool HasValidLength(
        string? value,
        int minimum,
        int maximum)
    {
        if (value is null)
        {
            return false;
        }

        var length = value.Trim().Length;

        return length >= minimum && length <= maximum;
    }
}
