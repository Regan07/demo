using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class VismaBusinessServices : IVismaBusinessServices
    {
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<VismaBusinessApiConfiguration> _vismaBusinessApiConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ProductUnit> _productUnitsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly ILoggerManager _logger;
        private readonly string _uniMicroDateFormat = "yyyy-MM-dd";

        public VismaBusinessServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IDBRepository<VismaBusinessApiConfiguration> vismaBusinessApiConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<User> userRepository,
            IDBRepository<ProductUnit> productUnitsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<Product> productsRepository,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _vismaBusinessApiConfigRepository = vismaBusinessApiConfigRepository;
            _customerAddressRepository = customerAddressRepository;
            _customerRepository = customerRepository;
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _productUnitsRepository = productUnitsRepository;
            _invoicesRepository = invoicesRepository;
            _orderRepository = orderRepository;
            _projectRepository = projectRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _productsRepository = productsRepository;
            _logger = logger;
        }

        private async Task<VismaBusinessApiConfiguration> getVismaBusinessConfiguration()
        {
            var vismaBusinessApiConfig = await _vismaBusinessApiConfigRepository.GetSingle(x => x.Id != 0);

            if (vismaBusinessApiConfig == null)
            {
                vismaBusinessApiConfig = new VismaBusinessApiConfiguration();
            }

            vismaBusinessApiConfig = await GetAccessToken(vismaBusinessApiConfig);
            return vismaBusinessApiConfig;
        }

        public async Task<VismaBusinessApiConfiguration> GetAccessToken(VismaBusinessApiConfiguration model)
        {

            if (string.IsNullOrEmpty(model.DatabaseId) || string.IsNullOrEmpty(model.ClientId) || string.IsNullOrEmpty(model.ClientSecret)) throw new Exception("Invalid visma business configuration");

            if (model.ExpiresAt == null || model.ExpiresAt < DateTime.Now)
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("audience", "https://api.ecitapps.com/vbgw"),
                    new KeyValuePair<string, string>("grant_type", "client_credentials")
                };

                var content = new FormUrlEncodedContent(pairs);
                var result = await httpClient.PostAsync(new Uri($"https://xiapps.eu.auth0.com/oauth/token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<VismaBusinessTokenModel>(resposnseText);
                if (tokenObj != null)
                {
                    model.AccessToken = tokenObj.access_token;
                    model.ExpiresAt = DateTime.Now.AddHours(24).AddMinutes(-10); // reducing 10 mins for safety
                    if (model.Id > 0)
                    {
                        model = await _vismaBusinessApiConfigRepository.Update(model);
                    } else
                    {
                        model = await _vismaBusinessApiConfigRepository.Add(model);
                    }
                }
            }

            if (string.IsNullOrEmpty(model.AccessToken))
            {
                throw new Exception("visma business configuration access token missing");
            }


            return model;
        }


        #region Customer

        public async Task<VismaBusinessCustomerModel> SyncCustomer(Customer customer)
        {
            return null;
        }

        public async Task DeleteCustomer(Customer customer)
        {
            if (customer.UniMicro_Id > 0)
            {
                string url = $"api/biz/customers/{customer.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        #endregion Customer

        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var vismaBusinessApiConfig = await getVismaBusinessConfiguration();
                
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{vismaBusinessApiConfig.AccessToken}");

                HttpResponseMessage response = new HttpResponseMessage();
                var instance = 1;
                var uri = new Uri($"https://vbapi.ecitapps.com/api/{instance}/{vismaBusinessApiConfig.DatabaseId}/" + url);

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
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    
    }
}

