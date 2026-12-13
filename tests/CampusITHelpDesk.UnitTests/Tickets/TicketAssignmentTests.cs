using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketAssignmentTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 5, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset AssignedAt =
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

    private static UserAccount CreateAccount(
        string role,
        bool active = true,
        bool emptyId = false) =>
        new()
        {
            Id = emptyId ? Guid.Empty : Guid.NewGuid(),
            UserName = "synthetic-account",
            NormalizedUserName = "SYNTHETIC-ACCOUNT",
            DisplayName = "Synthetic Account",
            PasswordHash = "Unit-test-placeholder",
            Role = role,
            IsActive = active
        };

    private static string Snapshot(Ticket ticket) =>
        JsonSerializer.Serialize(ticket);

    private static string PreservedState(Ticket ticket) =>
        JsonSerializer.Serialize(new
        {
            ticket.Id,
            ticket.Title,
            ticket.Description,
            ticket.Location,
            ticket.Category,
            ticket.Impact,
            ticket.Priority,
            ticket.RequesterId,
            ticket.CreatedAtUtc,
            ticket.ResponseDeadlineUtc,
            ticket.InitialResponseAtUtc,
            ticket.ResolutionNote,
            ticket.LatestResolvedAtUtc,
            ticket.ClosedAtUtc
        });

    [Theory]
    [InlineData(TicketStatus.Open, false, true)]
    [InlineData(TicketStatus.Open, true, false)]
    [InlineData(TicketStatus.Assigned, true, false)]
    [InlineData(TicketStatus.InProgress, true, false)]
    [InlineData(TicketStatus.Resolved, true, false)]
    [InlineData(TicketStatus.Closed, true, false)]
    [InlineData((TicketStatus)0, false, false)]
    public void CanAssignTechnician_ShouldRespectLifecycle(
        TicketStatus status,
        bool hasAssignee,
        bool expected)
    {
        Guid? technicianId =
            hasAssignee ? Guid.NewGuid() : null;

        Assert.Equal(
            expected,
            Ticket.CanAssignTechnician(status, technicianId));
    }

    [Theory]
    [InlineData(OperationalRoles.Technician, true, false, true)]
    [InlineData(OperationalRoles.Technician, false, false, false)]
    [InlineData(OperationalRoles.Requester, true, false, false)]
    [InlineData(OperationalRoles.Coordinator, true, false, false)]
    [InlineData("Unsupported", true, false, false)]
    [InlineData(null, true, false, false)]
    [InlineData(OperationalRoles.Technician, true, true, false)]
    public void IsEligibleTechnician_ShouldRespectAccountState(
        string? role,
        bool active,
        bool emptyId,
        bool expected)
    {
        var account = role is null
            ? null
            : CreateAccount(role, active, emptyId);

        Assert.Equal(
            expected,
            Ticket.IsEligibleTechnician(account));
    }

    [Fact]
    public void AssignTechnician_ValidRequest_ShouldAssignAndAudit()
    {
        var ticket = CreateTicket();
        var actorId = Guid.NewGuid();
        var technician = CreateAccount(OperationalRoles.Technician);

        // Assignment must also preserve non-default classification.
        ticket.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.Critical,
            actorId,
            CreatedAt.AddMinutes(15));

        var preserved = PreservedState(ticket);
        var version = ticket.Version;

        var history = ticket.AssignTechnician(
            technician, actorId, AssignedAt);

        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Equal<Guid?>(technician.Id, ticket.TechnicianId);
        Assert.Equal(preserved, PreservedState(ticket));
        Assert.Equal(CreatedAt.AddMinutes(30), ticket.ResponseDeadlineUtc);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);

        Assert.Equal(2, history.Count);

        var assignment = Assert.Single(
            history, x => x.OperationType == "AssignTechnician");

        var status = Assert.Single(
            history, x => x.OperationType == "ChangeStatus");

        Assert.Null(assignment.PreviousValue);
        Assert.Equal(technician.Id.ToString(), assignment.NewValue);

        Assert.Equal("Open", status.PreviousValue);
        Assert.Equal("Assigned", status.NewValue);

        Assert.NotEqual(assignment.Id, status.Id);

        Assert.All(history, entry =>
        {
            Assert.NotEqual(Guid.Empty, entry.Id);
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(actorId, entry.ActorId);
            Assert.Equal(
                AssignedAt.ToUniversalTime(),
                entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        });
    }

    [Theory]
    [InlineData(OperationalRoles.Technician, false, false)]
    [InlineData(OperationalRoles.Requester, true, false)]
    [InlineData(OperationalRoles.Coordinator, true, false)]
    [InlineData("Unsupported", true, false)]
    [InlineData(null, true, false)]
    [InlineData(OperationalRoles.Technician, true, true)]
    public void AssignTechnician_InvalidTechnician_ShouldPreserveTicket(
        string? role,
        bool active,
        bool emptyId)
    {
        var ticket = CreateTicket();
        var before = Snapshot(ticket);

        var account = role is null
            ? null
            : CreateAccount(role, active, emptyId);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.AssignTechnician(
                account, Guid.NewGuid(), AssignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void AssignTechnician_InvalidActor_ShouldPreserveTicket()
    {
        var ticket = CreateTicket();
        var technician = CreateAccount(OperationalRoles.Technician);
        var before = Snapshot(ticket);

        Assert.Throws<ArgumentException>(() =>
            ticket.AssignTechnician(
                technician, Guid.Empty, AssignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void AssignTechnician_SecondAssignment_ShouldBeRejected(
        bool sameTechnician)
    {
        var ticket = CreateTicket();
        var actorId = Guid.NewGuid();
        var first = CreateAccount(OperationalRoles.Technician);

        var second = sameTechnician
            ? first
            : CreateAccount(OperationalRoles.Technician);

        ticket.AssignTechnician(first, actorId, AssignedAt);

        Assert.Equal(TicketStatus.Assigned, ticket.Status);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.AssignTechnician(
                second, actorId, AssignedAt.AddMinutes(1)));

        Assert.Equal(before, Snapshot(ticket));
        Assert.Equal<Guid?>(first.Id, ticket.TechnicianId);
    }
}
