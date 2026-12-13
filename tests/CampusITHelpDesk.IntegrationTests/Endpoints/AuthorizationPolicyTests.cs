using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

public sealed class AuthorizationPolicyTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public AuthorizationPolicyTests(
        WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    // AC-US-02A-01: named server-side policy registration.
    [Theory]
    [InlineData("OperationalUser")]
    [InlineData("RequesterOnly")]
    [InlineData("TechnicianOnly")]
    [InlineData("CoordinatorOnly")]
    public async Task Policy_ShouldBeRegistered(
        string policyName)
    {
        var databasePath = Path.Combine(
            Path.GetTempPath(),
            $"cihd-authorization-{Guid.NewGuid():N}.db");

        try
        {
            using var factory =
                _factory.WithWebHostBuilder(builder =>
                {
                    builder.ConfigureAppConfiguration(
                        (_, configuration) =>
                        {
                            configuration.AddInMemoryCollection(
                                new Dictionary<string, string?>
                                {
                                    ["AutomaticClosure:Enabled"] = "false",
                                    ["ConnectionStrings:CampusITHelpDesk"] =
                                        $"Data Source={databasePath};Pooling=False"
                                });
                        });
                });

            var provider = factory.Services
                .GetRequiredService<IAuthorizationPolicyProvider>();

            var policy = await provider.GetPolicyAsync(
                policyName);

            Assert.NotNull(policy);
        }
        finally
        {
            foreach (var path in new[]
            {
                databasePath,
                databasePath + "-wal",
                databasePath + "-shm",
                databasePath + "-journal"
            })
            {
                if (File.Exists(path))
                {
                    File.Delete(path);
                }
            }
        }
    }
}
