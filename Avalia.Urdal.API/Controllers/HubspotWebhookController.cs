using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Sentry;
using System;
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
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository,
            [FromServices] IConfiguration _configuration,
            [FromServices] ILoggerManager logger,
            [FromServices] IDBBackgroundActionsManager _backgroundActionsManager,
            [FromServices] IConnectionStringProvider _connectionStringProvider,
            [FromBody] List<HubspotWebhookPayload> payload, string domain
            )
        {
            //get tenant by domain from tenantrepository
            var tenant = await tenantsRepository.GetSingle(x => x.Domain.ToLower().Trim() == domain.ToLower().Trim());
            if (tenant == null)
            {
                return NotFound("Tenant not found");
            }
            IHubspotServices _hubspotWebhookService = new HubspotServices(tenant, _configuration, logger, _backgroundActionsManager, _connectionStringProvider);
            foreach (var item in payload)
            {
                switch (item.SubscriptionType)
                {
                    case "company.creation":
                        await _hubspotWebhookService.HandleCompanyCreated(item.ObjectId, domain);
                        break;
                    case "company.propertyChange":
                        await _hubspotWebhookService.HandleCompanyPropertyChanged(item.ObjectId, item.PropertyName, item.PropertyValue);
                        break;
                    case "contact.creation":
                        await _hubspotWebhookService.HandleContactCreated(item.ObjectId);
                        break;
                    case "contact.propertyChange":
                        await _hubspotWebhookService.HandleContactPropertyChanged(item.ObjectId, item.PropertyName, item.PropertyValue);
                        break;
                    case "product.creation":
                        await _hubspotWebhookService.HandleProductCreated(item.ObjectId);
                        break;
                    case "product.propertyChange":
                        await _hubspotWebhookService.HandleProductPropertyChanged(item.ObjectId, item.PropertyName, item.PropertyValue);
                        break;
                    case "deal.propertyChange":
                        if (item.PropertyName == "dealstage" &&
                        string.Equals(item.PropertyValue, "closedwon", StringComparison.OrdinalIgnoreCase))
                        {
                            await _hubspotWebhookService.HandleDealStageChange(item.ObjectId, item.PropertyValue, domain);
                        }
                        break;
                    default:
                        break;
                }
            }

            return Ok();
        }
    }
}
