using System.Diagnostics;
using System.Text.Json;
using Application.Exceptions;

namespace Api.Middleware;

public class GlobalExceptionMiddleware
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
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
        catch (Exception ex)
        {
            await HandleAsync(context, ex);
        }
    }

    private async Task HandleAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = Map(exception);

        if (statusCode >= StatusCodes.Status500InternalServerError)
        {
            _logger.LogError(exception,
                "Unhandled exception processing {Method} {Path}",
                context.Request.Method, context.Request.Path);
        }
        else
        {
            _logger.LogWarning(exception,
                "Handled exception ({StatusCode}) for {Method} {Path}: {Message}",
                statusCode, context.Request.Method, context.Request.Path, exception.Message);
        }

        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var payload = new ErrorResponse(message, statusCode, traceId);

        await JsonSerializer.SerializeAsync(context.Response.Body, payload, JsonOptions);
    }

    private static (int StatusCode, string Message) Map(Exception exception) => exception switch
    {
        ValidationException v => (StatusCodes.Status400BadRequest, v.Message),
        UnauthorizedException u => (StatusCodes.Status401Unauthorized, u.Message),
        ForbiddenException f => (StatusCodes.Status403Forbidden, f.Message),
        NotFoundException n => (StatusCodes.Status404NotFound, n.Message),
        ConflictException c => (StatusCodes.Status409Conflict, c.Message),
        _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.")
    };

    private sealed record ErrorResponse(string Message, int StatusCode, string? TraceId);
}

public static class GlobalExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseGlobalExceptionMiddleware(this IApplicationBuilder app)
        => app.UseMiddleware<GlobalExceptionMiddleware>();
}
