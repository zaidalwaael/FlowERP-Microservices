using System.Text.Json;

namespace FlowERP.Gateway.Tests;

public sealed class RoutingConfigurationTests
{
    [Fact]
    public void OcelotConfiguration_ShouldContainLoginRoute()
    {
        // Arrange: Locate the gateway routing configuration.
        var projectDirectory = Path.GetFullPath(
            Path.Combine(
                AppContext.BaseDirectory,
                "../../../../FlowERP.Gateway.Api"));

        var configurationPath = Path.Combine(
            projectDirectory,
            "ocelot.json");

        // Act: Read the configured routes.
        using var document = JsonDocument.Parse(
            File.ReadAllText(configurationPath));

        var routes = document.RootElement
            .GetProperty("Routes")
            .EnumerateArray();

        // Assert: Verify the login route is configured.
        Assert.Contains(routes, route =>
            route.GetProperty("UpstreamPathTemplate")
                .GetString() == "/api/auth/login"
            &&
            route.GetProperty("UpstreamHttpMethod")
                .EnumerateArray()
                .Any(method => method.GetString() == "POST")
            &&
            route.GetProperty("DownstreamPathTemplate")
                .GetString() == "/api/auth/login");
    }
}