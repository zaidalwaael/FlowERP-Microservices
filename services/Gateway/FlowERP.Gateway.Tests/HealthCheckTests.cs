
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;

namespace FlowERP.Gateway.Tests;

public sealed class HealthCheckTests
{
    [Fact]
    public async Task HealthCheck_ShouldReturnHealthy()
    {
        // Arrange: Start the gateway in the Testing environment.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        // Create an HTTP client for the test server.
        using var client = factory.CreateClient();

        // Act: Send a request to the health check endpoint.
        var response = await client.GetAsync("/health");

        // Assert: Verify the response status is 200 OK.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Read the JSON response.
        var result = await response.Content
            .ReadFromJsonAsync<HealthCheckResponse>();

        // Assert: Verify the gateway reports Healthy.
        Assert.NotNull(result);
        Assert.Equal("Healthy", result.Status);
    }

    [Fact]
    public async Task UnknownRoute_ShouldReturn404()
    {
        // Arrange: Start the gateway in the Testing environment.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        using var client = factory.CreateClient();

        // Act: Request a route that does not exist.
        var response = await client.GetAsync("/api/unknown");

        // Assert: Verify that Ocelot rejects the unknown route.
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task HealthCheck_ShouldReturnUniqueCorrelationId()
    {
        // Arrange: Start the gateway in the Testing environment.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        using var client = factory.CreateClient();

        // Act: Send two requests to the health check endpoint.
        var firstResponse = await client.GetAsync("/health");
        var secondResponse = await client.GetAsync("/health");

        // Assert: Both requests should succeed.
        Assert.Equal(HttpStatusCode.OK, firstResponse.StatusCode);
        Assert.Equal(HttpStatusCode.OK, secondResponse.StatusCode);

        // Assert: Both responses should contain a correlation ID.
        Assert.True(firstResponse.Headers.TryGetValues(
            "X-Correlation-ID", out var firstValues));

        Assert.True(secondResponse.Headers.TryGetValues(
            "X-Correlation-ID", out var secondValues));

        var firstId = Assert.Single(firstValues);
        var secondId = Assert.Single(secondValues);

        // Assert: Correlation IDs must be valid GUIDs.
        Assert.True(Guid.TryParse(firstId, out _));
        Assert.True(Guid.TryParse(secondId, out _));

        // Assert: Every request must have a different correlation ID.
        Assert.NotEqual(firstId, secondId);
    }

    [Fact]
    public async Task ProtectedRoute_WithoutToken_ShouldReturn401()
    {
        // Arrange: Start the gateway in the Testing environment.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        using var client = factory.CreateClient();

        // Act: Request a protected endpoint without an access token.
        var response = await client.GetAsync("/api/roles");

        // Assert: The gateway must reject unauthenticated requests.
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }


    [Fact]
    public async Task ProtectedRoute_WithInvalidToken_ShouldReturn401()
    {
        // Arrange: Start the gateway in the Testing environment.
        using var factory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");
            });

        using var client = factory.CreateClient();

        // Add an invalid Bearer token to the request.
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue(
                "Bearer",
                "invalid-jwt-token");

        // Act: Request a protected endpoint with an invalid token.
        var response = await client.GetAsync("/api/roles");

        // Assert: The gateway must reject invalid access tokens.
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed class HealthCheckResponse
    {
        public string Status { get; set; } = string.Empty;
    }
}
