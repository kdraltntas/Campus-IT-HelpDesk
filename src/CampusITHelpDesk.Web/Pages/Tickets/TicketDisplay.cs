using System.Globalization;
using CampusITHelpDesk.Application.Tickets;
using CampusITHelpDesk.Domain.Tickets;

namespace CampusITHelpDesk.Web.Pages.Tickets;

public static class TicketDisplay
{
    public static string Category(TicketCategory category) =>
        category switch
        {
            TicketCategory.NetworkAndConnectivity =>
                "Network & Connectivity",
            TicketCategory.HardwareAndPeripherals =>
                "Hardware & Peripherals",
            TicketCategory.SoftwareAndLicensing =>
                "Software & Licensing",
            TicketCategory.AccountAndAccess =>
                "Account & Access",
            TicketCategory.ClassroomAndAvSystems =>
                "Classroom / AV Systems",
            TicketCategory.OtherAndGeneral =>
                "Other / General",
            _ => category.ToString()
        };

    public static string Impact(TicketImpact impact) =>
        impact switch
        {
            TicketImpact.MultipleUsers => "Multiple Users",
            TicketImpact.TeachingOrServiceDisruption =>
                "Teaching or Service Disruption",
            _ => impact.ToString()
        };

    public static string Status(TicketStatus status) =>
        status == TicketStatus.InProgress
            ? "In Progress"
            : status.ToString();

    public static string Outcome(TicketResponseOutcome outcome) =>
        outcome switch
        {
            TicketResponseOutcome.AwaitingResponse =>
                "Awaiting Response",
            TicketResponseOutcome.OnTime => "On Time",
            _ => outcome.ToString()
        };

    public static string Timestamp(DateTimeOffset? value) =>
        value?.ToUniversalTime().ToString(
            "yyyy-MM-dd HH:mm:ss 'UTC'",
            CultureInfo.InvariantCulture)
        ?? "Not recorded";

    public static string Technician(TicketListItem ticket) =>
        ticket.TechnicianId is not Guid id
            ? "Unassigned"
            : string.IsNullOrWhiteSpace(ticket.TechnicianName)
                ? id.ToString()
                : ticket.TechnicianName;

    public static string Operation(string operation) =>
        operation switch
        {
            "CreateTicket" => "Ticket created",
            "AutoCloseTicket" => "Automatically closed",
            _ => operation
        };
}
