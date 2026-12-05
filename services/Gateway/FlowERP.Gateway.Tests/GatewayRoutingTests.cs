
using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;

namespace FlowERP.Gateway.Tests;

public sealed class GatewayRoutingTests
{
    [Fact]
    public async Task LoginRoute_ShouldForwardRequestToDownstreamService()
    {
        // Arrange: Start a mock service on an available dynamic port.
        using var mockServer = WireMockServer.Start();

        // Configure the mock service to accept login requests.
        mockServer
            .Given(Request.Create()
                .WithPath("/api/auth/login")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithHeader("Content-Type", "application/json")
                .WithBody("""
                {
                    "accessToken": "mock-access-token"
                }
                """));

        // Start the gateway with the mock service's port.
        using var factory = CreateGatewayFactory(mockServer.Port);

        using var client = factory.CreateClient();

        // Act: Send the login request through the gateway.
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "test@example.com",
                password = "TestPassword123!"
            });

        // Assert: Verify the gateway returns the downstream response.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var responseBody = await response.Content.ReadAsStringAsync();

        Assert.Contains("mock-access-token", responseBody);

        // Assert: Verify the mock service received the request.
        Assert.Single(mockServer.LogEntries);
    }

    [Fact]
    public async Task LoginRoute_ShouldForwardCorrelationIdToDownstreamService()
    {
        // Arrange: Start a mock service on an available dynamic port.
        using var mockServer = WireMockServer.Start();

        // Configure the mock service to accept login requests.
        mockServer
            .Given(Request.Create()
                .WithPath("/api/auth/login")
                .UsingPost())
            .RespondWith(Response.Create()
                .WithStatusCode(200)
                .WithBody("Login request received"));

        // Start the gateway with the mock service's port.
        using var factory = CreateGatewayFactory(mockServer.Port);

        using var client = factory.CreateClient();

        // Act: Send the request through the gateway.
        var response = await client.PostAsJsonAsync(
            "/api/auth/login",
            new
            {
                email = "test@example.com",
                password = "TestPassword123!"
            });

        // Assert: Verify the gateway returns 200 OK.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Read the correlation ID returned to the client.
        Assert.True(response.Headers.TryGetValues(
            "X-Correlation-ID", out var correlationIds));

        var correlationId = Assert.Single(correlationIds);

        // Assert: Verify the correlation ID is a valid GUID.
        Assert.True(Guid.TryParse(correlationId, out _));


        // Read the request received by the mock service.
        var receivedRequest =
            Assert.Single(mockServer.LogEntries).RequestMessage;

        // Assert: Verify the request is not null.
        Assert.NotNull(receivedRequest);

        // Assert: Verify the request headers are not null.
        Assert.NotNull(receivedRequest.Headers);

        // Assert: Verify the same correlation ID reached downstream.
        Assert.True(receivedRequest.Headers.TryGetValue(
            "X-Correlation-ID", out var forwardedIds));

        // Assert: Verify the forwarded header values are not null.
        Assert.NotNull(forwardedIds);

        Assert.Contains(correlationId, forwardedIds);

    }

    private static WebApplicationFactory<Program> CreateGatewayFactory(int port)
    {
        // Start the gateway using the Testing environment.
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Testing");

                // Override the downstream ports for this test.
                builder.ConfigureAppConfiguration((context, configuration) =>
                {
                    configuration.AddInMemoryCollection(
                        new Dictionary<string, string?>
                        {
                            ["Routes:0:DownstreamHostAndPorts:0:Port"] =
                                port.ToString(),

                            ["Routes:1:DownstreamHostAndPorts:0:Port"] =
                                port.ToString()
                        });
                });
            });
    }
}

