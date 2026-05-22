using System;
using System.Diagnostics;

namespace DotnetApiTemplatev10.Middlewares;

public class RequestTimingMiddleware(RequestDelegate next, ILogger<RequestTimingMiddleware> logger)
{
  private readonly RequestDelegate _next = next;
  private readonly ILogger<RequestTimingMiddleware> _logger = logger;

  public async Task InvokeAsync(HttpContext context)
  {
    var stopwatch = Stopwatch.StartNew();

    await _next(context);

    stopwatch.Stop();

    _logger.LogInformation(
            "Request {Method} {Path} completed in {Elapsed} ms",
            context.Request.Method,
            context.Request.Path,
            stopwatch.ElapsedMilliseconds
        );
  }
}
