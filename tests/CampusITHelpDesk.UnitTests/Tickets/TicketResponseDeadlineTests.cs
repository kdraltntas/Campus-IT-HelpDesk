using CampusITHelpDesk.Domain.Identity;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.UnitTests.Tickets;

public sealed class TicketResponseDeadlineTests
{
    [Theory]
    [InlineData(TicketPriority.Low)]
    [InlineData(TicketPriority.Medium)]
    [InlineData(TicketPriority.High)]
    [InlineData(TicketPriority.Critical)]
    public void ResponseDeadline_PriorityAndLifecycleChanges_ShouldPreserveOriginalResponse(
        TicketPriority priority)
    {
        // Friday evening plus 24 elapsed hours crosses into Saturday.
        var created = new DateTimeOffset(2026, 12, 11, 20, 15, 0, TimeSpan.FromHours(3));
        var owner = Account(OperationalRoles.Requester);
        var first = Account(OperationalRoles.Technician);
        var replacement = Account(OperationalRoles.Technician);
        var coordinator = Account(OperationalRoles.Coordinator);
        var ticket = Ticket.Create(
            new TicketCreationInput("Campus network issue", "Synthetic connectivity issue affecting multiple users.",
                "Engineering laboratory", TicketCategory.NetworkAndConnectivity, TicketImpact.MultipleUsers),
            owner.Id, created);
        var deadline = created.ToUniversalTime().AddHours(24);
        var responseAt = deadline.AddTicks(1);

        void AssertResponsePreserved(DateTimeOffset? expected)
        {
            Assert.Equal(created.ToUniversalTime(), ticket.CreatedAtUtc);
            Assert.Equal(TimeSpan.Zero, ticket.CreatedAtUtc.Offset);
            Assert.Equal(deadline, ticket.ResponseDeadlineUtc);
            Assert.Equal(TimeSpan.Zero, ticket.ResponseDeadlineUtc.Offset);
            Assert.Equal(expected, ticket.InitialResponseAtUtc);
        }

        AssertResponsePreserved(null);
        ticket.ChangeClassification(TicketCategory.HardwareAndPeripherals, priority, coordinator.Id, created.AddMinutes(10));
        Assert.Equal(priority, ticket.Priority);
        AssertResponsePreserved(null);
        ticket.AssignTechnician(first, coordinator.Id, created.AddHours(1));
        AssertResponsePreserved(null);
        ticket.ReassignTechnician(first, replacement, coordinator.Id, created.AddHours(2));
        Assert.Equal<Guid?>(replacement.Id, ticket.TechnicianId);
        AssertResponsePreserved(null);
        var version = ticket.Version;
        Assert.Equal(TicketResponseOutcome.AwaitingResponse,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, deadline.AddTicks(-1)));
        Assert.Equal(TicketResponseOutcome.AwaitingResponse,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, deadline));
        Assert.Equal(TicketResponseOutcome.Overdue,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, responseAt));
        Assert.Equal(TicketStatus.Assigned, ticket.Status);
        Assert.Equal(version, ticket.Version);
        AssertResponsePreserved(null);

        ticket.StartWork(replacement, responseAt.ToOffset(TimeSpan.FromHours(3)));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        AssertResponsePreserved(responseAt);
        Assert.Equal(TimeSpan.Zero, ticket.InitialResponseAtUtc!.Value.Offset);
        Assert.Equal(TicketResponseOutcome.Late,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, responseAt));
        ticket.ReassignTechnician(replacement, first, coordinator.Id, deadline.AddHours(2));
        Assert.Equal<Guid?>(first.Id, ticket.TechnicianId);
        AssertResponsePreserved(responseAt);
        ticket.Resolve(first, "The campus network configuration was restored.", deadline.AddHours(3));
        AssertResponsePreserved(responseAt);
        ticket.Reopen(owner, first, deadline.AddHours(4));
        Assert.Equal(TicketStatus.InProgress, ticket.Status);
        AssertResponsePreserved(responseAt);
        ticket.Resolve(first, "The recurring network issue was fully corrected.", deadline.AddHours(5));
        AssertResponsePreserved(responseAt);
        ticket.Close(owner, deadline.AddHours(6));
        Assert.Equal(TicketStatus.Closed, ticket.Status);
        AssertResponsePreserved(responseAt);
        Assert.Equal(TicketResponseOutcome.Late,
            TicketResponseEvaluator.Evaluate(ticket.ResponseDeadlineUtc, ticket.InitialResponseAtUtc, deadline.AddDays(30)));
    }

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
