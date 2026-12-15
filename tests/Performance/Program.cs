using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text.Json;
using Microsoft.Win32;
using Performance;

if (args is not ["smoke" or "measure", _, _] || args[2].Length != 40 || !args[2].All(char.IsAsciiHexDigit))
    throw new ArgumentException("Use smoke|measure <Release publish directory> <application Git SHA>.");

bool smoke = args[0] == "smoke";
string web = Path.GetFullPath(args[1]);
string root = Path.GetFullPath($"TestResults/CIHD-37/{args[0]}-{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
Directory.CreateDirectory(root);
Console.WriteLine(root);
string seed = Path.Combine(root, "reference.db");
string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
var actors = ReferenceData.Seed(seed, password);
static string Hash(string path) => Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
string seedHash = Hash(seed);
var options = new JsonSerializerOptions { WriteIndented = true };
File.WriteAllText(Path.Combine(root, "environment.json"), JsonSerializer.Serialize(new
{
    Revision = args[2], Mode = args[0], Start = DateTimeOffset.Now, SeedSha256 = seedHash,
    OS = RuntimeInformation.OSDescription, Runtime = RuntimeInformation.FrameworkDescription,
    CPU = Registry.GetValue(@"HKEY_LOCAL_MACHINE\HARDWARE\DESCRIPTION\System\CentralProcessor\0", "ProcessorNameString", null),
    LogicalCPUs = Environment.ProcessorCount, TotalAvailableBytes = GC.GetGCMemoryInfo().TotalAvailableMemoryBytes,
    Host = "Windows Kestrel Production, HTTPS loopback, affinity mask 3, managed heap limit 4 GiB, no container",
    WebSha256 = Hash(Path.Combine(web, "CampusITHelpDesk.Web.dll")), ToolSha256 = Hash(typeof(Participant).Assembly.Location),
    SQLite = new Microsoft.Data.Sqlite.SqliteConnection().ServerVersion
}, options));

bool passed = true;
for (int run = 1; run <= (smoke ? 1 : 3); run++)
{
    string directory = Directory.CreateDirectory(Path.Combine(root, $"run-{run}")).FullName;
    string database = Path.Combine(directory, "load.db");
    File.Copy(seed, database);
    if (Hash(database) != seedHash)
        throw new InvalidDataException("Restored database hash mismatch.");
    using var server = new LocalServer(web, directory, database);
    await server.WaitForStartup();
    var users = actors.Select((a, i) => new VirtualUser(a, i, server.Client())).ToArray();
    await Task.WhenAll(users.Select(u => u.Login(password)));
    using var raw = new StreamWriter(Path.Combine(directory, "rounds.jsonl")) { AutoFlush = true };
    int round = 0;
    async Task<(List<Sample> Samples, double Seconds)> Phase(string phase, int seconds, int minRounds)
    {
        Console.WriteLine($"{DateTimeOffset.Now:O} run {run} {phase}");
        var timer = Stopwatch.StartNew();
        var samples = new List<Sample>();
        int count = 0;
        while (timer.Elapsed.TotalSeconds < seconds || count < minRounds)
        {
            var start = DateTimeOffset.Now;
            var batch = await Task.WhenAll(users.Select(u => u.Execute(round)));
            samples.AddRange(batch);
            raw.WriteLine(JsonSerializer.Serialize(new { phase, round, start, batch }));
            foreach (var failure in batch.Where(s => s.Error != null).Take(1))
                Console.WriteLine($"{failure.Action}: {failure.Error}");
            count++;
            round++;
            await Task.Delay(1000);
        }
        return (samples, timer.Elapsed.TotalSeconds);
    }

    var warm = await Phase("warmup", smoke ? 1 : 60, 1);
    using var db = ReferenceData.Open(database);
    int before = db.Tickets.Count();
    var measured = await Phase("measurement", smoke ? 5 : 300, smoke ? 4 : 50);
    var samples = measured.Samples;
    var groups = samples.GroupBy(s => s.Group).Select(group =>
    {
        var sorted = group.Select(s => s.Ms).Order().ToArray();
        double Percentile(double p) => sorted[(int)Math.Ceiling(p * sorted.Length) - 1];
        return new
        {
            Group = group.Key, Count = sorted.Length, Share = 100.0 * sorted.Length / samples.Count,
            Median = Percentile(0.5), P95 = Percentile(0.95), Max = sorted[^1],
            Errors = group.Count(s => s.Error != null)
        };
    }).OrderBy(g => g.Group).ToArray();
    int requests = samples.Sum(s => s.Requests);
    int errors = samples.Count(s => s.Error != null);
    int after = db.Tickets.Count();
    int created = samples.Count(s => s.Group == "Create" && s.Error == null);
    bool available = server.Running && samples.Chunk(20).All(b => b.Any(s => s.Error == null));
    bool ok = available && groups.Length == 5 && samples.Select(s => s.User).Distinct().Count() == 20 &&
        groups.All(g => g.P95 <= 2000 && (smoke || g.Count >= 100)) &&
        (smoke ? errors == 0 : errors * 100 < requests) && after - before == created;
    passed &= ok;
    var report = new
    {
        Run = run, End = DateTimeOffset.Now, SeedSha256 = seedHash,
        WarmSeconds = warm.Seconds, WarmOperations = warm.Samples.Count, WarmErrors = warm.Samples.Count(s => s.Error != null),
        MeasuredSeconds = measured.Seconds, Users = users.Length, Operations = samples.Count, Requests = requests,
        Errors = errors, FailurePercent = 100.0 * errors / requests, Available = available,
        InitialTickets = 1000, Before = before, After = after, History = db.TicketHistoryEntries.Count(),
        Starts = samples.Count(s => s.Action == "StartWork"), Resolutions = samples.Count(s => s.Action == "Resolve"),
        Groups = groups, Outcome = !ok ? "FAIL" : smoke ? "SMOKE ONLY" : "PASS"
    };
    File.WriteAllText(Path.Combine(directory, "summary.json"), JsonSerializer.Serialize(report, options));
    Console.WriteLine(JsonSerializer.Serialize(report));
}
return passed ? 0 : 1;
