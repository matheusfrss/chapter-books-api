using System.ComponentModel.DataAnnotations;
using Chapter.Application.Auth;
using Chapter.Application.Books;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Request failed. TraceId: {TraceId}", context.TraceIdentifier);
            if (context.Response.HasStarted)
                throw;

            var (status, title, detail) = exception switch
            {
                DuplicateEmailException => (StatusCodes.Status409Conflict, "Email already registered", exception.Message),
                DuplicateIsbnException => (StatusCodes.Status409Conflict, "ISBN already registered", exception.Message),
                ValidationException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
                ArgumentException => (StatusCodes.Status400BadRequest, "Invalid request", exception.Message),
                _ => (StatusCodes.Status500InternalServerError, "Unexpected server error",
                    "The request could not be completed.")
            };

            context.Response.Clear();
            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(new ProblemDetails
            {
                Type = "about:blank",
                Title = title,
                Status = status,
                Detail = detail,
                Instance = context.Request.Path,
                Extensions = { ["traceId"] = context.TraceIdentifier }
            }, cancellationToken: context.RequestAborted);
        }
    }
}
