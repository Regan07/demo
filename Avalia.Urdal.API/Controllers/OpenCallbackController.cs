using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.Extensions.Primitives;
using Microsoft.AspNetCore.Http;
using System.IO;
using System.Text;
using System.Security.Cryptography;
using Avalia.Urdal.DAL;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Integration.Shopify;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class OpenCallbackController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;

        public OpenCallbackController(ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
        }

        [HttpPost]
        [Route("sensors_data")]
        public async Task<ActionResult<bool>> SensorsEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, SensorCallbackPostModel model)//async Task<
        {

            _logger.LogInfo("sensors_data event is called, Domain : " + domain);
            _logger.LogInfo("sensors_data event is called, Data: " + JsonConvert.SerializeObject(model));
            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj != null)
            {
                IEquipmentSensorServices equipmentSensorServices = new EquipmentSensorServices(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                await equipmentSensorServices.RegisterSensorData(model);
            }
            else
            {
                throw new System.Exception($"No such tenant ({domain}) found!");
            }
            return true;
        }

        [HttpPost]
        [Route("receive_from_mailparser")]
        public async Task<ActionResult<bool>> ReceiveFromMailParser(
            SolheimMailParserModel model, string domain,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IOpenCallbackServices openCallbackServices)
        {
            _logger.LogInfo("receive_from_mailparser event is called, Domain : " + domain);
            _logger.LogInfo("receive_from_mailparser event is called, Data: " + JsonConvert.SerializeObject(model));

            // Process the orderlines
            List<OrderProduct> products = new List<OrderProduct>();
            if (model != null && model.OrderProductsHtml != null)
            {
                products = openCallbackServices.ConstructOrderProducts(model.OrderProductsHtml);
                _logger.LogInfo("Processed Data: " + JsonConvert.SerializeObject(products));
            }

            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            if (model != null && model.CustomerEmail != null)
            {
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                if (tenantObj != null)
                {
                    IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenantObj);
                    IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);
                    IOrderFromMailParserServices orderFromMailServices = new OrderFromMailParserServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenantObj, tenantObj.Domain, orderOverviewServices);

                    // 
                    foreach(var prouct in products)
                    {
                        var defaultVatPercentage = 15; // for foods, they have default vat %
                        prouct.Vat = defaultVatPercentage;
                        var price = (prouct.Price ?? 0) / (1 + ((prouct.Vat ?? 0) / 100));

                        prouct.Price = price;
                        prouct.Cost = price;
                    }

                    await orderFromMailServices.CreateOrderFromMailParser(model, products);
                    return true;
                }
                else
                {
                    throw new Exception($"No such tenant ({domain}) found!");
                }
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("create_order_from_airparser")]
        public async Task<bool> CreateOrderFromAirParser(
            [FromServices] IAdminDBRepository<OpenCallbackConfig> opencallbackRepository,
            [FromServices] IAdminDBRepository<Tenant> tenantsRepository, string domain)
        {
            // Ensure the body can be read multiple times (if needed)

            string rawBody = string.Empty;
            Request.EnableBuffering();

            using (var reader = new StreamReader(Request.Body, Encoding.UTF8, leaveOpen: true))
            {
                // Read the body content
                var bodyContent = await reader.ReadToEndAsync();

                // Reset the request body stream position
                Request.Body.Position = 0;
                rawBody = bodyContent;
            }
            
            AirParserWrapper<AirParserOrderCreationModel> model = JsonConvert.DeserializeObject<AirParserWrapper<AirParserOrderCreationModel>>(rawBody);

            _logger.LogInfo($"create_order_from_airparser is called, model: {JsonConvert.SerializeObject(model)}");
            
            if(Request.Headers.TryGetValue(Constants.AIRPARSER_SECRETKEY, out StringValues headerValue))
            {
                string sentSecurityToken = headerValue;


                var opencallbackObj = await opencallbackRepository.GetSingle(x => x.Domain == domain);
                if(opencallbackObj != null)
                {
                    var parsedSecurityToken = CreateHmacSha256Signature(opencallbackObj.UniqueToken, rawBody);

                    if(sentSecurityToken != parsedSecurityToken)
                    {
                        throw new Exception("Security token did not match!");
                    }


                    var tenantObj = await tenantsRepository.GetSingle(x => x.Domain == opencallbackObj.Domain);

                    if(tenantObj == null)
                    {
                        throw new Exception("No Tenant found!");
                    }

                    IAirParserServices airParserServices = new AirParserServices(_logger, _configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, tenantObj);
                    return await airParserServices.SaveOrder(tenantObj.Domain, model.payload.parsed);
                }
                else
                {
                    throw new Exception("No tenant found!");
                }
            }
            else
            {
                throw new Exception("No header value found!");
            }
        }

        private string CreateHmacSha256Signature(string secret, string message)
        {
            // Convert the secret and message to byte arrays
            byte[] keyBytes = Encoding.UTF8.GetBytes(secret);
            byte[] messageBytes = Encoding.UTF8.GetBytes(message);

            using (var hmac = new HMACSHA256(keyBytes))
            {
                // Compute the hash
                byte[] hashBytes = hmac.ComputeHash(messageBytes);

                // Encode the hash as Base64
                return Convert.ToBase64String(hashBytes);
            }
        }

        [HttpPost]
        [Route("receive_lead_from_mailparser")]
        public async Task<ActionResult<bool>> ReceiveLeadFromMailParser(
           Lead model, string domain,
           [FromServices] IAdminDBRepository<Tenant> adminRepository)
        {
            _logger.LogInfo("receive_lead_from_mailparser event is called, Domain : " + domain);
            _logger.LogInfo("receive_lead_from_mailparser event is called, Data: " + JsonConvert.SerializeObject(model));

            if (Request.Headers != null && Request.Headers.ContainsKey(Constants.OPEN_API_HEADER))
            {
                var headerValue = Request.Headers[Constants.OPEN_API_HEADER];
                if (headerValue != _configuration["OpenApiSecrectKey"])
                {
                    return Unauthorized();
                }
            }
            else
            {
                return Unauthorized();
            }

            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            if (model != null && !string.IsNullOrEmpty(model.Name) && !string.IsNullOrEmpty(model.Email))
            {
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                if (tenantObj != null)
                {
                    IDBRepository<Lead> leadRepository = new DBRepository<Lead>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                    var leadObj = await leadRepository.GetSingle(x => !string.IsNullOrEmpty(x.Email) && x.Email.Trim().ToLower() == model.Email.Trim().ToLower());
                    if(leadObj == null)
                    {
                        await leadRepository.Add(model);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("products_bulk_save")]
        public async Task<ActionResult<bool>> SaveProductsAsBulk(
            List<ProductsOnBulkSave> model, string domain,
            [FromServices] IAdminDBRepository<Tenant> adminRepository)
        {
            _logger.LogInfo("products_bulk_save event is called, Domain : " + domain);

            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            if (domain != null)
            {
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                if (tenantObj != null)
                {
                    IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenantObj);
                    IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);
                    IOrderFromMailParserServices orderFromMailServices = new OrderFromMailParserServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenantObj, tenantObj.Domain, orderOverviewServices);
                    await orderFromMailServices.AddOrUpdateBulkProducts(tenantObj, model);
                    return true;
                }
                else
                {
                    throw new Exception($"No such tenant ({domain}) found!");
                }
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("orders_bulk_save")]
        public async Task<ActionResult<bool>> SaveOrdersAsBulk(
            List<OrdersOnBulkSave> model, string domain,
            [FromServices] IAdminDBRepository<Tenant> adminRepository)
        {
            _logger.LogInfo("orders_bulk_save event is called, Domain : " + domain);

            if (domain == "avalia")
            {
                domain = "avalia_no";
            }
            if (domain != null)
            {
                var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
                if (tenantObj != null)
                {
                    IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenantObj);
                    IShopifyHelperServices _shopifyHelperServices = new ShopifyHelperServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenantObj);
                    IOrderFromMailParserServices orderFromMailServices = new OrderFromMailParserServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _shopifyHelperServices, tenantObj, tenantObj.Domain, orderOverviewServices);
                    await orderFromMailServices.AddOrUpdateBulkOrders(model);
                    return true;
                }
                else
                {
                    throw new Exception($"No such tenant ({domain}) found!");
                }
            }
            else
            {
                return false;
            }
        }
    }
}
