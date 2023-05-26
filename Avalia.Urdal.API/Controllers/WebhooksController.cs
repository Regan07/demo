using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhooksController : ControllerBase
    {
        [HttpPost]
        [Route("{domainName}/webhook_response")]
        public bool Smtp2GoWebhookResponse(
           [FromForm] WebhookMailResponse messageItem, string domainName)
        {
            return true;
        }
    }
}
