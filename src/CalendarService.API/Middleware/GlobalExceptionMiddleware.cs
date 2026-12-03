using System.Net;
using CalendarService.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CalendarService.API.Middleware;

public sealed class GlobalExceptionMiddleware(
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
        catch (DomainValidationException ex)
        {
            logger.LogWarning(ex, "Validation error processing {Method} {Path}", context.Request.Method, context.Request.Path);
            var problem = new ProblemDetails
            {
                Status = (int)HttpStatusCode.BadRequest,
                Title = "Validation Failed",
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7807",
                Instance = context.Request.Path
            };
            if (ex.Errors.Count > 0)
            {
                problem.Extensions["errors"] = ex.Errors;
            }

            context.Response.StatusCode = (int)HttpStatusCode.BadRequest;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
        catch (CalendarNotFoundException ex)
        {
            logger.LogWarning(ex, "Resource not found: {Path}", context.Request.Path);
            var problem = new ProblemDetails
            {
                Status = (int)HttpStatusCode.NotFound,
                Title = "Calendar Not Found",
                Detail = ex.Message,
                Type = "https://tools.ietf.org/html/rfc7807",
                Instance = context.Request.Path
            };

            context.Response.StatusCode = (int)HttpStatusCode.NotFound;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception processing {Method} {Path}", context.Request.Method, context.Request.Path);
            var problem = new ProblemDetails
            {
                Status = (int)HttpStatusCode.InternalServerError,
                Title = "Internal Server Error",
                Detail = environment.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                Type = "https://tools.ietf.org/html/rfc7807",
                Instance = context.Request.Path
            };

            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            context.Response.ContentType = "application/problem+json";
            await context.Response.WriteAsJsonAsync(problem);
        }
    }
}
