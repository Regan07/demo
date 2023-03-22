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
        private readonly IDBRepository<VismaBusinessApiConfiguration> _vismaBusinessApiConfigRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly ILoggerManager _logger;

        public VismaBusinessServices(
            IDBRepository<VismaBusinessApiConfiguration> vismaBusinessApiConfigRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            ILoggerManager logger)
        {
            _vismaBusinessApiConfigRepository = vismaBusinessApiConfigRepository;
            _customerAddressRepository = customerAddressRepository;
            _customerRepository = customerRepository;
            _logger = logger;
        }

        // Documentation Link
        // https://vbapi.ecitapps.com/docs/index.html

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

        public async Task<Customer> SyncCustomer(Customer customer)
        {
            if (customer.IsCustomer == true || customer.IsPrivateCustomer == true)
            {
                var vismaCustomer = mapCustomerToVismaCustomer(customer);

                //var sresponse = await MakeAPIRequest("GET", $"Customers", null);
                //var allVismaCustomer = JsonConvert.DeserializeObject<List<VismaBusinessCustomerModel>>(sresponse);

                if (vismaCustomer.id > 0)
                {
                    var response = await MakeAPIRequest("PUT", $"Customers/{vismaCustomer.id}", vismaCustomer);

                    // no response will return from put method for successful update
                    // to ensure the update for testing
                    response = await MakeAPIRequest("GET", $"Customers/{vismaCustomer.id}", vismaCustomer);
                    vismaCustomer = JsonConvert.DeserializeObject<VismaBusinessCustomerModel>(response);

                } else
                {
                    vismaCustomer.customerNo = 0;
                    var response = await MakeAPIRequest("POST", "Customers", vismaCustomer);
                    vismaCustomer = JsonConvert.DeserializeObject<VismaBusinessCustomerModel>(response);
                    if (vismaCustomer != null && vismaCustomer.id > 0)
                    {
                        customer.Custom_Number = vismaCustomer.customerNo;
                        customer.VismaBusiness_Id = vismaCustomer.id;
                    } else
                    {
                        var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(response);
                        if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                        {
                            throw new Exception(errorObj.detail);
                        }
                    }
                }
            } else if (customer.IsSupplier == true)
            {
                var vismaSupplier = mapCustomerToVismaSupplier(customer);

                if (vismaSupplier.id > 0)
                {
                    var response = await MakeAPIRequest("PUT", $"Suppliers/{vismaSupplier.id}", vismaSupplier);

                    // no response will return from put method for successful update
                    // to ensure the update for testing
                    response = await MakeAPIRequest("GET", $"Suppliers/{vismaSupplier.id}", vismaSupplier);
                    vismaSupplier = JsonConvert.DeserializeObject<VismaBusinessSupplierModel>(response);

                }
                else
                {
                    vismaSupplier.supplierNo = 0;
                    var response = await MakeAPIRequest("POST", "Suppliers", vismaSupplier);
                    vismaSupplier = JsonConvert.DeserializeObject<VismaBusinessSupplierModel>(response);
                    if (vismaSupplier != null && vismaSupplier.id > 0)
                    {
                        customer.Custom_Number = vismaCustomer.customerNo;
                        customer.VismaBusiness_Id = vismaSupplier.id;
                    }
                    else
                    {
                        var errorObj = JsonConvert.DeserializeObject<VismaBusinessErrorInfoModel>(response);
                        if (errorObj != null && !string.IsNullOrEmpty(errorObj.detail))
                        {
                            throw new Exception(errorObj.detail);
                        }
                    }
                }
            }

            return customer;
        }

        private VismaBusinessCustomerModel mapCustomerToVismaCustomer(Customer customer)
        {
            VismaBusinessCustomerModel model = new VismaBusinessCustomerModel();
            model.id = customer.VismaBusiness_Id ?? 0;
            model.customerNo = customer.Custom_Number ?? 0;
            model.companyNo = customer.OrganizationNumber;
            model.name = customer.Name;
            model.addressLine1 = customer.Address;
            // model.addressLine2 = customer.Address;
            model.postalArea = customer.City;
            model.postCode = customer.PostCode;
            model.countryNo = 47; // 47 -> Norway
            model.paymentTermsForCustomer = 0;
            model.phone = customer.Phone;
            // model.mobilePhone = customer.Phone;
            model.emailAddress = customer.Email;

            return model;
        }

        private VismaBusinessSupplierModel mapCustomerToVismaSupplier(Customer customer)
        {
            VismaBusinessSupplierModel model = new VismaBusinessSupplierModel();
            model.id = customer.VismaBusiness_Id ?? 0;
            model.supplierNo = customer.Custom_Number ?? 0;
            model.companyNo = customer.OrganizationNumber;
            model.name = customer.Name;
            model.addressLine1 = customer.Address;
            // model.addressLine2 = customer.Address;
            model.postalArea = customer.City;
            model.postCode = customer.PostCode;
            // model.countryNo = customer.Country;
            model.phone = customer.Phone;
            model.emailAddress = customer.Email;

            return model;
        }

        #endregion Customer

        public async Task<VismaBusinessOrderModel> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            var vismaOrder = mapInvoiceToVismaOrder(invoice);

            return vismaOrder;
        }

        private VismaBusinessOrderModel mapInvoiceToVismaOrder(Invoice invoice)
        {
            var vismaOrder = new VismaBusinessOrderModel();
            vismaOrder.orderDate = (DateTime)invoice.Invoice_Date;

            return vismaOrder;
        }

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

