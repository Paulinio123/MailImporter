namespace GIP.WebApi.Models
{
    /// <summary>
    /// Standard API error response so the frontend can show a clear, consistent message.
    /// Always includes: error (code), message (user-friendly text). Optionally: details.
    /// </summary>
    public class ApiErrorResponse
    {
        public string Error { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Details { get; set; }

        public static ApiErrorResponse Create(string error, string message, string? details = null) =>
            new ApiErrorResponse { Error = error, Message = message, Details = details };
    }
}
