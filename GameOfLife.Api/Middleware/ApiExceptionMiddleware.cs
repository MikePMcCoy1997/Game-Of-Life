using System.Net;
using System.Text.Json;
using GameOfLife.Core.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace GameOfLife.Api.Middleware
{
    public class ApiExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ApiExceptionMiddleware> _logger;

        public ApiExceptionMiddleware(RequestDelegate next, ILogger<ApiExceptionMiddleware> logger)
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

        private Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            int statusCode = (int)HttpStatusCode.BadRequest;
            string message = exception.Message;
            var errorCode = "error.unknown";
            var details = (string?)null;

            if (exception is CycleDetectedException)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                errorCode = "game.cycle_detected";
            }
            else if (exception is MaxIterationsExceededException)
            {
                statusCode = (int)HttpStatusCode.RequestTimeout;
                errorCode = "game.max_iterations_exceeded";
            }
            else
            {
                statusCode = (int)HttpStatusCode.InternalServerError;
                message = "An unexpected error occurred.";
                errorCode = "error.internal";
                details = exception.ToString();
            }

            context.Response.StatusCode = statusCode;

            var correlationId = context.TraceIdentifier;

            var payload = JsonSerializer.Serialize(new { error = new { code = errorCode, message, details, correlationId } });

            _logger.LogError(exception, "Unhandled exception (correlationId={CorrelationId})", correlationId);

            return context.Response.WriteAsync(payload);
        }
    }
}
