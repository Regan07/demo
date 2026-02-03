using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Services.Integration.Shopify;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.Cache.Interfaces;

namespace Avalia.Urdal.API.Services
{
    public class SyncForIntegrations : ISyncForIntegrations
    {
        private readonly ITripletexServices _tripletexServices;
        private readonly IPowerOfficeServices _powerOfficeServices;
        private readonly IUniMicroServices _uniMicroServices;
        private readonly IFikenServices _fikenServices;
        private readonly IVismaServices _vismaServices;
        private readonly IDuettServices _duettServices;
        private readonly ITwentyFourSevenServices _twentyFourSevenServices;
        private readonly IShopboxServices _shopboxServices;
        private readonly IOpencartServices _opencartServices;
        private readonly IVismaBusinessServices _vismaBusinessServices;
        private readonly ICordelServices _cordelServices;
        private readonly IVismaLakksServices _vismaLakksServices;
        private readonly IVismaEAccountingServices _vismaEAccountingServices;
        private readonly IShopifyCustomerServicesNew _shopifyCustomerServices;
        private readonly IShopifyProductServices _shopifyProductServices;
        private readonly IDigiQuipServices _digiQuipServices;
        private readonly IHubspotServices _hubspotServices;
        private readonly IReginnServices _reginnServices;
        private readonly IAvaliaTransparencyServices _avaliaTransparencyServices;
        private readonly IShopifyStockHangfireServices _shopifyStockServices;

        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductCategory> _productCategoryRepository;
        private readonly IDBRepository<ProductGroup> _productGroupRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemsRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivityRepository;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepository;
        private readonly IAdminDBRepository<Tenant> _tenantRepository;

        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IRedisConnectionManager _redisConnectionManager;

        public SyncForIntegrations(
            ITripletexServices tripletexServices,
            IPowerOfficeServices powerOfficeServices,
            IUniMicroServices uniMicroServices,
            IFikenServices fikenServices,
            IVismaServices vismaServices,
            IDuettServices duettServices,
            ITwentyFourSevenServices twentyFourSevenServices,
            IShopboxServices shopboxServices,
            IOpencartServices opencartServices,
            IVismaBusinessServices vismaBusinessServices,
            ICordelServices cordelServices,
            IVismaLakksServices vismaLakksServices,
            IVismaEAccountingServices vismaEAccountingServices,
            IShopifyCustomerServicesNew shopifyCustomerServices,
            IShopifyProductServices shopifyProductServices,
            IAvaliaTransparencyServices avaliaTransparencyServices,

            IDigiQuipServices digiQuipServices,
            IHubspotServices hubspotServices,
            IReginnServices reginnServices,
            IAuthServices authServices,

            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<EnabledIntegration> enabledIntegrationsRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Contact> contactsRepository,
            IDBRepository<InvoiceItem> invoiceItemsRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<ProductCategory> productCategoryRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<ProductGroup> productGroupRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<InvoiceActivity> invoiceActivityRepository,
            IDBRepository<CustomerPriority> customerPriorityRepository,
            IAdminDBRepository<Tenant> tenantRepository,
            ILoggerManager logger,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IRedisConnectionManager redisConnectionManager,
            IShopifyStockHangfireServices shopifyStockServices)
        {

            _enabledIntegrationsRepository = enabledIntegrationsRepository;

            _tripletexServices = tripletexServices;
            _powerOfficeServices = powerOfficeServices;
            _uniMicroServices = uniMicroServices;
            _fikenServices = fikenServices;
            _vismaServices = vismaServices;
            _duettServices = duettServices;
            _twentyFourSevenServices = twentyFourSevenServices;
            _shopboxServices = shopboxServices;
            _opencartServices = opencartServices;
            _vismaBusinessServices = vismaBusinessServices;
            _cordelServices = cordelServices;
            _vismaLakksServices = vismaLakksServices;
            _vismaEAccountingServices = vismaEAccountingServices;
            _shopifyCustomerServices = shopifyCustomerServices;
            _shopifyProductServices = shopifyProductServices;
            _digiQuipServices = digiQuipServices;
            _hubspotServices = hubspotServices;
            _reginnServices = reginnServices;
            _avaliaTransparencyServices = avaliaTransparencyServices;

            _systemConfigRepository = systemConfigRepository;
            _customersRepository = customersRepository;
            _productsRepository = productsRepository;
            _contactsRepository = contactsRepository;
            _invoiceItemsRepository = invoiceItemsRepository;
            _workTypesRepository = workTypesRepository;
            _customerAddressRepository = customerAddressRepository;
            _projectsRepository = projectsRepository;
            _invoicesRepository = invoicesRepository;
            _ordersRepository = ordersRepository;
            _productCategoryRepository = productCategoryRepository;
            _hoursRepository = hoursRepository;
            _productGroupRepository = productGroupRepository;
            _departmentRepository = departmentRepository;
            _invoiceActivityRepository = invoiceActivityRepository;
            _customerPriorityRepository = customerPriorityRepository;
            _tenantRepository = tenantRepository;

            _logger = logger;
            _authServices = authServices;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _redisConnectionManager = redisConnectionManager;
            _shopifyStockServices = shopifyStockServices;
        }

        public async Task<List<string>> GetEnabledIntegrations()
        {
            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            List<string> _enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
            return _enabledIntegrations;
        }

        private async Task<bool> checkPowerofficeSyncEnabled(List<string> _enabledIntegrations)
        {
            var hasPowerofficeSyncEnabled = _enabledIntegrations.Contains(Integrations.POWEROFFICE);

            if (hasPowerofficeSyncEnabled)
            {
                var settingObj = await _systemConfigRepository.GetSingle(x => x.Id != 0);

                if (settingObj != null && settingObj.Enable_Only_PO_To_Digitool_Sync == true)
                {
                    hasPowerofficeSyncEnabled = false;
                }
            }

            return hasPowerofficeSyncEnabled;
        }

        #region Department

        public async Task<Department> AddUpdateDepartmentForIntegration(Department obj)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                {
                    var tripletexObj = await _tripletexServices.AddOrUpdateDepartment(obj);
                    if (tripletexObj != null && string.IsNullOrEmpty(obj.Tripletex_Id))
                    {
                        obj.Tripletex_Id = tripletexObj.id.ToString();
                        obj.Tripletex_Url = tripletexObj.url;
                        await _departmentRepository.Update(obj);
                    }
                }
            }
            return obj;
        }

        #endregion

        #region Customer

        public async Task<Customer> On_CustomerCreate(Customer customer)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            if (customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return customer;
                }
            }

            Dictionary<string, string> errorMessages = new Dictionary<string, string>();
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                {
                    try
                    {
                        var newContactObj = await _tripletexServices.SyncCustomerOrSupplier(customer);
                        if (newContactObj != null)
                        {
                            customer.Tripletex_Id = newContactObj.id.ToString();
                            customer.Tripletex_Url = newContactObj.url;
                            customer.Custom_Number = newContactObj.customerNumber != 0 ? newContactObj.customerNumber : newContactObj.supplierNumber;
                            customer.Supplier_Number = newContactObj.supplierNumber != 0 ? newContactObj.supplierNumber : newContactObj.customerNumber;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.TRIPLETEX, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
                {
                    try
                    {
                        var newContactObj = await _powerOfficeServices.CreateCustomer(customer);
                        if (newContactObj != null && !string.IsNullOrEmpty(newContactObj.Id))
                        {
                            customer.External_Id = newContactObj.Id;
                            if (newContactObj.Code != null)
                            {
                                customer.Custom_Number = (int)newContactObj.Code;
                                customer.Supplier_Number = customer.Custom_Number;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.POWEROFFICE, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }
                if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
                {
                    try
                    {
                        var newContactObj = await _uniMicroServices.SyncCustomerOrSupplier(customer);
                        if (newContactObj != null && newContactObj.ID > 0)
                        {
                            customer.UniMicro_Id = newContactObj.ID;
                            customer.Custom_Number = newContactObj.CustomerNumber;
                            customer.Supplier_Number = customer.Custom_Number;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.UNIMICRO, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.FIKEN))
                {
                    try
                    {
                        var newContactObj = await _fikenServices.SyncCustomer(customer);
                        if (newContactObj != null && newContactObj.contactId > 0)
                        {
                            customer.Fiken_Id = newContactObj.contactId.ToString();
                            customer.Custom_Number = newContactObj.customerNumber;
                            customer.Supplier_Number = customer.Custom_Number;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.FIKEN, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }
                if (_enabledIntegrations.Contains(Integrations.DUETT))
                {
                    try
                    {
                        var newContactObj = await _duettServices.SyncCustomer(customer);
                        if (newContactObj != null && newContactObj.id > 0)
                        {
                            customer.Duett_Id = newContactObj.id;
                            Int32 duettCustomerNumber = 0;
                            if (Int32.TryParse(newContactObj.customerNumber, NumberStyles.Any, CultureInfo.InvariantCulture, out duettCustomerNumber))
                            {
                                customer.Custom_Number = duettCustomerNumber;
                                customer.Supplier_Number = customer.Custom_Number;
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.DUETT, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
                {
                    try
                    {
                        var newContactObj = await _twentyFourSevenServices.SyncCustomer(customer);
                        if (newContactObj.Id > 0)
                        {
                            customer.TwentyFour7Id = newContactObj.Id;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.TWENTY_FOUR_SEVEN, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
                {
                    try
                    {
                        var shopboxCustomer = await _shopboxServices.CreateOrUpdateCustomer(customer);
                        if (shopboxCustomer != null)
                        {
                            customer.Shopbox_Id = shopboxCustomer.uid;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.SHOPBOX, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.OPENCART))
                {
                    try
                    {
                        var oc_Id = await _opencartServices.CreateOrUpdateCustomer(customer);
                        if (oc_Id != 0)
                        {
                            customer.Opencart_Id = oc_Id;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.OPENCART, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
                {
                    try
                    {
                        customer = await _vismaBusinessServices.SyncCustomer(customer);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.VISMA_BUSINESS, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
                {
                    try
                    {
                        var vismaCustomer = await _vismaEAccountingServices.SyncCustomer(customer);
                        if (vismaCustomer != null && !string.IsNullOrEmpty(vismaCustomer.Id) && Guid.Empty.ToString() != vismaCustomer.Id)
                        {
                            customer.VismaBusiness_Id = vismaCustomer.Id;
                            customer.Custom_Number = CommonHelper.ParseStringToInt(vismaCustomer.CustomerNumber);
                            customer.Supplier_Number = customer.Custom_Number;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.VISMA_EACCOUNTING, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.CORDEL))
                {
                    try
                    {
                        var cordelCustomer = await _cordelServices.SyncCustomer(customer);
                        if (cordelCustomer != null && cordelCustomer.CustomerNumber > 0)
                        {
                            customer.Cordel_Id = cordelCustomer.CustomerNumber;
                            customer.Custom_Number = cordelCustomer.CustomerNumber;
                            customer.Supplier_Number = customer.Custom_Number;
                        }
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.CORDEL, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        await _shopifyCustomerServices.SyncCustomerToShopify(customer, false);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.SHOPIFY, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.HUBSPOT))
                {
                    try
                    {
                        await _hubspotServices.CreateOrUpdateCompany(customer);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.HUBSPOT, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.AVALIA_TRANSPARENCY_APP))
                {
                    try
                    {
                        await _avaliaTransparencyServices.CreateOrUpdateSupplier(customer);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.AVALIA_TRANSPARENCY_APP, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }
            }
            if (errorMessages.Count > 0)
            {
                customer.IntegrationErrorMessage = JsonConvert.SerializeObject(errorMessages);
            }

            return customer;
        }

        public async Task<Customer> On_CustomerUpdate(Customer customer, bool dontTriggerBackgroundActions = false)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            if (customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return customer;
                }
            }

            bool updateNeeded = false;

            var _enabledIntegrations = await GetEnabledIntegrations();

            Dictionary<string, string> integrationErrors = new Dictionary<string, string>();
            if (!_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                if (!string.IsNullOrEmpty(customer.IntegrationErrorMessage))
                {
                    integrationErrors = JsonConvert.DeserializeObject<Dictionary<string, string>>(customer.IntegrationErrorMessage);
                }
            }

            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                {
                    try
                    {
                        var customerObj = await _tripletexServices.SyncCustomerOrSupplier(customer);
                        if (customerObj != null)
                        {
                            customer.Tripletex_Id = customerObj.id.ToString();
                            customer.Tripletex_Url = customerObj.url;
                            customer.Custom_Number = customerObj.customerNumber != 0 ? customerObj.customerNumber : customerObj.supplierNumber;
                            customer.Supplier_Number = customerObj.supplierNumber != 0 ? customerObj.supplierNumber : customerObj.customerNumber;
                            updateNeeded = true;
                        }
                        if (!string.IsNullOrEmpty(customer.Tripletex_Id))
                        {
                            if (integrationErrors.ContainsKey(Integrations.TRIPLETEX))
                            {
                                integrationErrors.Remove(Integrations.TRIPLETEX);
                                updateNeeded = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.TRIPLETEX))
                        {
                            integrationErrors[Integrations.TRIPLETEX] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.TRIPLETEX, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
                {
                    try
                    {
                        var customerObj = await _powerOfficeServices.UpdateCustomer(customer);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Id) && string.IsNullOrEmpty(customer.External_Id))
                        {
                            customer.External_Id = customerObj.Id;
                            if (customerObj.Code != null)
                            {
                                customer.Custom_Number = (int)customerObj.Code;
                                customer.Supplier_Number = customer.Custom_Number;
                            }
                            updateNeeded = true;
                        }
                        if (!string.IsNullOrEmpty(customer.External_Id))
                        {
                            if (integrationErrors.ContainsKey(Integrations.POWEROFFICE))
                            {
                                integrationErrors.Remove(Integrations.POWEROFFICE);
                                updateNeeded = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.POWEROFFICE))
                        {
                            integrationErrors[Integrations.POWEROFFICE] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.POWEROFFICE, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
                {
                    try
                    {
                        var newContactObj = await _uniMicroServices.SyncCustomerOrSupplier(customer);
                        if (newContactObj != null && newContactObj.ID > 0)
                        {
                            customer.UniMicro_Id = newContactObj.ID;
                            customer.Custom_Number = newContactObj.CustomerNumber;
                            customer.Supplier_Number = customer.Custom_Number;
                            updateNeeded = true;
                        }
                        if (customer.UniMicro_Id > 0)
                        {
                            if (integrationErrors.ContainsKey(Integrations.UNIMICRO))
                            {
                                integrationErrors.Remove(Integrations.UNIMICRO);
                                updateNeeded = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.UNIMICRO))
                        {
                            integrationErrors[Integrations.UNIMICRO] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.UNIMICRO, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }
                if (_enabledIntegrations.Contains(Integrations.FIKEN))
                {
                    try
                    {
                        var newContactObj = await _fikenServices.SyncCustomer(customer);
                        if (newContactObj != null && newContactObj.contactId > 0)
                        {
                            customer.Fiken_Id = newContactObj.contactId.ToString();
                            customer.Custom_Number = newContactObj.customerNumber;
                            customer.Supplier_Number = customer.Custom_Number;
                            updateNeeded = true;
                            if (!string.IsNullOrEmpty(customer.Fiken_Id))
                            {
                                if (integrationErrors.ContainsKey(Integrations.FIKEN)) integrationErrors.Remove(Integrations.FIKEN);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.FIKEN))
                        {
                            integrationErrors[Integrations.FIKEN] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.FIKEN, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.DUETT))
                {
                    try
                    {
                        var newContactObj = await _duettServices.SyncCustomer(customer);
                        if (newContactObj != null && newContactObj.id > 0)
                        {
                            customer.Duett_Id = newContactObj.id;
                            Int32 duettCustomerNumber = 0;
                            if (Int32.TryParse(newContactObj.customerNumber, NumberStyles.Any, CultureInfo.InvariantCulture, out duettCustomerNumber))
                            {
                                customer.Custom_Number = duettCustomerNumber;
                                customer.Supplier_Number = customer.Custom_Number;
                            }
                            updateNeeded = true;
                        }
                        if (customer.Duett_Id > 0)
                        {
                            if (integrationErrors.ContainsKey(Integrations.DUETT))
                            {
                                integrationErrors.Remove(Integrations.DUETT);
                                updateNeeded = true;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.DUETT))
                        {
                            integrationErrors[Integrations.DUETT] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.DUETT, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
                {
                    try
                    {
                        var newContactObj = await _twentyFourSevenServices.SyncCustomer(customer);
                        if (newContactObj.Id > 0)
                        {
                            customer.TwentyFour7Id = newContactObj.Id;
                            updateNeeded = true;
                            if (customer.TwentyFour7Id > 0)
                            {
                                if (integrationErrors.ContainsKey(Integrations.TWENTY_FOUR_SEVEN)) integrationErrors.Remove(Integrations.TWENTY_FOUR_SEVEN);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.TWENTY_FOUR_SEVEN))
                        {
                            integrationErrors[Integrations.TWENTY_FOUR_SEVEN] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.TWENTY_FOUR_SEVEN, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
                {
                    try
                    {
                        var shopboxCustomer = await _shopboxServices.CreateOrUpdateCustomer(customer);
                        if (shopboxCustomer != null)
                        {
                            customer.Shopbox_Id = shopboxCustomer.uid;
                            updateNeeded = true;
                            if (customer.Shopbox_Id > 0)
                            {
                                if (integrationErrors.ContainsKey(Integrations.SHOPBOX)) integrationErrors.Remove(Integrations.SHOPBOX);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.SHOPBOX))
                        {
                            integrationErrors[Integrations.SHOPBOX] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.SHOPBOX, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.OPENCART))
                {
                    try
                    {
                        var oc_Id = await _opencartServices.CreateOrUpdateCustomer(customer);
                        if (oc_Id != 0)
                        {
                            customer.Opencart_Id = oc_Id;
                            updateNeeded = true;
                            if (customer.Opencart_Id > 0)
                            {
                                if (integrationErrors.ContainsKey(Integrations.OPENCART)) integrationErrors.Remove(Integrations.OPENCART);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.OPENCART))
                        {
                            integrationErrors[Integrations.OPENCART] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.OPENCART, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
                {
                    try
                    {
                        customer = await _vismaBusinessServices.SyncCustomer(customer);
                        updateNeeded = true;
                        if (!string.IsNullOrEmpty(customer.VismaBusiness_Id))
                        {
                            if (integrationErrors.ContainsKey(Integrations.VISMA_BUSINESS)) integrationErrors.Remove(Integrations.VISMA_BUSINESS);
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.VISMA_BUSINESS))
                        {
                            integrationErrors[Integrations.VISMA_BUSINESS] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.VISMA_BUSINESS, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
                {
                    try
                    {
                        var vismaCustomer = await _vismaEAccountingServices.SyncCustomer(customer);
                        if (vismaCustomer != null && !string.IsNullOrEmpty(vismaCustomer.Id) && Guid.Empty.ToString() != vismaCustomer.Id)
                        {
                            customer.VismaBusiness_Id = vismaCustomer.Id;
                            customer.Custom_Number = CommonHelper.ParseStringToInt(vismaCustomer.CustomerNumber);
                            customer.Supplier_Number = customer.Custom_Number;
                            updateNeeded = true;
                            if (!string.IsNullOrEmpty(customer.VismaBusiness_Id))
                            {
                                if (integrationErrors.ContainsKey(Integrations.VISMA_EACCOUNTING)) integrationErrors.Remove(Integrations.VISMA_EACCOUNTING);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.VISMA_EACCOUNTING))
                        {
                            integrationErrors[Integrations.VISMA_EACCOUNTING] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.VISMA_EACCOUNTING, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.CORDEL))
                {
                    try
                    {
                        var cordelCustomer = await _cordelServices.SyncCustomer(customer);
                        if (cordelCustomer != null && cordelCustomer.CustomerNumber > 0)
                        {
                            customer.Cordel_Id = cordelCustomer.CustomerNumber;
                            updateNeeded = true;
                            if (customer.Cordel_Id > 0)
                            {
                                if (integrationErrors.ContainsKey(Integrations.CORDEL)) integrationErrors.Remove(Integrations.CORDEL);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.CORDEL))
                        {
                            integrationErrors[Integrations.CORDEL] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.CORDEL, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        await _shopifyCustomerServices.SyncCustomerToShopify(customer, false);

                        // to get updated properties from shopify!
                        var updatedCustomerObj = await _customersRepository.GetSingle(x => x.Id == customer.Id);
                        if (updatedCustomerObj != null)
                        {
                            customer.IntegrationErrorMessage = updatedCustomerObj.IntegrationErrorMessage;
                        }
                    }
                    catch (Exception ex)
                    {
                        // Since they are handled inside!
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.HUBSPOT))
                {
                    try
                    {
                        await _hubspotServices.CreateOrUpdateCompany(customer);
                        //if the syncing had gone ok, remove the error message
                        if (integrationErrors.ContainsKey(Integrations.HUBSPOT))
                        {
                            integrationErrors.Remove(Integrations.HUBSPOT);
                            updateNeeded = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.HUBSPOT))
                        {
                            integrationErrors[Integrations.HUBSPOT] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.HUBSPOT, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.AVALIA_TRANSPARENCY_APP))
                {
                    try
                    {
                        await _avaliaTransparencyServices.CreateOrUpdateSupplier(customer);
                        //if the syncing had gone ok, remove the error message
                        if (integrationErrors.ContainsKey(Integrations.AVALIA_TRANSPARENCY_APP))
                        {
                            integrationErrors.Remove(Integrations.AVALIA_TRANSPARENCY_APP);
                            updateNeeded = true;
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.AVALIA_TRANSPARENCY_APP))
                        {
                            integrationErrors[Integrations.AVALIA_TRANSPARENCY_APP] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.AVALIA_TRANSPARENCY_APP, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }
            }
            if (updateNeeded)
            {
                customer.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
                customer = await _customersRepository.Update(customer, dontTriggerBackgroundActions);
            }

            return customer;
        }

        public async Task On_CustomerPriorityUpdate(long companyId, int oldCustomerPriority, int newCustomerPriority)
        {
            Dictionary<string, string> integrationErrors = new Dictionary<string, string>();
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        string firstJobId = string.Empty;

                    }
                    catch (Exception ex)
                    {
                        // Since they are handled inside!
                        _logger.LogError(ex.ToString());
                    }
                }
            }
        }


        public async Task<CustomerAddress> On_CustomerAddressUpdate(Customer customer, CustomerAddress customerAddress, bool dontTriggerBackgroundActions = false)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            if (customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return customerAddress;
                }
            }

            Dictionary<string, string> integrationErrors = new Dictionary<string, string>();
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (!_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                if (!string.IsNullOrEmpty(customer.IntegrationErrorMessage))
                {
                    integrationErrors = JsonConvert.DeserializeObject<Dictionary<string, string>>(customer.IntegrationErrorMessage);
                }
            }

            bool updateNeeded = false;

            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                {
                    try
                    {
                        //sync to tripletex
                        updateNeeded = true;
                        var customerObj = await _tripletexServices.SyncCustomerOrSupplier(customer);
                        if (customerObj != null)
                        {
                            if (string.IsNullOrEmpty(customer.Tripletex_Id))
                            {
                                customer.Tripletex_Id = customerObj.id.ToString();
                                customer.Tripletex_Url = customerObj.url;
                                customer.Custom_Number = customerObj.customerNumber != 0 ? customerObj.customerNumber : customerObj.supplierNumber;
                                customer.Supplier_Number = customerObj.supplierNumber != 0 ? customerObj.supplierNumber : customerObj.customerNumber;
                                customer = await _customersRepository.Update(customer, dontTriggerBackgroundActions);
                            }

                            if (string.IsNullOrEmpty(customerAddress.Tripletex_Id) && customerAddress.Type == Constants.CUSTOMER_VISITING_ADDRESS && customerObj.physicalAddress != null)
                            {
                                customerAddress.Tripletex_Id = customerObj.physicalAddress.id.ToString();
                                customerAddress.Tripletex_Url = customerObj.physicalAddress.url;
                                await _customerAddressRepository.Update(customerAddress, dontTriggerBackgroundActions);
                            }

                            if (string.IsNullOrEmpty(customerAddress.Tripletex_Id) && customerAddress.Type == Constants.CUSTOMER_POSTAL_ADDRESS && customerObj.postalAddress != null)
                            {
                                customerAddress.Tripletex_Id = customerObj.postalAddress.id.ToString();
                                customerAddress.Tripletex_Url = customerObj.postalAddress.url;
                                await _customerAddressRepository.Update(customerAddress, dontTriggerBackgroundActions);
                            }

                            if (customerObj.id > 0)
                            {
                                if (integrationErrors.ContainsKey(Integrations.TRIPLETEX)) integrationErrors.Remove(Integrations.TRIPLETEX);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (integrationErrors.ContainsKey(Integrations.TRIPLETEX))
                        {
                            integrationErrors[Integrations.TRIPLETEX] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.TRIPLETEX, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
                {
                    try
                    {
                        var customerObj = await _powerOfficeServices.UpdateCustomer(customer);
                        if (customer.Id > 0)
                        {
                            if (customerObj != null && !string.IsNullOrEmpty(customerObj.Id) && string.IsNullOrEmpty(customer.External_Id))
                            {
                                customer.External_Id = customerObj.Id;
                                if (customerObj.Code != null)
                                {
                                    customer.Custom_Number = (int)customerObj.Code;
                                    customer.Supplier_Number = customer.Custom_Number;
                                }
                                updateNeeded = true;
                            }
                            if (integrationErrors.ContainsKey(Integrations.POWEROFFICE)) integrationErrors.Remove(Integrations.POWEROFFICE);
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.POWEROFFICE))
                        {
                            integrationErrors[Integrations.POWEROFFICE] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.POWEROFFICE, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }
                if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
                {
                    try
                    {
                        var newCustomerObj = await _uniMicroServices.SyncCustomerOrSupplier(customer);
                        if (newCustomerObj.ID > 0)
                        {
                            updateNeeded = true;
                            if (integrationErrors.ContainsKey(Integrations.UNIMICRO)) integrationErrors.Remove(Integrations.UNIMICRO);
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.UNIMICRO))
                        {
                            integrationErrors[Integrations.UNIMICRO] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.UNIMICRO, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.FIKEN))
                {
                    //
                }
                if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
                {
                    try
                    {
                        var customerObj = await _twentyFourSevenServices.SyncCustomer(customer);
                        if (customerObj.Id > 0)
                        {
                            updateNeeded = true;
                            if (integrationErrors.ContainsKey(Integrations.TWENTY_FOUR_SEVEN)) integrationErrors.Remove(Integrations.TWENTY_FOUR_SEVEN);
                        }
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.TWENTY_FOUR_SEVEN))
                        {
                            integrationErrors[Integrations.TWENTY_FOUR_SEVEN] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.TWENTY_FOUR_SEVEN, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }

                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        await _shopifyCustomerServices.SyncCustomerToShopify(customer, false);
                    }
                    catch (Exception ex)
                    {
                        updateNeeded = true;
                        if (integrationErrors.ContainsKey(Integrations.SHOPIFY))
                        {
                            integrationErrors[Integrations.SHOPIFY] = ex.Message;
                        }
                        else
                        {
                            integrationErrors.Add(Integrations.SHOPIFY, ex.Message);
                        }
                        _logger.LogError(ex.ToString());
                    }
                }
            }
            if (updateNeeded)
            {
                customer.IntegrationErrorMessage = JsonConvert.SerializeObject(integrationErrors);
                await _customersRepository.Update(customer, dontTriggerBackgroundActions);
            }

            return customerAddress;
        }

        public async Task<CustomerAddress> On_CustomerAddressDelete(CustomerAddress customerAddress)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            var customer = await _customersRepository.GetById(customerAddress.Customer_Id);
            if (customer != null && customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return customerAddress;
                }
            }

            var _enabledIntegrations = await GetEnabledIntegrations();
            var customerObj = await _customersRepository.GetSingle(x => x.Id == customerAddress.Customer_Id);
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {

            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                if (customerObj != null)
                {
                    await _uniMicroServices.SyncCustomerOrSupplier(customerObj);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                if (customerObj != null)
                {
                    await _uniMicroServices.SyncCustomerOrSupplier(customerObj);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                if (customerObj != null)
                {
                    var newAddressObj = await _duettServices.SyncCustomer(customerObj);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                // await _shopifyCustomerServices.DeleteCustomerAddress(customerAddress);
            }
            return customerAddress;
        }

        public async Task<Customer> On_CustomerDelete(Customer customer)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            if (customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return customer;
                }
            }

            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.DeleteCustomer(customer);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteCustomer(customer);
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                await _uniMicroServices.DeleteCustomerOrSupplier(customer);
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                await _twentyFourSevenServices.DeleteCustomer(new List<Customer>() { customer });
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                _duettServices.DeleteCustomer(customer);
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                if (customer.Shopbox_Id != null)
                {
                    await _shopboxServices.DeleteCustomer((int)customer.Shopbox_Id);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                if (customer.Opencart_Id != null)
                {
                    await _opencartServices.DeleteCustomer((int)customer.Opencart_Id);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
            {
                //
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                if (!string.IsNullOrEmpty(customer.VismaBusiness_Id) && Guid.Empty.ToString() != customer.VismaBusiness_Id)
                {
                    await _vismaEAccountingServices.DeleteCustomer(customer);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                if (customer.ShopifyId != null)
                {
                    await _shopifyCustomerServices.SyncCustomerToShopify(customer, true);
                }
            }

            return customer;
        }

        public async Task<List<Customer>> On_CustomerDelete(List<Customer> customers)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();

            List<Customer> deletableCustomers = new List<DAL.Models.Customer>();
            foreach (var item in customers)
            {
                bool dontAdd = false;
                if (item.Priority != null)
                {
                    var customerPriority = await _customerPriorityRepository.GetById((int)item.Priority);
                    if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                    {
                        dontAdd = true;
                    }
                    if (!dontAdd)
                    {
                        deletableCustomers.Add(item);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                foreach (var customer in deletableCustomers)
                {
                    await _tripletexServices.DeleteCustomer(customer);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteCustomers(deletableCustomers);
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                foreach (var customer in deletableCustomers)
                {
                    await _uniMicroServices.DeleteCustomerOrSupplier(customer);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                foreach (var customer in deletableCustomers)
                {
                    _duettServices.DeleteCustomer(customer);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                await _twentyFourSevenServices.DeleteCustomer(deletableCustomers);
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                foreach (var customer in deletableCustomers)
                {
                    if (customer.Shopbox_Id != null)
                    {
                        await _shopboxServices.DeleteCustomer((int)customer.Shopbox_Id);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                foreach (var customer in deletableCustomers)
                {
                    if (customer.Opencart_Id != null)
                    {
                        await _opencartServices.DeleteCustomer((int)customer.Opencart_Id);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
            {
                //
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                foreach (var customer in deletableCustomers)
                {
                    if (!string.IsNullOrEmpty(customer.VismaBusiness_Id) && Guid.Empty.ToString() != customer.VismaBusiness_Id)
                    {
                        await _vismaEAccountingServices.DeleteCustomer(customer);
                    }
                }
            }

            return customers;
        }

        #endregion


        #region Project

        public async Task<Project> On_ProjectCreate(Project project)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var newProjectObj = await _tripletexServices.SyncProject(project);
                if (newProjectObj != null)
                {
                    project.Tripletex_Id = newProjectObj.id.ToString();
                    project.Tripletex_Url = newProjectObj.url;
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {

            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var newProjectObj = await _uniMicroServices.SyncProject(project);
                if (newProjectObj != null && newProjectObj.ID > 0)
                {
                   project.UniMicro_Id = newProjectObj.ID;
                   await _projectsRepository.Update(project);
                }
            }
            return project;
        }

        public async Task<Project> On_ProjectUpdate(Project project)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var newProjectObj = await _tripletexServices.SyncProject(project);
                if (newProjectObj != null && string.IsNullOrEmpty(project.Tripletex_Id))
                {
                    project.Tripletex_Id = newProjectObj.id.ToString();
                    project.Tripletex_Url = newProjectObj.url;
                    await _projectsRepository.Update(project);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {

            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var newProjectObj = await _uniMicroServices.SyncProject(project);
                if (newProjectObj != null && newProjectObj.ID > 0)
                {
                    project.UniMicro_Id = newProjectObj.ID;
                    await _projectsRepository.Update(project);
                }
            }
            return project;
        }

        public async Task<Project> On_ProjectDelete(Project project)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.DeleteProject(project);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {

            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                //await _uniMicroServices.DeleteProject(project);
            }
            return project;
        }

        public async Task<List<Project>> On_ProjectDelete(List<Project> projects)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                foreach (var project in projects)
                {
                    await _tripletexServices.DeleteProject(project);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                //foreach (var project in projects)
                //{
                //    await _uniMicroServices.DeleteProject(project);
                //}
            }
            return projects;
        }

        #endregion Project


        #region Contact

        public async Task<Contact> On_ContactCreate(Contact contact)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            var customer = await _customersRepository.GetById(contact.Customer_Id);
            if (customer != null && customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return contact;
                }
            }

            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var newContactObj = await _tripletexServices.SyncContact(contact);
                if (newContactObj != null)
                {
                    contact.Tripletex_Id = newContactObj.id.ToString();
                    contact.Tripletex_Url = newContactObj.url;
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var contactId = await _powerOfficeServices.CreateOrUpdateContactPerson(contact);
                if (contactId != null && contact.PowerOffice_Id == null)
                {
                    contact.PowerOffice_Id = contactId;
                }
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                if (customerObj != null)
                {
                    var newContactObj = await _uniMicroServices.SyncCustomerOrSupplier(customerObj);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.FIKEN))
            {
                var contactId = await _fikenServices.SyncContact(contact);
                if (!string.IsNullOrEmpty(contactId))
                {
                    contact.Fiken_Id = contactId;
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                contact = await _vismaLakksServices.SyncContact(contact);
            }

            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                if (customerObj != null)
                {
                    var newContactObj = await _duettServices.SyncCustomer(customerObj);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                await _shopifyCustomerServices.SyncAContactToShopify(contact, false);
            }

            if(_enabledIntegrations.Contains(Integrations.HUBSPOT))
            {
                await _hubspotServices.CreateOrUpdateContact(contact);
            }
            return contact;
        }

        public async Task<Contact> On_ContactUpdate(Contact contact)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            var customer = await _customersRepository.GetById(contact.Customer_Id);
            if (customer != null && customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return contact;
                }
            }

            var _enabledIntegrations = await GetEnabledIntegrations();
            bool updateNeeded = false;
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var contactObj = await _tripletexServices.SyncContact(contact);
                if (contactObj != null && string.IsNullOrEmpty(contact.Tripletex_Id))
                {
                    contact.Tripletex_Id = contactObj.id.ToString();
                    contact.Tripletex_Url = contactObj.url;
                    updateNeeded = true;
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var contactId = await _powerOfficeServices.CreateOrUpdateContactPerson(contact);
                if (contactId != null && contact.PowerOffice_Id == null)
                {
                    contact.PowerOffice_Id = contactId;
                    updateNeeded = true;
                }
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                if (customerObj != null)
                {
                    var newContactObj = await _uniMicroServices.SyncCustomerOrSupplier(customerObj);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.FIKEN))
            {
                var contactId = await _fikenServices.SyncContact(contact);
                if (!string.IsNullOrEmpty(contactId))
                {
                    updateNeeded = true;
                    contact.Fiken_Id = contactId;
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                contact = await _vismaLakksServices.SyncContact(contact);
            }

            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                var newContactObj = await _duettServices.SyncCustomer(customerObj);
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                await _shopifyCustomerServices.SyncAContactToShopify(contact, false);
            }

            if (_enabledIntegrations.Contains(Integrations.HUBSPOT))
            {
                await _hubspotServices.CreateOrUpdateContact(contact);
            }

            if (updateNeeded)
            {
                contact = await _contactsRepository.Update(contact);
            }

            return contact;
        }

        public async Task<Contact> On_ContactDelete(Contact contact)
        {
            //#23364 - if the "Dont sync to ERP" flag is true, then dont sync it to any ERP
            var customer = await _customersRepository.GetById(contact.Customer_Id);
            if (customer != null && customer.Priority != null)
            {
                var customerPriority = await _customerPriorityRepository.GetById((int)customer.Priority);
                if (customerPriority != null && customerPriority.Dont_Sync_To_Erp != null && (bool)customerPriority.Dont_Sync_To_Erp)
                {
                    //if this flag is true, then dont sync the customer
                    return contact;
                }
            }

            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.DeleteContact(contact);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteContactPerson(contact);
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                if (customerObj != null)
                {
                    var newContactObj = await _uniMicroServices.SyncCustomerOrSupplier(customerObj);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var customerObj = await _customersRepository.GetSingle(x => x.Id == contact.Customer_Id);
                if (customerObj != null)
                {
                    var contactObj = await _duettServices.SyncCustomer(customerObj);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                // there is no endpoint provided in the documentation link
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                await _shopifyCustomerServices.SyncAContactToShopify(contact, true);
            }
            return contact;
        }

        #endregion

        #region Product

        public async Task<Product> On_ProductCreate(Product product)
        {

            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var newTripletexProductId = await _tripletexServices.SyncProduct(product);
                if (newTripletexProductId != null)
                {
                    product.Tripletex_Id = newTripletexProductId.Product.id.ToString();
                    product.Tripletex_Url = newTripletexProductId.Product.url;
                    product.Tripletex_ElNumber = newTripletexProductId.Product.elNumber;
                    if (newTripletexProductId.Supplier != null)
                    {
                        product.Tripletex_Supplier_Id = newTripletexProductId.Supplier.id.ToString();
                        product.Tripletex_Supplier_Url = newTripletexProductId.Supplier.url;
                    }
                    product = await _productsRepository.Update(product);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var newProductId = await _powerOfficeServices.CreateProduct(product);
                if (newProductId != null)
                {
                    product.External_Id = newProductId.Id.ToString();
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var uniMicroProduct = await _uniMicroServices.SyncProduct(product);
                if (uniMicroProduct != null && uniMicroProduct.ID > 0)
                {
                    product.UniMicro_Id = uniMicroProduct.ID;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.FIKEN))
            {
                var productId = await _fikenServices.SyncProduct(product);
                if (!string.IsNullOrEmpty(productId))
                {
                    product.Fiken_Id = productId;
                    product = await _productsRepository.Update(product);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var duettProduct = await _duettServices.SyncProduct(product);
                if (duettProduct != null && duettProduct.id > 0)
                {
                    product.Duett_Id = duettProduct.id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                var tsProduct = await _twentyFourSevenServices.SyncProduct(product);
                if (tsProduct != null)
                {
                    product.TwentyFour7Id = tsProduct.Id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                if (product.SyncToShopbox != null && (bool)product.SyncToShopbox)
                {
                    var shopboxProduct = await _shopboxServices.CreateOrUpdateProduct(product);
                    if (shopboxProduct != null)
                    {
                        product.Shopbox_Id = shopboxProduct.uid;
                        if (shopboxProduct.tstamp != 0) product.LastModifiedFromSB = CommonHelper.UnixTimeStampToDateTime(shopboxProduct.tstamp);
                        product = await _productsRepository.Update(product);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                if (product.SyncToOpencart != null && (bool)product.SyncToOpencart)
                {
                    var ocProduct = await _opencartServices.CreateOrUpdateProduct(product);
                    if (ocProduct != null)
                    {
                        product.Opencart_Id = ocProduct.id;
                        if (ocProduct.date_modified != null) product.LastModifiedFromOC = (DateTime)ocProduct.date_modified;
                        product = await _productsRepository.Update(product);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                var vismaProduct = await _vismaEAccountingServices.SyncProduct(product);
                if (vismaProduct != null && !string.IsNullOrEmpty(vismaProduct.Id) && Guid.Empty.ToString() != vismaProduct.Id)
                {
                    product.VismaBusiness_Id = vismaProduct.Id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                var dbName = _authServices.GetDbName();
                Tenant tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);

                await _shopifyProductServices.AddOrUpdateProduct(tenantObj.Name, product, false);
            }

            //sync to hubspot
            if (_enabledIntegrations.Contains(Integrations.HUBSPOT))
            {
                await _hubspotServices.CreateOrUpdateProduct(product);
            }

            return product;
        }

        public async Task<Product> On_ProductUpdate(Product product)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            bool updateNeeded = false;
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                //sync to tripletex
                var tripletexProductObj = await _tripletexServices.SyncProduct(product);
                if (tripletexProductObj != null && string.IsNullOrEmpty(product.Tripletex_Id))
                {
                    product.Tripletex_Id = tripletexProductObj.Product.id.ToString();
                    product.Tripletex_Url = tripletexProductObj.Product.url;
                    product.Tripletex_ElNumber = tripletexProductObj.Product.elNumber;
                    if (tripletexProductObj.Supplier != null)
                    {
                        product.Tripletex_Supplier_Id = tripletexProductObj.Supplier.id.ToString();
                        product.Tripletex_Supplier_Url = tripletexProductObj.Supplier.url;
                    }
                    product = await _productsRepository.Update(product);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var productObj = await _powerOfficeServices.UpdateProduct(product);
                if (productObj != null && string.IsNullOrEmpty(product.External_Id))
                {
                    product.External_Id = productObj.Id.ToString();
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var uniMicroProduct = await _uniMicroServices.SyncProduct(product);
                if (uniMicroProduct != null)
                {
                    product.UniMicro_Id = uniMicroProduct.ID;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.FIKEN))
            {
                var productId = await _fikenServices.SyncProduct(product);
                if (string.IsNullOrEmpty(product.Fiken_Id) && !string.IsNullOrEmpty(productId))
                {
                    product.Fiken_Id = productId;
                    product = await _productsRepository.Update(product);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var duettProduct = await _duettServices.SyncProduct(product);
                if (duettProduct != null && duettProduct.id > 0 && (product.Duett_Id == null || product.Duett_Id == 0))
                {
                    product.Duett_Id = duettProduct.id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                var tsProduct = await _twentyFourSevenServices.SyncProduct(product);
                if (tsProduct != null && (product.TwentyFour7Id == null || product.TwentyFour7Id == 0))
                {
                    product.TwentyFour7Id = tsProduct.Id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                if (product.SyncToShopbox != null && (bool)product.SyncToShopbox)
                {
                    var shopboxProduct = await _shopboxServices.CreateOrUpdateProduct(product);
                    if (shopboxProduct != null)
                    {
                        product.Shopbox_Id = shopboxProduct.uid;
                        if (shopboxProduct.tstamp != 0) product.LastModifiedFromSB = CommonHelper.UnixTimeStampToDateTime(shopboxProduct.tstamp);
                        product = await _productsRepository.Update(product);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                if (product.SyncToOpencart != null && (bool)product.SyncToOpencart)
                {
                    var ocProduct = await _opencartServices.CreateOrUpdateProduct(product);
                    if (ocProduct != null)
                    {
                        product.Opencart_Id = ocProduct.id;
                        if (ocProduct.date_modified != null) product.LastModifiedFromOC = (DateTime)ocProduct.date_modified;
                        product = await _productsRepository.Update(product);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                var vismaProduct = await _vismaEAccountingServices.SyncProduct(product);
                if (vismaProduct != null && !string.IsNullOrEmpty(vismaProduct.Id) && Guid.Empty.ToString() != vismaProduct.Id)
                {
                    product.VismaBusiness_Id = vismaProduct.Id;
                    product = await _productsRepository.Update(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                var dbName = _authServices.GetDbName();
                Tenant tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);

                await _shopifyProductServices.AddOrUpdateProduct(tenantObj.Name, product, false);
            }

            //sync to hubspot
            if (_enabledIntegrations.Contains(Integrations.HUBSPOT))
            {
                await _hubspotServices.CreateOrUpdateProduct(product);
            }

            return product;
        }

        public async Task<bool> On_ProductSalePriceUpdate(List<int> productIds)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                var dbName = _authServices.GetDbName();
                var batchedProductIds = productIds.Select((id, index) => new { id, index }).GroupBy(x => x.index / 100).Select(g => g.Select(x => x.id).ToList()).ToList();
                IShopifyFixedPriceFromDiscountMatrixHangfireServices _shopifyFixedPriceServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);
                foreach (var batch in batchedProductIds)
                {
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => _shopifyFixedPriceServices.AddOrUpdateProductsToCatalog(dbName, batch)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
            }
            return true;
        }

        public async Task<bool> On_ProductUpdateAndSyncFixedPrice(List<int> productIds)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {

                var products = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
                if (products != null)
                {
                    var dbName = _authServices.GetDbName();
                    Tenant tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);
                    foreach (var product in products)
                    {
                        await _shopifyProductServices.AddOrUpdateProduct(tenantObj.Name, product, false);
                    }

                    var batchedProductIds = productIds.Select((id, index) => new { id, index }).GroupBy(x => x.index / 100).Select(g => g.Select(x => x.id).ToList()).ToList();
                    IShopifyFixedPriceFromDiscountMatrixHangfireServices _shopifyFixedPriceServices = new ShopifyFixedPriceFromDiscountMatrixHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger);
                    foreach (var batch in batchedProductIds)
                    {
                        new Hangfire.BackgroundJobClient().Create(
                            Hangfire.Common.Job.FromExpression(() => _shopifyFixedPriceServices.AddOrUpdateProductsToCatalog(dbName, batch)),
                            new Hangfire.States.EnqueuedState("critical")
                        );
                    }


                }

            }
            return true;
        }

        public async Task<Product> On_ProductDelete(Product product)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.DeleteProduct(product);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteProduct(product);
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                await _uniMicroServices.DeleteProduct(product);
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                if (product.Shopbox_Id != null && product.Shopbox_Id != 0 && product.SyncToShopbox != null && (bool)product.SyncToShopbox)
                {
                    await _shopboxServices.DeleteProduct((int)product.Shopbox_Id);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                if (product.Opencart_Id != null && product.Opencart_Id != 0 && product.SyncToOpencart != null && (bool)product.SyncToOpencart)
                {
                    await _opencartServices.DeleteProduct((int)product.Opencart_Id);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                if (!string.IsNullOrEmpty(product.VismaBusiness_Id) && Guid.Empty.ToString() != product.VismaBusiness_Id)
                {
                    await _vismaEAccountingServices.DeleteProduct(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                if (product.ShopifyId != null && product.ShopifyId != 0)
                {
                    await _shopifyProductServices.DeleteProduct(product.ShopifyId ?? 0);
                }
            }


            return product;
        }

        public async Task<List<Product>> On_ProductDelete(List<Product> products)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                foreach (var product in products)
                {
                    await _tripletexServices.DeleteProduct(product);
                }
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteProducts(products);
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                foreach (var product in products)
                {
                    await _uniMicroServices.DeleteProduct(product);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                foreach (var product in products)
                {
                    if (product.Shopbox_Id != null && product.Shopbox_Id != 0 && product.SyncToShopbox != null && (bool)product.SyncToShopbox)
                    {
                        await _shopboxServices.DeleteProduct((int)product.Shopbox_Id);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                foreach (var product in products)
                {
                    if (product.Opencart_Id != null && product.Opencart_Id != 0 && product.SyncToOpencart != null && (bool)product.SyncToOpencart)
                    {
                        await _opencartServices.DeleteProduct((int)product.Opencart_Id);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
            {
                foreach (var product in products)
                {
                    if (!string.IsNullOrEmpty(product.VismaBusiness_Id) && Guid.Empty.ToString() != product.VismaBusiness_Id)
                    {
                        await _vismaEAccountingServices.DeleteProduct(product);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                foreach (var product in products)
                {
                    if (product.ShopifyId != null && product.ShopifyId != 0)
                    {
                        await _shopifyProductServices.DeleteProduct(product.ShopifyId ?? 0);
                    }
                }
            }

            return products;
        }

        public async Task<bool> On_ProductImport(List<Product> product)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                await _shopboxServices.OnProduct_ImportShopBox(product);
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                await _opencartServices.OnProduct_ImportOpencart(product);
            }

            return true;
        }

        public async Task<bool> OnStock_Update(DTO_ProductSimplifiedManageReturnAndTakeOut product, int whsIdToSyncWithSb, int whsIdToSyncWithOc)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX) && whsIdToSyncWithSb > 0)
            {
                await _shopboxServices.OnStock_UpdateShopBox(product, whsIdToSyncWithSb);
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART) && whsIdToSyncWithOc > 0 )
            {
                await _opencartServices.OnStock_UpdateOpencart(product, whsIdToSyncWithOc);
            }

            if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
            {
                var userId = _authServices.GetUserId();
                var dbName = _authServices.GetDbName();
                var cache = _redisConnectionManager.GetDatabase();

                string redisJobKey = $"stock:shopify:job:scheduled:{dbName}:{userId}";
                string redisListKey = $"stock:shopify:productIds:{dbName}:{userId}";

                await cache.ListRightPushAsync(redisListKey, product.Id.ToString());

                if (!await cache.KeyExistsAsync(redisJobKey))
                {
                    // Pass tenant/user identifiers to job
                    Hangfire.BackgroundJob.Schedule(() => _shopifyStockServices.GetProductFromRedisAndUpdateStockOnShopify(dbName, userId), TimeSpan.FromMinutes(5));
                    await cache.StringSetAsync(redisJobKey, "1", TimeSpan.FromMinutes(5));
                }
            }

            return true;
        }

        #endregion

        #region ProductCategory
        public async Task<ProductCategory> On_ProductCategoryCreate(ProductCategory productCategory)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                var shopboxProductCategory = await _shopboxServices.CreateOrUpdateCategory(productCategory);
                if (shopboxProductCategory != null)
                {
                    productCategory.Shopbox_Id = shopboxProductCategory.uid;
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                var ocProductCategory = await _opencartServices.CreateOrUpdateCategory(productCategory);
                if (ocProductCategory > 0)
                {
                    productCategory.Opencart_Id = ocProductCategory;
                }
            }

            return productCategory;
        }

        public async Task<ProductCategory> On_ProductCategoryUpdate(ProductCategory productCategory)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            bool updateNeeded = false;

            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                var shopboxProductCategory = await _shopboxServices.CreateOrUpdateCategory(productCategory);
                if (shopboxProductCategory != null)
                {
                    productCategory.Shopbox_Id = shopboxProductCategory.uid;
                    updateNeeded = true;
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                var ocProductCategory = await _opencartServices.CreateOrUpdateCategory(productCategory);
                if (ocProductCategory > 0)
                {
                    productCategory.Opencart_Id = ocProductCategory;
                    updateNeeded = true;
                }
            }

            if (updateNeeded)
            {
                productCategory = await _productCategoryRepository.Update(productCategory);
            }

            return productCategory;
        }

        public async Task<ProductCategory> On_ProductCategoryDelete(ProductCategory productCategory)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                await _shopboxServices.DeleteCategory((int)productCategory.Shopbox_Id);
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                await _opencartServices.DeleteCategory((int)productCategory.Opencart_Id);
            }

            return productCategory;
        }

        public async Task<List<ProductCategory>> On_ProductCategoryDelete(List<ProductCategory> productCategories)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.SHOPBOX))
            {
                foreach (var category in productCategories)
                {
                    await _shopboxServices.DeleteCategory((int)category.Shopbox_Id);
                }
            }

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                foreach (var category in productCategories)
                {
                    await _opencartServices.DeleteCategory((int)category.Opencart_Id);
                }
            }

            return productCategories;
        }
        #endregion

        #region ProductGroup
        public async Task<ProductGroup> On_ProductGroupCreate(ProductGroup productGroup)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                var ocProductCategory = await _opencartServices.CreateOrUpdateGroupAsCategory(productGroup);
                if (ocProductCategory > 0)
                {
                    productGroup.OpencartId = ocProductCategory;
                }
            }

            return productGroup;
        }

        public async Task<ProductGroup> On_ProductGroupCategoryUpdate(ProductGroup productGroup)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            bool updateNeeded = false;

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                var ocProductCategory = await _opencartServices.CreateOrUpdateGroupAsCategory(productGroup);
                if (ocProductCategory > 0)
                {
                    productGroup.OpencartId = ocProductCategory;
                    updateNeeded = true;
                }
            }

            if (updateNeeded)
            {
                productGroup = await _productGroupRepository.Update(productGroup);
            }

            return productGroup;
        }

        public async Task<ProductGroup> On_ProductGroupCategoryDelete(ProductGroup productGroup)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                await _opencartServices.DeleteCategory((int)productGroup.OpencartId);
            }

            return productGroup;
        }

        public async Task<List<ProductGroup>> On_ProductGroupCategoryDelete(List<ProductGroup> productGroups)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();

            if (_enabledIntegrations.Contains(Integrations.OPENCART))
            {
                foreach (var category in productGroups)
                {
                    await _opencartServices.DeleteCategory((int)category.OpencartId);
                }
            }

            return productGroups;
        }
        #endregion

        #region Order
        public async Task<Order> On_OrderCreate(Order order, bool syncManually = false)
        {
            if(order == null)
            {
                return order;
            }
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.SyncProjectFromOrder(order);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                //for Urdal sync the orders as project to PO
                var poId = await _powerOfficeServices.CreateOrUpdateProject(order);
                if (!string.IsNullOrEmpty(poId))
                {
                    order.PowerOfficeId = poId;
                }
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var newProjectObj = await _uniMicroServices.SyncProjectFromOrder(order);
                if (newProjectObj != null && newProjectObj.ID > 0)
                {
                    order.UniMicro_Id = newProjectObj.ID;
                    await _ordersRepository.Update(order);
                }
                
                var newOrderObj = await _uniMicroServices.SyncOrderFromOrder(order);
                if (newOrderObj != null && newOrderObj.ID > 0)
                {
                    order.UniMicro_OrderId = newOrderObj.ID;
                    await _ordersRepository.Update(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.CORDEL))
            {
                var cordelOrder = await _cordelServices.SyncOrder(order);
                if (cordelOrder != null && cordelOrder.OrderNumber > 0)
                {
                    order.Cordel_Id = cordelOrder.OrderNumber;
                    await _ordersRepository.Update(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                // Make sure that we can write to the live, then enable this!
                var vismaOrder = await _vismaLakksServices.SyncOrder(order, syncManually);
                if (vismaOrder != null && vismaOrder.OrderNo > 0)
                {
                    order.VismaBusiness_Id = vismaOrder.OrderNo.ToString();
                    order = await _ordersRepository.Update(order);
                }

                //sync order lines
                if (!string.IsNullOrEmpty(order.VismaBusiness_Id) && (order.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED || order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED))
                {
                    // sync order lines
                    await _vismaLakksServices.SyncOrderLines(order);
                }
            }
            if(_enabledIntegrations.Contains(Integrations.DUETT))
            {
                await _duettServices.SyncOrder(order);
            }

            return order;
        }

        public async Task<Order> On_OrderUpdate(Order order, bool syncManually = false)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.SyncProjectFromOrder(order);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var poId = await _powerOfficeServices.CreateOrUpdateProject(order);
                if (string.IsNullOrEmpty(order.PowerOfficeId) && !string.IsNullOrEmpty(poId))
                {
                    order.PowerOfficeId = poId;
                    await _ordersRepository.Update(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var newProjectObj = await _uniMicroServices.SyncProjectFromOrder(order);
                if (newProjectObj != null && newProjectObj.ID > 0)
                {
                    order.UniMicro_Id = newProjectObj.ID;
                    await _ordersRepository.Update(order);
                }
                
                var newOrderObj = await _uniMicroServices.SyncOrderFromOrder(order);
                if (newOrderObj != null && newOrderObj.ID > 0)
                {
                    order.UniMicro_OrderId = newOrderObj.ID;
                    await _ordersRepository.Update(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.CORDEL))
            {
                var cordelOrder = await _cordelServices.SyncOrder(order);
                if (cordelOrder != null && cordelOrder.OrderNumber > 0)
                {
                    order.Cordel_Id = cordelOrder.OrderNumber;
                    await _ordersRepository.Update(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                // Make sure that we can write to the live, then enable this!
                var vismaOrder = await _vismaLakksServices.SyncOrder(order, syncManually);
                if (vismaOrder != null && vismaOrder.OrderNo > 0)
                {
                    order.VismaBusiness_Id = vismaOrder.OrderNo.ToString();
                    await _ordersRepository.Update(order);
                }

                if (!string.IsNullOrEmpty(order.VismaBusiness_Id) && (order.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED || order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED))
                {
                    // sync order lines
                    await _vismaLakksServices.SyncOrderLines(order);
                }
            }
            
            if(_enabledIntegrations.Contains(Integrations.DUETT))
            {
                await _duettServices.SyncOrder(order);
            }

            return order;
        }

        public async Task<Order> On_OrderDelete(Order order)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                await _tripletexServices.DeleteProjectForOrder(order);
            }

            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.DeleteProject(order);
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                await _uniMicroServices.DeleteProject(new Project() { UniMicro_Id = order.UniMicro_Id });
            }

            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                await _duettServices.DeleteOrder(order);
            }

            return order;
        }

        public async Task<List<Order>> On_OrderDelete(List<Order> orders)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                //     
            }
            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                foreach (var order in orders)
                {
                    await _powerOfficeServices.DeleteProject(order);
                }
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                foreach (var order in orders)
                {
                    await _uniMicroServices.DeleteProject(new Project() { UniMicro_Id = order.UniMicro_Id });
                }
            }
            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                foreach (var order in orders)
                {
                    await _duettServices.DeleteOrder(order);
                }
            }
            return orders;
        }
        #endregion

        #region OrderMaterial

        public async Task SyncOrderProducts(Order order)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                //var orderObj = await _ordersRepository.GetById(orderId);
                //if (orderObj != null && !string.IsNullOrEmpty(orderObj.Tripletex_Id))
                //{
                //    TripletexEntity tripletexEntity = new TripletexEntity();
                //    int id = 0;
                //    if (int.TryParse(orderObj.Tripletex_Id, out id))
                //    {
                //        tripletexEntity.id = id;
                //        tripletexEntity.url = orderObj.Tripletex_Url;
                //        _tripletexServices.syncOrderProducts(tripletexEntity, items);
                //    }
                //}
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_LAKKS))
            {
                // Make sure that we can write to the live, then enable this!
                if (!string.IsNullOrEmpty(order.VismaBusiness_Id) && (order.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED || order.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED))
                {
                    // sync order lines
                    await _vismaLakksServices.SyncOrderLines(order);
                }
            }

            if(_enabledIntegrations.Contains(Integrations.DUETT))
            {
                await _duettServices.SyncOrder(order);
            }
        }

        #endregion

        #region Equipment
        public async Task MakeSureEquipmentExtraDimension(Equipment equipment)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.POWEROFFICE))
            {
                await _powerOfficeServices.MakSureCustomDimensionExists(equipment, null);
            }
        }
        #endregion

        #region Invoice

        public async Task<int> GetLastInvoiceNumberFromERP()
        {
            int lastInvoiceNumber = 0;

            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                lastInvoiceNumber = await _tripletexServices.GetLastInvoiceNumber();
            }
            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                lastInvoiceNumber = await _twentyFourSevenServices.GetLastInvoiceNumber();
            }
            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                // lastInvoiceNumber = await _uniMicroServices.GetLastInvoiceNumber();
            }
            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                int numStarts_fromDB = 0;
                var allRecords = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModel>();
                if (allRecords != null && allRecords.Any())
                {
                    numStarts_fromDB = allRecords.Max(x => x.Number ?? 0);
                }
                lastInvoiceNumber = await _powerOfficeServices.GetLastInvoiceNumber(numStarts_fromDB);
            }

            return lastInvoiceNumber;
        }

        public async Task<Invoice> SyncInvoice(Invoice invoice)
        {
            string alreadySyncedMessage = "The invoice is already synced to ERP";
            string actionNotAllowedErrorMessage = "Action not allowed! Invoices found that are not in sync with Accounting system. They need to be synced first.";
            try
            {
                var _enabledIntegrations = await GetEnabledIntegrations();
                if (invoice.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    var invoiceItems = await _invoiceItemsRepository.GetMultiple(x => x.Invoice_Id == invoice.Id && (x.Parent_Row == null || x.Parent_Row == 0));
                    if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                    {
                        if (!string.IsNullOrEmpty(invoice.Tripletex_Id))
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && string.IsNullOrEmpty(x.Tripletex_Id));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        //sync to tripletex
                        invoice = await _tripletexServices.SyncInvoice(invoice, invoiceItems);
                    }

                    if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
                    {
                        if (!string.IsNullOrEmpty(invoice.External_Id))
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && string.IsNullOrEmpty(x.External_Id));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        invoice = await _powerOfficeServices.SyncInvoice(invoice, invoiceItems);
                    }

                    if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
                    {
                        if (invoice.UniMicro_Id != 0)
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && x.UniMicro_Id == 0);
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        invoice = await _uniMicroServices.SyncInvoice(invoice, invoiceItems);
                    }

                    if (_enabledIntegrations.Contains(Integrations.FIKEN))
                    {
                        if (!string.IsNullOrEmpty(invoice.Fiken_Id))
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && string.IsNullOrEmpty(x.Fiken_Id));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        invoice = await _fikenServices.SyncInvoice(invoice, invoiceItems);
                    }

                    if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
                    {
                        if (!string.IsNullOrEmpty(invoice.VismaBusiness_Id))
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && string.IsNullOrEmpty(x.VismaBusiness_Id));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }


                        invoice = await _vismaBusinessServices.SyncInvoiceBatch(invoice);
                    }

                    if (_enabledIntegrations.Contains(Integrations.VISMA))
                    {
                        invoice = await _vismaServices.Export(invoice, invoiceItems);
                    }

                    if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
                    {
                        if (invoice.TwentyFour7Id != null && invoice.TwentyFour7Id != 0)
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && (x.TwentyFour7Id == null || x.TwentyFour7Id == 0));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        invoice = await _twentyFourSevenServices.SyncInvoice(invoice, invoiceItems);
                    }

                    if (_enabledIntegrations.Contains(Integrations.DUETT))
                    {
                        if (invoice.Duett_Voucher_Id != null && invoice.Duett_Voucher_Id != 0)
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && (x.Duett_Voucher_Id == null || x.Duett_Voucher_Id == 0));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }
                        invoice = await _duettServices.SyncVoucher(invoice);
                    }

                    if (_enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING))
                    {
                        if (!string.IsNullOrEmpty(invoice.VismaBusiness_Id))
                        {
                            throw new Exception(alreadySyncedMessage);
                        }
                        var invoicesCount = await _invoicesRepository.GetTotalCount(x => x.Id != invoice.Id && x.Number != null && x.Number > 0 && x.Number < invoice.Number && string.IsNullOrEmpty(x.VismaBusiness_Id));
                        if (invoicesCount > 0)
                        {
                            throw new Exception(actionNotAllowedErrorMessage);
                        }

                        invoice = await _vismaEAccountingServices.SyncInvoice(invoice, invoiceItems);
                    }
                }

                return invoice;
            }
            catch (Exception ex)
            {
                string errorMessage = ex.Message;
                if (errorMessage != alreadySyncedMessage && errorMessage != actionNotAllowedErrorMessage)
                {
                    invoice.ErrorMessage = errorMessage;
                    await _invoicesRepository.Update(invoice);

                    //add it to history as well
                    InvoiceActivity invoiceActivity = new InvoiceActivity();
                    invoiceActivity.Invoice_Id = invoice.Id;
                    invoiceActivity.Type = Constants.INVOICE_ERROR;
                    invoiceActivity.Subject = "Error";
                    invoiceActivity.Date_On = DateTime.Now;
                    invoiceActivity.ErrorMessage = errorMessage;
                    await _invoiceActivityRepository.Add(invoiceActivity);
                }
                throw;
            }
        }

        public async Task<DTO_InvoiceSimpliedModelWithErrorMessage> NotSyncedInvoiceExists()
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && string.IsNullOrEmpty(x.Tripletex_Id));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }
            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && string.IsNullOrEmpty(x.External_Id));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && x.UniMicro_Id == 0);
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }

            if (_enabledIntegrations.Contains(Integrations.FIKEN))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && string.IsNullOrEmpty(x.Fiken_Id));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA))
            {
            }

            if (_enabledIntegrations.Contains(Integrations.VISMA_BUSINESS))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && string.IsNullOrEmpty(x.VismaBusiness_Id));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && (x.TwentyFour7Id == null || x.TwentyFour7Id == 0));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }

            if (_enabledIntegrations.Contains(Integrations.DUETT))
            {
                var invoices = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimpliedModelWithErrorMessage>(x => x.Number != null && x.Number > 0 && (x.Duett_Voucher_Id == null || x.Duett_Voucher_Id == 0));
                if (invoices.Any())
                {
                    return invoices.FirstOrDefault();
                }
            }
            return null;
        }


        #endregion


        #region WorkType

        public async Task<WorkType> AddUpdateWorkTypeForIntegrations(WorkType obj)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            {
                //27.094.2024 - commenting this out since it is not needed as of now and was creating issues for Andheim

                //if (string.IsNullOrEmpty(obj.Tripletex_Id))
                //{
                //    var workType = await _tripletexServices.SyncWorktypeToTripletexActivity(obj);
                //    if (workType != null)
                //    {
                //        obj.Tripletex_Id = workType.id.ToString();
                //        obj.Tripletex_Url = workType.url;
                //    }
                //}
                //else
                //{
                //    var workType = await _tripletexServices.SyncWorktypeToTripletexActivity(obj);
                //    if (workType != null && string.IsNullOrEmpty(obj.Tripletex_Id))
                //    {
                //        obj.Tripletex_Id = workType.id.ToString();
                //        obj.Tripletex_Url = workType.url;
                //        obj = await _workTypesRepository.Update(obj);
                //    }
                //}
            }
            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                if (String.IsNullOrEmpty(obj.External_Id))
                {
                    var product = _powerOfficeServices.CreateProduct(new Product
                    {
                        IsActive = true,
                        Name = obj.Name,
                        CostPrice = obj.Price,
                        SalesPrice = obj.Sale_Price,
                        Number = obj.Number
                    });
                    if (product != null)
                    {
                        obj.External_Id = product.Id.ToString();
                    }
                }
                else
                {
                    var product = _powerOfficeServices.UpdateProduct(new Product
                    {
                        IsActive = true,
                        Name = obj.Name,
                        CostPrice = obj.Price,
                        SalesPrice = obj.Sale_Price,
                        Number = obj.Number,
                        External_Id = obj.External_Id
                    });
                    if (product != null && string.IsNullOrEmpty(obj.External_Id))
                    {
                        obj.External_Id = product.Id.ToString();
                        obj = await _workTypesRepository.Update(obj);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN))
            {
                var tsProduct = await _twentyFourSevenServices.SyncWorkTypeAsProduct(obj);
                if (tsProduct != null)
                {
                    obj.TwentyFour7Id = tsProduct.Id;

                    if (obj.Id != 0)
                    {
                        await _workTypesRepository.Update(obj);
                    }
                }
            }

            if (_enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                var tsProduct = await _uniMicroServices.SyncWorkTypeAsProduct(obj);
                if (tsProduct != null)
                {
                    obj.UniMicro_Id = tsProduct.ID;

                    if (obj.Id != 0)
                    {
                        await _workTypesRepository.Update(obj);
                    }
                }
            }
            return obj;
        }

        public async Task SyncTheApprovedHour(List<Hour> hours)
        {
            if (hours != null && hours.Any())
            {
                var _enabledIntegrations = await GetEnabledIntegrations();
                //    if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
                //    {
                //        var tripletexConfiguration = await _tripletexServices.getTripletexConfiguration();
                //        if (tripletexConfiguration != null && tripletexConfiguration.SyncApprovedHoursToTripletex == true)
                //        {
                //            foreach(var hour in hours)
                //            {
                //                if (string.IsNullOrEmpty(hour.Tripletex_Id))
                //                {
                //                    var hoursResult = await _tripletexServices.SyncTimeEntry(hour);
                //                    if (hoursResult != null)
                //                    {
                //                        hour.Tripletex_Id = hoursResult.id.ToString();
                //                        hour.Tripletex_Url = hoursResult.url;
                //                        await _hoursRepository.Update(hour);
                //                    }
                //                }
                //            }
                //        }
                //    }
                if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
                {
                    await _powerOfficeServices.SyncHoursToPowerOffice(hours);
                }

                if(_enabledIntegrations != null && _enabledIntegrations.Contains(Integrations.UNIMICRO))
                {
                    await _uniMicroServices.SyncHours(hours);
                }
            }
        }

        public async Task RemoveTheHourEntry(List<Hour> hours)
        {
            var _enabledIntegrations = await GetEnabledIntegrations();
            // if (_enabledIntegrations.Contains(Integrations.TRIPLETEX))
            // {
            //    foreach (var hour in hours)
            //    {
            //        if (!string.IsNullOrEmpty(hour.Tripletex_Id))
            //        {
            //            await _tripletexServices.DeleteTimeEntryOnNotApproved(hour);
            //            hour.Tripletex_Id = null;
            //            hour.Tripletex_Url = null;
            //            await _hoursRepository.Update(hour);
            //        }
            //    }
            // }
            if (await checkPowerofficeSyncEnabled(_enabledIntegrations))
            {
                await _powerOfficeServices.RemoveHoursFromPowerOffice(hours);
            }
        }

        #endregion


        #region Hour


        #endregion

        #region Inspection

        public async Task SyncInspectionToDigiQuip(int inspectionHistoryId, Inspection inspection, string filePath, string tenantDomain)
        {
            var enabledIntegrations = await GetEnabledIntegrations();

            if (enabledIntegrations.Contains(Integrations.DIGIQUIP))
            {
                await _digiQuipServices.CreateActionAndActionDocument(tenantDomain, inspectionHistoryId, inspection, filePath);
            }
        }

        public async Task SyncInspectionToReginn(int inspectionHistoryId, Inspection inspection, string filePath, string tenantDomain)
        {
            var enabledIntegrations = await GetEnabledIntegrations();

            if (enabledIntegrations.Contains(Integrations.REGINN))
            {
                await _reginnServices.CreateInspectionAndReport(tenantDomain, inspectionHistoryId, inspection, filePath);
            }
        }


        #endregion

        #region DiscountGroup
        public async Task SyncAllCustomerPriorityAsCatalogs()
        {
            Dictionary<string, string> errorMessages = new Dictionary<string, string>();
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        var dbName = _authServices.GetDbName();
                        Tenant tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.SHOPIFY, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }
            }
        }

        public async Task On_DiscountGroupsDiscountUpdate(List<DiscountGroup> discountGroups)
        {
            Dictionary<string, string> errorMessages = new Dictionary<string, string>();
            var _enabledIntegrations = await GetEnabledIntegrations();
            if (_enabledIntegrations != null && _enabledIntegrations.Count > 0)
            {
                if (_enabledIntegrations.Contains(Integrations.SHOPIFY))
                {
                    try
                    {
                        var dbName = _authServices.GetDbName();
                        Tenant tenantObj = await _tenantRepository.GetSingle(x => x.DBName == dbName);
                    }
                    catch (Exception ex)
                    {
                        errorMessages.Add(Integrations.SHOPIFY, ex.Message);
                        _logger.LogError(ex.ToString());
                    }
                }
            }
        }
        #endregion
    }
}