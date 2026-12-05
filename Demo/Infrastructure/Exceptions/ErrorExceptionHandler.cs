namespace Demo.Infrastructure.Exceptions;

using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class ErrorExceptionHandler(
    ILogger<ErrorExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (exception is BadHttpRequestException badHttpRequestException)
        {
            logger.LogWarning(
                badHttpRequestException,
                "Invalid HTTP request {Method} {Path}",
                context.Request.Method,
                context.Request.Path);

            context.Response.StatusCode = badHttpRequestException.StatusCode;
            context.Response.ContentType = "application/problem+json";

            var badRequestProblem = new ProblemDetails
            {
                Title = "Invalid request",
                Status = badHttpRequestException.StatusCode,
                Detail = "The request could not be read.",
            };

            await context.Response.WriteAsJsonAsync(badRequestProblem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
            return true;
        }

        logger.LogError(
            exception,
            "Unhandled exception for request {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Title = "Server error",
            Status = StatusCodes.Status500InternalServerError,
            Detail = "An unexpected error occurred",
        };

        await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json", cancellationToken: cancellationToken);
        return true;
    }
}
