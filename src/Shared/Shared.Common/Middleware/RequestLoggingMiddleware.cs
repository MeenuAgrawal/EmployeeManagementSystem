using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Shared.Commom;

public class RequestLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;
    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopWatch = Stopwatch.StartNew();
        _logger.LogInformation("Incomming Request {Method} {Path}",
        context.Request.Method,
        context.Request.Path);

        await _next(context);

        stopWatch.Stop();
        _logger.LogInformation("Outgoing Response {StatucCode} completed in {ElaspedMilliSecond}",
         context.Response.StatusCode,
         stopWatch.ElapsedMilliseconds);
    }
}
