using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Linq;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web;
using TimeZoneConverter;
using System.Collections.Generic;
using Avalia.Urdal.API.Services;
using Microsoft.Graph;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class GraphWebhooksClientController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private readonly IOutlookHangfireServices _outlookHangfireServices;

        public GraphWebhooksClientController(
            ILoggerManager logger,
            IOutlookHangfireServices outlookHangfireServices)
        {
            _logger = logger;
            _outlookHangfireServices = outlookHangfireServices;
        }

        [HttpPost]
        [Route("event")]
        public async Task<ActionResult<string>> EventActions(
           string validationToken)
         {
            _logger.LogInfo("event action from webhook is called!");
            var webhookId = string.Empty;
            if (Request.Headers != null && Request.Headers.ContainsKey("Request-Id"))
            {
                webhookId = Request.Headers["Request-Id"].ToString();
            }

            if (!string.IsNullOrEmpty(validationToken))
            {
                return HttpUtility.UrlDecode(validationToken);
            }
            else
            {
                try
                {
                    using (var inputStream = new System.IO.StreamReader(Request.Body))
                    {
                        var body = await inputStream.ReadToEndAsync();
                        Hangfire.BackgroundJob.Schedule(() => _outlookHangfireServices.HandleGraphOutlookWebhookCall(body, webhookId), TimeSpan.FromSeconds(10));
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.ToString());
                }
            }

            return StatusCode(202); // HTTP 200 OK status code with an empty response body
        }
    }
}