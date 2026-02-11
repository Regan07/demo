using System;
using Hangfire.Dashboard;
using Microsoft.Extensions.Configuration;

namespace Avalia.Urdal.API.Filters
{
    public class HangFireCustomAuthorizationFilter : IDashboardAuthorizationFilter
    {
        private readonly IConfiguration _configuration;

        public HangFireCustomAuthorizationFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public bool Authorize(DashboardContext context)
        {
            var httpContext = context.GetHttpContext();

            // Get credentials from configuration
            var username = _configuration["HangfireConfiguration:DashboardUsername"];
            var password = _configuration["HangfireConfiguration:DashboardPassword"];

            string authHeader = httpContext.Request.Headers["Authorization"];
            if (authHeader != null && authHeader.StartsWith("Basic "))
            {
                string encodedUsernamePassword = authHeader.Substring("Basic ".Length).Trim();
                string decodedUsernamePassword = System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(encodedUsernamePassword));
                var parts = decodedUsernamePassword.Split(':');
                if (parts.Length == 2)
                {
                    return parts[0] == username && parts[1] == password;
                }
            }

            httpContext.Response.StatusCode = 401;
            httpContext.Response.Headers["WWW-Authenticate"] = "Basic realm=\"Hangfire Dashboard\"";
            return false;
        }
    }
}
