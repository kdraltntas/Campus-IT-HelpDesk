using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketCreationTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 9, 12, 0, 0, TimeSpan.FromHours(3));

    private static TicketCreationInput ValidInput() =>
        new(
            "  Network issue  ",
            "  Unable to connect to the campus network.  ",
            "  Engineering Building  ",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.TeachingOrServiceDisruption);

    [Fact]
    public void Create_ValidInput_ShouldInitializeTicket()
    {
        var requesterId = Guid.NewGuid();

        var ticket = Ticket.Create(
            ValidInput(), requesterId, CreatedAt);

        Assert.NotEqual(Guid.Empty, ticket.Id);
        Assert.Equal("Network issue", ticket.Title);
        Assert.Equal(
            "Unable to connect to the campus network.",
            ticket.Description);
        Assert.Equal("Engineering Building", ticket.Location);

        Assert.Equal(
            TicketCategory.NetworkAndConnectivity, ticket.Category);

        Assert.Equal(
            TicketImpact.TeachingOrServiceDisruption, ticket.Impact);

        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(requesterId, ticket.RequesterId);

        Assert.Null(ticket.TechnicianId);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.Null(ticket.ResolutionNote);
        Assert.Null(ticket.LatestResolvedAtUtc);
        Assert.Null(ticket.ClosedAtUtc);

        Assert.Equal(TimeSpan.Zero, ticket.CreatedAtUtc.Offset);
        Assert.Equal(CreatedAt.ToUniversalTime(), ticket.CreatedAtUtc);
        Assert.Equal(
            ticket.CreatedAtUtc.AddHours(24),
            ticket.ResponseDeadlineUtc);

        Assert.NotEqual(Guid.Empty, ticket.Version);
    }

    [Fact]
    public void Create_MultipleTickets_ShouldGenerateUniqueIdentifiers()
    {
        var requesterId = Guid.NewGuid();

        var first = Ticket.Create(
            ValidInput(), requesterId, CreatedAt);

        var second = Ticket.Create(
            ValidInput(), requesterId, CreatedAt);

        Assert.NotEqual(first.Id, second.Id);
        Assert.NotEqual(first.Version, second.Version);
    }

    [Fact]
    public void Create_InvalidInput_ShouldReject()
    {
        var input = ValidInput() with { Title = "x" };

        Assert.Throws<ArgumentException>(
            () => Ticket.Create(input, Guid.NewGuid(), CreatedAt));
    }

    [Fact]
    public void Create_EmptyRequesterIdentifier_ShouldReject()
    {
        Assert.Throws<ArgumentException>(
            () => Ticket.Create(ValidInput(), Guid.Empty, CreatedAt));
    }

    [Fact]
    public void ForCreation_ShouldRecordTicketAndActor()
    {
        var ticket = Ticket.Create(
            ValidInput(), Guid.NewGuid(), CreatedAt);

        var entry = TicketHistoryEntry.ForCreation(ticket);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(ticket.RequesterId, entry.ActorId);
        Assert.Equal("CreateTicket", entry.OperationType);
        Assert.Equal(ticket.CreatedAtUtc, entry.TimestampUtc);
        Assert.Null(entry.PreviousValue);
        Assert.Equal("Open", entry.NewValue);
    }
}
