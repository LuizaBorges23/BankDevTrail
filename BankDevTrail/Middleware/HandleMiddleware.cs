using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace BankDevTrail.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class HandleMiddleware
    {
        private readonly RequestDelegate _next;

        public HandleMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public Task Invoke(HttpContext httpContext)
        {

            return _next(httpContext);
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class HandleMiddlewareExtensions
    {
        public static IApplicationBuilder UseHandleMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<HandleMiddleware>();
        }
    }
}
