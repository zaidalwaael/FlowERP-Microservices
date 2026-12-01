
namespace FlowERP.Identity.Api.Middleware;

public sealed class CorrelationIdMiddleware(
    RequestDelegate next,
    ILogger<CorrelationIdMiddleware> logger)
{
    private const string HeaderName = "X-Correlation-ID";

    public async Task InvokeAsync(HttpContext context)
    {
        // Read the correlation ID forwarded by the API Gateway.
        var correlationId = context.Request.Headers[HeaderName]
            .FirstOrDefault();

        // Generate an ID when the service is called directly.
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            correlationId = Guid.NewGuid().ToString();
        }

        // Make the correlation ID available to later middleware.
        context.Request.Headers[HeaderName] = correlationId;

        // Return the correlation ID in the response.
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationId;
            return Task.CompletedTask;
        });

        // Attach the correlation ID to the logging scope.
        using (logger.BeginScope(new Dictionary<string, object>
        {
            ["CorrelationId"] = correlationId
        }))
        {
            // Log the request with its correlation ID.
            logger.LogInformation(
                "Identity request {Method} {Path} | CorrelationId: {CorrelationId}",
                context.Request.Method,
                context.Request.Path,
                correlationId);

            await next(context);
        }
    }
}
