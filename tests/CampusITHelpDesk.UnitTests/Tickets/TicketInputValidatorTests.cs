using CampusITHelpDesk.Domain.Tickets;
using Xunit;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketInputValidatorTests
{
    private static TicketCreationInput ValidInput() =>
        new(
            "Network issue",
            "Unable to connect to the campus network.",
            "Engineering Building",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.Individual);

    private static TicketCreationInput WithText(
        string field,
        string? value)
    {
        var input = ValidInput();

        return field switch
        {
            nameof(TicketCreationInput.Title) =>
                input with { Title = value },

            nameof(TicketCreationInput.Description) =>
                input with { Description = value },

            nameof(TicketCreationInput.Location) =>
                input with { Location = value },

            _ => throw new ArgumentOutOfRangeException(
                nameof(field))
        };
    }

    [Theory]
    [InlineData("Title", 4)]
    [InlineData("Title", 101)]
    [InlineData("Description", 19)]
    [InlineData("Description", 2001)]
    [InlineData("Location", 0)]
    [InlineData("Location", 201)]
    public void Validate_InvalidTextLength_ShouldReject(
        string field,
        int length)
    {
        var input = WithText(
            field, " \t" + new string('x', length) + "\r\n ");

        var errors = TicketInputValidator.Validate(input);

        Assert.Contains(field, errors);
    }

    [Theory]
    [InlineData("Title", 5)]
    [InlineData("Title", 100)]
    [InlineData("Description", 20)]
    [InlineData("Description", 2000)]
    [InlineData("Location", 1)]
    [InlineData("Location", 200)]
    public void Validate_ValidTextBoundary_ShouldAccept(
        string field,
        int length)
    {
        var input = WithText(
            field, " \t" + new string('x', length) + "\r\n ");

        var errors = TicketInputValidator.Validate(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData("Title", null)]
    [InlineData("Title", "")]
    [InlineData("Title", " \t\r\n")]
    [InlineData("Description", null)]
    [InlineData("Description", "")]
    [InlineData("Description", " \t\r\n")]
    [InlineData("Location", null)]
    [InlineData("Location", "")]
    [InlineData("Location", " \t\r\n")]
    public void Validate_InvalidMandatoryText_ShouldReject(
        string field,
        string? value)
    {
        var input = WithText(field, value);

        var errors = TicketInputValidator.Validate(input);

        Assert.Contains(field, errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(999)]
    public void Validate_InvalidCategory_ShouldReject(
        int? value)
    {
        var input = ValidInput() with
        {
            Category = value.HasValue
                ? (TicketCategory)value.Value
                : null
        };

        var errors = TicketInputValidator.Validate(input);

        Assert.Contains(
            nameof(TicketCreationInput.Category), errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(999)]
    public void Validate_InvalidImpact_ShouldReject(
        int? value)
    {
        var input = ValidInput() with
        {
            Impact = value.HasValue
                ? (TicketImpact)value.Value
                : null
        };

        var errors = TicketInputValidator.Validate(input);

        Assert.Contains(
            nameof(TicketCreationInput.Impact), errors);
    }

    [Theory]
    [InlineData(TicketCategory.NetworkAndConnectivity)]
    [InlineData(TicketCategory.HardwareAndPeripherals)]
    [InlineData(TicketCategory.SoftwareAndLicensing)]
    [InlineData(TicketCategory.AccountAndAccess)]
    [InlineData(TicketCategory.ClassroomAndAvSystems)]
    [InlineData(TicketCategory.OtherAndGeneral)]
    public void Validate_SupportedCategory_ShouldAccept(
        TicketCategory category)
    {
        var input = ValidInput() with { Category = category };

        var errors = TicketInputValidator.Validate(input);

        Assert.Empty(errors);
    }

    [Theory]
    [InlineData(TicketImpact.Individual)]
    [InlineData(TicketImpact.MultipleUsers)]
    [InlineData(TicketImpact.TeachingOrServiceDisruption)]
    public void Validate_SupportedImpact_ShouldAccept(
        TicketImpact impact)
    {
        var input = ValidInput() with { Impact = impact };

        var errors = TicketInputValidator.Validate(input);

        Assert.Empty(errors);
    }

    [Fact]
    public void Validate_InvalidMultipleFields_ShouldRejectAll()
    {
        var input = new TicketCreationInput(
            null, null, null, null, null);

        var errors = TicketInputValidator.Validate(input);

        Assert.Contains(nameof(TicketCreationInput.Title), errors);
        Assert.Contains(nameof(TicketCreationInput.Description), errors);
        Assert.Contains(nameof(TicketCreationInput.Location), errors);
        Assert.Contains(nameof(TicketCreationInput.Category), errors);
        Assert.Contains(nameof(TicketCreationInput.Impact), errors);
        Assert.Equal(5, errors.Count);
    }
}
