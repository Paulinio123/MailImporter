using Microsoft.AspNetCore.Mvc;
using GIP.WebApi.Models;

namespace GIP.WebApi.Helpers
{
    /// <summary>
    /// Returns consistent error responses so the frontend can show clear, user-friendly messages.
    /// Use: return ApiErrorHelper.BadRequest("Code", "What went wrong and what to do.");
    /// </summary>
    public static class ApiErrorHelper
    {
        public static IActionResult BadRequest(string error, string message, string? details = null) =>
            new BadRequestObjectResult(ApiErrorResponse.Create(error, message, details));

        public static IActionResult NotFound(string error, string message, string? details = null) =>
            new NotFoundObjectResult(ApiErrorResponse.Create(error, message, details));

        public static IActionResult Forbidden(string error, string message, string? details = null) =>
            new ObjectResult(ApiErrorResponse.Create(error, message, details)) { StatusCode = 403 };

        public static IActionResult Unauthorized(string error, string message, string? details = null) =>
            new ObjectResult(ApiErrorResponse.Create(error, message, details)) { StatusCode = 401 };

        public static IActionResult ServerError(string error, string message, string? details = null) =>
            new ObjectResult(ApiErrorResponse.Create(error, message, details)) { StatusCode = 500 };
    }
}
