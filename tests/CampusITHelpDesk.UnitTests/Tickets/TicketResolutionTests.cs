using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketResolutionTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 8, 9, 0, 0, TimeSpan.Zero);

    private static readonly DateTimeOffset ResolvedAt =
        CreatedAt.AddHours(3).ToOffset(TimeSpan.FromHours(3));

    private const string ValidNote = "Campus connection restored.";

    private static UserAccount Account(
        string role = OperationalRoles.Technician,
        bool active = true,
        Guid? id = null) => new()
        {
            Id = id ?? Guid.NewGuid(),
            UserName = "synthetic-technician",
            NormalizedUserName = "SYNTHETIC-TECHNICIAN",
            DisplayName = "Synthetic Technician",
            PasswordHash = "Unit-test-placeholder",
            Role = role,
            IsActive = active
        };

    private static (Ticket Ticket, UserAccount Technician) Fixture(
        TicketStatus status = TicketStatus.InProgress)
    {
        var technician = Account();
        var ticket = Ticket.Create(new TicketCreationInput(
            "Campus network issue",
            "Unable to access the campus network.",
            "Engineering Building",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.MultipleUsers), Guid.NewGuid(), CreatedAt);

        if (status != TicketStatus.Open)
        {
            ticket.AssignTechnician(technician, Guid.NewGuid(), CreatedAt.AddHours(1));
        }

        if (status is TicketStatus.InProgress or TicketStatus.Resolved or TicketStatus.Closed)
        {
            ticket.StartWork(technician, CreatedAt.AddHours(2));
        }

        // Synthetic later states isolate forbidden transitions; they are not acceptance evidence.
        if (status is TicketStatus.Resolved or TicketStatus.Closed)
        {
            Set(ticket, nameof(Ticket.Status), status);
            Set(ticket, nameof(Ticket.ResolutionNote), ValidNote);
            Set(ticket, nameof(Ticket.LatestResolvedAtUtc), ResolvedAt.ToUniversalTime());
            if (status == TicketStatus.Closed)
            {
                Set(ticket, nameof(Ticket.ClosedAtUtc), ResolvedAt.AddHours(1).ToUniversalTime());
            }
        }

        return (ticket, technician);
    }

    private static void Set(Ticket ticket, string property, object? value) =>
        typeof(Ticket).GetProperty(property)!.SetValue(ticket, value);

    private static string Snapshot(Ticket ticket) => JsonSerializer.Serialize(ticket);

    private static string PreservedFields(Ticket ticket) => JsonSerializer.Serialize(new
    {
        ticket.Id, ticket.Title, ticket.Description, ticket.Location,
        ticket.Category, ticket.Impact, ticket.Priority, ticket.RequesterId,
        ticket.TechnicianId, ticket.CreatedAtUtc, ticket.ResponseDeadlineUtc,
        ticket.InitialResponseAtUtc, ticket.ClosedAtUtc
    });

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    public void Resolve_ValidNote_ShouldPersistResolutionAndHistory(int scenario)
    {
        var note = scenario switch
        {
            0 => new string('a', 20),
            1 => new string('a', 21),
            2 => " \t" + new string('a', 10) + "\r\n\u00A0" + new string('b', 10) + " ",
            3 => new string('a', 2501),
            4 => string.Concat(Enumerable.Repeat("\U0001F600", 20)),
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };

        var (ticket, technician) = Fixture();
        var originalVersion = ticket.Version;
        var preserved = PreservedFields(ticket);

        var history = ticket.Resolve(technician, note, ResolvedAt);

        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(note, ticket.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(ResolvedAt.ToUniversalTime(), ticket.LatestResolvedAtUtc);
        Assert.Equal(TimeSpan.Zero, ticket.LatestResolvedAtUtc!.Value.Offset);
        Assert.NotEqual(originalVersion, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        Assert.Equal(preserved, PreservedFields(ticket));

        Assert.Equal(2, history.Count);
        var transition = Assert.Single(history, x => x.OperationType == "ResolveTicket");
        var noteEntry = Assert.Single(history, x => x.OperationType == "ResolutionNote");
        Assert.Equal("InProgress", transition.PreviousValue);
        Assert.Equal("Resolved", transition.NewValue);
        Assert.Null(noteEntry.PreviousValue);
        Assert.Equal(note, noteEntry.NewValue);
        Assert.NotEqual(transition.Id, noteEntry.Id);
        foreach (var entry in history)
        {
            Assert.NotEqual(Guid.Empty, entry.Id);
            Assert.Equal(ticket.Id, entry.TicketId);
            Assert.Equal(technician.Id, entry.ActorId);
            Assert.Equal(ResolvedAt.ToUniversalTime(), entry.TimestampUtc);
            Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Resolve_InvalidNote_ShouldRejectWithoutMutation(int scenario)
    {
        string? note = scenario switch
        {
            0 => null,
            1 => "",
            2 => " \t\r\n\u00A0\u2003",
            3 => new string('a', 19),
            4 => new string('a', 9) + " \t\r\n " + new string('b', 10),
            5 => new string('a', 19) + "\u00A0\u2003\u2028",
            6 => string.Concat(Enumerable.Repeat("\U0001F600", 10)),
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };
        var (ticket, technician) = Fixture();
        var before = Snapshot(ticket);

        Assert.Throws<ArgumentException>(() => { ticket.Resolve(technician, note, ResolvedAt); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.Assigned)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void Resolve_InvalidState_ShouldRejectWithoutMutation(TicketStatus status)
    {
        var (ticket, technician) = Fixture(status);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Resolve(technician, ValidNote, ResolvedAt); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("missing")]
    [InlineData("different")]
    [InlineData("inactive")]
    [InlineData("wrong-role")]
    [InlineData("empty-id")]
    [InlineData("missing-assignment")]
    public void Resolve_IneligibleActor_ShouldRejectWithoutMutation(string scenario)
    {
        var (ticket, technician) = Fixture();
        UserAccount? actor = scenario switch
        {
            "missing" => null,
            "different" => Account(),
            "inactive" => Account(active: false, id: technician.Id),
            "wrong-role" => Account(role: OperationalRoles.Coordinator, id: technician.Id),
            "empty-id" => Account(id: Guid.Empty),
            "missing-assignment" => technician,
            _ => throw new ArgumentOutOfRangeException(nameof(scenario))
        };
        if (scenario == "missing-assignment") Set(ticket, nameof(Ticket.TechnicianId), null);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() => { ticket.Resolve(actor, ValidNote, ResolvedAt); });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void Resolve_RepeatedAttempt_ShouldPreserveFirstResolution()
    {
        var (ticket, technician) = Fixture();
        ticket.Resolve(technician, ValidNote, ResolvedAt);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        var before = Snapshot(ticket);
        Assert.Throws<InvalidOperationException>(() =>
        {
            ticket.Resolve(technician, "Another resolution attempt.", ResolvedAt.AddHours(1));
        });
        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void Resolve_SyntheticReopenedState_ShouldRequireNewNoteAndRetainPreviousResolution()
    {
        var (ticket, technician) = Fixture();
        var firstHistory = ticket.Resolve(technician, ValidNote, ResolvedAt);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        var originalHistory = JsonSerializer.Serialize(firstHistory);
        // Reopening is not implemented by US-09. This fixture tests re-resolution only.
        Set(ticket, nameof(Ticket.Status), TicketStatus.InProgress);
        var before = Snapshot(ticket);
        var preserved = PreservedFields(ticket);
        var previousVersion = ticket.Version;
        var secondTime = ResolvedAt.AddHours(4);
        Assert.Throws<ArgumentException>(() => { ticket.Resolve(technician, "short", secondTime); });
        Assert.Equal(before, Snapshot(ticket));

        const string secondNote = "Replacement network configuration verified.";
        var secondHistory = ticket.Resolve(technician, secondNote, secondTime);
        Assert.Equal(TicketStatus.Resolved, ticket.Status);
        Assert.Equal(secondNote, ticket.ResolutionNote);
        Assert.Equal<DateTimeOffset?>(secondTime.ToUniversalTime(), ticket.LatestResolvedAtUtc);
        Assert.NotEqual(previousVersion, ticket.Version);
        Assert.Equal(preserved, PreservedFields(ticket));
        Assert.Equal(originalHistory, JsonSerializer.Serialize(firstHistory));
        Assert.Equal(2, secondHistory.Count);
        var noteEntry = Assert.Single(secondHistory, x => x.OperationType == "ResolutionNote");
        Assert.Equal(ValidNote, noteEntry.PreviousValue);
        Assert.Equal(secondNote, noteEntry.NewValue);
        Assert.Equal(secondTime.ToUniversalTime(), noteEntry.TimestampUtc);
        var oldTransition = Assert.Single(firstHistory, x => x.OperationType == "ResolveTicket");
        Assert.Equal(ResolvedAt.ToUniversalTime(), oldTransition.TimestampUtc);
    }
}
