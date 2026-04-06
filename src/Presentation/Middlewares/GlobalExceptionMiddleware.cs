using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace Presentation.APi.Middlewares
{
    public class GlobalExceptionMiddleware(
        RequestDelegate next,
        ILogger<GlobalExceptionMiddleware> logger,
        IHostEnvironment environment)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Unhandled exception while processing request");

                if (context.Response.HasStarted)
                {
                    throw;
                }

                var (statusCode, title, detail) = MapException(ex, environment.IsDevelopment());

                context.Response.StatusCode = statusCode;
                context.Response.ContentType = "application/problem+json";

                var problem = new ProblemDetails
                {
                    Status = statusCode,
                    Title = title,
                    Detail = detail,
                    Instance = context.Request.Path
                };
                problem.Extensions["traceId"] = context.TraceIdentifier;

                await context.Response.WriteAsJsonAsync(problem);
            }
        }

        private static (int StatusCode, string Title, string Detail) MapException(Exception exception, bool includeSensitiveDetails)
        {
            return exception switch
            {
                ArgumentException ex => (
                    StatusCodes.Status400BadRequest,
                    "Bad request",
                    ex.Message),

                InvalidOperationException ex => (
                    StatusCodes.Status400BadRequest,
                    "Invalid operation",
                    ex.Message),

                FormatException ex => (
                    StatusCodes.Status400BadRequest,
                    "Invalid format",
                    ex.Message),

                KeyNotFoundException ex => (
                    StatusCodes.Status404NotFound,
                    "Resource not found",
                    ex.Message),

                UnauthorizedAccessException ex => (
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    ex.Message),

                SecurityTokenException ex => (
                    StatusCodes.Status401Unauthorized,
                    "Invalid token",
                    ex.Message),

                NotImplementedException ex => (
                    StatusCodes.Status501NotImplemented,
                    "Not implemented",
                    ex.Message),

                _ => (
                    StatusCodes.Status500InternalServerError,
                    "Server error",
                    includeSensitiveDetails
                        ? exception.Message
                        : "An unexpected error occurred while processing the request.")
            };
        }
    }
}
