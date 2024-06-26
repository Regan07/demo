using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using Avalia.Urdal.API.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class Smtp2GoWebhookController : ControllerBase
    {
        public Smtp2GoWebhookController()
        {
        }

        [HttpPost]
        [Route("receive")]
        public void Smtp2GoWebhookResponse(
            [FromServices] IMailHistoryHangfireServices mailHistoryTrackingHangfireServices,
          [FromForm] Smtp2GoWebhookResponse mailResult)
        {
            Hangfire.BackgroundJob.Schedule(() => mailHistoryTrackingHangfireServices.ProcessSmtp2GoWebhookCallToUpdateMailStatus(mailResult), TimeSpan.FromSeconds(20));
        }
    }
}
