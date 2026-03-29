using System.Security.Claims;

namespace CinemaAPI.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var user = context.User.Identity?.IsAuthenticated == true
                ? context.User.FindFirst(ClaimTypes.Email)?.Value
                : "Anonymous";

            _logger.LogInformation($"Time: {DateTime.UtcNow}, Method: {context.Request.Method}, Endpoint: {context.Request.Path}, User: {user}");

            await _next(context);
        }
    }
}