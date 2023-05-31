using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhooksController : ControllerBase
    {
        private readonly IWebhookServices _webhookServices;

        public WebhooksController(IWebhookServices webhookServices)
        {
            _webhookServices = webhookServices;
        }


        [HttpPost]
        [Route("{domainName}/smptp2go_webhook_response")]
        public bool Smtp2GoWebhookResponse(
           [FromForm] WebhookMailResponse messageItem, string domainName)
        {
            return true;
        }
    }
}
