using Microsoft.AspNetCore.Diagnostics;
using System.Net;
using DotnetApiTemplatev10.Models.Responses;
using DotnetApiTemplatev10.Models.Exceptions;

namespace DotnetApiTemplatev10.Middlewares;

public class GlobalExceptionHandling : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandling> _logger;
    private readonly IWebHostEnvironment _env;

    public GlobalExceptionHandling(
        IWebHostEnvironment env,
        ILogger<GlobalExceptionHandling> logger)
    {
        _env = env;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var traceId = context.TraceIdentifier;

        HttpStatusCode statusCode;
        ApiResponse<object> response;

        switch (exception)
        {
            case AppException appException:

                statusCode = (HttpStatusCode)appException.StatusCode;

                response = ApiResponse<object>.Fail(
                    message: appException.Message
                );

                break;

            case ArgumentException:

                statusCode = HttpStatusCode.BadRequest;

                response = ApiResponse<object>.Fail(
                    message: "Invalid request"
                );

                break;

            case UnauthorizedAccessException:

                statusCode = HttpStatusCode.Unauthorized;

                response = ApiResponse<object>.Fail(
                    message: "Unauthorized access"
                );

                break;

            case KeyNotFoundException:

                statusCode = HttpStatusCode.NotFound;

                response = ApiResponse<object>.Fail(
                    message: "Resource not found"
                );

                break;

            default:

                statusCode = HttpStatusCode.InternalServerError;

                response = ApiResponse<object>.Fail(
                    message: "Something went wrong",
                    errors: _env.IsDevelopment()? [exception.Message] : ["Internal server error"]
                );

                break;
        }

        _logger.LogError(exception, "Unhandled exception occurred. TraceId: {TraceId}", traceId);

        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(response, cancellationToken);

        return true;
    }
}