using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Customers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using HtmlAgilityPack;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NLog;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class OpenCallbackController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;

        public OpenCallbackController(ILoggerManager logger,
            IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        [HttpPost]
        [Route("sensors_data")]
        public async Task<ActionResult<bool>> SensorsEvent(
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            string domain, SensorCallbackPostModel model)//async Task<
        {

            _logger.LogInfo("sensors_data event is called, Domain : " + domain);
            _logger.LogInfo("sensors_data event is called, Data: " + JsonConvert.SerializeObject(model));
            if(domain == "avalia")
            {
                domain = "avalia_no";
            }
            var tenantObj = await adminRepository.GetSingle(x => x.Domain == domain);
            if(tenantObj != null)
            {
                IEquipmentSensorServices equipmentSensorServices = new EquipmentSensorServices(_configuration, tenantObj.DBName);
                await equipmentSensorServices.RegisterSensorData(model);
            }
            else
            {
                throw new System.Exception($"No such tenant ({domain}) found!");
            }
            return true;
        }

        [HttpPost]
        [Consumes("application/x-www-form-urlencoded")]
        [Route("receive_from_mailparser")]
        public async Task<ActionResult<bool>> ReceiveFromMailParser(
            string domain, [FromForm] string modelObj,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IOrderServices orderServices,
            [FromServices] ICustomerService customerServices)
        {
            if (!string.IsNullOrEmpty(modelObj))
            {
                SolheimMailParserModel model = JsonConvert.DeserializeObject<SolheimMailParserModel>(modelObj);
                _logger.LogInfo("receive_from_mailparser event is called, Domain : " + domain);
                _logger.LogInfo("receive_from_mailparser event is called, Data: " + JsonConvert.SerializeObject(model));

                // Process the orderlines
                List<OrderProduct> products = new List<OrderProduct>();
                if (model != null && model.OrderProductsHtml != null)
                {
                    products = constructOrderProducts(model.OrderProductsHtml);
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
                        IOrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration, tenantObj.DBName);
                        IOrderFromMailParserServices orderFromMailServices = new OrderFromMailParserServices(_configuration, tenantObj.DBName, orderServices, customerServices, orderOverviewServices);
                        await orderFromMailServices.CreateOrderFromMailParser(model, products);
                        return true;
                    }
                    else
                    {
                        throw new Exception($"No such tenant ({domain}) found!");
                    }
                } else
                {
                    return false;
                }
            } else
            {
                return false;
            }
        }

        private List<OrderProduct> constructOrderProducts(string productsHtml)
        {
            List<OrderProduct> products = new List<OrderProduct>();

            HtmlDocument htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(productsHtml);
            var rows = htmlDoc.DocumentNode.SelectNodes("//table//tr");

            var lastRowIndex = rows.Count - 1;
            var lastInvoiceRowIndex = lastRowIndex - 1;

            for (int j = 0; j < rows.Count; j++)
            {
                OrderProduct product = new OrderProduct();
                if (j == 0 || j == lastRowIndex) continue; // Skipping the header section and total row!
                var row = rows[j];
                var cells = row.SelectNodes("td");
                if (j == lastInvoiceRowIndex) // Frakt row
                {
                    if (cells != null)
                    {
                        for (int i = 0; i < cells.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    product.Product_Text = cells[i].InnerText;
                                    break;
                                case 1:
                                    string totalPrice = cells[i].InnerText;
                                    product.Price = removeCharactersFromString(totalPrice);
                                    break;
                            }
                            product.Qty = 1;
                        }
                        products.Add(product);
                    }
                }
                else
                {
                    if (cells != null)
                    {
                        for (int i = 0; i < cells.Count; i++)
                        {
                            switch (i)
                            {
                                case 0:
                                    product.Product_Text = cells[i].InnerText;
                                    break;
                                case 1:
                                    string totalQty = cells[i].InnerText;
                                    product.Qty = removeCharactersFromString(totalQty);
                                    break;
                                case 2:
                                    string totalPrice = cells[i].InnerText;
                                    product.Price = removeCharactersFromString(totalPrice);
                                    break;
                            }
                        }
                        products.Add(product);
                    }
                }
            }

            return products;
        }

        private float removeCharactersFromString(string value)
        {
            string priceNumberOnly = Regex.Replace(value, "[^0-9.,+-]", "");
            priceNumberOnly = Regex.Replace(priceNumberOnly, "[,]", ".");
            priceNumberOnly = Regex.Replace(priceNumberOnly, "[.-]", "");
            float formattedPrice = float.Parse(priceNumberOnly);
            return formattedPrice;
        }
    }
}
