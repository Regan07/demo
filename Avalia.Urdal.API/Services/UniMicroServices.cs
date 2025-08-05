using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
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
    public class UniMicroServices : IUniMicroServices
    {
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository;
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
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly ILoggerManager _logger;
        private readonly string _uniMicroDateFormat = "yyyy-MM-dd";

        public UniMicroServices(
            IConfiguration configuration,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration,
            IDBRepository<UniMicroConfiguration> uniMicroConfigRepository,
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
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
            _uniMicroConfigRepository = uniMicroConfigRepository;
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
            _workTypesRepository = workTypesRepository;
            _hoursRepository = hoursRepository;
            _currencyListRepository = currencyListRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _logger = logger;
        }

        private async Task<UniMicroConfiguration> getUniMicroConfiguration()
        {
            var _uniMicroConfiguration = await _uniMicroConfigRepository.GetSingle(x => x.Id != 0);

            if (_uniMicroConfiguration == null)
            {
                throw new Exception("UniMicro configuration is missing");
            }

            _uniMicroConfiguration = await GetAccessTokenFromRefreshToken(_uniMicroConfiguration);
            return _uniMicroConfiguration;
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
            string baseUrl = _uniMicroAPIConfiguration.Uni_BaseUrl;

            if(model.IsDnB != null && (bool)model.IsDnB)
            {
                baseUrl = _uniMicroAPIConfiguration.DnB_BaseUrl;
            }
            var result = await httpClient.PostAsync(new Uri($"{baseUrl}connect/token"), content);
            var responseText = await result.Content.ReadAsStringAsync();
            _logger.LogInfo("Uni response: " + responseText);
            var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(responseText);
            if (tokenObj == null || string.IsNullOrEmpty(tokenObj.access_token))
            {
                throw new Exception("UniMicro: Login Failed");
            }
            return await updateTokenValues(model, tokenObj);
        }

        public async Task<UniMicroConfiguration> GetAccessTokenFromRefreshToken(UniMicroConfiguration model)
        {
            if (string.IsNullOrEmpty(model.RefreshToken))
            {
                throw new Exception("UniMicro: Authentication failed (Refresh token is missing).");
            }
            if (model.ExpiresIn < DateTime.Now) // reduced 10 mins for safety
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

                string baseUrl = _uniMicroAPIConfiguration.Uni_BaseUrl;

                if (model.IsDnB != null && (bool)model.IsDnB)
                {
                    baseUrl = _uniMicroAPIConfiguration.DnB_BaseUrl;
                }
                var result = await httpClient.PostAsync(new Uri($"{baseUrl}connect/token"), content);
                var resposnseText = await result.Content.ReadAsStringAsync();
                if (!result.IsSuccessStatusCode)
                {
                    //throw new Exception($"UniMicro: Refresh token failed with status code {result.StatusCode}.");
                    throw new Exception($"UniMicro: Refresh token failed with status code {result.StatusCode}. Response: {resposnseText}.");
                }
                var tokenObj = JsonConvert.DeserializeObject<UniMicroAccessTokenFromCodeModel>(resposnseText);
                return await updateTokenValues(model, tokenObj);
            }
            return model;

        }

        private async Task<UniMicroConfiguration> updateTokenValues(UniMicroConfiguration model, UniMicroAccessTokenFromCodeModel tokenObj)
        {
            model.AccessToken = tokenObj.access_token;
            model.RefreshToken = tokenObj.refresh_token;
            model.ExpiresIn = DateTime.Now.AddSeconds(tokenObj.expires_in).AddMinutes(-10); // for safety
            return await _uniMicroConfigRepository.Update(model);
        }


        public async Task<UniMicroActiveUserModel> GetActiveUser()
        {
            var response = await MakeAPIRequest("GET", "api/biz/users?action=current-session", null);
            return JsonConvert.DeserializeObject<UniMicroActiveUserModel>(response);
        }

        #region Customer

        public async Task<UniMicroCustomerModel> SyncCustomer(Customer customer)
        {
            string url = "api/biz/customers";
            string response = string.Empty;
            var postModel = new UniMicroCustomerModel();
            if (customer.UniMicro_Id == 0)
            {
                var customerObj = CommonHelper.Clone(customer);
                postModel = await mapCustomerToUniMicroCustomer(new UniMicroCustomerModel(), customer);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = url + $"/{customer.UniMicro_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", $"{url}?expand=Info,Info.Phones,Info.DefaultPhone,Info.Addresses,Info.Emails,Info.DefaultEmail,Info.ShippingAddress,Info.InvoiceAddress,Dimensions,Info.DefaultBankAccount,Info.Contacts.Info,Info.Contacts.Info.DefaultEmail,Info.Contacts.Info.DefaultPhone", null);
                postModel = JsonConvert.DeserializeObject<UniMicroCustomerModel>(existUniMicroCustomerStr);
                var objFromGet = JsonConvert.SerializeObject(postModel);
                // if customer not exists, reset the value
                if (postModel == null || postModel.ID == 0) return new UniMicroCustomerModel();

                postModel = await mapCustomerToUniMicroCustomer(postModel, customer);
                string refDataForRequestTest = JsonConvert.SerializeObject(postModel);
                response = await MakeAPIRequest("PUT", url, postModel);
            }

            try
            {
                var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(response);
                if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                {
                    // save uni reference to contact table
                    var postContactsList = postModel != null && postModel.ID != 0 && postModel.Info != null && postModel.Info.Contacts != null ? postModel.Info.Contacts.FindAll(x => x.ID == 0) : new List<dynamic>();
                    var newContactsList = uniMicroCustomer != null && uniMicroCustomer.ID != 0 && uniMicroCustomer.Info != null && uniMicroCustomer.Info.Contacts != null ? uniMicroCustomer.Info.Contacts : new List<dynamic>();

                    if (postContactsList.Count > 0 && newContactsList.Count > 0)
                    {
                        var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customer.Id);
                        foreach (var contact in postContactsList)
                        {
                            var newUniContact = newContactsList.Find(x => x._createguid == contact._createguid);
                            if (newUniContact != null)
                            {
                                var contactObj = customerContacts.FirstOrDefault(x => x.Id == contact.Digitool_ID);
                                if (contactObj != null)
                                {
                                    contactObj.UniMicro_Id = newUniContact.ID;
                                    await _contactRepository.Update(contactObj);
                                }
                            }
                        }
                    }

                    // save Uni Reference for Address table
                    var postAddressList = postModel != null && postModel.ID != 0 && postModel.Info != null && postModel.Info.Addresses != null ? postModel.Info.Addresses.FindAll(x => x.ID == 0) : new List<dynamic>();
                    var newAddressList = uniMicroCustomer != null && uniMicroCustomer.ID != 0 && uniMicroCustomer.Info != null && uniMicroCustomer.Info.Addresses != null ? uniMicroCustomer.Info.Addresses : new List<dynamic>();

                    if (postAddressList.Count > 0 && newAddressList.Count > 0)
                    {
                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
                        foreach (var address in postAddressList)
                        {
                            var newUniAddress = newAddressList.Find(x => x._createguid == address._createguid);
                            if (newUniAddress != null)
                            {
                                var addressObj = customerAddresses.FirstOrDefault(x => x.Id == address.Digitool_ID);
                                if (addressObj != null)
                                {
                                    // addressObj.UniMicro_Id = newUniAddress.ID; // * to handle InvoiceAddress
                                    if (uniMicroCustomer.Info.InvoiceAddress != null && uniMicroCustomer.Info.InvoiceAddress._createguid == address._createguid && newUniAddress.ID == -1)
                                    {
                                        addressObj.UniMicro_Id = (int)uniMicroCustomer.Info.InvoiceAddressID;
                                    }
                                    else
                                    {
                                        addressObj.UniMicro_Id = newUniAddress.ID;
                                    }
                                    await _customerAddressRepository.Update(addressObj);
                                }
                            }
                        }
                    }

                }
                else
                {
                    throw new Exception(response);
                }
                return uniMicroCustomer;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during UniMicro syncing! Error: " + ex.Message + $"\n Uni response: {response}");
            }
        }

        private async Task<UniMicroCustomerModel> mapCustomerToUniMicroCustomer(UniMicroCustomerModel uniMicroCustomer, Customer customer)
        {
            if (uniMicroCustomer.ID == 0) // for create
            {
                uniMicroCustomer.OrgNumber = customer.OrganizationNumber;
                uniMicroCustomer.IsPrivate = customer.IsPrivateCustomer;
                uniMicroCustomer.ReminderEmailAddress = customer.Email;
                uniMicroCustomer.Info = new UniMicroCustomerInfoModel();
                uniMicroCustomer.Info.Name = customer.Name;
                uniMicroCustomer.WebUrl = customer.Website;


                if (!string.IsNullOrEmpty(customer.Address))
                {
                    uniMicroCustomer.Info.InvoiceAddress = new UniMicroAddressModel();
                    uniMicroCustomer.Info.InvoiceAddress.AddressLine1 = customer.Address;
                    uniMicroCustomer.Info.InvoiceAddress.PostalCode = customer.PostCode;
                    uniMicroCustomer.Info.InvoiceAddress.City = customer.City;
                }

                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    uniMicroCustomer.Info.DefaultPhone = new UniMicroPhoneModel();
                    uniMicroCustomer.Info.DefaultPhone.Number = customer.Phone;
                    uniMicroCustomer.Info.DefaultPhone.Type = 150102; //  150102 - for mobli
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    uniMicroCustomer.Info.DefaultEmail = new UniMicroEmailModel();
                    uniMicroCustomer.Info.DefaultEmail.EmailAddress = customer.Email;
                }

            }
            else // for update
            {
                uniMicroCustomer.OrgNumber = customer.OrganizationNumber;
                uniMicroCustomer.IsPrivate = customer.IsPrivateCustomer;
                uniMicroCustomer.WebUrl = customer.Website;
                uniMicroCustomer.ReminderEmailAddress = customer.Email;
                uniMicroCustomer.Info.Name = customer.Name;

                if (!string.IsNullOrEmpty(customer.Phone))
                {
                    if (uniMicroCustomer.Info.DefaultPhone == null)
                    {
                        uniMicroCustomer.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroCustomer.Info.DefaultPhone._categoryguid = Guid.NewGuid().ToString();
                    }
                    uniMicroCustomer.Info.DefaultPhone.Number = customer.Phone;
                }

                if (!string.IsNullOrEmpty(customer.Email))
                {
                    if (uniMicroCustomer.Info.DefaultEmail == null)
                    {
                        uniMicroCustomer.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroCustomer.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }
                    uniMicroCustomer.Info.DefaultEmail.EmailAddress = customer.Email;
                }
            }


            var customerAddress = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroCustomer.Info.Addresses == null) uniMicroCustomer.Info.Addresses = new List<dynamic>();

            uniMicroCustomer.Info.Addresses = uniMicroCustomer.Info.Addresses.FindAll(x => x.ID > 0);
            uniMicroCustomer.Info.Addresses.ForEach(x =>
            {
                x.Deleted = true;
            });

            foreach (var address in customerAddress)
            {
                var uniMicroAddressObj = uniMicroCustomer.Info.Addresses.Find(x => x.ID == address.UniMicro_Id);
                if (uniMicroAddressObj == null)
                {
                    uniMicroAddressObj = new UniMicroAddressWithGuid();
                    uniMicroAddressObj.Digitool_ID = address.Id;
                    uniMicroAddressObj.AddressLine1 = address.Address1;
                    uniMicroAddressObj.AddressLine2 = address.Address2;
                    uniMicroAddressObj._createguid = Guid.NewGuid().ToString();
                    uniMicroAddressObj.PostalCode = address.PostCode;
                    uniMicroAddressObj.Country = address.Country;
                    uniMicroAddressObj.City = address.City;
                    uniMicroAddressObj.Deleted = false;
                    uniMicroCustomer.Info.Addresses.Add(uniMicroAddressObj);
                    if (address != null && address.IsDefault == true)
                    {
                        uniMicroCustomer.Info.InvoiceAddress = uniMicroAddressObj;

                        // CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroCustomer.Info.InvoiceAddress = CommonHelper.Clone<UniMicroAddressWithGuid>(uniMicroAddressObj);
                        uniMicroCustomer.Info.InvoiceAddress._createguid = Guid.NewGuid().ToString();

                        uniMicroCustomer.Info.InvoiceAddress._createguid = Guid.NewGuid().ToString();
                        uniMicroCustomer.Info.InvoiceAddressID = 0;
                    }
                }
                else
                {
                    uniMicroAddressObj.Digitool_ID = address.Id;
                    uniMicroAddressObj.AddressLine1 = address.Address1;
                    uniMicroAddressObj.AddressLine2 = address.Address2;
                    uniMicroAddressObj.PostalCode = address.PostCode;
                    uniMicroAddressObj.Country = address.Country;
                    uniMicroAddressObj.City = address.City;
                    uniMicroAddressObj.Deleted = false;

                    if (address.IsDefault == true)
                    {
                        uniMicroCustomer.Info.InvoiceAddress = uniMicroAddressObj;
                        uniMicroCustomer.Info.InvoiceAddressID = address.UniMicro_Id;
                        uniMicroCustomer.Info.InvoiceAddress.ID = address.UniMicro_Id;
                    }
                }
            }


            var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (uniMicroCustomer.Info.Contacts == null) uniMicroCustomer.Info.Contacts = new List<dynamic>();

            uniMicroCustomer.Info.Contacts = uniMicroCustomer.Info.Contacts.FindAll(x => x.ID > 0);
            uniMicroCustomer.Info.Contacts.ForEach(x =>
            {
                x.Deleted = true;
            });
            foreach (var contact in customerContacts)
            {
                var uniMicroContactObj = uniMicroCustomer.Info.Contacts.Find(x => x.ID == contact.UniMicro_Id);
                if (uniMicroContactObj == null)
                {
                    uniMicroContactObj = new UniMicroContactModelWithGuid();
                    uniMicroContactObj.Digitool_ID = contact.Id;
                    uniMicroContactObj._createguid = Guid.NewGuid().ToString();
                    uniMicroContactObj.Info = new UniMicroContactInfoModelWithGuid();
                    uniMicroContactObj.Info.Name = $"{contact.FirstName} {contact.LastName}";
                    uniMicroContactObj.Info._createguid = Guid.NewGuid().ToString();
                    if (uniMicroContactObj.Info.DefaultPhone == null)
                    {
                        uniMicroContactObj.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroContactObj.Info.DefaultPhone._createguid = Guid.NewGuid().ToString();
                    }
                    if (uniMicroContactObj.Info.DefaultEmail == null)
                    {
                        uniMicroContactObj.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroContactObj.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }
                    if (!string.IsNullOrEmpty(contact.MobilePhone))
                    {
                        uniMicroContactObj.Info.DefaultPhone.Number = contact.MobilePhone;
                        uniMicroContactObj.Info.DefaultPhone.Type = 150102; //  150102 - for mobli
                    }
                    if (!string.IsNullOrEmpty(contact.Email))
                    {
                        uniMicroContactObj.Info.DefaultEmail.EmailAddress = contact.Email;
                    }
                    uniMicroContactObj.Deleted = false;
                    uniMicroCustomer.Info.Contacts.Add(uniMicroContactObj);
                }
                else
                {
                    uniMicroContactObj.Digitool_ID = contact.Id;
                    uniMicroContactObj.Info.Name = $"{contact.FirstName} {contact.LastName}";
                    /*if (uniMicroContactObj.Info.DefaultPhone == null)
                    {

                        uniMicroContactObj.Info.DefaultPhone = new UniMicroPhoneModelWithGuid();
                        uniMicroContactObj.Info.DefaultPhone._createguid = Guid.NewGuid().ToString();
                    }*/
                    if (!string.IsNullOrEmpty(contact.MobilePhone))
                    {
                        uniMicroContactObj.Info.DefaultPhone.Number = contact.MobilePhone;
                        uniMicroContactObj.Info.DefaultPhone.Type = 150102; //  150102 - for moblie
                    }
                    /*if (uniMicroContactObj.Info.DefaultEmail == null)
                    {
                        uniMicroContactObj.Info.DefaultEmail = new UniMicroEmailModelWithGuid();
                        uniMicroContactObj.Info.DefaultEmail._createguid = Guid.NewGuid().ToString();
                    }*/
                    if (!string.IsNullOrEmpty(contact.Email))
                    {
                        uniMicroContactObj.Info.DefaultEmail.EmailAddress = contact.Email;
                    }
                    uniMicroContactObj.Deleted = false;
                }
            }

            return uniMicroCustomer;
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

        #region Product

        public async Task<UniMicroProduct> SyncProduct(Product product)
        {

            string response = string.Empty;
            try
            {
                string url = "api/biz/products";
                if (product.UniMicro_Id == 0)
                {
                    var uniMicroCustomer = await mapProductToUniMicroProduct(new UniMicroProduct(), product);
                    response = await MakeAPIRequest("POST", url, uniMicroCustomer);
                }
                else
                {
                    url = url + $"/{product.UniMicro_Id}";
                    var existUniMicroProductStr = await MakeAPIRequest("GET", url, null);
                    var existUniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(existUniMicroProductStr);
                    var uniMicroProduct = await mapProductToUniMicroProduct(existUniMicroProduct, product);
                    response = await MakeAPIRequest("PUT", url, uniMicroProduct);
                }


                var productObj = JsonConvert.DeserializeObject<UniMicroProduct>(response);
                if (productObj._validationResults != null && productObj._validationResults.Count > 0)
                {
                    var results = productObj._validationResults.Values.First();
                    var validationResults = JsonConvert.DeserializeObject<List<UniValidationResults>>(JsonConvert.SerializeObject(results));
                    if (validationResults != null)
                    {
                        string validationMessage = string.Empty;
                        foreach (var validationResult in validationResults)
                        {
                            validationMessage += validationResult.Message;
                        }
                        throw new Exception(validationMessage);
                    }
                }
                return productObj;
            }
            catch (Exception ex)
            {
                throw new Exception($"Something went wrong during UniMicro syncing! {ex.Message.ToString()}, Uni response: {response}");
            }
        }

        public async Task<UniMicroProduct> SyncWorkTypeAsProduct(WorkType product)
        {
            string response = string.Empty;
            try
            {
                string url = "api/biz/products";
                if (product.UniMicro_Id == 0)
                {
                    var uniMicroCustomer = mapWorkTypeToUniMicroProduct(new UniMicroProduct(), product);
                    response = await MakeAPIRequest("POST", url, uniMicroCustomer);
                }
                else
                {
                    url = url + $"/{product.UniMicro_Id}";
                    var existUniMicroProductStr = await MakeAPIRequest("GET", url, null);
                    var existUniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(existUniMicroProductStr);
                    var uniMicroProduct = mapWorkTypeToUniMicroProduct(existUniMicroProduct, product);
                    response = await MakeAPIRequest("PUT", url, uniMicroProduct);
                }


                var productObj = JsonConvert.DeserializeObject<UniMicroProduct>(response);
                if (productObj._validationResults != null && productObj._validationResults.Count > 0)
                {
                    var results = productObj._validationResults.Values.First();
                    var validationResults = JsonConvert.DeserializeObject<List<UniValidationResults>>(JsonConvert.SerializeObject(results));
                    if (validationResults != null)
                    {
                        string validationMessage = string.Empty;
                        foreach (var validationResult in validationResults)
                        {
                            validationMessage += validationResult.Message;
                        }
                        throw new Exception(validationMessage);
                    }
                }
                return productObj;
            }
            catch (Exception ex)
            {
                throw new Exception($"Something went wrong during UniMicro syncing! {ex.Message.ToString()}, Uni response: {response}");
            }
        }

        private UniMicroProduct mapWorkTypeToUniMicroProduct(UniMicroProduct uniMicroProduct, WorkType workType)
        {
            uniMicroProduct.Name = workType.Name;
            uniMicroProduct.CostPrice = (double)(workType.Price ?? 0);
            uniMicroProduct.PriceExVat = (double)(workType.Sale_Price ?? 0);
            uniMicroProduct.VatTypeID = 11;//set as default 25%
            uniMicroProduct.PriceIncVat = uniMicroProduct.PriceExVat + (uniMicroProduct.PriceExVat * (25 / 100));
            uniMicroProduct.Type = "1"; // Default ID for now (1 -> LargerProdukt) in softrig producttype
            uniMicroProduct.PartName = workType.Number;
            uniMicroProduct.ExternalProductNumber = workType.Number;
            if (uniMicroProduct.ID == 0) uniMicroProduct.Dimensions = new UniMicroDimensions();

            return uniMicroProduct;
        }

        private async Task<UniMicroProduct> mapProductToUniMicroProduct(UniMicroProduct uniMicroProduct, Product product)
        {
            uniMicroProduct.Name = product.Name;
            uniMicroProduct.PartName = product.Number;
            uniMicroProduct.Description = product.Description;
            uniMicroProduct.CostPrice = (double)(product.CostPrice ?? 0);
            uniMicroProduct.PriceExVat = (double)(product.SalesPrice ?? 0);
            uniMicroProduct.PriceIncVat = (double)(product.SalesPriceIncVat ?? 0);
            uniMicroProduct.ExternalProductNumber = product.Number;
            uniMicroProduct.Type = "1"; // Default ID for now (1 -> LargerProdukt) in softrig producttype
            if (uniMicroProduct.ID == 0) uniMicroProduct.Dimensions = new UniMicroDimensions();

            if (product.UnitId != null)
            {
                if (product.UnitId != null)
                {
                    var unitObj = await _productUnitsRepository.GetById(product.UnitId ?? 0);
                    if (unitObj != null)
                    {
                        uniMicroProduct.Unit = unitObj.Name;
                    }
                }
            }
            switch (product.VATId)
            {
                case 0:
                    uniMicroProduct.VatTypeID = 15;
                    break;
                case 12:
                    uniMicroProduct.VatTypeID = 14;
                    break;
                case 15:
                    uniMicroProduct.VatTypeID = 12;
                    break;
                case 25:
                    uniMicroProduct.VatTypeID = 11;
                    break;
                default:
                    uniMicroProduct.VatTypeID = 11;
                    break;
            }

            return uniMicroProduct;
        }

        public async Task DeleteProduct(Product product)
        {
            if (product.UniMicro_Id > 0)
            {
                string url = $"api/biz/products/{product.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }


        #endregion Product


        #region Project

        public async Task<UniMicroProject> SyncProjectFromOrder(Order order)
        {
            var payload = new UniMicroProject();
            if (order.UniMicro_Id == 0)
            {
                payload = await mapOrderToUniMicroProject(new UniMicroProject(), order);
            }
            else
            {
                var existUniMicroProjectRes = await MakeAPIRequest("GET", $"api/biz/projects/{order.UniMicro_Id}", null);
                var existUniMicroProject = JsonConvert.DeserializeObject<UniMicroProject>(existUniMicroProjectRes);
                payload = await mapOrderToUniMicroProject(existUniMicroProject, order);
            }

            var uniProject = await saveOrUpdateProject(payload);
            return uniProject;
        }

        public async Task<UniMicroProject> SyncProject(Project project)
        {
            var payload = new UniMicroProject();
            if (project.UniMicro_Id == 0)
            {
                payload = await mapProjectToUniMicroProject(new UniMicroProject(), project);
            }
            else
            {
                var existUniMicroProjectRes = await MakeAPIRequest("GET", $"api/biz/projects/{project.UniMicro_Id}", null);
                var existUniMicroProject = JsonConvert.DeserializeObject<UniMicroProject>(existUniMicroProjectRes);
                payload = await mapProjectToUniMicroProject(existUniMicroProject, project);
            }

            var uniProject = await saveOrUpdateProject(payload);
            return uniProject;
        }

        private async Task<UniMicroProject> saveOrUpdateProject(UniMicroProject project)
        {
            string url = "api/biz/projects";
            string response = string.Empty;
            if (project.ID == 0)
            {
                response = await MakeAPIRequest("POST", url, project);
            }
            else
            {
                url = $"{url}/{project.ID}";
                response = await MakeAPIRequest("PUT", url, project);
            }

            try
            {
                return JsonConvert.DeserializeObject<UniMicroProject>(response);
            }
            catch
            {
                throw new Exception("Something went wrong during UniMicro syncing!");
            }
        }

        private async Task<UniMicroProject> mapOrderToUniMicroProject(UniMicroProject uniMicroProject, Order order)
        {
            uniMicroProject.Name = order.Name;
            uniMicroProject.ProjectNumber = order.Number.ToString();
            uniMicroProject.Description = order.Description;
            uniMicroProject.StartDate = order.StartDate != null ? order.StartDate.Value.ToString("yyyy-MM-dd") : String.Empty;
            uniMicroProject.EndDate = order.EndDate != null ? order.EndDate.Value.ToString("yyyy-MM-dd") : String.Empty;

            var projectLead = await _userRepository.GetSingle(x => x.Id == order.ProjectLead_Id);
            if (projectLead != null) uniMicroProject.ProjectLeadName = projectLead.Name;

            var orderCustomer = await _customerRepository.GetSingle(x => x.Id == order.CustomerId);
            if (orderCustomer != null && orderCustomer.UniMicro_Id > 0)
            {
                uniMicroProject.ProjectCustomerID = orderCustomer.UniMicro_Id;
            }
            uniMicroProject.Description = order.Description;

            return uniMicroProject;
        }

        private async Task<UniMicroProject> mapProjectToUniMicroProject(UniMicroProject uniMicroProject, Project project)
        {
            uniMicroProject.Name = project.Name;
            uniMicroProject.ProjectNumber = project.Number.ToString();
            uniMicroProject.Description = project.Description;
            uniMicroProject.StartDate = project.StartDate != null ? project.StartDate.Value.ToString("yyyy-MM-dd") : String.Empty;
            uniMicroProject.EndDate = project.EndDate != null ? project.EndDate.Value.ToString("yyyy-MM-dd") : String.Empty;

            var projectLead = await _userRepository.GetSingle(x => x.Id == project.ProjectLead_Id);
            if (projectLead != null) uniMicroProject.ProjectLeadName = projectLead.Name;

            var projectCustomer = await _customerRepository.GetSingle(x => x.Id == project.Customer_Id);
            if (projectCustomer != null && projectCustomer.UniMicro_Id > 0)
            {
                uniMicroProject.ProjectCustomerID = projectCustomer.UniMicro_Id;
            }
            uniMicroProject.Description = project.Description;

            return uniMicroProject;
        }

        public async Task DeleteProject(Project project)
        {
            if (project.UniMicro_Id > 0)
            {
                string url = $"api/biz/projects/{project.UniMicro_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        #endregion Project


        #region Invoice
        public async Task<int> GetLastInvoiceNumber()
        {
            var lastInvoiceNumber = 0;
            var response = await MakeAPIRequest("GET", "api/biz/invoices", null);
            if (!string.IsNullOrEmpty(response))
            {
                var invoicesList = JsonConvert.DeserializeObject<List<UniMicroInvoice>>(response);

                if (invoicesList != null && invoicesList.Any())
                {
                    lastInvoiceNumber = invoicesList.Max(x => x.InvoiceNumber) ?? 0;
                } 
            }

            return lastInvoiceNumber;
        }

        public virtual async Task<UniMicroCurrency> GetCurrency(string currencyCode)
        {
            var response = await MakeAPIRequest("GET", $"api/biz/currencycodes?filter=code eq '{currencyCode}'", null);
            if (!string.IsNullOrEmpty(response))
            {
                var currencyList = JsonConvert.DeserializeObject<List<UniMicroCurrency>>(response);
                if (currencyList != null && currencyList.Any())
                {
                    return currencyList.FirstOrDefault();
                }
            }
            throw new Exception($"Currency with code '{currencyCode}' not found in UniMicro.");
        }

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            if (invoice.Type == Constants.INVOICE_TYPE_INVOICE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
            {
                try
                {
                    var uniInvoiceObj = await createInvoice(invoice, invoiceItems);
                    if (uniInvoiceObj != null)
                    {
                        invoice.UniMicro_Id = uniInvoiceObj.ID;
                        invoice.Number = uniInvoiceObj.InvoiceNumber;
                        await _invoicesRepository.Update(invoice);
                    }
                    return invoice;
                }
                catch
                {
                    //if the invoice sync fails then reset the invoice to draft again.
                    invoice.Number = null;
                    invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoicesRepository.Update(invoice);

                    throw;
                }
            }
            else if ((invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && invoice.Invoice_Ref != null)
            {
                var parentInvoice = await _invoicesRepository.GetById((int)invoice.Invoice_Ref);
                if (parentInvoice != null && parentInvoice.UniMicro_Id != 0)
                {
                    string url = $"api/biz/invoices/{parentInvoice.UniMicro_Id}?action=create-credit-draft-invoice";
                    string response = await MakeAPIRequest("PUT", url, string.Empty);
                    var creditNoteResponse = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(response);
                    if (creditNoteResponse != null)
                    {
                        try
                        {
                            url = $"api/biz/invoices/{creditNoteResponse.ID}?action=invoice";
                            var invoicedResponse = await MakeAPIRequest("POST", url, string.Empty);
                            var uniInvoiceObj = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(invoicedResponse);
                            if (uniInvoiceObj != null)
                            {
                                invoice.UniMicro_Id = uniInvoiceObj.ID;
                                invoice.Number = uniInvoiceObj.InvoiceNumber;
                                await _invoicesRepository.Update(invoice);
                            }
                            return invoice;
                        }
                        catch
                        {
                            //if the invoice sync fails then reset the invoice to draft again.
                            invoice.Number = null;
                            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                            await _invoicesRepository.Update(invoice);

                            throw;
                        }
                    }
                    else
                    {
                        throw new Exception($"{url} returned null");
                    }
                }
                else
                {
                    throw new Exception("No related Unimicro invoice is found to credit!");
                }
            }
            return null;
        }

        protected async Task<UniMicroInvoiceResponse> createInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            UniMicroInvoice uniMicroInvoice = new UniMicroInvoice();
            if (invoice.Invoice_Date != null)
            {
                uniMicroInvoice.InvoiceDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
            }
            if (invoice.Due_Date != null)
            {
                uniMicroInvoice.PaymentDueDate = invoice.Due_Date.Value.ToString("yyyy-MM-dd");
            }
            var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
            if (customerObj != null)
            {
                if (customerObj.UniMicro_Id > 0)
                {
                    uniMicroInvoice.CustomerID = customerObj.UniMicro_Id;
                    uniMicroInvoice.CustomerName = customerObj.Name;
                }
                else
                {
                    //sync the customer
                    var uniCustomer = await SyncCustomer(customerObj);
                    if (uniCustomer != null && uniCustomer.ID > 0)
                    {
                        customerObj.UniMicro_Id = uniCustomer.ID;
                        customerObj = await _customerRepository.Update(customerObj);
                        uniMicroInvoice.CustomerID = customerObj.UniMicro_Id;
                        uniMicroInvoice.CustomerName = customerObj.Name;
                    }
                }
            }
            uniMicroInvoice.OurReference = invoice.OurReferenceName ?? String.Empty;
            uniMicroInvoice.YourReference = invoice.Your_Reference;
            uniMicroInvoice.Comment = CommonHelper.StripHTML(invoice.Comments);
            uniMicroInvoice.PaymentInfoTypeID = 5;//need to verify
            uniMicroInvoice.DistributionPlanID = 5;//need to verify

            var orderObj = await _orderRepository.GetById(invoice.Order_Id);
            if (orderObj != null && orderObj.UniMicro_Id > 0)
            {
                uniMicroInvoice.DefaultDimensions = new UniMicroDimensionsForInvoice();
                uniMicroInvoice.DefaultDimensions.ProjectID = orderObj.UniMicro_Id;
            }

            uniMicroInvoice.Items = new List<UniMicroInvoiceItem>();

            IEnumerable<int?> allInvoiceableIds = invoiceItems.Select(x => x.Product_Id);
            if (allInvoiceableIds == null) allInvoiceableIds = new List<int?>();
            var allProducts = await _productsRepository.GetMultiple(x => allInvoiceableIds.Contains(x.Id));
            var allUnits = await _productUnitsRepository.GetAll();
            var allWorkTypes = await _workTypesRepository.GetAll();
            var allHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
            int sortOrder = 1;
            decimal exchangeRate = 1;
            string currencyCode = string.Empty;
            if (invoice.CurrencyRate != null && invoice.CurrencyRate > 0)
            {
                exchangeRate = invoice.CurrencyRate ?? 1;
            }
            uniMicroInvoice.CurrencyExchangeRate = exchangeRate;

            //Find and set the currency
            int InvoiceCurrencyId = invoice.InvoiceCurrencyId ?? 0;
            var currencyObj = await _currencyListRepository.GetById(invoice.InvoiceCurrencyId ?? 0); 
            if(currencyObj != null)
            {
                currencyCode = currencyObj.Name;
            }
            if (string.IsNullOrEmpty(currencyCode))
            {
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.DefaultCurrency))
                {
                    currencyCode = systemConfig.DefaultCurrency;
                }
            }
            if(string.IsNullOrEmpty(currencyCode))
            {
                throw new Exception("No currency code found for the invoice!");
            }
            var uniMicroCurrency = await GetCurrency(currencyCode);
            if (uniMicroCurrency != null)
            {
                uniMicroInvoice.CurrencyCodeID = uniMicroCurrency.ID;
            }
            else
            {
                throw new Exception($"Currency with code '{currencyCode}' not found in UniMicro.");
            }

            foreach (var invoiceItem in invoiceItems)
            {
                var uniMicroOrderItem = new UniMicroInvoiceItem();
                uniMicroOrderItem.ItemText = invoiceItem.Description;
                uniMicroOrderItem.Unit = "EA"; // for test
                if (invoiceItem.Product_Id != null)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                    if (productObj != null)
                    {
                        if (productObj.UniMicro_Id > 0)
                        {
                            uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                            uniMicroOrderItem.ItemText = productObj.Name;
                        }
                        else
                        {
                            //sync the product
                            var uniProduct = await SyncProduct(productObj);
                            if (uniProduct != null && uniProduct.ID > 0)
                            {
                                productObj.UniMicro_Id = uniProduct.ID;
                                productObj = await _productsRepository.Update(productObj);
                                uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                                uniMicroOrderItem.ItemText = productObj.Name;
                            }
                        }
                    }
                }
                else if (invoiceItem.Hour_Ref_Id != null)
                {
                    var hourObj = allHours.FirstOrDefault(x => x.Id == invoiceItem.Hour_Ref_Id);
                    if (hourObj != null && hourObj.Work_Id != null)
                    {
                        var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hourObj.Work_Id);
                        if (workTypeObj != null)
                        {
                            if (workTypeObj.UniMicro_Id > 0)
                            {
                                uniMicroOrderItem.ProductID = workTypeObj.UniMicro_Id;
                                uniMicroOrderItem.ItemText = workTypeObj.Name;
                            }
                            else
                            {
                                //sync the product
                                var uniProduct = await SyncWorkTypeAsProduct(workTypeObj);
                                if (uniProduct != null && uniProduct.ID > 0)
                                {
                                    workTypeObj.TwentyFour7Id = uniProduct.ID;
                                    workTypeObj = await _workTypesRepository.Update(workTypeObj);
                                    uniMicroOrderItem.ProductID = workTypeObj.UniMicro_Id;
                                    uniMicroOrderItem.ItemText = workTypeObj.Name;
                                }
                            }
                        }
                    }
                }
                if (invoiceItem.Unit_Id != null)
                {
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == invoiceItem.Unit_Id);
                    if (unitObj != null)
                    {
                        uniMicroOrderItem.Unit = unitObj.Name;
                    }
                }

                uniMicroOrderItem.NumberOfItems = (double)(invoiceItem.Qty ?? 0);

                uniMicroOrderItem.PriceExVatCurrency = invoiceItem.Base_Price ?? 0;//Current currency value need to be set here
                uniMicroOrderItem.PriceExVat = Math.Round(uniMicroOrderItem.PriceExVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);//Value with excange rate calculated 

                uniMicroOrderItem.VatPercent = invoiceItem.Vat ?? 0;

                switch (uniMicroOrderItem.VatPercent)
                {
                    case 0:
                        uniMicroOrderItem.VatTypeID = 15;
                        break;
                    case 12:
                        uniMicroOrderItem.VatTypeID = 14;
                        break;
                    case 15:
                        uniMicroOrderItem.VatTypeID = 12;
                        break;
                    case 25:
                        uniMicroOrderItem.VatTypeID = 11;
                        break;
                    default:
                        uniMicroOrderItem.VatTypeID = 11;
                        break;
                }

                if (uniMicroOrderItem.VatPercent != 0)
                {
                    uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    uniMicroOrderItem.PriceIncVat = invoiceItem.Base_Price ?? 0;
                }

                uniMicroOrderItem.DiscountPercent = invoiceItem.Discount ?? 0;

                // overall calculation with qty

                uniMicroOrderItem.DiscountCurrency = uniMicroOrderItem.DiscountPercent == 0 ? 0 : (uniMicroOrderItem.PriceExVat / uniMicroOrderItem.DiscountPercent) * (decimal)uniMicroOrderItem.NumberOfItems;
                uniMicroOrderItem.Discount = Math.Round(uniMicroOrderItem.DiscountCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);

                uniMicroOrderItem.SumTotalExVatCurrency = invoiceItem.Sum_Ex_Vat ?? 0;
                uniMicroOrderItem.SumTotalExVat = Math.Round(uniMicroOrderItem.SumTotalExVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);


                uniMicroOrderItem.SumTotalIncVatCurrency = invoiceItem.Price ?? 0;
                uniMicroOrderItem.SumTotalIncVat = Math.Round(uniMicroOrderItem.SumTotalIncVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);

                uniMicroOrderItem.SumVatCurrency = uniMicroOrderItem.SumTotalIncVat - uniMicroOrderItem.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
                uniMicroOrderItem.SumVat = Math.Round(uniMicroOrderItem.SumVatCurrency * exchangeRate, 2, MidpointRounding.AwayFromZero);


                uniMicroOrderItem._isDirty = true;
                uniMicroOrderItem.AccountID = 283;
                uniMicroOrderItem._createguid = Guid.NewGuid().ToString();
                uniMicroOrderItem.SortIndex = sortOrder;
                uniMicroOrderItem.Comment = invoiceItem.Comments;
                sortOrder++;
                uniMicroInvoice.Items.Add(uniMicroOrderItem);
            }

            string url = $"api/biz/invoices";
            string response = await MakeAPIRequest("POST", url, uniMicroInvoice);
            var invoiceResponse = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(response);
            return invoiceResponse;
        }

        /*private async Task<UniMicroInvoiceResponse> createInvoiceUsingOrderPostMethod(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedWithUniMicro_Id>();
            var allUnits = await _productUnitsRepository.GetAll();
            int sortOrder = 1;

            var uniOrder = new UniMicroCustomerOrder();
            uniOrder.StatusCode = 10001;
            uniOrder.ReadyToInvoice = true;
            uniOrder.CurrencyExchangeRate = 1;
            uniOrder.Comment = invoice.Comments;
            if (uniOrder.OrderDate != null)
            {
                uniOrder.OrderDate = invoice.Invoice_Date.Value.ToString(_uniMicroDateFormat);
            }

            uniOrder.YourReference = invoice.Your_Reference;
            if (invoice.Customer_Id != null && invoice.Customer_Id > 0)
            {
                var customerObj = await _customerRepository.GetSingle(x => x.Id == invoice.Customer_Id);
                if (customerObj != null && customerObj.UniMicro_Id > 0)
                {
                    uniOrder.CustomerID = customerObj.UniMicro_Id;
                    uniOrder.EmailAddress = customerObj.Invoice_Email;
                }
            }
            if (invoice.Our_Reference != null && invoice.Our_Reference > 0)
            {
                var ourReferenceObj = await _userRepository.GetSingle(x => x.Id == invoice.Our_Reference);
                if (ourReferenceObj != null)
                {
                    uniOrder.OurReference = ourReferenceObj.Name;

                }
            }
            var uniProjectId = 0;
            var orderObj = await _orderRepository.GetById(invoice.Order_Id);
            if (orderObj != null && orderObj.Project_Id != null && orderObj.Project_Id > 0)
            {
                var projectObj = await _projectRepository.GetById(orderObj.Project_Id ?? 0);
                if (projectObj != null && projectObj.UniMicro_Id > 0)
                {
                    uniOrder.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniOrder.DefaultDimensions.ProjectID = projectObj.UniMicro_Id;
                }
            }

            uniOrder.Items = new List<UniMicroCustomerOrderItem>();
            foreach (var invoiceItem in invoiceItems)
            {
                var productObj = allProducts.FirstOrDefault(x => x.Id == invoiceItem.Product_Id);
                var uniMicroOrderItem = new UniMicroCustomerOrderItem();
                uniMicroOrderItem.ItemText = invoiceItem.Description;
                uniMicroOrderItem.Unit = "EA"; // for test
                if (productObj != null)
                {
                    uniMicroOrderItem.ProductID = productObj.UniMicro_Id;
                    uniMicroOrderItem.ItemText = productObj.Name;
                }
                if (invoiceItem.Unit_Id != null)
                {
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == invoiceItem.Unit_Id);
                    if (unitObj != null)
                    {
                        uniMicroOrderItem.Unit = unitObj.Name;
                    }
                }

                uniMicroOrderItem.NumberOfItems = (double)(invoiceItem.Qty ?? 0);

                uniMicroOrderItem.PriceExVat = invoiceItem.Base_Price ?? 0;
                uniMicroOrderItem.PriceExVatCurrency = uniMicroOrderItem.PriceExVat;

                uniMicroOrderItem.VatPercent = invoiceItem.Vat ?? 0;

                switch (uniMicroOrderItem.VatPercent)
                {
                    case 0:
                        uniMicroOrderItem.VatTypeID = 15;
                        break;
                    case 12:
                        uniMicroOrderItem.VatTypeID = 14;
                        break;
                    case 15:
                        uniMicroOrderItem.VatTypeID = 12;
                        break;
                    case 25:
                        uniMicroOrderItem.VatTypeID = 11;
                        break;
                    default:
                        uniMicroOrderItem.VatTypeID = 11;
                        break;
                }

                if (uniMicroOrderItem.VatPercent != 0)
                {
                    uniMicroOrderItem.PriceIncVat = uniMicroOrderItem.PriceExVat + Math.Round(((invoiceItem.Base_Price ?? 0) * (decimal)uniMicroOrderItem.VatPercent / 100), 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    uniMicroOrderItem.PriceIncVat = (invoiceItem.Base_Price ?? 0);
                }

                uniMicroOrderItem.DiscountPercent = invoiceItem.Discount ?? 0;

                // overall calculation with qty

                uniMicroOrderItem.Discount = uniMicroOrderItem.DiscountPercent == 0 ? 0 : (uniMicroOrderItem.PriceExVat / uniMicroOrderItem.DiscountPercent) * (decimal)uniMicroOrderItem.NumberOfItems;
                uniMicroOrderItem.DiscountCurrency = uniMicroOrderItem.Discount;

                uniMicroOrderItem.SumTotalExVat = invoiceItem.Sum_Ex_Vat ?? 0;
                uniMicroOrderItem.SumTotalExVatCurrency = uniMicroOrderItem.SumTotalExVat;


                uniMicroOrderItem.SumTotalIncVat = invoiceItem.Price ?? 0;
                uniMicroOrderItem.SumTotalIncVatCurrency = uniMicroOrderItem.SumTotalIncVat;

                uniMicroOrderItem.SumVat = uniMicroOrderItem.SumTotalIncVat - uniMicroOrderItem.SumTotalExVat; // sum vat = (vat % / 100) * (sale price)
                uniMicroOrderItem.SumVatCurrency = uniMicroOrderItem.SumVat;


                uniMicroOrderItem._isDirty = true;
                uniMicroOrderItem.AccountID = 283;
                uniMicroOrderItem._createguid = Guid.NewGuid().ToString();
                uniMicroOrderItem.SortIndex = sortOrder;
                uniMicroOrderItem.Comment = invoiceItem.Comments;
                sortOrder++;
                uniOrder.Items.Add(uniMicroOrderItem);
            }

            string url = $"api/biz/orders";
            string obj = JsonConvert.SerializeObject(uniOrder);
            string response = await MakeAPIRequest("POST", url, uniOrder);

            var uniOrderObj = JsonConvert.DeserializeObject<UniMicroCustomerOrder>(response);
            if (uniOrderObj != null && uniOrderObj.ID > 0)
            {
                await MakeAPIRequest("POST", $"{url}/{uniOrderObj.ID}?action=register", uniOrderObj);

                string newUniOrderResponse = await MakeAPIRequest("GET", $"{url}/{uniOrderObj.ID}??hateoas=true&expand=DefaultDimensions,DefaultDimensions.Project", null);
                var newUniOrderObj = JsonConvert.DeserializeObject<dynamic>(newUniOrderResponse);

                string orderItemsResponse = await MakeAPIRequest("GET", $"api/biz/orderitems?filter=CustomerOrderID eq {uniOrderObj.ID}&hateoas=false&expand=Product.VatType,VatType,Account,Dimensions.Info,Dimensions.Project.ProjectTasks,ItemSource.Details", null);
                newUniOrderObj.Items = JsonConvert.DeserializeObject<dynamic>(orderItemsResponse);

                string invoiceResponse = await MakeAPIRequest("PUT", $"{url}/{uniOrderObj.ID}?action=transfer-to-invoice", newUniOrderObj);
                var uniInvoiceObj = JsonConvert.DeserializeObject<UniMicroInvoice>(invoiceResponse);

                if (invoice.Invoice_Date != null)
                {
                    uniInvoiceObj.InvoiceDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                }
                if (invoice.Due_Date != null)
                {
                    uniInvoiceObj.PaymentDueDate = invoice.Due_Date.Value.ToString("yyyy-MM-dd");
                }
                if (uniProjectId > 0)
                {
                    uniInvoiceObj.DefaultDimensions = new UniMicroDimensionsForInvoice();
                    uniInvoiceObj.DefaultDimensions.ProjectID = uniProjectId;
                }
                uniInvoiceObj.PaymentInfoTypeID = 5;//need to verify
                uniInvoiceObj.DistributionPlanID = 5;//need to verify
                if (uniInvoiceObj != null && uniInvoiceObj.ID > 0)
                {
                    //update the status of the invoice
                    invoiceResponse = await MakeAPIRequest("POST", $"api/biz/invoices/{uniInvoiceObj.ID}?action=invoice", string.Empty);
                    var invoiceUpdatedObj = JsonConvert.DeserializeObject<UniMicroInvoiceResponse>(invoiceResponse);

                    return invoiceUpdatedObj;
                }
            }

            return null;
        }*/

        #endregion Invoice

        protected virtual async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var _uniMicroConfiguration = await getUniMicroConfiguration();
                if (string.IsNullOrEmpty(_uniMicroConfiguration.AccessToken)) throw new Exception("Accesstoken missing in uni configuration");
                string accessToken = _uniMicroConfiguration.AccessToken;
                var jwtSecurityToken = new JwtSecurityToken(accessToken);
                jwtSecurityToken.Payload.TryGetValue("AppFramework", out var baseUrl);
                jwtSecurityToken.Payload.TryGetValue("companyKey", out var companyKey);

                // if (companyKey == null)
                // {
                //     companyKey = "751c432e-b50e-4f6b-b0b9-85f2e9da3356";//Only for local
                // }

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");
                if(companyKey != null)
                {
                    httpClient.DefaultRequestHeaders.Add("companykey", $"{companyKey}");
                }

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                _logger.LogInfo($"UNI {method} - ur: {url}, body: {jsonData}");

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
                if(response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new Exception($"Failed with status code {response.StatusCode}");
                }
            }
            catch (WebException ex)
            {

                throw new Exception("UniMicro error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

    }
}

