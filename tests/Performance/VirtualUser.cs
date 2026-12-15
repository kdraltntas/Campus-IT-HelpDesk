using System.Diagnostics;
using System.Net;
using System.Text.RegularExpressions;
using CampusITHelpDesk.Domain.Identity;

namespace Performance;

internal sealed record Sample(int User, string Group, string Action, double Ms, int Requests, string? Error);

internal sealed class VirtualUser(Participant actor, int id, HttpClient client)
{
    private int requests;
    private int updates;

    internal async Task Login(string password)
    {
        string page = await Get("/Account/Login", "Sign in");
        await Submit("/Account/Login", page, new()
        {
            ["Input.UserName"] = actor.Name, ["Input.Password"] = password
        }, "/Dashboard", "You are signed in");
    }

    internal async Task<Sample> Execute(int round)
    {
        string action = actor.Role switch
        {
            OperationalRoles.Requester => ((id + round) % 12) switch
            {
                < 5 => "List", < 10 => "Detail", _ => "Create"
            },
            OperationalRoles.Technician => ((id + round) % 4) switch
            {
                0 => "List", 1 => "Detail", _ => updates % 2 == 0 ? "StartWork" : "Resolve"
            },
            _ => "Dashboard"
        };
        string group = action is "StartWork" or "Resolve" ? "Workflow" : action;
        requests = 0;
        string? error = null;
        var timer = Stopwatch.StartNew();
        try
        {
            switch (action)
            {
                case "List":
                    await Get("/Tickets", "Authorized support tickets");
                    break;
                case "Detail":
                    var ticket = actor.Tickets[round % actor.Tickets.Length];
                    await Get($"/Tickets/Details/{ticket}", "Ticket history", ticket.ToString());
                    break;
                case "Dashboard":
                    await Get("/Operations/Dashboard", "Tickets by status", "Technician workloads");
                    break;
                case "Create":
                    const string create = "/Tickets/Create";
                    await Submit(create, await Get(create, "Create a support ticket"), new()
                    {
                        ["Input.Title"] = $"Synthetic load request {id}-{round}",
                        ["Input.Description"] = "Unable to connect to the synthetic lab network.",
                        ["Input.Location"] = "Lab 12", ["Input.Category"] = "NetworkAndConnectivity",
                        ["Input.Impact"] = "Individual"
                    }, "/Dashboard", "Ticket submitted successfully.");
                    break;
                default:
                    var target = actor.Tickets[updates / 2];
                    string path = $"/Tickets/{action}/{target}";
                    string page = await Get(path, "ExpectedVersion");
                    var fields = new Dictionary<string, string> { ["ExpectedVersion"] = Field(page, "ExpectedVersion") };
                    if (action == "Resolve")
                        fields.Add("ResolutionNote", "Connectivity restored and verified successfully.");
                    await Submit(path, page, fields, $"/Tickets/Details/{target}",
                        action == "Resolve" ? ">Resolved<" : ">In Progress<");
                    updates++;
                    break;
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidDataException)
        {
            error = ex is InvalidDataException ? ex.Message : ex.GetType().Name;
        }
        return new(id, group, action, timer.Elapsed.TotalMilliseconds, requests, error);
    }

    private async Task<string> Get(string path, params string[] markers)
    {
        requests++;
        using var response = await client.GetAsync(path);
        string html = await response.Content.ReadAsStringAsync();
        if (response.StatusCode != HttpStatusCode.OK || markers.Any(m => !html.Contains(m, StringComparison.Ordinal)))
            throw new InvalidDataException($"Unexpected GET response ({(int)response.StatusCode}) for {markers[0]}");
        return html;
    }

    private async Task Submit(string path, string page, Dictionary<string, string> fields, string destination, string marker)
    {
        fields["__RequestVerificationToken"] = Field(page, "__RequestVerificationToken");
        using var body = new FormUrlEncodedContent(fields);
        requests++;
        using var response = await client.PostAsync(path, body);
        if (response.StatusCode != HttpStatusCode.Found ||
            !string.Equals(response.Headers.Location?.OriginalString, destination, StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"Unexpected POST response ({(int)response.StatusCode})");
        await Get(destination, marker);
    }

    private static string Field(string html, string name)
    {
        var match = Regex.Match(html, $"name=\"{name}\"[^>]*value=\"([^\"]+)\"");
        return match.Success ? WebUtility.HtmlDecode(match.Groups[1].Value)
            : throw new InvalidDataException($"Missing {name}");
    }
}
