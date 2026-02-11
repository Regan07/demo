using AutoMapper;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Hangfire;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Linq;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Net;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    public class UniMicroHangfireServices : IUniMicroHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IAdminDBRepository<Tenant> _adminRepository;
        private readonly IUniMicroAPIConfiguration _uniMicroAPIConfiguration;

        public UniMicroHangfireServices(
            ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            IAdminDBRepository<Tenant> adminRepository,
            IUniMicroAPIConfiguration uniMicroAPIConfiguration)
        {
            _logger = logger;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _adminRepository = adminRepository;
            _uniMicroAPIConfiguration = uniMicroAPIConfiguration;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncCustomerFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(strVal);
                        if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                        {
                            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
                            IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository = new DBRepository<UniMicroConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IUnimicroTokenServices _unimicroTokenServices = new UnimicroTokenServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _uniMicroAPIConfiguration, _logger);

                            // Upsert customer placeholder - creates or returns existing customer by UniMicro_Id
                            var customerObjId = await _procedureRepository.UpsertCustomerForUniMicro(uniMicroCustomer.ID);
                            var existingCustomer = await _customerRepository.GetById(customerObjId);

                            // Map UniMicro customer to Digitool customer
                            existingCustomer.UniMicro_Id = uniMicroCustomer.ID;

                            if(uniMicroCustomer.PaymentTermsID != null && uniMicroCustomer.PaymentTermsID != 0)
                            {
                                var paymentTerm = await GetPaymentTerm(
                                                                _uniMicroConfigRepository, 
                                                                _unimicroTokenServices,
                                                                (int)uniMicroCustomer.PaymentTermsID);
                                if(paymentTerm != null)
                                {
                                    existingCustomer.PaymentTerm = paymentTerm.CreditDays;
                                }
                            }

                            existingCustomer.Custom_Number = uniMicroCustomer.CustomerNumber;
                            existingCustomer.Supplier_Number = uniMicroCustomer.CustomerNumber;

                            existingCustomer.Name = uniMicroCustomer.Info?.Name;
                            existingCustomer.OrganizationNumber = uniMicroCustomer.OrgNumber;
                            existingCustomer.UpdatedAt = DateTime.Now;
                            
                            if (uniMicroCustomer.Info?.DefaultEmail != null)
                            {
                                var emailObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultEmail.ToString());
                                if (emailObj?.EmailAddress != null)
                                {
                                    existingCustomer.Email = emailObj.EmailAddress.ToString();
                                }
                            }

                            if (uniMicroCustomer.Info?.DefaultPhone != null)
                            {
                                var phoneObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultPhone.ToString());
                                if (phoneObj?.PhoneNumber != null)
                                {
                                    existingCustomer.Phone = phoneObj.PhoneNumber.ToString();
                                }
                            }

                            // Handle addresses
                            if (uniMicroCustomer.Info?.InvoiceAddress != null)
                            {
                                var invoiceAddress = JsonConvert.DeserializeObject<UniMicroAddressModel>(uniMicroCustomer.Info.InvoiceAddress.ToString());
                                if (invoiceAddress != null)
                                {
                                    existingCustomer.Address = invoiceAddress.AddressLine1;
                                    existingCustomer.PostCode = invoiceAddress.PostalCode;
                                    existingCustomer.City = invoiceAddress.City;
                                }
                            }

                            // Save or update customer
                            if (existingCustomer.Id == 0)
                            {
                                await _customerRepository.Add(existingCustomer);
                            }
                            else
                            {
                                await _customerRepository.Update(existingCustomer);
                            }

                            // Sync contacts
                            if (uniMicroCustomer.Info?.Contacts != null && uniMicroCustomer.Info.Contacts.Any())
                            {
                                foreach (var contactData in uniMicroCustomer.Info.Contacts)
                                {
                                    var contactObj = JsonConvert.DeserializeObject<dynamic>(contactData.ToString());
                                    if (contactObj?.ID != null)
                                    {
                                        int contactId = (int)contactObj.ID;
                                        var existingContact = await _contactRepository.GetSingle(x => x.UniMicro_Id == contactId);
                                        
                                        if (existingContact == null)
                                        {
                                            existingContact = new Contact
                                            {
                                                Customer_Id = existingCustomer.Id
                                            };
                                        }

                                        existingContact.UniMicro_Id = contactId;
                                        
                                        // Parse name into FirstName and LastName
                                        var name = contactObj.Name?.ToString();
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            var nameParts = name.Split(' ', 2);
                                            existingContact.FirstName = nameParts[0];
                                            if (nameParts.Length > 1)
                                            {
                                                existingContact.LastName = nameParts[1];
                                            }
                                        }
                                        
                                        existingContact.Email = contactObj.Email?.ToString();
                                        existingContact.MobilePhone = contactObj.PhoneNumber?.ToString();

                                        if (existingContact.Id == 0)
                                        {
                                            await _contactRepository.Add(existingContact);
                                        }
                                        else
                                        {
                                            await _contactRepository.Update(existingContact);
                                        }
                                    }
                                }
                            }

                            // Sync addresses
                            if (uniMicroCustomer.Info?.Addresses != null && uniMicroCustomer.Info.Addresses.Any())
                            {
                                foreach (var addressData in uniMicroCustomer.Info.Addresses)
                                {
                                    var addressObj = JsonConvert.DeserializeObject<UniMicroAddressModel>(addressData.ToString());
                                    if (addressObj != null && addressObj.ID > 0)
                                    {
                                        int uniMicroAddressId = addressObj.ID;
                                        var existingAddress = await _customerAddressRepository.GetSingle(x => x.UniMicro_Id == uniMicroAddressId);
                                        
                                        if (existingAddress == null)
                                        {
                                            existingAddress = new CustomerAddress
                                            {
                                                Customer_Id = existingCustomer.Id
                                            };
                                        }

                                        existingAddress.UniMicro_Id = addressObj.ID;
                                        existingAddress.Address1 = addressObj.AddressLine1;
                                        existingAddress.Address2 = addressObj.AddressLine2;
                                        existingAddress.PostCode = addressObj.PostalCode;
                                        existingAddress.City = addressObj.City;
                                        existingAddress.Country = addressObj.Country;

                                        if (existingAddress.Id == 0)
                                        {
                                            await _customerAddressRepository.Add(existingAddress);
                                        }
                                        else
                                        {
                                            await _customerAddressRepository.Update(existingAddress);
                                        }
                                    }
                                }
                            }

                            _logger.LogInfo($"Successfully synced customer from UniMicro: {uniMicroCustomer.ID} - {existingCustomer.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncCustomerFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }

        
        public virtual async Task<UniMicroPaymentTerm> GetPaymentTerm(
            IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository,
            IUnimicroTokenServices _unimicroTokenServices,
            int Id)
        {
            var response = await MakeAPIRequest(_uniMicroConfigRepository, _unimicroTokenServices, "GET", $"api/biz/terms/{Id}", null);
            if (!string.IsNullOrEmpty(response))
            {
                var paymentTerm = JsonConvert.DeserializeObject<UniMicroPaymentTerm>(response);
                if (paymentTerm != null)
                {
                    return paymentTerm;
                }
            }
            return null;
        }

        protected virtual async Task<string> MakeAPIRequest(
            IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository,
            IUnimicroTokenServices _unimicroTokenServices,
            string method, string url, object formData)
        {
            try
            {

                var _uniMicroConfiguration = await _uniMicroConfigRepository.GetSingle(x => x.Id != 0);

                if (_uniMicroConfiguration == null)
                {
                    throw new Exception("UniMicro configuration is missing");
                }

                var uniMicroConfigurationObj = await _unimicroTokenServices.RenewRefreshToken(_uniMicroConfiguration);

                uniMicroConfigurationObj = await _uniMicroConfigRepository.Update(uniMicroConfigurationObj);

                if (string.IsNullOrEmpty(uniMicroConfigurationObj.RefreshToken))
                {
                    throw new Exception("UniMicro: Authentication failed (Refresh token is missing).");
                }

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

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncProductFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroProduct = JsonConvert.DeserializeObject<UniMicroProduct>(strVal);
                        if (uniMicroProduct != null && uniMicroProduct.ID > 0)
                        {
                            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<ProductUnit> _productUnitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Upsert product placeholder - creates or returns existing product by UniMicro_Id
                            var productObjId = await _procedureRepository.UpsertProductForUniMicro(uniMicroProduct.ID);
                            var existingProduct = await _productRepository.GetById(productObjId);

                            // Map UniMicro product to Digitool product
                            existingProduct.UniMicro_Id = uniMicroProduct.ID;
                            existingProduct.Name = uniMicroProduct.Name;
                            existingProduct.Number = uniMicroProduct.ExternalProductNumber;
                            existingProduct.Description = uniMicroProduct.Description;
                            existingProduct.SalesPrice = (decimal?)uniMicroProduct.PriceExVat;
                            existingProduct.CostPrice = (decimal?)uniMicroProduct.CostPrice;
                            existingProduct.UpdatedAt = DateTime.Now;

                            // Map VAT type
                            if (uniMicroProduct.VatTypeID.HasValue)
                            {
                                switch (uniMicroProduct.VatTypeID.Value)
                                {
                                    case 1: // 0%
                                        existingProduct.VATId = 0;
                                        break;
                                    case 2: // 12%
                                        existingProduct.VATId = 12;
                                        break;
                                    case 3: // 15%
                                        existingProduct.VATId = 15;
                                        break;
                                    case 4: // 25%
                                        existingProduct.VATId = 25;
                                        break;
                                    default:
                                        existingProduct.VATId = 25;
                                        break;
                                }
                            }

                            // Map unit - find by name or ISO name
                            if (!string.IsNullOrEmpty(uniMicroProduct.Unit))
                            {
                                var unit = await _productUnitsRepository.GetSingle(x => x.Name == uniMicroProduct.Unit || x.Iso_Name == uniMicroProduct.Unit);
                                if (unit != null)
                                {
                                    existingProduct.UnitId = unit.Id;
                                }
                            }

                            // Save or update product
                            if (existingProduct.Id == 0)
                            {
                                await _productRepository.Add(existingProduct);
                            }
                            else
                            {
                                await _productRepository.Update(existingProduct);
                            }

                            _logger.LogInfo($"Successfully synced product from UniMicro: {uniMicroProduct.ID} - {existingProduct.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncProductFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncSupplierFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroSupplier = JsonConvert.DeserializeObject<UniMicroSupplierModel>(strVal);
                        if (uniMicroSupplier != null && uniMicroSupplier.ID > 0)
                        {
                            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Upsert supplier placeholder - creates or returns existing supplier by UniMicro_Id
                            var supplierObjId = await _procedureRepository.UpsertSupplierForUniMicro(uniMicroSupplier.ID);
                            var existingSupplier = await _customerRepository.GetById(supplierObjId);

                            // Map UniMicro supplier to Digitool customer (with IsSupplier flag)
                            existingSupplier.UniMicro_Id = uniMicroSupplier.ID;
                            existingSupplier.Custom_Number = uniMicroSupplier.SupplierNumber;
                            existingSupplier.Supplier_Number = uniMicroSupplier.SupplierNumber;
                            existingSupplier.Name = uniMicroSupplier.Info?.Name;
                            existingSupplier.OrganizationNumber = uniMicroSupplier.OrgNumber;
                            existingSupplier.IsSupplier = true;
                            existingSupplier.UpdatedAt = DateTime.Now;
                            
                            if (uniMicroSupplier.Info?.DefaultEmail != null)
                            {
                                var emailObj = JsonConvert.DeserializeObject<dynamic>(uniMicroSupplier.Info.DefaultEmail.ToString());
                                if (emailObj?.EmailAddress != null)
                                {
                                    existingSupplier.Email = emailObj.EmailAddress.ToString();
                                }
                            }

                            if (uniMicroSupplier.Info?.DefaultPhone != null)
                            {
                                var phoneObj = JsonConvert.DeserializeObject<dynamic>(uniMicroSupplier.Info.DefaultPhone.ToString());
                                if (phoneObj?.PhoneNumber != null)
                                {
                                    existingSupplier.Phone = phoneObj.PhoneNumber.ToString();
                                }
                            }

                            // Handle addresses
                            if (uniMicroSupplier.Info?.InvoiceAddress != null)
                            {
                                var invoiceAddress = JsonConvert.DeserializeObject<UniMicroAddressModel>(uniMicroSupplier.Info.InvoiceAddress.ToString());
                                if (invoiceAddress != null)
                                {
                                    existingSupplier.Address = invoiceAddress.AddressLine1;
                                    existingSupplier.PostCode = invoiceAddress.PostalCode;
                                    existingSupplier.City = invoiceAddress.City;
                                }
                            }

                            // Save or update supplier
                            if (existingSupplier.Id == 0)
                            {
                                await _customerRepository.Add(existingSupplier);
                            }
                            else
                            {
                                await _customerRepository.Update(existingSupplier);
                            }

                            // Sync contacts
                            if (uniMicroSupplier.Info?.Contacts != null && uniMicroSupplier.Info.Contacts.Any())
                            {
                                foreach (var contactData in uniMicroSupplier.Info.Contacts)
                                {
                                    var contactObj = JsonConvert.DeserializeObject<dynamic>(contactData.ToString());
                                    if (contactObj?.ID != null)
                                    {
                                        int contactId = (int)contactObj.ID;
                                        var existingContact = await _contactRepository.GetSingle(x => x.UniMicro_Id == contactId);
                                        
                                        if (existingContact == null)
                                        {
                                            existingContact = new Contact
                                            {
                                                Customer_Id = existingSupplier.Id
                                            };
                                        }

                                        existingContact.UniMicro_Id = contactId;
                                        
                                        // Parse name into FirstName and LastName
                                        var name = contactObj.Name?.ToString();
                                        if (!string.IsNullOrEmpty(name))
                                        {
                                            var nameParts = name.Split(' ', 2);
                                            existingContact.FirstName = nameParts[0];
                                            if (nameParts.Length > 1)
                                            {
                                                existingContact.LastName = nameParts[1];
                                            }
                                        }
                                        
                                        existingContact.Email = contactObj.Email?.ToString();
                                        existingContact.MobilePhone = contactObj.PhoneNumber?.ToString();

                                        if (existingContact.Id == 0)
                                        {
                                            await _contactRepository.Add(existingContact);
                                        }
                                        else
                                        {
                                            await _contactRepository.Update(existingContact);
                                        }
                                    }
                                }
                            }

                            // Sync addresses
                            if (uniMicroSupplier.Info?.Addresses != null && uniMicroSupplier.Info.Addresses.Any())
                            {
                                foreach (var addressData in uniMicroSupplier.Info.Addresses)
                                {
                                    var addressObj = JsonConvert.DeserializeObject<UniMicroAddressModel>(addressData.ToString());
                                    if (addressObj != null && addressObj.ID > 0)
                                    {
                                        int uniMicroAddressId = addressObj.ID;
                                        var existingAddress = await _customerAddressRepository.GetSingle(x => x.UniMicro_Id == uniMicroAddressId);
                                        
                                        if (existingAddress == null)
                                        {
                                            existingAddress = new CustomerAddress
                                            {
                                                Customer_Id = existingSupplier.Id
                                            };
                                        }

                                        existingAddress.UniMicro_Id = addressObj.ID;
                                        existingAddress.Address1 = addressObj.AddressLine1;
                                        existingAddress.Address2 = addressObj.AddressLine2;
                                        existingAddress.PostCode = addressObj.PostalCode;
                                        existingAddress.City = addressObj.City;
                                        existingAddress.Country = addressObj.Country;

                                        if (existingAddress.Id == 0)
                                        {
                                            await _customerAddressRepository.Add(existingAddress);
                                        }
                                        else
                                        {
                                            await _customerAddressRepository.Update(existingAddress);
                                        }
                                    }
                                }
                            }

                            _logger.LogInfo($"Successfully synced supplier from UniMicro: {uniMicroSupplier.ID} - {existingSupplier.Name}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncSupplierFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncOrderFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                Dictionary<int, int> numberSeriesIdAndServiceTypeMapping = new Dictionary<int, int>();//would work only for Bergen Air
                numberSeriesIdAndServiceTypeMapping.Add(19, 2);//KULDE
                numberSeriesIdAndServiceTypeMapping.Add(22, 1);//SERVICE

                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroOrder = JsonConvert.DeserializeObject<UniMicroOrderModel>(strVal);
                        
                        // Determine if we should process this order
                        bool shouldProcess = false;
                        int? serviceType = null;
                        
                        if (uniMicroOrder != null && uniMicroOrder.ID > 0 && uniMicroOrder.OrderNumber.HasValue)
                        {
                            // Check if OrderNumberSeriesID is mapped
                            if (uniMicroOrder.OrderNumberSeriesID != null && numberSeriesIdAndServiceTypeMapping.ContainsKey((int)uniMicroOrder.OrderNumberSeriesID))
                            {
                                shouldProcess = true;
                                serviceType = numberSeriesIdAndServiceTypeMapping[(int)uniMicroOrder.OrderNumberSeriesID];
                            }
                            // If OrderNumberSeriesID is null, check OrderNumber range
                            else if (uniMicroOrder.OrderNumberSeriesID == null && uniMicroOrder.OrderNumber.HasValue)
                            {
                                int orderNumber = uniMicroOrder.OrderNumber.Value;
                                if (orderNumber >= 10000 && orderNumber <= 19999)
                                {
                                    shouldProcess = true;
                                    serviceType = 2; // KULDE (10XXX series)
                                }
                                else if (orderNumber >= 30000 && orderNumber <= 39999)
                                {
                                    shouldProcess = true;
                                    serviceType = 1; // SERVICE (30XXX series)
                                }
                            }
                        }
                        
                        if (shouldProcess)
                        {
                            IDBRepository<ServiceContract> _serviceContractRepository = new DBRepository<ServiceContract>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Prepare name for service contract
                            string serviceContractName = !string.IsNullOrEmpty(uniMicroOrder.OurReference) 
                                ? uniMicroOrder.OurReference 
                                : $"Ordrenr. {uniMicroOrder.OrderNumber}";

                            // Upsert service contract - creates or returns existing by UniMicroId
                            var serviceContractId = await _procedureRepository.UpsertServiceContractForUniMicro(uniMicroOrder.ID, serviceContractName);
                            var existingServiceContract = await _serviceContractRepository.GetById(serviceContractId);

                            // Map UniMicro Order to Digitool ServiceContract
                            existingServiceContract.UniMicroId = uniMicroOrder.ID;
                            existingServiceContract.Number = uniMicroOrder.OrderNumber;
                            existingServiceContract.Name = serviceContractName;

                            //set type based on number series or order number pattern
                            if (serviceType.HasValue)
                            {
                                existingServiceContract.Type = serviceType.Value;
                            }
                            
                            // Map dates
                            existingServiceContract.StartDate = uniMicroOrder.OrderDate;
                            existingServiceContract.EndDate = uniMicroOrder.DeliveryDate;

                            // Map customer if CustomerID exists
                            if (uniMicroOrder.CustomerID.HasValue && uniMicroOrder.CustomerID.Value > 0)
                            {
                                var customer = await _customerRepository.GetSingle(x => x.UniMicro_Id == uniMicroOrder.CustomerID.Value);
                                if (customer != null)
                                {
                                    existingServiceContract.CustomerId = customer.Id;
                                }
                                else
                                {
                                    // Customer not found - fetch from UniMicro and create
                                    try
                                    {
                                        IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository = new DBRepository<UniMicroConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                        IUnimicroTokenServices _unimicroTokenServices = new UnimicroTokenServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _uniMicroAPIConfiguration, _logger);
                                        
                                        var expandParams = "Info,Info.Phones,Info.DefaultPhone,Info.Addresses,Info.Emails,Info.DefaultEmail,Info.ShippingAddress,Info.InvoiceAddress,Dimensions,Info.DefaultBankAccount,Info.Contacts.Info,Info.Contacts.Info.DefaultEmail,Info.Contacts.Info.DefaultPhone";
                                        var customerResponse = await MakeAPIRequest(_uniMicroConfigRepository, _unimicroTokenServices, "GET", $"api/biz/customers/{uniMicroOrder.CustomerID.Value}?expand={expandParams}", null);
                                        
                                        if (!string.IsNullOrEmpty(customerResponse))
                                        {
                                            var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(customerResponse);
                                            if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                                            {
                                                IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                                IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                                // Create new customer
                                                var newCustomer = new Customer
                                                {
                                                    UniMicro_Id = uniMicroCustomer.ID,
                                                    Custom_Number = uniMicroCustomer.CustomerNumber,
                                                    Supplier_Number = uniMicroCustomer.CustomerNumber,
                                                    Name = uniMicroCustomer.Info?.Name,
                                                    OrganizationNumber = uniMicroCustomer.OrgNumber,
                                                    IsCustomer = true,
                                                    IsActive = true,
                                                    CreatedAt = DateTime.Now,
                                                    UpdatedAt = DateTime.Now
                                                };

                                                // Get payment term if specified
                                                if (uniMicroCustomer.PaymentTermsID != null && uniMicroCustomer.PaymentTermsID != 0)
                                                {
                                                    var paymentTerm = await GetPaymentTerm(_uniMicroConfigRepository, _unimicroTokenServices, (int)uniMicroCustomer.PaymentTermsID);
                                                    if (paymentTerm != null)
                                                    {
                                                        newCustomer.PaymentTerm = paymentTerm.CreditDays;
                                                    }
                                                }

                                                // Extract email
                                                if (uniMicroCustomer.Info?.DefaultEmail != null)
                                                {
                                                    var emailObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultEmail.ToString());
                                                    if (emailObj?.EmailAddress != null)
                                                    {
                                                        newCustomer.Email = emailObj.EmailAddress.ToString();
                                                    }
                                                }

                                                // Extract phone
                                                if (uniMicroCustomer.Info?.DefaultPhone != null)
                                                {
                                                    var phoneObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultPhone.ToString());
                                                    if (phoneObj?.PhoneNumber != null)
                                                    {
                                                        newCustomer.Phone = phoneObj.PhoneNumber.ToString();
                                                    }
                                                }

                                                // Handle invoice address
                                                if (uniMicroCustomer.Info?.InvoiceAddress != null)
                                                {
                                                    var invoiceAddress = JsonConvert.DeserializeObject<UniMicroAddressModel>(uniMicroCustomer.Info.InvoiceAddress.ToString());
                                                    if (invoiceAddress != null)
                                                    {
                                                        newCustomer.Address = invoiceAddress.AddressLine1;
                                                        newCustomer.PostCode = invoiceAddress.PostalCode;
                                                        newCustomer.City = invoiceAddress.City;
                                                    }
                                                }

                                                // Save new customer
                                                newCustomer = await _customerRepository.Add(newCustomer);
                                                existingServiceContract.CustomerId = newCustomer.Id;
                                                
                                                _logger.LogInfo($"Created new customer from UniMicro: {uniMicroCustomer.ID} - {newCustomer.Name}");

                                                // Sync contacts if present
                                                if (uniMicroCustomer.Info?.Contacts != null && uniMicroCustomer.Info.Contacts.Any())
                                                {
                                                    foreach (var contactData in uniMicroCustomer.Info.Contacts)
                                                    {
                                                        var contactObj = JsonConvert.DeserializeObject<dynamic>(contactData.ToString());
                                                        if (contactObj?.ID != null)
                                                        {
                                                            int contactId = (int)contactObj.ID;
                                                            var newContact = new Contact
                                                            {
                                                                Customer_Id = newCustomer.Id,
                                                                UniMicro_Id = contactId
                                                            };

                                                            // Parse name into FirstName and LastName
                                                            var name = contactObj.Name?.ToString();
                                                            if (!string.IsNullOrEmpty(name))
                                                            {
                                                                var nameParts = name.Split(' ', 2);
                                                                newContact.FirstName = nameParts[0];
                                                                if (nameParts.Length > 1)
                                                                {
                                                                    newContact.LastName = nameParts[1];
                                                                }
                                                            }

                                                            newContact.Email = contactObj.Email?.ToString();
                                                            newContact.MobilePhone = contactObj.PhoneNumber?.ToString();

                                                            await _contactRepository.Add(newContact);
                                                        }
                                                    }
                                                }

                                                // Sync addresses if present
                                                if (uniMicroCustomer.Info?.Addresses != null && uniMicroCustomer.Info.Addresses.Any())
                                                {
                                                    foreach (var addressData in uniMicroCustomer.Info.Addresses)
                                                    {
                                                        var addressObj = JsonConvert.DeserializeObject<UniMicroAddressModel>(addressData.ToString());
                                                        if (addressObj != null && addressObj.ID > 0)
                                                        {
                                                            var newAddress = new CustomerAddress
                                                            {
                                                                Customer_Id = newCustomer.Id,
                                                                UniMicro_Id = addressObj.ID,
                                                                Address1 = addressObj.AddressLine1,
                                                                Address2 = addressObj.AddressLine2,
                                                                PostCode = addressObj.PostalCode,
                                                                City = addressObj.City,
                                                                Country = addressObj.Country
                                                            };

                                                            await _customerAddressRepository.Add(newAddress);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"Failed to create customer from UniMicro for order {uniMicroOrder.ID}: {ex.ToString()}");
                                    }
                                }
                            }

                            // Map comments
                            existingServiceContract.Comment = uniMicroOrder.Comment;
                            existingServiceContract.InternalComment = uniMicroOrder.InternalNote;

                            if(existingServiceContract.Status == null)
                            {
                                existingServiceContract.Status = 1; // Default to active
                            }

                            // Save or update service contract
                            if (existingServiceContract.Id == 0)
                            {
                                await _serviceContractRepository.Add(existingServiceContract);
                                _logger.LogInfo($"Created new service contract from UniMicro order: {uniMicroOrder.ID} - {existingServiceContract.Name}");
                            }
                            else
                            {
                                await _serviceContractRepository.Update(existingServiceContract);
                                _logger.LogInfo($"Updated service contract from UniMicro order: {uniMicroOrder.ID} - {existingServiceContract.Name}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncOrderFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task SyncProjectFromUniMicroWithHangfire(
            string domain,
            UniMicroEventResponse model)
        {
            try
            {
                var strVal = model.Entity?.ToString();
                if (!string.IsNullOrEmpty(strVal))
                {
                    var tenant = await _adminRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
                    if (tenant != null)
                    {
                        var uniMicroProject = JsonConvert.DeserializeObject<UniMicroProject>(strVal);
                        if (uniMicroProject != null && uniMicroProject.ID > 0)
                        {
                            IDBRepository<Project> _projectRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBProcedureRepository _procedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

                            // Upsert project - creates or returns existing by UniMicroId
                            var projectObjId = await _procedureRepository.UpsertProjectForUniMicro(uniMicroProject.ID, uniMicroProject.ProjectNumberNumeric, uniMicroProject.Name);
                            var existingProject = await _projectRepository.GetById(projectObjId);

                            // Map UniMicro Project to Digitool Project
                            existingProject.UniMicro_Id = uniMicroProject.ID;
                            existingProject.Number = uniMicroProject.ProjectNumberNumeric;
                            existingProject.Name = uniMicroProject.Name;
                            existingProject.Description = uniMicroProject.Description;

                            // Map dates
                            if (!string.IsNullOrEmpty(uniMicroProject.StartDate))
                            {
                                if (DateTime.TryParse(uniMicroProject.StartDate, out DateTime startDate))
                                {
                                    existingProject.StartDate = startDate;
                                }
                            }

                            if (!string.IsNullOrEmpty(uniMicroProject.EndDate))
                            {
                                if (DateTime.TryParse(uniMicroProject.EndDate, out DateTime endDate))
                                {
                                    existingProject.EndDate = endDate;
                                }
                            }

                            // Map customer if ProjectCustomerID exists
                            if (uniMicroProject.ProjectCustomerID > 0)
                            {
                                var customer = await _customerRepository.GetSingle(x => x.UniMicro_Id == uniMicroProject.ProjectCustomerID);
                                if (customer != null)
                                {
                                    existingProject.Customer_Id = customer.Id;
                                }
                                else
                                {
                                    // Customer not found - fetch from UniMicro and create
                                    try
                                    {
                                        IDBRepository<UniMicroConfiguration> _uniMicroConfigRepository = new DBRepository<UniMicroConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                        IUnimicroTokenServices _unimicroTokenServices = new UnimicroTokenServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _uniMicroAPIConfiguration, _logger);
                                        
                                        var expandParams = "Info,Info.Phones,Info.DefaultPhone,Info.Addresses,Info.Emails,Info.DefaultEmail,Info.ShippingAddress,Info.InvoiceAddress,Dimensions,Info.DefaultBankAccount,Info.Contacts.Info,Info.Contacts.Info.DefaultEmail,Info.Contacts.Info.DefaultPhone";
                                        var customerResponse = await MakeAPIRequest(_uniMicroConfigRepository, _unimicroTokenServices, "GET", $"api/biz/customers/{uniMicroProject.ProjectCustomerID}?expand={expandParams}", null);
                                        
                                        if (!string.IsNullOrEmpty(customerResponse))
                                        {
                                            var uniMicroCustomer = JsonConvert.DeserializeObject<UniMicroCustomerModel>(customerResponse);
                                            if (uniMicroCustomer != null && uniMicroCustomer.ID > 0)
                                            {
                                                IDBRepository<Contact> _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                                IDBRepository<CustomerAddress> _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                                                // Create new customer
                                                var newCustomer = new Customer
                                                {
                                                    UniMicro_Id = uniMicroCustomer.ID,
                                                    Custom_Number = uniMicroCustomer.CustomerNumber,
                                                    Supplier_Number = uniMicroCustomer.CustomerNumber,
                                                    Name = uniMicroCustomer.Info?.Name,
                                                    OrganizationNumber = uniMicroCustomer.OrgNumber,
                                                    IsCustomer = true,
                                                    IsActive = true,
                                                    CreatedAt = DateTime.Now,
                                                    UpdatedAt = DateTime.Now
                                                };

                                                // Get payment term if specified
                                                if (uniMicroCustomer.PaymentTermsID != null && uniMicroCustomer.PaymentTermsID != 0)
                                                {
                                                    var paymentTerm = await GetPaymentTerm(_uniMicroConfigRepository, _unimicroTokenServices, (int)uniMicroCustomer.PaymentTermsID);
                                                    if (paymentTerm != null)
                                                    {
                                                        newCustomer.PaymentTerm = paymentTerm.CreditDays;
                                                    }
                                                }

                                                // Extract email
                                                if (uniMicroCustomer.Info?.DefaultEmail != null)
                                                {
                                                    var emailObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultEmail.ToString());
                                                    if (emailObj?.EmailAddress != null)
                                                    {
                                                        newCustomer.Email = emailObj.EmailAddress.ToString();
                                                    }
                                                }

                                                // Extract phone
                                                if (uniMicroCustomer.Info?.DefaultPhone != null)
                                                {
                                                    var phoneObj = JsonConvert.DeserializeObject<dynamic>(uniMicroCustomer.Info.DefaultPhone.ToString());
                                                    if (phoneObj?.PhoneNumber != null)
                                                    {
                                                        newCustomer.Phone = phoneObj.PhoneNumber.ToString();
                                                    }
                                                }

                                                // Handle invoice address
                                                if (uniMicroCustomer.Info?.InvoiceAddress != null)
                                                {
                                                    var invoiceAddress = JsonConvert.DeserializeObject<UniMicroAddressModel>(uniMicroCustomer.Info.InvoiceAddress.ToString());
                                                    if (invoiceAddress != null)
                                                    {
                                                        newCustomer.Address = invoiceAddress.AddressLine1;
                                                        newCustomer.PostCode = invoiceAddress.PostalCode;
                                                        newCustomer.City = invoiceAddress.City;
                                                    }
                                                }

                                                // Save new customer
                                                newCustomer = await _customerRepository.Add(newCustomer);
                                                existingProject.Customer_Id = newCustomer.Id;
                                                
                                                _logger.LogInfo($"Created new customer from UniMicro: {uniMicroCustomer.ID} - {newCustomer.Name}");

                                                // Sync contacts if present
                                                if (uniMicroCustomer.Info?.Contacts != null && uniMicroCustomer.Info.Contacts.Any())
                                                {
                                                    foreach (var contactData in uniMicroCustomer.Info.Contacts)
                                                    {
                                                        var contactObj = JsonConvert.DeserializeObject<dynamic>(contactData.ToString());
                                                        if (contactObj?.ID != null)
                                                        {
                                                            int contactId = (int)contactObj.ID;
                                                            var newContact = new Contact
                                                            {
                                                                Customer_Id = newCustomer.Id,
                                                                UniMicro_Id = contactId
                                                            };

                                                            // Parse name into FirstName and LastName
                                                            var name = contactObj.Name?.ToString();
                                                            if (!string.IsNullOrEmpty(name))
                                                            {
                                                                var nameParts = name.Split(' ', 2);
                                                                newContact.FirstName = nameParts[0];
                                                                if (nameParts.Length > 1)
                                                                {
                                                                    newContact.LastName = nameParts[1];
                                                                }
                                                            }

                                                            newContact.Email = contactObj.Email?.ToString();
                                                            newContact.MobilePhone = contactObj.PhoneNumber?.ToString();

                                                            await _contactRepository.Add(newContact);
                                                        }
                                                    }
                                                }

                                                // Sync addresses if present
                                                if (uniMicroCustomer.Info?.Addresses != null && uniMicroCustomer.Info.Addresses.Any())
                                                {
                                                    foreach (var addressData in uniMicroCustomer.Info.Addresses)
                                                    {
                                                        var addressObj = JsonConvert.DeserializeObject<UniMicroAddressModel>(addressData.ToString());
                                                        if (addressObj != null && addressObj.ID > 0)
                                                        {
                                                            var newAddress = new CustomerAddress
                                                            {
                                                                Customer_Id = newCustomer.Id,
                                                                UniMicro_Id = addressObj.ID,
                                                                Address1 = addressObj.AddressLine1,
                                                                Address2 = addressObj.AddressLine2,
                                                                PostCode = addressObj.PostalCode,
                                                                City = addressObj.City,
                                                                Country = addressObj.Country
                                                            };

                                                            await _customerAddressRepository.Add(newAddress);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"Failed to create customer from UniMicro for project {uniMicroProject.ID}: {ex.ToString()}");
                                    }
                                }
                            }

                            // Map status
                            if (existingProject.Status == null || existingProject.Status == 0)
                            {
                                // Map UniMicro status to Digitool status
                                // You may need to adjust this mapping based on your status codes
                                existingProject.Status = 1; // Default to active
                            }

                            // Save or update project
                            if (existingProject.Id == 0)
                            {
                                await _projectRepository.Add(existingProject);
                                _logger.LogInfo($"Created new project from UniMicro: {uniMicroProject.ID} - {existingProject.Name}");
                            }
                            else
                            {
                                await _projectRepository.Update(existingProject);
                                _logger.LogInfo($"Updated project from UniMicro: {uniMicroProject.ID} - {existingProject.Name}");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("SyncProjectFromUniMicroWithHangfire() - " + ex.ToString());
            }
        }
    }
}
