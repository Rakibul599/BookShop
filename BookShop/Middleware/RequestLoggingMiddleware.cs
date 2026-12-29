using System.Diagnostics;

namespace BookShop.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public RequestLoggingMiddleware(RequestDelegate next)
        {
            _next = next;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            var sw=Stopwatch.StartNew();
            var method=context.Request.Method;
            var path=context.Request.Path;
            Console.WriteLine($"[MW In] {method} {path} -> staus _ ({sw.ElapsedMilliseconds} ms)");
            await _next(context);

            sw.Stop();

            var status=context.Response.StatusCode;

            Console.WriteLine($"[MW OUT] {method} {path} -> staus {status} ({sw.ElapsedMilliseconds} ms)");
        }
    }
}
