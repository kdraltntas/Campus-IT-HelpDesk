using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketAutoClosureTests
{
    private static readonly DateTimeOffset CreatedAt = new(2026, 12, 10, 9, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset ResolvedAt = CreatedAt.AddHours(3);
    private const long WindowTicks = 72L * TimeSpan.TicksPerHour;
    private const string Note = "Campus network connectivity restored.";

    private static UserAccount Account(string role) => new()
    {
        Id = Guid.NewGuid(),
        UserName = "synthetic-account",
        NormalizedUserName = "SYNTHETIC-ACCOUNT",
        DisplayName = "Synthetic Account",
        PasswordHash = "Unit-test-placeholder",
        Role = role,
        IsActive = true
    };

    private static (Ticket Ticket, UserAccount Owner, UserAccount Technician) Fixture(TicketStatus status = TicketStatus.Resolved)
    {
        var owner = Account(OperationalRoles.Requester);
        var technician = Account(OperationalRoles.Technician);
        var ticket = Ticket.Create(new TicketCreationInput(
            "Campus network issue", "Unable to access the campus network.", "Engineering Building",
            TicketCategory.NetworkAndConnectivity, TicketImpact.MultipleUsers), owner.Id, CreatedAt);
        if (status != TicketStatus.Open)
            ticket.AssignTechnician(technician, Guid.NewGuid(), CreatedAt.AddHours(1));
        if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
            ticket.StartWork(technician, CreatedAt.AddHours(2));
        if (status is TicketStatus.Resolved or TicketStatus.Closed)
            ticket.Resolve(technician, Note, ResolvedAt);
        if (status == TicketStatus.Closed)
            ticket.Close(owner, ResolvedAt.AddHours(1));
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
    [InlineData(-1L, false)]
    [InlineData(0L, false)]
    [InlineData(48L * TimeSpan.TicksPerHour, false)]
    [InlineData(WindowTicks - 1L, false)]
    [InlineData(WindowTicks, false)]
    [InlineData(WindowTicks + 1L, true)]
    [InlineData(96L * TimeSpan.TicksPerHour, true)]
    public void Eligibility_ShouldUseStrictElapsedUtcBoundary(long elapsedTicks, bool eligible)
    {
        var (ticket, _, _) = Fixture();
        var now = ResolvedAt.AddTicks(elapsedTicks).ToOffset(TimeSpan.FromHours(3));
        var before = Snapshot(ticket);
        Assert.Equal(eligible, Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now));
        if (!eligible)
            Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Closed)]
    public void NonResolvedStatus_ShouldRejectWithoutMutation(TicketStatus status)
    {
        var (ticket, _, _) = Fixture(status);
        // Synthetic persisted timestamp isolates the lifecycle guard.
        typeof(Ticket).GetProperty(nameof(Ticket.LatestResolvedAtUtc))!.SetValue(ticket, ResolvedAt);
        var now = ResolvedAt.AddHours(96);
        var before = Snapshot(ticket);
        Assert.False(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now));
        Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void MissingResolution_ShouldRejectWithoutMutation()
    {
        var (ticket, _, _) = Fixture();
        typeof(Ticket).GetProperty(nameof(Ticket.LatestResolvedAtUtc))!.SetValue(ticket, null);
        var before = Snapshot(ticket);
        var now = ResolvedAt.AddHours(96);
        Assert.False(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now));
        Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(WindowTicks + 1L, false)]
    [InlineData(96L * TimeSpan.TicksPerHour, true)]
    public void EligibleResolved_ShouldCloseWithSystemAuditAndPreservedData(long elapsedTicks, bool inactiveAccounts)
    {
        var (ticket, owner, technician) = Fixture();
        if (inactiveAccounts) { owner.IsActive = false; technician.IsActive = false; }
        var before = PreservedFields(ticket);
        var version = ticket.Version;
        var now = ResolvedAt.AddTicks(elapsedTicks).ToOffset(TimeSpan.FromHours(3));
        IReadOnlyList<TicketHistoryEntry>? history = null;
        var error = Record.Exception(() => { history = ticket.AutoClose(now); });
        Assert.Null(error);
        Assert.NotNull(history);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal<DateTimeOffset?>(now.ToUniversalTime(), ticket.ClosedAtUtc);
        Assert.Equal(TimeSpan.Zero, ticket.ClosedAtUtc!.Value.Offset);
        Assert.NotEqual(version, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        Assert.Equal(before, PreservedFields(ticket));
        var entry = Assert.Single(history!);
        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal<Guid?>(null, entry.ActorId);
        Assert.Equal("AutoCloseTicket", entry.OperationType);
        Assert.Equal(now.ToUniversalTime(), entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Resolved", entry.PreviousValue);
        Assert.Equal("Closed", entry.NewValue);
    }

    [Fact]
    public void NewResolution_ShouldRestartWindow()
    {
        var (ticket, owner, technician) = Fixture();
        ticket.Reopen(owner, technician, ResolvedAt.AddHours(72));
        var secondResolution = ResolvedAt.AddHours(73);
        ticket.Resolve(technician, "Recurring campus network problem corrected.", secondResolution);
        var now = secondResolution.AddHours(72);
        var before = Snapshot(ticket);
        Assert.False(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now));
        Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now); });
        Assert.Equal(before, Snapshot(ticket));
        Assert.True(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now.AddTicks(1)));
        var history = ticket.AutoClose(now.AddTicks(1));
        Assert.Single(history);
        Assert.Equal<DateTimeOffset?>(secondResolution, ticket.LatestResolvedAtUtc);
    }

    [Fact]
    public void RepeatedAutomaticClosure_ShouldRejectWithoutAdditionalMutation()
    {
        var (ticket, owner, technician) = Fixture();
        var now = ResolvedAt.AddHours(96);
        IReadOnlyList<TicketHistoryEntry>? history = null;
        var error = Record.Exception(() => { history = ticket.AutoClose(now); });
        Assert.Null(error);
        Assert.Single(history!);
        var before = Snapshot(ticket);
        Assert.False(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now.AddHours(1)));
        Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now.AddHours(1)); });
        Assert.Throws<InvalidOperationException>(() => { ticket.Close(owner, now.AddHours(1)); });
        Assert.Throws<InvalidOperationException>(() => { ticket.Reopen(owner, technician, now.AddHours(1)); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void ExactBoundary_ShouldStillPermitOwnerReopening()
    {
        var (ticket, owner, technician) = Fixture();
        var now = ResolvedAt.AddHours(72);
        Assert.False(Ticket.CanAutoClose(ticket.Status, ticket.LatestResolvedAtUtc, now));
        Assert.Throws<InvalidOperationException>(() => { ticket.AutoClose(now); });
        Assert.Single(ticket.Reopen(owner, technician, now));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
    }

    [Fact]
    public void OwnerClosureAfterWindow_ShouldRemainPermittedUntilSystemClosure()
    {
        var (ticket, owner, _) = Fixture();
        var history = ticket.Close(owner, ResolvedAt.AddHours(73));
        var entry = Assert.Single(history);
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        Assert.Equal<Guid?>(owner.Id, entry.ActorId);
        Assert.Equal("CloseTicket", entry.OperationType);
    }
}
