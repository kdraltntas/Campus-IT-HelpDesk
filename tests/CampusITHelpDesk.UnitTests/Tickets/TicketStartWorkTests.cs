using System.Text.Json;
using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketStartWorkTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 7, 9, 0, 0, TimeSpan.Zero);

    private static UserAccount CreateAccount(
        string role = OperationalRoles.Technician,
        bool active = true,
        Guid? id = null) =>
        new()
        {
            Id = id ?? Guid.NewGuid(),
            UserName = "synthetic-technician",
            NormalizedUserName = "SYNTHETIC-TECHNICIAN",
            DisplayName = "Synthetic Technician",
            PasswordHash = "Unit-test-placeholder",
            Role = role,
            IsActive = active
        };

    private static (
        Ticket Ticket,
        UserAccount Technician) CreateFixture(
            TicketStatus status = TicketStatus.Assigned)
    {
        var technician = CreateAccount();

        var ticket = Ticket.Create(
            new TicketCreationInput(
                "Campus network issue",
                "Unable to access the campus network.",
                "Engineering Building",
                TicketCategory.NetworkAndConnectivity,
                TicketImpact.MultipleUsers),
            Guid.NewGuid(),
            CreatedAt);

        if (status != TicketStatus.Open)
        {
            ticket.AssignTechnician(
                technician,
                Guid.NewGuid(),
                CreatedAt.AddHours(1));
        }

        if (status is not TicketStatus.Open
            and not TicketStatus.Assigned)
        {
            // Synthetic states isolate prohibited transitions.
            SetProperty(ticket, nameof(Ticket.Status), status);
        }

        return (ticket, technician);
    }

    private static void SetProperty(
        Ticket ticket,
        string name,
        object? value) =>
        typeof(Ticket).GetProperty(name)!.SetValue(ticket, value);

    private static string Snapshot(Ticket ticket) =>
        JsonSerializer.Serialize(ticket);

    private static string PreservedFields(Ticket ticket) =>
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
            ticket.TechnicianId,
            ticket.CreatedAtUtc,
            ticket.ResponseDeadlineUtc,
            ticket.ResolutionNote,
            ticket.LatestResolvedAtUtc,
            ticket.ClosedAtUtc
        });

    [Theory]
    [InlineData(-1, TicketResponseOutcome.OnTime)]
    [InlineData(0, TicketResponseOutcome.OnTime)]
    [InlineData(1, TicketResponseOutcome.Late)]
    public void StartWork_DeadlineBoundary_ShouldRecordResponse(
        int secondsFromDeadline,
        TicketResponseOutcome expectedOutcome)
    {
        var (ticket, technician) = CreateFixture();

        var previousVersion = ticket.Version;
        var preserved = PreservedFields(ticket);

        var startedAt = ticket.ResponseDeadlineUtc
            .AddSeconds(secondsFromDeadline)
            .ToOffset(TimeSpan.FromHours(3));

        var history = ticket.StartWork(technician, startedAt);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal<DateTimeOffset?>(
            startedAt.ToUniversalTime(),
            ticket.InitialResponseAtUtc);

        Assert.Equal(
            TimeSpan.Zero,
            ticket.InitialResponseAtUtc!.Value.Offset);

        Assert.NotEqual(previousVersion, ticket.Version);
        Assert.NotEqual(Guid.Empty, ticket.Version);
        Assert.Equal(preserved, PreservedFields(ticket));

        var entry = Assert.Single(history);

        Assert.NotEqual(Guid.Empty, entry.Id);
        Assert.Equal(ticket.Id, entry.TicketId);
        Assert.Equal(technician.Id, entry.ActorId);
        Assert.Equal("StartWork", entry.OperationType);
        Assert.Equal(
            startedAt.ToUniversalTime(),
            entry.TimestampUtc);
        Assert.Equal(TimeSpan.Zero, entry.TimestampUtc.Offset);
        Assert.Equal("Assigned", entry.PreviousValue);
        Assert.Equal("InProgress", entry.NewValue);

        Assert.Equal(
            expectedOutcome,
            TicketResponseEvaluator.Evaluate(
                ticket.ResponseDeadlineUtc,
                ticket.InitialResponseAtUtc,
                startedAt.AddHours(2)));
    }

    [Theory]
    [InlineData(TicketStatus.Open)]
    [InlineData(TicketStatus.InProgress)]
    [InlineData(TicketStatus.Resolved)]
    [InlineData(TicketStatus.Closed)]
    public void StartWork_InvalidState_ShouldNotModifyTicket(
        TicketStatus status)
    {
        var (ticket, technician) = CreateFixture(status);
        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ticket.StartWork(
                technician, CreatedAt.AddHours(2));
        });

        Assert.Equal(before, Snapshot(ticket));
    }

    [Theory]
    [InlineData("Missing")]
    [InlineData("DifferentTechnician")]
    [InlineData("Inactive")]
    [InlineData("WrongRole")]
    [InlineData("EmptyIdentifier")]
    public void StartWork_IneligibleActor_ShouldNotModifyTicket(
        string scenario)
    {
        var (ticket, technician) = CreateFixture();

        UserAccount? actor = scenario switch
        {
            "Missing" => null,

            "DifferentTechnician" => CreateAccount(),

            "Inactive" => CreateAccount(
                active: false, id: technician.Id),

            "WrongRole" => CreateAccount(
                role: OperationalRoles.Coordinator,
                id: technician.Id),

            "EmptyIdentifier" => CreateAccount(id: Guid.Empty),

            _ => throw new ArgumentOutOfRangeException(
                nameof(scenario))
        };

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ticket.StartWork(actor, CreatedAt.AddHours(2));
        });

        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void StartWork_MissingAssignment_ShouldNotModifyTicket()
    {
        var (ticket, technician) = CreateFixture();

        SetProperty(ticket, nameof(Ticket.TechnicianId), null);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ticket.StartWork(
                technician, CreatedAt.AddHours(2));
        });

        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void StartWork_RepeatedAttempt_ShouldPreserveFirstResponse()
    {
        var (ticket, technician) = CreateFixture();
        var firstResponse = CreatedAt.AddHours(2);

        ticket.StartWork(technician, firstResponse);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);

        var before = Snapshot(ticket);

        Assert.Throws<InvalidOperationException>(() =>
        {
            ticket.StartWork(
                technician, firstResponse.AddHours(1));
        });

        Assert.Equal<DateTimeOffset?>(
            firstResponse, ticket.InitialResponseAtUtc);

        Assert.Equal(before, Snapshot(ticket));
    }

    [Fact]
    public void StartWork_SubsequentOperations_ShouldPreserveResponse()
    {
        var (ticket, technician) = CreateFixture();

        var firstResponse = CreatedAt.AddHours(2);
        var originalDeadline = ticket.ResponseDeadlineUtc;
        var replacement = CreateAccount();

        ticket.StartWork(technician, firstResponse);

        Assert.Equal(TicketStatus.InProgress, ticket.Status);

        ticket.ReassignTechnician(
            technician,
            replacement,
            Guid.NewGuid(),
            firstResponse.AddHours(1));

        ticket.ChangeClassification(
            TicketCategory.AccountAndAccess,
            TicketPriority.Critical,
            Guid.NewGuid(),
            firstResponse.AddHours(2));

        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        Assert.Equal<Guid?>(replacement.Id, ticket.TechnicianId);

        Assert.Equal<DateTimeOffset?>(
            firstResponse, ticket.InitialResponseAtUtc);

        Assert.Equal(
            originalDeadline, ticket.ResponseDeadlineUtc);
    }
}
