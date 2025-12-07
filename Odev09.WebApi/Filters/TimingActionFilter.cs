using Microsoft.AspNetCore.Mvc.Filters;
using System.Diagnostics;
using System;

namespace Odev09.WebApi.Filters
{
    public class TimingActionFilter : IActionFilter
    {
        Stopwatch _sw;
        public void OnActionExecuting(ActionExecutingContext c) => _sw = Stopwatch.StartNew();
        public void OnActionExecuted(ActionExecutedContext c)
        {
            _sw.Stop();
            Console.WriteLine($"[SÜRE] İşlem {_sw.ElapsedMilliseconds} ms sürdü.");
        }
    }
}