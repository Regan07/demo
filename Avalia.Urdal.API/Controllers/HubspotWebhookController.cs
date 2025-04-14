using Avalia.Urdal.BLL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class HubspotWebhookController : ControllerBase
    {


        [HttpPost("allevents")]
        public async Task<IActionResult> HubspotWebhookHandler(
            [FromBody] List<HubspotWebhookPayload> payload
            )
        {
            foreach (var change in payload)
            {
                switch (change.ObjectType)
                {
                    //case "company":
                    //    await _hubspotWebhookService.HandleCompanyChange(change);
                    //    break;
                    //case "contact":
                    //    await _hubspotWebhookService.HandleContactChange(change);
                    //    break;
                    //case "product":
                    //    await _hubspotWebhookService.HandleProductChange(change);
                    //    break;
                }
            }

            return Ok();
        }
    }
}
