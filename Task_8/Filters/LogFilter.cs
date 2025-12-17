using System.Diagnostics;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Task_8.Filters;

public class LogFilter : IActionFilter
{
    private Stopwatch? _stopwatch;

    public void OnActionExecuting(ActionExecutingContext context)
    {
        _stopwatch = Stopwatch.StartNew();
        Console.WriteLine($"[LOG] Початок запиту: {context.HttpContext.Request.Path}");
    }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        _stopwatch?.Stop();
        var elapsed = _stopwatch?.ElapsedMilliseconds;
        Console.WriteLine($"[LOG] Запит {context.HttpContext.Request.Path} виконано за {elapsed} мс");
    }
}