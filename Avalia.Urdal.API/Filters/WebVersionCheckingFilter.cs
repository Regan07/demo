using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Filters
{
    public class WebVersionCheckingFilter : IActionFilter
    {
        private const string WEB_VERSION_HEADER = "x-web-version";
        private const string PWA_VERSION_HEADER = "x-pwa-version";
        private readonly IConfiguration _configuration;
        public WebVersionCheckingFilter(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public void OnActionExecuted(ActionExecutedContext context)
        {
            
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            // our code before action executes
            var webVersion = _configuration["Web_Version"];
            var pwaVersion = _configuration["PWA_Version"];
            var headers = context.HttpContext.Request.Headers;
            if (headers != null && headers.Count > 0)
            {
                if(headers.ContainsKey(WEB_VERSION_HEADER))
                {
                    var version = headers[WEB_VERSION_HEADER];
                    if(webVersion != version)
                    {
                        context.Result = new StatusCodeResult(409);//409 - conflict

                        return;
                    }
                }
                else if(headers.ContainsKey(PWA_VERSION_HEADER))
                {
                    var version = headers[PWA_VERSION_HEADER];
                    if (pwaVersion != version)
                    {
                        context.Result = new StatusCodeResult(409);//409 - conflict
                        return;
                    }
                }
            }
        }
    }
}
