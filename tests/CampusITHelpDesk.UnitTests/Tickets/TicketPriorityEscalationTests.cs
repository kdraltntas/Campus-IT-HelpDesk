using System.Globalization;
using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketPriorityEscalationTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 13, 9, 0, 0, TimeSpan.Zero);

    private static UserAccount Account(string role = OperationalRoles.Technician, bool emptyId = false) => new()
    {
        Id = emptyId ? Guid.Empty : Guid.NewGuid(),
        UserName = "synthetic-account",
        NormalizedUserName = "SYNTHETIC-ACCOUNT",
        DisplayName = "Synthetic Account",
        PasswordHash = "synthetic-fixture-only",
        Role = role,
        IsActive = true
    };

    private static Ticket CreateTicket(UserAccount owner) => Ticket.Create(
        new TicketCreationInput(
            "Campus network issue",
            "Unable to access the campus network.",
            "Engineering Building",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.MultipleUsers),
        owner.Id, CreatedAt);

    private static (Ticket Ticket, UserAccount Owner, UserAccount Technician, Guid Coordinator) Assigned()
    {
        var owner = Account(OperationalRoles.Requester);
        var technician = Account();
        var coordinator = Guid.NewGuid();
        var ticket = CreateTicket(owner);
        ticket.AssignTechnician(technician, coordinator, CreatedAt.AddMinutes(1));
        return (ticket, owner, technician, coordinator);
    }

    [Theory]
    [InlineData(TicketPriority.Medium, TicketPriority.High, 240, false)]
    [InlineData(TicketPriority.Medium, TicketPriority.Critical, 30, false)]
    [InlineData(TicketPriority.Low, TicketPriority.Critical, 30, false)]
    [InlineData(TicketPriority.Medium, TicketPriority.Critical, 30, true)]
    public void Assigned_UpwardEscalation_ShouldRecalculateAndAudit(
        TicketPriority initial, TicketPriority target, int minutes, bool legacy)
    {
        var (ticket, owner, technician, coordinator) = Assigned();
        if (initial != ticket.Priority)
            ticket.ChangeClassification(ticket.Category, initial, coordinator, CreatedAt.AddMinutes(2));
        if (legacy)
        {
            // Simulate materialization of a stored pre-CR-01 deadline.
            typeof(Ticket).GetProperty(nameof(Ticket.ResponseDeadlineUtc))!
                .SetValue(ticket, CreatedAt.AddHours(24));
        }

        var previousDeadline = ticket.ResponseDeadlineUtc;
        var previousVersion = ticket.Version;
        var category = ticket.Category;
        var impact = ticket.Impact;
        var changedAt = CreatedAt.AddHours(1).ToOffset(TimeSpan.FromHours(3));
        IReadOnlyList<TicketHistoryEntry>? history = null;
        var error = Record.Exception(() =>
        {
            history = ticket.EscalatePriority(technician, target, changedAt);
        });
        Assert.Null(error);
        Assert.NotNull(history);

        var deadline = CreatedAt.AddMinutes(minutes);
        Assert.Equal(target, ticket.Priority);
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
        Assert.Equal(TimeSpan.Zero, ticket.ResponseDeadlineUtc.Offset);
        Assert.Equal(CreatedAt, ticket.CreatedAtUtc);
        Assert.Equal(category, ticket.Category);
        Assert.Equal(impact, ticket.Impact);
        Assert.Equal(owner.Id, ticket.RequesterId);
        Assert.Equal<Guid?>(technician.Id, ticket.TechnicianId);
        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Null(ticket.InitialResponseAtUtc);
        Assert.NotEqual(previousVersion, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        Assert.Equal(2, history!.Count);
        var priorityEntry = Assert.Single(history, e => e.OperationType == "ModifyPriority");
        var deadlineEntry = Assert.Single(history, e => e.OperationType == "ModifyResponseDeadline");
        Assert.Equal(initial.ToString(), priorityEntry.PreviousValue);
        Assert.Equal(target.ToString(), priorityEntry.NewValue);
        Assert.Equal(previousDeadline.ToString("O", CultureInfo.InvariantCulture), deadlineEntry.PreviousValue);
        Assert.Equal(deadline.ToString("O", CultureInfo.InvariantCulture), deadlineEntry.NewValue);
        Assert.NotEqual(priorityEntry.Id, deadlineEntry.Id);
        Assert.All(history, entry =>
        {
            Assert.NotEqual(Guid.Empty, entry.Id);
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(technician.Id, entry.ActorId);
            Assert.Equal(changedAt.ToUniversalTime(), entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        });
        Assert.Equal(minutes == 30 ? TicketResponseOutcome.Overdue : TicketResponseOutcome.AwaitingResponse,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, changedAt));
    }

    [Theory]
    [InlineData(false, TicketResponseOutcome.OnTime)]
    [InlineData(true, TicketResponseOutcome.Late)]
    public void InProgress_UpwardEscalation_ShouldPreserveFirstResponse(
        bool late, TicketResponseOutcome expected)
    {
        var (ticket, _, technician, _) = Assigned();
        var deadline = CreatedAt.AddHours(12);
        var response = late ? deadline.AddTicks(1) : deadline;
        ticket.StartWork(technician, response);
        var version = ticket.Version;
        var category = ticket.Category;
        var changedAt = response.AddMinutes(1);
        IReadOnlyList<TicketHistoryEntry>? history = null;
        var error = Record.Exception(() =>
        {
            history = ticket.EscalatePriority(technician, TicketPriority.Critical, changedAt);
        });
        Assert.Null(error);
        Assert.NotNull(history);

        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal(category, ticket.Category);
        Assert.Equal<Guid?>(technician.Id, ticket.TechnicianId);
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
        Assert.Equal<DateTimeOffset?>(response, ticket.InitialResponseAtUtc);
        Assert.NotEqual(version, ticket.Version);
        Assert.Equal(expected, TicketResponseEvaluator.Evaluate(
            ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, changedAt));
        var entry = Assert.Single(history!);
        Assert.Equal("ModifyPriority", entry.OperationType);
        Assert.Equal("Medium", entry.PreviousValue);
        Assert.Equal("Critical", entry.NewValue);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(technician.Id, entry.ActorId);
        Assert.Equal(changedAt, entry.TimestampUtc);
    }

    [Theory]
    [InlineData("same")]
    [InlineData("downward")]
    [InlineData("unassigned")]
    [InlineData("inactive")]
    [InlineData("requester-role")]
    [InlineData("coordinator-role")]
    [InlineData("empty-id")]
    [InlineData("missing-actor")]
    [InlineData("open")]
    [InlineData("resolved")]
    [InlineData("closed")]
    public void IneligibleEscalation_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, owner, technician, _) = Assigned();
        UserAccount? actor = technician;
        var target = TicketPriority.Critical;
        switch (scenario)
        {
            case "same": target = ticket.Priority; break;
            case "downward": target = TicketPriority.Low; break;
            case "unassigned": actor = Account(); break;
            case "inactive": technician.IsActive = false; break;
            case "requester-role": technician.Role = OperationalRoles.Requester; break;
            case "coordinator-role": technician.Role = OperationalRoles.Coordinator; break;
            case "empty-id": actor = Account(emptyId: true); break;
            case "missing-actor": actor = null; break;
            case "open": ticket = CreateTicket(owner); break;
            case "resolved":
            case "closed":
                ticket.StartWork(technician, CreatedAt.AddMinutes(5));
                ticket.Resolve(technician, "The network issue was fully corrected.", CreatedAt.AddMinutes(10));
                if (scenario == "closed") ticket.Close(owner, CreatedAt.AddMinutes(15));
                break;
            default: throw new ArgumentException(nameof(scenario));
        }

        var before = JsonSerializer.Serialize(ticket);
        Assert.Throws<InvalidOperationException>(() =>
            ticket.EscalatePriority(actor, target, CreatedAt.AddHours(1)));
        Assert.Equal(before, JsonSerializer.Serialize(ticket));
    }

    [Fact]
    public void InvalidPriority_ShouldRejectWithoutMutation()
    {
        var (ticket, _, technician, _) = Assigned();
        var before = JsonSerializer.Serialize(ticket);
        var error = Record.Exception(() =>
        {
            ticket.EscalatePriority(technician, (TicketPriority)999, CreatedAt.AddMinutes(5));
        });
        Assert.Equal(before, JsonSerializer.Serialize(ticket));
        Assert.IsType<ArgumentOutOfRangeException>(error);
    }
}
