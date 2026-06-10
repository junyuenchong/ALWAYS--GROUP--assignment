using System.Net;
using System.Text.Json;
using Api.Common;

namespace Api.Middlewares;

/*
 * Global exception handler — catches unhandled errors and returns JSON
 * with a friendly message so the mobile app never shows raw exceptions.
 */
public class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var (statusCode, message) = MapException(ex);
            logger.LogError(ex, "Unhandled error — returning {StatusCode} to client", statusCode);
            await WriteResponse(context, statusCode, message);
        }
    }

    // Known exception types get a clear message; everything else uses a safe generic text
    private static (int StatusCode, string Message) MapException(Exception ex) => ex switch
    {
        ArgumentNullException => ((int)HttpStatusCode.BadRequest, ApiErrorMessages.InvalidInput),
        ArgumentException => ((int)HttpStatusCode.BadRequest, FriendlyOrDefault(ex.Message, ApiErrorMessages.InvalidInput)),
        KeyNotFoundException => ((int)HttpStatusCode.NotFound, ApiErrorMessages.NotFound),
        UnauthorizedAccessException => ((int)HttpStatusCode.Unauthorized, ApiErrorMessages.InvalidCredentials),
        InvalidOperationException => ((int)HttpStatusCode.BadRequest, FriendlyOrDefault(ex.Message, ApiErrorMessages.BadRequest)),
        _ => ((int)HttpStatusCode.InternalServerError, ApiErrorMessages.Unexpected)
    };

    // Use developer message only when it looks safe (short, no paths/stack words)
    private static string FriendlyOrDefault(string? message, string fallback)
    {
        if (string.IsNullOrWhiteSpace(message) || message.Length > 200)
            return fallback;

        var lower = message.ToLowerInvariant();
        if (lower.Contains("exception") || lower.Contains("stack") || lower.Contains('\\'))
            return fallback;

        return message;
    }

    private static async Task WriteResponse(HttpContext context, int statusCode, string message)
    {
        if (context.Response.HasStarted)
            return;

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsync(
            JsonSerializer.Serialize(new ApiErrorResponse(message)));
    }
}
