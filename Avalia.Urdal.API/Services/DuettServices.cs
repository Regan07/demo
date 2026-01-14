using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using AutoMapper;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class DuettServices : IDuettServices
    {
        private readonly IMapper _mapper;
        private readonly IDBRepository<DuettConfiguration> _duettConfiguration;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly ILoggerManager _logger;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IInvoicePdfServices _invoicePdfServices;
        private readonly IPricesCalculationServices _pricesCalculationServices;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<OrderIntegrationReference> _orderIntegrationRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<Project> _projectRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly ICurrencyServices _currencyServices;
        private readonly IConfiguration _configuration;

        private readonly string _duettApiVersion = "v2";
        private readonly string _duettApiUrl = "https://api.duett.no/";

        public DuettServices(
            IMapper mapper,
            IDBRepository<DuettConfiguration> duettConfiguration,
            IDBRepository<Contact> contactRepository,
            IDBRepository<ProductUnit> productUnitRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<Invoice> invoiceRepository,
            IDBProcedureRepository dBProcedureRepository,
            ILoggerManager logger,
            IWebHostEnvironment hostingEnvironment,
            IInvoicePdfServices invoicePdfServices,
            IPricesCalculationServices pricesCalculationServices,
            IAuthServices authServices,
            IDBRepository<Order> orderRepository,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<OrderIntegrationReference> orderIntegrationRepository,
            IDBRepository<OrderHourPricing> orderHourPricingRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<Project> projectRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            ICurrencyServices currencyServices,
            IConfiguration configuration
            )
        {
            _mapper = mapper;
            _duettConfiguration = duettConfiguration;
            _contactRepository = contactRepository;
            _productUnitRepository = productUnitRepository;
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _systemConfigurationRepository = systemConfigurationRepository;
            _currencyListRepository = currencyListRepository;
            _invoiceRepository = invoiceRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _logger = logger;
            _hostingEnvironment = hostingEnvironment;
            _invoicePdfServices = invoicePdfServices;
            _pricesCalculationServices = pricesCalculationServices;
            _authServices = authServices;
            _orderRepository = orderRepository;
            _orderProductsRepository = orderProductsRepository;
            _orderIntegrationRepository = orderIntegrationRepository;
            _orderHourPricingRepository = orderHourPricingRepository;
            _workTypesRepository = workTypesRepository;
            _productsRepository = productsRepository;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _projectRepository = projectRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _serviceContractRepository = serviceContractRepository;
            _currencyServices = currencyServices;
            _configuration = configuration;
        }

        public async Task<DuettCustomerModel> SyncCustomer(Customer customer)
        {
            string url = $"api.duett.no/Customer/{_duettApiVersion}";
            string response = string.Empty;
            var postModel = new DuettCustomerModel();
            if (customer.Duett_Id == null)
            {
                postModel = await mapDuettCustomer(new DuettCustomerModel(), customer);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = url + $"/{customer.Duett_Id}";
                var existUniMicroCustomerStr = await MakeAPIRequest("GET", $"{url}?extend=Address&extend=ContactPerson&extend=ContactInfo&extend=PaymentInfo&extend=InvoiceInfo", null);
                postModel = JsonConvert.DeserializeObject<DuettCustomerModel>(existUniMicroCustomerStr);
                if (postModel == null || postModel.id == 0) return new DuettCustomerModel();
                postModel = await mapDuettCustomer(postModel, customer);
                response = await MakeAPIRequest("PUT", url, postModel);
            }
            try
            {
                if (response == string.Empty) return new DuettCustomerModel();
                var DuettCustomer = JsonConvert.DeserializeObject<DuettCustomerModel>(response);
                if (DuettCustomer != null && DuettCustomer.id > 0)
                {

                }
                else
                {
                    throw new Exception(response);
                }
                return DuettCustomer;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during Duett syncing! Error: " + ex.Message);
            }
        }

        public async Task<DuettArtical> SyncProduct(Product product)
        {
            string url = $"api.duett.no/Article/{_duettApiVersion}";
            string response = string.Empty;
            var postModel = new DuettArtical();
            if (product.Duett_Id == null)
            {
                postModel = await mapDuettProduct(new DuettArtical(), product);
                response = await MakeAPIRequest("POST", url, postModel);
            }
            else
            {
                url = $"{url}/{product.Duett_Id}";
                var existingProduct = await MakeAPIRequest("GET", $"{url}?extend=Metadata", null);
                postModel = JsonConvert.DeserializeObject<DuettArtical>(existingProduct);
                if (postModel == null || postModel.id == 0) return new DuettArtical();
                postModel = await mapDuettProduct(postModel, product);
                response = await MakeAPIRequest("PUT", url, postModel);
            }
            try
            {
                if (response == string.Empty) return new DuettArtical();
                var DuettProduct = JsonConvert.DeserializeObject<DuettArtical>(response);
                if (DuettProduct != null && DuettProduct.id > 0)
                {

                }
                else
                {
                    throw new Exception(response);
                }
                return DuettProduct;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during Duett syncing! Error: " + ex.Message);
            }

        }

        #region  Sync Order

        // Creates or updates an order in Duett. Mirrors SyncProduct pattern and uses MapDuettOrder for payload mapping.
        public async Task<DuettOrderModel> SyncOrder(Order order, bool isFinancialUpdate = false)
        {
            if(order == null)
            {
                return null;
            }
            var duettConfiguration = await getDuettConfiguration();

            //check if CreateOrdersInsteadOfInvoices is enabled, only then proceed
            if (!duettConfiguration.CreateOrdersInsteadOfInvoices.HasValue || !duettConfiguration.CreateOrdersInsteadOfInvoices.Value)
            {
                return null;
            }

            // Determine if this update should be considered financial based on config and order status
            bool financialUpdate = false;
            if (duettConfiguration.StatusToSyncFinancialData.HasValue && duettConfiguration.StatusToSyncFinancialData.Value > 0 && order.Status.HasValue)
            {
                financialUpdate = order.Status.Value == duettConfiguration.StatusToSyncFinancialData.Value;
            }

            if(!financialUpdate)
            {
                return null;//We need to sync only when status is set to "Send to duett", because at least one orderline is required for order creation.
            }

            string url = $"api.duett.no/Order/{_duettApiVersion}";
            string response = string.Empty;
            var postModel = new DuettOrderModelWithCarriers();

            // Find existing integration reference by order number
            OrderIntegrationReference integrationRef = null;
            if (order.Number.HasValue)
            {
                integrationRef = await _orderIntegrationRepository.GetSingle(x => x.OrderNumber == order.Number.Value);
            }

            if (integrationRef == null || integrationRef.Duett_Order_Id == null || integrationRef.Duett_Order_Id == 0)
            {
                // Create new order in Duett
                postModel = await MapDuettOrder(new DuettOrderModelWithCarriers(), order, financialUpdate || isFinancialUpdate, duettConfiguration);
                if(postModel.orderLines != null && postModel.orderLines.Count > 0)
                {
                    // Convert carriers to simplified model for POST using AutoMapper
                    var postPayload = _mapper.Map<DuettOrderForPost>(postModel);
                    response = await MakeAPIRequest("POST", url, postPayload);
                }
            }
            else
            {
                // Update existing order in Duett - extend carriers to check if project carrier already exists
                url = $"{url}/{integrationRef.Duett_Order_Id}";
                var existingOrderStr = await MakeAPIRequest("GET", $"{url}?extend=Carriers", null);
                postModel = JsonConvert.DeserializeObject<DuettOrderModelWithCarriers>(existingOrderStr) ?? new DuettOrderModelWithCarriers();
                postModel = await MapDuettOrder(postModel, order, financialUpdate || isFinancialUpdate, duettConfiguration);
                if (postModel.orderLines != null && postModel.orderLines.Count > 0)
                {
                    // Convert carriers to simplified model for PUT using AutoMapper
                    var putPayload = _mapper.Map<DuettOrderForPost>(postModel);
                    response = await MakeAPIRequest("PUT", url, putPayload);
                }
            }

            try
            {
                if (string.IsNullOrEmpty(response)) return new DuettOrderModelWithCarriers();
                var duettOrder = JsonConvert.DeserializeObject<DuettOrderModelWithCarriers>(response);
                if (duettOrder != null && duettOrder.id > 0)
                {
                    // Upsert integration reference record
                    if (order.Number.HasValue)
                    {
                        if (integrationRef == null)
                        {
                            integrationRef = new OrderIntegrationReference
                            {
                                OrderNumber = order.Number.Value,
                                CreatedAt = DateTime.UtcNow
                            };
                            integrationRef.Duett_Order_Id = duettOrder.id;
                            integrationRef.Duett_Order_Reference = duettOrder.number?.ToString() ?? duettOrder.orderReference;
                            integrationRef.Duett_Status = duettOrder.status;
                            integrationRef.UpdatedAt = DateTime.UtcNow;
                            await _orderIntegrationRepository.Add(integrationRef);
                        }
                        else
                        {
                            integrationRef.Duett_Order_Id = duettOrder.id;
                            integrationRef.Duett_Order_Reference = duettOrder.number?.ToString() ?? duettOrder.orderReference;
                            integrationRef.Duett_Status = duettOrder.status;
                            integrationRef.UpdatedAt = DateTime.UtcNow;
                            await _orderIntegrationRepository.Update(integrationRef);
                        }
                    }
                }
                else
                {
                    throw new Exception(response);
                }
                return duettOrder;
            }
            catch (Exception ex)
            {
                throw new Exception("Something went wrong during Duett syncing! Error: " + ex.Message);
            }
        }

        private async Task<DuettOrderModelWithCarriers> MapDuettOrder(DuettOrderModelWithCarriers duettOrder, Order order, bool isFinancialUpdate, DuettConfiguration duettConfiguration)
        {
            // Required fields
            duettOrder.orderDate = order.StartDate ?? DateTime.Now;
            duettOrder.orderCategory = "order"; // Always "order" for actual orders
            duettOrder.customerId = await EnsureCustomerSynced(order);
            duettOrder.invoiceYear = order.StartDate?.Year ?? DateTime.Now.Year;
            if (order.Our_Reference != null && order.Our_Reference > 0)
            {
                //get the user record of the order ourreference
                var user = await _userRepository.GetById((int)order.Our_Reference);
                if (user != null)
                {
                    duettOrder.ourReference = user.Name;
                }
            }
            duettOrder.payType = "invoice"; // Default payment type

            // Optional but important fields
            duettOrder.orderReference = order.Number?.ToString();
            duettOrder.internalReference = $"Order-{order.Id}";
            duettOrder.yourReference = order.Your_Reference;
            duettOrder.deliveryDate = order.EndDate;
            duettOrder.dueDate = order.EndDate;
            duettOrder.invoiceNote = order.Description;

            // Status based on configuration or workflow
            if(duettOrder.id == 0 && string.IsNullOrEmpty(duettOrder.status))
            {
                // Use configured status or default to "orderReadyToSend"
                duettOrder.status = string.IsNullOrEmpty(duettConfiguration.StatusToSetOnOrderCreation) 
                    ? "orderReadyToSend" 
                    : duettConfiguration.StatusToSetOnOrderCreation;
            }

            // Customer and address information
            var customer = await _customerRepository.GetById((int)order.CustomerId);
            if (customer != null)
            {
                // Get delivery address (order.ProjectAddressId)
                string deliveryAddress = null;
                if (order.ProjectAddressId.HasValue)
                {
                    var projectAddress = await _customerAddressRepository.GetById(order.ProjectAddressId.Value);
                    if (projectAddress != null)
                    {
                        deliveryAddress = FormatAddressFromCustomerAddress(projectAddress);
                    }
                }

                // Get invoice address (order.DeliveryAddress)
                string invoiceAddress = null;
                if (order.DeliveryAddress > 0)
                {
                    var deliveryAddressObj = await _customerAddressRepository.GetById(order.DeliveryAddress);
                    if (deliveryAddressObj != null)
                    {
                        invoiceAddress = FormatAddressFromCustomerAddress(deliveryAddressObj);
                    }
                }

                // Fallback to customer's default address if not found
                duettOrder.deliveryAddress = deliveryAddress ?? FormatAddress(customer.Address, customer.PostCode, customer.City);
                duettOrder.invoiceAddress = invoiceAddress ?? FormatAddress(customer.Address, customer.PostCode, customer.City);
                duettOrder.payDays = customer.PaymentTerm;

                // Department and project references - get names from respective tables
                if (order.DepartmentId.HasValue)
                {
                    var department = await _departmentRepository.GetById(order.DepartmentId.Value);
                    if (department != null)
                    {
                        duettOrder.yourDepartmentReference = department.Name;
                    }
                }

                if (order.Project_Id.HasValue)
                {
                    var project = await _projectRepository.GetById(order.Project_Id.Value);
                    if (project != null)
                    {
                        duettOrder.yourProjectReference = project.Name;
                    }
                }
            }

            // Currency handling
            if (order?.InvoiceCurrencyId != null)
            {
                var currency = await _currencyListRepository.GetById(order.InvoiceCurrencyId.Value);
                if (currency != null && !string.IsNullOrEmpty(currency.Name))
                {
                    switch (currency.Name)
                    {
                        case "NOK":
                            duettOrder.currencyCodeReference = null; // from Duett
                            break;
                        case "SEK":
                            duettOrder.currencyCodeReference = 4; // from Duett
                            break;
                        case "DKK":
                            duettOrder.currencyCodeReference = 3; // from Duett
                            break;
                        case "EUR":
                            duettOrder.currencyCodeReference = 1; // from Duett
                            break;
                        case "USD":
                            duettOrder.currencyCodeReference = 2; // from Duett
                            break;
                        default:
                            throw new Exception("Unsupported currency for Duett integration");
                    }
                    // You might need to get actual conversion rate from your system
                    duettOrder.currencyConversionRate = await _currencyServices.GetCurrencyConversionRate(currency.Name);
                }
            }

            // Discount type
            duettOrder.discountType = "percent"; // Default, can be customized based on your business logic

            // Configuration for order processing
            duettOrder.config = new DuettOrderConfig
            {
                directInvoicing = false, // Never auto-invoice, let Duett handle it
                sendMethod = "autoTrans", // Use customer's default send method
                styleSheetId = null // Use default layout
            };

            // Handle service contract (project) carrier association
            await HandleServiceContractCarrier(duettOrder, order);

            // Order lines - always include for both creation and updates
            duettOrder.orderLines = await MapOrderLines(order);

            return duettOrder;
        }

        private async Task<int> EnsureCustomerSynced(Order order)
        {
            var customer = await _customerRepository.GetById((int)order.CustomerId);
            if (customer == null)
            {
                throw new Exception("Customer not found for order");
            }

            // Ensure customer is synced to Duett
            if (customer.Duett_Id == null || customer.Duett_Id == 0)
            {
                var syncedCustomer = await SyncCustomer(customer);
                if (syncedCustomer != null && syncedCustomer.id > 0)
                {
                    customer.Duett_Id = syncedCustomer.id;
                    await _customerRepository.Update(customer);
                    return syncedCustomer.id;
                }
                throw new Exception("Failed to sync customer to Duett");
            }

            return (int)customer.Duett_Id.Value;
        }

        /// <summary>
        /// Handles service contract (project) carrier association for Duett order
        /// </summary>
        private async Task HandleServiceContractCarrier(DuettOrderModelWithCarriers duettOrder, Order order)
        {
            try
            {
                // Check if order has a service contract
                if (!order.ServiceContractId.HasValue || order.ServiceContractId.Value <= 0)
                {
                    return; // No service contract, nothing to do
                }

                // Get the service contract
                var serviceContract = await _serviceContractRepository.GetById(order.ServiceContractId.Value);
                if (serviceContract == null)
                {
                    _logger.LogInfo($"Service contract {order.ServiceContractId.Value} not found for order {order.Id}");
                    return;
                }

                // Check if service contract is synced to Duett
                if (!serviceContract.Duett_Id.HasValue || serviceContract.Duett_Id.Value <= 0)
                {
                    _logger.LogInfo($"Service contract {serviceContract.Number} (ID: {serviceContract.Id}) is not synced to Duett");
                    return;
                }

                try
                {
                    // Fetch the project from Duett API using service contract's Duett_Id
                    string projectUrl = $"api.duett.no/Project/{_duettApiVersion}/{serviceContract.Duett_Id.Value}";
                    var projectResponse = await MakeAPIRequest("GET", projectUrl, null);
                    
                    if (string.IsNullOrEmpty(projectResponse))
                    {
                        _logger.LogInfo($"No project found in Duett for service contract Duett_Id {serviceContract.Duett_Id.Value}");
                        return;
                    }

                    // Deserialize to get the carrier object from the project response
                    var projectData = JsonConvert.DeserializeObject<DuettProject>(projectResponse);
                    if (projectData?.carrier == null)
                    {
                        _logger.LogInfo($"No carrier found in Duett project {serviceContract.Duett_Id.Value}");
                        return;
                    }

                    if (projectData.carrier.id == 0)
                    {
                        _logger.LogInfo($"Invalid carrier data in Duett project {serviceContract.Duett_Id.Value}");
                        return;
                    }

                    // Check if this carrier already exists in the order by matching key and carrierTypeId
                    if (duettOrder.carriers != null && duettOrder.carriers.Any(c => 
                        c.key == projectData.carrier.key && c.carrierTypeId == projectData.carrier.carrierTypeId))
                    {
                        _logger.LogInfo($"Project carrier '{projectData.carrier.name}' (key: {projectData.carrier.key}, typeId: {projectData.carrier.carrierTypeId}) already exists for order {order.Id}");
                        return;
                    }

                    // Initialize carriers list if null
                    if (duettOrder.carriers == null)
                    {
                        duettOrder.carriers = new List<DuettCarrier>();
                    }

                    // Add the project carrier to the order (will be converted during serialization)
                    duettOrder.carriers.Add(projectData.carrier);
                    _logger.LogInfo($"Added project carrier {projectData.carrier.name} (ID: {projectData.carrier.id}) to order {order.Id}");
                }
                catch (Exception projectEx)
                {
                    _logger.LogError($"Error fetching project from Duett for service contract {serviceContract.Duett_Id.Value}: {projectEx.Message}");
                    // Continue without carrier - don't fail the entire order sync
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error handling service contract carrier for order {order.Id}: {ex.Message}");
                // Don't throw - we don't want to fail the entire order sync if carrier handling fails
            }
        }

        private string FormatAddress(string address, string postCode, string city)
        {
            if (string.IsNullOrEmpty(address)) return null;

            var formattedAddress = address;
            if (!string.IsNullOrEmpty(postCode) || !string.IsNullOrEmpty(city))
            {
                formattedAddress += $"\r\n{postCode} {city}".Trim();
            }

            return formattedAddress;
        }

        private string FormatAddressFromCustomerAddress(CustomerAddress customerAddress)
        {
            if (customerAddress == null) return null;

            var addressLines = new List<string>();

            if (!string.IsNullOrEmpty(customerAddress.Address1))
                addressLines.Add(customerAddress.Address1);

            if (!string.IsNullOrEmpty(customerAddress.Address2))
                addressLines.Add(customerAddress.Address2);

            // Add postal code and city on same line
            var postalLine = new List<string>();
            if (!string.IsNullOrEmpty(customerAddress.PostCode))
                postalLine.Add(customerAddress.PostCode);

            if (!string.IsNullOrEmpty(customerAddress.City))
                postalLine.Add(customerAddress.City);

            if (postalLine.Any())
                addressLines.Add(string.Join(" ", postalLine));

            return addressLines.Any() ? string.Join("\r\n", addressLines) : null;
        }

        #endregion


        public async Task<Invoice> SyncVoucher(Invoice invoice)
        {
            var duettConfiguration = await getDuettConfiguration();

            if (duettConfiguration.CreateOrdersInsteadOfInvoices.HasValue && duettConfiguration.CreateOrdersInsteadOfInvoices.Value)
            {
                //If create order instead of voucher is true, then don't create voucher
                return null;
            }

            string url = $"api.duett.no/Voucher/{_duettApiVersion}";
            string response = string.Empty;
            var postModel = new List<DuettVoucher>();

            try
            {
                postModel = await mapDuettVoucher(duettConfiguration, new List<DuettVoucher>(), invoice);
                response = await MakeAPIRequest("POST", url, postModel);
                var duettOverAllVoucher = JsonConvert.DeserializeObject<List<DuettVoucher>>(response);
                if (duettOverAllVoucher != null && duettOverAllVoucher.Count > 0)
                {
                    var validVoucherListItem = duettOverAllVoucher[0].voucherList.Find(x => !string.IsNullOrEmpty(x.customerNumber));
                    if (validVoucherListItem != null)
                    {
                        invoice.Duett_Voucher_Id = validVoucherListItem.id;
                        invoice = await _invoiceRepository.Update(invoice);
                        return invoice;
                    }
                }
                else
                {
                    throw new Exception(response);
                }
                throw new Exception("Something went wrong during Duett sync!");
            }
            catch (Exception)
            {
                //if the invoice sync fails then reset the invoice to draft again.
                invoice.Number = null;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                await _invoiceRepository.Update(invoice);

                _logger.LogInfo($"Invoice id: {invoice.Id} , Model posted : {JsonConvert.SerializeObject(postModel)}");

                throw;
            }
        }

        private async Task<List<DuettVoucher>> mapDuettVoucher(DuettConfiguration duettConfiguration, List<DuettVoucher> duettVoucher, Invoice invoice)
        {

            List<VoucherType> voucherTypes = new List<VoucherType>();
            var voucherTypeJsonFiles = Path.Combine(_hostingEnvironment.WebRootPath, "resources/duett_vouchertypes.json");

            if (File.Exists(voucherTypeJsonFiles))
            {
                var voucherTypesStr = File.ReadAllText(voucherTypeJsonFiles, Encoding.UTF8);
                voucherTypes = JsonConvert.DeserializeObject<List<VoucherType>>(voucherTypesStr);
            }

            var parameters = new DynamicParameters();
            parameters.Add("@invoice_id", invoice.Id);
            var getInvoice = await _dBProcedureRepository.GetInvoiceEHFResult(parameters);

            decimal sumExVat = (decimal)getInvoice.GetInvoiceSumExVat;
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            decimal sumMva = getInvoice.GetInvoiceMVA.Value;
            sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            //decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            //decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);
            var invoiceTotalAndRoundValue = _pricesCalculationServices.CalculateInvoiceGrandTotalAndRound(invoice.DontDoTotalRounding, getTotalAmount);
            decimal totalSumRoundedValue = invoiceTotalAndRoundValue.GrandTotal;// Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = invoiceTotalAndRoundValue.RoundingValue;// Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            duettVoucher = new List<DuettVoucher>();
            var duettVoucherItem = new DuettVoucher();
            duettVoucherItem.voucherNumber = null;// invoice.Number;

            if (_authServices.GetDomain() == "loks_no")
            {
                duettVoucherItem.voucherNumber = invoice.Number;//for LOKS alone set the voucher number same as invoice number #24077
            }
            if (invoice.Invoice_Date != null)
            {
                duettVoucherItem.voucherDate = invoice.Invoice_Date.Value.ToString("yyyy-MM-dd");
                duettVoucherItem.voucherYear = Convert.ToInt32(invoice.Invoice_Date.Value.ToString("yyyy"));
            }
            else
            {
                duettVoucherItem.voucherDate = DateTime.Now.ToString("yyyy-MM-dd");
                duettVoucherItem.voucherYear = Convert.ToInt32(DateTime.Now.ToString("yyyy"));
            }
            duettVoucherItem.lockVoucher = true;
            duettVoucherItem.config = new DuettVoucherConfig()
            {
                automatedLedgerPosting = true,
                automatedVATHandling = false,//changed this on 13.6.2023 since it was calculated vat extra
                voucherSerieStartnumber = duettConfiguration.VoucherSeriesStartNumber ?? 1
            };

            duettVoucherItem.attachments = new List<DuettAttachment>();
            DuettAttachment duettAttachment = new DuettAttachment();
            string invoiceFileName = $"Faktura_{invoice.Number}_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf";
            var fileWithPath = await _invoicePdfServices.GenerateInvoicePdf(invoice, invoiceFileName, null, null);
            string pdfPath = string.Empty;
            if (fileWithPath != null) pdfPath = fileWithPath.FilePath;
            duettAttachment.fileName = invoiceFileName;
            duettAttachment.fileData = await CommonHelper.ConvertFileToBase64(pdfPath);
            duettVoucherItem.attachments.Add(duettAttachment);

            var customerRef = await _customerRepository.GetById(invoice.Customer_Id ?? 0);
            if (customerRef == null)
            {
                throw new Exception("Respective customer is not found!");
            }
            List<DuettVoucherLines> duettVouchers = new List<DuettVoucherLines>();
            var productLines = new DuettVoucherLines();
            productLines.kid = InvoiceHelper.CreateInvoiceKIDNumber(Convert.ToString(invoice.Number), Convert.ToString(customerRef.Custom_Number), await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
            productLines.voucherType = duettConfiguration.InvoiceVoucherType ?? 3; // 3 - invoice, 4 - credit note 

            if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
            {
                productLines.voucherType = duettConfiguration.CreditNoteVoucherType ?? 4; // 3 - invoice, 4 - credit note 
            }

            var productLinesVoucherObj = voucherTypes.FirstOrDefault(x => x.Type == productLines.voucherType);
            if (productLinesVoucherObj != null)
            {
                productLines.description = productLinesVoucherObj.Description.Trim();
            }
            productLines.amount = totalSumRoundedValue;

            DateTime? invoiceDueDate = invoice.Due_Date;
            if (invoiceDueDate == null)
            {
                invoiceDueDate = invoice.Invoice_Date ?? DateTime.Now;
            }
            productLines.dueDate = invoiceDueDate.Value.ToString("yyyy-MM-dd");

            if (invoice.Number != null)
            {
                productLines.refNumber = invoice.Number.Value.ToString();
            }

            if (customerRef != null && (customerRef.Duett_Id == null || customerRef.Duett_Id == 0))
            {
                //check if the customer is in sync, if not sync it
                var newContactObj = await SyncCustomer(customerRef);
                if (newContactObj != null && newContactObj.id > 0)
                {
                    customerRef.Duett_Id = newContactObj.id;
                    customerRef = await _customerRepository.Update(customerRef);
                }
            }

            if (customerRef != null && customerRef.Duett_Id > 0)
            {
                string customerResponse = await MakeAPIRequest("GET", $"api.duett.no/customer/{_duettApiVersion}/{customerRef.Duett_Id}", null);
                var duettCustomer = JsonConvert.DeserializeObject<DuettCustomerModel>(customerResponse);
                try
                {
                    if (duettCustomer != null && !string.IsNullOrEmpty(duettCustomer.customerNumber))
                    {
                        productLines.customerNumber = duettCustomer.customerNumber;
                    }
                }
                catch
                {
                    throw new Exception(customerResponse);
                }
            }
            duettVouchers.Add(productLines);

            //add the vat/tax-line
            var taxLine = new DuettVoucherLines();
            taxLine.accountNumber = duettConfiguration.TaxtLineAccountCode;
            taxLine.voucherType = duettConfiguration.TaxLineVoucherType ?? 1;
            taxLine.amount = sumMva * -1;
            //taxLine.taxCode = duettConfiguration.TaxLineVatCode; //4.5.23 as Kent said the taxcode has to be set in the saleaccount line
            var taxLineVoucherObj = voucherTypes.FirstOrDefault(x => x.Type == taxLine.voucherType);
            if (taxLineVoucherObj != null)
            {
                taxLine.description = taxLineVoucherObj.Description.Trim();
            }
            duettVouchers.Add(taxLine);

            //add the saleaccount voucher item
            var saleAccountLine = new DuettVoucherLines();
            saleAccountLine.accountNumber = duettConfiguration.SaleAccountCode;
            saleAccountLine.voucherType = duettConfiguration.SaleAccountVoucherType ?? 1;
            if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoice.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE)
            {
                saleAccountLine.voucherType = duettConfiguration.SaleAccountVoucherTypeForCreditNote ?? 1;
            }
            saleAccountLine.amount = sumExVat * -1;
            var saleAccountLineVoucherObj = voucherTypes.FirstOrDefault(x => x.Type == saleAccountLine.voucherType);
            if (saleAccountLineVoucherObj != null)
            {
                saleAccountLine.description = saleAccountLineVoucherObj.Description.Trim();
            }
            saleAccountLine.taxCode = duettConfiguration.TaxLineVatCode;//4.5.23 as Kent said the taxcode has to be set in the saleaccount line
            duettVouchers.Add(saleAccountLine);

            if (roundValue != 0)
            {
                //add the rounding voucher item
                var roundingLine = new DuettVoucherLines();
                roundingLine.accountNumber = duettConfiguration.RoundingValueAccountCode;
                roundingLine.voucherType = duettConfiguration.RoundingValueVoucherType ?? 1;
                roundingLine.amount = roundValue * -1;//10.4.2023 as mentioned here #20169

                var roundingVoucherObj = voucherTypes.FirstOrDefault(x => x.Type == roundingLine.voucherType);
                if (roundingVoucherObj != null)
                {
                    roundingLine.description = roundingVoucherObj.Description.Trim();
                }
                duettVouchers.Add(roundingLine);
            }

            duettVoucherItem.voucherList = duettVouchers;
            duettVoucher.Add(duettVoucherItem);

            return duettVoucher;
        }

        public async Task<DuettArtical> mapDuettProduct(DuettArtical duettArtical, Product product)
        {
            duettArtical.articleNumber = product.Number;
            duettArtical.articleType = "normal"; // Required. Enum: normal, amount, serial, hour
            duettArtical.name = product.Name;
            duettArtical.salesPrice = (double)product.SalesPrice;
            duettArtical.showInApi = true;

            duettArtical.metadata = new DuettArticalMetaData();
            duettArtical.metadata.description = product.Description;
            if (product != null && product.Weight != null && product.Thickness != null)
            {
                duettArtical.metadata.netWeight = (double)product.Weight;
                duettArtical.metadata.netVolume = (double)product.Thickness;
            }

            // set unit
            var unitObj = await _productUnitRepository.GetSingle(x => x.Id == product.UnitId);
            if (unitObj != null)
            {
                duettArtical.unit = unitObj.Name;
            }

            return duettArtical;
        }

        public async Task<DuettCustomerModel> mapDuettCustomer(DuettCustomerModel duettCustomerModel, Customer customer)
        {
            //set customer info
            duettCustomerModel.contactInfo = new DuettContactInfoModel();
            duettCustomerModel.name = customer.Name;
            duettCustomerModel.contactInfo.mobile = customer.Phone;
            duettCustomerModel.contactInfo.email = customer.Email;
            // duettCustomerModel.externalId = Convert.ToString(customer.Custom_Number + 100000);
            duettCustomerModel.vatNumber = customer.OrganizationNumber;

            duettCustomerModel.paymentInfo = new DuettCustomerPaymentInfo { invoiceEmail = customer.Invoice_Email };

            duettCustomerModel.invoiceInfo = new DuettCustomerInvoiceInfo();
            string currencyCode = "NOK";
            if (customer.CurrencyId != null)
            {
                var currencyObj = await _currencyListRepository.GetById((int)customer.CurrencyId);
                if (currencyObj != null)
                {
                    currencyCode = currencyObj.Name;
                }
            }

            duettCustomerModel.invoiceInfo.currencyCode = currencyCode;
            duettCustomerModel.invoiceInfo.payDays = customer.PaymentTerm ?? 0;

            //set address
            if (!string.IsNullOrEmpty(customer.Address))
            {
                duettCustomerModel.address = new DuettAddressModel();
                duettCustomerModel.address.address1 = customer.Address;
                duettCustomerModel.address.zipCodeKey = customer.PostCode;
            }

            //set contact
            var currentCustomer = await _contactRepository.GetSingle(x => x.Customer_Id == customer.Id && customer.Id > 0);
            if (currentCustomer != null)
            {
                duettCustomerModel.contactPerson = new DuettContactModel();
                duettCustomerModel.contactPerson.name = $"{currentCustomer.FirstName} {currentCustomer.LastName}";
                duettCustomerModel.contactPerson.mobile = currentCustomer.MobilePhone;
                duettCustomerModel.contactPerson.email = currentCustomer.Email;
            }
            else
            {
                duettCustomerModel.contactPerson = new DuettContactModel();
            }
            return duettCustomerModel;
        }

        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var duettConfiguration = await getDuettConfiguration();

                _logger.LogInfo($"Duett API Request - Method: {method}, URL: {url}, Data: {JsonConvert.SerializeObject(formData)}");

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Add("X-api-integration-key", $"{duettConfiguration.IntegrationKey}");
                httpClient.DefaultRequestHeaders.Add("X-api-client-key", $"{duettConfiguration.ClientKey}");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri("https://" + url);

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
                throw new Exception("Duett error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        private async Task<T> MakeAPIRequest<T>(HttpMethod method, string url, object formData) where T : class
        {
            try
            {
                var duettConfiguration = await getDuettConfiguration();

                using (HttpClient httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("X-api-integration-key", $"{duettConfiguration.IntegrationKey}");
                    httpClient.DefaultRequestHeaders.Add("X-api-client-key", $"{duettConfiguration.ClientKey}");

                    HttpResponseMessage response = null;
                    var uri = new Uri(_duettApiUrl + url.TrimStart('/'));

                    if (formData != null)
                    {
                        var jsonData = JsonConvert.SerializeObject(formData);
                        StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                        if (method == HttpMethod.Post)
                        {
                            response = await httpClient.PostAsync(uri, content);
                        }
                        else if (method == HttpMethod.Put)
                        {
                            response = await httpClient.PutAsync(uri, content);
                        }
                    }
                    else
                    {
                        if (method == HttpMethod.Get)
                        {
                            response = await httpClient.GetAsync(uri);
                        }
                        else if (method == HttpMethod.Delete)
                        {
                            response = await httpClient.DeleteAsync(uri);
                        }
                    }

                    if (response != null)
                    {
                        var responseContent = await response.Content.ReadAsStringAsync();
                        
                        if (!response.IsSuccessStatusCode)
                        {
                            throw new Exception($"Duett API error: {response.StatusCode} - {responseContent}");
                        }

                        if (string.IsNullOrEmpty(responseContent))
                        {
                            return null;
                        }

                        return JsonConvert.DeserializeObject<T>(responseContent);
                    }

                    return null;
                }
            }
            catch (WebException ex)
            {
                throw new Exception("Duett error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
            catch (Exception ex)
            {
                throw new Exception("Duett API request failed: " + ex.Message, ex);
            }
        }

        public async void DeleteCustomer(Customer customer)
        {
            if (customer.Duett_Id > 0)
            {
                string url = $"api.duett.no/Customer/{_duettApiVersion}/{customer.Duett_Id}";
                await MakeAPIRequest("DELETE", url, null);
            }
        }

        public async Task<bool> DeleteOrder(Order order)
        {
            try
            {
                // Find existing integration reference to get Duett order ID
                OrderIntegrationReference integrationRef = null;
                if (order.Number.HasValue)
                {
                    integrationRef = await _orderIntegrationRepository.GetSingle(x => x.OrderNumber == order.Number.Value);
                }

                if (integrationRef != null && integrationRef.Duett_Order_Id.HasValue && integrationRef.Duett_Order_Id.Value > 0)
                {
                    string url = $"api.duett.no/Order/{_duettApiVersion}/{integrationRef.Duett_Order_Id.Value}";
                    string response = await MakeAPIRequest("DELETE", url, null);
                    
                    await _orderIntegrationRepository.Delete(integrationRef);
                    return true;
                }
                
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error deleting order from Duett: {ex.Message}");
                return false;
            }
        }

        private async Task<DuettConfiguration> getDuettConfiguration()
        {
            var config = await _duettConfiguration.GetSingle(x => x.Id != 0);

            if (config == null)
            {
                throw new Exception("Duett Configuration not found");
            }
            return config;
        }

        /// <summary>
        /// Maps OrderOverview records to DuettOrderLine format for syncing with Duett API
        /// This method handles product synchronization, pricing, tax calculation, and field mapping
        /// </summary>
        /// <param name="order">The order containing the order lines to map</param>
        /// <returns>List of DuettOrderLine objects ready for API submission</returns>
        private async Task<List<DuettOrderLine>> MapOrderLines(Order order)
        {
            var duettOrderLines = new List<DuettOrderLine>();

            try
            {
                // Get all order lines for this order
                var orderLines = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id);

                if (orderLines == null || !orderLines.Any())
                {
                    return duettOrderLines; // Return empty list if no order lines
                }

                foreach (var orderLine in orderLines.Where(x => !x.Is_Excluded.GetValueOrDefault()))
                {
                    try
                    {
                        var duettOrderLine = new DuettOrderLine();

                        // Basic line information
                        duettOrderLine.name = !string.IsNullOrEmpty(orderLine.Description) ? orderLine.Description : orderLine.Number;
                        duettOrderLine.countAgreed = orderLine.Qty ?? 0;
                        duettOrderLine.countDimension = 1; // Default dimension multiplier
                        duettOrderLine.discountValue = orderLine.Discount ?? 0;

                        // Set line type - determine from entry type or product type
                        duettOrderLine.lineType = DetermineLineType(orderLine);

                        // Handle product-related fields
                        await HandleProductFields(duettOrderLine, orderLine);

                        // Set pricing
                        duettOrderLine.salesPrice = orderLine.Base_Price ?? 0;
                        duettOrderLine.unitCostPrice = orderLine.Net_Price;

                        // Set tax information
                        duettOrderLine.taxSaleId = DetermineTaxSaleId(orderLine);

                        // Handle delivery date (use order delivery date if line doesn't have specific date)
                        duettOrderLine.deliveryDate = order.EndDate;

                        // Handle master line relationships (for packages/bundles)
                        if (orderLine.Parent_Row.HasValue && orderLine.Parent_Row > 0)
                        {
                            duettOrderLine.masterLineId = orderLine.Parent_Row.Value;
                        }

                        // Set unit from product if available
                        if (orderLine.Unit_Id.HasValue)
                        {
                            var unit = await _productUnitRepository.GetById(orderLine.Unit_Id.Value);
                            if (unit != null)
                            {
                                duettOrderLine.unit = unit.Name;
                            }
                        }

                        // Calculate net coverage if cost price is available
                        if (orderLine.Cost.HasValue && orderLine.Net_Price.HasValue)
                        {
                            var totalCost = orderLine.Cost.Value * (orderLine.Qty ?? 1);
                            var totalSales = orderLine.Net_Price.Value * (orderLine.Qty ?? 1);
                            duettOrderLine.netCoverage = totalSales - totalCost;
                        }

                        duettOrderLines.Add(duettOrderLine);
                    }
                    catch (Exception ex)
                    {
                        // Log the error but continue processing other lines
                        _logger.LogError($"Error mapping order line {orderLine.Id}: {ex.Message}");
                    }
                }

                return duettOrderLines;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error mapping order lines for order {order.Id}: {ex.Message}");
                throw new Exception($"Failed to map order lines: {ex.Message}", ex);
            }
        }

        /// <summary>
        /// Determines the appropriate line type based on the order line characteristics
        /// </summary>
        private string DetermineLineType(OrderOverview orderLine)
        {
            // Check if it's an hour/service entry
            if (orderLine.Is_Hour_Or_UsedProduct.GetValueOrDefault())
            {
                return "normal"; // Hours are typically treated as normal articles
            }

            // Check entry type - this might correspond to different line types in your system
            // You may need to adjust this based on your business logic
            switch (orderLine.Entry_Type)
            {
                case 1: // Assuming 1 = Products
                    return "normal";
                case 2: // Assuming 2 = Hours/Services  
                    return "normal";
                case 3: // Assuming 3 = Text lines
                    return "normal"; // Duett might handle this differently
                default:
                    return "normal";
            }
        }

        /// <summary>
        /// Handles product-related fields including article ID and product synchronization
        /// </summary>
        private async Task HandleProductFields(DuettOrderLine duettOrderLine, OrderOverview orderLine)
        {
            // If there's a product associated with this order line
            if (orderLine.Product_Id.HasValue && orderLine.Product_Id > 0)
            {
                var product = await _productsRepository.GetById(orderLine.Product_Id.Value);
                if (product != null)
                {
                    // Set article number/key
                    duettOrderLine.key = product.Number;

                    // Ensure product is synced to Duett and get article ID
                    if (product.Duett_Id == null || product.Duett_Id == 0)
                    {
                        // Sync product to Duett first
                        try
                        {
                            var syncedProduct = await SyncProduct(product);
                            if (syncedProduct != null && syncedProduct.id > 0)
                            {
                                product.Duett_Id = syncedProduct.id;
                                await _productsRepository.Update(product);
                                duettOrderLine.articleId = syncedProduct.id;
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogInfo($"Failed to sync product {product.Id} to Duett: {ex.Message}");
                            // Continue without article ID - use manual entry
                        }
                    }
                    else
                    {
                        duettOrderLine.articleId = (int?)product.Duett_Id;
                    }

                    // Use product name if order line description is empty
                    if (string.IsNullOrEmpty(duettOrderLine.name))
                    {
                        duettOrderLine.name = product.Name;
                    }
                }
            }
            else
            {
                // No product - this is a manual/text entry
                duettOrderLine.key = orderLine.Number; // Use order line number as key
            }
        }

        /// <summary>
        /// Determines the appropriate tax sale ID based on VAT settings
        /// </summary>
        private string DetermineTaxSaleId(OrderOverview orderLine)
        {
            // Check if this is a tax row or has VAT
            if (orderLine.IsTaxRow.GetValueOrDefault())
            {
                return "noVat"; // Tax rows themselves don't have VAT
            }

            // Check VAT amount to determine tax type
            var vatAmount = orderLine.Vat ?? 0;

            if (vatAmount == 0)
            {
                return "noVat"; // No VAT
            }
            else if (vatAmount > 0)
            {
                // You might need to implement more sophisticated VAT rate detection
                // based on your business rules (e.g., food = 15%, low = 12%, normal = 25% in Norway)
                return "vat"; // Standard VAT rate
            }

            return "vat"; // Default to VAT
        }

        #region Webhook Subscription Methods

        public async Task<bool> SubscribeToDuettEvents(string domain)
        {
            try
            {
                var subscriptions = ConstructDuettWebhookSubscriptions(domain);
                
                foreach (var subscription in subscriptions)
                {
                    var response = await MakeAPIRequest<DuettWebhookSubscriptionResponse>(
                        HttpMethod.Post,
                        "/WebHook/v2",
                        subscription
                    );

                    if (response == null || response.Id == 0)
                    {
                        _logger.LogError($"Failed to subscribe to Duett webhook for {subscription.Subscription}");
                        return false;
                    }

                    _logger.LogInfo($"Successfully subscribed to Duett webhook: {subscription.Subscription} (ID: {response.Id})");
                    
                    // Small delay between subscriptions to avoid overwhelming the API
                    await Task.Delay(2000);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error subscribing to Duett webhooks: {ex.ToString()}");
                return false;
            }
        }

        private List<DuettWebhookSubscription> ConstructDuettWebhookSubscriptions(string domain)
        {
            var baseUrl = _configuration["AppSettings:BaseUrl"];
            var authHeaderValue = Guid.NewGuid().ToString(); // Generate unique auth token for webhook validation
            
            // Store this auth token in configuration or database for later validation
            // For now, using a generated GUID - in production, store this securely
            
            var subscriptions = new List<DuettWebhookSubscription>();
            
            // Article (Product) subscription
            subscriptions.Add(new DuettWebhookSubscription
            {
                AuthHeader = "X-Duett-Webhook-Auth",
                AuthHeaderValue = authHeaderValue,
                CallbackUrl = $"{baseUrl}/api/duett/{domain}/article",
                EventVerb = new[] { "create", "update", "delete" },
                Subscription = "Article",
                Tag = $"Digitool-{domain}-Article",
                ErrorEmail = _configuration["Duett:ErrorEmail"] ?? "support@digitool.no"
            });

            // Customer subscription
            subscriptions.Add(new DuettWebhookSubscription
            {
                AuthHeader = "X-Duett-Webhook-Auth",
                AuthHeaderValue = authHeaderValue,
                CallbackUrl = $"{baseUrl}/api/duett/{domain}/customer",
                EventVerb = new[] { "create", "update", "delete" },
                Subscription = "Customer",
                Tag = $"Digitool-{domain}-Customer",
                ErrorEmail = _configuration["Duett:ErrorEmail"] ?? "support@digitool.no"
            });

            // Supplier subscription
            subscriptions.Add(new DuettWebhookSubscription
            {
                AuthHeader = "X-Duett-Webhook-Auth",
                AuthHeaderValue = authHeaderValue,
                CallbackUrl = $"{baseUrl}/api/duett/{domain}/supplier",
                EventVerb = new[] { "create", "update", "delete" },
                Subscription = "Supplier",
                Tag = $"Digitool-{domain}-Supplier",
                ErrorEmail = _configuration["Duett:ErrorEmail"] ?? "support@digitool.no"
            });

            return subscriptions;
        }

        public async Task<bool> UnsubscribeFromDuettEvents()
        {
            try
            {
                // Get all active subscriptions
                var subscriptions = await MakeAPIRequest<List<DuettWebhookSubscriptionResponse>>(
                    HttpMethod.Get,
                    "/WebHook/v2",
                    null
                );

                if (subscriptions == null || !subscriptions.Any())
                {
                    _logger.LogInfo("No Duett webhook subscriptions found to unsubscribe");
                    return true;
                }

                // Filter subscriptions created by Digitool (using Tag pattern)
                var digitoolSubscriptions = subscriptions.Where(s => s.Tag?.StartsWith("Digitool-") == true).ToList();

                foreach (var subscription in digitoolSubscriptions)
                {
                    var response = await MakeAPIRequest<object>(
                        HttpMethod.Delete,
                        $"/WebHook/v2/{subscription.Id}",
                        null
                    );

                    _logger.LogInfo($"Unsubscribed from Duett webhook: {subscription.Subscription} (ID: {subscription.Id})");
                    
                    await Task.Delay(1000);
                }

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error unsubscribing from Duett webhooks: {ex.ToString()}");
                return false;
            }
        }

        #endregion
    }
}
