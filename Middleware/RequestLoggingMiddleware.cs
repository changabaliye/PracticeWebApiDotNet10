using System.Diagnostics;

namespace InterviewApi.Middleware
{
    public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> _logger, RequestDelegate _next)
    {
        public async Task InvokeAsync(HttpContext context) 
        {
 
            
            var stopwatch = Stopwatch.StartNew();
            await _next(context);
            stopwatch.Stop();

            _logger.LogInformation($"{context.Request.Path} Completed \n {stopwatch.ElapsedMilliseconds}ms");

        }

    }
}
