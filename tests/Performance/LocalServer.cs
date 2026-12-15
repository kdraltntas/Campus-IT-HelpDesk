using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;

namespace Performance;

internal sealed class LocalServer : IDisposable
{
    private readonly Process process;
    private readonly string certificatePath;
    private readonly string fingerprint;
    private readonly Uri origin;
    private readonly List<HttpClient> clients = [];

    internal LocalServer(string web, string directory, string database)
    {
        using var key = RSA.Create(2048);
        var request = new CertificateRequest("CN=localhost", key, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
        var names = new SubjectAlternativeNameBuilder();
        names.AddIpAddress(IPAddress.Loopback);
        request.CertificateExtensions.Add(names.Build());
        using var cert = request.CreateSelfSigned(DateTimeOffset.UtcNow.AddMinutes(-1), DateTimeOffset.UtcNow.AddHours(2));
        fingerprint = cert.GetCertHashString(HashAlgorithmName.SHA256);
        string password = Convert.ToHexString(RandomNumberGenerator.GetBytes(24));
        certificatePath = Path.Combine(directory, "server.pfx");
        File.WriteAllBytes(certificatePath, cert.Export(X509ContentType.Pfx, password));

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        origin = new Uri($"https://{listener.LocalEndpoint}/");
        listener.Stop();

        var start = new ProcessStartInfo("dotnet", "CampusITHelpDesk.Web.dll")
        {
            WorkingDirectory = web, UseShellExecute = false, CreateNoWindow = true,
            RedirectStandardOutput = true, RedirectStandardError = true
        };
        var env = start.Environment;
        env["ASPNETCORE_URLS"] = origin.ToString();
        env["ASPNETCORE_ENVIRONMENT"] = env["DOTNET_ENVIRONMENT"] = "Production";
        env["ASPNETCORE_Kestrel__Certificates__Default__Path"] = certificatePath;
        env["ASPNETCORE_Kestrel__Certificates__Default__Password"] = password;
        env["ConnectionStrings__CampusITHelpDesk"] = $"Data Source={database}";
        env["AutomaticClosure__Enabled"] = "true";
        env["DOTNET_PROCESSOR_COUNT"] = "2";
        env["DOTNET_GCHeapHardLimit"] = "100000000"; // Hexadecimal, managed heap only.
        // Select the built-in per-HOME key directory for this isolated child process.
        // Keep cookie and antiforgery keys out of the interactive user's profile.
        env["HOME"] = Directory.CreateDirectory(Path.Combine(directory, "local")).FullName;
        env["WEBSITE_INSTANCE_ID"] = "nvt01-local";
        process = Process.Start(start) ?? throw new InvalidOperationException("Cannot launch Kestrel.");
        try
        {
            process.ProcessorAffinity = 3;
            if (process.ProcessorAffinity != 3)
                throw new InvalidOperationException("CPU affinity not applied.");
            Pipe(process.StandardOutput, Path.Combine(directory, "server.log"));
            Pipe(process.StandardError, Path.Combine(directory, "stderr.log"));
        }
        catch
        {
            Dispose();
            throw;
        }
    }

    private readonly List<Task> logs = [];

    private void Pipe(StreamReader reader, string path)
    {
        logs.Add(Copy());
        async Task Copy()
        {
            await using var file = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
            await reader.BaseStream.CopyToAsync(file);
        }
    }

    internal HttpClient Client()
    {
        var client = new HttpClient(new HttpClientHandler
        {
            AllowAutoRedirect = false, UseProxy = false,
            ServerCertificateCustomValidationCallback = (_, certificate, _, _) =>
                certificate?.GetCertHashString(HashAlgorithmName.SHA256) == fingerprint
        }) { BaseAddress = origin, Timeout = TimeSpan.FromSeconds(20) };
        clients.Add(client);
        return client;
    }

    internal async Task WaitForStartup()
    {
        var client = Client();
        for (int i = 0; i < 50 && !process.HasExited; i++)
        {
            try
            {
                using var response = await client.GetAsync("/Account/Login");
                response.EnsureSuccessStatusCode();
                return;
            }
            catch (HttpRequestException)
            {
                await Task.Delay(300);
            }
        }
        throw new InvalidOperationException("Startup failed. Inspect server.log and stderr.log.");
    }

    internal bool Running => !process.HasExited;

    public void Dispose()
    {
        foreach (var client in clients)
            client.Dispose();
        if (Running)
            process.Kill();
        process.WaitForExit();
        string keys = Path.Combine(process.StartInfo.Environment["HOME"]!, "ASP.NET", "DataProtection-Keys");
        if (Directory.Exists(keys))
            foreach (string key in Directory.EnumerateFiles(keys, "key-*.xml"))
                File.Delete(key);
        process.Dispose();
        File.Delete(certificatePath);
        Task.WaitAll(logs.ToArray());
    }
}
