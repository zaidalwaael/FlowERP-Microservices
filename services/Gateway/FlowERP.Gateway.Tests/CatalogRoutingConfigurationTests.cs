
using System.Text.Json;

namespace FlowERP.Gateway.Tests;

public sealed class CatalogRoutingConfigurationTests
{
    [Theory]
    [InlineData("ocelot.json", "https", "localhost", 7012)]
    [InlineData("ocelot.Docker.json", "http", "flowerp-catalog", 8080)]
    [InlineData("ocelot.Testing.json", "http", "localhost", 5189)]
    public void CatalogRoutes_ShouldExistAndRequireBearerToken(
        string fileName,
        string expectedScheme,
        string expectedHost,
        int expectedPort)
    {
        var apiDirectory = Path.GetFullPath(Path.Combine(
            AppContext.BaseDirectory,
            "../../../../FlowERP.Gateway.Api"));

        using var document = JsonDocument.Parse(
            File.ReadAllText(Path.Combine(apiDirectory, fileName)));

        var routes = document.RootElement
            .GetProperty("Routes")
            .EnumerateArray()
            .ToList();

        var expected = new (string Path, string[] Methods)[]
        {
            ("/api/categories", ["GET", "POST"]),
            ("/api/categories/{id}", ["GET", "PUT"]),
            ("/api/categories/{id}/activate", ["PATCH"]),
            ("/api/categories/{id}/deactivate", ["PATCH"]),
            ("/api/products", ["GET", "POST"]),
            ("/api/products/{id}", ["GET", "PUT"]),
            ("/api/products/{id}/price", ["PATCH"]),
            ("/api/products/{id}/activate", ["PATCH"]),
            ("/api/products/{id}/deactivate", ["PATCH"])
        };

        foreach (var (path, expectedMethods) in expected)
        {
            // Find exactly one route matching the upstream path.
            var route = Assert.Single(routes, r =>
                r.GetProperty("UpstreamPathTemplate")
                    .GetString() == path);

            var methods = route
                .GetProperty("UpstreamHttpMethod")
                .EnumerateArray()
                .Select(x => x.GetString())
                .ToArray();

            Assert.Equal(expectedMethods, methods);

            Assert.Equal(
                path,
                route.GetProperty("DownstreamPathTemplate").GetString());

            Assert.Equal(
                expectedScheme,
                route.GetProperty("DownstreamScheme").GetString());

            var downstream = route
                .GetProperty("DownstreamHostAndPorts")[0];

            Assert.Equal(
                expectedHost,
                downstream.GetProperty("Host").GetString());

            Assert.Equal(
                expectedPort,
                downstream.GetProperty("Port").GetInt32());

            var auth = route
                .GetProperty("AuthenticationOptions")
                .GetProperty("AuthenticationProviderKeys")
                .EnumerateArray()
                .Select(x => x.GetString())
                .ToArray();

            Assert.Contains("Bearer", auth);
        }
    }
}
