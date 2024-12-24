using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Middlewares
{
    public class QueryTokenMiddleware
    {
        private readonly RequestDelegate _next;

        public QueryTokenMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var accessToken = context.Request.Query["Digitool-X-Access-Token"];
            if (!string.IsNullOrEmpty(accessToken))
            {
                context.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            }

            await _next(context);
        }
    }
}
