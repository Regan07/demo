using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Sentry;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Extensions
{
    public class ExceptionMiddlewareExtensions
    {
        private readonly RequestDelegate next;
        private readonly ILoggerManager _logger;
        private readonly Sentry.IHub _sentryHub;
        private readonly IWebHostEnvironment _env;

        public ExceptionMiddlewareExtensions(RequestDelegate next, ILoggerManager logger, IHub sentryHub, IWebHostEnvironment env)
        {
            this.next = next;
            _logger = logger;
            _sentryHub = sentryHub;
            _env = env;
        }

        public async Task Invoke(HttpContext context /* other dependencies */)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex.ToString());

                string domain = string.Empty;
                string username = string.Empty;
                try
                {
                    domain = context.User.FindFirst(BLL.Models.Constants.DOMAIN)?.Value;
                    username = context.User.FindFirst(BLL.Models.Constants.USERNAME)?.Value;
                }
                catch(Exception)
                {

                }
                if (_env.EnvironmentName != "Development")
                {
                    _sentryHub.CaptureException(ex, scope =>
                    {
                        if (!string.IsNullOrEmpty(domain))
                            scope.SetExtra("Domain", domain.Length > 128 ? domain.Substring(0,128) : domain);
                        if (!string.IsNullOrEmpty(username))
                            scope.SetExtra("Username", username.Length > 128 ? username.Substring(0,128) : username);
                    });
                }
                await HandleExceptionAsync(context, ex);
            }
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var code = HttpStatusCode.InternalServerError; // 500 if unexpected

            var result = exception.Message;
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)code;
            return context.Response.WriteAsync(result);
        }
    }
}
