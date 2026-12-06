
using Accounting.API.Middleware;
using Accounting.FixedAssets.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace Accounting.API.Middleware;

public sealed class GlobalExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlingMiddleware> _logger;

    public GlobalExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception exception)
        {
            if (context.Response.HasStarted)
                throw;

            var (statusCode, title, detail) = exception switch
            {
                FixedAssetIntercompanySettingsConcurrencyException =>
                    (StatusCodes.Status409Conflict,
                     "Concurrency conflict",
                     exception.Message),

                ArgumentException =>
                    (StatusCodes.Status400BadRequest,
                     "Invalid request",
                     exception.Message),

                UnauthorizedAccessException =>
                    (StatusCodes.Status403Forbidden,
                     "Forbidden",
                     "You are not authorized to perform this action."),

                KeyNotFoundException =>
                    (StatusCodes.Status404NotFound,
                     "Resource not found",
                     exception.Message),

                _ =>
                    (StatusCodes.Status500InternalServerError,
                     "Internal server error",
                     "An unexpected server error occurred.")
            };

            if (statusCode >= 500)
            {
                _logger.LogError(
                    exception,
                    "Unhandled exception. TraceId: {TraceId}",
                    context.TraceIdentifier);
            }
            else
            {
                _logger.LogWarning(
                    exception,
                    "Request failed with status {StatusCode}. TraceId: {TraceId}",
                    statusCode,
                    context.TraceIdentifier);
            }

            context.Response.Clear();
            context.Response.StatusCode = statusCode;

            var problem = new ProblemDetails
            {
                Status = statusCode,
                Title = title,
                Detail = detail,
                Instance = context.Request.Path
            };

            problem.Extensions["traceId"] = context.TraceIdentifier;

            await context.Response.WriteAsJsonAsync(
                problem,
                cancellationToken: context.RequestAborted);
        }
    }
}
