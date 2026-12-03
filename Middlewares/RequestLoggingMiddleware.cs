using System.Diagnostics;

namespace InterviewApi.Middleware
{
    public class RequestLoggingMiddleware(ILogger<RequestLoggingMiddleware> logger, RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context) 
        {

            var stopWatch = new Stopwatch();
            string method = context.Request.Method;
            string path = context.Request.Path;

            stopWatch.Start();
            try
            {
                logger.LogInformation($"Incoming Request {method} {path}");
                await next(context);
            }
            finally
            {
                stopWatch.Stop();
                logger.LogInformation($"{context.Response.StatusCode} {stopWatch.ElapsedMilliseconds}ms");
            }
        }
    }
}
