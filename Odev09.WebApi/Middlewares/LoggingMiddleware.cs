using Microsoft.AspNetCore.Http;
using System;
using System.Threading.Tasks;

namespace Odev09.WebApi.Middlewares
{
    public class LoggingMiddleware
    {
        private readonly RequestDelegate _next;
        public LoggingMiddleware(RequestDelegate next) => _next = next;

        public async Task Invoke(HttpContext context)
        {
            Console.WriteLine($"[LOG] İstek Geldi: {context.Request.Method} {context.Request.Path}");
            await _next(context);
            Console.WriteLine($"[LOG] Yanıt Döndü: {context.Response.StatusCode}");
        }
    }
}