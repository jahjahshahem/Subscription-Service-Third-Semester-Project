using API.DTOs.Constants;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace API.Middleware;

/// <summary>
/// Provides centralized handling for unhandled exceptions using the IExceptionHandler interface.
/// </summary>
internal sealed class GlobalExceptionHandler : IExceptionHandler {
    private readonly IHostEnvironment _env;
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(IHostEnvironment env, ILogger<GlobalExceptionHandler> logger) {
        _env = env;
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken) {
        _logger.LogError(exception, "Unhandled exception: {Message}", exception.Message);

        var (status, type, title, detail) = MapException(exception);

        var problem = new ProblemDetails {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = httpContext.Request.Path
        };

        // Include trace ID for cross-system correlation.
        problem.Extensions["traceId"] = httpContext.TraceIdentifier;

        httpContext.Response.StatusCode = status;

        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);

        return true;
    }

    private (int status, string type, string title, string detail) MapException(Exception? exception) {
        if (exception is null)
            return (
                StatusCodes.Status500InternalServerError,
                ProblemTypes.InternalError,
                "Internal Server Error",
                "An unexpected error occurred."
            );

        return exception switch {
            ArgumentException => (
                StatusCodes.Status400BadRequest,
                ProblemTypes.InvalidArgument,
                "Invalid Request Data",
                GetDetail(exception)
            ),

            KeyNotFoundException => (
                StatusCodes.Status404NotFound,
                ProblemTypes.NotFound,
                "Resource Not Found",
                GetDetail(exception)
            ),

            UnauthorizedAccessException => (
                StatusCodes.Status403Forbidden,
                ProblemTypes.AccessDenied,
                "Access Denied",
                GetDetail(exception)
            ),

            _ => (
                StatusCodes.Status500InternalServerError,
                ProblemTypes.InternalError,
                "Internal Server Error",
                _env.IsDevelopment()
                    ? exception.Message
                    : "An unexpected error occurred."
            )
        };
    }

    private string GetDetail(Exception ex)
        => _env.IsDevelopment() ? ex.Message : "An error occurred processing your request.";
}