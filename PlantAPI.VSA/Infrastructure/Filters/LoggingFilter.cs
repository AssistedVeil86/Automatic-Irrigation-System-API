using System.Diagnostics;

namespace PlantAPI.VSA.Infrastructure.Filters;

public class LoggingFilter : IEndpointFilter
{
    private readonly ILogger<LoggingFilter> _logger;

    public LoggingFilter(ILogger<LoggingFilter> logger)
    {
        _logger =  logger;
    }
    
    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var endpoint = context.HttpContext.GetEndpoint();
        var endpointName = endpoint is RouteEndpoint routeEndpoint ? routeEndpoint.RoutePattern.RawText : "Unknown Endpoint";

        var stopwatch = Stopwatch.StartNew();
        
        _logger.LogInformation("Endpoint {EndpointName} starting.", endpointName);

        var result = await next(context);
        
        stopwatch.Stop();
        
        var statusCode = context.HttpContext.Response.StatusCode;

        _logger.LogInformation(
            "Endpoint {EndpointName} finished with status {StatusCode} in {ElapsedMilliseconds}ms.",
            endpointName,
            statusCode,
            stopwatch.ElapsedMilliseconds);
        
        return result;
    }
}