using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger
) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext context,
        Exception exception,
        CancellationToken cancellationToken)
    {
        logger.LogError(exception, "Unhandled exception");

        var problem = new ProblemDetails
        {
            Status = StatusCodes.Status500InternalServerError,
            Title = "Internal Server Error",
            Detail = "An unexpected error occurred.",
            Instance = context.Request.Path,
        };

        problem.Extensions["traceId"] = context.TraceIdentifier;
        // problem.Extensions["debugException"] = exception.ToString();

        context.Response.StatusCode = problem.Status.Value;

        await context.Response.WriteAsJsonAsync(
            problem,
            cancellationToken
        );

        return true;
    }
}