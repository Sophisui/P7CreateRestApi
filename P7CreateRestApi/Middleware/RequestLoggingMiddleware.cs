namespace P7CreateRestApi.Middleware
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
            // Log incoming request
            _logger.LogInformation(
                "Incoming request: {Method} {Path} from {IpAddress} at {Time}",
                context.Request.Method,
                context.Request.Path,
                context.Connection.RemoteIpAddress,
                DateTime.UtcNow
            );

            // Call next middleware
            await _next(context);

            // Log response
            _logger.LogInformation(
                "Outgoing response: {StatusCode} for {Method} {Path} at {Time}",
                context.Response.StatusCode,
                context.Request.Method,
                context.Request.Path,
                DateTime.UtcNow
            );
        }
    }
}