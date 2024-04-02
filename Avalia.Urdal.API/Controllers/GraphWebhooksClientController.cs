using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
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

        private static readonly Dictionary<string, WebhookNotificationHangfireIdWithTimestamp> _notificationTimestamps = new Dictionary<string, WebhookNotificationHangfireIdWithTimestamp>();
        private static readonly object _lockObj = new object();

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
            if (!string.IsNullOrEmpty(validationToken))
            {
                return HttpUtility.UrlDecode(validationToken);
            }
            else
            {
                try
                {
                    using var inputStream = new System.IO.StreamReader(Request.Body);
                    var body = await inputStream.ReadToEndAsync();
                    if (!string.IsNullOrEmpty(body))
                    {
                        MSGraphWebhookNotificationResponse notificationResponse = JsonConvert.DeserializeObject<MSGraphWebhookNotificationResponse>(body);

                        if (notificationResponse.value != null && notificationResponse.value.Any())
                        {
                            var notification = notificationResponse.value.First();
                            string notificationId = notification.resourceData.id;
                            _logger.LogInfo($"NotificationId: {notificationId}");
                            lock (_lockObj)
                            {

                                if (!_notificationTimestamps.ContainsKey(notificationId))
                                {
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = string.Empty,
                                    };
                                }

                                if ((DateTime.Now - _notificationTimestamps[notificationId].NotificationTimestamp).TotalSeconds > 10)
                                {
                                    // time exceeds more than 10 secs
                                    // create a new job
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = string.Empty
                                    };

                                }
                                else
                                {
                                    // time not exceeds more than 10 secs
                                    // update a existing job
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = _notificationTimestamps[notificationId].HangfireJobId
                                    };
                                }

                                var oldJobId = _notificationTimestamps[notificationId].HangfireJobId;

                                _notificationTimestamps[notificationId].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _outlookHangfireServices.HandleGraphOutlookWebhookCall(notification), TimeSpan.FromSeconds(10));

                                // In Hangfire, there isn't a direct method to update a scheduled job by its ID
                                if (!string.IsNullOrEmpty(oldJobId))
                                {
                                    Hangfire.BackgroundJob.Delete(oldJobId);
                                }
                            }

                            // Hangfire.BackgroundJob.Schedule(() => _outlookHangfireServices.HandleGraphOutlookWebhookCall(notification), TimeSpan.FromSeconds(10));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.ToString());
                }
            }

            return StatusCode(200); // HTTP 200 OK status code with an empty response body
        }
    }
}