using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketReopeningTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);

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
            ticket.Close(owner, ResolvedAt.AddHours(1));
        }

        return (ticket, owner, technician);
    }

    private static string Snapshot(Ticket ticket) => JsonSerializer.Serialize(ticket);

    private static string PreservedFields(Ticket ticket) => JsonSerializer.Serialize(new
    {
        ticket.Id, ticket.Title, ticket.Description, ticket.Location,
        ticket.Category, ticket.Impact, ticket.Priority, ticket.RequesterId,
        ticket.TechnicianId, ticket.CreatedAtUtc, ticket.ResponseDeadlineUtc,
        ticket.InitialResponseAtUtc, ticket.ResolutionNote, ticket.LatestResolvedAtUtc, ticket.ClosedAtUtc
    });

    private const long WindowTicks = 72L * TimeSpan.TicksPerHour;

    [Theory]
    [InlineData(0L)]
    [InlineData(1L)]
    [InlineData(24L * TimeSpan.TicksPerHour)]
    [InlineData(WindowTicks - 1L)]
    [InlineData(WindowTicks)]
    public void Reopen_ValidPeriod_ShouldResumeAndPreserveHistory(long elapsedTicks)
    {
        var (ticket, owner, technician) = Fixture();
        var before = PreservedFields(ticket);
        var version = ticket.Version;
        var reopenedAt = ResolvedAt.AddTicks(elapsedTicks).ToOffset(TimeSpan.FromHours(3));

        var history = ticket.Reopen(owner, technician, reopenedAt);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(before, PreservedFields(ticket));
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        var entry = Assert.Single(history);
        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(owner.Id, entry.ActorId);
        Assert.Equal("ReopenTicket", entry.OperationType);
        Assert.Equal(reopenedAt.ToUniversalTime(), entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("InProgress", entry.NewValue);
    }

    [Theory]
    [InlineData("negative")]
    [InlineData("expired")]
    [InlineData("missing-timestamp")]
    public void Reopen_InvalidPeriod_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, owner, technician) = Fixture();
        var now = scenario == "negative" ? ResolvedAt.AddTicks(-1) : ResolvedAt.AddHours(72).AddTicks(1);
        if (scenario == "missing-timestamp")
        {
            // Controlled inconsistent snapshot; no product command creates this state.
            typeof(Ticket).GetProperty(nameof(Ticket.LatestResolvedAtUtc))!.SetValue(ticket, null);
            now = ResolvedAt;
        }
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(owner, technician, now); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public void Reopen_UnsupportedState_ShouldRejectWithoutMutation(TicketStatus status)
    {
        var (ticket, owner, technician) = Fixture(status);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(owner, technician, ResolvedAt.AddHours(2)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("other-requester")]
    [InlineData("inactive-owner")]
    [InlineData("technician-role")]
    [InlineData("coordinator-role")]
    [InlineData("empty-id")]
    public void Reopen_IneligibleActor_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, owner, technician) = Fixture();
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
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(actor, technician, ResolvedAt.AddHours(1)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("missing-account")]
    [InlineData("inactive")]
    [InlineData("incorrect-role")]
    [InlineData("different-technician")]
    [InlineData("empty-account-id")]
    [InlineData("unassigned")]
    [InlineData("empty-assignment")]
    public void Reopen_IneligibleAssignee_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, owner, technician) = Fixture();
        UserAccount? assignee = scenario switch
        {
            "missing-account" => null,
            "inactive" => Account(OperationalRoles.Technician, false, technician.Id),
            "incorrect-role" => Account(OperationalRoles.Coordinator, true, technician.Id),
            "different-technician" => Account(OperationalRoles.Technician),
            "empty-account-id" => Account(OperationalRoles.Technician, id: Guid.Empty),
            _ => technician
        };
        // Controlled inconsistent snapshots for defensive domain validation only.
        if (scenario == "unassigned")
            typeof(Ticket).GetProperty(nameof(Ticket.TechnicianId))!.SetValue(ticket, null);
        if (scenario == "empty-assignment")
            typeof(Ticket).GetProperty(nameof(Ticket.TechnicianId))!.SetValue(ticket, Guid.Empty);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(owner, assignee, ResolvedAt.AddHours(1)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void Reopen_SubsequentResolution_ShouldUseNewWindowAndPreserveOriginalResponse()
    {
        var (ticket, owner, technician) = Fixture();
        var deadline = ticket.ResponseDeadlineUtc;
        var initialResponse = ticket.InitialResponseAtUtc;
        var created = ticket.CreatedAtUtc;
        ticket.Reopen(owner, technician, ResolvedAt.AddHours(72));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        var newResolvedAt = ResolvedAt.AddHours(73);
        const string secondNote = "Recurring campus connectivity problem corrected.";
        var resolution = ticket.Resolve(technician, secondNote, newResolvedAt);
        var noteEntry = Assert.Single(resolution, x => x.OperationType == "ResolutionNote");
        Assert.Equal(Note, noteEntry.PreviousValue);
        Assert.Equal(secondNote, noteEntry.NewValue);
        Assert.Equal<DateTimeOffset?>(newResolvedAt, ticket.LatestResolvedAtUtc);
        var before = PreservedFields(ticket);
        ticket.Reopen(owner, technician, newResolvedAt.AddHours(72));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(before, PreservedFields(ticket));
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
        Assert.Equal(initialResponse, ticket.InitialResponseAtUtc);
        Assert.Equal(created, ticket.CreatedAtUtc);
        Assert.Equal(secondNote, ticket.ResolutionNote);
    }

    [Fact]
    public void Reopen_RecoveredAssignment_ShouldResumeWithReplacement()
    {
        var (ticket, owner, technician) = Fixture();
        technician.IsActive = false;
        var replacement = Account(OperationalRoles.Technician);
        ticket.ReassignTechnician(technician, replacement, Guid.NewGuid(), ResolvedAt.AddHours(1));
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        var before = PreservedFields(ticket);
        ticket.Reopen(owner, replacement, ResolvedAt.AddHours(2));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(before, PreservedFields(ticket));
        Assert.Equal<Guid?>(replacement.Id, ticket.TechnicianId);
    }

    [Fact]
    public void Reopen_RepeatedRequest_ShouldRejectWithoutMutation()
    {
        var (ticket, owner, technician) = Fixture();
        ticket.Reopen(owner, technician, ResolvedAt.AddHours(1));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(owner, technician, ResolvedAt.AddHours(2)); });
        Assert.Equal(before, Snapshot(ticket));
    }
}
