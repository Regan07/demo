using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.DTO;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using DigitoolService.Lib.Services;
using DigitoolWorkerService.Lib.Interface;
using GoApi;
using GoApi.Core;
using GoApi.Core.Global;
using GoApi.Dimension;
using GoApi.Reporting.AccountTransactions;
using GoApi.Voucher;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Xml;

namespace DigitoolService.Lib
{
    public class PowerOfficeServices : IPowerOfficeServices
    {
        private readonly IConfiguration _configuration;
        string baseUrl = string.Empty;

        public PowerOfficeServices(IConfiguration configuration)
        {
            _configuration = configuration;
            baseUrl = _configuration["APIUrl"];
        }

        private async Task<Go> Authenticate(PowerOfficeConfiguration powerOfficeConfiguration)
        {
            var authorizationSettings = new AuthorizationSettings
            {
                ApplicationKey = powerOfficeConfiguration.ApplicationKey, // _powerOfficeConfiguration.ApplicationKey,
                ClientKey = powerOfficeConfiguration.ClientKey, // _powerOfficeConfiguration.ClientKey,
                TokenStore = new BasicTokenStore(@"my.tokenstore")
            };

            if (powerOfficeConfiguration.Environment == Constants.PO_ENV_DEMO)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Demo;
            }
            else if (powerOfficeConfiguration.Environment == Constants.PO_ENV_TEST)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Test;
            }
            else if (powerOfficeConfiguration.Environment == Constants.PO_ENV_PRODUCTION)
            {
                authorizationSettings.EndPointHost = Settings.EndPointMode.Production;
            }

            var authorization = await Go.CreateAsync(authorizationSettings);

            return authorization;
        }

        public void UpdateInvoidePaidStatus(Tenant tenant)
        {
            Log.Info("Checking Paid status for : " + tenant.Domain);
            try
            {
                DBRepository<PowerOfficeConfiguration> powerofficeConfigRepo = new DBRepository<PowerOfficeConfiguration>(_configuration, tenant);
                var powerofficeConfigObj = powerofficeConfigRepo.GetSingle(x => x.Id > 0);
                if (powerofficeConfigObj != null
                 && (powerofficeConfigObj.SupplierInvoicesSyncedAt == null || (powerofficeConfigObj.SupplierInvoicesSyncedAt != null && powerofficeConfigObj.SupplierInvoicesSyncedAt.Value.Date != DateTime.Now.Date)))
                {
                    {
                        DBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(_configuration, tenant);
                        var api = Authenticate(powerofficeConfigObj).Result;

                        var invoices = invoiceRepository.GetMultiple(x => !string.IsNullOrEmpty(x.External_Id) && x.External_Id != "-1" && x.IsPaid != true);
                        foreach (var item in invoices)
                        {
                            try
                            {
                                var voucher = api.Voucher.OutgoingInvoice.Get(Guid.Parse(item.External_Id));
                                if (voucher != null && !voucher.IsReversed)
                                {
                                    var invoice = api.OutgoingInvoice.Get(Guid.Parse(item.External_Id));
                                    if (invoice != null)
                                    {
                                        item.AmountOutstanding = invoice.Balance;
                                        if (invoice.Status == GoApi.Invoices.OutgoingInvoiceStatus.Paid)
                                        {
                                            item.IsPaid = true;
                                        }

                                        invoiceRepository.Update(item);
                                    }
                                    Thread.Sleep(1000);
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error($"UpdateInvoidePaidStatus () -> {item.Id} - {ex.Message}");
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                Log.Error("UpdateInvoidePaidStatus () -> " + ex.ToString());
            }
        }

        public void SyncCustomers(Tenant tenant, PowerOfficeConfiguration powerofficeConfigObj)
        {
            if (tenant.Domain == "scanlift" || tenant.Domain == "scanliftmaskin_no" || tenant.Domain == "alphamaskin_no")
            {
                //DONT DO customer syncing for scanlift
                return;
            }
            try
            {
                Log.Info("PO: Syncing all customers to digitool...");
                var api = Authenticate(powerofficeConfigObj).Result;
                var username = _configuration["Digitool_Username"];
                var password = _configuration["Password"];
                string accessToken = DigitoolAuthTokenHelper.Authenticate(tenant.CustomerSubDomain, baseUrl, username, password);
                if (!string.IsNullOrEmpty(accessToken))
                {

                    IQueryable<GoApi.Party.Customer> customerList = null;

                    if (powerofficeConfigObj.FromERP_LastSyncedAt != null)
                    {
                        DateTimeOffset lastSyncedUpto = powerofficeConfigObj.FromERP_LastSyncedAt.Value;
                        customerList = api.Customer.Get().Where(x => x.LastChanged >= lastSyncedUpto || x.CreatedDate >= lastSyncedUpto);
                    }
                    else
                    {
                        customerList = api.Customer.Get();
                    }

                    if (customerList != null)
                    {
                        var customerListFromPO = customerList.ToList();
                        if (customerListFromPO.Count > 0)
                        {
                            DBRepository<Customer> customersReposiory = new DBRepository<Customer>(_configuration, tenant);
                            var allCustomers = customersReposiory.GetAll();
                            syncCustomersIntoToDigitool(customerListFromPO, allCustomers, accessToken);
                        }
                    }


                }
            }
            catch (Exception ex)
            {
                Log.Error("SyncCustomers () -> " + ex.ToString());
            }
        }

        public void SyncSuppliers(Tenant tenant, PowerOfficeConfiguration powerofficeConfigObj)
        {
            try
            {
                Log.Info("PO: Syncing all suppliers to digitool for " + tenant.Domain);
                var api = Authenticate(powerofficeConfigObj).Result;

                IQueryable<GoApi.Party.Supplier> suppliersList = null;

                var username = _configuration["Digitool_Username"];
                var password = _configuration["Password"];
                string accessToken = DigitoolAuthTokenHelper.Authenticate(tenant.CustomerSubDomain, baseUrl, username, password);
                if (!string.IsNullOrEmpty(accessToken))
                {
                    if (powerofficeConfigObj.FromERP_LastSyncedAt != null)
                    {
                        DateTimeOffset lastSyncedUpto = powerofficeConfigObj.FromERP_LastSyncedAt.Value;
                        suppliersList = api.Supplier.Get().Where(x => x.CreatedDate >= lastSyncedUpto || x.LastChanged >= lastSyncedUpto);
                    }
                    else
                    {
                        suppliersList = api.Supplier.Get();
                    }

                    if (suppliersList != null)
                    {

                        var supplierListFromPO = suppliersList.ToList();
                        if (supplierListFromPO.Count > 0)
                        {

                            DBRepository<Customer> customersReposiory = new DBRepository<Customer>(_configuration, tenant);

                            var allCustomers = customersReposiory.GetAll();

                            syncSuppliersIntoDigitool(tenant, supplierListFromPO, allCustomers, accessToken);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error("SyncSuppliers () -> " + ex.ToString());
            }
        }

        public void syncSuppliersIntoDigitool(Tenant tenant, List<GoApi.Party.Supplier> suppliersList, List<Customer> allCustomers, string accessToken)
        {
            foreach (var poObj in suppliersList)
            {
                try
                {
                    Customer customerObj = allCustomers.FirstOrDefault(x => x.External_Id != null && x.External_Id == poObj.Id.ToString());
                    if (customerObj == null)
                    {
                        customerObj = new Customer();
                        customerObj.Custom_Number = (int)poObj.Code;
                        if (tenant.Domain == "scanlift" || tenant.Domain == "scanliftmaskin_no")
                        {
                            //DONT SET THE CODE FROM PO IN CUSTOM NUMBER AS IT WAS SPECIFICALLY MENTIONED BY KENT #21079
                            customerObj.Custom_Number = 0;
                        }
                    }
                    customerObj.External_Id = poObj.Id.ToString();

                    if (tenant.Domain == "scanlift" || tenant.Domain == "scanliftmaskin_no")
                    {
                        //DO this only for Scanlift
                        customerObj.Agreement_Number = poObj.Code.ToString();
                    }
                    customerObj.Name = poObj.Name;
                    customerObj.Phone = poObj.PhoneNumber;
                    customerObj.Website = poObj.WebsiteUrl;
                    customerObj.Email = poObj.EmailAddress;
                    customerObj.Invoice_Email = poObj.EmailAddress;
                    customerObj.OrganizationNumber = poObj.VatNumber;

                    if (poObj.IsPerson != null && (bool)poObj.IsPerson)
                    {
                        customerObj.Customer_Type = Constants.CUSTOMER_TYPE_PRIVATE.ToString();
                        customerObj.IsPrivateCustomer = true;
                        customerObj.CustomerType = "private";
                    }
                    else
                    {
                        customerObj.Customer_Type = Constants.CUSTOMER_TYPE_BUSINESS.ToString();
                        customerObj.CustomerType = "company";
                    }
                    customerObj.IsSupplier = true;
                    customerObj.IsActive = true;

                    if (poObj.MailAddress != null && !string.IsNullOrEmpty(poObj.MailAddress.Address1))
                    {
                        customerObj.Address = poObj.MailAddress.Address1 ?? poObj.MailAddress.Address2;
                        customerObj.City = poObj.MailAddress.City;
                        customerObj.PostCode = poObj.MailAddress.ZipCode;
                    }
                    else if (poObj.StreetAddresses != null && poObj.StreetAddresses.Count() > 0)
                    {
                        var currentAddress = poObj.StreetAddresses.FirstOrDefault();
                        customerObj.Address = currentAddress.Address1 ?? currentAddress.Address2;
                        customerObj.City = currentAddress.City;
                        customerObj.PostCode = currentAddress.ZipCode;
                    }

                    var url = $"api/customers";
                    var isPutMethod = false;
                    if (customerObj.Id == 0)
                    {
                        customerObj.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
                        customerObj.Language = "no";
                        customerObj.IsActive = true;
                    }
                    else
                    {
                        url += $"/{customerObj.Id}";
                        isPutMethod = true;
                    }
                    Log.Info("making call to Digitool api : " + url);
                    var serviceCall = new ServiceCallHelper<DAL.Models.Customer>(baseUrl, url, accessToken, customerObj, isPutMethod);
                    if (serviceCall.Response != null)
                    {
                        ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("syncSuppliersIntoDigitool() : " + ex.ToString());
                }
            }
        }

        public void syncCustomersIntoToDigitool(List<GoApi.Party.Customer> customerList, List<Customer> allCustomers, string accessToken)
        {
            foreach (var poObj in customerList)
            {
                try
                {
                    DAL.Models.Customer customerObj = allCustomers.FirstOrDefault(x => x.External_Id != null && x.External_Id == poObj.Id.ToString());
                    if (customerObj == null)
                    {
                        //doing this logic only for DF REntal to import only the missing ones, change it later
                        customerObj = new DAL.Models.Customer();
                    }

                    customerObj.External_Id = poObj.Id.ToString();
                    customerObj.Custom_Number = (int)poObj.Code;
                    customerObj.OrganizationNumber = poObj.VatNumber;
                    customerObj.Name = poObj.Name;
                    customerObj.Phone = poObj.PhoneNumber;
                    customerObj.Website = poObj.WebsiteUrl;
                    customerObj.Email = poObj.EmailAddress;
                    customerObj.Invoice_Email = poObj.EmailAddress;
                    customerObj.PaymentTerm = poObj.PaymentTerms;

                    if (poObj.InvoiceDeliveryType != null)
                    {
                        if (poObj.InvoiceDeliveryType == GoApi.Common.InvoiceDeliveryType.EHF)
                        {
                            customerObj.PaymentMethod = 2;
                        }
                        else
                        {
                            customerObj.PaymentMethod = 1;
                        }
                    }

                    if (poObj.IsPerson != null && (bool)poObj.IsPerson)
                    {
                        customerObj.Customer_Type = Constants.CUSTOMER_TYPE_PRIVATE.ToString();
                        customerObj.IsPrivateCustomer = true;
                        customerObj.CustomerType = "private";
                    }
                    else
                    {
                        customerObj.Customer_Type = Constants.CUSTOMER_TYPE_BUSINESS.ToString();
                        customerObj.CustomerType = "company";
                    }
                    customerObj.IsCustomer = true;
                    customerObj.IsActive = true;

                    if (poObj.MailAddress != null && !string.IsNullOrEmpty(poObj.MailAddress.Address1))
                    {
                        customerObj.Address = poObj.MailAddress.Address1 ?? poObj.MailAddress.Address2;
                        customerObj.City = poObj.MailAddress.City;
                        customerObj.PostCode = poObj.MailAddress.ZipCode;
                    }
                    else if (poObj.StreetAddresses != null && poObj.StreetAddresses.Count() > 0)
                    {
                        var currentAddress = poObj.StreetAddresses.FirstOrDefault();
                        customerObj.Address = currentAddress.Address1 ?? currentAddress.Address2;
                        customerObj.City = currentAddress.City;
                        customerObj.PostCode = currentAddress.ZipCode;
                    }

                    var url = $"api/customers";
                    var isPutMethod = false;
                    if (customerObj.Id == 0)
                    {
                        customerObj.PaymentMethod = Constants.CUSTOMER_PAYMENT_METHOD_EMAIL;
                        customerObj.Language = "no";
                        customerObj.IsActive = true;
                        customerObj.IsCustomer = true;
                    }
                    else
                    {
                        url += $"/{customerObj.Id}";
                        isPutMethod = true;
                    }
                    Log.Info("making call to Digitool api : " + url);
                    var serviceCall = new ServiceCallHelper<DAL.Models.Customer>(baseUrl, url, accessToken, customerObj, isPutMethod);
                    if (serviceCall.Response != null)
                    {
                        ///Log.Info($"Tenant: {tenant.Domain}, CheckForNewRental() - Successfully synced!");
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("syncCustomersIntoToDigitool() : " + ex.ToString());
                }
            }
        }


        public void SyncSupplierInvoices(Tenant tenant)
        {
            try
            {
                DBRepository<PowerOfficeConfiguration> powerofficeConfigRepo = new DBRepository<PowerOfficeConfiguration>(_configuration, tenant);
                var powerofficeConfigObj = powerofficeConfigRepo.GetSingle(x => x.Id > 0);
                // FOR TESTING PURPOSE ALONE
                if (powerofficeConfigObj == null)
                {
                    return;
                    //powerofficeConfigObj = new PowerOfficeConfiguration()
                    //{
                    //    ApplicationKey = "3cc55ae4-4449-45ba-9471-de4c1c22b5c6", //"6f30da37-836c-49a4-b890-40e3fbdc0c67",//   //
                    //    ClientKey = "74172c19-559d-4c87-839e-2afad541cdb4", //"49ebea66-67c2-4a90-a76a-c8e9f6308cf8", // //"fb9643cc-1bb2-46a4-ab29-7b187099a524"; //
                    //    Environment = 3
                    //};
                }
                if (powerofficeConfigObj != null
                    && (powerofficeConfigObj.SupplierInvoicesSyncedAt == null || (powerofficeConfigObj.SupplierInvoicesSyncedAt != null && powerofficeConfigObj.SupplierInvoicesSyncedAt.Value.Date != DateTime.Now.Date)))
                {
                    var api = Authenticate(powerofficeConfigObj).Result;

                    var currentDate = DateTime.Now;
                    DateTime syncFrom = DateTime.Now;//new DateTime(2019, 7, 21);//
                    if (powerofficeConfigObj.SupplierInvoicesSyncedAt != null)
                    {
                        syncFrom = powerofficeConfigObj.SupplierInvoicesSyncedAt.Value;
                    }
                    var entries = api.Reporting.AccountTransactions.Get(syncFrom.AddMonths(-2), DateTime.Now.AddDays(1));
                    // var total = entries.Count();
                    int count = 0;

                    DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                    DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(_configuration, tenant);
                    DBRepository<Product> productsRepository = new DBRepository<Product>(_configuration, tenant);

                    DBRepository<SupplierInvoiceAndOrder> supplierInvoiceAndOrderRepo = new DBRepository<SupplierInvoiceAndOrder>(_configuration, tenant);
                    DBRepository<WarehouseOrder> warehouseOrderRepository = new DBRepository<WarehouseOrder>(_configuration, tenant);
                    DBRepository<WarehouseOrderItem> warehouseOrderItemsRepository = new DBRepository<WarehouseOrderItem>(_configuration, tenant);
                    DBRepository<ProductStockHistory> productStockHistoryRepository = new DBRepository<ProductStockHistory>(_configuration, tenant);
                    DBRepository<WarehouseReceivedOrder> warehouseReceivedOrderRepository = new DBRepository<WarehouseReceivedOrder>(_configuration, tenant);
                    DBRepository<OrderProduct> orderPorductRepository = new DBRepository<OrderProduct>(_configuration, tenant);
                    DBRepository<SystemConfiguration_V2> systemConfiguration_V2_Repository = new DBRepository<SystemConfiguration_V2>(  _configuration, tenant);
                    DBRepository<Project> projectRepository = new DBRepository<Project>(_configuration, tenant);

                    var allOrders = orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
                    var allProducts = productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();

                    bool autoImportSuppplierIvoiceEnabled = false;
                    var auto_import_for_po_supplierinvoice_enabled = systemConfiguration_V2_Repository.GetSingle(x => x.KeyName == Constants.AUTO_IMPORT_FOR_PO_SUPPLIERINVOICE_ENABLED);
                    if (auto_import_for_po_supplierinvoice_enabled != null && !string.IsNullOrEmpty(auto_import_for_po_supplierinvoice_enabled.Value))
                    {
                        autoImportSuppplierIvoiceEnabled = CommonHelper.ParseStringToBoolean(auto_import_for_po_supplierinvoice_enabled.Value);
                    }

                    //NEVER CHANGE THIS LINE FROM GETALL TO GETALLWITHPROJECTION
                    var allSupplierIvoices = tripletexSupplierInvoiceRepo.GetAll();

                    foreach (var item in entries)
                    {
                        if (item.Id > 0 && (item.VoucherType == GoApi.Common.VoucherType.IncomingInvoice || item.VoucherType == GoApi.Common.VoucherType.IncomingCreditNote))
                        {
                            count++;
                            Log.Info($"Syncing {count} invoice");
                            try
                            {
                                var existSupplierInvoice = allSupplierIvoices.Find(x => x.VoucherNo != null && x.VoucherNo == item.VoucherNo.ToString());
                                if (existSupplierInvoice == null)
                                {
                                    var filePath = Path.GetTempPath();

                                    var stream = api.Blob.GetVoucherEhf(item.VoucherNo);
                                    var ehfFilePath = Path.Combine(filePath, $"{item.VoucherNo}.ehf");

                                    using (var fileStream = File.Create(ehfFilePath))
                                    {
                                        stream.Seek(0, SeekOrigin.Begin);
                                        stream.CopyTo(fileStream);
                                    }
                                    Log.Info($"Voucher : {item.VoucherNo}");
                                    var supplierInvoice = ImportFromEHFXml(tenant, ehfFilePath, allOrders, allProducts);

                                    if (supplierInvoice == null || supplierInvoice.OrderLines == null || supplierInvoice.OrderLines.Count() == 0)
                                    {
                                        supplierInvoice = ConstructInvoiceFromPOObject(item, allOrders);
                                    }

                                    if (supplierInvoice.OrderId == null || supplierInvoice.OrderId == 0)
                                    {
                                        string orderNrStrVal = string.Empty;

                                        if (!string.IsNullOrEmpty(item.ProjectCode))
                                        {
                                            orderNrStrVal = item.ProjectCode;
                                        }
                                        else if (!string.IsNullOrEmpty(item.VoucherReference))
                                        {
                                            orderNrStrVal = item.VoucherReference;
                                        }

                                        if (!string.IsNullOrEmpty(orderNrStrVal) && orderNrStrVal.Contains("."))
                                        {
                                            orderNrStrVal = orderNrStrVal.Split('.')[1];
                                        }

                                        int orderNumber = 0;
                                        if (int.TryParse(orderNrStrVal, NumberStyles.Any, CultureInfo.InvariantCulture, out orderNumber))
                                        {
                                        }
                                        if (orderNumber > 0)
                                        {
                                            var orderObj = allOrders.FirstOrDefault(x => x.Number != null && x.Number == orderNumber);
                                            if (orderObj != null)
                                            {
                                                supplierInvoice.OrderId = orderObj.Id;
                                            }
                                        }
                                    }

                                    //if (supplierInvoice.SupplierInvoiceId == 0 && !string.IsNullOrEmpty(item.DocumentNo))
                                    //{
                                    //    int invNumber = 0;
                                    //    if (int.TryParse(item.DocumentNo, NumberStyles.Any, CultureInfo.InvariantCulture, out invNumber))
                                    //    {
                                    //    }
                                    //    supplierInvoice.SupplierInvoiceId = invNumber;
                                    //}
                                    string invoiceNumber = supplierInvoice.InvoiceNumber;
                                    if (string.IsNullOrEmpty(invoiceNumber))
                                    {
                                        invoiceNumber = item.DocumentNo;
                                    }

                                    List<WarehouseOrder> supplierOrders = new List<WarehouseOrder>();

                                    if (!string.IsNullOrEmpty(item.Description) && !string.IsNullOrWhiteSpace(item.Description))
                                    {
                                        //if no orderid was set, then check if supplier order numbers are referenced
                                        var extractedSupplierNumbers = ExtractSupplierOrderNumbers(item.Description);
                                        if (extractedSupplierNumbers != null && extractedSupplierNumbers.Any())
                                        {
                                            foreach (var extractedSupplierNumber in extractedSupplierNumbers)
                                            {
                                                if (!string.IsNullOrEmpty(extractedSupplierNumber) && !string.IsNullOrWhiteSpace(extractedSupplierNumber))
                                                {
                                                    var supplierOrderObj = warehouseOrderRepository.GetSingle(x => !string.IsNullOrEmpty(x.Number) && x.Number.Trim().ToLower() == extractedSupplierNumber.Trim().ToLower());
                                                    if (supplierOrderObj != null && !supplierOrders.Any(x => x.Id == supplierOrderObj.Id))
                                                    {
                                                        supplierOrders.Add(supplierOrderObj);
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    if ((supplierInvoice.OrderId != null && supplierInvoice.OrderId > 0) || supplierOrders.Count > 0)
                                    {
                                        supplierInvoice.InvoiceNumber = invoiceNumber;
                                        supplierInvoice.AccountCode = item.AccountCode.ToString();
                                        supplierInvoice.InvoiceFrom = Constants.POWEROFFICE;
                                        supplierInvoice.VoucherNo = item.VoucherNo.ToString();
                                        supplierInvoice.SyncedOn = DateTime.Now;

                                        supplierInvoice.CurrencyCode = item.CurrencyCode;
                                        supplierInvoice.AmountInCurrency = item.CurrencyAmount;

                                        //set the voucher no as the supplierinvoiceid, since that is the unique field from PO
                                        supplierInvoice.SupplierInvoiceId = item.VoucherNo;

                                        supplierInvoice = tripletexSupplierInvoiceRepo.Add(supplierInvoice);

                                        var powerOfficeOrderLines = new List<TripletexOrderLine>();
                                        if (!string.IsNullOrEmpty(supplierInvoice.OrderLines))
                                        {
                                            powerOfficeOrderLines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(supplierInvoice.OrderLines);
                                        }
                                        //auto import if enabled
                                        if (autoImportSuppplierIvoiceEnabled && powerOfficeOrderLines.Count > 0)
                                        {

                                            var orderObj = orderRepository.GetById((int)supplierInvoice.OrderId);
                                            if (orderObj != null)
                                            {
                                                var projectObj = projectRepository.GetById(orderObj.Project_Id ?? 0);
                                                if (projectObj != null && projectObj.HasSupplierInvoiceAutoImport != null && (bool)projectObj.HasSupplierInvoiceAutoImport)
                                                {
                                                    var orderProducts = new List<OrderProduct>();
                                                    foreach (var orderLine in powerOfficeOrderLines)
                                                    {
                                                        var orderProduct = new OrderProduct();
                                                        orderProduct.OrderId = orderObj.Id;
                                                        orderProduct.Discount = 0; // orderObj.Products_Discount != null ? (decimal)orderObj.Products_Discount :
                                                        orderProduct.UserId = 0;
                                                        orderProduct.Product_Text = orderLine.description;
                                                        if (string.IsNullOrEmpty(orderProduct.Product_Text) && orderLine.product != null)
                                                        {
                                                            orderProduct.Product_Text = orderLine.product.name;
                                                        }
                                                        orderProduct.ProductNumber = orderLine.productnumber;
                                                        orderProduct.ProductId = orderLine.DigitoolProductId;
                                                        orderProduct.Qty = orderLine.count;
                                                        orderProduct.DateUsed = DateTime.Today;
                                                        orderProduct.Cost = orderLine.unitCostCurrency;
                                                        orderProduct.Earning_Percentage = 0; // orderObj.Earning_Percentage
                                                        orderProduct.Price = orderLine.unitPriceExcludingVatCurrency;
                                                        orderProduct.Supplier_InvoiceId = (int)supplierInvoice.SupplierInvoiceId;
                                                        orderProduct.Supplier_InvoiceNumber = supplierInvoice.InvoiceNumber;
                                                        orderProduct.Comments = string.Empty;

                                                        orderProducts.Add(orderProduct);
                                                    }

                                                    orderProducts = orderPorductRepository.AddMultiple(orderProducts);

                                                    OrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration);
                                                    orderOverviewServices.AddOrUpdateFromProduct(orderProducts, tenant);

                                                    supplierInvoice.IsImported = true;
                                                    supplierInvoice.OrderId = orderObj.Id;
                                                    supplierInvoice = tripletexSupplierInvoiceRepo.Update(supplierInvoice);
                                                }

                                            }
                                        }

                                        if (supplierOrders.Count > 0)
                                        {
                                            foreach (var supplierOrder in supplierOrders)
                                            {
                                                SupplierInvoiceAndOrder supplierInvoiceAndOrder = new SupplierInvoiceAndOrder();
                                                supplierInvoiceAndOrder.SupplierInvoiceId = supplierInvoice.Id;
                                                supplierInvoiceAndOrder.SupplierOrderId = supplierOrder.Id;
                                                supplierInvoiceAndOrderRepo.Add(supplierInvoiceAndOrder);


                                                //update the currencyrate value on the supplier order
                                                var allRelatedInvoices = supplierInvoiceAndOrderRepo.GetMultiple(x => x.SupplierOrderId == supplierOrder.Id);
                                                var allSupplierInvoiceIds = allRelatedInvoices.Select(x => x.SupplierInvoiceId).ToList();
                                                var relatedSupplierInvoices = tripletexSupplierInvoiceRepo.GetMultiple(x => allSupplierInvoiceIds.Contains(x.Id));
                                                decimal totalAmount = relatedSupplierInvoices.Sum(x => (x.Amount ?? 0) * -1);//doing -1 since we are converting the amount to *-1 in prev codes.
                                                decimal totalAmountInCurrency = relatedSupplierInvoices.Sum(x => x.AmountInCurrency ?? 0);
                                                var exchangeRate = Math.Round(totalAmount / totalAmountInCurrency, 5, MidpointRounding.AwayFromZero);
                                                supplierOrder.CurrencyExchangeRate = exchangeRate;
                                                warehouseOrderRepository.Update(supplierOrder);

                                                //need to update the supplier order's products price as well, and their history as well
                                                if (exchangeRate > 1)
                                                {
                                                    var warehouseOrderItems = warehouseOrderItemsRepository.GetMultiple(x => x.OrderId == supplierOrder.Id);

                                                    if (warehouseOrderItems.Any())
                                                    {
                                                        var priceHistories = productStockHistoryRepository.GetMultiple(x => x.OrderId == supplierOrder.Id && x.Type == "warehouse");

                                                        foreach (var warehouseOrderItem in warehouseOrderItems)
                                                        {
                                                            warehouseOrderItem.CostPriceNOK = Math.Round((warehouseOrderItem.CostPrice ?? 0) * exchangeRate, 2, MidpointRounding.AwayFromZero);

                                                            warehouseOrderItem.DiscountedNOK = Math.Round((warehouseOrderItem.Discounted ?? 0) * exchangeRate, 2, MidpointRounding.AwayFromZero);

                                                            warehouseOrderItemsRepository.Update(warehouseOrderItem);

                                                            //update the receivedorderitem
                                                            var receivedOrderItems = warehouseReceivedOrderRepository.GetMultiple(x => x.OrderItemId == warehouseOrderItem.Id);
                                                            if (receivedOrderItems.Any())
                                                            {
                                                                foreach (var receivedOrderItem in receivedOrderItems)
                                                                {
                                                                    receivedOrderItem.CostPriceNOK = Math.Round((receivedOrderItem.CostPrice ?? 0) * exchangeRate, 2, MidpointRounding.AwayFromZero);
                                                                    receivedOrderItem.DiscountedNOK = Math.Round((receivedOrderItem.Discounted ?? 0) * exchangeRate, 2, MidpointRounding.AwayFromZero);
                                                                    warehouseReceivedOrderRepository.Update(receivedOrderItem);
                                                                }
                                                            }

                                                            //update the product price history
                                                            if (priceHistories.Any())
                                                            {
                                                                var historyObjs = priceHistories.Where(x => x.ProductId == warehouseOrderItem.ProductId && x.OrderItemId == warehouseOrderItem.Id);
                                                                if (historyObjs.Any())
                                                                {
                                                                    foreach (var historyObj in historyObjs)
                                                                    {
                                                                        historyObj.CostPriceNOK = warehouseOrderItem.CostPriceNOK;
                                                                        historyObj.DiscountedNOK = warehouseOrderItem.DiscountedNOK;
                                                                        productStockHistoryRepository.Update(historyObj);
                                                                    }
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }

                                        allSupplierIvoices.Add(supplierInvoice);
                                    }
                                    Thread.Sleep(2000);
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error(ex.ToString());
                            }
                        }

                    }

                    powerofficeConfigObj.SupplierInvoicesSyncedAt = currentDate;
                    powerofficeConfigRepo.Update(powerofficeConfigObj);
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToString());
            }
        }

        private List<string> ExtractSupplierOrderNumbers(string descriptionText)
        {
            string pattern = @"\bL\w*\b";

            MatchCollection matches = Regex.Matches(descriptionText, pattern);
            List<string> wordsStartingWithL = new List<string>();

            foreach (Match match in matches)
            {
                wordsStartingWithL.Add(match.Value);
            }
            return wordsStartingWithL;
        }

        public void Test(Tenant tenantObj)
        {
            try
            {
                var powerofficeConfigObj = new PowerOfficeConfiguration();
                powerofficeConfigObj.ApplicationKey = "3cc55ae4-4449-45ba-9471-de4c1c22b5c6";
                powerofficeConfigObj.ClientKey = "e57be023-4d82-402c-a52f-b23510b30173";//urd klima    // "86c0c513-c48a-438c-aac6-a9cdc200acb1";//scanlift
                powerofficeConfigObj.Environment = 3;

                var api = Authenticate(powerofficeConfigObj).Result;

                var client = api.Client.Get();

                Console.WriteLine("client:" + client.Name);

                DateTime syncFrom = new DateTime(2024, 12, 1);//
                DateTime syncTill = new DateTime(2024, 12, 30);
                var entries = api.Reporting.AccountTransactions.Get(syncFrom, syncTill);//.Where(x => x.ProjectCode == "10070" || x.ProjectCode == "60130" || x.ProjectCode == "60101" || x.ProjectCode == "10074");


                DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepository = new DBRepository<TripletexSupplierInvoice>(_configuration, tenantObj);

                int count = 0;
                foreach (var item in entries)
                {
                    //&& item.DocumentNo == "18277"
                    if (item.Id > 0 && (item.VoucherType == GoApi.Common.VoucherType.IncomingInvoice || item.VoucherType == GoApi.Common.VoucherType.IncomingCreditNote) && item.VoucherNo == 32189)// )//&& item.VoucherNo == 73 // && item.VoucherNo == 3653
                    {
                        Console.WriteLine($"doc no: {item.DocumentNo}, vo.no: {item.VoucherNo}");
                        try
                        {
                            count++;
                            Console.WriteLine($"{count}) Id:{item.Id}, Project num: {item.ProjectCode}, Voucher NO: {item.VoucherNo}, Invoice NO: {item.DocumentNo} invoice, Amount = {item.Amount}, Amount In Currency = {item.CurrencyAmount}");

                            var filePath = Path.GetTempPath();

                            var imgStream = api.Blob.GetVoucherImage(item.VoucherNo, 1);
                            var imgFilePath = Path.Combine(filePath, $"{item.VoucherNo}.jpeg");

                            using (var fileStream = File.Create(imgFilePath))
                            {
                                imgStream.Seek(0, SeekOrigin.Begin);
                                imgStream.CopyTo(fileStream);
                            }

                            var stream = api.Blob.GetVoucherEhf(item.VoucherNo);
                            var ehfFilePath = Path.Combine(filePath, $"{item.VoucherNo}.ehf");

                            using (var fileStream = File.Create(ehfFilePath))
                            {
                                stream.Seek(0, SeekOrigin.Begin);
                                stream.CopyTo(fileStream);
                            }

                            var allOrders = new List<DTO_OrderSimplifiedModel>();

                            var allProducts = new List<DTO_ProductSimplifiedModel>();
                            //Log.Info($"Voucher : {item.VoucherNo}");
                            var supplierInvoice = ImportFromEHFXml(tenantObj, ehfFilePath, allOrders, allProducts);

                            //string orderNrStrVal = string.Empty;

                            //if (!string.IsNullOrEmpty(item.ProjectCode))
                            //{
                            //    orderNrStrVal = item.ProjectCode;
                            //}
                            //else if (!string.IsNullOrEmpty(item.VoucherReference))
                            //{
                            //    orderNrStrVal = item.VoucherReference;
                            //}

                            //if (!string.IsNullOrEmpty(orderNrStrVal) && orderNrStrVal.Contains("."))
                            //{
                            //    orderNrStrVal = orderNrStrVal.Split('.')[1];
                            //}

                            //supplierInvoice.OrderId = 66134;
                            //supplierInvoice.InvoiceNumber = item.DocumentNo;
                            //supplierInvoice.AccountCode = item.AccountCode.ToString();
                            //supplierInvoice.InvoiceFrom = Constants.POWEROFFICE;
                            //supplierInvoice.VoucherNo = item.VoucherNo.ToString();
                            //supplierInvoice.SyncedOn = DateTime.Now;

                            ////set the voucher no as the supplierinvoiceid, since that is the unique field from PO
                            //supplierInvoice.SupplierInvoiceId = item.VoucherNo;

                            //supplierInvoice = tripletexSupplierInvoiceRepository.Add(supplierInvoice);

                            if (supplierInvoice == null || supplierInvoice.OrderId == null || supplierInvoice.OrderId == 0)
                            {
                                supplierInvoice = ConstructInvoiceFromPOObject(item, allOrders);
                            }

                            //if (supplierInvoice.OrderId == null || supplierInvoice.OrderId == 0)
                            //{
                            //    string orderNrStrVal = string.Empty;

                            //    if (!string.IsNullOrEmpty(item.ProjectCode))
                            //    {
                            //        orderNrStrVal = item.ProjectCode;
                            //    }
                            //    else if (!string.IsNullOrEmpty(item.VoucherReference))
                            //    {
                            //        orderNrStrVal = item.VoucherReference;
                            //    }
                            //    int orderNumber = 0;
                            //    if (int.TryParse(orderNrStrVal, NumberStyles.Any, CultureInfo.InvariantCulture, out orderNumber))
                            //    {
                            //    }
                            //    if (orderNumber > 0)
                            //    {
                            //        var orderObj = allOrders.Find(x => x.Number != null && x.Number == orderNumber);
                            //        if (orderObj != null)
                            //        {
                            //            supplierInvoice.OrderId = orderObj.Id;
                            //        }
                            //    }
                            //}
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine(ex.ToString());
                        }

                    }
                }


                //var filePath = Path.GetTempPath();

                //DBRepository<OrderOverview> oldorderOverviewRepository = new DBRepository<OrderOverview>("UrdalLiveBackup");
                //var oldRecords = oldorderOverviewRepository.GetMultiple(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == 0);
                //Console.WriteLine(oldRecords.Count);


                //DBRepository<OrderOverview> orderOverviewRepository = new DBRepository<OrderOverview>("Urdal");
                //var allOrderLines = orderOverviewRepository.GetMultiple(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == 0);

                //DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>("Urdal");
                //var allInvoices = tripletexSupplierInvoiceRepo.GetAll();

                //foreach (var line in oldRecords)
                //{
                //    var orderLineObj = allOrderLines.FirstOrDefault(x => x.Id == line.Id);
                //    if(orderLineObj != null)
                //    {
                //        var suppInvoiceObj = allInvoices.FirstOrDefault(x => x.VoucherNo == line.Supplier_InvoiceNumber);
                //        if(suppInvoiceObj != null)
                //        {
                //            orderLineObj.Supplier_InvoiceNumber = suppInvoiceObj.InvoiceNumber;
                //            orderOverviewRepository.Update(orderLineObj);
                //        }
                //    }
                //}


                //var invoiceswithoutNumber = tripletexSupplierInvoiceRepo.GetMultiple(x => x.OrderId != null && x.OrderId != 0 && x.SupplierInvoiceId == 0);
                //Console.WriteLine(invoiceswithoutNumber.Count);


                //foreach (var invoice in invoiceswithoutNumber)
                //{
                //    if (!string.IsNullOrEmpty(invoice.OrderLines))
                //    {
                //        var currrentOrderLines = allOrderLines.Where(x => x.Order_Id == invoice.OrderId);
                //        var invoiceLines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(invoice.OrderLines);
                //        foreach (var item in invoiceLines)
                //        {
                //            var lineObj = currrentOrderLines.FirstOrDefault(x => x.Order_Id == invoice.OrderId && !string.IsNullOrEmpty(x.Description) && !string.IsNullOrEmpty(x.Number) 
                //            && x.Description == item.description && x.Number == item.productnumber && x.Qty != null && x.Qty == (decimal)item.count);
                //            if(lineObj != null)
                //            {
                //                lineObj.Supplier_InvoiceNumber = invoice.InvoiceNumber;
                //                orderOverviewRepository.Update(lineObj);
                //            }
                //        }
                //    }

                //}

                ////var allOrders = orderRepository.GetAll();

                //var powerofficeConfigObj = new PowerOfficeConfiguration()
                //{
                //    ApplicationKey = "3cc55ae4-4449-45ba-9471-de4c1c22b5c6", //"6f30da37-836c-49a4-b890-40e3fbdc0c67",//   //
                //    ClientKey = "74172c19-559d-4c87-839e-2afad541cdb4", //"49ebea66-67c2-4a90-a76a-c8e9f6308cf8", // //"fb9643cc-1bb2-46a4-ab29-7b187099a524"; //
                //    Environment = 3
                //};

                //var api = Authenticate(powerofficeConfigObj).Result;

                //int count = 0;
                //foreach (var item in invoicesWithoutNumber)
                //{
                //    try
                //    {
                //        long voucherNo = 0;
                //        if (long.TryParse(item.VoucherNo, NumberStyles.Any, CultureInfo.InvariantCulture, out voucherNo))
                //        {
                //            Console.WriteLine($"Voucher : {voucherNo}");
                //            count++;
                //            Console.WriteLine(count);
                //            var stream = api.Blob.GetVoucherEhf(voucherNo);
                //            var ehfFilePath = Path.Combine(filePath, $"{voucherNo}.ehf");

                //            using (var fileStream = File.Create(ehfFilePath))
                //            {
                //                stream.Seek(0, SeekOrigin.Begin);
                //                stream.CopyTo(fileStream);
                //            }

                //            var supplierInvoice = ImportFromEHFXml(ehfFilePath, new List<Order>());
                //            if (!string.IsNullOrEmpty(supplierInvoice.InvoiceNumber))
                //            {
                //                item.InvoiceNumber = supplierInvoice.InvoiceNumber;
                //                tripletexSupplierInvoiceRepo.Update(item);
                //            }
                //        }
                //    }
                //    catch(Exception ex)
                //    {
                //        Console.WriteLine(ex.ToString());
                //    }
                //}


                ////DateTime syncFrom = new DateTime(2022, 11, 08);
                ////var results = api.Reporting.AccountTransactions.Get(syncFrom, syncFrom.AddDays(1));

                ////foreach (var item in results)
                ////{
                ////    if (item.Id > 0 && item.VoucherType == GoApi.Common.VoucherType.IncomingInvoice)// && item.VoucherNo == 3653
                ////    {
                ////        if (item.VoucherNo == voucherNo)
                ////        {

                ////        }
                ////    }
                ////}



            }
            catch (Exception ex)
            {

            }
        }

        public TripletexSupplierInvoice ConstructInvoiceFromPOObject(AccountTransaction item, IEnumerable<DTO_OrderSimplifiedModel> orders)
        {
            var newSupplierInvoiceObj = new TripletexSupplierInvoice();

            var orderObj = orders.FirstOrDefault(x => x.Number != null && x.Number.Value.ToString() == item.ProjectCode);
            if (orderObj != null)
            {
                newSupplierInvoiceObj.OrderId = orderObj.Id;
            }

            newSupplierInvoiceObj.InvoiceDate = item.Date.ToString("yyyy-MM-dd");//save it in db date format
            newSupplierInvoiceObj.InvoiceNumber = item.DocumentNo;
            int value = 0;
            if (int.TryParse(newSupplierInvoiceObj.InvoiceNumber, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
            {
                newSupplierInvoiceObj.SupplierInvoiceId = value;
            }
            // newSupplierInvoiceObj.SupplierName = item.SupplierAccountNo;
            newSupplierInvoiceObj.AmountExcludingVat = item.Amount * -1;
            newSupplierInvoiceObj.Amount = item.Amount * -1;

            List<TripletexOrderLine> orderProducts = new List<TripletexOrderLine>();

            TripletexOrderLine orderProduct = new TripletexOrderLine();
            orderProduct.count = 1;
            orderProduct.unitCostCurrency = newSupplierInvoiceObj.Amount ?? 0;
            orderProduct.unitPriceExcludingVatCurrency = newSupplierInvoiceObj.Amount ?? 0;
            orderProduct.description = "Sum";

            orderProducts.Add(orderProduct);

            newSupplierInvoiceObj.OrderLines = JsonConvert.SerializeObject(orderProducts);

            return newSupplierInvoiceObj;
        }

        public TripletexSupplierInvoice ImportFromEHFXml(Tenant tenant, string filePath, IEnumerable<DTO_OrderSimplifiedModel> orders, IEnumerable<DTO_ProductSimplifiedModel> allProducts)
        {
            string urdalTenantDomain = "urdal";
            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreWhitespace = true;

                XmlDocument document = new XmlDocument();
                document.Load(filePath);

                var newSupplierInvoiceObj = new TripletexSupplierInvoice();

                var issueDateNodes = document.GetElementsByTagName("cbc:IssueDate");
                if (issueDateNodes != null && issueDateNodes.Count > 0)
                {
                    newSupplierInvoiceObj.InvoiceDate = issueDateNodes[0].InnerText;
                }

                var idNodes = document.GetElementsByTagName("cbc:ID");
                if (idNodes != null && idNodes.Count > 0)
                {
                    var invoiceNumber = idNodes[0].InnerText;
                    if (!string.IsNullOrEmpty(invoiceNumber))
                    {
                        newSupplierInvoiceObj.InvoiceNumber = invoiceNumber;
                        int value = 0;
                        if (int.TryParse(invoiceNumber, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                        {
                            newSupplierInvoiceObj.SupplierInvoiceId = value;
                        }
                    }
                }

                var orderRefNodes = document.GetElementsByTagName("cac:OrderReference");
                if (orderRefNodes != null && orderRefNodes.Count > 0)
                {
                    var orderRefNode = orderRefNodes[0];
                    if (orderRefNode.HasChildNodes)
                    {
                        foreach (XmlNode item in orderRefNode.ChildNodes)
                        {
                            if (item.Name == "cbc:ID")
                            {
                                int orderNumber = 0;

                                if (!string.IsNullOrEmpty(item.InnerText) && item.InnerText.Contains("."))
                                {
                                    item.InnerText = item.InnerText.Split('.')[1];
                                }

                                if (int.TryParse(item.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out orderNumber))
                                {
                                }
                                if (orderNumber > 0)
                                {
                                    var orderObj = orders.FirstOrDefault(x => x.Number != null && x.Number == orderNumber);
                                    if (orderObj != null)
                                    {
                                        newSupplierInvoiceObj.OrderId = orderObj.Id;
                                    }
                                    else
                                    {
                                        Log.Info($"{newSupplierInvoiceObj.SupplierInvoiceId} with invoice date {newSupplierInvoiceObj.InvoiceDate} has order.nr {orderNumber} which is not found!");
                                    }
                                }
                            }
                        }
                    }
                }

                //extract supplier
                var supplierRefNodes = document.GetElementsByTagName("cac:AccountingSupplierParty");
                if (supplierRefNodes != null && supplierRefNodes.Count > 0)
                {
                    var topNode = supplierRefNodes[0];
                    if (topNode.HasChildNodes)
                    {
                        foreach (XmlNode item in topNode)
                        {
                            if (item.Name == "cac:Party")
                            {
                                if (item.HasChildNodes)
                                {
                                    foreach (XmlNode childNode in item.ChildNodes)
                                    {
                                        if (childNode.Name == "cac:PartyName")
                                        {
                                            foreach (XmlNode nameNode in childNode.ChildNodes)
                                            {
                                                if (nameNode.Name == "cbc:Name")
                                                {
                                                    string supplierName = nameNode.InnerText;
                                                    newSupplierInvoiceObj.SupplierName = supplierName;
                                                    break;
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

                //extract total
                var totalNode = document.GetElementsByTagName("cac:LegalMonetaryTotal");
                if (totalNode != null && totalNode.Count > 0)
                {
                    var topNode = totalNode[0];
                    if (topNode.HasChildNodes)
                    {
                        foreach (XmlNode item in topNode)
                        {
                            if (item.Name == "cbc:TaxExclusiveAmount")
                            {
                                decimal amount = 0;
                                if (decimal.TryParse(item.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
                                {
                                    newSupplierInvoiceObj.AmountExcludingVat = amount;
                                }
                                else if (decimal.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out amount))
                                {
                                    newSupplierInvoiceObj.AmountExcludingVat = amount;
                                }
                            }
                            if (item.Name == "cbc:TaxInclusiveAmount")
                            {
                                decimal amount = 0;
                                if (decimal.TryParse(item.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out amount))
                                {
                                    newSupplierInvoiceObj.Amount = amount;
                                }
                                else if (decimal.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out amount))
                                {
                                    newSupplierInvoiceObj.Amount = amount;
                                }
                            }
                        }
                    }
                }

                List<TripletexOrderLine> orderProducts = new List<TripletexOrderLine>();
                var nodes = document.GetElementsByTagName("cac:InvoiceLine");
                if (nodes != null && nodes.Count > 0)
                {
                    decimal totalValue = 0;
                    foreach (XmlNode parentNode in nodes)
                    {
                        TripletexOrderLine orderProduct = new TripletexOrderLine();
                        foreach (XmlNode node in parentNode.ChildNodes)
                        {
                            decimal countValue = 0;
                            decimal vatValue = 0;
                            switch (node.Name)
                            {
                                case "cbc:InvoicedQuantity":
                                    if (decimal.TryParse(node.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out countValue))
                                    {
                                        orderProduct.count = countValue;
                                    }
                                    else if (decimal.TryParse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out countValue))
                                    {
                                        orderProduct.count = countValue;
                                    }
                                    break;
                                case "cbc:LineExtensionAmount":
                                    decimal lineExtensionAmount = 0;
                                    if (decimal.TryParse(node.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out totalValue))
                                    {
                                        lineExtensionAmount = totalValue;
                                    }
                                    else if (decimal.TryParse(node.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out totalValue))
                                    {
                                        lineExtensionAmount = totalValue;
                                    }

                                    if (lineExtensionAmount != 0 && orderProduct.count != 0)
                                    {
                                        lineExtensionAmount = Math.Round(lineExtensionAmount / orderProduct.count, 2);
                                        orderProduct.unitCostCurrency = lineExtensionAmount;
                                        orderProduct.amountExcludingVatCurrency = lineExtensionAmount;
                                    }

                                    break;
                                case "cac:Item":
                                    if (node.HasChildNodes)
                                    {
                                        foreach (XmlNode item in node.ChildNodes)
                                        {
                                            //if (item.Name == "cbc:Description")
                                            //{
                                            //    orderProduct.Comments = item.InnerText;
                                            //}
                                            if (item.Name == "cbc:Name")
                                            {
                                                orderProduct.description = item.InnerText;
                                            }

                                            if (item.Name == "cac:SellersItemIdentification")
                                            {
                                                if (item.HasChildNodes)
                                                {
                                                    foreach (XmlNode numberNode in item.ChildNodes)
                                                    {
                                                        if (numberNode.Name == "cbc:ID")
                                                        {
                                                            orderProduct.productnumber = numberNode.InnerText;
                                                        }
                                                    }
                                                }
                                            }
                                            if (item.Name == "cac:ClassifiedTaxCategory" && tenant.Domain == urdalTenantDomain)//do this only for urdal tenant
                                            {
                                                if (item.HasChildNodes)
                                                {
                                                    foreach (XmlNode taxNode in item.ChildNodes)
                                                    {
                                                        if (taxNode.Name == "cbc:Percent")
                                                        {
                                                            if (decimal.TryParse(taxNode.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out vatValue))
                                                            {
                                                                orderProduct.vat = vatValue;
                                                            }
                                                            else if (decimal.TryParse(taxNode.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out vatValue))
                                                            {
                                                                orderProduct.vat = vatValue;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                    break;
                                case "cac:Price":
                                    if (node.HasChildNodes && tenant.Domain == urdalTenantDomain)//do this only for urdal
                                    {
                                        decimal value = 0;
                                        foreach (XmlNode item in node.ChildNodes)
                                        {
                                            decimal price = 0;
                                            if (item.Name == "cbc:PriceAmount")
                                            {
                                                if (decimal.TryParse(item.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                                                {
                                                    price = value;
                                                }
                                                else if (decimal.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                                                {
                                                    price = value;
                                                }
                                                orderProduct.unitCostCurrency = price;
                                            }
                                            decimal baseQty = 0;
                                            if (item.Name == "cbc:BaseQuantity")
                                            {
                                                if (decimal.TryParse(item.InnerText, NumberStyles.Any, CultureInfo.InvariantCulture, out value))
                                                {
                                                    baseQty = value;
                                                }
                                                else if (decimal.TryParse(item.InnerText, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
                                                {
                                                    baseQty = value;
                                                }
                                            }
                                            if (baseQty > 0)
                                            {
                                                orderProduct.unitCostCurrency = Math.Round(orderProduct.unitCostCurrency / baseQty, 2, MidpointRounding.AwayFromZero);
                                            }
                                        }
                                    }
                                    break;
                                default:
                                    break;
                            }

                        }

                        //calculate the discount
                        if (orderProduct.unitCostCurrency != orderProduct.unitPriceExcludingVatCurrency && tenant.Domain == urdalTenantDomain)//do this only for urdal
                        {
                            //if the prices are different, the find the discount percentage
                            orderProduct.discount = calculateDiscountPercentage(orderProduct.count, orderProduct.unitCostCurrency, totalValue);
                        }

                        if (allProducts != null && string.IsNullOrEmpty(orderProduct.productnumber) && !string.IsNullOrEmpty(orderProduct.description))
                        {
                            var productObj = allProducts.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Trim() == orderProduct.description.ToLower().Trim());
                            if (productObj != null)
                            {
                                orderProduct.DigitoolProductId = productObj.Id;
                                orderProduct.productnumber = productObj.Number;
                            }
                        }
                        orderProduct.unitPriceExcludingVatCurrency = orderProduct.unitCostCurrency;

                        orderProducts.Add(orderProduct);
                    }
                }

                newSupplierInvoiceObj.OrderLines = JsonConvert.SerializeObject(orderProducts);

                return newSupplierInvoiceObj;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        private decimal calculateDiscountPercentage(decimal qty, decimal perUnitPrice, decimal totalPrice)
        {
            var originalTotal = qty * perUnitPrice;
            // Calculate the discount amount
            decimal discountAmount = originalTotal - totalPrice;

            // Calculate the discount percentage
            decimal discountPercentage = (discountAmount / originalTotal) * 100;
            discountPercentage = Math.Round(discountPercentage, 1, MidpointRounding.AwayFromZero);
            return discountPercentage;
        }

        private string downloadSupplierInvoiceImage(PowerOfficeConfiguration powerofficeConfigObj, long voucherNo, string filePath)
        {
            var api = Authenticate(powerofficeConfigObj).Result;
            var imgStream = api.Blob.GetVoucherImage(voucherNo, 1);
            var imgFilePath = Path.Combine(filePath, $"{voucherNo}.jpeg");

            using (var fileStream = File.Create(imgFilePath))
            {
                imgStream.Seek(0, SeekOrigin.Begin);
                imgStream.CopyTo(fileStream);
            }
            return imgFilePath;
        }

        #region Send Manual Journal for Cost

        public void SendManualJournalsForCost(Tenant tenant)
        {
            ManualJournalVoucher invoicenNew;
            ManualJournalVoucher outgoingInvoice = new ManualJournalVoucher();
            try
            {
                DBRepository<PowerOfficeConfiguration> powerofficeConfigRepo = new DBRepository<PowerOfficeConfiguration>(_configuration, tenant);
                var _powerOfficeConfiguration = powerofficeConfigRepo.GetSingle(x => x.Id > 0);
                // FOR TESTING PURPOSE ALONE
                if (_powerOfficeConfiguration == null)
                {
                    throw new Exception("PowerOffice configuration not found!");
                }
                var api = Authenticate(_powerOfficeConfiguration).Result;

                DBRepository<CostAccount> _costAccountsRepository = new DBRepository<CostAccount>(_configuration, tenant);
                DBRepository<OrderOverview> _orderOverviewsRepository = new DBRepository<OrderOverview>(_configuration, tenant);
                DBRepository<OrderEquipment> _orderEquipmentsRepository = new DBRepository<OrderEquipment>(_configuration, tenant);
                DBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, tenant);
                DBRepository<Customer> _customerManipulations = new DBRepository<Customer>(_configuration, tenant);
                DBRepository<PowerOfficeDepartmentCode> _powerOfficeDepartmentCodeRepository = new DBRepository<PowerOfficeDepartmentCode>(_configuration, tenant);
                DBRepository<OrderOverviewIntegrationReference> _orderOverviewIntegrationReferences = new DBRepository<OrderOverviewIntegrationReference>(_configuration, tenant);
                DBProcedureRepository dBProcedureRepository = new DBProcedureRepository(_configuration, tenant);
                DBRepository<Order> _ordersRepository = new DBRepository<Order>(_configuration, tenant);
                DBRepository<CurrencyList> _currencyListRepository = new DBRepository<CurrencyList>(_configuration, tenant);
                DBRepository<Currency> _currencyRepository = new DBRepository<Currency>(_configuration, tenant);
                DBRepository<Product> productsRepository = new DBRepository<Product>(_configuration, tenant);
                DBRepository<WorkType> workTypeRepository = new DBRepository<WorkType>(_configuration, tenant);
                DBRepository<SalesAccount> salesAccountRepository = new DBRepository<SalesAccount>(_configuration, tenant);


                var allCostAccounts = _costAccountsRepository.GetAll();

                var orderlinesTObeSynced = dBProcedureRepository.GetUnSyncedOrderOverviewsForPOCostVoucherSYNC();

                if (orderlinesTObeSynced != null && orderlinesTObeSynced.Any())
                {
                    var groupedByOrderList = orderlinesTObeSynced.GroupBy(x => x.Order_Id);
                    foreach (var groupedByOrder in groupedByOrderList)
                    {
                        var orderObj = _ordersRepository.GetById(groupedByOrder.Key);

                        if(orderObj == null)
                        {
                            continue;//if order is not found, the continue to next order
                        }

                        //set equipment references
                        if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
                        {
                            var orderEquipmentObj = _orderEquipmentsRepository.GetSingle(x => x.Order_Id == orderObj.Id);
                            if (orderEquipmentObj != null)
                            {
                                var equipment = _equipmentRepository.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
                                if (equipment != null)
                                {
                                    var dimensionCode = MakSureCustomDimensionExists(equipment, _powerOfficeConfiguration, _equipmentRepository);
                                    if (!string.IsNullOrEmpty(dimensionCode))
                                    {
                                        var dimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                                        if (dimensionOrdinal == 1)
                                        {
                                            outgoingInvoice.Dim1Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 2)
                                        {
                                            outgoingInvoice.Dim2Code = dimensionCode;
                                        }
                                        else if (dimensionOrdinal == 3)
                                        {
                                            outgoingInvoice.Dim3Code = dimensionCode;
                                        }

                                    }
                                }
                            }
                        }

                        string currencyCode = _powerOfficeConfiguration.CurrencyCode;

                        double currencyExchangeRate = 1;

                        if (orderObj.InvoiceCurrencyId != null && orderObj.InvoiceCurrencyId != 0)
                        {
                            var currencyListObj = _currencyListRepository.GetById((int)orderObj.InvoiceCurrencyId);
                            if (currencyListObj != null)
                            {
                                currencyCode = currencyListObj.Name ?? currencyCode;

                                //get currency exchange rate
                                var currencies = _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                                if (currencyExchangeRateObj != null)
                                {
                                    currencyExchangeRate = (double)currencyExchangeRateObj.ExchangeRate;
                                }
                            }
                        }

                        outgoingInvoice.CurrencyCode = currencyCode;

                        string departmentCode = _powerOfficeConfiguration.DepartmentCode;
                        if (orderObj != null && orderObj.PowerOfficeDepartmentCodeId != null && orderObj.PowerOfficeDepartmentCodeId != 0)
                        {
                            var powerOfficeDepartmentCodeObj = _powerOfficeDepartmentCodeRepository.GetById((int)orderObj.PowerOfficeDepartmentCodeId);
                            if (powerOfficeDepartmentCodeObj != null && !string.IsNullOrEmpty(powerOfficeDepartmentCodeObj.Code))
                            {
                                departmentCode = powerOfficeDepartmentCodeObj.Code;
                            }
                        }
                        outgoingInvoice.DepartmentCode = departmentCode;

                        outgoingInvoice.VoucherDate = DateTime.Today;

                        if (orderObj != null && !string.IsNullOrEmpty(orderObj.PowerOfficeId))
                        {
                            var poId = CommonHelper.ParseStringToLong(orderObj.PowerOfficeId);
                            if (poId != 0)
                            {
                                try
                                {
                                    var poProject = api.Project.Get(poId);
                                    if (poProject != null)
                                    {
                                        outgoingInvoice.ProjectCode = poProject.Code;
                                    }
                                }
                                catch { }
                            }
                        }
                        outgoingInvoice.Lines = new List<ManualJournalVoucherLine>();
                        var lines = new List<ManualJournalVoucherLine>();

                        // var products = _productManipulations.GetAll();
                        var powerOfficeProducts = api.Product.Get();

                        foreach (var item in groupedByOrder)
                        {
                            OutgoingInvoiceVoucherLine saleAccountLineInvoiceItem = new OutgoingInvoiceVoucherLine();

                            Product digitoolProductObj = null;

                            if (item.Product_Id != null && item.Product_Id != 0)
                            {
                                digitoolProductObj = productsRepository.GetById((int)item.Product_Id);
                            }

                            string External_Id = getInvoiceItemExternal_IdFromProductOrWorkType(item, _powerOfficeConfiguration, productsRepository, workTypeRepository, salesAccountRepository);
                            if (!string.IsNullOrEmpty(External_Id))
                            {
                                var poProductId = CommonHelper.ParseStringToLong(External_Id);
                                if (poProductId != 0)
                                {
                                    var powerOfficeProductObj = powerOfficeProducts.FirstOrDefault(x => x.Id == poProductId);
                                    if (powerOfficeProductObj != null)
                                    {
                                        saleAccountLineInvoiceItem.ProductCode = powerOfficeProductObj.Code;
                                        saleAccountLineInvoiceItem.Description = item.Description;
                                    }
                                    else
                                    {
                                        try
                                        {
                                            var poProduct = api.Product.Get(poProductId);
                                            if (poProduct != null)
                                            {
                                                saleAccountLineInvoiceItem.ProductCode = poProduct.Code;
                                                saleAccountLineInvoiceItem.Description = item.Description;
                                            }
                                        }
                                        catch
                                        {

                                        }
                                    }
                                }
                            }
                            else if (!string.IsNullOrEmpty(item.Description))
                            {
                                saleAccountLineInvoiceItem.Description = item.Description;
                            }

                            //make sure the cost account id
                            if(item.CostAccountId == null || item.CostAccountId == 0)
                            {
                                if(digitoolProductObj != null && digitoolProductObj.CostAccountId != null && digitoolProductObj.CostAccountId != 0)
                                {
                                    item.CostAccountId = digitoolProductObj.CostAccountId;
                                }
                            }

                            if (item.CostAccountId != null && item.CostAccountId != 0)
                            {
                                //set cost account line 1
                                {

                                    ManualJournalVoucherLine invoiceItem = new ManualJournalVoucherLine();

                                    invoiceItem.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                                    invoiceItem.Description = saleAccountLineInvoiceItem.Description;

                                    invoiceItem.Amount = item.Cost ?? 0;// set the value in negative for costaccount
                                    invoiceItem.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                    var costAccountObj = allCostAccounts.FirstOrDefault(x => x.Id == item.CostAccountId);
                                    if (costAccountObj != null)
                                    {
                                        long accountCode = costAccountObj.AccountNumber;
                                        invoiceItem.AccountCode = accountCode;//
                                    }
                                    invoiceItem.Date = outgoingInvoice.VoucherDate;
                                    invoiceItem.CurrencyCode = outgoingInvoice.CurrencyCode;
                                    invoiceItem.CurrencyRate = currencyExchangeRate;
                                    invoiceItem.ProjectCode = outgoingInvoice.ProjectCode;

                                    lines.Add(invoiceItem);
                                }


                                //set cost account line 2
                                if (digitoolProductObj != null && digitoolProductObj.CostAccount2Id != null && digitoolProductObj.CostAccount2Id != 0)
                                {
                                    ManualJournalVoucherLine invoiceItemForCostAccount2 = new ManualJournalVoucherLine();

                                    invoiceItemForCostAccount2.ProductCode = saleAccountLineInvoiceItem.ProductCode;
                                    invoiceItemForCostAccount2.Description = saleAccountLineInvoiceItem.Description;

                                    invoiceItemForCostAccount2.Amount = item.Cost ?? 0 * -1;// set the value in positive for costaccount 2
                                    invoiceItemForCostAccount2.Quantity = item.Qty != null ? (decimal)item.Qty : 0;
                                    var costAccountObj = allCostAccounts.FirstOrDefault(x => x.Id == digitoolProductObj.CostAccount2Id);
                                    if (costAccountObj != null)
                                    {
                                        long accountCode = costAccountObj.AccountNumber;
                                        invoiceItemForCostAccount2.AccountCode = accountCode;//
                                    }

                                    invoiceItemForCostAccount2.Date = outgoingInvoice.VoucherDate;
                                    invoiceItemForCostAccount2.CurrencyCode = outgoingInvoice.CurrencyCode;
                                    invoiceItemForCostAccount2.CurrencyRate = currencyExchangeRate;
                                    invoiceItemForCostAccount2.ProjectCode = outgoingInvoice.ProjectCode;

                                    lines.Add(invoiceItemForCostAccount2);
                                }
                            }
                        }

                        outgoingInvoice.Lines = lines;//outgoingInvoice.ExternalImportReference = 
                        invoicenNew = api.Voucher.ManualJournal.Save(outgoingInvoice);

                        foreach (var item in groupedByOrder)
                        {
                            OrderOverviewIntegrationReference orderOverviewIntegrationReference = new OrderOverviewIntegrationReference();
                            orderOverviewIntegrationReference.OrderOverviewId = item.Id;
                            orderOverviewIntegrationReference.PowerOfficeId = invoicenNew.Id.ToString();
                            _orderOverviewIntegrationReferences.Add(orderOverviewIntegrationReference);
                        }
                    }
                }


            }
            catch
            {
                throw;
            }

        }

        public string MakSureCustomDimensionExists(Equipment equipment, PowerOfficeConfiguration _powerOfficeConfiguration, DBRepository<Equipment> _equipmentRepository)
        {
            if (_powerOfficeConfiguration.DoSyncDimension != null && (bool)_powerOfficeConfiguration.DoSyncDimension)
            {
                string equipmentNumber = equipment.Number;
                bool setSerialNumberAsDimValue = _powerOfficeConfiguration.SetEquipmentSerialNumberForDimSetting ?? false;
                if (setSerialNumberAsDimValue)
                {
                    equipmentNumber = equipment.Serial_Number;
                }
                if (!string.IsNullOrEmpty(equipmentNumber))
                {
                    var api = Authenticate(_powerOfficeConfiguration).Result;


                    if (equipment.PowerOffice_Dimension_Id != null && equipment.PowerOffice_Dimension_Id != 0)
                    {
                        //check if the dimension exists
                        try
                        {
                            var dimensionObj = api.CustomDimensionValues.Get((long)equipment.PowerOffice_Dimension_Id);
                            if (dimensionObj != null)
                            {
                                return dimensionObj.Code;
                            }
                        }
                        catch (Exception ex)
                        {
                            //if it throws error it means the dimension must be missing

                        }
                    }

                    //check if the dimension already exists, if yes take it
                    var existingDimensionObj = api.CustomDimensionValues.Get().FirstOrDefault(x => x.Name == equipmentNumber);
                    if (existingDimensionObj != null)
                    {
                        //save the dimension id on the equipment
                        equipment.PowerOffice_Dimension_Id = existingDimensionObj.Id;
                        _equipmentRepository.Update(equipment);

                        return existingDimensionObj.Code;
                    }

                    //if above code did not return the code, then create the dimension
                    CustomDimensionValue customDimensionValue = new CustomDimensionValue();
                    customDimensionValue.Name = equipmentNumber;
                    customDimensionValue.CustomDimensionOrdinal = _powerOfficeConfiguration.DimensionOrdinal ?? 1;
                    customDimensionValue.IsActive = true;
                    customDimensionValue.Code = equipment.Id.ToString();
                    customDimensionValue = api.CustomDimensionValues.Save(customDimensionValue);

                    //save the dimension id on the equipment
                    equipment.PowerOffice_Dimension_Id = customDimensionValue.Id;
                    _equipmentRepository.Update(equipment);

                    return customDimensionValue.Code;
                }
            }
            return string.Empty;
        }

        private string getInvoiceItemExternal_IdFromProductOrWorkType(OrderOverview orderOverview,
            PowerOfficeConfiguration powerOfficeConfiguration,
            DBRepository<Product> _productManipulations, DBRepository<WorkType> _workTypeManipulations, DBRepository<SalesAccount> salesAccountRepository)
        {

            string External_Id = string.Empty;
            try
            {
                int? Id = orderOverview.Product_Id;
                if (Id == null)
                {
                    return null;
                }
                if (orderOverview.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                {
                    var workItem = _workTypeManipulations.GetById(Id ?? 0);
                    if (workItem != null)
                    {
                        External_Id = workItem.External_Id;
                    }
                }
                else
                {
                    var productObj = _productManipulations.GetById(Id ?? 0);
                    if (productObj != null)
                    {
                        External_Id = productObj.External_Id;

                        if (string.IsNullOrEmpty(External_Id))
                        {
                            //then try sync the product now
                            var poProduct = AddNewProduct(productObj, powerOfficeConfiguration, salesAccountRepository);
                            if (poProduct != null)
                            {
                                External_Id = poProduct.Id.ToString();
                                productObj.External_Id = External_Id;
                                productObj = _productManipulations.Update(productObj);
                            }
                        }
                    }
                }
                return External_Id;

            }
            catch
            {

                return External_Id;
            }
        }

        private GoApi.Products.Product AddNewProduct(DAL.Models.Product product, PowerOfficeConfiguration powerOfficeConfiguration, DBRepository<SalesAccount> _salesAccountRepository)
        {
            var api = Authenticate(powerOfficeConfiguration).Result;
            GoApi.Products.Product _product = mapProduct(product, null, _salesAccountRepository);
            return api.Product.Save(_product);
        }

        private GoApi.Products.Product mapProduct(DAL.Models.Product product, GoApi.Products.Product poProduct, DBRepository<SalesAccount> _salesAccountRepository)
        {
            GoApi.Products.Product _product = poProduct != null ? poProduct : new GoApi.Products.Product();
            _product.Name = product.Name;
            /*_product.Unit = */
            _product.Code = product.Number;
            _product.CostPrice = product.CostPrice != null ? (decimal)product.CostPrice : 0;
            _product.SalesPrice = product.SalesPrice != null ? (decimal)product.SalesPrice : 0;
            _product.Description = product.Description;
            _product.IsActive = true;

            if (product.SalesAccountId != null && product.SalesAccountId != 0)
            {
                var saleAccountObj = _salesAccountRepository.GetById((int)product.SalesAccountId);
                if (saleAccountObj != null && saleAccountObj.AccountNumber != 0)
                {
                    _product.SalesAccount = saleAccountObj.AccountNumber;
                }
            }
            //if
            //var unitObj = _productUnitsRepository.GetById(product.UnitId);

            //_product.Unit = 
            return _product;
        }

        #endregion
    }
}
