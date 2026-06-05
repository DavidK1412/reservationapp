using System.Net;
using System.Text.Json;
using ReservationApp.Application.Abstractions.Idempotency;
using ReservationApp.Application.Exceptions;
using ReservationApp.Domain.Exceptions;

namespace ReservationApp.Api.Middleware;

public sealed class ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception exception)
        {
            await HandleExceptionAsync(context, exception);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        logger.LogError(exception, "Unhandled exception");

        var (statusCode, title) = exception switch
        {
            ValidationException => (HttpStatusCode.BadRequest, "Validation error"),
            NotFoundException => (HttpStatusCode.NotFound, "Not found"),
            DuplicateReservationException => (HttpStatusCode.Conflict, "Duplicate reservation"),
            IdempotencyKeyAlreadyUsedException => (HttpStatusCode.Conflict, "Idempotency key already used"),
            InvalidReservationStateException => (HttpStatusCode.Conflict, "Invalid state transition"),
            ArgumentException => (HttpStatusCode.BadRequest, "Invalid argument"),
            _ => (HttpStatusCode.InternalServerError, "Internal server error")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var payload = new
        {
            title,
            detail = exception.Message,
            status = (int)statusCode
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}
