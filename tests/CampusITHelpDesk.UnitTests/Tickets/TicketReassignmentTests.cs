using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketReassignmentTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 6, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset AssignedAt =
        CreatedAt.AddHours(1);

    private static readonly DateTimeOffset ReassignedAt =
        CreatedAt.AddHours(8).ToOffset(TimeSpan.FromHours(3));

    private static UserAccount CreateAccount(
        string role = OperationalRoles.Technician,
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

    private static void SetProperty(
        Ticket ticket,
        string propertyName,
        object? value) =>
        typeof(Ticket)
            .GetProperty(propertyName)!
            .SetValue(ticket, value);

    private static (
        Ticket Ticket,
        UserAccount Current,
        Guid ActorId) CreateFixture(
            TicketStatus status,
            bool currentActive = true,
            string currentRole = OperationalRoles.Technician)
    {
        var actorId = Guid.NewGuid();
        var current = CreateAccount();

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Campus network issue",
                "Unable to access the campus network.",
                "Engineering Building",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            Guid.NewGuid(),
            CreatedAt);

        ticket.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.Critical,
            actorId,
            CreatedAt.AddMinutes(15));

        if (status != TicketStatus.Open)
        {
            ticket.AssignTechnician(
                current, actorId, AssignedAt);
        }

        // Synthetic lifecycle fixtures isolate reassignment
        // from future start-work and resolution commands.
        SetProperty(ticket, nameof(Ticket.Status), status);

        if (status is TicketStatus.InProgress
            or TicketStatus.Resolved
            or TicketStatus.Closed)
        {
            SetProperty(
                ticket,
                nameof(Ticket.InitialResponseAtUtc),
                CreatedAt.AddHours(2));
        }

        if (status is TicketStatus.Resolved
            or TicketStatus.Closed)
        {
            SetProperty(
                ticket,
                nameof(Ticket.ResolutionNote),
                "The network configuration was corrected.");

            SetProperty(
                ticket,
                nameof(Ticket.LatestResolvedAtUtc),
                CreatedAt.AddHours(4));
        }

        if (status == TicketStatus.Closed)
        {
            SetProperty(
                ticket,
                nameof(Ticket.ClosedAtUtc),
                CreatedAt.AddHours(5));
        }

        current.IsActive = currentActive;
        current.Role = currentRole;

        return (ticket, current, actorId);
    }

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
            ticket.Status,
            ticket.RequesterId,
            ticket.CreatedAtUtc,
            ticket.ResponseDeadlineUtc,
            ticket.InitialResponseAtUtc,
            ticket.ResolutionNote,
            ticket.LatestResolvedAtUtc,
            ticket.ClosedAtUtc
        });

    [Theory]
    [InlineData(TicketStatus.Assigned, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Assigned, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Assigned, true, OperationalRoles.Requester)]
    [InlineData(TicketStatus.InProgress, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.InProgress, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.InProgress, true, OperationalRoles.Requester)]
    [InlineData(TicketStatus.Resolved, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, false, OperationalRoles.Requester)]
    public void ReassignTechnician_ValidRequest_ShouldReplaceAndAudit(
        TicketStatus status,
        bool currentActive,
        string currentRole)
    {
        var (ticket, current, actorId) =
            CreateFixture(status, currentActive, currentRole);

        var replacement = CreateAccount();
        var preserved = PreservedState(ticket);
        var previousVersion = ticket.Version;

        var history = ticket.ReassignTechnician(
            current, replacement, actorId, ReassignedAt);

        Assert.Equal<Guid?>(
            replacement.Id, ticket.TechnicianId);

        Assert.Equal(preserved, PreservedState(ticket));
        Assert.Equal(status, ticket.Status);

        Assert.Equal(
            CreatedAt.AddMinutes(30),
            ticket.ResponseDeadlineUtc);

        Assert.NotEqual(previousVersion, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);

        var entry = Assert.Single(history);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(actorId, entry.ActorId);
        Assert.Equal("ReassignTechnician", entry.OperationType);
        Assert.Equal(current.Id.ToString(), entry.PreviousValue);
        Assert.Equal(replacement.Id.ToString(), entry.NewValue);

        Assert.Equal(
            ReassignedAt.ToUniversalTime(),
            entry.TimestampUtc);

        Assert.Equal(
            TimeSpan.Zero, entry.TimestampUtc.Offset);
    }

    [Theory]
    [InlineData(TicketStatus.Open, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Closed, false, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Technician)]
    [InlineData(TicketStatus.Resolved, true, OperationalRoles.Requester)]
    [InlineData((TicketStatus)999, false, OperationalRoles.Technician)]
    public void ReassignTechnician_IneligibleLifecycle_ShouldReject(
        TicketStatus status,
        bool currentActive,
        string currentRole)
    {
        var (ticket, current, actorId) =
            CreateFixture(status, currentActive, currentRole);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ReassignTechnician(
                current,
                CreateAccount(),
                actorId,
                ReassignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(null, true, false)]
    [InlineData(OperationalRoles.Technician, false, false)]
    [InlineData(OperationalRoles.Requester, true, false)]
    [InlineData(OperationalRoles.Coordinator, true, false)]
    [InlineData("Unsupported", true, false)]
    [InlineData(OperationalRoles.Technician, true, true)]
    public void ReassignTechnician_InvalidReplacement_ShouldReject(
        string? role,
        bool active,
        bool emptyId)
    {
        var (ticket, current, actorId) =
            CreateFixture(TicketStatus.Assigned);

        var replacement = role is null
            ? null
            : CreateAccount(role, active, emptyId);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ReassignTechnician(
                current,
                replacement,
                actorId,
                ReassignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    public void ReassignTechnician_SameTechnician_ShouldReject(
        TicketStatus status)
    {
        var (ticket, current, actorId) =
            CreateFixture(status);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ReassignTechnician(
                current, current, actorId, ReassignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("mismatched")]
    [InlineData("empty-id")]
    public void ReassignTechnician_InvalidCurrentAssignee_ShouldReject(
        string scenario)
    {
        var (ticket, _, actorId) =
            CreateFixture(TicketStatus.Resolved, false);

        UserAccount? invalidCurrent = scenario switch
        {
            "missing" => null,
            "mismatched" => CreateAccount(active: false),
            "empty-id" => CreateAccount(
                active: false, emptyId: true),
            _ => throw new ArgumentException(nameof(scenario))
        };

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
            ticket.ReassignTechnician(
                invalidCurrent,
                CreateAccount(),
                actorId,
                ReassignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void ReassignTechnician_InvalidActor_ShouldReject()
    {
        var (ticket, current, _) =
            CreateFixture(TicketStatus.Assigned);

        var before = Snapshot(ticket);

        Assert.Throws<ArgumentException>(() =>
            ticket.ReassignTechnician(
                current,
                CreateAccount(),
                Guid.Empty,
                ReassignedAt));

        Assert.Equal(before, Snapshot(ticket));
    }
}
