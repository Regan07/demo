using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Customers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class UniMicroServices : IUniMicroServices
    {
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository;
        private UniMicroConfiguration _uniMicroConfiguration;

        private readonly ILoggerManager _logger;

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IDBRepository<UniMicroConfiguration> uniMicroConfigRepository,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _uniMicroConfigRepository = uniMicroConfigRepository;
            _logger = logger;
            _uniMicroConfiguration = _uniMicroConfigRepository.GetSingle(x => x.Id != 0).Result;
        }

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IMapper mapper,
            ILoggerManager logger,
            string dbName
            )
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _logger = logger;
            _uniMicroConfigRepository =  new DBRepository<UniMicroConfiguration>(_configuration, dbName);
            _uniMicroConfiguration = _uniMicroConfigRepository.GetSingle(x => x.Id != 0).Result;
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromCode(UniMicroConfiguration model, string code)
        {
            var httpClient = new HttpClient();

            var pairs = new List<KeyValuePair<string, string>>
            {
                new KeyValuePair<string, string>("client_id", model.ClientId),
                new KeyValuePair<string, string>("code", code),
                new KeyValuePair<string, string>("grant_type", "authorization_code"),
                new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
            };

            var content = new FormUrlEncodedContent(pairs);
            var result = await httpClient.PostAsync(new Uri($"{_uniMicroAPIConfiguration.AuthUrl}token"), content);
            var resposnseText = await result.Content.ReadAsStringAsync();
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
            return await updateTokenValues(model, tokenObj);
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model)
        {
            if (model.ExpiresIn < DateTime.Now.AddMinutes(-10)) // reduced 10 mins for safety
            {
                var httpClient = new HttpClient();
                var pairs = new List<KeyValuePair<string, string>>
                {
                    new KeyValuePair<string, string>("client_id", model.ClientId),
                    new KeyValuePair<string, string>("refresh_token", model.RefreshToken),
                    new KeyValuePair<string, string>("grant_type", "refresh_token"),
                    new KeyValuePair<string, string>("client_secret", model.ClientSecret),
                    new KeyValuePair<string, string>("redirect_uri", _uniMicroAPIConfiguration.RedirectUrl)
                };

                var content = new FormUrlEncodedContent(pairs);
                var result = await httpClient.PostAsync(new Uri($"{_uniMicroAPIConfiguration.AuthUrl}token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                return await updateTokenValues(model, tokenObj);
            } else
            {
                return model;
            }

        }

        private async Task<UniMicroConfiguration> updateTokenValues(UniMicroConfiguration model, UniMicroAccessTokenFromCodeModel tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.IdToken = tokenObj.id_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in);
            return await _uniMicroConfigRepository.Update(model);
        }


        public async Task<UniMicroActiveUserModel> GetActiveUser()
        {
            var response = await MakeGETRequest("api/biz/users?action=current-session");
            return JsonConvert.DeserializeObject<UniMicroActiveUserModel>(response);
        }

        #region Customer

        public async Task<UniMicroCustomerModel> SyncCustomer(Customer customer)
        {
            return null;
            /*string _sessionToken = returnSessionToken();
            var tripletexCustomer = await mapCustomerToUniMicroCustomer(customer);
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/customer";

            if (tripletexCustomer.id == 0)
            {
                response = MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer);
            }
            else
            {
                url = url + $"/{tripletexCustomer.id}";
                response = MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer, true);
            }
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexCustomer>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }*/
        }


        /* public void DeleteCustomer(Customer contact)
        {
            if (!string.IsNullOrEmpty(contact.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(contact.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/customer/" + id;
                    MakeDELETERequest(url, returnSessionToken());
                }
            }
        }

        public void DeleteASubscription(int id)
        {
            if (id > 0)
            {
                string url = tripletexConfiguration.Api_Url + "/event/subscription/" + id;
                MakeDELETERequest(url, returnSessionToken());
            }
        }

        public void SyncAllCustomersFromTripletex()
        {
            string url = tripletexConfiguration.Api_Url + "/customer";
            var token = GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var customer = getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexCustomer>());
            if (customer != null && customer.Count > 0)
            {
                foreach (var item in customer)
                {
                    SyncCustomerFromTripletex(item);
                    //Thread.Sleep(2000);
                }
            }
        }

        public void SyncAllSuppliersFromTripletex()
        {
            string url = tripletexConfiguration.Api_Url + "/supplier";
            var token = GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var customer = getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexCustomer>());
            if (customer != null && customer.Count > 0)
            {
                foreach (var item in customer)
                {
                    SyncCustomerFromTripletex(item);
                    //Thread.Sleep(2000);
                }
            }

        }

        public void SyncCustomerFromTripletex(TripletexCustomer tripletexObj)
        {
            var customerObj = _customerRepository.GetSingle(x => x.Tripletex_Id == tripletexObj.id.ToString());
            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            customerObj.Tripletex_Id = tripletexObj.id.ToString();
            customerObj.Tripletex_Url = tripletexObj.url;
            if (tripletexObj.isInactive)
            {
                customerObj.IsActive = false;
            }
            else
            {
                customerObj.IsActive = true;
            }
            customerObj.IsCustomer = tripletexObj.isCustomer;
            customerObj.Name = tripletexObj.name;
            if (tripletexObj.isCustomer)
            {
                customerObj.Custom_Number = tripletexObj.customerNumber;
            }
            else if (tripletexObj.isSupplier)
            {
                customerObj.Custom_Number = tripletexObj.supplierNumber;
            }
            customerObj.IsCustomer = tripletexObj.isCustomer;
            customerObj.IsSupplier = tripletexObj.isSupplier;
            customerObj.OrganizationNumber = tripletexObj.organizationNumber;
            customerObj.Vat = tripletexObj.organizationNumber;
            customerObj.Phone = tripletexObj.phoneNumber;
            if (string.IsNullOrEmpty(tripletexObj.phoneNumber))
            {
                customerObj.Phone = tripletexObj.phoneNumberMobile;
            }
            customerObj.Description = tripletexObj.description;
            customerObj.Email = tripletexObj.email;
            customerObj.Invoice_Email = tripletexObj.invoiceEmail;
            customerObj.PaymentTerm = tripletexObj.invoicesDueIn;
            customerObj.PaymentMethod = getPaymentType(tripletexObj.invoiceSendMethod);


            TripletexCustomerAddress postalAddress = null;
            if (tripletexObj.postalAddress != null)
            {
                var address = getEntity<TripletexCustomerAddress>(tripletexObj.postalAddress.url);
                if (address != null && address.value != null)
                {
                    postalAddress = address.value;
                    customerObj.Address = postalAddress.addressLine1;
                    customerObj.City = postalAddress.city;
                    customerObj.PostCode = postalAddress.postalCode;
                }
            }


            if (customerObj.Id == 0)
            {
                customerObj = _customerRepository.Add(customerObj);

                CreateMainAddressAndFacilityAddress(customerObj);

                //sync the addresses
                if (tripletexObj.physicalAddress != null)
                {
                    var address = getEntity<TripletexCustomerAddress>(tripletexObj.physicalAddress.url);
                    if (address != null && address.value != null)
                    {
                        CustomerAddress customerAddress = new CustomerAddress();
                        customerAddress.Customer_Id = customerObj.Id;
                        customerAddress.Address1 = address.value.addressLine1;
                        customerAddress.City = address.value.city;
                        customerAddress.PostCode = address.value.postalCode;
                        customerAddress.Type = Constants.CUSTOMER_VISITING_ADDRESS;
                        _customerAddressRepository.Add(customerAddress);
                    }
                }
            }
            else
            {
                customerObj = _customerRepository.Update(customerObj);
            }

            SyncAllContactFromTripletextByCustomer(customerObj.Id, customerObj.Tripletex_Id);

        }

        public void CreateMainAddressAndFacilityAddress(Customer customer)
        {
            if (!string.IsNullOrEmpty(customer.Address))
            {
                //need to add main address
                CustomerAddress customerAddress = new CustomerAddress();
                customerAddress.Address1 = customer.Address;
                customerAddress.PostCode = customer.PostCode;
                customerAddress.City = customer.City;
                customerAddress.IsMain = true;
                customerAddress.Customer_Id = customer.Id;
                customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                customerAddress = _customerAddressRepository.Add(customerAddress);

            }
        }


        private int getPaymentType(string paymentMethod)
        {
            if (!string.IsNullOrEmpty(paymentMethod))
            {
                var type = 0;
                switch (paymentMethod)
                {
                    case "EMAIL":
                        type = 1;
                        break;
                    case "EHF":
                        type = 2;
                        break;
                    default:
                        type = 0;
                        break;
                }
                return type;
            }
            else return 0;
        }*/
        #endregion Customer

        private async Task<string> MakeGETRequest(string url)
        {
            try
            {
                string accessToken = GetAccessTokenFromRefreshToken(_uniMicroConfiguration).Result.AccessToken;
                var jwtSecurityToken = new JwtSecurityToken(accessToken);
                jwtSecurityToken.Payload.TryGetValue("AppFramework", out var baseUrl);
                jwtSecurityToken.Payload.TryGetValue("companyKey", out var companyKey);
                
                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                httpClient.DefaultRequestHeaders.Add("companykey", $"{companyKey}");
                HttpResponseMessage response = await httpClient.GetAsync(new Uri(baseUrl + url));
                return await response.Content.ReadAsStringAsync();
            }
            catch (WebException ex)
            {
                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        private string MakePOSTORPUTRequest(string url, string authToken, object formData, bool isPut = false)
        {
            try
            {
                var request = (HttpWebRequest)WebRequest.Create(url);

                string formDataStr = JsonConvert.SerializeObject(formData);
                var data = Encoding.UTF8.GetBytes(formDataStr);

                request.Method = "POST";
                if (isPut)
                {
                    request.Method = "PUT";
                }
                request.ContentType = "application/json";
                request.ContentLength = data.Length;
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Authorization", $"Basic {authToken}");
                }

                using (var stream = request.GetRequestStream())
                {
                    stream.Write(data, 0, data.Length);
                }

                var response = (HttpWebResponse)request.GetResponse();

                var responseString = new StreamReader(response.GetResponseStream()).ReadToEnd();
                return responseString;
            }
            catch (WebException ex)
            {
                _logger.LogInfo($"Url : {url}");
                _logger.LogInfo("PostedBody : "+ JsonConvert.SerializeObject(formData));
                string errorMsg = ex.Message;
                if (ex.Response != null)
                {
                    var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();

                    if (!string.IsNullOrEmpty(resp))
                    {
                        _logger.LogError(resp);
                        var errorResp = JsonConvert.DeserializeObject<TripletexErrorResponse>(resp);
                        if (errorResp != null && !string.IsNullOrEmpty(errorResp.message))
                        {
                            errorMsg = errorResp.message;
                        }
                        if (errorResp.validationMessages != null && errorResp.validationMessages.Count > 0)
                        {
                            foreach (var msg in errorResp.validationMessages)
                            {
                                if (msg.message == "Cannot update charged orderLine")//if this error is occurring dont throw the exception
                                {
                                    return msg.message;
                                }
                                errorMsg = errorMsg + $" {msg.message}";
                            }
                        }
                    }
                }
                throw new Exception("Tripletex error: " + errorMsg);
            }
        }

        private string MakeDELETERequest(string url, string authToken)
        {
            try
            {

                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                request.Method = "DELETE";
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Authorization", $"Basic {authToken}");
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
            catch (WebException ex)
            {
                var resp = new StreamReader(ex.Response.GetResponseStream()).ReadToEnd();

                string errorMsg = ex.Message;
                if (!string.IsNullOrEmpty(resp))
                {
                    _logger.LogError(resp);
                    var errorResp = JsonConvert.DeserializeObject<TripletexErrorResponse>(resp);
                    if (errorResp != null && !string.IsNullOrEmpty(errorResp.message))
                    {
                        errorMsg = errorResp.message;
                    }
                    if (errorResp.validationMessages != null && errorResp.validationMessages.Count > 0)
                    {
                        foreach (var msg in errorResp.validationMessages)
                        {
                            errorMsg = errorMsg + $" {msg.message}";
                        }
                    }
                }
                throw new Exception("Tripletex error: " + errorMsg);
            }
        }

       
    }
}

