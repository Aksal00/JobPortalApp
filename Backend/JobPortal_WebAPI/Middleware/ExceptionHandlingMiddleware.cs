// Middleware/ExceptionHandlingMiddleware.cs
using JobPortal_WebAPI.Exceptions;
using JobPortal_WebAPI.Models;
using System.Net;
using System.Text.Json;

namespace JobPortal_WebAPI.Middleware
{
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            _logger.LogError(exception, "An error occurred: {Message}", exception.Message);

            var errorResponse = exception switch
            {
                DuplicateEmailException => new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Conflict,
                    Message = exception.Message
                },
                DuplicateUsernameException => new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.Conflict,
                    Message = exception.Message
                },
                DatabaseException => new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "A database error occurred.",
                    Details = exception.Message
                },
                ArgumentNullException => new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.BadRequest,
                    Message = "Invalid input.",
                    Details = exception.Message
                },
                _ => new ErrorResponse
                {
                    StatusCode = (int)HttpStatusCode.InternalServerError,
                    Message = "An unexpected error occurred.",
                    Details = exception.Message
                }
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = errorResponse.StatusCode;

            var jsonResponse = JsonSerializer.Serialize(errorResponse);
            await context.Response.WriteAsync(jsonResponse);
        }
    }
}