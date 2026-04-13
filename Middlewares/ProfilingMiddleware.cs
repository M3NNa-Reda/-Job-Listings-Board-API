using System.Diagnostics;

namespace AspDotNetDemo.Middlewares
{
    public class ProfilingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ProfilingMiddleware> _logger;

        public ProfilingMiddleware(RequestDelegate next ,ILogger<ProfilingMiddleware> logger )
        {
            _next = next;
            _logger = logger;
        }
        public async Task Invoke(HttpContext context)
        {
            var startTime = DateTime.Now;
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _next(context);
            stopwatch.Stop();
            var method = context.Request.Method;
            var path = context.Request.Path;
            var statusCode = context.Response.StatusCode;
            var duration = stopwatch.ElapsedMilliseconds;
            _logger.LogInformation($"[{startTime:yyyy-MM-dd HH:mm:ss}] {method} {path} → {statusCode} (took {duration}ms)");
        }
       
    }
}
