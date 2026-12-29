
using System.Diagnostics;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Load the gateway routes based on the current environment.
var ocelotFile = builder.Environment.EnvironmentName switch
{
    "Testing" => "ocelot.Testing.json",
    "Docker" => "ocelot.Docker.json",
    _ => "ocelot.json"
};

// Require the routing configuration in every environment.
builder.Configuration.AddJsonFile(
    ocelotFile,
    optional: false);

// Read the expected issuer, audience, and signing key.
var issuer = builder.Configuration["Jwt:Issuer"]
    ?? throw new InvalidOperationException("Jwt:Issuer is missing.");

var audience = builder.Configuration["Jwt:Audience"]
    ?? throw new InvalidOperationException("Jwt:Audience is missing.");

var secretKey = builder.Configuration["Jwt:SecretKey"]
    ?? throw new InvalidOperationException("Jwt:SecretKey is missing.");

// Decode the Base64 JWT signing key.
var signingKey = new SymmetricSecurityKey(
    Convert.FromBase64String(secretKey));

// Register JWT Bearer authentication.
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateLifetime = true,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey
        };
    });

// Register health check services.
builder.Services.AddHealthChecks();

// Register Ocelot services.
builder.Services.AddOcelot(builder.Configuration);

var app = builder.Build();

// Generate a unique correlation ID for each incoming request.
app.Use(async (context, next) =>
{
    // Create a new unique identifier for the request.
    var correlationId = Guid.NewGuid().ToString();

    // Make the identifier available to downstream middleware.
    context.Request.Headers["X-Correlation-ID"] = correlationId;

    // Return the correlation ID to the client.
    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Correlation-ID"] = correlationId;
        return Task.CompletedTask;
    });

    // Include the correlation ID in structured logs.
    using (app.Logger.BeginScope(new Dictionary<string, object>
    {
        ["CorrelationId"] = correlationId
    }))
    {
        await next(context);
    }
});

// Log incoming HTTP requests and their results.
app.Use(async (context, next) =>
{
    var stopwatch = Stopwatch.StartNew();

    try
    {
        // Continue processing the request.
        await next(context);
    }
    finally
    {
        // Measure the total time spent processing the request.
        stopwatch.Stop();

        // Record the method, path, status code, and duration.
        app.Logger.LogInformation(
            "HTTP {Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms | CorrelationId: {CorrelationId}",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.Elapsed.TotalMilliseconds,
            context.Request.Headers["X-Correlation-ID"].ToString());
    }
});

// Handle health check requests before Ocelot routing.
app.UseHealthChecks("/health", new HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        // Return the current health status as JSON.
        await context.Response.WriteAsJsonAsync(new
        {
            status = report.Status.ToString()
        });
    }
});

// Authenticate incoming requests before Ocelot routing.
app.UseAuthentication();

// Handle API Gateway routing.
await app.UseOcelot();

await app.RunAsync();

// Expose the application entry point to integration tests.
public partial class Program
{
}
