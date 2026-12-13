using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketClassificationTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ChangedAt =
        CreatedAt.AddHours(2).ToOffset(TimeSpan.FromHours(3));

    private static Ticket CreateTicket() =>
        Ticket.Create(
            new TicketCreationInput(
                "Campus network issue",
                "Unable to access the campus network.",
                "Engineering Building",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            Guid.NewGuid(),
            CreatedAt);

    [Theory]
    [InlineData(TicketStatus.Open, true)]
    [InlineData(TicketStatus.Assigned, true)]
    [InlineData(TicketStatus.InProgress, true)]
    [InlineData(TicketStatus.Resolved, false)]
    [InlineData(TicketStatus.Closed, false)]
    [InlineData((TicketStatus)0, false)]
    public void CanChangeClassification_ShouldRespectLifecycle(
        TicketStatus status,
        bool expected)
    {
        Assert.Equal(
            expected,
            Ticket.CanChangeClassification(status));
    }

    [Theory]
    [InlineData(TicketCategory.HardwareAndPeripherals)]
    [InlineData(TicketCategory.SoftwareAndLicensing)]
    [InlineData(TicketCategory.AccountAndAccess)]
    [InlineData(TicketCategory.ClassroomAndAvSystems)]
    [InlineData(TicketCategory.OtherAndGeneral)]
    public void ChangeClassification_ValidCategory_ShouldUpdateAndAudit(
        TicketCategory category)
    {
        var ticket = CreateTicket();
        var actorId = Guid.NewGuid();
        var version = ticket.Version;
        var deadline = ticket.ResponseDeadlineUtc;

        var entries = ticket.ChangeClassification(
            category, ticket.Priority, actorId, ChangedAt);

        Assert.Equal(category, ticket.Category);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);

        var entry = Assert.Single(entries);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(actorId, entry.ActorId);
        Assert.Equal("ModifyCategory", entry.OperationType);
        Assert.Equal(
            TicketCategory.NetworkAndConnectivity.ToString(),
            entry.PreviousValue);
        Assert.Equal(category.ToString(), entry.NewValue);
        Assert.Equal(ChangedAt.ToUniversalTime(), entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
    }

    [Theory]
    [InlineData(TicketPriority.Low, 1440)]
    [InlineData(TicketPriority.High, 240)]
    [InlineData(TicketPriority.Critical, 30)]
    public void ChangeClassification_ValidPriority_ShouldUpdateAndAudit(
        TicketPriority priority, int expectedMinutes)
    {
        var ticket = CreateTicket();
        var actorId = Guid.NewGuid();
        var version = ticket.Version;
        var deadline = ticket.ResponseDeadlineUtc;

        var entries = ticket.ChangeClassification(
            ticket.Category, priority, actorId, ChangedAt);

        Assert.Equal(priority, ticket.Priority);
        Assert.Equal(
            TicketCategory.NetworkAndConnectivity,
            ticket.Category);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(CreatedAt.AddMinutes(expectedMinutes), ticket.ResponseDeadlineUtc);
        Assert.Equal(TicketImpact.MultipleUsers, ticket.Impact);
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);

        Assert.Equal(2, entries.Count);
        var entry = Assert.Single(entries, x => x.OperationType == "ModifyPriority");
        var deadlineEntry = Assert.Single(entries, x => x.OperationType == "ModifyResponseDeadline");
        Assert.NotEqual(Guid.Empty, deadlineEntry.Id);
        Assert.NotEqual(entry.Id, deadlineEntry.Id);
        Assert.Equal(ticket.Id, deadlineEntry.TicketId);
        Assert.Equal(actorId, deadlineEntry.ActorId);
        Assert.Equal(ChangedAt.ToUniversalTime(), deadlineEntry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, deadlineEntry.TimestampUtc.Offset);
        Assert.Equal(deadline.ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadlineEntry.PreviousValue);
        Assert.Equal(CreatedAt.AddMinutes(expectedMinutes).ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadlineEntry.NewValue);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(actorId, entry.ActorId);
        Assert.Equal("ModifyPriority", entry.OperationType);
        Assert.Equal("Medium", entry.PreviousValue);
        Assert.Equal(priority.ToString(), entry.NewValue);
        Assert.Equal(ChangedAt.ToUniversalTime(), entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
    }

    [Fact]
    public void ChangeClassification_BothValues_ShouldPreserveTicketState()
    {
        var ticket = CreateTicket();
        var actorId = Guid.NewGuid();
        var owner = ticket.RequesterId;
        var version = ticket.Version;

        var entries = ticket.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.Critical,
            actorId,
            ChangedAt);

        Assert.Equal(TicketCategory.AccountAndAccess, ticket.Category);
        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(owner, ticket.RequesterId);
        Assert.Equal("Campus network issue", ticket.Title);
        Assert.Equal(
            "Unable to access the campus network.",
            ticket.Description);
        Assert.Equal("Engineering Building", ticket.Location);
        Assert.Equal(TicketImpact.MultipleUsers, ticket.Impact);
        Assert.Equal(CreatedAt, ticket.CreatedAtUtc);
        Assert.Equal(
            CreatedAt.AddMinutes(30),
            ticket.ResponseDeadlineUtc);

        Assert.Null(ticket.TechnicianId);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.Null(ticket.ResolutionNote);
        Assert.Null(ticket.LatestResolvedAtUtc);
        Assert.Null(ticket.ClosedAtUtc);
        Assert.NotEqual(version, ticket.Version);

        Assert.Equal(3, entries.Count);
        var deadlineEntry = Assert.Single(entries, x => x.OperationType == "ModifyResponseDeadline");
        Assert.Equal(CreatedAt.AddHours(12).ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadlineEntry.PreviousValue);
        Assert.Equal(CreatedAt.AddMinutes(30).ToString("O", System.Globalization.CultureInfo.InvariantCulture), deadlineEntry.NewValue);

        var categoryEntry = Assert.Single(
            entries, x => x.OperationType == "ModifyCategory");

        var priorityEntry = Assert.Single(
            entries, x => x.OperationType == "ModifyPriority");

        Assert.NotEqual(categoryEntry.Id, priorityEntry.Id);

        Assert.Equal("NetworkAndConnectivity", categoryEntry.PreviousValue);
        Assert.Equal("AccountAndAccess", categoryEntry.NewValue);
        Assert.Equal("Medium", priorityEntry.PreviousValue);
        Assert.Equal("Critical", priorityEntry.NewValue);

        Assert.All(entries, entry =>
        {
            Assert.NotEqual(Guid.Empty, entry.Id);
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(actorId, entry.ActorId);
            Assert.Equal(
                ChangedAt.ToUniversalTime(),
                entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        });
    }

    [Theory]
    [InlineData((TicketCategory)0, TicketPriority.High)]
    [InlineData(TicketCategory.AccountAndAccess, (TicketPriority)0)]
    public void ChangeClassification_InvalidValue_ShouldPreserveTicket(
        TicketCategory category,
        TicketPriority priority)
    {
        var ticket = CreateTicket();
        var version = ticket.Version;
        var deadline = ticket.ResponseDeadlineUtc;

        Assert.Throws<ArgumentOutOfRangeException>(() =>
            ticket.ChangeClassification(
                category, priority, Guid.NewGuid(), ChangedAt));

        Assert.Equal(
            TicketCategory.NetworkAndConnectivity,
            ticket.Category);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(TicketStatus.Open, ticket.Status);
        Assert.Equal(version, ticket.Version);
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
    }

    [Fact]
    public void ChangeClassification_UnchangedValues_ShouldNotCreateHistory()
    {
        var ticket = CreateTicket();
        var version = ticket.Version;

        var entries = ticket.ChangeClassification(
            ticket.Category,
            ticket.Priority,
            Guid.NewGuid(),
            ChangedAt);

        Assert.Empty(entries);
        Assert.Equal(version, ticket.Version);
        Assert.Equal(
            CreatedAt.AddHours(12),
            ticket.ResponseDeadlineUtc);
    }
}
