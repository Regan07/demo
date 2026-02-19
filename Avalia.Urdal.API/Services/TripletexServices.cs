using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
namespace Avalia.Urdal.API.Services
{

    // Documentation Link
    // https://tripletex.no/v2-docs/#/invoice/Invoice_search

    public class TripletexServices : ITripletexServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductUnit> _productUnitsRepository;
        private readonly IDBRepository<ProductGroup> _productGroupsRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<TripletexSetting> _tripletexSettingRepository;
        private readonly IDBRepository<OrderOverview> _orderMaterialRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<UnitMatrix> _unitMatrixRepository;
        private readonly IDBRepository<ProductSupplier> _productSupplierRepository;
        private readonly IDBRepository<WorkType> _worktypeRepository;
        private readonly IDBRepository<SalesAccount> _saleAccountsRepository;
        private readonly IDBRepository<DAL.Models.TripletexLedgerAccount> _tripletexLedgerAccountsRepository;
        private readonly IDBRepository<DAL.Models.TripletexVatType> _tripletexVatTypeRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OrderIntegrationReference> _orderIntegrationReferenceRepository;

        // private readonly IOrderServices _orderServices;

        // private readonly IAdminDBRepository<Tenant> _adminTenantRepository;

        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;

        private readonly ILoggerManager _logger;
        //private string _sessionToken = string.Empty;
        private readonly int _fetchTripletexRecordsCount = 10000;
        //private TripletexSetting tripletexConfiguration;
        private readonly string _tripletexDateFormat = "yyyy-MM-dd";
        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly HttpClient _sharedHttpClient = new HttpClient();

        private readonly string _tenantDomain;

        public TripletexServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<ProductUnit> productUnitsRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<ProductGroup> productGroupsRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderOverview> orderMaterialRepository,
            IDBRepository<TripletexSetting> tripletexSettingRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<UnitMatrix> unitMatrixRepository,
            IDBRepository<ProductSupplier> productSupplierRepository,
            IDBRepository<WorkType> worktypeRepository,
            IDBRepository<SalesAccount> saleAccountsRepository,
            IDBRepository<DAL.Models.TripletexLedgerAccount> tripletexLedgerAccountsRepository,
            IDBRepository<DAL.Models.TripletexVatType> tripletexVatTypeRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<OrderIntegrationReference> orderIntegrationReferenceRepository,
            IAuthServices authServices,
            //     IOrderServices orderServices,
            //  IAdminDBRepository<Tenant> adminTenantRepository,
            ILoggerManager logger,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _customerAddressRepository = customerAddressRepository;
            _customerRepository = customerRepository;
            _productsRepository = productsRepository;
            _productUnitsRepository = productUnitsRepository;
            _productTaxRepository = productTaxRepository;
            _contactRepository = contactRepository;
            _productGroupsRepository = productGroupsRepository;
            _tripletexSettingRepository = tripletexSettingRepository;
            _orderRepository = orderRepository;
            _orderMaterialRepository = orderMaterialRepository;
            _invoicesRepository = invoicesRepository;
            _projectsRepository = projectsRepository;
            _usersRepository = usersRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _unitMatrixRepository = unitMatrixRepository;
            _productSupplierRepository = productSupplierRepository;
            _worktypeRepository = worktypeRepository;
            _saleAccountsRepository = saleAccountsRepository;
            _tripletexLedgerAccountsRepository = tripletexLedgerAccountsRepository;
            _tripletexVatTypeRepository = tripletexVatTypeRepository;
            _departmentRepository = departmentRepository;
            _currencyListRepository = currencyListRepository;
            _currencyRepository = currencyRepository;
            _hoursRepository = hoursRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _orderIntegrationReferenceRepository = orderIntegrationReferenceRepository;
            //  _adminTenantRepository = adminTenantRepository;

            _dBProcedureRepository = dBProcedureRepository;

            _tenantDomain = authServices.GetDomain();

            //   _orderServices = orderServices;
            _logger = logger;
            _httpClientFactory = httpClientFactory;

        }

        public TripletexServices(
            //  IAdminDBRepository<Tenant> adminTenantRepository,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            ILoggerManager logger,
            Tenant tenant
            )
        {
            // _adminTenantRepository = adminTenantRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _logger = logger;
            _tenantDomain = tenant.Domain;
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productsRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productUnitsRepository = new DBRepository<ProductUnit>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productGroupsRepository = new DBRepository<ProductGroup>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _tripletexSettingRepository = new DBRepository<TripletexSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderMaterialRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _invoicesRepository = new DBRepository<Invoice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _projectsRepository = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _invoiceItemsRepository = new DBRepository<InvoiceItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
            _saleAccountsRepository = new DBRepository<SalesAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _tripletexLedgerAccountsRepository = new DBRepository<DAL.Models.TripletexLedgerAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _tripletexVatTypeRepository = new DBRepository<DAL.Models.TripletexVatType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _unitMatrixRepository = new DBRepository<UnitMatrix>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productSupplierRepository = new DBRepository<ProductSupplier>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyListRepository = new DBRepository<CurrencyList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _currencyRepository = new DBRepository<Currency>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _worktypeRepository = new DBRepository<WorkType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _hoursRepository = new DBRepository<Hour>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _departmentRepository = new DBRepository<Department>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderStatusListRepository = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderIntegrationReferenceRepository = new DBRepository<OrderIntegrationReference>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _httpClientFactory = null; // fallback to shared client when constructed manually
        }

        public async Task<TripletexSetting> getTripletexConfiguration()
        {
            var tripletexConfiguration = await _tripletexSettingRepository.GetSingle(x => x.Id != 0);
            return tripletexConfiguration;
        }

        private async Task<string> returnSessionToken()
        {
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            return token;
        }

        #region Events
        public async Task<string> ListAllSubscribedEvents()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            _logger.LogInfo("empl token :" + tripletexConfiguration.Employee_Token);
            string url = tripletexConfiguration.Api_Url + "/event/subscription";
            var response = await MakeGETRequest(url, await returnSessionToken());
            return response;
        }

        public async Task<bool> SubscribeToEvents(string domain)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            var eventsList = constructAllEvents(domain);
            foreach (var item in eventsList)
            {
                string url = tripletexConfiguration.Api_Url + "/event/subscription";
                var response = await MakePOSTORPUTRequest(url, await returnSessionToken(), item);
                Thread.Sleep(5000);//wait for 5 secs
            }
            return true;
        }

        public async Task<bool> SubscribeToProductEvents(string domain)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            var eventsList = constructProductEvents(domain);
            foreach (var item in eventsList)
            {
                string url = tripletexConfiguration.Api_Url + "/event/subscription";
                var response = await MakePOSTORPUTRequest(url, await returnSessionToken(), item);
                Thread.Sleep(5000);//wait for 5 secs
            }
            return true;
        }

        public List<Dictionary<string, string>> constructAllEvents(string domain)
        {
            string apiUrl = _configuration["WebAPIUrl"];
            List<Dictionary<string, string>> eventsList = new List<Dictionary<string, string>>();
            #region Customer_Events
            {
                //customer create
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "customer.create");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/customer");
                eventsList.Add(valuePairs);
            }
            {
                //customer update
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "customer.update");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/customer");
                eventsList.Add(valuePairs);
            }
            {
                //supplier create
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "supplier.create");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/supplier");
                eventsList.Add(valuePairs);
            }
            {
                //supplier update
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "supplier.update");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/supplier");
                eventsList.Add(valuePairs);
            }

            #endregion
            #region Product_Events
            {
                //product create
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "product.create");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/product");
                eventsList.Add(valuePairs);
            }
            {
                //product update
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "product.update");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/product");
                eventsList.Add(valuePairs);
            }
            #endregion
            //#region Order_Events
            //{
            //    //order create
            //    Dictionary<string, string> valuePairs = new Dictionary<string, string>();
            //    valuePairs.Add("event", "order.create");
            //    valuePairs.Add("targetUrl", $"{apiUrl}tripletex/order");
            //    eventsList.Add(valuePairs);
            //}
            //{
            //    //order update
            //    Dictionary<string, string> valuePairs = new Dictionary<string, string>();
            //    valuePairs.Add("event", "order.update");
            //    valuePairs.Add("targetUrl", $"{apiUrl}tripletex/order");
            //    eventsList.Add(valuePairs);
            //}
            //#endregion
            //#region Customer_Contact_Events
            //{
            //    // Customer contact create
            //    Dictionary<string, string> valuePairs = new Dictionary<string, string>();
            //    valuePairs.Add("event", "contact.create");
            //    valuePairs.Add("targetUrl", $"{apiUrl}tripletex/contact");
            //    eventsList.Add(valuePairs);
            //}
            //{
            //    //Customer contact update
            //    Dictionary<string, string> valuePairs = new Dictionary<string, string>();
            //    valuePairs.Add("event", "contact.update");
            //    valuePairs.Add("targetUrl", $"{apiUrl}tripletex/contact");
            //    eventsList.Add(valuePairs);
            //}
            //#endregion
            #region Project_Events

            {
                // Customer contact create
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "project.create");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/project");
                eventsList.Add(valuePairs);
            }
            {
                //Customer contact update
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "project.update");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/project");
                eventsList.Add(valuePairs);
            }

            #endregion
            return eventsList;
        }

        public List<Dictionary<string, string>> constructProductEvents(string domain)
        {
            string apiUrl = _configuration["WebAPIUrl"];
            List<Dictionary<string, string>> eventsList = new List<Dictionary<string, string>>();
            #region Product_Events
            {
                //product create
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "product.create");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/product");
                eventsList.Add(valuePairs);
            }
            {
                //product update
                Dictionary<string, string> valuePairs = new Dictionary<string, string>();
                valuePairs.Add("event", "product.update");
                valuePairs.Add("targetUrl", $"{apiUrl}api/tripletex/{domain}/product");
                eventsList.Add(valuePairs);
            }
            #endregion
            return eventsList;
        }

        #endregion

        #region Entities

        public async Task<List<T>> GetTripletexEntities<T>(string url)
        {
            var response = await MakeGETRequest(url, await returnSessionToken());
            var records = JsonConvert.DeserializeObject<TripletexListResponse<T>>(response);
            if (records != null && records.values != null)
            {
                return records.values;
            }
            else
            {
                return new List<T>();
            }
        }

        private async Task<TripletexResponse<T>> getEntity<T>(string url)
        {
            if (!url.StartsWith("https://"))
            {
                url = $"https://{url}";
            }
            var response = await MakeGETRequest(url, await returnSessionToken());
            var record = JsonConvert.DeserializeObject<TripletexResponse<T>>(response);
            return record;
        }

        #endregion
        public async Task<List<TripletexEmployee>> GetTripletexEmployees()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/employee";
            return await GetTripletexEntities<TripletexEmployee>(url);
        }

        #region Department

        public async Task<TripletexDepartment> AddOrUpdateDepartment(Department digitoolDepartment)
        {
            string _sessionToken = await returnSessionToken();
            var tripletexConfiguration = await getTripletexConfiguration();
            var tripletexDepartment = mapToTripletexDepartment(digitoolDepartment);
            string url = tripletexConfiguration.Api_Url + "/department";
            string response = string.Empty;
            if (tripletexDepartment.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexDepartment);
            }
            else
            {
                url = url + $"/{tripletexDepartment.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexDepartment, true);
            }
            if (!string.IsNullOrEmpty(response))
            {
                var newObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexDepartment>>(response);
                return newObj.value;
            }
            else
            {
                throw new Exception("Emptry response was returned!");
            }
        }

        private TripletexDepartment mapToTripletexDepartment(Department digitoolDepartment)
        {
            TripletexDepartment tripletexDepartment = new TripletexDepartment();
            if (!string.IsNullOrEmpty(digitoolDepartment.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(digitoolDepartment.Tripletex_Id, out id))
                {
                    tripletexDepartment.id = id;
                }
            }
            tripletexDepartment.name = digitoolDepartment.Name;
            tripletexDepartment.departmentNumber = digitoolDepartment.Number;
            if (digitoolDepartment.IsActive != null && (bool)digitoolDepartment.IsActive)
            {
                tripletexDepartment.isInactive = false;
            }
            else
            {
                tripletexDepartment.isInactive = true;
            }
            return tripletexDepartment;
        }

        #endregion

        #region Customer

        public async Task<TripletexCustomerAndSupplierSyncResponse> SyncCustomerOrSupplier(Customer customer)
        {
            // Check if entity is both customer and supplier
            if((customer.IsCustomer == true || customer.IsPrivateCustomer == true) && customer.IsSupplier == true)
            {
                var response = await SyncCustomerAndSupplier(customer);
                return response;
            }
            else if(customer.IsSupplier != null && customer.IsSupplier == true)
            {
                var response = await SyncSupplier(customer);
                return new TripletexCustomerAndSupplierSyncResponse
                {
                    id = response.id,
                    url = response.url,
                    customerNumber = response.customerNumber != 0 ? response.customerNumber : response.supplierNumber,
                    supplierNumber = response.supplierNumber,
                    postalAddress = response.postalAddress,
                    physicalAddress = response.physicalAddress
                };
            }
            else
            {
                var response = await SyncCustomer(customer);
                return new TripletexCustomerAndSupplierSyncResponse
                {
                    id = response.id,
                    url = response.url,
                    customerNumber = response.customerNumber,
                    supplierNumber = response.supplierNumber != 0 ? response.supplierNumber : response.customerNumber,
                    postalAddress = response.postalAddress,
                    physicalAddress = response.physicalAddress
                };
            }
        }

        public async Task<TripletexCustomer> SyncCustomer(Customer customer)
        {
            // if(!string.IsNullOrEmpty(customer.Tripletex_Url) && customer.Tripletex_Url.Contains("/supplier/"))
            // {
            //     // in case the customer is already synced as customer, we cannot sync it as supplier
            //     throw new Exception("This entity is already synced as Supplier in Tripletex. Cannot sync the same entity as Customer.");
            // }

            string _sessionToken = await returnSessionToken();
            var tripletexConfiguration = await getTripletexConfiguration();
            var tripletexCustomerPayload = await mapCustomerToTripletexCustomer(customer, _sessionToken, tripletexConfiguration);

            var tripletexCustomer =  tripletexCustomerPayload.TripletexCustomer;
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/customer";

            if (tripletexCustomer.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer);
            }
            else
            {
                url = url + $"/{tripletexCustomer.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer, true);
            }
            
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexCustomer>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                // update the postal address id in digitool
                if (tripletexCustomerPayload.PostalAddressDigitoolId != null && tripletexCustomerPayload.PostalAddressDigitoolId > 0)
                {
                    var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PostalAddressDigitoolId);
                    if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.postalAddress != null)
                    {
                        customerAddress.Tripletex_Id = tripleTexResponseObj.value.postalAddress.id.ToString();
                        await _customerAddressRepository.Update(customerAddress);
                    }
                }

                // update the physical address id in digitool
                if (tripletexCustomerPayload.PhysicalAddressDigitoolId != null && tripletexCustomerPayload.PhysicalAddressDigitoolId > 0)
                {
                    var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PhysicalAddressDigitoolId);
                    if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.physicalAddress != null)
                    {
                        customerAddress.Tripletex_Id = tripleTexResponseObj.value.physicalAddress.id.ToString();
                        await _customerAddressRepository.Update(customerAddress);
                    }
                }

                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }

        public async Task<TripletexSupplier> SyncSupplier(Customer customer)
        {

            // if(!string.IsNullOrEmpty(customer.Tripletex_Url) && customer.Tripletex_Url.Contains("/customer/"))
            // {
            //     // in case the customer is already synced as customer, we cannot sync it as supplier
            //     throw new Exception("This entity is already synced as Customer in Tripletex. Cannot sync the same entity as Supplier.");
            // }

            string _sessionToken = await returnSessionToken();
            var tripletexConfiguration = await getTripletexConfiguration();
            var tripletexCustomerPayload = await mapSupplierToTripletexSupplier(customer, _sessionToken, tripletexConfiguration);

            var tripletexSupplier =  tripletexCustomerPayload.TripletexSupplier;
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/supplier";
            if (tripletexSupplier.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexSupplier);
            }
            else
            {
                url = url + $"/{tripletexSupplier.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexSupplier, true);
            }
            
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexSupplier>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                // update the postal address id in digitool
                if (tripletexCustomerPayload.PostalAddressDigitoolId != null && tripletexCustomerPayload.PostalAddressDigitoolId > 0)
                {
                    var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PostalAddressDigitoolId);
                    if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.postalAddress != null)
                    {
                        customerAddress.Tripletex_Id = tripleTexResponseObj.value.postalAddress.id.ToString();
                        await _customerAddressRepository.Update(customerAddress);
                    }
                }

                // update the physical address id in digitool
                if (tripletexCustomerPayload.PhysicalAddressDigitoolId != null && tripletexCustomerPayload.PhysicalAddressDigitoolId > 0)
                {
                    var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PhysicalAddressDigitoolId);
                    if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.physicalAddress != null)
                    {
                        customerAddress.Tripletex_Id = tripleTexResponseObj.value.physicalAddress.id.ToString();
                        await _customerAddressRepository.Update(customerAddress);
                    }
                }

                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }

        public async Task<TripletexCustomerAndSupplierSyncResponse> SyncCustomerAndSupplier(Customer customer)
        {
            string _sessionToken = await returnSessionToken();
            var tripletexConfiguration = await getTripletexConfiguration();
            
            string response = string.Empty;

            if(!string.IsNullOrEmpty(customer.Tripletex_Url) && customer.Tripletex_Url.Contains("/supplier/"))
            {
                // Map customer data to Tripletex customer format with both flags enabled
                var tripletexCustomerPayload = await mapSupplierToTripletexSupplier(customer, _sessionToken, tripletexConfiguration);
                var tripletexCustomer = tripletexCustomerPayload.TripletexSupplier;
                
                // Set both flags to true for dual sync
                tripletexCustomer.isCustomer = true;
                tripletexCustomer.isSupplier = true;
                
                string url = tripletexConfiguration.Api_Url + "/supplier";
                
                if (tripletexCustomer.id == 0)
                {
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer);
                }
                else
                {
                    url = url + $"/{tripletexCustomer.id}";
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer, true);
                }

                var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexCustomer>>(response);
                if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                {
                    // Update the postal address id in digitool
                    if (tripletexCustomerPayload.PostalAddressDigitoolId != null && tripletexCustomerPayload.PostalAddressDigitoolId > 0)
                    {
                        var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PostalAddressDigitoolId);
                        if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.postalAddress != null)
                        {
                            customerAddress.Tripletex_Id = tripleTexResponseObj.value.postalAddress.id.ToString();
                            await _customerAddressRepository.Update(customerAddress);
                        }
                    }

                    // Update the physical address id in digitool
                    if (tripletexCustomerPayload.PhysicalAddressDigitoolId != null && tripletexCustomerPayload.PhysicalAddressDigitoolId > 0)
                    {
                        var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PhysicalAddressDigitoolId);
                        if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.physicalAddress != null)
                        {
                            customerAddress.Tripletex_Id = tripleTexResponseObj.value.physicalAddress.id.ToString();
                            await _customerAddressRepository.Update(customerAddress);
                        }
                    }

                    // Return both customer and supplier numbers
                    return new TripletexCustomerAndSupplierSyncResponse
                    {
                        id = tripleTexResponseObj.value.id,
                        url = tripleTexResponseObj.value.url,
                        customerNumber = tripleTexResponseObj.value.customerNumber,
                        supplierNumber = tripleTexResponseObj.value.supplierNumber,
                        postalAddress = tripleTexResponseObj.value.postalAddress,
                        physicalAddress = tripleTexResponseObj.value.physicalAddress
                    };
                }
                else
                {
                    throw new Exception("Something went wrong during tripletex dual customer/supplier syncing!");
                }
            }
            else
            {
                // Map customer data to Tripletex customer format with both flags enabled
                var tripletexCustomerPayload = await mapCustomerToTripletexCustomer(customer, _sessionToken, tripletexConfiguration);
                var tripletexCustomer = tripletexCustomerPayload.TripletexCustomer;
                
                // Set both flags to true for dual sync
                tripletexCustomer.isCustomer = true;
                tripletexCustomer.isSupplier = true;
                
                string url = tripletexConfiguration.Api_Url + "/customer";
                
                if (tripletexCustomer.id == 0)
                {
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer);
                }
                else
                {
                    url = url + $"/{tripletexCustomer.id}";
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexCustomer, true);
                }

                var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexCustomer>>(response);
                if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                {
                    // Update the postal address id in digitool
                    if (tripletexCustomerPayload.PostalAddressDigitoolId != null && tripletexCustomerPayload.PostalAddressDigitoolId > 0)
                    {
                        var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PostalAddressDigitoolId);
                        if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.postalAddress != null)
                        {
                            customerAddress.Tripletex_Id = tripleTexResponseObj.value.postalAddress.id.ToString();
                            await _customerAddressRepository.Update(customerAddress);
                        }
                    }

                    // Update the physical address id in digitool
                    if (tripletexCustomerPayload.PhysicalAddressDigitoolId != null && tripletexCustomerPayload.PhysicalAddressDigitoolId > 0)
                    {
                        var customerAddress = await _customerAddressRepository.GetById((int)tripletexCustomerPayload.PhysicalAddressDigitoolId);
                        if (customerAddress != null && tripleTexResponseObj.value != null && tripleTexResponseObj.value.physicalAddress != null)
                        {
                            customerAddress.Tripletex_Id = tripleTexResponseObj.value.physicalAddress.id.ToString();
                            await _customerAddressRepository.Update(customerAddress);
                        }
                    }

                    // Return both customer and supplier numbers
                    return new TripletexCustomerAndSupplierSyncResponse
                    {
                        id = tripleTexResponseObj.value.id,
                        url = tripleTexResponseObj.value.url,
                        customerNumber = tripleTexResponseObj.value.customerNumber,
                        supplierNumber = tripleTexResponseObj.value.supplierNumber,
                        postalAddress = tripleTexResponseObj.value.postalAddress,
                        physicalAddress = tripleTexResponseObj.value.physicalAddress
                    };
                }
                else
                {
                    throw new Exception("Something went wrong during tripletex dual customer/supplier syncing!");
                }
            }
        }

        private async Task<T> getExistTripletexCustomerOrSupplier<T>(string authToken, string url)
        {

            var client = _httpClientFactory?.CreateClient("Tripletex") ?? _sharedHttpClient;
            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authToken);
            using var response = await client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
            string contents = await response.Content.ReadAsStringAsync().ConfigureAwait(false);

            if (response.IsSuccessStatusCode)
            {
                var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<T>>(contents);
                if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                {
                    return tripleTexResponseObj.value;
                }
            }
            else
            {
                var errorResp = JsonConvert.DeserializeObject<TripletexErrorResponse>(contents);
                if (errorResp != null)
                {
                    if (errorResp.status == 404)
                    {
                        return default(T);
                    }
                    else
                    {
                        throw new Exception("Tripletex error: " + errorResp.message);
                    }
                }
            }

            return default(T);
        }


        private async Task<TripletexCustomerWithDigitoolAddressRef> mapCustomerToTripletexCustomer(Customer customer, string token, TripletexSetting tripletexConfiguration)
        {
            TripletexCustomerWithDigitoolAddressRef tripletexCustomerWithDigitoolAddressRef = new TripletexCustomerWithDigitoolAddressRef();
            TripletexCustomer tripletexCustomer = new TripletexCustomer();
            if (!string.IsNullOrEmpty(customer.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(customer.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + $"/customer/{id}";
                    var existingTripletexObj = await getExistTripletexCustomerOrSupplier<TripletexCustomer>(token, url);//get and set the object once, so to handle the supplier number reading/setting from tripletex
                    if (existingTripletexObj != null)
                    {
                        tripletexCustomer = existingTripletexObj;

                        try
                        {
                            //read all the addresses from tripletex and set them
                            if (tripletexCustomer.physicalAddress != null && tripletexCustomer.physicalAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexCustomer.physicalAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexCustomer.physicalAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }

                        try
                        {
                            //read the postal address from tripletex
                            if (tripletexCustomer.postalAddress != null && tripletexCustomer.postalAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexCustomer.postalAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexCustomer.postalAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }

                        try
                        {
                            //read the delivery address from tripletex
                            if (tripletexCustomer.deliveryAddress != null && tripletexCustomer.deliveryAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexCustomer.deliveryAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexCustomer.deliveryAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }
                    }
                    tripletexCustomer.id = id;
                }
            }
            tripletexCustomer.description = customer.Description;
            tripletexCustomer.email = customer.Email;
            tripletexCustomer.invoiceEmail = customer.Invoice_Email;
            tripletexCustomer.isCustomer = customer.IsCustomer ?? false;
            if (!tripletexCustomer.isCustomer && customer.IsPrivateCustomer == true)
            {
                tripletexCustomer.isPrivateIndividual = true;
                tripletexCustomer.invoiceEmail = customer.Invoice_Email ?? customer.Email;
            }
            tripletexCustomer.isSupplier = false;
            tripletexCustomer.name = customer.Name;
            tripletexCustomer.invoicesDueIn = customer.PaymentTerm ?? 0;
            tripletexCustomer.organizationNumber = customer.OrganizationNumber;
            if (customer.PaymentTerm != null && customer.PaymentTerm != 0)
            {
                tripletexCustomer.invoicesDueIn = customer.PaymentTerm ?? 0;
            }

            if (customer.PaymentMethod != null && customer.PaymentMethod != 0)
            {
                if (customer.PaymentMethod == Constants.CUSTOMER_PAYMENT_METHOD_EMAIL)
                {
                    tripletexCustomer.invoiceSendMethod = "EMAIL";
                }
                else if (customer.PaymentMethod == Constants.CUSTOMER_PAYMENT_METHOD_EHF)
                {
                    tripletexCustomer.invoiceSendMethod = "EHF";
                }
            }
            if (customer.IsActive != null && customer.IsActive == true)
            {
                tripletexCustomer.isInactive = false;
            }
            else
            {
                tripletexCustomer.isInactive = true;
            }

            tripletexCustomer.phoneNumber = customer.Phone;
            tripletexCustomer.phoneNumberMobile = customer.Phone;

            string physicalAddressCountryName = string.Empty;
            var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (customerAddresses != null && customerAddresses.Any())
            {
                {
                    var addressObj = customerAddresses.FirstOrDefault(x => x.Type == Constants.CUSTOMER_VISITING_ADDRESS);
                    if (addressObj != null)
                    {
                        tripletexCustomerWithDigitoolAddressRef.PhysicalAddressDigitoolId = addressObj.Id;

                        var physicalAddress = tripletexCustomer.physicalAddress;
                        if (physicalAddress == null) physicalAddress = new TripletexCustomerAddress();
                        physicalAddress.addressLine1 = addressObj.Address1;
                        physicalAddress.addressLine2 = addressObj.Address2;
                        physicalAddress.city = addressObj.City;
                        physicalAddress.postalCode = addressObj.PostCode;
                        physicalAddressCountryName = addressObj.Country;
                        physicalAddress.country = await getCountry(addressObj.Country, token, tripletexConfiguration);
                        tripletexCustomer.physicalAddress = physicalAddress;
                    }
                }

                {
                    var addressObj = customerAddresses.FirstOrDefault(x => x.Type == Constants.CUSTOMER_POSTAL_ADDRESS);
                    if (addressObj != null)
                    {
                        tripletexCustomerWithDigitoolAddressRef.PostalAddressDigitoolId = addressObj.Id;

                        var postalAddress = tripletexCustomer.postalAddress;
                        if (postalAddress == null) postalAddress = new TripletexCustomerAddress();
                        postalAddress.addressLine1 = addressObj.Address1;
                        postalAddress.addressLine2 = addressObj.Address2;
                        postalAddress.city = addressObj.City;
                        postalAddress.postalCode = addressObj.PostCode;
                        if (physicalAddressCountryName == addressObj.Country
                                && tripletexCustomer.physicalAddress != null
                                && tripletexCustomer.physicalAddress.country != null)
                        {
                            postalAddress.country = tripletexCustomer.physicalAddress.country;
                        }
                        else
                        {
                            postalAddress.country = await getCountry(addressObj.Country, token, tripletexConfiguration);
                        }
                        tripletexCustomer.postalAddress = postalAddress;
                    }
                }
            }

            if (tripletexCustomer.postalAddress == null || string.IsNullOrEmpty(tripletexCustomer.postalAddress.postalCode))//if there is no postaddress, then it cannot be EHF
            {
                tripletexCustomer.invoiceSendMethod = "EMAIL";
            }

            tripletexCustomerWithDigitoolAddressRef.TripletexCustomer = tripletexCustomer;

            return tripletexCustomerWithDigitoolAddressRef;
        }

        private async Task<TripletexSupplierWithDigitoolAddressRef> mapSupplierToTripletexSupplier(Customer customer, string token, TripletexSetting tripletexConfiguration)
        {
            TripletexSupplierWithDigitoolAddressRef tripletexSupplierWithDigitoolAddressRef = new TripletexSupplierWithDigitoolAddressRef();
            TripletexSupplier tripletexSupplier = new TripletexSupplier();
            if (!string.IsNullOrEmpty(customer.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(customer.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + $"/supplier/{id}";
                    var existingTripletexObj = await getExistTripletexCustomerOrSupplier<TripletexSupplier>(token, url);//get and set the object once, so to handle the supplier number reading/setting from tripletex
                    if (existingTripletexObj != null)
                    {
                        tripletexSupplier = existingTripletexObj;

                        try
                        {
                            //read all the addresses from tripletex and set them
                            if (tripletexSupplier.physicalAddress != null && tripletexSupplier.physicalAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexSupplier.physicalAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexSupplier.physicalAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }

                        try
                        {
                            //read the postal address from tripletex
                            if (tripletexSupplier.postalAddress != null && tripletexSupplier.postalAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexSupplier.postalAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexSupplier.postalAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }

                        try
                        {
                            //read the delivery address from tripletex
                            if (tripletexSupplier.deliveryAddress != null && tripletexSupplier.deliveryAddress.id != 0)
                            {
                                var addressResponse = await getEntity<TripletexCustomerAddress>(tripletexSupplier.deliveryAddress.url);
                                if (addressResponse != null && addressResponse.value != null)
                                {
                                    tripletexSupplier.deliveryAddress = addressResponse.value;
                                }
                            }
                        }
                        catch
                        {
                            
                        }
                    }
                    tripletexSupplier.id = id;
                }
            }
            tripletexSupplier.description = customer.Description;
            tripletexSupplier.email = customer.Email;
            tripletexSupplier.invoiceEmail = customer.Invoice_Email;
            tripletexSupplier.isCustomer = false;
            tripletexSupplier.isSupplier = true;
            tripletexSupplier.name = customer.Name;
            tripletexSupplier.organizationNumber = customer.OrganizationNumber;

            if (customer.IsActive != null && customer.IsActive == true)
            {
                tripletexSupplier.isInactive = false;
            }
            else
            {
                tripletexSupplier.isInactive = true;
            }
            tripletexSupplier.phoneNumber = customer.Phone;
            tripletexSupplier.phoneNumberMobile = customer.Phone;

            string physicalAddressCountryName = string.Empty;
            var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customer.Id);
            if (customerAddresses != null && customerAddresses.Any())
            {
                {
                    var addressObj = customerAddresses.FirstOrDefault(x => x.Type == Constants.CUSTOMER_VISITING_ADDRESS);
                    if (addressObj != null)
                    {
                        tripletexSupplierWithDigitoolAddressRef.PhysicalAddressDigitoolId = addressObj.Id;

                        var physicalAddress = tripletexSupplier.physicalAddress;
                        if (physicalAddress == null) physicalAddress = new TripletexCustomerAddress();
                        physicalAddress.addressLine1 = addressObj.Address1;
                        physicalAddress.addressLine2 = addressObj.Address2;
                        physicalAddress.city = addressObj.City;
                        physicalAddress.postalCode = addressObj.PostCode;
                        physicalAddressCountryName = addressObj.Country;
                        physicalAddress.country = await getCountry(addressObj.Country, token, tripletexConfiguration);
                        tripletexSupplier.physicalAddress = physicalAddress;
                    }
                }

                {
                    var addressObj = customerAddresses.FirstOrDefault(x => x.Type == Constants.CUSTOMER_POSTAL_ADDRESS);
                    if (addressObj != null)
                    {
                        tripletexSupplierWithDigitoolAddressRef.PostalAddressDigitoolId = addressObj.Id;

                        var postalAddress = tripletexSupplier.postalAddress;
                        if (postalAddress == null) postalAddress = new TripletexCustomerAddress();
                        postalAddress.addressLine1 = addressObj.Address1;
                        postalAddress.addressLine2 = addressObj.Address2;
                        postalAddress.city = addressObj.City;
                        postalAddress.postalCode = addressObj.PostCode;
                        if (physicalAddressCountryName == addressObj.Country
                                && tripletexSupplier.physicalAddress != null
                                && tripletexSupplier.physicalAddress.country != null)
                        {
                            postalAddress.country = tripletexSupplier.physicalAddress.country;
                        }
                        else
                        {
                            postalAddress.country = await getCountry(addressObj.Country, token, tripletexConfiguration);
                        }
                        tripletexSupplier.postalAddress = postalAddress;
                    }
                }
            }

            tripletexSupplierWithDigitoolAddressRef.TripletexSupplier = tripletexSupplier;

            return tripletexSupplierWithDigitoolAddressRef;
        }

        private async Task<TripletexEntity> getCountry(string countryName, string token, TripletexSetting tripletexConfiguration)
        {
            if (string.IsNullOrEmpty(countryName) || string.IsNullOrWhiteSpace(countryName))
            {
                countryName = "Norge";
            }
            string url = tripletexConfiguration.Api_Url + "/country";
            var allCountries = await getRecordsFromTripletex<TripletexCountry>(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexCountry>());
            if (allCountries != null && allCountries.Count > 0)
            {
                var countryObj = allCountries.FirstOrDefault(x => !string.IsNullOrEmpty(x.name) && x.name.ToLower() == countryName.ToLower());
                return countryObj;
            }
            return null;
        }

        public async Task DeleteCustomer(Customer contact)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(contact.Tripletex_Url))
            {
                string url = contact.Tripletex_Url;
                await MakeDELETERequest(url, await returnSessionToken());
            }
        }

        public async Task DeleteASubscription(int id)
        {
            if (id > 0)
            {
                var tripletexConfiguration = await getTripletexConfiguration();
                string url = tripletexConfiguration.Api_Url + "/event/subscription/" + id;
                await MakeDELETERequest(url, await returnSessionToken());
            }
        }

        public async Task SyncAllCustomersFromTripletex(bool sync_only_new)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/customer";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var customer = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexCustomer>());
            if (customer != null && customer.Count > 0)
            {
                _logger.LogInfo("Total customers count == " + customer.Count);
                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexId>();
                foreach (var item in customer)
                {
                    try
                    {
                        var existingObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
                        if (existingObj == null || string.IsNullOrEmpty(existingObj.Name))
                        {
                            await SyncCustomerFromTripletex(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"SyncAllCustomersFromTripletex() - CustomerName: {item.name}, Error: {ex.ToString()}");
                    }
                    //Thread.Sleep(2000);
                }
            }
        }

        public async Task SyncAllSuppliersFromTripletex(bool sync_only_new)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/supplier";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var customer = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexCustomer>());
            if (customer != null && customer.Count > 0)
            {
                _logger.LogInfo("Total suppliers count = " + customer.Count);
                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexId>();
                foreach (var item in customer)
                {
                    try
                    {
                        var existingObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
                        if (existingObj == null || string.IsNullOrEmpty(existingObj.Name))
                        {
                            await SyncCustomerFromTripletex(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"SyncAllSuppliersFromTripletex() - SupplierName: {item.name}, Error: {ex.ToString()}");
                    }
                    //Thread.Sleep(2000);
                }
            }

        }

        public async Task SyncCustomerFromTripletex(TripletexCustomer tripletexObj)
        {
            var customerObjId = await _dBProcedureRepository.UpsertCustomerForTripletex(tripletexObj.id.ToString());
            var customerObj = new Customer();
            customerObj.Id = customerObjId;

            var dbObj = await _customerRepository.GetById(customerObjId);
            if (dbObj != null && string.IsNullOrEmpty(dbObj.Name))
            {
                // New customer placeholder created by procedure
            }
            else if (dbObj != null)
            {
                customerObj = CommonHelper.Clone(dbObj);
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
            customerObj.Name = tripletexObj.name;
            
            customerObj.Custom_Number = tripletexObj.customerNumber != 0 ? tripletexObj.customerNumber : tripletexObj.supplierNumber;
            customerObj.Supplier_Number = tripletexObj.supplierNumber != 0 ? tripletexObj.supplierNumber : tripletexObj.customerNumber;

            customerObj.IsSupplier = tripletexObj.isSupplier;
            if (tripletexObj.isPrivateIndividual)
            {
                customerObj.IsPrivateCustomer = true;
            }
            else
            {
                customerObj.IsCustomer = tripletexObj.isCustomer;
            }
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
            if (customerObj.PaymentTerm == null || customerObj.PaymentTerm == 0)
            {
                customerObj.PaymentTerm = 14;//if no payment term is set on tripletex, always set it to 14 as Kent said here #21809
            }
            customerObj.PaymentMethod = getPaymentType(tripletexObj.invoiceSendMethod);

            TripletexCustomerAddress postalAddress = null;
            if (tripletexObj.postalAddress != null)
            {
                var address = await getEntity<TripletexCustomerAddress>(tripletexObj.postalAddress.url);
                if (address != null && address.value != null)
                {
                    postalAddress = address.value;
                    if (postalAddress != null && !string.IsNullOrEmpty(postalAddress.addressLine1))
                    {
                        customerObj.Address = postalAddress.addressLine1;
                        customerObj.City = postalAddress.city;
                        customerObj.PostCode = postalAddress.postalCode;
                    }
                }
            }

            customerObj = await _customerRepository.Update(customerObj);
            await CreateMainAddressAndFacilityAddress(customerObj, postalAddress);

            //sync the addresses
            if (tripletexObj.physicalAddress != null)
            {
                var address = await getEntity<TripletexCustomerAddress>(tripletexObj.physicalAddress.url);
                if (address != null && address.value != null && !string.IsNullOrEmpty(address.value.addressLine1))
                {
                    var customerAddressId = await _dBProcedureRepository.UpsertCustomerAddressForTripletex(customerObj.Id, address.value.id.ToString());
                    CustomerAddress customerAddress = await _customerAddressRepository.GetById(customerAddressId);
                    customerAddress.Customer_Id = customerObj.Id;
                    customerAddress.Address1 = address.value.addressLine1;
                    customerAddress.City = address.value.city;
                    customerAddress.PostCode = address.value.postalCode;
                    customerAddress.Type = Constants.CUSTOMER_VISITING_ADDRESS;
                    customerAddress.Address2 = address.value.addressLine2;
                    customerAddress.Tripletex_Id = address.value.id.ToString();
                    customerAddress.Tripletex_Url = address.value.url;
                    await _customerAddressRepository.Update(customerAddress);
                }
            }
            await SyncAllContactFromTripletextByCustomer(customerObj.Id, customerObj.Tripletex_Id);

        }

        public async Task CreateMainAddressAndFacilityAddress(Customer customer, TripletexCustomerAddress postalAddress)
        {
            if (postalAddress != null && !string.IsNullOrEmpty(postalAddress.addressLine1))
            {
                //need to add main address
                var customerAddressId = await _dBProcedureRepository.UpsertCustomerAddressForTripletex(customer.Id, postalAddress.id.ToString());
                CustomerAddress customerAddress = await _customerAddressRepository.GetById(customerAddressId);
                customerAddress.Address1 = postalAddress.addressLine1;
                customerAddress.Address2 = postalAddress.addressLine2;
                customerAddress.PostCode = postalAddress.postalCode;
                customerAddress.City = postalAddress.city;
                customerAddress.IsMain = true;
                customerAddress.Customer_Id = customer.Id;
                customerAddress.Type = Constants.CUSTOMER_POSTAL_ADDRESS;
                customerAddress.Tripletex_Id = postalAddress.id.ToString();
                customerAddress.Tripletex_Url = postalAddress.url;
                customerAddress = await _customerAddressRepository.Update(customerAddress);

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
        }
        #endregion Customer

        #region Project

        public async Task<TripletexProject> SyncProject(Project project)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (tripletexConfiguration.DontSyncProject == true)
            {
                // Project syncing is disabled, do nothing
                return null;
            }
            string _sessionToken = await returnSessionToken();
            var tripletexObj = await mapProjectToTripletexModel(project);
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/project";

            if (tripletexObj.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexObj);
            }
            else
            {
                url = url + $"/{tripletexObj.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexObj, true);
            }
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexProject>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }

        public async Task<TripletexProject> SyncProjectFromOrder(Order order)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (tripletexConfiguration.SyncOrderAsProject != true)
            {
                // Feature is disabled, do nothing
                return null;
            }

            //If if order number is not null or 0, if yes throw issue
            if (order.Number == null || order.Number == 0)
            {
                throw new Exception("Order number is not set, cannot sync to Tripletex!");
            }

            string _sessionToken = await returnSessionToken();
            var tripletexObj = await mapProjectToTripletexModelForOrder(order);
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/project";

            if (tripletexObj.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexObj);
            }
            else
            {
                url = url + $"/{tripletexObj.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexObj, true);
            }
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexProject>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                // Update or create the OrderIntegrationReference with the new Tripletex project id/url
                var integrationRef = await _orderIntegrationReferenceRepository.GetSingle(x => x.OrderNumber == (int)order.Number);
                if (integrationRef == null)
                {
                    integrationRef = new OrderIntegrationReference
                    {
                        OrderNumber = (int)order.Number,
                        Tripletex_Project_Id = tripleTexResponseObj.value.id.ToString(),
                        Tripletex_Project_Url = tripleTexResponseObj.value.url,
                        CreatedAt = DateTime.Now,
                        UpdatedAt = DateTime.Now
                    };
                    await _orderIntegrationReferenceRepository.Add(integrationRef);
                }
                else
                {
                    integrationRef.Tripletex_Project_Id = tripleTexResponseObj.value.id.ToString();
                    integrationRef.Tripletex_Project_Url = tripleTexResponseObj.value.url;
                    integrationRef.UpdatedAt = DateTime.Now;
                    await _orderIntegrationReferenceRepository.Update(integrationRef);
                }

                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }


        public async Task DeleteProject(Project project)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(project.Tripletex_Id))
            {
                string _sessionToken = await returnSessionToken();
                string url = tripletexConfiguration.Api_Url + $"/project/{project.Tripletex_Id}";
                await MakeDELETERequest(url, _sessionToken);
            }
        }

        public async Task DeleteProjectForOrder(Order order)
        {
            var tripletexConfiguration = await getTripletexConfiguration();

            if (tripletexConfiguration.SyncOrderAsProject != true)
            {
                // Feature is disabled, do nothing
                return;
            }

            //If if order number is not null or 0, if yes throw issue
            if (order.Number == null || order.Number == 0)
            {
                throw new Exception("Order number is not set, cannot sync to Tripletex!");
            }

            // Get the integration reference for this order
            var integrationRef = await _orderIntegrationReferenceRepository.GetSingle(x => x.OrderNumber == (int)order.Number);

            if (integrationRef != null && !string.IsNullOrEmpty(integrationRef.Tripletex_Project_Id))
            {
                string _sessionToken = await returnSessionToken();
                string url = tripletexConfiguration.Api_Url + $"/project/{integrationRef.Tripletex_Project_Id}";
                await MakeDELETERequest(url, _sessionToken);

                //delete the order integration reference as well
                await _orderIntegrationReferenceRepository.Delete(integrationRef);
            }
        }


        private async Task<TripletexProject> mapProjectToTripletexModel(Project project)
        {
            TripletexProject tripletexObj = new TripletexProject();
            if (!string.IsNullOrEmpty(project.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(project.Tripletex_Id, out id))
                {
                    tripletexObj.id = id;
                }
            }

            tripletexObj.url = project.Tripletex_Url;
            tripletexObj.name = project.Name;
            tripletexObj.number = project.Number.ToString();
            tripletexObj.description = project.Description;
            if (project.StartDate != null)
            {
                tripletexObj.startDate = project.StartDate.Value.ToString(_tripletexDateFormat);
            }
            if (project.EndDate != null)
            {
                tripletexObj.endDate = project.EndDate.Value.ToString(_tripletexDateFormat);
            }

            if (project.Customer_Id != null)
            {
                var customerObj = await _customerRepository.GetById(project.Customer_Id ?? 0);
                int customerId = 0;
                if (customerObj != null && customerObj.Tripletex_Id != null && int.TryParse(customerObj.Tripletex_Id, out customerId))
                {
                    tripletexObj.customer = new TripletexEntity() { id = customerId, url = customerObj.Tripletex_Url };
                }
            }

            if (project.ProjectLead_Id != null)
            {
                var userObj = await _usersRepository.GetById(project.ProjectLead_Id ?? 0);
                int userId = 0;
                if (userObj != null && userObj.Tripletex_Id != null && int.TryParse(userObj.Tripletex_Id, out userId))
                {
                    tripletexObj.projectManager = new TripletexEntity() { id = userId, url = userObj.Tripletex_Url };
                }
            }


            if (project.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
            {
                tripletexObj.isClosed = true;
            }

            return tripletexObj;
        }

        private async Task<TripletexProject> mapProjectToTripletexModelForOrder(Order order)
        {
            TripletexProject tripletexObj = new TripletexProject();

            // Fetch integration reference for this order
            var integrationRef = await _orderIntegrationReferenceRepository.GetSingle(x => x.OrderNumber == (int)order.Number);

            if (integrationRef != null && !string.IsNullOrEmpty(integrationRef.Tripletex_Project_Id))
            {
                if (int.TryParse(integrationRef.Tripletex_Project_Id, out int id))
                {
                    tripletexObj.id = id;
                }
                tripletexObj.url = integrationRef.Tripletex_Project_Url;
            }

            tripletexObj.name = order.Name;
            tripletexObj.number = order.Number?.ToString();
            tripletexObj.description = order.Description;
            if (order.StartDate != null)
                tripletexObj.startDate = order.StartDate.Value.ToString(_tripletexDateFormat);
            if (order.EndDate != null)
                tripletexObj.endDate = order.EndDate.Value.ToString(_tripletexDateFormat);

            if (order.CustomerId != null && order.CustomerId > 0)
            {
                var customerObj = await _customerRepository.GetById(order.CustomerId);
                if (customerObj != null && customerObj.Tripletex_Id != null && int.TryParse(customerObj.Tripletex_Id, out int customerId))
                {
                    tripletexObj.customer = new TripletexEntity() { id = customerId, url = customerObj.Tripletex_Url };
                }
            }

            if (order.ProjectLead_Id != null)
            {
                var userObj = await _usersRepository.GetById(order.ProjectLead_Id ?? 0);
                if (userObj != null && userObj.Tripletex_Id != null && int.TryParse(userObj.Tripletex_Id, out int userId))
                {
                    tripletexObj.projectManager = new TripletexEntity() { id = userId, url = userObj.Tripletex_Url };
                }
            }

            //read the orderstatus object by order.status and check by isclosed flag
            //if the order is completed, then set the tripletexObj.isClosed to true
            if(order.Status != null && order.Status != 0)
            {
                var orderStatusObj = await _orderStatusListRepository.GetById((int)order.Status);
                if (orderStatusObj != null && orderStatusObj.IsClosed != null && orderStatusObj.IsClosed == true)
                {
                    tripletexObj.isClosed = true;
                }
            }

            return tripletexObj;
        }

        public async Task<bool> SyncAllProjectsFromTripletex()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/project";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var projects = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexProjectWithContact>());

            var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexId>();
            var allContacts = await _contactRepository.GetAllWithProjection<DTO_ContactSimplifiedModelWithTripletexIdOnly>();
            var allDBProjects = await _projectsRepository.GetAll();
            var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithTripletexId>();
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);

            bool canCreateOrderAutomatically = false;
            if (systemConfig != null && systemConfig.Make_Create_Order_Option_Enabled != null && systemConfig.Make_Create_Order_Option_Enabled == true)
            {
                canCreateOrderAutomatically = (bool)systemConfig.Make_Create_Order_Option_Enabled;
            }

            foreach (var item in projects)
            {
                var existingObj = allDBProjects.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
                if (existingObj == null)
                {
                    Project project = new Project();
                    int number = 0;
                    if (int.TryParse(item.number, out number))
                    {
                        project.Number = number;
                    }
                    project.Name = item.name;
                    DateTime startDate;
                    if (!string.IsNullOrEmpty(item.startDate)
                        && DateTime.TryParseExact(item.startDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
                    {
                        project.StartDate = startDate;
                    }
                    DateTime endDate;
                    if (!string.IsNullOrEmpty(item.endDate)
                        && DateTime.TryParseExact(item.endDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
                    {
                        project.EndDate = endDate;
                    }

                    if (item.customer != null)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.customer.id.ToString());
                        if (customerObj != null)
                        {
                            project.Customer_Id = customerObj.Id;
                        }
                    }

                    project.Tripletex_Id = item.id.ToString();
                    project.Tripletex_Url = item.url;

                    project.Status = 2;

                    if (item.isClosed)
                    {
                        project.Status = 3;
                    }
                    project.Description = item.description;

                    if (item.contact != null)
                    {
                        var contactObj = allContacts.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.contact.id.ToString());
                        if (contactObj != null)
                        {
                            project.Contact_Id = contactObj.Id;
                        }
                    }

                    project.Created_On = DateTime.Now;
                    project.Updated_On = DateTime.Now;

                    project = await _projectsRepository.Add(project);

                    if (canCreateOrderAutomatically)
                    {
                        // await _orderServices.CreateOrderFromProject(project);
                    }
                }
                else
                {
                    if (item.isClosed)
                    {
                        existingObj.Status = 3;
                    }

                    if ((existingObj.ProjectLead_Id == null || existingObj.ProjectLead_Id == 0) && item.projectManager != null)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == item.projectManager.id.ToString());
                        if (userObj != null)
                        {
                            existingObj.ProjectLead_Id = userObj.Id;
                        }
                    }
                    await _projectsRepository.Update(existingObj);

                    if (canCreateOrderAutomatically)
                    {
                        //   await _orderServices.CreateOrderFromProject(existingObj);
                    }
                }
            }

            return true;
        }

        public async Task SyncProjectFromTripletex(TripletexProjectWithContact item)
        {
            var project = await _projectsRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.id.ToString());
            if (project == null)
            {
                project = new Project();
            }
            int number = 0;
            if (int.TryParse(item.number, out number))
            {
                project.Number = number;
            }
            project.Name = item.name;
            DateTime startDate;
            if (!string.IsNullOrEmpty(item.startDate)
                && DateTime.TryParseExact(item.startDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
            {
                project.StartDate = startDate;
            }
            DateTime endDate;
            if (!string.IsNullOrEmpty(item.endDate)
                && DateTime.TryParseExact(item.endDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out endDate))
            {
                project.EndDate = endDate;
            }

            if (item.customer != null)
            {
                var customerObj = await _customerRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.customer.id.ToString());
                if (customerObj != null)
                {
                    project.Customer_Id = customerObj.Id;
                }
            }

            project.Tripletex_Id = item.id.ToString();
            project.Tripletex_Url = item.url;

            project.Status = 2;
            project.Description = item.description;

            if (item.contact != null)
            {
                var contactObj = await _contactRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.contact.id.ToString());
                if (contactObj != null)
                {
                    project.Contact_Id = contactObj.Id;
                }
            }

            if (item.projectManager != null)
            {
                var userObj = await _usersRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == item.projectManager.id.ToString());
                if (userObj != null)
                {
                    project.ProjectLead_Id = userObj.Id;

                }
            }

            project.Updated_On = DateTime.Now;
            if (project.Id == 0)
            {
                project.Created_On = DateTime.Now;
                await _projectsRepository.Add(project);
            }
            else
            {
                await _projectsRepository.Update(project);
            }

        }

        #endregion

        #region CustomerContact

        private async Task<bool> SyncAllContactFromTripletextByCustomer(int customerId, string externalId)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (customerId > 0 && !string.IsNullOrEmpty(externalId))
            {
                string url = $"{tripletexConfiguration.Api_Url}/contact?customerId={externalId}&count=2000";
                var values = await GetTripletexEntities<TripletexContact>(url);
                if (values != null)
                {
                    foreach (var item in values)
                    {
                        await SyncAContact(item, customerId);
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }

        public async Task<bool> SyncContactByCustomer(TripletexContact tripletexContact)
        {
            var contactCustomer = await getEntity<TripletexCustomerAddress>(tripletexContact.customer.url);
            if (contactCustomer != null && contactCustomer.value != null)
            {
                var customer = contactCustomer.value;
                var customerObj = await _customerRepository.GetSingle(x => x.Tripletex_Id == customer.id.ToString());
                if (customerObj != null)
                {
                    await SyncAContact(tripletexContact, customerObj.Id);
                }
            }
            return true;
        }

        private async Task<TripletexContact> SyncAContact(TripletexContact tripletexContact, int customerId)
        {
            var contactObj = await _contactRepository.GetSingle(x => x.Tripletex_Id == tripletexContact.id.ToString());
            if (contactObj == null)
            {
                contactObj = new Contact();
            }
            contactObj.Customer_Id = customerId;
            contactObj.FirstName = tripletexContact.firstName;
            contactObj.LastName = tripletexContact.lastName;
            contactObj.Email = tripletexContact.email;
            contactObj.MobilePhone = tripletexContact.phoneNumberMobile;
            contactObj.Tripletex_Id = tripletexContact.id.ToString();
            contactObj.Tripletex_Url = tripletexContact.url;
            contactObj.IsActive = true;
            if (string.IsNullOrEmpty(tripletexContact.phoneNumberMobile))
            {
                contactObj.MobilePhone = tripletexContact.phoneNumberMobile;
            }

            if (contactObj.Id == 0)
            {
                contactObj = await _contactRepository.Add(contactObj);
            }
            else
            {
                contactObj = await _contactRepository.Update(contactObj);
            }
            return tripletexContact;
        }

        public async Task<TripletexContact> SyncContact(Contact contact)
        {
            string _sessionToken = await returnSessionToken();
            var tripletexContact = await mapContactToTripletexContact(contact);
            string response = string.Empty;
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/contact";

            if (tripletexContact.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexContact);
            }
            else
            {
                url = url + $"/{tripletexContact.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexContact, true);
            }
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexContact>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }

        private async Task<TripletexContact> mapContactToTripletexContact(Contact contact)
        {
            TripletexContact tripletexContact = new TripletexContact();

            if (!string.IsNullOrEmpty(contact.Tripletex_Id))
            {
                int contactId = 0;
                if (int.TryParse(contact.Tripletex_Id, out contactId))
                {
                    tripletexContact.id = contactId;
                }
            }

            var customerObj = await _customerRepository.GetById(contact.Customer_Id);
            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Tripletex_Id) && !string.IsNullOrEmpty(customerObj.Tripletex_Url))
            {
                int customerId = 0;
                if (int.TryParse(customerObj.Tripletex_Id, out customerId))
                {
                    tripletexContact.customer = new TripletexEntity { id = customerId, url = customerObj.Tripletex_Url };
                }
            }
            tripletexContact.url = contact.Tripletex_Url;
            tripletexContact.email = contact.Email;
            tripletexContact.firstName = contact.FirstName;
            tripletexContact.lastName = contact.LastName;
            tripletexContact.phoneNumberMobile = contact.MobilePhone;
            return tripletexContact;
        }


        public async Task DeleteContact(Contact contact)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(contact.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(contact.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/contact/" + id;
                    await MakeDELETERequest(url, await returnSessionToken());
                }
            }
        }

        #endregion CustomerContact

        #region HourEntry
        public async Task<TripletexWorktype> SyncWorktypeToTripletexActivity(WorkType workType)
        {
            if (workType != null && workType.IsBillable == true)
            {
                var tripletexConfiguration = await getTripletexConfiguration();
                string _sessionToken = await returnSessionToken();

                TripletexWorktype tripletexWorktype = new TripletexWorktype();
                tripletexWorktype.name = workType.Name;

                int activityTripletexId = CommonHelper.ParseStringToInt(workType.Tripletex_Id);
                tripletexWorktype.id = activityTripletexId;

                tripletexWorktype.number = workType.Number;
                tripletexWorktype.isChargeable = true;
                tripletexWorktype.isProjectActivity = true;
                tripletexWorktype.activityType = "PROJECT_GENERAL_ACTIVITY";

                string response = string.Empty;

                string url = tripletexConfiguration.Api_Url + "/activity";

                if (tripletexWorktype.id == 0)
                {
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexWorktype);
                }
                else
                {
                    url = url + $"/{tripletexWorktype.id}";
                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexWorktype, true);
                }
                var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexWorktype>>(response);
                if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                {
                    return tripleTexResponseObj.value;
                }
                else
                {
                    throw new Exception("Something went wrong during tripletex syncing on timeentry!");
                }
            }
            return null;
        }

        public async Task SyncAllProjectWorkTypesFromTripletex()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/activity?isProjectActivity=true";
            var values = await GetTripletexEntities<TripletexWorktype>(url);
            if (values != null)
            {
                foreach (var item in values)
                {
                    await syncAllProjectActivitiesFromTripletex(item);
                }
            }
        }

        public async Task DeleteTimeEntryOnNotApproved(Hour hour)
        {
            if (!string.IsNullOrEmpty(hour.Tripletex_Id))
            {
                var tripletexConfiguration = await getTripletexConfiguration();
                int id = 0;
                if (int.TryParse(hour.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/timesheet/entry/" + id;
                    await MakeDELETERequest(url, await returnSessionToken());
                }
            }
            else
            {
                throw new Exception("No timeentry found!");
            }
        }

        public async Task<TripletexTimeEntry> SyncTimeEntry(Hour hour)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string _sessionToken = await returnSessionToken();
            var tripletexTimeEntry = await mapHourToTripletexTimeEntry(hour);
            string response = string.Empty;

            string url = tripletexConfiguration.Api_Url + "/timesheet/entry";

            response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexTimeEntry);

            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexTimeEntry>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                return tripleTexResponseObj.value;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing on timeentry!");
            }
        }

        private async Task<TripletexTimeEntry> mapHourToTripletexTimeEntry(Hour hour)
        {
            TripletexTimeEntry tripletexTimeEntry = new TripletexTimeEntry();
            if (hour.Work_Id != null && string.IsNullOrEmpty(hour.Tripletex_Id)) // so no existing hours will get synced!
            {
                if (!string.IsNullOrEmpty(hour.Tripletex_Id))
                {
                    int tripletexId = CommonHelper.ParseStringToInt(hour.Tripletex_Id);
                    if (tripletexId > 0)
                    {
                        tripletexTimeEntry.id = tripletexId;
                    }
                }
                tripletexTimeEntry.date = hour.Start_Date.Value.ToString(_tripletexDateFormat);
                tripletexTimeEntry.hours = hour.Amount;

                // setting up project!
                var orderObj = await _orderRepository.GetById(hour.Order_Id ?? 0);
                if (orderObj != null && orderObj.Project_Id != null)
                {
                    var projectObj = await _projectsRepository.GetById(orderObj.Project_Id ?? 0);
                    if (projectObj != null)
                    {
                        int projectTripletexId = CommonHelper.ParseStringToInt(projectObj.Tripletex_Id);
                        tripletexTimeEntry.project = new TripletexEntity() { id = projectTripletexId, url = projectObj.Tripletex_Url };
                    }
                }
                // setting up activity!
                var worktypeObj = await _worktypeRepository.GetById(hour.Work_Id ?? 0);
                if (worktypeObj != null)
                {
                    // if the worktype not synced, then sync it to tripletex
                    if (string.IsNullOrEmpty(worktypeObj.Tripletex_Id))
                    {
                        var workType = await SyncWorktypeToTripletexActivity(worktypeObj);
                        if (workType != null)
                        {
                            worktypeObj.Tripletex_Id = workType.id.ToString();
                            worktypeObj.Tripletex_Url = workType.url;
                            worktypeObj = await _worktypeRepository.Update(worktypeObj);
                        }
                    }

                    int activityTripletexId = CommonHelper.ParseStringToInt(worktypeObj.Tripletex_Id);
                    tripletexTimeEntry.activity = new TripletexEntity() { id = activityTripletexId, url = worktypeObj.Tripletex_Url };
                }

                // setting up employee!
                var userObj = await _usersRepository.GetById(hour.User_Id ?? 0);
                if (userObj != null)
                {
                    int employeeTripletexId = CommonHelper.ParseStringToInt(userObj.Tripletex_Id);
                    tripletexTimeEntry.employee = new TripletexEntity() { id = employeeTripletexId, url = userObj.Tripletex_Url };
                }

                if (tripletexTimeEntry.activity.id > 0 && tripletexTimeEntry.employee.id > 0)
                {
                    return tripletexTimeEntry;
                }
                else
                {
                    throw new Exception("Tripletex reference is missing either on worktype/employee!");
                }
            }

            return null;
        }
        #endregion

        #region Product

        public async Task SyncAllProductsFromTripletex(bool sync_only_new)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/product";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexId>();
            var products = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexSupplierProductWithAccount>());
            if (products != null && products.Count > 0)
            {
                foreach (var item in products)
                {
                    await SyncProductFromTripletex(item, allCustomers);
                }
            }
        }

        public async Task SyncAllUnitFromTripletex()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/product/unit";
            var values = await GetTripletexEntities<TripletexProductUnit>(url);
            if (values != null)
            {
                foreach (var item in values)
                {
                    await SyncUnitsFromTripletex(item);
                }
            }
        }

        public async Task<TripletexProductSyncResult> SyncProduct(Product product)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string _sessionToken = await returnSessionToken();

            var section = _configuration.GetSection("TripletexVatIdAndPercentageMapping");
            var vatIdAndPercentageMappings = section.Get<List<VatIdAndPercentageMapping>>();

            var tripletexProduct = await mapProductToTripletexProduct(product, vatIdAndPercentageMappings, tripletexConfiguration);
            string response = string.Empty;
            string url = tripletexConfiguration.Api_Url + "/product";

            if (tripletexProduct.id == 0)
            {
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexProduct);
            }
            else
            {
                url = url + $"/{tripletexProduct.id}";
                response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexProduct, true);
            }
            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexProduct>>(response);
            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
            {
                if (product.Id > 0)
                {
                    //update the product object with references, otherwise duplicates will get created
                    product.Tripletex_Id = tripleTexResponseObj.value.id.ToString();
                    product.Tripletex_Url = tripleTexResponseObj.value.url;
                    product.Tripletex_ElNumber = tripleTexResponseObj.value.elNumber;
                    await _productsRepository.Update(product);
                }

                TripletexProductSyncResult result = new TripletexProductSyncResult();
                result.Product = new TripletexProductWithElNumberOnly() { id = tripleTexResponseObj.value.id, url = tripleTexResponseObj.value.url, elNumber = tripleTexResponseObj.value.elNumber };

                var allProductSuppliers = await _productSupplierRepository.GetMultiple(x => x.ProductId == product.Id && x.SupplierId != 0);
                if (product.StockItem != null && (bool)product.StockItem && allProductSuppliers != null && allProductSuppliers.Count() > 0)
                {
                    var supplierProducts = await getTripletexSupplierProductsByProduct(tripletexProduct.id, tripletexConfiguration);
                    foreach (var digitoolProductSupplier in allProductSuppliers)
                    {
                        try
                        {
                            TripletexSupplierProduct tripletexSupplierProduct = new TripletexSupplierProduct();
                            TripletexEntity tripletexSupplier = null;
                            var digitoolSupplierObj = await _customerRepository.GetById(digitoolProductSupplier.SupplierId);
                            if (digitoolSupplierObj != null)
                            {
                                tripletexSupplier = await makeSureTripletexCustomer(digitoolSupplierObj, _sessionToken, tripletexConfiguration);
                                if (tripletexSupplier != null)
                                {
                                    if (supplierProducts != null && supplierProducts.Any())
                                    {
                                        tripletexSupplierProduct = supplierProducts.FirstOrDefault(x => x.supplier != null && x.supplier.id == tripletexSupplier.id);
                                    }
                                }
                            }
                            if (tripletexSupplier != null)
                            {
                                tripletexSupplierProduct = await mapProductToTripletexSupplierProduct(product, digitoolProductSupplier, tripletexSupplierProduct, tripletexSupplier, tripletexConfiguration);
                                url = tripletexConfiguration.Api_Url + "/product/supplierProduct";
                                if (tripletexSupplierProduct.id == 0)
                                {
                                    //while creating new product, set resaleproduct to set supplier
                                    var supplierProductWithResale = _mapper.Map<TripletexSupplierProductWithReSaleProduct>(tripletexSupplierProduct);

                                    supplierProductWithResale.resaleProduct = new TripletexEntity() { id = tripleTexResponseObj.value.id, url = tripleTexResponseObj.value.url };

                                    response = await MakePOSTORPUTRequest(url, _sessionToken, supplierProductWithResale);
                                }
                                else
                                {
                                    url = tripletexConfiguration.Api_Url + $"/product/supplierProduct/{tripletexSupplierProduct.id}";
                                    response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexSupplierProduct, true);
                                }
                                var supplierResponse = JsonConvert.DeserializeObject<TripletexResponse<TripletexSupplierProduct>>(response);
                                if (supplierResponse != null && supplierResponse.value != null)
                                {
                                    result.Supplier = new TripletexEntity() { id = supplierResponse.value.id, url = supplierResponse.value.url };
                                }
                            }
                        }
                        catch (WebException ex)
                        {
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
                                            errorMsg = errorMsg + $" {msg.message}";
                                        }
                                    }
                                }
                                if (!string.IsNullOrEmpty(errorMsg) && !string.IsNullOrWhiteSpace(errorMsg))
                                {
                                    throw new Exception(errorMsg);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            throw new Exception($"Error: {ex.Message}");
                        }
                    }
                }
                return result;
            }
            else
            {
                throw new Exception("Something went wrong during tripletex syncing!");
            }
        }

        public async Task BulkSyncProductsToTripletex()
        {
            var products = await _productsRepository.GetMultiple(x => string.IsNullOrEmpty(x.Tripletex_Id));//get those not synced
            foreach (var product in products)
            {
                try
                {
                    var tripletexResult = await SyncProduct(product);
                    if (tripletexResult != null)
                    {
                        if (tripletexResult.Product != null)
                        {
                            product.Tripletex_Id = tripletexResult.Product.id.ToString();
                            product.Tripletex_Url = tripletexResult.Product.url;
                            product.Tripletex_ElNumber = tripletexResult.Product.elNumber;
                        }
                        if (tripletexResult.Supplier != null)
                        {
                            product.Tripletex_Supplier_Id = tripletexResult.Supplier.id.ToString();
                            product.Tripletex_Supplier_Url = tripletexResult.Supplier.url;
                        }
                        await _productsRepository.Update(product);
                    }
                    _logger.LogInfo($"Synced product : {product.Number}-{product.Name}");
                    Thread.Sleep(TimeSpan.FromSeconds(3).Milliseconds);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"Product Bulk Sync : {product.Number}-{product.Name}, ERROR: {ex.ToString()}");
                }
            }
        }

        public async Task BulkSyncCustomersAndContactsToTripletex()
        {
            var customers = await _customerRepository.GetMultiple(x => string.IsNullOrEmpty(x.Tripletex_Id));
            var contacts = await _contactRepository.GetMultiple(x => string.IsNullOrEmpty(x.Tripletex_Id));
            var customerAddresses = await _customerAddressRepository.GetMultiple(x => string.IsNullOrEmpty(x.Tripletex_Id));

            int count = 0;
            foreach (var customer in customers)
            {
                try
                {
                    var newContactObj = await SyncCustomer(customer);
                    if (newContactObj != null)
                    {
                        count++;
                        customer.Tripletex_Id = newContactObj.id.ToString();
                        customer.Tripletex_Url = newContactObj.url;
                        await _customerRepository.Update(customer);

                        var customerAddress = customerAddresses.FirstOrDefault(x => x.Customer_Id == customer.Id);
                        if (customerAddress != null)
                        {
                            customerAddress.Tripletex_Id = newContactObj.physicalAddress.id.ToString();
                            customerAddress.Tripletex_Url = newContactObj.physicalAddress.url;
                            await _customerAddressRepository.Update(customerAddress);
                        }
                        _logger.LogInfo($"{count}) added customer: {customer.Name}");
                        Thread.Sleep(TimeSpan.FromSeconds(2).Milliseconds);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"customer bulk sync - {customer.Name} - {ex.ToString()}");
                }
            }

            count = 0;
            foreach (var contact in contacts)
            {
                try
                {
                    var newContactObj = await SyncContact(contact);
                    if (newContactObj != null)
                    {
                        contact.Tripletex_Id = newContactObj.id.ToString();
                        contact.Tripletex_Url = newContactObj.url;
                        await _contactRepository.Update(contact);
                        _logger.LogInfo($"{count}) added contact: {contact.FirstName}");
                        Thread.Sleep(TimeSpan.FromSeconds(2).Milliseconds);
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError($"contact bulk sync - {contact.FirstName} - {ex.ToString()}");
                }
            }
        }

        public async Task DeleteProduct(Product product)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(product.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(product.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/product/" + id;
                    await MakeDELETERequest(url, await returnSessionToken());
                }
            }
        }

        private async Task<TripletexProduct> mapProductToTripletexProduct(Product product, List<VatIdAndPercentageMapping> tripletexVatIdAndPercentageMappings, TripletexSetting tripletexSetting)
        {
            TripletexProduct tripletexProduct = new TripletexProduct();
            tripletexProduct.id = CommonHelper.ParseStringToInt(product.Tripletex_Id);
            tripletexProduct.costExcludingVatCurrency = product.CostPrice ?? 0;
            tripletexProduct.description = product.Description;
            tripletexProduct.name = product.Name;
            tripletexProduct.number = product.Number;
            tripletexProduct.priceExcludingVatCurrency = product.SalesPrice ?? 0;

            //as #24919 if this flag is set, dont set the barcode on product
            if (tripletexSetting.DontSetEanOnProduct != null && (bool)tripletexSetting.DontSetEanOnProduct)
            {
                tripletexProduct.ean = null;
            }
            else
            {
                tripletexProduct.ean = product.Barcode;
            }

            // Only set isStockItem if safe to do so (avoids Tripletex error for products without this field)
            await SetIsStockItemSafely(tripletexProduct, product, tripletexSetting);

            if (product.UnitId != null && product.UnitId != 0)
            {
                var tripletexUnit = await getTripletexUnit((int)product.UnitId);
                if (tripletexUnit != null)
                {
                    tripletexProduct.productUnit = tripletexUnit;
                }
            }

            if (product.VATId != null)
            {
                var vatType = tripletexVatIdAndPercentageMappings.FirstOrDefault(x => x.Percentage == (float)product.VATId);
                if (vatType != null)
                {
                    tripletexProduct.vatType = new TripletexEntity() { id = vatType.Id };//3 -> 25 %
                }
            }


            //if (product.SalesAccountId != null && product.SalesAccountId != 0)
            //{
            //    var saleAccountObj = await _saleAccountsRepository.GetById((int)product.SalesAccountId);
            //    if (saleAccountObj != null)
            //    {
            //        var vatTypesCount = await _tripletexVatTypeRepository.GetTotalCount();
            //        if (vatTypesCount == 0)
            //        {
            //            //sync the ledger vat types once
            //            await SyncAllLedgerVatTypes();
            //        }

            //        var ledgerAccount = await _tripletexLedgerAccountsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Number) && x.Number == saleAccountObj.AccountNumber.ToString());
            //        if (ledgerAccount != null)
            //        {
            //            tripletexProduct.account = new Models.TripletexEntity() { id = ledgerAccount.TripletexId, url = ledgerAccount.TripletexUrl };

            //            List<int> vatIds = new List<int>();
            //            if (saleAccountObj.VatId != null)
            //            {
            //                vatIds.Add((int)saleAccountObj.VatId);
            //            }
            //            if (!string.IsNullOrEmpty(saleAccountObj.RelatedVatCodes))
            //            {
            //                var relatedVatCodes = JsonConvert.DeserializeObject<List<int>>(saleAccountObj.RelatedVatCodes);
            //                if (relatedVatCodes != null && relatedVatCodes.Count > 0)
            //                {
            //                    vatIds.AddRange(relatedVatCodes);
            //                }
            //            }
            //            if (vatIds.Any())
            //            {
            //                var taxObj = await _productTaxRepository.GetSingle(x => x.Percentage == product.VATId && vatIds.Contains(x.Id));
            //                if (taxObj != null && taxObj.VatCode != null && taxObj.VatCode > 0)
            //                {
            //                    //var tripletexLedgerAccountObj = await GetLedgerAccountById(ledgerAccount.TripletexId);
            //                    //if (tripletexLedgerAccountObj != null && tripletexLedgerAccountObj.VatType != null)
            //                    var ledgerVatType = await _tripletexVatTypeRepository.GetSingle(x => !string.IsNullOrEmpty(x.Number) && x.Number == taxObj.VatCode.ToString());
            //                    if (ledgerVatType != null)
            //                    {
            //                        tripletexProduct.vatType = new TripletexEntity() { id = ledgerVatType.TripletexId, url = ledgerVatType.TripletexUrl };
            //                    }
            //                }
            //            }

            //        }
            //    }
            //}

            if (product.IsActive == null || !(bool)product.IsActive)
            {
                tripletexProduct.isInactive = true;
            }

            return tripletexProduct;
        }

        /// <summary>
        /// Safely sets isStockItem field only when supported by Tripletex product.
        /// Some products don't have this field, and setting it causes API errors.
        /// </summary>
        private async Task SetIsStockItemSafely(TripletexProduct tripletexProduct, Product product, TripletexSetting tripletexSetting)
        {
            // For new products (creating), always set isStockItem
            if (tripletexProduct.id == 0)
            {
                tripletexProduct.isStockItem = product.StockItem ?? false;
                return;
            }

            // For updates, check if existing product has isStockItem field
            try
            {
                string url = tripletexSetting.Api_Url + $"/product/{tripletexProduct.id}";
                var existingProduct = await getEntity<TripletexProduct>(url);
                
                if (existingProduct != null && existingProduct.value != null)
                {
                    // Only set isStockItem if the existing product has this field (not null)
                    if (existingProduct.value.isStockItem.HasValue)
                    {
                        tripletexProduct.isStockItem = product.StockItem ?? false;
                    }
                    else
                    {
                        // Leave as null - don't include in update to avoid API error
                        tripletexProduct.isStockItem = null;
                        _logger.LogInfo($"Product {tripletexProduct.id} does not support isStockItem field - skipping");
                    }
                }
                else
                {
                    tripletexProduct.isStockItem = product.StockItem ?? false;
                }
            }
            catch (Exception ex)
            {
                tripletexProduct.isStockItem = product.StockItem ?? false;
                _logger.LogError($"Failed to check isStockItem support for product {tripletexProduct.id}: {ex.Message}");
            }
        }

        private async Task<TripletexEntity> getTripletexUnit(int digitoolUnitId)
        {
            string unit = string.Empty;
            var unitObj = await _productUnitsRepository.GetById(digitoolUnitId);
            if (unitObj != null)
            {
                unit = unitObj.Name;

                if (!string.IsNullOrEmpty(unitObj.Tripletex_Id))
                {
                    int unitTripletexId = CommonHelper.ParseStringToInt(unitObj.Tripletex_Id);
                    return new TripletexEntity() { id = unitTripletexId, url = unitObj.Tripletex_Url };
                }
                else
                {
                    if (!string.IsNullOrEmpty(unit))
                    {
                        var units = await GetTripletexProductUnits<TripletexEntity>(unit);
                        if (units != null && units.Count > 0)
                        {
                            return units[0];
                        }
                    }
                }
            }
            return null;
        }

        private async Task<TripletexSupplierProduct> mapProductToTripletexSupplierProduct(Product product, ProductSupplier productSupplier, TripletexSupplierProduct tripletexSupplierProduct, TripletexEntity tripletexSupplier, TripletexSetting tripletexConfiguration)
        {
            if (tripletexSupplierProduct == null)
            {
                tripletexSupplierProduct = new TripletexSupplierProduct();
            }

            //mapping from product
            tripletexSupplierProduct.description = product.Description;

            //as #24919 if this flag is set, dont set the barcode on product
            if (tripletexConfiguration.DontSetEanOnProduct != null && (bool)tripletexConfiguration.DontSetEanOnProduct)
            {
                tripletexSupplierProduct.ean = null;
            }
            else
            {
                tripletexSupplierProduct.ean = product.Barcode;
            }

            tripletexSupplierProduct.costExcludingVatCurrency = productSupplier.RealCost ?? 0;
            tripletexSupplierProduct.name = productSupplier.ArticleName;
            tripletexSupplierProduct.number = productSupplier.ArticleNumber;

            if (productSupplier.UnitId != null && productSupplier.UnitId != 0)
            {
                var tripletexUnit = await getTripletexUnit((int)productSupplier.UnitId);
                if (tripletexUnit != null)
                {
                    tripletexSupplierProduct.productUnit = tripletexUnit;
                }
            }
            tripletexSupplierProduct.supplier = tripletexSupplier;

            tripletexSupplierProduct.isInactive = false;

            if (productSupplier.CurrencyId != null && productSupplier.CurrencyId > 0)
            {
                var currencyObj = await _currencyListRepository.GetById((int)productSupplier.CurrencyId);
                var tripletexCurrency = await getTripletexCurrency(currencyObj, tripletexConfiguration);
                if (tripletexCurrency != null)
                {
                    tripletexSupplierProduct.currency = tripletexCurrency;
                }
            }

            if (productSupplier.IsMain)
            {
                tripletexSupplierProduct.isMainSupplierProduct = true;
            }
            else
            {
                tripletexSupplierProduct.isMainSupplierProduct = false;
            }

            return tripletexSupplierProduct;
        }

        private async Task<TripletexEntity> getTripletexCurrency(CurrencyList currencyList, TripletexSetting tripletexConfiguration)
        {
            string url = tripletexConfiguration.Api_Url + $"/currency?code={currencyList.Name}";
            var currencyObj = await GetTripletexEntities<TripletexCurrency>(url);
            if (currencyObj != null && currencyObj.Count > 0)
            {
                var currentCurrency = currencyObj.FirstOrDefault(x => x.code.ToLower() == currencyList.Name.ToLower());
                if (currentCurrency != null)
                {
                    return new TripletexEntity() { id = currentCurrency.id, url = currentCurrency.url };
                }
            }
            return null;
        }

        private async Task<CurrencyList> getCurrencyFromTripletex(string tripletexCurrencyUrl)
        {
            var tripletexObj = await getEntity<TripletexCurrency>(tripletexCurrencyUrl);
            if (tripletexObj != null && tripletexObj.value != null && !string.IsNullOrEmpty(tripletexObj.value.code))
            {
                var currencyObj = await _currencyListRepository.GetSingle(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim().ToLower() == tripletexObj.value.code.Trim().ToLower());
                if (currencyObj != null)
                {
                    return currencyObj;
                }
            }
            return null;
        }

        private async Task<ProductUnit> getUnitFromTripletexUnit(string tripletexProductUnitUrl)
        {
            var unitObj = await getEntity<TripletexProductUnit>(tripletexProductUnitUrl);
            if (unitObj != null && unitObj.value != null && !string.IsNullOrEmpty(unitObj.value.commonCode))
            {
                var getUnitObj = await _productUnitsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Name) && x.Name.Trim().ToLower() == unitObj.value.commonCode.Trim().ToLower());
                if (getUnitObj != null)
                {
                    return getUnitObj;
                }
                else
                {
                    getUnitObj = new ProductUnit();
                    getUnitObj.Name = unitObj.value.commonCode;
                    getUnitObj.IsActive = true;
                    getUnitObj.Tripletex_Id = unitObj.value.id.ToString();
                    getUnitObj = await _productUnitsRepository.Add(getUnitObj);
                    return getUnitObj;
                }
            }
            return null;
        }

        private async Task<SalesAccount> getSaleAccountFromTripletexAccount(string tripletexSaleAccountUrl)
        {
            var accountObj = await getEntity<BLL.Models.TripletexLedgerAccount>(tripletexSaleAccountUrl);
            if (accountObj != null && accountObj.value != null && !string.IsNullOrEmpty(accountObj.value.number))
            {
                var accountNumber = CommonHelper.ParseStringToInt(accountObj.value.number);
                if (accountNumber != 0)
                {
                    var saleAccountObj = await _saleAccountsRepository.GetSingle(x => x.AccountNumber != 0 && x.AccountNumber == accountNumber);
                    if (saleAccountObj != null)
                    {
                        return saleAccountObj;
                    }
                    else
                    {
                        saleAccountObj = new SalesAccount();
                        saleAccountObj.AccountNumber = accountNumber;
                        saleAccountObj.Name = accountObj.value.name;
                        saleAccountObj.IsActive = true;
                        saleAccountObj = await _saleAccountsRepository.Add(saleAccountObj);
                        return saleAccountObj;
                    }
                }
            }
            return null;
        }

        public async Task SyncAllLedgerAccounts()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/ledger/account";
            var values = await GetTripletexEntities<BLL.Models.TripletexLedgerAccount>(url);
            if (values != null && values.Count > 0)
            {
                foreach (var item in values)
                {
                    DAL.Models.TripletexLedgerAccount tripletexLedgerAccount = new DAL.Models.TripletexLedgerAccount();
                    tripletexLedgerAccount.Name = item.name;
                    tripletexLedgerAccount.Number = item.number;
                    tripletexLedgerAccount.TripletexId = item.id;
                    tripletexLedgerAccount.TripletexUrl = item.url;
                    await _tripletexLedgerAccountsRepository.Add(tripletexLedgerAccount);
                }
            }
        }

        public async Task SyncAllLedgerVatTypes()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/ledger/vatType"; // /ledger/vattype
            var values = await GetTripletexEntities<BLL.Models.TripletexVatType>(url);
            if (values != null && values.Count > 0)
            {
                foreach (var item in values)
                {
                    DAL.Models.TripletexVatType tripletexLedgerVatType = new DAL.Models.TripletexVatType();
                    tripletexLedgerVatType.Name = item.name;
                    tripletexLedgerVatType.Number = item.number;
                    tripletexLedgerVatType.Percentage = item.percentage;
                    tripletexLedgerVatType.TripletexId = item.id;
                    tripletexLedgerVatType.TripletexUrl = item.url;
                    await _tripletexVatTypeRepository.Add(tripletexLedgerVatType);
                }
            }
        }

        /// <summary>
        /// Determines if a type string represents a percentage type.
        /// Defaults to percentage if null/empty.
        /// </summary>
        private bool IsPercentageType(string type)
        {
            if (string.IsNullOrEmpty(type)) return true; // Default to percentage

            string normalized = type.Trim().ToLower();
            return normalized == "%";
        }

        /// <summary>
        /// Calculates Discounted and SupplierPrice from RealCost using reverse formulas.
        /// Handles all scenarios based on TypeOfShipment and TypeOfOther (flat vs percentage).
        /// </summary>
        private (decimal discounted, decimal supplierPrice) calculatePricesFromRealCost(
            decimal realCost,
            decimal shipmentAddon,
            string typeOfShipment,
            decimal other,
            string typeOfOther,
            decimal supplierDiscount)
        {
            decimal discounted;

            // Normalize types - default to percentage if null/empty
            bool isShipmentPercentage = IsPercentageType(typeOfShipment);
            bool isOtherPercentage = IsPercentageType(typeOfOther);

            // Check if both costs are effectively zero
            bool hasShipment = shipmentAddon > 0;
            bool hasOther = other > 0;

            if (!hasShipment && !hasOther)
            {
                // Scenario 1: No additional costs
                discounted = realCost;
            }
            else if (!isShipmentPercentage && !isOtherPercentage)
            {
                // Scenario 2: Both flat (Discounted = RealCost - Shipment - Other)
                discounted = realCost - shipmentAddon - other;
            }
            else if (!isShipmentPercentage && isOtherPercentage)
            {
                // Scenario 3: Shipment flat, Other percentage
                // Discounted = (RealCost - Shipment) * 100 / (Other + 100)
                discounted = (realCost - shipmentAddon) * 100 / (other + 100);
            }
            else if (isShipmentPercentage && !isOtherPercentage)
            {
                // Scenario 4: Shipment percentage, Other flat
                // Forward: RealCost = (Discounted + Other) * (Shipment + 100) / 100
                // Reverse: Discounted = RealCost * 100 / (Shipment + 100) - Other
                discounted = realCost * 100 / (shipmentAddon + 100) - other;
            }
            else
            {
                // Scenario 5: Both percentage
                // Discounted = RealCost * 10000 / ((Other + 100) * (Shipment + 100))
                discounted = realCost * 10000 / ((other + 100) * (shipmentAddon + 100));
            }

            // Round discounted to 2 decimal places
            discounted = Math.Round(discounted, 2, MidpointRounding.AwayFromZero);

            // Calculate supplier price from discounted
            // SupplierPrice = Discounted / (1 - SupplierDiscount / 100)
            decimal supplierPrice;
            if (supplierDiscount >= 100)
            {
                // Prevent division by zero - if discount is 100%, supplier price would be infinite
                supplierPrice = discounted;
                _logger.LogWarn($"SupplierDiscount is {supplierDiscount}% which would cause division by zero. Setting SupplierPrice = Discounted = {discounted}");
            }
            else
            {
                supplierPrice = discounted / (1 - supplierDiscount / 100);
                supplierPrice = Math.Round(supplierPrice, 2, MidpointRounding.AwayFromZero);
            }

            // Log warning if calculated values are negative or suspicious
            if (discounted < 0)
            {
                _logger.LogWarn($"Calculated Discounted price is negative: {discounted}. RealCost: {realCost}, Shipment: {shipmentAddon} ({typeOfShipment}), Other: {other} ({typeOfOther})");
            }
            if (supplierPrice < 0)
            {
                _logger.LogWarn($"Calculated SupplierPrice is negative: {supplierPrice}. Discounted: {discounted}, SupplierDiscount: {supplierDiscount}%");
            }

            return (discounted, supplierPrice);
        }

        public async Task SyncProductFromTripletex(TripletexSupplierProductWithAccount tripletexObj, IEnumerable<DTO_CustomerSimplifiedModelWithTripletexId> allCustomers)
        {
            var tripletexConfig = await getTripletexConfiguration();
            if (tripletexObj.resaleProduct != null && tripletexObj.resaleProduct.id > 0)
            {
                //29.08.2024
                //if the product has 'resaleProduct' object set, it must be the supplierProduct, update only product suppliers in that scenario

                var digitoolProduct = await _productsRepository.GetSingle(x => !string.IsNullOrEmpty(x.Tripletex_Id) && x.Tripletex_Id == tripletexObj.resaleProduct.id.ToString());
                if (digitoolProduct != null)
                {
                    //update product suppliers
                    await syncAllProductSuppliersFromTripletex(digitoolProduct.Id, tripletexObj.resaleProduct.id, tripletexConfig, allCustomers);

                    digitoolProduct.IsActive = true;
                    if (tripletexObj.isInactive)
                    {
                        digitoolProduct.IsActive = false;
                    }
                    await _productsRepository.Update(digitoolProduct);
                }

                return;
            }
            var getDefaultProductGroup = await _productGroupsRepository.GetSingle(x => x.IsDefault ?? false);
            string productNumber = string.Empty;
            string productName = string.Empty;
            string tripletexId = tripletexObj.id.ToString();
            string tripletexUrl = tripletexObj.url;

            if (tripletexObj.resaleProduct != null && tripletexObj.resaleProduct.id != 0)
            {
                //NEED TO DO THIS to avoid duplication, because we need to save the resaleProduct product all the time, not the supplierProduct
                tripletexId = tripletexObj.resaleProduct.id.ToString();
                tripletexUrl = tripletexObj.resaleProduct.url;
            }

            var productObjId = await _dBProcedureRepository.UpsertProductForTripletex(tripletexId);
            Product productObj = await _productsRepository.GetById(productObjId);
            if (string.IsNullOrEmpty(productObj.Name))
            {
                //this must be a new product
                productObj.IsActive = true;
                productObj.Number = tripletexObj.number;
                productObj.Name = tripletexObj.name;
                productObj.Type = "product";
                productObj.PriceValidFrom = DateTime.Now.AddDays(-1).Date;
            }
            else
            {
                productNumber = productObj.Number;
                productName = productObj.Name;
            }
            productObj.Tripletex_Id = tripletexId;
            productObj.Tripletex_Url = tripletexUrl;

            productObj.IsActive = true;
            if (tripletexObj.isInactive)
            {
                productObj.IsActive = false;
            }

            if (tripletexObj.resaleProduct == null)//if only the product passed in webhook is not a supplier product, then fill in these fields, because we found that the value from supplier product are wrong especially for prices.
            {

                productObj.Number = tripletexObj.number;
                productObj.Name = tripletexObj.name;

                productObj.Barcode = tripletexObj.ean;
                productObj.StockItem = tripletexObj.isStockItem;

                productObj.CostPrice = tripletexObj.costExcludingVatCurrency;
                //productObj.GrosMargin = tripletexObj.profitInPercent;
                productObj.SalesPrice = tripletexObj.priceExcludingVatCurrency;

                // set default values
                productObj.Tax = 25;


                if (tripletexObj.vatType != null)
                {
                    var vatTypesCount = await _tripletexVatTypeRepository.GetTotalCount();
                    if (vatTypesCount == 0)
                    {
                        //sync the ledger vat types once
                        await SyncAllLedgerVatTypes();
                    }

                    var vattype = await _tripletexVatTypeRepository.GetSingle(x => x.TripletexId == tripletexObj.vatType.id);
                    if (vattype != null)
                    {
                        productObj.VATId = (int)vattype.Percentage;
                    }
                    else
                    {
                        productObj.VATId = 25;
                    }

                    //if (tripletexObj.vatType.id == 3)
                    //{
                    //    productObj.VATId = 25;
                    //}
                    //else if (tripletexObj.vatType.id == 5)
                    //{
                    //    productObj.VATId = 0;
                    //}
                }
                else
                {
                    productObj.VATId = 25;
                }

                if (tripletexObj.account != null)
                {
                    var saleAccountObj = await getSaleAccountFromTripletexAccount(tripletexObj.account.url);
                    if (saleAccountObj != null)
                    {
                        productObj.SalesAccountId = saleAccountObj.Id;
                    }
                }

                productObj.PriceValidFrom = DateTime.Now.AddDays(-1).Date;
                if (string.IsNullOrEmpty(productObj.Type))
                {
                    productObj.Type = "product";
                }
                if (productObj.VATId != null && productObj.VATId != 0 && productObj.SalesPrice != null && productObj.SalesPrice != 0)
                {
                    productObj.SalesPriceIncVat = productObj.SalesPrice + (productObj.SalesPrice * productObj.VATId / 100);
                }
            }


            if (tripletexObj.productUnit != null)
            {
                var digitoolUnit = await getUnitFromTripletexUnit(tripletexObj.productUnit.url);
                if (digitoolUnit != null)
                {
                    productObj.UnitId = digitoolUnit.Id;
                }
            }
            if (productObj.Group_Id == null && getDefaultProductGroup != null)
            {
                productObj.Group_Id = getDefaultProductGroup.Id;
            }
            if (tripletexObj.supplier != null)
            {
                var supplierObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == tripletexObj.supplier.id.ToString());
                if (supplierObj != null)
                {
                    productObj.Supplier_Id = supplierObj.Id;
                    productObj.Tripletex_Supplier_Id = tripletexObj.id.ToString();//the supplierproduct's id will be set as the tripletex supplier id, so that will be correct when updating from Digitool

                    productObj.Tripletex_Supplier_Url = $"{tripletexConfig.Api_Url}/product/supplierProduct/{productObj.Tripletex_Supplier_Id}";
                }
            }
            //productObj.ProductTax_Id = 1;//comment it after importing

            UnitMatrix unitMatrix = null;
            if (productObj.UnitId != null)
            {
                unitMatrix = await _unitMatrixRepository.GetSingle(x => x.ProductId != null && x.UnitId != null && x.ProductId == productObj.Id && x.UnitId == productObj.UnitId);
                if (unitMatrix == null)
                {
                    unitMatrix = new UnitMatrix();
                    unitMatrix.ProductId = productObj.Id;
                    unitMatrix.UnitId = productObj.UnitId;
                    unitMatrix.IsSaleUnit = true;
                    unitMatrix.IsSupplier = true;
                    unitMatrix.Qty = 1;
                    //unitMatrix.OrderQty = 50;
                    //unitMatrix.MinQty = 1;
                    unitMatrix = await _unitMatrixRepository.Add(unitMatrix);
                }
            }

            productObj = await _productsRepository.Update(productObj);

            //sync supplier products
            await syncAllProductSuppliersFromTripletex(productObj.Id, tripletexObj.id, tripletexConfig, allCustomers);

        }

        private async Task syncAllProductSuppliersFromTripletex(int digitoolProductId, int parentProducttripletexid, TripletexSetting tripletexSetting, IEnumerable<DTO_CustomerSimplifiedModelWithTripletexId> allCustomers)
        {
            var supplierProducts = await getTripletexSupplierProductsByProduct(parentProducttripletexid, tripletexSetting);
            if (supplierProducts != null && supplierProducts.Count > 0)
            {
                int mainSupplierRecordId = 0;
                int defaultCurrencyId = 3;//NOK

                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.DefaultCurrency))
                {
                    var currencyObj = await _currencyListRepository.GetSingle(x => x.Name.ToLower() == systemConfig.DefaultCurrency.ToLower());
                    if (currencyObj != null)
                    {
                        defaultCurrencyId = currencyObj.Id;
                    }
                }
                var digitoolSupplierProducts = await _productSupplierRepository.GetMultiple(x => x.ProductId == digitoolProductId);
                foreach (var tripletexSupplierProduct in supplierProducts)
                {
                    if (tripletexSupplierProduct.supplier != null && tripletexSupplierProduct.supplier.id > 0)
                    {
                        var digitoolSupplier = allCustomers.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == tripletexSupplierProduct.supplier.id.ToString());
                        if (digitoolSupplier != null)
                        {
                            var digitoolSupplierProduct = digitoolSupplierProducts.FirstOrDefault(x => x.SupplierId == digitoolSupplier.Id);
                            if (digitoolSupplierProduct == null)
                            {
                                //add the product supplier
                                digitoolSupplierProduct = new ProductSupplier();
                            }
                            digitoolSupplierProduct.ProductId = digitoolProductId;
                            digitoolSupplierProduct.ArticleName = tripletexSupplierProduct.name;
                            digitoolSupplierProduct.ArticleNumber = tripletexSupplierProduct.number;
                            digitoolSupplierProduct.SupplierId = digitoolSupplier.Id;

                            digitoolSupplierProduct.RealCost = tripletexSupplierProduct.costExcludingVatCurrency;

                            // Get values for calculation - use existing values or defaults
                            decimal shipmentAddon = digitoolSupplierProduct.ShipmentAddon ?? 0;
                            string typeOfShipment = string.IsNullOrEmpty(digitoolSupplierProduct.TypeOfShipment) ? "%" : digitoolSupplierProduct.TypeOfShipment;
                            decimal other = digitoolSupplierProduct.Other ?? 0;
                            string typeOfOther = string.IsNullOrEmpty(digitoolSupplierProduct.TypeOfOther) ? "%" : digitoolSupplierProduct.TypeOfOther;
                            decimal supplierDiscount = digitoolSupplierProduct.SupplierDiscount ?? 0;

                            // Calculate Discounted and SupplierPrice from RealCost using reverse formulas
                            var (discounted, supplierPrice) = calculatePricesFromRealCost(
                                digitoolSupplierProduct.RealCost ?? 0,
                                shipmentAddon,
                                typeOfShipment,
                                other,
                                typeOfOther,
                                supplierDiscount
                            );

                            digitoolSupplierProduct.Discounted = discounted;
                            digitoolSupplierProduct.SupplierPrice = supplierPrice;

                            if (tripletexSupplierProduct.currency != null)
                            {
                                var tripletexCurrencyObj = await getCurrencyFromTripletex(tripletexSupplierProduct.currency.url);
                                if (tripletexCurrencyObj != null)
                                {
                                    digitoolSupplierProduct.CurrencyId = tripletexCurrencyObj.Id;
                                }
                                else
                                {

                                    digitoolSupplierProduct.CurrencyId = defaultCurrencyId;
                                }
                            }

                            digitoolSupplierProduct.RealCostNOK = tripletexSupplierProduct.costExcludingVatCurrency;
                            if (digitoolSupplierProduct.CurrencyId != null && digitoolSupplierProduct.CurrencyId != 0 && digitoolSupplierProduct.CurrencyId != defaultCurrencyId)
                            {
                                //need to do currency conversion
                                var currencyObjs = await _currencyRepository.GetMultiple(x => x.CurrencyId == digitoolSupplierProduct.CurrencyId);
                                if (currencyObjs != null && currencyObjs.Count() > 0)
                                {
                                    var currencyRate = currencyObjs.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom.Date <= DateTime.Now);
                                    if (currencyRate != null)
                                    {
                                        digitoolSupplierProduct.RealCostNOK = Math.Round((digitoolSupplierProduct.RealCostNOK ?? 0) * currencyRate.ExchangeRate, 2, MidpointRounding.AwayFromZero);
                                    }
                                }
                            }

                            if (tripletexSupplierProduct.isMainSupplierProduct)
                            {
                                digitoolSupplierProduct.IsMain = true;
                            }


                            if (tripletexSupplierProduct.productUnit != null)
                            {
                                var digitoolUnit = await getUnitFromTripletexUnit(tripletexSupplierProduct.productUnit.url);
                                if (digitoolUnit != null)
                                {
                                    var unitMatrix = await _unitMatrixRepository.GetSingle(x => x.ProductId != null && x.UnitId != null && x.ProductId == digitoolProductId && x.UnitId == digitoolUnit.Id);
                                    if (unitMatrix != null)
                                    {
                                        digitoolSupplierProduct.UnitId = unitMatrix.Id;
                                    }
                                }
                            }
                            // productSupplier.IsMain = true;
                            if (digitoolSupplierProduct.Id == 0)
                            {
                                digitoolSupplierProduct = await _productSupplierRepository.Add(digitoolSupplierProduct);
                            }
                            else
                            {
                                //update the product supplier
                                digitoolSupplierProduct = await _productSupplierRepository.Update(digitoolSupplierProduct);
                            }
                            if (digitoolSupplierProduct.IsMain)
                            {
                                mainSupplierRecordId = digitoolSupplierProduct.Id;
                            }
                        }
                    }
                }
                //check if multiple records are set as main, and fix it
                var otherRecordsSetAsMain = await _productSupplierRepository.GetMultiple(x => x.ProductId == digitoolProductId && x.IsMain && x.Id != mainSupplierRecordId);
                if (otherRecordsSetAsMain != null && otherRecordsSetAsMain.Any())
                {
                    foreach (var item in otherRecordsSetAsMain)
                    {
                        item.IsMain = false;
                        await _productSupplierRepository.Update(item);
                    }
                }
            }
        }

        private async Task<List<TripletexSupplierProduct>> getTripletexSupplierProductsByProduct(int tripletexProductId, TripletexSetting tripletexSetting)
        {
            if (tripletexProductId > 0)
            {
                string url = tripletexSetting.Api_Url + $"/product/supplierProduct?productId={tripletexProductId}&fields=id,url,name,displayName,number,supplier,costExcludingVatCurrency,cost,priceExcludingVatCurrency,isMainSupplierProduct,priceIncludingVatCurrency,isInactive,productUnit,currency,discountPrice";
                var supplierProducts = await GetTripletexEntities<TripletexSupplierProduct>(url);
                return supplierProducts;
            }
            else
            {
                return new List<TripletexSupplierProduct>();
            }
        }

        #endregion Product

        #region ProductUnit

        public async Task<List<T>> GetTripletexProductUnits<T>(string code = null)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/product/unit";
            if (!string.IsNullOrEmpty(code))
            {
                url = url + $"?commonCode={code}";
            }
            var response = await MakeGETRequest(url, await returnSessionToken());
            var records = JsonConvert.DeserializeObject<TripletexListResponse<T>>(response);
            if (records != null && records.values != null)
            {
                return records.values;
            }
            else
            {
                return new List<T>();
            }
        }

        public async Task SyncUnitsFromTripletex(TripletexProductUnit tripletexObj)
        {
            if (tripletexObj.commonCode == null)
            {
                tripletexObj.commonCode = String.Empty;
            }

            ProductUnit unitObj = await _productUnitsRepository.GetSingle(x => x.Tripletex_Id == tripletexObj.id.ToString()
                                                                        || (!string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == tripletexObj.commonCode.ToLower()));
            if (unitObj == null)
            {
                unitObj = new ProductUnit();
                unitObj.IsActive = true;
            }
            unitObj.Tripletex_Id = tripletexObj.id.ToString();
            unitObj.Tripletex_Url = tripletexObj.url;

            unitObj.Name = tripletexObj.commonCode;

            if (unitObj.Id == 0)
            {
                unitObj = await _productUnitsRepository.Add(unitObj);
            }
            else
            {
                unitObj = await _productUnitsRepository.Update(unitObj);
            }
        }

        #endregion ProductUnit


        private async Task<TripletexEntity> makeSureTripletexCustomer(Customer customerObj, string authToken, TripletexSetting tripletexSetting)
        {
            if (!string.IsNullOrEmpty(customerObj.Tripletex_Id))
            {
                var customerId = 0;
                if (int.TryParse(customerObj.Tripletex_Id, out customerId) && !string.IsNullOrEmpty(customerObj.Tripletex_Url))
                {
                    //check if the url is valid
                    var tripletexCustomerCheck = await getEntity<TripletexEntity>(customerObj.Tripletex_Url);
                    if (tripletexCustomerCheck != null && tripletexCustomerCheck.value != null && tripletexCustomerCheck.value.id == customerId)
                    {
                        //everything is fine
                        return new TripletexEntity() { id = customerId, url = customerObj.Tripletex_Url };
                    }
                    else
                    {
                        throw new Exception("Invalid Tripletex Customer Id or Url");
                    }
                }
                else
                {
                    throw new Exception("Invalid Tripletex Customer Id or Url");
                }
            }
            else
            {
                //if the customer not found then sync it
                var tripletexCustomerObj = await SyncCustomerOrSupplier(customerObj);
                customerObj.Tripletex_Id = tripletexCustomerObj.id.ToString();
                customerObj.Tripletex_Url = tripletexCustomerObj.url;
                customerObj.Custom_Number = tripletexCustomerObj.customerNumber;
                customerObj.Supplier_Number = tripletexCustomerObj.supplierNumber;
                await _customerRepository.Update(customerObj);

                TripletexEntity tripletexCustomer = new TripletexEntity();
                tripletexCustomer.id = tripletexCustomerObj.id;
                tripletexCustomer.url = tripletexCustomerObj.url;
                return tripletexCustomer;
            }
        }

        #region Order
        private async Task<TripletexOrder> mapOrderToTripletexOrder(Order order, Invoice invoice, string authToken, TripletexSetting tripletexSetting)
        {
            TripletexOrder tripletexOrder = new TripletexOrder();
            tripletexOrder.isPrioritizeAmountsIncludingVat = false;

            if (!string.IsNullOrEmpty(order.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(order.Tripletex_Id, out id))
                { }
                tripletexOrder.id = id;
                tripletexOrder.url = order.Tripletex_Url;
            }
            if (invoice.Customer_Id != null && invoice.Customer_Id != 0)
            {
                var customerObj = await _customerRepository.GetById((int)invoice.Customer_Id);
                if (customerObj != null)
                {
                    tripletexOrder.customer = await makeSureTripletexCustomer(customerObj, authToken, tripletexSetting);
                }
            }
            if (order.CustomerId == invoice.Customer_Id)
            {
                //if only the invoice customer is same, then set the contact
                if (order.Contact_Id != null && order.Contact_Id != 0)
                {
                    var customerContact = await _contactRepository.GetById(order.Contact_Id ?? 0);
                    if (customerContact != null)
                    {
                        var contactId = 0;
                        if (int.TryParse(customerContact.Tripletex_Id, out contactId))
                        {
                            TripletexEntity tripletexContact = new TripletexEntity();
                            tripletexContact.id = contactId;
                            tripletexContact.url = customerContact.Tripletex_Url;
                            tripletexOrder.contact = tripletexContact;
                        }
                    }
                }
            }

            tripletexOrder.reference = invoice.ReferenceComment;
            tripletexOrder.number = order.Number != null ? order.Number.ToString() : string.Empty;

            //tripletexOrder.invoiceComment = order.Description ?? string.Empty; // 16.2.23 commenting this for case #17982
            tripletexOrder.invoicesDueIn = order.Payment_Term ?? 14;
            if (order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
            {
                tripletexOrder.isClosed = true;
            }
            //if (order.StartDate != null)
            //{
            //    tripletexOrder.orderDate = order.StartDate.Value.ToString(_tripletexDateFormat);
            //}
            //if (order.EndDate != null)
            //{
            //    tripletexOrder.deliveryDate = order.EndDate.Value.ToString(_tripletexDateFormat);
            //}
            if (invoice != null && invoice.Invoice_Date != null)
            {
                tripletexOrder.orderDate = invoice.Invoice_Date.Value.ToString(_tripletexDateFormat);
                tripletexOrder.deliveryDate = invoice.Invoice_Date.Value.ToString(_tripletexDateFormat);
            }

            if (order != null && order.Project_Id != null)
            {
                var projectObj = await _projectsRepository.GetById(order.Project_Id ?? 0);//need to change the id
                int projectId = 0;
                if (projectObj != null && projectObj.Tripletex_Id != null && int.TryParse(projectObj.Tripletex_Id, out projectId))
                {
                    tripletexOrder.project = new TripletexEntity() { id = projectId, url = projectObj.Tripletex_Url };
                }
            }

            //if tripletexsetting.syncorderasproject is enabled, and tripletex.project object is null, then check if order is synced as project and take and set the project reference
            if (tripletexOrder.project == null && (tripletexSetting.SyncOrderAsProject != null && (bool)tripletexSetting.SyncOrderAsProject))
            {
               var orderIntegrationReference = await _orderIntegrationReferenceRepository.GetSingle(x => x.OrderNumber == (int)order.Number);
                if (orderIntegrationReference != null && !string.IsNullOrEmpty(orderIntegrationReference.Tripletex_Project_Id))
                {
                    int projectId = 0;
                    if (int.TryParse(orderIntegrationReference.Tripletex_Project_Id, out projectId))
                    {
                        tripletexOrder.project = new TripletexEntity() { id = projectId, url = orderIntegrationReference.Tripletex_Project_Url };
                    }
                }
            }

            //set department
            if (order.DepartmentId != null && order.DepartmentId != 0)
            {
                var departmentObj = await _departmentRepository.GetById((int)order.DepartmentId);
                int departmentId = 0;
                if (departmentObj != null && departmentObj.Tripletex_Id != null && int.TryParse(departmentObj.Tripletex_Id, out departmentId))
                {
                    tripletexOrder.department = new TripletexEntity() { id = departmentId, url = departmentObj.Tripletex_Url };
                }
            }

            return tripletexOrder;
        }

        //public TripletexOrder SyncOrder(Order order, List<OrderOverview> orderProducts)
        //{
        //    string response = string.Empty;
        //    var tripletexOrder = mapOrderToTripletexOrder(order, null);
        //    var url = tripletexConfiguration.Api_Url + "/order";
        //    string _sessionToken = await returnSessionToken();
        //    if (tripletexOrder.id == 0)
        //    {
        //        response = MakePOSTORPUTRequest(url, _sessionToken, tripletexOrder);
        //    }
        //    else
        //    {
        //        url = url + $"/{tripletexOrder.id}";
        //        response = MakePOSTORPUTRequest(url, _sessionToken, tripletexOrder, true);
        //    }
        //    var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexOrder>>(response);
        //    if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
        //    {
        //        var tripletexOrderObj = tripleTexResponseObj.value;

        //        //sync the order products
        //        if (orderProducts != null && orderProducts.Count > 0)
        //        {
        //            syncOrderProducts(tripletexOrderObj, orderProducts);
        //        }
        //        return tripletexOrderObj;
        //    }
        //    else
        //    {
        //        throw new Exception("Something went wrong during tripletex syncing!");
        //    }
        //}

        public async Task DeleteOrder(Order order)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(order.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(order.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/order/" + id;
                    await MakeDELETERequest(url, await returnSessionToken());
                }
            }
        }

        //public void syncOrderProducts(TripletexEntity order, List<OrderOverview> orderProducts)
        //{
        //    var allProducts = await _productsRepository.GetAll();
        //    var vatTypes = GetTripletexEntities<TripletexVatType>(tripletexConfiguration.Api_Url + "/ledger/vatType");
        //    string _sessionToken = await returnSessionToken();
        //    foreach (var orderProduct in orderProducts)
        //    {
        //        var productObj = allProducts.FirstOrDefault(x => x.Id == orderProduct.Product_Id);
        //        string response = string.Empty;
        //        TripletexVatType vatType = null;
        //        if (vatTypes != null && vatTypes.Count > 0 && orderProduct.Vat != null)
        //        {
        //            vatType = vatTypes.FirstOrDefault(x => x.percentage == (float)orderProduct.Vat);
        //        }
        //        var tripletexOrderLine = mapOrderProductToOrderLine(order, vatType, orderProduct, productObj);
        //        var url = tripletexConfiguration.Api_Url + "/order/orderline";
        //        if (tripletexOrderLine.id == 0)
        //        {
        //            response = MakePOSTORPUTRequest(url, _sessionToken, tripletexOrderLine);
        //        }
        //        else
        //        {
        //            var modelToUpdate = _mapper.Map<TripletexOrderLineForUpdate>(tripletexOrderLine);
        //            url = url + $"/{tripletexOrderLine.id}";
        //            response = MakePOSTORPUTRequest(url, _sessionToken, modelToUpdate, true);
        //        }
        //        if (response == "Cannot update charged orderLine")
        //        {
        //            //dont do anything
        //        }
        //        else
        //        {
        //            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexOrderLine>>(response);
        //            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
        //            {
        //                var tripletexOrderLineObj = tripleTexResponseObj.value;
        //                //sync the order products
        //                orderProduct.Tripletex_Id = tripletexOrderLineObj.id.ToString();
        //                orderProduct.Tripletex_Url = tripletexOrderLineObj.url;
        //                _orderMaterialRepository.Update(orderProduct);
        //                //vatripleTexResponseObj.value.id;
        //            }
        //            else
        //            {
        //                throw new Exception("Something went wrong during tripletex syncing!");
        //            }
        //        }
        //    }
        //}

        public async Task DeleteOrderProduct(OrderOverview orderProduct)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            if (!string.IsNullOrEmpty(orderProduct.Tripletex_Id))
            {
                int id = 0;
                if (int.TryParse(orderProduct.Tripletex_Id, out id))
                {
                    string url = tripletexConfiguration.Api_Url + "/order/orderline/" + id;
                    await MakeDELETERequest(url, await returnSessionToken());
                }
            }
        }

        private async Task<TripletexOrderLine> mapOrderProductToOrderLine(Invoice invoice, InvoiceItem orderProduct, DTO_ProductSimplifiedModelWithUnitAndTripletex product, List<VatIdAndPercentageMapping> tripletexVatIdAndPercentageMappings)
        {
            TripletexOrderLine line = new TripletexOrderLine();
            //if (!string.IsNullOrEmpty(orderProduct.Tripletex_Id))
            //{
            //    int id = 0;
            //    if (int.TryParse(orderProduct.Tripletex_Id, out id))
            //    {
            //        line.id = id;
            //    }
            //}
            //line.order = order;
            line.count = orderProduct.Qty ?? 0;
            line.description = orderProduct.Comments ?? string.Empty;

            if (product != null)
            {
                if (string.IsNullOrEmpty(product.Tripletex_Id))
                {
                    //if the product is not synced to tripletex yet, sync the product to tripletex
                    var realProductObj = await _productsRepository.GetById(product.Id);
                    if (realProductObj != null)
                    {

                        var newTripletexProductId = await SyncProduct(realProductObj);
                        if (newTripletexProductId != null)
                        {
                            realProductObj.Tripletex_Id = newTripletexProductId.Product.id.ToString();
                            realProductObj.Tripletex_Url = newTripletexProductId.Product.url;
                            realProductObj.Tripletex_ElNumber = newTripletexProductId.Product.elNumber;
                            if (newTripletexProductId.Supplier != null)
                            {
                                realProductObj.Tripletex_Supplier_Id = newTripletexProductId.Supplier.id.ToString();
                                realProductObj.Tripletex_Supplier_Url = newTripletexProductId.Supplier.url;
                            }
                            realProductObj = await _productsRepository.Update(realProductObj);

                            product.Tripletex_Id = realProductObj.Tripletex_Id;
                        }
                    }
                }

                int productId = 0;
                if (int.TryParse(product.Tripletex_Id, out productId))
                {
                    line.product = new TripletexEntity { id = productId, url = product.Tripletex_Url };
                }
                else
                {
                    line.description = orderProduct.Description ?? string.Empty;
                }
            }
            else
            {
                line.description = orderProduct.Description ?? string.Empty;
            }

            var vatType = tripletexVatIdAndPercentageMappings.FirstOrDefault(x => x.Percentage == (float)orderProduct.Vat);
            if (vatType != null)
            {
                line.vatType = new TripletexEntity() { id = vatType.Id };//3 -> 25 %
            }

            line.discount = orderProduct.Discount ?? 0;
            line.unitCostCurrency = orderProduct.Net_Price ?? 0;
            line.unitPriceExcludingVatCurrency = orderProduct.Base_Price ?? 0;

            return line;
        }

        public async Task SyncAllOrdersFromTripletex()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/order";
            url = url + $"?orderDateFrom={DateTime.Now.AddYears(-5).ToString("yyyy-MM-dd")}&orderDateTo={DateTime.Now.AddYears(10).ToString("yyyy-MM-dd")}";//&isClosed=false
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var orders = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexOrderWithLines>());
            if (orders != null && orders.Count > 0)
            {
                _logger.LogInfo("Total orders found = " + orders.Count);
                foreach (var item in orders)
                {
                    try
                    {
                        if (!item.isClosed)
                        {
                            await SyncOrderFromTripletex(item);
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"order sync failed for order {item.number}, error: " + ex.ToString());
                    }
                }
            }
        }

        public async Task SyncOrderFromTripletex(TripletexOrderWithLines tripletexOrder)
        {
            var orderObj = await _orderRepository.GetSingle(x => x.Tripletex_Id == tripletexOrder.id.ToString());
            if (orderObj == null)
            {
                orderObj = new Order();
                orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
            }
            orderObj.Tripletex_Id = tripletexOrder.id.ToString();
            orderObj.Tripletex_Url = tripletexOrder.url;
            // use tryparse to make it as int
            int orderNumber = 0;
            if (int.TryParse(tripletexOrder.number, out orderNumber))
            { }
            orderObj.Number = orderNumber;

            if (tripletexOrder.contact != null)
            {
                var contactObj = await _contactRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == tripletexOrder.contact.id.ToString());
                if (contactObj != null)
                {
                    orderObj.Contact_Id = contactObj.Id;
                }
            }

            orderObj.Your_Reference = tripletexOrder.reference;
            //if (tripletexOrder.ourContactEmployee != null)
            //{
            //    var getOrderEmp = getEntity<TripletexEmployee>(tripletexOrder.ourContactEmployee.url);
            //    if (getOrderEmp.value != null)
            //    {
            //        orderObj.OurReference = $"{getOrderEmp.value.firstName} {getOrderEmp.value.lastName}";
            //    }
            //}

            if (tripletexOrder.customer != null)
            {
                var customerObj = await _customerRepository.GetSingle(x => x.Tripletex_Id != null && x.Tripletex_Id == tripletexOrder.customer.id.ToString());
                if (customerObj != null)
                {
                    orderObj.CustomerId = customerObj.Id;
                }
            }

            DateTime deliveryDate;
            if (!string.IsNullOrEmpty(tripletexOrder.deliveryDate)
                && DateTime.TryParseExact(tripletexOrder.deliveryDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out deliveryDate))
            {
                orderObj.EndDate = deliveryDate;
            }
            //orderObj.Description = tripletexOrder.invoiceComment;
            //tripletexOrder.invoicesDueIn = 14;
            //tripletexOrder.invoicesDueInType = "DAYS";
            if (tripletexOrder.isClosed)
            {
                //orderObj.IsClosedOnTripletex = true;// Constants.SALES_STATE_CLOSED; //disabling this as asked by Vitali #13371
            }

            DateTime orderDate;
            if (!string.IsNullOrEmpty(tripletexOrder.orderDate)
                && DateTime.TryParseExact(tripletexOrder.orderDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out orderDate))
            {
                orderObj.StartDate = orderDate;
            }

            if (orderObj.Id == 0)
            {
                orderObj = await _orderRepository.Add(orderObj);
            }
            else
            {
                orderObj = await _orderRepository.Update(orderObj);
            }

            List<OrderOverview> orderProducts = new List<OrderOverview>();

            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnitAndTripletex>();
            if (tripletexOrder.orderLines != null && tripletexOrder.orderLines.Count > 0)
            {
                foreach (var item in tripletexOrder.orderLines)
                {
                    var lineResponse = await getEntity<TripletexOrderLine>(item.url);
                    if (lineResponse != null && lineResponse.value != null)
                    {
                        var line = lineResponse.value;
                        string lineId = line.id.ToString();

                        var orderProduct = await _orderMaterialRepository.GetSingle(x => x.Tripletex_Id == lineId);
                        if (orderProduct == null)
                        {
                            orderProduct = new OrderOverview();
                            orderProduct.Order_Id = orderObj.Id;
                        }

                        orderProduct.Tripletex_Id = line.id.ToString();
                        orderProduct.Tripletex_Url = line.url;
                        orderProduct.Qty = (decimal)line.count;
                        orderProduct.Comments = line.description;
                        if (line.product != null)
                        {
                            var productObj = allProducts.FirstOrDefault(x => x.Tripletex_Id == line.product.id.ToString());
                            if (productObj != null)
                            {
                                orderProduct.Product_Id = productObj.Id;
                                if (string.IsNullOrEmpty(orderProduct.Number))
                                {
                                    orderProduct.Number = productObj.Number;
                                }

                                if (string.IsNullOrEmpty(orderProduct.Description))
                                {
                                    orderProduct.Description = productObj.Name;
                                }
                                orderProduct.Unit_Id = productObj.UnitId;
                            }
                        }
                        orderProduct.Discount = (decimal)line.discount;
                        orderProduct.Price = (decimal)line.unitCostCurrency;
                        //orderProduct.Total = line.amountExcludingVatCurrency;
                        orderProduct.Sum_Ex_Vat = (decimal)line.unitPriceExcludingVatCurrency;

                        if (orderProduct.Id == 0)
                        {
                            orderProduct = await _orderMaterialRepository.Add(orderProduct);
                        }
                        else
                        {
                            orderProduct = await _orderMaterialRepository.Update(orderProduct);
                        }
                        orderProducts.Add(orderProduct);

                        Thread.Sleep(2000);//sleep for 2 secs
                    }
                }
            }

            //NEED TO BE TESTED WELL, Keeping it commented until then
            //List<string> existingLineIds = orderProducts.Select(x => x.External_Id).ToList();
            //deleteOrderMaterialsIfDeletedOnTripletex(orderObj.Id, existingLineIds);

            //bool needToCreateProductionOrder = false;
            //var allStocks = _stocksRepository.GetAll();
            //foreach (var item in orderProducts)
            //{
            //    var stocks = allStocks.Where(x => x.ProductId == item.ProductId);
            //    float stocksAvailable = 0;
            //    if (stocks != null)
            //    {
            //        stocksAvailable = stocks.Sum(x => x.OnStock);
            //    }
            //    if (stocksAvailable < item.Qty)
            //    {
            //        isAllStockAvailable = false;
            //        needToCreateProductionOrder = true;
            //        break;
            //    }
            //}

            ////if all stock is available then set the status 
            //if (isAllStockAvailable && orderObj.State == Constants.SALES_STATE_NEW)
            //{
            //    orderObj.State = Constants.SALES_STATE_STOCK_AVAIL;
            //    _orderRepository.Update(orderObj);
            //}
        }

        //private async Task deleteOrderMaterialsIfDeletedOnTripletex(int orderId, List<string> existingLineIds)
        //{
        //    //clear the deleted lines from ordermaterials
        //    var deletedItemsIds = new List<string>();
        //    var existingOrderMaterials = await _orderMaterialRepository.GetMultiple(x => x.Order_Id == orderId);
        //    foreach (var materialObj in existingOrderMaterials)
        //    {
        //        if (!existingLineIds.Contains(materialObj.Tripletex_Id))
        //        {
        //            deletedItemsIds.Add(materialObj.Tripletex_Id);
        //        }
        //    }
        //    if (deletedItemsIds != null && deletedItemsIds.Count > 0)
        //    {
        //        foreach (var item in deletedItemsIds)
        //        {
        //            var materialObj = existingOrderMaterials.FirstOrDefault(x => x.Tripletex_Id == item);
        //            if (materialObj != null)
        //            {
        //                await _orderMaterialRepository.Delete(materialObj);
        //            }
        //        }
        //    }
        //}
        #endregion


        #region Invoice

        public async Task<int> GetLastInvoiceNumber()
        {
            var lastInvoiceNumber = 0;
            try
            {
                var tripletexConfiguration = await getTripletexConfiguration();
                string _sessionToken = await returnSessionToken();
                string url = tripletexConfiguration.Api_Url + "/invoice/settings?fields=*";
                var response = await MakeGETRequest(url, _sessionToken);
                var invoiceSettingObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexInvoiceSetting>>(response);
                if (invoiceSettingObj != null && invoiceSettingObj.value != null && invoiceSettingObj.value.nextInvoiceNumber != null)
                {
                    lastInvoiceNumber = (int)invoiceSettingObj.value.nextInvoiceNumber - 1;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetLastInvoiceNumber() : " + ex.ToString());
            }
            return lastInvoiceNumber;
        }

        public async Task<Invoice> SyncInvoice(Invoice invoice, IEnumerable<InvoiceItem> invoiceItems)
        {
            TripletexInvoice tripletexInvoice = new TripletexInvoice();
            
            var tripletexConfiguration = await getTripletexConfiguration();
            string _sessionToken = await returnSessionToken();
            if (invoice.Type == Constants.INVOICE_TYPE_INVOICE
                || (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE && (invoice.Invoice_Ref == null || invoice.Invoice_Ref == 0)) //if the invoice is not a credit note or if it is a credit note but not referring to any invoice
                || (invoice.IsPartialCredit != null && (bool)invoice.IsPartialCredit)
            )
            {
                try
                {
                    var section = _configuration.GetSection("TripletexVatIdAndPercentageMapping");
                    var vatIdAndPercentageMappings = section.Get<List<VatIdAndPercentageMapping>>();

                    var orderObj = await _orderRepository.GetById(invoice.Order_Id);

                    var tripletexOrder = await mapOrderToTripletexOrder(orderObj, invoice, _sessionToken, tripletexConfiguration);
                    if (invoice.Number != null)
                    {
                        //set the same invoice number as the order number
                        tripletexOrder.number = invoice.Number.Value.ToString();
                    }

                    var tripletexOrderWithLines = _mapper.Map<TripletexOrderWithOrderLines>(tripletexOrder);

                    var orderLines = new List<TripletexOrderLine>();
                    var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnitAndTripletex>();

                    var allWorkTypes = await _worktypeRepository.GetAll();
                    var allHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();

                    foreach (var orderProduct in invoiceItems)
                    {
                        int? productId = orderProduct.Product_Id;
                        if (orderProduct.Hour_Ref_Id != null)
                        {
                            var hourObj = allHours.FirstOrDefault(x => x.Id == orderProduct.Hour_Ref_Id);
                            if (hourObj != null && hourObj.Work_Id != null)
                            {
                                var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hourObj.Work_Id);
                                if (workTypeObj != null && workTypeObj.ProductId != null && workTypeObj.ProductId != 0)
                                {
                                    productId = workTypeObj.ProductId;
                                }
                            }
                        }
                        var productObj = allProducts.FirstOrDefault(x => x.Id == productId);
                        var tripletexOrderLine = await mapOrderProductToOrderLine(invoice, orderProduct, productObj, vatIdAndPercentageMappings);
                        orderLines.Add(tripletexOrderLine);
                    }

                    tripletexOrderWithLines.orderLines = orderLines;

                    tripletexInvoice = await mapInvoiceToTripletexInvoiceModel(invoice);

                    tripletexInvoice.orders = new List<TripletexOrderWithOrderLines>();

                    tripletexOrderWithLines.isClosed = false;//as tripletex commented set the order is not closed while creating the invoice, because anyhow the order will be closed below in a separate PUT method.

                    tripletexInvoice.orders.Add(tripletexOrderWithLines);

                    string url = tripletexConfiguration.Api_Url + "/invoice?sendToCustomer=false";
                    string response = await MakePOSTORPUTRequest(url, _sessionToken, tripletexInvoice);

                    var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexInvoice>>(response);
                    if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                    {
                        var tripletexInvoiceObj = tripleTexResponseObj.value;
                        invoice.Tripletex_Id = tripletexInvoiceObj.id.ToString();
                        invoice.Tripletex_Url = tripletexInvoiceObj.url;
                        invoice.Number = tripletexInvoiceObj.invoiceNumber;

                        var syncedOrder = tripletexInvoiceObj.orders.FirstOrDefault();
                        if (syncedOrder != null)
                        {
                            invoice.Tripletex_Order_Id = syncedOrder.id.ToString();
                            invoice.Tripletex_Order_Url = syncedOrder.url;

                            //set the order as closed
                            url = tripletexConfiguration.Api_Url + $"/order/{syncedOrder.id}";
                            tripletexOrder.isClosed = true;
                            tripletexOrder.id = syncedOrder.id;
                            tripletexOrder.url = syncedOrder.url;
                            await MakePOSTORPUTRequest(url, _sessionToken, tripletexOrder, true);
                        }

                        return await _invoicesRepository.Update(invoice);
                    }
                }
                catch
                {
                    //if the invoice sync fails then reset the invoice to draft again.
                    invoice.Number = null;
                    invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoicesRepository.Update(invoice);

                    _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(tripletexInvoice)}");

                    throw;
                }
            }
            else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
            {
                if (invoice.Invoice_Ref != null)
                {
                    var respectiveInvoiceObj = await _invoicesRepository.GetById(invoice.Invoice_Ref ?? 0);
                    if (respectiveInvoiceObj != null)
                    {
                        try
                        {
                            string date = invoice.Invoice_Date.Value.ToString(_tripletexDateFormat);
                            string url = $"{tripletexConfiguration.Api_Url}/invoice/{respectiveInvoiceObj.Tripletex_Id}/:createCreditNote?date={date}&sendToCustomer=false";
                            string response = await MakePOSTORPUTRequest(url, _sessionToken, null, true);
                            var tripleTexResponseObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexInvoice>>(response);
                            if (tripleTexResponseObj != null && tripleTexResponseObj.value != null)
                            {
                                var tripletexInvoiceObj = tripleTexResponseObj.value;
                                invoice.Tripletex_Id = tripletexInvoiceObj.id.ToString();
                                invoice.Tripletex_Url = tripletexInvoiceObj.url;
                                return await _invoicesRepository.Update(invoice);
                            }
                        }
                        catch
                        {
                            //if the invoice sync fails then reset the invoice to draft again.
                            invoice.Number = null;
                            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                            await _invoicesRepository.Update(invoice);

                            _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(tripletexInvoice)}");

                            throw;
                        }
                    }
                }
                else
                {
                    // If the invoice is a credit note but not referring to any invoice, throw error
                    throw new Exception("A full Credit note must refer to an existing invoice");
                }
            }

            throw new Exception("Something went wrong during tripletex sync");
        }

        private async Task<TripletexInvoice> mapInvoiceToTripletexInvoiceModel(Invoice invoice)
        {
            TripletexInvoice tripletexInvoice = new TripletexInvoice();
            tripletexInvoice.invoiceNumber = 0;// invoice.Number ?? 0;//   //12.5.2022 commenting this out since Kent wanted to set 0 so that the number will be generated by Tripletex itself
            tripletexInvoice.comment = CommonHelper.StripHTML(invoice.Comments);
            // tripletexInvoice.invoiceComment = string.Empty;

            var customerObj = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
            int customerTripletexId = 0;

            if (customerObj != null && customerObj.Tripletex_Id != null && int.TryParse(customerObj.Tripletex_Id, out customerTripletexId))
            {
                tripletexInvoice.customer = new TripletexEntity() { id = customerTripletexId, url = customerObj.Tripletex_Url };
            }

            //var orderObj = _orderRepository.GetById(invoice.Order_Id);
            //int orderTripletexId = 0;
            //if (orderObj != null && orderObj.Tripletex_Id != null && int.TryParse(orderObj.Tripletex_Id, out orderTripletexId))
            //{
            //    tripletexInvoice.orders = new List<TripletexEntity>();
            //    tripletexInvoice.orders.Add(new TripletexEntity() { id = orderTripletexId, url = orderObj.Tripletex_Url });
            //}

            if (invoice.Invoice_Date != null)
            {
                tripletexInvoice.invoiceDate = invoice.Invoice_Date.Value.ToString(_tripletexDateFormat);
            }
            if (invoice.Due_Date != null)
            {
                tripletexInvoice.invoiceDueDate = invoice.Due_Date.Value.ToString(_tripletexDateFormat);
            }

            string customerAccNumber = string.Empty;
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }

            string invoiceNumber = String.Empty;
            if (invoice.Number != null)
            {
                invoiceNumber = invoice.Number.ToString();
            }

            //get the kid number
            tripletexInvoice.kid = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, await _systemConfigurationRepository.GetSingle(x => x.Id != 0));

            //set ehf sent status
            //if(invoice.se)
            //tripletexInvoice.ehfSendStatus = 

            return tripletexInvoice;
        }


        #endregion

        private async Task syncAllProjectActivitiesFromTripletex(TripletexWorktype tripletexObj)
        {
            WorkType workTypeObj = await _worktypeRepository.GetSingle(x => x.Tripletex_Id == tripletexObj.id.ToString()
                                                                        || (!string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == tripletexObj.name.ToLower()));
            if (workTypeObj == null)
            {
                workTypeObj = new WorkType();
            }
            workTypeObj.Tripletex_Id = tripletexObj.id.ToString();
            workTypeObj.Tripletex_Url = tripletexObj.url;

            workTypeObj.Name = tripletexObj.name;
            workTypeObj.Number = tripletexObj.number;
            workTypeObj.Active = !tripletexObj.isDisabled;
            workTypeObj.IsBillable = tripletexObj.isChargeable;

            if (workTypeObj.Id == 0)
            {
                workTypeObj = await _worktypeRepository.Add(workTypeObj);
            }
            else
            {
                workTypeObj = await _worktypeRepository.Update(workTypeObj);
            }
        }

        public async Task SyncAllEmployees()
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = tripletexConfiguration.Api_Url + "/employee";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }
            var employees = await getRecordsFromTripletex(token, url, 0, _fetchTripletexRecordsCount, new List<TripletexEmployee>());

            IEnumerable<string> employeesEmail = employees.Where(x => !string.IsNullOrEmpty(x.email)).Select(x => x.email.Trim().ToLower());
            if (employeesEmail == null) employeesEmail = new List<string>();
            var users = await _usersRepository.GetMultiple(x => x.Email != null && employeesEmail.Contains(x.Email.Trim().ToLower()));
            foreach (var employee in employees)
            {
                if (employee.email != null)
                {
                    var userObj = users.FirstOrDefault(x => x.Email != null && x.Email.Trim().ToLower() == employee.email.Trim().ToLower());
                    if (userObj != null)
                    {
                        userObj.Tripletex_Id = employee.id.ToString();
                        userObj.Tripletex_Url = employee.url;
                        await _usersRepository.Update(userObj);
                    }
                }

            }
        }

        public async Task<string> DownloadSupplierInoicePdf(string filePath, int invoiceId)
        {
            var tripletexConfiguration = await getTripletexConfiguration();
            string url = $"{tripletexConfiguration.Api_Url}/supplierInvoice/{invoiceId}/pdf";
            var token = await GetSessionToken(0);
            if (string.IsNullOrEmpty(token)) throw new Exception("Tripletex authentication failed!");

            try
            {
                // Fall back to temp path if none provided (parity with old behavior)
                if (string.IsNullOrWhiteSpace(filePath))
                {
                    filePath = Path.Combine(CommonHelper.GetTempFolderPath(_tenantDomain), $"supplierInvoice_{invoiceId}.pdf");
                }

                var dir = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir)) Directory.CreateDirectory(dir);

                // Create a per-call HttpClient to avoid leaking headers across requests/tenants
                using var handler = new HttpClientHandler { AllowAutoRedirect = true };
                using var client = new HttpClient(handler, disposeHandler: true);
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Basic", token);

                var bytes = await client.GetByteArrayAsync(url).ConfigureAwait(false);
                File.WriteAllBytes(filePath, bytes);
                return filePath;
            }
            catch (Exception ex)
            {
                _logger?.LogError($"DownloadSupplierInoicePdf failed for invoice {invoiceId}: {ex.Message}");
                return null;
            }
        }

        private async Task<List<T>> getRecordsFromTripletex<T>(string token, string url, int from, int count, List<T> records, string additionalQueryParams = null)
        {
            string curUrl = $"{url}/?from={from}&count={count}";
            if (!string.IsNullOrEmpty(additionalQueryParams))
            {
                curUrl = $"{curUrl}&{additionalQueryParams}";
            }
            var response = await MakeGETRequest(curUrl, token);
            var responseRecords = JsonConvert.DeserializeObject<TripletexListResponse<T>>(response);
            if (responseRecords != null && responseRecords.count > 0 && responseRecords.values != null && responseRecords.values.Count > 0)
            {
                records.AddRange(responseRecords.values);

                if (responseRecords.fullResultSize > count)
                {
                    from = from + responseRecords.values.Count;
                    await getRecordsFromTripletex(token, url, from, count, records, additionalQueryParams);
                }
            }
            return records;
        }

        private async Task<string> GetSessionToken(int userId)
        {

            var tripletexConfiguration = await getTripletexConfiguration();
            if (tripletexConfiguration == null || string.IsNullOrEmpty(tripletexConfiguration.Api_Url) || string.IsNullOrEmpty(tripletexConfiguration.Employee_Token) || string.IsNullOrEmpty(tripletexConfiguration.Consumer_Token))
            {
                throw new Exception("Tripletex configurations are missing!");
            }

            string token = null;
            if (!string.IsNullOrEmpty(tripletexConfiguration.Session_Token) && tripletexConfiguration.Session_Token_Valid_Till != null)
            {
                var dateDiff = tripletexConfiguration.Session_Token_Valid_Till.Value.Date - DateTime.Now.Date;
                if (dateDiff.TotalDays >= 1)
                {
                    return tripletexConfiguration.Session_Token;
                }
            }
            var sessionValidTill = DateTime.Now.AddDays(7).Date;
            string parameters = $"consumerToken={tripletexConfiguration.Consumer_Token}&employeeToken={tripletexConfiguration.Employee_Token}&expirationDate=" + sessionValidTill.ToString("yyyy-MM-dd");

            string authUrl = tripletexConfiguration.Api_Url + "/token/session/:create?" + parameters;
            var client = _httpClientFactory?.CreateClient("Tripletex") ?? _sharedHttpClient;
            TripletexSessionResponseWrapper uploadInfo = null;
            using (var req = new HttpRequestMessage(HttpMethod.Put, authUrl))
            {
                req.Content = new StringContent("{}", Encoding.UTF8, "application/json");
                using var res = await client.SendAsync(req).ConfigureAwait(false);
                res.EnsureSuccessStatusCode();
                var json = await res.Content.ReadAsStringAsync().ConfigureAwait(false);
                uploadInfo = JsonConvert.DeserializeObject<TripletexSessionResponseWrapper>(json);
            }
            if (uploadInfo != null && uploadInfo.value != null)
            {
                string strToConvert = $"{userId}:{uploadInfo.value.token}";
                string convertedStr = CommonHelper.Base64Encode(strToConvert);
                token = convertedStr;
            }
            else
            {
                throw new Exception("Tripletex session token response invalid");
            }

            if (uploadInfo != null && uploadInfo.value != null)
            {
                string strToConvert = $"{userId}:{uploadInfo.value.token}";
                string convertedStr = CommonHelper.Base64Encode(strToConvert);
                token = convertedStr;
            }
            tripletexConfiguration.Session_Token = token;
            DateTime sessionExpireDate;
            if (DateTime.TryParseExact(uploadInfo.value.expirationDate, _tripletexDateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out sessionExpireDate))
            {
                tripletexConfiguration.Session_Token_Valid_Till = sessionExpireDate;
            }
            if (tripletexConfiguration.Id == 0)
            {
                await _tripletexSettingRepository.Add(tripletexConfiguration);
            }
            else
            {
                await _tripletexSettingRepository.Update(tripletexConfiguration);
            }

            return token;
        }

        private async Task<string> MakeGETRequest(string url, string authToken)
        {
            try
            {
                var client = _httpClientFactory?.CreateClient("Tripletex") ?? _sharedHttpClient;
                using var request = new HttpRequestMessage(HttpMethod.Get, url);
                if (!string.IsNullOrEmpty(authToken))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authToken);
                using var response = await client.SendAsync(request).ConfigureAwait(false);
                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new WebException(content);
                return content;
            }
            catch (WebException ex)
            {
                string errorMsg = ex.Message;
                if (ex.Response != null)
                {
                    var resp = await new StreamReader(ex.Response.GetResponseStream()).ReadToEndAsync();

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
                                if (msg.message == "Exception")
                                {
                                    errorMsg = "Vennligst prøv igjen om noen minutter. Kontakt support hvis fortsatt feil.";
                                    break;
                                }
                                else
                                {
                                    errorMsg = errorMsg + $" {msg.message}";
                                    if (!string.IsNullOrEmpty(msg.field))
                                    {
                                        errorMsg = errorMsg + $" Field: '{msg.field}'.";
                                    }
                                }
                            }
                        }
                    }
                }

                throw new Exception("Tripletex error: " + errorMsg);
            }
        }

        private async Task<string> MakePOSTORPUTRequest(string url, string authToken, object formData, bool isPut = false)
        {
            try
            {
                var client = _httpClientFactory?.CreateClient("Tripletex") ?? _sharedHttpClient;
                string body = JsonConvert.SerializeObject(formData);
                _logger.LogInfo($"Tripletex Request Url: {url}, Body: " + body);
                using var request = new HttpRequestMessage(isPut ? HttpMethod.Put : HttpMethod.Post, url)
                {
                    Content = new StringContent(body, Encoding.UTF8, "application/json")
                };
                if (!string.IsNullOrEmpty(authToken))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authToken);
                using var response = await client.SendAsync(request).ConfigureAwait(false);
                var responseString = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new WebException(responseString);
                return responseString;
            }
            catch (WebException ex)
            {
                _logger.LogInfo($"Url : {url}");
                _logger.LogInfo("PostedBody : " + JsonConvert.SerializeObject(formData));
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
                                if (msg.message == "Exception")
                                {
                                    errorMsg = "Vennligst prøv igjen om noen minutter. Kontakt support hvis fortsatt feil.";
                                    break;
                                }
                                else
                                {
                                    errorMsg = errorMsg + $" {msg.message}";
                                    if (!string.IsNullOrEmpty(msg.field))
                                    {
                                        errorMsg = errorMsg + $" Field: '{msg.field}'.";
                                    }
                                }
                            }
                        }
                    }
                }
                throw new Exception("Tripletex error: " + errorMsg);
            }
        }

        private async Task<string> MakeDELETERequest(string url, string authToken)
        {
            try
            {
                if (!url.StartsWith("https://"))
                {
                    url = $"https://{url}";
                }
                var client = _httpClientFactory?.CreateClient("Tripletex") ?? _sharedHttpClient;
                using var request = new HttpRequestMessage(HttpMethod.Delete, url);
                if (!string.IsNullOrEmpty(authToken))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Basic", authToken);
                using var response = await client.SendAsync(request).ConfigureAwait(false);
                var content = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                if (!response.IsSuccessStatusCode)
                    throw new WebException(content);
                return content;
            }
            catch (WebException ex)
            {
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
                                if (msg.message == "Exception")
                                {
                                    errorMsg = "Vennligst prøv igjen om noen minutter. Kontakt support hvis fortsatt feil.";
                                    break;
                                }
                                else
                                {
                                    errorMsg = errorMsg + $" {msg.message}";
                                    if (!string.IsNullOrEmpty(msg.field))
                                    {
                                        errorMsg = errorMsg + $" Field: '{msg.field}'.";
                                    }
                                }
                            }
                        }
                    }
                }

                throw new Exception("Tripletex error: " + errorMsg);
            }
        }


    }
}