using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using System;
using System.Linq;

namespace Avalia.Urdal.API.Filters
{
    /// <summary>
    /// Simple static token authorization filter. If ApiAuthentication:Enabled is true and a StaticToken is configured,
    /// requires the same token to be sent via X-Api-Token header or Authorization: Token|Bearer {token}.
    /// If disabled or token not configured, allows the request (no-op) to avoid breaking behavior.
    /// </summary>
    public class StaticTokenAuthFilter : IAsyncActionFilter
    {
        private readonly IConfiguration _config;
        public StaticTokenAuthFilter(IConfiguration config) { _config = config; }

        public async System.Threading.Tasks.Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
        {
            // Resolve enabled and token from options or config keys
            bool enabled = _config.GetValue<bool?>("ApiAuthentication:Enabled") ?? false;
            string token = _config["ApiAuthentication:StaticToken"] ?? _config["ApiAuthentication:Token"];

            if (!enabled || string.IsNullOrWhiteSpace(token))
            {
                // Not enforced; allow through
                await next();
                return;
            }

            var req = context.HttpContext.Request;
            // Allow CORS preflight without token
            if (string.Equals(req.Method, "OPTIONS", StringComparison.OrdinalIgnoreCase))
            {
                await next();
                return;
            }
            string provided = null;
            // Prefer X-Api-Token header
            if (req.Headers.TryGetValue("X-Api-Token", out var h))
                provided = h.FirstOrDefault();
            // Fallback: Authorization header: "Token xxx" or "Bearer xxx"
            if (string.IsNullOrWhiteSpace(provided) && req.Headers.TryGetValue("Authorization", out var auth))
            {
                var ah = auth.FirstOrDefault() ?? string.Empty;
                if (ah.StartsWith("Token ", StringComparison.OrdinalIgnoreCase))
                    provided = ah.Substring("Token ".Length).Trim();
                else if (ah.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
                    provided = ah.Substring("Bearer ".Length).Trim();
            }

            if (string.Equals(provided, token, StringComparison.Ordinal))
            {
                await next();
                return;
            }

            context.Result = new UnauthorizedObjectResult(new { error = "Unauthorized", message = "Missing or invalid API token" });
        }
    }
}
