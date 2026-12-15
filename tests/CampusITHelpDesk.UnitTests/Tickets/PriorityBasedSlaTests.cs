using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class PriorityBasedSlaTests
{
    private static readonly DateTimeOffset CreatedAt =
        new(2026, 12, 11, 20, 15, 0, TimeSpan.FromHours(3));

    [Fact]
    public void Create_DefaultMedium_ShouldUseTwelveElapsedHours()
    {
        var ticket = CreateTicket();

        Assert.Equal(TicketPriority.Medium, ticket.Priority);
        Assert.Equal(CreatedAt.ToUniversalTime().AddHours(12), ticket.ResponseDeadlineUtc);
        Assert.Equal(TimeSpan.Zero, ticket.ResponseDeadlineUtc.Offset);
    }

    [Theory]
    [InlineData(TicketPriority.Low, 1440)]
    [InlineData(TicketPriority.Medium, 720)]
    [InlineData(TicketPriority.High, 240)]
    [InlineData(TicketPriority.Critical, 30)]
    public void PriorityBeforeFirstResponse_ShouldUseOriginalCreationAndApplicableDuration(
        TicketPriority priority, int minutes)
    {
        var ticket = CreateTicket();
        var coordinator = Account(OperationalRoles.Coordinator);

        ticket.ChangeClassification(ticket.Category, priority, coordinator.Id, CreatedAt.AddHours(1));

        Assert.Equal(priority, ticket.Priority);
        Assert.Equal(CreatedAt.ToUniversalTime().AddMinutes(minutes), ticket.ResponseDeadlineUtc);
        Assert.Equal(TimeSpan.Zero, ticket.ResponseDeadlineUtc.Offset);
    }

    [Fact]
    public void DecreasePriorityBeforeResponse_ShouldRecalculateFromCreation()
    {
        var ticket = CreateTicket();
        var coordinator = Account(OperationalRoles.Coordinator);
        ticket.ChangeClassification(ticket.Category, TicketPriority.High, coordinator.Id, CreatedAt.AddHours(1));

        ticket.ChangeClassification(ticket.Category, TicketPriority.Medium, coordinator.Id, CreatedAt.AddHours(5));

        Assert.Equal(CreatedAt.ToUniversalTime().AddHours(12), ticket.ResponseDeadlineUtc);
        Assert.Equal(TicketPriority.Medium, ticket.Priority);
    }

    [Fact]
    public void PriorityAfterFirstResponse_ShouldPreserveStoredDeadlineAndOutcome()
    {
        var ticket = CreateTicket();
        var coordinator = Account(OperationalRoles.Coordinator);
        var technician = Account(OperationalRoles.Technician);
        ticket.AssignTechnician(technician, coordinator.Id, CreatedAt.AddMinutes(1));
        var responseAt = CreatedAt.AddHours(13);
        ticket.StartWork(technician, responseAt);
        var deadline = ticket.ResponseDeadlineUtc;
        var response = ticket.InitialResponseAtUtc;
        var outcome = TicketResponseEvaluator.Evaluate(deadline, response, responseAt);

        ticket.ChangeClassification(ticket.Category, TicketPriority.Critical, coordinator.Id, responseAt.AddMinutes(1));

        Assert.Equal(TicketPriority.Critical, ticket.Priority);
        Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
        Assert.Equal(response, ticket.InitialResponseAtUtc);
        Assert.Equal(outcome, TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, responseAt.AddHours(1)));
    }

    [Fact]
    public void PriorityChangeBeforeResponse_ShouldAuditPriorityAndChangedDeadline()
    {
        var ticket = CreateTicket();
        var coordinator = Account(OperationalRoles.Coordinator);

        var entries = ticket.ChangeClassification(ticket.Category, TicketPriority.High, coordinator.Id, CreatedAt.AddHours(1));

        Assert.Equal(2, entries.Count);
        Assert.Contains(entries, entry => entry.OperationType == "ModifyPriority");
    }

    private static Ticket CreateTicket() => Ticket.Create(
        new TicketCreationInput(
            "Campus network issue",
            "Synthetic connectivity issue affecting multiple users.",
            "Engineering laboratory",
            TicketCategory.NetworkAndConnectivity,
            TicketImpact.MultipleUsers),
        Account(OperationalRoles.Requester).Id,
        CreatedAt);

    private static UserAccount Account(string role) => new()
    {
        Id = Guid.NewGuid(),
        UserName = role,
        NormalizedUserName = UserAccount.NormalizeUserName(role),
        DisplayName = role,
        PasswordHash = "synthetic-fixture-only",
        Role = role,
        IsActive = true
    };
}
