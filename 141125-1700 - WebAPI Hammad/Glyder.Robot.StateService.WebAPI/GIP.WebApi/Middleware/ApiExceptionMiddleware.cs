using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using GIP.WebApi.Models;

namespace GIP.WebApi.Middleware
{
    /// <summary>
    /// Catches unhandled exceptions and returns a consistent { error, message } JSON so the frontend can show a clear message.
    /// </summary>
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
                _logger.LogError(ex, "Unhandled exception for {Method} {Path}.", context.Request.Method, context.Request.Path);
                context.Response.ContentType = "application/json";
                context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                var response = ApiErrorResponse.Create(
                    "ServerError",
                    "Something went wrong. Please try again. If the problem continues, contact support.");
                await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            }
        }
    }
}
