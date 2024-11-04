/*using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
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
using Avalia.Urdal.DAL.AdminModels;
using System.Globalization;
using System.Xml.Linq;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class VismaLakksSyncDBActionServices : IVismaLakksSyncDBActionServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        
        public VismaLakksSyncDBActionServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 1)]
        public async Task<bool> SyncOrderLines(string dbName, string connectionStringId, int orderId)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = await adminDBRepository.GetSingle(x => x.DBName == dbName);
            
            if (tenant != null)
            {
                // IDBRepository<VismaLakksApiConfiguration> _vismaLakksConfigRepo = new DBRepository<VismaLakksApiConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var vismaConfig = await readVismaLakksApiConfigurationObj(dbName, connectionStringId);
                
                if (vismaConfig != null)
                {
                    // IDBRepository<Order> _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var order = await readOrderObj(dbName, connectionStringId, orderId);
                    
                    if (order != null)
                    {
                        var vismaOrderNumber = ParseStringToInt(order.VismaBusiness_Id);
                        if (vismaOrderNumber > 0)
                        {
                            // IDBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            // IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            
                            var orderOverviews = await readOrderOverviews(dbName, connectionStringId, order.Id);
                            if (orderOverviews != null && orderOverviews.Any())
                            {
                                foreach (var orderOverview in orderOverviews)
                                {
                                    var vismaLineNumber = ParseStringToInt(orderOverview.VismaBusiness_Id);

                                    VismaLakksOrderLine lakksOrderLine = new VismaLakksOrderLine();
                                    lakksOrderLine.OrderNo = vismaOrderNumber;
                                    lakksOrderLine.LineNo = vismaLineNumber;

                                    if (orderOverview.Product_Id != null && orderOverview.Product_Id > 0)
                                    {
                                        var productObj = await readProductObj(dbName, connectionStringId, orderOverview.Product_Id ?? 0);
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

                                    if (response.Item != null && response.Item.Any())
                                    {
                                        var vismaOrderLineObj = response.Item.FirstOrDefault();
                                        if (vismaOrderLineObj != null)
                                        {
                                            var vismaBusinessId = vismaOrderLineObj.LineNo.ToString();
                                            await updateVismaBusinessId(dbName, connectionStringId, vismaBusinessId, orderOverview.Id);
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

        public async Task<VismaLakksApiConfiguration> readVismaLakksApiConfigurationObj(string dbName, string connectionStringId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string queryToSelectOrderMeta = @"SELECT 
                                                    TOP(1) *
                                                FROM 
                                                    [VismaLakksApiConfiguration] 
                                                ";
                DynamicParameters parameters = new DynamicParameters();

                var vismaLakksConfigs = await _con.QueryAsync<VismaLakksApiConfiguration>(queryToSelectOrderMeta, parameters, commandType: CommandType.Text);

                var vismaLakksConfig = vismaLakksConfigs.FirstOrDefault();

                // Perform update to this Project status!
                if (vismaLakksConfig != null)
                {
                    return vismaLakksConfig;
                }
            }

            return null;
        }

        public async Task<Product> readProductObj(string dbName, string connectionStringId, int recordId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string queryToSelectOrderMeta = @"SELECT 
                                                    *
                                                FROM 
                                                    [Product] 
                                                WHERE 
                                                    [Product].Id = @recordId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@recordId", recordId);

                var productInfo = await _con.QueryAsync<Product>(queryToSelectOrderMeta, parameters, commandType: CommandType.Text);

                var productObj = productInfo.FirstOrDefault();

                // Perform update to this Project status!
                if (productObj != null)
                {
                    return productObj;
                }
            }

            return null;
        }

        public async Task<Order> readOrderObj(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string queryToSelectOrderMeta = @"SELECT 
                                                    *
                                                FROM 
                                                    [Order] 
                                                WHERE 
                                                    [Order].Id = @recordId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@recordId", orderId);

                var orderInfo = await _con.QueryAsync<Order>(queryToSelectOrderMeta, parameters, commandType: CommandType.Text);

                var orderObj = orderInfo.FirstOrDefault();

                // Perform update to this Project status!
                if (orderObj != null)
                {
                    return orderObj;
                }
            }

            return null;
        }

        public async Task<IEnumerable<OrderOverview>> readOrderOverviews(string dbName, string connectionStringId, int orderId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();

                string queryToSelectOrderMeta = @"SELECT 
                                                    *
                                                FROM 
                                                    [OrderOverview] 
                                                WHERE 
                                                    [OrderOverview].Order_Id = @orderId";
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@orderId", orderId);

                var orderOverviews = await _con.QueryAsync<OrderOverview>(queryToSelectOrderMeta, parameters, commandType: CommandType.Text);

                return orderOverviews;
            }
        }

        private async Task updateVismaBusinessId (string dbName, string connectionStringId, string vismaBusinessId, int orderOverviewId)
        {
            string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
            connString = string.Format(connString, dbName);

            using (var _con = new SqlConnection(connString))
            {
                _con.Open();
                // Perform update to this Project status!
                DynamicParameters parameters1 = new DynamicParameters();
                parameters1.Add("@vismaBusinessId", vismaBusinessId);
                parameters1.Add("@orderOverviewId", orderOverviewId);
                string queryToUpdate = @"UPDATE [OrderOverview] SET [VismaBusiness_Id] = @vismaBusinessId WHERE Id = @orderOverviewId";
                await _con.ExecuteAsync(queryToUpdate, parameters1, commandType: CommandType.Text);
            }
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
*/