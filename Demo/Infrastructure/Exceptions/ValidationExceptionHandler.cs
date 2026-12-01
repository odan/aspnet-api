namespace Demo.Infrastructure.Exceptions;

using System.Text.Json;

using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class ValidationExceptionHandler(
    ILogger<ValidationExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken ct)
    {
        if (exception is not ValidationException validationException)
        {
            return false;
        }

        logger.LogWarning(
            exception,
            "Validation failed for request {Method} {Path}",
            context.Request.Method,
            context.Request.Path);

        context.Response.StatusCode = StatusCodes.Status400BadRequest;

        var problem = new ValidationProblemDetails(ToErrors(validationException.Errors))
        {
            Status = StatusCodes.Status400BadRequest,
            Title = "One or more validation errors occurred.",
        };

        await context.Response.WriteAsJsonAsync(problem, ct);
        return true;
    }

    private static Dictionary<string, string[]> ToErrors(
        IEnumerable<FluentValidation.Results.ValidationFailure> failures)
    {
        return failures
            .Select(failure =>
            {
                var key = failure.PropertyName.Length == 0
                    ? "general"
                    : JsonNamingPolicy.CamelCase.ConvertName(failure.PropertyName);
                return new { Key = key, Message = failure.ErrorMessage };
            })
            .GroupBy(item => item.Key)
            .ToDictionary(
                group => group.Key,
                group => group.Select(item => item.Message).Distinct().ToArray());
    }

}
