using CarRentalSystem.Core.Common.Exceptions;
using CarRentalSystem.Core.DTOs;
using System.Text.Json;

namespace CarRentalSystem.API.Middleware;

/// <summary>
/// Middleware that handles all unhandled exceptions globally
/// and returns a standardized JSON error response.
/// </summary>
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExceptionMiddleware"/> class.
    /// </summary>
    /// <param name="next">The next middleware in the request pipeline.</param>
    /// <param name="logger">Logger used to record exception details.</param>
    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Processes the incoming HTTP request and handles any exceptions
    /// thrown during request execution.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status404NotFound,
                ex.Message);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status400BadRequest,
                ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status401Unauthorized,
                ex.Message);
        }
        catch (BadRequestException ex)
        {
            _logger.LogWarning(
                ex,
                ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status400BadRequest,
                ex.Message);
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status409Conflict,
                ex.Message);
        }
        catch (ForbiddenException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            await HandleExceptionAsync(
                context,
                StatusCodes.Status403Forbidden,
                ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(
                ex,
                "Unhandled exception occurred");

            await HandleExceptionAsync(
                context,
                StatusCodes.Status500InternalServerError,
                ex.ToString());
        }
    }

    /// <summary>
    /// Creates and writes a standardized JSON error response
    /// to the HTTP response.
    /// </summary>
    /// <param name="context">The current HTTP context.</param>
    /// <param name="statusCode">The HTTP status code.</param>
    /// <param name="message">The error message.</param>
    /// <returns>A task representing the asynchronous write operation.</returns>
    private static async Task HandleExceptionAsync(
        HttpContext context,
        int statusCode,
        string message)
    {
        context.Response.ContentType =
            "application/json";

        context.Response.StatusCode =
            statusCode;

        ErrorResponseDto response =
            new ErrorResponseDto
            {
                StatusCode = statusCode,
                Message = message
            };

        await context.Response.WriteAsync(
            JsonSerializer.Serialize(response));
    }
}