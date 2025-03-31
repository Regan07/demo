using Microsoft.AspNetCore.Http;
using Microsoft.IdentityModel.Tokens;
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
           // var cookieAccessToken = context.Request.Cookies.ContainsKey("access_token");
           // string cookieToken = context.Request.Cookies["access_token"];
            if (!string.IsNullOrEmpty(accessToken))
            {
                context.Request.Headers["Authorization"] = $"Bearer {accessToken}";
            }
            //else if (cookieAccessToken && !string.IsNullOrEmpty(cookieToken))
            //{
            //    context.Request.Headers["Authorization"] = $"Bearer {cookieToken}";
            //}

            await _next(context);
        }
    }
}
