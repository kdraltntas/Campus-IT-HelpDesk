using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CampusITHelpDesk.IntegrationTests.Endpoints;

public class HomePageTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;

    public HomePageTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
    }

    private HttpClient CreateClient()
    {
        return _factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task HomePage_WhenRequested_ShouldReturnOk()
    {
        // Arrange
        using var client = CreateClient();

        // Act
        using var response = await client.GetAsync("/");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task HomePage_WhenRequested_ShouldReturnHtml()
    {
        // Arrange
        using var client = CreateClient();

        // Act
        using var response = await client.GetAsync("/");

        // Assert
        Assert.Equal(
            "text/html",
            response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task HomePage_WhenRequested_ShouldContainWelcomeContent()
    {
        // Arrange
        using var client = CreateClient();

        // Act
        using var response = await client.GetAsync("/");
        var content = await response.Content.ReadAsStringAsync();

        // Assert
        Assert.Contains("Welcome", content);
    }

    [Fact]
    public async Task UnknownEndpoint_WhenRequested_ShouldReturnNotFound()
    {
        // Arrange
        using var client = CreateClient();

        // Act
        using var response = await client.GetAsync(
            "/__cihd_missing_endpoint__");

        // Assert
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
