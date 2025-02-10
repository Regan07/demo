using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ShopifySharp;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ShopifyWebhooksController : Controller
    {
        private readonly IConfiguration _configuration;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ShopifyWebhooksController(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
        {
            _configuration = configuration;
            _httpContextAccessor = httpContextAccessor;
        }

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
            string token,
            [FromServices] IShopifyHelperServices shopifyServices)
        {
            var subscriptions = await shopifyServices.CreateSubscription(token);

            return subscriptions;
        }

        [HttpPost("event_handle")]
        public async Task<ActionResult> EventHandle(
            [FromServices] IShopifyOrderServices shopifyServices,
            [FromServices] ILoggerManager logger,
            [FromBody] object model,
            string topic)
        {
            var str = JsonConvert.SerializeObject(model);

            logger.LogInfo($"shopify webhooks is called! content: " + str);
            //if (!string.IsNullOrEmpty(topic))
            //{
            //    switch (topic)
            //    {
            //        case "orders_updated":
            //        case "orders_update":
            //        case "orders_create":
            //        case "orders_delete":
            //            {
            //                bool isDelete = topic == "orders_delete";
            //                var shopifyOrderObj = JsonConvert.DeserializeObject<ShopifySharp.Order>(str);
            //                await shopifyServices.SyncOrderFromShopify(shopifyOrderObj, isDelete);
            //            }
            //            break;
            //    }
            //}

            //string keyName = $"{domain}_shopify_order_sync";

            //IDatabase cache = _redisConnectionManager.GetDatabase();
            //{
            //    var keyExists = await cache.KeyExistsAsync(keyName);
            //    if (!keyExists)
            //    {
            //        await cache.StringSetAsync(keyName, true, TimeSpan.FromMinutes(5));

            //        var str = JsonConvert.SerializeObject(model);
            //        logger.LogInfo($"shopify webhooks is called! content: " + str);
            //        if (!string.IsNullOrEmpty(topic))
            //        {
            //            switch (topic)
            //            {
            //                case "orders_updated":
            //                case "orders_update":
            //                case "orders_create":
            //                case "orders_delete":
            //                    {
            //                        bool isDelete = topic == "orders_delete";
            //                        var shopifyOrderObj = JsonConvert.DeserializeObject<ShopifySharp.Order>(str);
            //                        await shopifyServices.SyncOrderFromShopify(shopifyOrderObj, isDelete);
            //                    }
            //                    break;
            //            }
            //        }
            //    }
            //}

            return Ok();
        }

        //private bool ValidateShopifyHmac(string requestBody, string hmacHeader)
        //{
        //    const string shopifySecret = "your-shopify-secret";
        //    var encoding = new System.Text.UTF8Encoding();
        //    var keyBytes = encoding.GetBytes(shopifySecret);

        //    using (var hmac = new HMACSHA256(keyBytes))
        //    {
        //        var hashBytes = hmac.ComputeHash(encoding.GetBytes(requestBody));
        //        var calculatedHmac = Convert.ToBase64String(hashBytes);

        //        return calculatedHmac == hmacHeader;
        //    }
        //}
    }
}
