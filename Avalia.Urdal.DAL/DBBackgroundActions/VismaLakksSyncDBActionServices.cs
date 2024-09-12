using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Charts;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using NLog.Filters;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using Avalia.Urdal.DAL.AdminModels;
using System.Globalization;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class VismaLakksSyncDBActionServices : IVismaLakksSyncDBActionServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        
        public VismaLakksSyncDBActionServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider, IDBBackgroundActionsManager backgroundActionsManager)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task<bool> SyncOrderLines(string dbName, string connectionStringId, int orderId)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName == dbName);
            
            if (tenant != null)
            {
                IDBRepository<VismaLakksApiConfiguration> _vismaLakksConfigRepo = new DBRepository<VismaLakksApiConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var vismaConfig = await _vismaLakksConfigRepo.GetSingle(x => x.Id != 0);
                
                if (vismaConfig != null)
                {
                    IDBRepository<Order> _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var order = await _orderRepository.GetSingle(x => x.Id == orderId);
                    
                    if (order != null)
                    {
                        var vismaOrderNumber = ParseStringToInt(order.VismaBusiness_Id);
                        if (vismaOrderNumber > 0)
                        {
                            IDBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            
                            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);
                            if (orderOverviews != null && orderOverviews.Any())
                            {
                                var productIds = orderOverviews.Select(x => x.Product_Id ?? 0).Where(x => x > 0).ToList();
                                var products = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));

                                foreach (var orderOverview in orderOverviews)
                                {
                                    var vismaLineNumber = ParseStringToInt(orderOverview.VismaBusiness_Id);

                                    VismaLakksOrderLine lakksOrderLine = new VismaLakksOrderLine();
                                    lakksOrderLine.OrderNo = vismaOrderNumber;
                                    lakksOrderLine.LineNo = vismaLineNumber;

                                    if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0)
                                    {
                                        var productObj = await _productRepository.GetSingle(x => x.Id == orderOverview.Product_Id);
                                        if (productObj != null && !string.IsNullOrEmpty(productObj.VismaBusiness_Id))
                                        {
                                            lakksOrderLine.ProductNo = productObj.VismaBusiness_Id;
                                        }
                                    }

                                    lakksOrderLine.Quantity = orderOverview.To_Invoice ?? 0;
                                    lakksOrderLine.PriceInCurrency = orderOverview.Sum_Ex_Vat ?? 0;

                                    lakksOrderLine.DiscountPercent1 = orderOverview.Discount ?? 0;

                                    var url = $"api/OrderLine/{vismaOrderNumber}";
                                    var method = "POST";
                                    if (vismaLineNumber > 0)
                                    {
                                        url = $"api/OrderLine?orderNo={vismaOrderNumber}&lineNo={vismaLineNumber}";
                                        method = "PUT";
                                    }

                                    var responseString = MakeAPIRequest(vismaConfig, method, url, lakksOrderLine).Result;
                                    var response = JsonConvert.DeserializeObject<VismaLakksPaginationResponse<VismaLakksOrderLine>>(responseString);

                                    if (response.Item != null && response.Item.Count > 1 && response.Item.Any())
                                    {
                                        var vismaOrderLineObj = response.Item.FirstOrDefault();
                                        if (vismaOrderLineObj != null)
                                        {
                                            orderOverview.VismaBusiness_Id = vismaOrderLineObj.LineNo.ToString();
                                            await _orderOverviewRepository.Update(orderOverview);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }

            return true;
        }
        private int ParseStringToInt(string strVal)
        {
            int value = 0;
            if (!string.IsNullOrEmpty(strVal))
            {
                if (int.TryParse(strVal, out value))
                {
                }
                else if (int.TryParse(strVal, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                {
                }
            }
            return value;
        }

        private async Task<string> MakeAPIRequest(VismaLakksApiConfiguration vismaLakksConfig, string method, string url, object formData)
        {
            try
            {
                HttpClient httpClient = new HttpClient();
                HttpResponseMessage response = new HttpResponseMessage();

                var uri = new Uri(vismaLakksConfig.API_Url + url);

                httpClient.DefaultRequestHeaders.Add("Apikey", vismaLakksConfig.API_Key);
                httpClient.DefaultRequestHeaders.Add("Companyno", vismaLakksConfig.CompanyNo.ToString());

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("VismaBusiness Lakks error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
