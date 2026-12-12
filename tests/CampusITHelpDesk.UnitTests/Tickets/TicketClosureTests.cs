using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketClosureTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 9, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ResolvedAt = CreatedAt.AddHours(3);
    private const string Note = "Campus network connectivity restored.";

    private static UserAccount Account(
        string role = OperationalRoles.Requester,
        bool active = true,
        Guid? id = null) => new()
        {
            Id = id ?? Guid.NewGuid(),
            UserName = "synthetic-account",
            NormalizedUserName = "SYNTHETIC-ACCOUNT",
            DisplayName = "Synthetic Account",
            PasswordHash = "Unit-test-placeholder",
            Role = role,
            IsActive = active
        };

    private static (Ticket Ticket, UserAccount Owner, UserAccount Technician) Fixture(
        TicketStatus status = TicketStatus.Resolved)
    {
        var owner = Account();
        var technician = Account(OperationalRoles.Technician);
        var ticket = Ticket.Create(new TicketCreationInput(
            "Campus network issue",
            "Unable to access the campus network.",
            "Engineering Building",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.MultipleUsers), owner.Id, CreatedAt);

        if (status != TicketStatus.Open)
            ticket.AssignTechnician(technician, Guid.NewGuid(), CreatedAt.AddHours(1));

        if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
            ticket.StartWork(technician, CreatedAt.AddHours(2));

        if (status is TicketStatus.Resolved or TicketStatus.Closed)
            ticket.Resolve(technician, Note, ResolvedAt);

        if (status == TicketStatus.Closed)
        {
            // Synthetic Closed state isolates rejection of an already closed ticket.
            // The terminal-state test below uses an actual successful Close command.
            typeof(Ticket).GetProperty(nameof(Ticket.Status))!.SetValue(ticket, TicketStatus.Closed);
            typeof(Ticket).GetProperty(nameof(Ticket.ClosedAtUtc))!.SetValue(ticket, ResolvedAt.AddHours(1));
        }

        return (ticket, owner, technician);
    }

    private static string Snapshot(Ticket ticket) => JsonSerializer.Serialize(ticket);

    private static string PreservedFields(Ticket ticket) => JsonSerializer.Serialize(new
    {
        ticket.Id, ticket.Title, ticket.Description, ticket.Location,
        ticket.Category, ticket.Impact, ticket.Priority, ticket.RequesterId,
        ticket.TechnicianId, ticket.CreatedAtUtc, ticket.ResponseDeadlineUtc,
        ticket.InitialResponseAtUtc, ticket.ResolutionNote, ticket.LatestResolvedAtUtc
    });

    [Theory]
    [InlineData(1)]
    [InlineData(73)]
    public void Close_OwnerConfirmation_ShouldCloseAndPreserveResolution(int hoursAfterResolution)
    {
        var (ticket, owner, _) = Fixture();
        var before = PreservedFields(ticket);
        var version = ticket.Version;
        var closedAt = ResolvedAt.AddHours(hoursAfterResolution).ToOffset(TimeSpan.FromHours(3));

        var history = ticket.Close(owner, closedAt);

        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal<DateTimeOffset?>(closedAt.ToUniversalTime(), ticket.ClosedAtUtc);
        Assert.Equal(TimeSpan.Zero, ticket.ClosedAtUtc!.Value.Offset);
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        Assert.Equal(before, PreservedFields(ticket));
        var entry = Assert.Single(history);
        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(owner.Id, entry.ActorId);
        Assert.Equal("CloseTicket", entry.OperationType);
        Assert.Equal(closedAt.ToUniversalTime(), entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("Closed", entry.NewValue);
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public void Close_UnsupportedState_ShouldRejectWithoutMutation(TicketStatus status)
    {
        var (ticket, owner, _) = Fixture(status);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Close(owner, ResolvedAt.AddHours(2)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("other-requester")]
    [InlineData("inactive-owner")]
    [InlineData("technician-role")]
    [InlineData("coordinator-role")]
    [InlineData("empty-id")]
    public void Close_IneligibleActor_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, owner, _) = Fixture();
        UserAccount? actor = scenario switch
        {
            "missing" => null,
            "other-requester" => Account(),
            "inactive-owner" => Account(active: false, id: owner.Id),
            "technician-role" => Account(OperationalRoles.Technician, id: owner.Id),
            "coordinator-role" => Account(OperationalRoles.Coordinator, id: owner.Id),
            "empty-id" => Account(id: Guid.Empty),
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Close(actor, ResolvedAt.AddHours(1)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void Close_ClosedTicket_ShouldRejectAllCurrentlyImplementedMutations()
    {
        var (ticket, owner, technician) = Fixture();
        var closedAt = ResolvedAt.AddHours(1);
        ticket.Close(owner, closedAt);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        var before = Snapshot(ticket);
        var later = closedAt.AddHours(1);
        var replacement = Account(OperationalRoles.Technician);
        var coordinatorId = Guid.NewGuid();

        Assert.Throws<InvalidOperationException>(() => { ticket.Close(owner, later); });
        Assert.Throws<InvalidOperationException>(() => { ticket.AssignTechnician(replacement, coordinatorId, later); });
        Assert.Throws<InvalidOperationException>(() => { ticket.StartWork(technician, later); });
        Assert.Throws<InvalidOperationException>(() => { ticket.Resolve(technician, Note, later); });
        Assert.Throws<InvalidOperationException>(() => { ticket.ChangeClassification(TicketCategory.AccountAndAccess, TicketPriority.High, coordinatorId, later); });
        technician.IsActive = false;
        Assert.Throws<InvalidOperationException>(() => { ticket.ReassignTechnician(technician, replacement, coordinatorId, later); });
        Assert.Equal(before, Snapshot(ticket));
        Assert.Equal<DateTimeOffset?>(closedAt, ticket.ClosedAtUtc);
        // Actual reopening rejection will be tested with CIHD-33.
    }
}
