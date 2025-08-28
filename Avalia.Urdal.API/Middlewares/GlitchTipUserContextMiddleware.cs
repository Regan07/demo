using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;
using System.Security.Claims;
using System.Linq;
using Sentry;
using UrdalConstants = Avalia.Urdal.BLL.Models.Constants;

namespace Avalia.Urdal.API.Middlewares
{
    /// <summary>
    /// Middleware to automatically set user context for GlitchTip error tracking.
    /// Captures authenticated user information from JWT claims for better error attribution.
    /// </summary>
    public class GlitchTipUserContextMiddleware
    {
        private readonly RequestDelegate _next;

        public GlitchTipUserContextMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            // Set user context for GlitchTip if user is authenticated
            if (context.User.Identity.IsAuthenticated)
            {
                SentrySdk.ConfigureScope(scope =>
                {
                    // Extract user information from JWT claims
                    var userId = context.User.FindFirst(UrdalConstants.ID)?.Value;
                    var username = context.User.FindFirst(UrdalConstants.USERNAME)?.Value;
                    var domain = context.User.FindFirst(UrdalConstants.DOMAIN)?.Value;
                    var dbName = context.User.FindFirst(UrdalConstants.DBNAME)?.Value;
                    var isAdmin = context.User.FindFirst(UrdalConstants.IS_ADMIN)?.Value;
                    var isCustomerUser = context.User.FindFirst(UrdalConstants.IS_CUSTOMER_USER)?.Value;
                    var isExternalEmployee = context.User.FindFirst(UrdalConstants.IS_EXTERNAL_EMPLOYEE)?.Value;

                    // Set user context for error attribution
                    if (!string.IsNullOrEmpty(userId) && !string.IsNullOrEmpty(username))
                    {
                        scope.User = new Sentry.User
                        {
                            Id = userId,
                            Username = username,
                            Other = new System.Collections.Generic.Dictionary<string, string>
                            {
                                ["domain"] = domain ?? "unknown",
                                ["database"] = dbName ?? "unknown",
                                ["is_admin"] = isAdmin ?? "false",
                                ["is_customer_user"] = isCustomerUser ?? "false",
                                ["is_external_employee"] = isExternalEmployee ?? "false"
                            }
                        };
                    }

                    // Set additional context tags for filtering/grouping
                    if (!string.IsNullOrEmpty(domain))
                    {
                        scope.SetTag("tenant.domain", domain);
                    }
                    
                    if (!string.IsNullOrEmpty(dbName))
                    {
                        scope.SetTag("tenant.database", dbName);
                    }

                    // Set user role tags for easier filtering
                    if (!string.IsNullOrEmpty(isAdmin) && bool.TryParse(isAdmin, out bool adminBool) && adminBool)
                    {
                        scope.SetTag("user.role", "admin");
                    }
                    else if (!string.IsNullOrEmpty(isCustomerUser) && bool.TryParse(isCustomerUser, out bool customerBool) && customerBool)
                    {
                        scope.SetTag("user.role", "customer");
                    }
                    else if (!string.IsNullOrEmpty(isExternalEmployee) && bool.TryParse(isExternalEmployee, out bool externalBool) && externalBool)
                    {
                        scope.SetTag("user.role", "external_employee");
                    }
                    else
                    {
                        scope.SetTag("user.role", "employee");
                    }

                    // Add request context
                    scope.SetTag("request.method", context.Request.Method);
                    scope.SetTag("request.path", context.Request.Path.Value ?? "unknown");
                    
                    // Add client info if available
                    var userAgent = context.Request.Headers["User-Agent"].FirstOrDefault();
                    if (!string.IsNullOrEmpty(userAgent))
                    {
                        scope.SetTag("client.user_agent", userAgent.Length > 100 ? userAgent.Substring(0, 100) : userAgent);
                    }

                    var clientIp = context.Connection.RemoteIpAddress?.ToString();
                    if (!string.IsNullOrEmpty(clientIp))
                    {
                        scope.SetTag("client.ip", clientIp);
                    }
                });
            }

            await _next(context);
        }
    }
}
