using System.Net;
using System.Text.Json;
using TaskManagement.Core.DTOs.Common;

namespace TaskManagement.API.Middleware;

/// <summary>
/// Catches all unhandled exceptions and returns a standard ApiResponse envelope.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next   = next;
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
            _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message) = exception switch
        {
            KeyNotFoundException        => (HttpStatusCode.NotFound,            exception.Message),
            UnauthorizedAccessException => (HttpStatusCode.Forbidden,           exception.Message),
            InvalidOperationException   => (HttpStatusCode.BadRequest,          exception.Message),
            ArgumentException           => (HttpStatusCode.BadRequest,          exception.Message),
            _                           => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = (int)statusCode;

        var response = ApiResponse<object>.Fail(message, new[] { exception.Message });
        var json     = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        return context.Response.WriteAsync(json);
    }
}
