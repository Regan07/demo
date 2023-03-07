using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Sentry;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Extensions
{
    public class ExceptionMiddlewareExtensions
    {
        private readonly RequestDelegate next;
        private readonly ILoggerManager _logger;
        private readonly Sentry.IHub _sentryHub;

        public ExceptionMiddlewareExtensions(RequestDelegate next, ILoggerManager logger, IHub sentryHub)
        {
            this.next = next;
            _logger = logger;
            _sentryHub = sentryHub;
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
                _sentryHub.CaptureException(ex);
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
