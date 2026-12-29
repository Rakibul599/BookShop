using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;

namespace BookShop.Filters
{
    public class LogActionFilter:ActionFilterAttribute
    {
        private Stopwatch? _stopwatch;
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            _stopwatch = Stopwatch.StartNew();
            var method=context.HttpContext.Request.Method;
            var action = context.RouteData.Values["action"];
            var controller = context.RouteData.Values["controller"];

            Console.WriteLine($"[ACTION START] {method} -> {controller}/{action}");
        }
        public override void OnActionExecuted(ActionExecutedContext context)
        {
            _stopwatch.Stop();
         
            var action = context.RouteData.Values["action"];
            var controller = context.RouteData.Values["controller"];
            var elapsedMs = _stopwatch.ElapsedMilliseconds;

            Console.WriteLine($"[ACTION END] {controller}/{action} | Time: {elapsedMs} ms");

            if (context.Exception != null)
            {
                Console.WriteLine($"[ACTION ERROR] {context.Exception.Message}");
            }
        }

    }
}
