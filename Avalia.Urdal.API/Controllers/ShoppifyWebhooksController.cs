using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ShopifySharp;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ShoppifyWebhooksController : Controller
    {
        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("get_webhooks")]
        public async Task<ActionResult<List<Webhook>>> GetWebhooks(
            [FromServices] IShopifyHelperServices shopifyServices)
        {
            var subscriptions = await shopifyServices.GetSubscriptionInfo();

            return subscriptions;
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpGet("create_webhooks")]
        public async Task<ActionResult<List<Webhook>>> CreateWebhooks(
            [FromServices] IShopifyHelperServices shopifyServices)
        {
            var subscriptions = await shopifyServices.CreateSubscription();

            return subscriptions;
        }

        [HttpPost("event_handle")]
        public ActionResult EventHandle(
            [FromServices] IShopifyOrderServices shopifyServices,
            [FromServices] ILoggerManager logger,
            [FromBody] object model,
            string topic)
        {
            var str = JsonConvert.SerializeObject(model);
            logger.LogInfo($"shopify webhooks is called! content: " + str);
            if (!string.IsNullOrEmpty(topic))
            {
                switch (topic)
                {
                    case "orders_updated":
                    case "orders_update":
                    case "orders_create":
                    case "orders_delete":
                        {
                            bool isDelete = topic == "orders_delete";
                            var shoppifyOrderObj = JsonConvert.DeserializeObject<ShopifySharp.Order>(str);
                            shopifyServices.SyncOrderFromShopify(shoppifyOrderObj, isDelete);
                        }
                        break;
                }
            }

            return Ok();
        }

    }
}
