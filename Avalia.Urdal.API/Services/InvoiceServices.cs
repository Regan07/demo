using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using CsvHelper;
using CsvHelper.Configuration;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class InvoiceServices : IInvoiceServices
    {
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<InvoiceHistory> _invoiceHistoryRepository;
        private readonly IDBRepository<InvoiceItemHistory> _invoiceItemHistoryRepository;
        private readonly IDBRepository<Customer> _companyRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<WorkType> _workTypeRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoryRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly ICurrencyServices _currencyServices;

        public InvoiceServices(
            IAuthServices authServices,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<InvoiceHistory> invoiceHistoryRepository,
            IDBRepository<InvoiceItemHistory> invoiceItemHistoryRepository,
            IDBRepository<Customer> companyRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<ProductTax> productTaxRepository,
            IDBRepository<WorkType> workTypeRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Contact> contactsRepository,
            IDBRepository<ProductUnit> unitsRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<CommonSetting> commonSettingsRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<OrderHistory> orderHistoryRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IMapper mapper,
            IConfiguration configuration,
            ISyncForIntegrations syncForIntegrations,
            IDocumentManagementServices documentManagementServices,
            IOrderOverviewServices orderOverviewServices,
            ICurrencyServices currencyServices
           )
        {
            _authServices = authServices;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _invoiceHistoryRepository = invoiceHistoryRepository;
            _invoiceItemHistoryRepository = invoiceItemHistoryRepository;
            _companyRepository = companyRepository;
            _productRepository = productRepository;
            _hoursRepository = hoursRepository;
            _orderProductRepository = orderProductRepository;
            _orderRepository = orderRepository;
            _productTaxRepository = productTaxRepository;
            _workTypeRepository = workTypeRepository;
            _customerAddressRepository = customerAddressRepository;
            _usersRepository = usersRepository;
            _contactsRepository = contactsRepository;
            _unitsRepository = unitsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _projectsRepository = projectsRepository;
            _translationRepository = translationRepository;
            _orderHistoryRepository = orderHistoryRepository;
            _mapper = mapper;
            _configuration = configuration;
            _syncForIntegrations = syncForIntegrations;
            _documentManagementServices = documentManagementServices;
            _orderOverviewServices = orderOverviewServices;
            _systemConfigurationRepository = systemConfigurationRepository;
            _equipmentRepository = equipmentRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _currencyListRepository = currencyListRepository;
            _currencyServices = currencyServices;
        }

        public async Task<Invoice> CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines)
        {
            include_hours_and_products = true;//#8455 always consider the hours and products

            //check if any invoice exists without in sync with integrations
            var invoicesWithoutSyncAvailable = await _syncForIntegrations.NotSyncedInvoiceExists();
            if (invoicesWithoutSyncAvailable)
            {
                throw new Exception("Action not allowed! Invoices found that are not in sync with integrated ERP.");
            }

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

            var canCreateInvoice = await CanCreateInvoice(order_id);
            if (!canCreateInvoice)
            {
                throw new Exception("No items found to create invoice.");
            }

            Invoice invoice = new Invoice();
            try
            {
                var order = await _orderRepository.GetById(order_id);
                if (order == null)
                {
                    return invoice;
                }

                invoice = await constructNewInvoiceObj(order);
                invoice = await _invoiceRepository.Add(invoice);

                decimal totalSum = 0;
                decimal mva = 0;

                List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
                var allUnits = await _unitsRepository.GetAll();
                var allProducts = await _productRepository.GetAll();

                var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
                //add akonto rows

                //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
                //have been used already
                var normalInvoices = await GetExistingStandardInvoices(order_id);
                normalInvoices = normalInvoices.Where(x => x.Id != invoice.Id);

                //_invoiceRepository.GetMultiple(x => x.Id != invoice.Id && x.Order_Id == order_id
                //&& x.Type == Constants.INVOICE_TYPE_INVOICE
                //&& (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
                //&& (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));

                if (normalInvoices == null || normalInvoices.Count() == 0)
                {
                    var akontoInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
                && x.Type == Constants.INVOICE_TYPE_INVOICE
                && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
                && x.Is_Akonto != null && (bool)x.Is_Akonto);
                    var allInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                    foreach (var akontoInvoice in akontoInvoices)
                    {
                        var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                        foreach (var item in akontoRows)
                        {
                            InvoiceItem invoiceItem = new InvoiceItem();
                            invoiceItem.Is_Akonto = item.Is_Akonto;
                            invoiceItem.Invoice_Id = invoice.Id;
                            invoiceItem.Qty = item.Qty * -1;
                            invoiceItem.Entered_Qty = invoiceItem.Qty;
                            invoiceItem.Description = item.Description;
                            invoiceItem.Number = item.Number;

                            var relatedOrdreOverviewObj = allOrderOverviews.FirstOrDefault(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE && x.Entry_Id == item.Id);
                            if (relatedOrdreOverviewObj != null)
                            {
                                invoiceItem.Comments = relatedOrdreOverviewObj.Comments;//take comments from orderoverview, since now we allow editing only comments for aknoto rows on overview
                            }
                            else
                            {
                                invoiceItem.Comments = item.Comments;
                            }

                            invoiceItem.Discount = item.Discount;
                            invoiceItem.Unit_Id = item.Unit_Id;
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
                            if (unitObj != null)
                            {
                                invoiceItem.ProductUnitName = unitObj.Name;
                            }
                            if (item.Product_Id != null && item.Product_Id != 0)
                            {
                                var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                                if (productObj != null)
                                {
                                    invoiceItem.ProductNumber = productObj.Number;
                                }
                            }

                            invoiceItem.Vat = item.Vat;
                            if (item.Base_Price < 0)
                            {
                                invoiceItem.Base_Price = item.Base_Price * -1;
                            }
                            else
                            {
                                invoiceItem.Base_Price = item.Base_Price;
                            }

                            invoiceItem.Net_Price = item.Net_Price ?? 0;

                            invoiceItem.Sum_Ex_Vat = item.Sum_Ex_Vat * -1;
                            invoiceItem.Price = item.Price * -1;
                            invoiceItem.Cost = item.Cost;
                            invoiceItem.DB = item.DB;//keeping it positive on request by Vitali #8298
                            invoiceItem.DG = 0;//keeping it 0 on request by Vitali #8298

                            invoiceItem = await _invoiceItemRepository.Add(invoiceItem);
                            invoiceItems.Add(invoiceItem);
                            var sumExtVatVal = invoiceItem.Sum_Ex_Vat ?? 0;
                            var vatVal = invoiceItem.Vat ?? 0;
                            var sumExVAT = (invoiceItem.Sum_Ex_Vat != null ? sumExtVatVal : 0);
                            totalSum = totalSum + sumExVAT;
                            mva = mva + (sumExVAT * vatVal / 100);
                        }
                    }
                }

                //add from orderOverview
                if (include_hours_and_products)
                {
                    var orderHours = await _hoursRepository.GetMultiple(x => x.Order_Id == order_id);
                    var orderProducts = await _orderProductRepository.GetMultiple(x => x.OrderId == order_id);

                    var orderOverviews = getOrderLinesToInvoice(order_id, allOrderOverviews, specificOrderLines);

                    Dictionary<int, int> parentRows = new Dictionary<int, int>();

                    foreach (var item in orderOverviews)
                    {
                        //NOTE: any business logic changes here must be implemented in 
                        var invoiceItem = constructInvoiceItem(item, invoice, allUnits, allProducts, enabledIntegrations);

                        //update the respective hour or product entry
                        if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                        {
                            var hourObj = orderHours.FirstOrDefault(x => x.Id == item.Entry_Id);
                            if (hourObj != null)
                            {
                                invoiceItem.Hour_Ref_Id = hourObj.Id;

                                hourObj.Invoice_Id = invoice.Id;
                                await _hoursRepository.Update(hourObj);
                            }
                        }

                        if (item.Parent_Row != null && item.Parent_Row != 0)
                        {
                            if (parentRows.ContainsKey((int)item.Parent_Row))
                            {
                                invoiceItem.Parent_Row = parentRows[(int)item.Parent_Row];
                            }
                        }

                        invoiceItem = await _invoiceItemRepository.Add(invoiceItem);

                        if (item.Is_Parent_Row != null && (bool)item.Is_Parent_Row)
                        {
                            parentRows.Add(item.Id, invoiceItem.Id);
                        }

                        //update the respective product entry
                        if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                        {
                            var orderProductObj = orderProducts.FirstOrDefault(x => x.Id == item.Entry_Id);
                            if (orderProductObj != null)
                            {
                                orderProductObj.Invoice_Id = invoice.Id;
                                orderProductObj.Invoice_Item_Id = invoiceItem.Id;
                                await _orderProductRepository.Update(orderProductObj);
                            }
                        }

                        //update overview entry as invoiced
                        item.Invoice_Id = invoice.Id;
                        item.Invoice_Item_Id = invoiceItem.Id;
                        await _orderOverviewRepository.Update(item);

                        invoiceItems.Add(invoiceItem);

                        decimal sumExtVatValue = invoiceItem.Sum_Ex_Vat ?? 0;
                        decimal vatVal = invoiceItem.Vat ?? 0;
                        totalSum = totalSum + sumExtVatValue;
                        mva = mva + (sumExtVatValue * vatVal / 100);
                    }
                }
                decimal grandTotal = CommonHelper.Truncate(totalSum + mva, 0);
                invoice.Grand_Total = grandTotal;
                invoice = await _invoiceRepository.Update(invoice);

                //add history
                await AddInvoiceHistory(invoice, invoiceItems);

            }
            catch (Exception ex)
            {
                await ReleaseEntriesFromInvoiceOnCreationFailed(invoice);
                throw new Exception("Invoice creation failed due to following error :" + ex.Message);
            }

            return invoice;
        }

        private List<OrderOverview> getOrderLinesToInvoice(int order_id, IEnumerable<OrderOverview> allOrderOverviews, List<int> specificOrderLines)
        {
            var orderOverviewsResult = allOrderOverviews.Where(x => x.Order_Id == order_id
                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                    && (x.Is_Excluded != true)
                                                    && (x.Is_Excluded_From_Invoice != true)
                                                    );
            var orderOverviews = orderOverviewsResult.ToList().OrderBy(x => x.Order_Index).ToList();

            if (specificOrderLines != null && specificOrderLines.Count > 0)
            {
                orderOverviews = orderOverviews.Where(x => specificOrderLines.Contains(x.Id)).ToList();
            }
            return orderOverviews;
        }

        private async Task<Invoice> constructNewInvoiceObj(Order order)
        {
            Invoice invoice = new Invoice();
            invoice.Order_Id = order.Id;
            invoice.OrderCustomer_Id = order.CustomerId;
            invoice.Your_Reference = order.Your_Reference;
            invoice.Type = Constants.INVOICE_TYPE_INVOICE;
            invoice.Invoice_Date = DateTime.Now;
            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
            invoice.Comments = order.Description;
            invoice.Tasks_Performed = order.Tasks_Performed;
            invoice.ReferenceComment = order.InvoiceReference;
            invoice.InvoiceCurrencyId = order.InvoiceCurrencyId;

            var orderPaymentTerm = order.Payment_Term ?? 0;

            bool isInvoiceToCustomerIsDifferent = false;
            var customerObj = await _companyRepository.GetById(order.CustomerId);
            if (customerObj != null)
            {
                invoice.OrderCustomerData = JsonConvert.SerializeObject(customerObj);
                invoice.OrderCustomerName = customerObj.Name;
                /*if (order.Ask_Customer_During_Invoice != null && (bool)order.Ask_Customer_During_Invoice && customerId != 0)
                {
                    customerObj = _companyRepository.GetById(customerId);
                }
                else if (customerObj.Company_Id != null && customerObj.Company_Id != 0)
                {
                    customerObj = _companyRepository.GetById(customerObj.Company_Id ?? 0);
                }*/
                if (order.InvoiceTo > 0)
                {
                    customerObj = await _companyRepository.GetById(order.InvoiceTo);
                    if (customerObj != null)
                    {
                        isInvoiceToCustomerIsDifferent = true;
                    }
                }
                if (customerObj == null)
                {
                    customerObj = new Customer();
                }
                invoice.Customer_Id = customerObj.Id;
                invoice.CustomerData = JsonConvert.SerializeObject(customerObj);
                invoice.CustomerName = customerObj.Name;
                invoice.CustomerSupplyDiscountRate = customerObj.Supply_Discount_Rate;
            }
            else
            {
                invoice.OrderCustomerData = JsonConvert.SerializeObject(new Customer());
                invoice.CustomerData = JsonConvert.SerializeObject(new Customer());
            }

            if (order.Project_Id != null)
            {
                var projectObj = await _projectsRepository.GetById(order.Project_Id ?? 0);
                if (projectObj != null)
                {
                    var projectSimplifiedObj = _mapper.Map<ProjectSimplifiedModel>(projectObj);
                    invoice.ProjectData = JsonConvert.SerializeObject(projectSimplifiedObj);
                }
            }

            var customerAddress = await _customerAddressRepository.GetById(order.DeliveryAddress);

            if (isInvoiceToCustomerIsDifferent)//if the invoice to customer is different take the address from him
            {
                customerAddress = null;
            }

            if (customerAddress == null)
            {
                customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id && x.Type == Constants.CUSTOMER_INVOICE_ADDRESS);
            }

            if (customerAddress == null)
            {
                //take and set the address
                customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id &&
                                            x.IsDefault != null && (bool)x.IsDefault);
            }

            if (customerAddress == null)
            {
                customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id);
            }
            if (customerAddress == null)
            {
                customerAddress = new CustomerAddress();
            }
            invoice.CustomerAddressData = JsonConvert.SerializeObject(customerAddress);

            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            int? defaultPaymentTerms = orderPaymentTerm != 0 ? orderPaymentTerm : (customerObj.PaymentTerm ?? 0);
            invoice.Payment_Term = defaultPaymentTerms;
            invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms ?? 0);

            if (order.Contact_Id != null)
            {
                var contactObj = await _contactsRepository.GetById(order.Contact_Id ?? 0);
                if (contactObj != null)
                {
                    invoice.Your_Contact = $"{contactObj.FirstName} {contactObj.LastName}";
                }
            }
            var userId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null)
            {
                invoice.CreatedBy = userId;
                invoice.Modified_By = userId;
                invoice.CreatedByName = userObj.Name;
                invoice.CreatedByInitial = userObj.Initial;
                invoice.ModifiedByName = userObj.Name;
                invoice.ModifiedByInitial = userObj.Initial;
            }
            invoice.Modified_On = DateTime.Now;
            invoice.CreatedOn = DateTime.Now;

            //set commonsetting data
            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            invoice.CommonSettingData = JsonConvert.SerializeObject(commonSetting);
            return invoice;
        }

        private InvoiceItem constructInvoiceItem(OrderOverview item, Invoice invoice, IEnumerable<ProductUnit> allUnits, IEnumerable<Product> allProducts, List<string> enabledIntegrations)
        {
            var invoiceItem = _mapper.Map<InvoiceItem>(item);
            invoiceItem.Qty = item.To_Invoice ?? 0;
            invoiceItem.Is_Hour_Or_UsedProduct = true;
            invoiceItem.Invoice_Id = invoice.Id;
            invoiceItem.SaleAccountId = item.SaleAccountId;
            invoiceItem.VatCode = item.VatCode;

            var unitObj = allUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
            if (unitObj != null)
            {
                invoiceItem.ProductUnitName = unitObj.Name;
            }

            if (item.Product_Id != null && item.Product_Id != 0)
            {
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (productObj != null)
                    {
                        invoiceItem.ProductNumber = productObj.Number;
                    }
                }
                else
                {
                    invoiceItem.Product_Id = null;//need to make this null for other type of entries than product since it is making conflicts with product id
                }
            }

            //only for uni integration enabled tenants
            if(enabledIntegrations !=  null && enabledIntegrations.Contains(Integrations.UNIMICRO))
            {
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (item.Product_Id == null || item.Product_Id == 0))
                {
                    throw new Exception($"UNI wont allow freetext invoice lines! Remore or fix line: {item.Description}");
                }
            }

            //calculate the sale price if the earning was set
            if (item.Earning_Percentage != null && item.Earning_Percentage != 0)
            {
                var salePrice = item.Base_Price ?? 0;
                var salePriceInvEarning = salePrice + (Math.Round(salePrice * (decimal)item.Earning_Percentage / 100, 2, MidpointRounding.AwayFromZero));
                invoiceItem.Base_Price = salePriceInvEarning;
            }

            //check the calculation once
            makeSureInvoicelineCalculationIsCorrect(invoiceItem);
            return invoiceItem;
        }

        public async Task<InvoiceAndInvoiceItems> ConstructVirtualInvoiceAndInvoiceItems(int order_id, List<int> specificOrderLineIds)
        {
            InvoiceAndInvoiceItems result = new InvoiceAndInvoiceItems();

            var orderObj = await _orderRepository.GetById(order_id);
            if(orderObj == null)
            {
                throw new Exception("Order is not found!");
            }

            var canCreateInvoice = await CanCreateInvoice(order_id);
            if (!canCreateInvoice)
            {
                throw new Exception("No items found to create invoice.");
            }

            decimal totalSum = 0;
            decimal mva = 0;

            List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
            var allUnits = await _unitsRepository.GetAll();
            var allProducts = await _productRepository.GetAll();

            var invoice = await constructNewInvoiceObj(orderObj);
            var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            var orderOverviews = getOrderLinesToInvoice(order_id, allOrderOverviews, specificOrderLineIds);

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

            foreach (var item in orderOverviews)
            {
                var invoiceItem = constructInvoiceItem(item, invoice, allUnits, allProducts, enabledIntegrations);
                invoiceItems.Add(invoiceItem);

                decimal sumExtVatValue = invoiceItem.Sum_Ex_Vat ?? 0;
                decimal vatVal = invoiceItem.Vat ?? 0;
                totalSum = totalSum + sumExtVatValue;
                mva = mva + (sumExtVatValue * vatVal / 100);
            }

            decimal grandTotal = CommonHelper.Truncate(totalSum + mva, 0);
            invoice.Grand_Total = grandTotal;

            result.Invoice = invoice;
            result.InvoiceItems = invoiceItems;
            return result;
        }

        //public List<InvoiceCompleteActionResult> SaveBulkInvoices()
        //{
        //    List<InvoiceCompleteActionResult> invoiceCompleteActions = new List<InvoiceCompleteActionResult>();
        //    var allOrders = _ordersRepository.GetAll();
        //    int userId = authServices.GetUserId();
        //    string loggedInUserEmail = string.Empty;
        //    var userObj = usersRepository.GetById(userId);
        //    if (userObj != null)
        //    {
        //        loggedInUserEmail = userObj.Email;
        //    }
        //    List<Invoice> savedInvoices = new List<Invoice>();
        //    foreach (var model in models)
        //    {
        //        var invoiceObj = _dBRepository.GetById(model.InvoiceId);
        //        if (invoiceObj != null)
        //        {
        //            InvoiceCompleteActionResult completeActionResult = new InvoiceCompleteActionResult();
        //            completeActionResult.InvoiceId = invoiceObj.Id;
        //            var orderObj = invoiceObj.OrderData != null ? JsonConvert.DeserializeObject<Order>(invoiceObj.OrderData) : null;
        //            if (orderObj != null)
        //            {
        //                invoiceObj.Modified_On = DateTime.Now;
        //                invoiceObj.Modified_By = authServices.GetUserId();
        //                invoiceObj.Status = Constants.INVOICE_STATUS_COMPLETED;
        //                invoiceObj.Number = GetInvoiceOrCreditNoteNumber();
        //                string invoiceNumber = string.Empty;
        //                if (invoiceObj.Number != null)
        //                {
        //                    invoiceNumber = invoiceObj.Number.ToString();
        //                }
        //                invoiceObj.KidNumber = _invoiceServices.CreateInvoiceKIDNumber(invoiceObj.Id, invoiceNumber);
        //                invoiceObj.Completed_Date = orderObj.DeliveryDate;
        //                if (userObj != null)
        //                {
        //                    invoiceObj.ModifiedByName = $"{userObj.FirstName} {userObj.LastName}";
        //                }
        //                invoiceObj = _dBRepository.Update(invoiceObj);


        //                //when invoice is created, if order is in controlled state, then change it to invoiced
        //                if (invoiceObj.Type == Constants.INVOICE_TYPE_INVOICE && invoiceObj.Status == Constants.INVOICE_STATUS_COMPLETED)
        //                {
        //                    if (orderObj != null && noUnInvoicedMaterialsAvailable(orderObj.Id))
        //                    {
        //                        orderObj.State = Constants.CUSTOMER_ORDER_STATUS_INVOICED;
        //                        // store it in the order history
        //                        _orderhistoryManipulations.Add(new OrderHistory
        //                        {
        //                            CreatedOn = DateTime.Now,
        //                            CreatedBy = userId,
        //                            Status = orderObj.State,
        //                            OrderId = orderObj.Id,
        //                            Comments = string.Empty,
        //                        });
        //                        _ordersRepository.Update(orderObj);
        //                    }
        //                }
        //            }
        //            var getSettingsData = settingsRepository.GetSingle(x => x.Id != 0);
        //            string fileName = $"Faktura_{invoiceObj.Number}.pdf";
        //            var filePath = Path.Combine(CommonHelper.GetTempFolderPath(), fileName);
        //            string pdfPath = GeneratePdfReport(invoiceObj, model.InvoiceHtml, fileName, getSettingsData);

        //            if (orderObj.PaymentMethod2 == Constants.PAYMENTMETHOD1_SAVE_AND_EHF)
        //            {
        //                //send EHF
        //                string webRootPath = _hostingEnvironment.WebRootPath;
        //                InvoiceParams invoiceParams = new InvoiceParams();
        //                invoiceParams.Id = invoiceObj.Id;
        //                invoiceParams.Type = invoiceObj.Type;
        //                invoiceParams.Attachment_FileName = fileName;

        //                var parameters = new DynamicParameters();
        //                int invoice_id = invoiceParams.Id;
        //                parameters.Add("@invoice_id", invoice_id);
        //                if (System.IO.File.Exists(pdfPath))
        //                {
        //                    invoiceParams.AttachmentContent = CommonHelper.ConvertFileToBase64(pdfPath);
        //                }

        //                var recordsCount = procedureRepo.GetInvoiceEHFResult(parameters);

        //                if (recordsCount != null)
        //                {
        //                    var ehfResult = iEHFServices.GenerateEHFInvoiceReport(webRootPath, recordsCount, invoiceParams);
        //                    if (ehfResult)
        //                    {
        //                        completeActionResult.Status = 200;
        //                    }
        //                    else
        //                    {
        //                        completeActionResult.Status = 500;
        //                    }
        //                    //update ehf count in invoice
        //                    if (invoiceObj.EHFSentCount == null)
        //                    {
        //                        invoiceObj.EHFSentCount = 0;
        //                    }
        //                    invoiceObj.EHFSentCount++;
        //                    invoiceObj.EHFSentOn = DateTime.Now;
        //                    invoiceObj.EHFSentBy = authServices.GetUserId();
        //                    if (userObj != null)
        //                    {
        //                        invoiceObj.EHFSentByName = $"{userObj.FirstName} {userObj.LastName}";
        //                    }
        //                    invoiceObj.Completion_Type = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF;
        //                    _orderhistoryManipulations.Add(new OrderHistory
        //                    {
        //                        CreatedOn = DateTime.Now,
        //                        CreatedBy = authServices.GetUserId(),
        //                        Status = $"EHF Faktura {invoiceObj.Number}",
        //                        OrderId = orderObj.Id,
        //                        Comments = string.Empty,
        //                    });
        //                }
        //            }
        //            else
        //            {
        //                //share pdf
        //                //merge the terms file if exists
        //                var commonSettingObj = commonSettingsRepository.GetSingle(x => x.Id != 0);
        //                if (commonSettingObj != null && !string.IsNullOrEmpty(commonSettingObj.StandardSaleTermFile))
        //                {
        //                    string storagePath = _configuration["FilesStorageLocation"];
        //                    string termsFilePath = Path.Combine(storagePath, commonSettingObj.StandardSaleTermFile);
        //                    if (System.IO.File.Exists(termsFilePath))
        //                    {
        //                        var tempPath = CommonHelper.GetTempFolderPath();
        //                        string filesLocation = tempPath + $"report_{new Random().Next()}/";
        //                        if (!Directory.Exists(filesLocation))
        //                        {
        //                            Directory.CreateDirectory(filesLocation);
        //                        }
        //                        if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(termsFilePath))))
        //                        {
        //                            System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(termsFilePath)));
        //                        }
        //                        System.IO.File.Copy(termsFilePath, Path.Combine(filesLocation, Path.GetFileName(termsFilePath)));

        //                        if (System.IO.File.Exists(Path.Combine(filesLocation, Path.GetFileName(pdfPath))))
        //                        {
        //                            System.IO.File.Delete(Path.Combine(filesLocation, Path.GetFileName(pdfPath)));
        //                        }
        //                        System.IO.File.Copy(pdfPath, Path.Combine(filesLocation, Path.GetFileName(pdfPath)));

        //                        pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
        //                    }
        //                }
        //                List<string> toAddress = new List<string>();
        //                List<string> ccAddress = new List<string>();
        //                var invoiceTo = _customerRepository.GetById((int)orderObj.InvoiceTo);
        //                if (invoiceTo != null && !string.IsNullOrEmpty(invoiceTo.InvoiceEmail))
        //                {
        //                    toAddress.Add(invoiceTo.InvoiceEmail);
        //                    if (!string.IsNullOrEmpty(loggedInUserEmail))
        //                    {
        //                        ccAddress.Add(loggedInUserEmail);
        //                    }
        //                }
        //                else if (!string.IsNullOrEmpty(loggedInUserEmail))
        //                {
        //                    toAddress.Add(invoiceTo.InvoiceEmail);
        //                }
        //                if (toAddress.Count > 0)
        //                {
        //                    List<AttachmentModel> attachments = new List<AttachmentModel>();
        //                    AttachmentModel attachment = new AttachmentModel();
        //                    attachment.OriginalFileName = Path.GetFileName(filePath);

        //                    attachment.PhysicalPath = filePath;
        //                    attachments.Add(attachment);
        //                    string subject = "";
        //                    string body = string.Empty;
        //                    var fromAddress = _authService.GetUserEmail();
        //                    if (string.IsNullOrEmpty(fromAddress))
        //                    {
        //                        fromAddress = _smtpConfiguration.From;
        //                    }
        //                    var settingObj = invoiceSettingRepository.GetSingle(x => x.Id != 0);
        //                    if (settingObj != null)
        //                    {

        //                        if (!string.IsNullOrEmpty(settingObj.Mail_Subject))
        //                        {
        //                            subject = settingObj.Mail_Subject;
        //                        }
        //                        if (!string.IsNullOrEmpty(settingObj.Mail_Body))
        //                        {
        //                            body = settingObj.Mail_Body ?? string.Empty;
        //                            body = Regex.Replace(body, @"\r\n?|\n", "<br />");
        //                        }
        //                        if (!string.IsNullOrEmpty(settingObj.Mail_Signature))
        //                        {
        //                            var sign = string.Empty;
        //                            if (!string.IsNullOrEmpty(settingObj.Mail_Signature))
        //                            {
        //                                sign = Regex.Replace(settingObj.Mail_Signature, @"\r\n?|\n", "<br />");
        //                            }
        //                            body = $"{body} <br/> {sign}";
        //                        }
        //                    }
        //                    if (string.IsNullOrEmpty(subject))
        //                    {
        //                        subject = "Kilab";
        //                    }
        //                    subject = $"{subject} {invoiceObj.Number}";
        //                    try
        //                    {
        //                        _secondarySharePointGraphServices.SendMail(fromAddress, toAddress, ccAddress, null, subject, body, attachments);
        //                        completeActionResult.Status = 200;
        //                    }
        //                    catch (Exception ex)
        //                    {
        //                        completeActionResult.Status = 500;
        //                        completeActionResult.ErrorMessage = ex.Message;
        //                    }
        //                }
        //                else
        //                {
        //                    completeActionResult.Status = 500;
        //                    completeActionResult.ErrorMessage = "No 'To' recipients found!";
        //                }
        //                invoiceObj.InvoiceEmailedOn = DateTime.Now;
        //                invoiceObj.InvoiceEmailedBy = authServices.GetUserId();
        //                if (userObj != null)
        //                {
        //                    invoiceObj.InvoiceEmailedByName = $"{userObj.FirstName} {userObj.LastName}";
        //                }
        //                invoiceObj.Completion_Type = Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND;

        //                _orderhistoryManipulations.Add(new OrderHistory
        //                {
        //                    CreatedOn = DateTime.Now,
        //                    CreatedBy = userId,
        //                    Status = $"Faktura {invoiceObj.Number} sendt til {string.Join(",", toAddress.ToArray())}",
        //                    OrderId = orderObj.Id,
        //                    Comments = string.Empty,
        //                });
        //            }

        //            invoiceObj = _dBRepository.Update(invoiceObj);

        //            completeActionResult.InvoiceAction = invoiceObj.Completion_Type ?? 0;
        //            completeActionResult.InvoiceNumber = invoiceObj.Number ?? 0;
        //            completeActionResult.OrderNumber = orderObj.Number;
        //            completeActionResult.OrderId = orderObj.Id;
        //            invoiceCompleteActions.Add(completeActionResult);

        //            savedInvoices.Add(invoiceObj);
        //        }

        //    }

        //    return invoiceCompleteActions;
        //}

        public async Task<InvoiceAndInvoiceItems> AddOrUpdateInvoiceItems(int invoiceId,
            InvoiceItemBulkSave items)
        {
            var invoiceObj = await _invoiceRepository.GetById(invoiceId);
            if (invoiceObj != null)
            {
                List<InvoiceItem> result = new List<InvoiceItem>();
                if (items != null && items.Items != null)
                {
                    int orderIndex = 0;
                    foreach (var item in items.Items)
                    {
                        orderIndex++;
                        item.Order_Index = orderIndex;
                        item.Invoice_Id = invoiceId;
                        if (item.Id == 0)
                        {
                            var newObj = await _invoiceItemRepository.Add(item);
                            result.Add(newObj);
                        }
                        else
                        {
                            var newObj = await _invoiceItemRepository.Update(item);
                            result.Add(newObj);
                        }
                    }
                }

                //sync to orderoverview
                await Task.Run(() => _orderOverviewServices.AddFromInvoiceItems(invoiceObj, result));

                //sync to tripletex
                invoiceObj = await _syncForIntegrations.SyncInvoice(invoiceObj);

                InvoiceAndInvoiceItems response = new InvoiceAndInvoiceItems();
                response.Invoice = invoiceObj;
                response.InvoiceItems = result;
                return response;
            }
            else return null;
        }

        #region Invoice_POST_PUT_Methods

        public async Task<Invoice> PerformInvoicePOSTMethod(Invoice obj)
        {
            var userId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null)
            {
                obj.CreatedBy = userId;
                obj.Modified_By = userId;
                obj.CreatedByName = userObj.Name;
                obj.CreatedByInitial = userObj.Initial;
                obj.ModifiedByName = userObj.Name;
                obj.ModifiedByInitial = userObj.Initial;
            }
            obj.Modified_On = DateTime.Now;
            obj.CreatedOn = DateTime.Now;
            obj.External_Id = null;
            obj.Tripletex_Id = null;
            obj.Tripletex_Url = null;
            obj.Tripletex_Order_Id = null;
            obj.Tripletex_Order_Url = null;
            obj.UniMicro_Id = 0;
            obj.Fiken_Id = null;
            obj.Exported_For_Uni = false;
            obj.Exported_For_Visma = null;
            obj.Duett_Voucher_Id = null;
            obj.TwentyFour7Id = null;
            obj.VismaBusiness_Id = null;

            var newObj = await _invoiceRepository.Add(obj);
            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED
                && (newObj.Number == null || newObj.Number == 0))
            {
                try
                {
                    newObj.Number = await getInvoiceOrCreditNoteNumber();
                }
                catch(Exception ex)
                {
                    //if the issue occurs when generating number, then put back the invoice as draft
                    newObj.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoiceRepository.Update(newObj);
                    throw new Exception($"Invoice completion failed with following issue: {ex.Message}. Please try again!");
                }
                if (newObj.Completed_Date == null)
                {
                    newObj.Completed_Date = DateTime.Now;
                }
                await _invoiceRepository.Update(newObj);

                if (newObj.Type == Constants.INVOICE_TYPE_INVOICE)
                {
                    //so this invoice is newly created and completed now, so reduce the stocks now
                    await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                }

            }

            //when invoice is created, if order is in controlled state, then change it to invoiced
            if (obj.Type == Constants.INVOICE_TYPE_INVOICE && obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _orderRepository.GetById(obj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_INVOICED;
                    await _orderRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Invoice created");
                }
            }

            //when creditnote is created, if order is in invoiced state, then change it to invoiced
            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _orderRepository.GetById(obj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_CONTROLLED;
                    await _orderRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Credit note created");
                }
            }

            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Status == Constants.INVOICE_STATUS_COMPLETED && obj.Invoice_Ref != null)
            {
                //when credit note is created, delete the respective akonto rows from overview
                await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                //put back warehouse qties
                //THIS MUST BE CALLED BEFORE THE ReleaseInvoicedHoursAndOrderlines METHOD
                await putBackWarehouseQtiesOnDeletionOrCreditNoteCreation((int)newObj.Invoice_Ref);

                //if it is credit note, then release shopbox entries of its respective invoice
                await ReleaseInvoicedHoursAndOrderlines((int)obj.Invoice_Ref);

            }

            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Invoice_Ref != null)
            {
                //set invoice as has_creditnote
                var refInvoiceObj = await _invoiceRepository.GetById(obj.Invoice_Ref ?? 0);
                if (refInvoiceObj != null)
                {
                    refInvoiceObj.Has_CreditNote = true;
                    await _invoiceRepository.Update(refInvoiceObj);
                }
            }


            return newObj;
        }

        public async Task<Invoice> PerformInvoicePUTMethod(Invoice obj, Dictionary<string, object> parameters, string fileName)
        {
            if (obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                throw new Exception("Action cannot be done, this invoice has been completed already.");
            }

            bool isCompletionType = obj.Completion_Type != null ? true : false;

            var newObj = await _invoiceRepository.Update(obj, parameters);
            if (!isCompletionType)
            {
                Invoice invoice = new Invoice();
                invoice.Modified_By = _authServices.GetUserId();
                invoice.Modified_On = DateTime.Now;
                invoice.Order_Id = newObj.Order_Id;
                invoice.Status = newObj.Status;
                invoice.Invoice_Date = newObj.Invoice_Date;
                invoice.Customer_Id = newObj.Customer_Id;
            }
            var userId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null)
            {
                newObj.Modified_By = userId;
                newObj.ModifiedByName = userObj.Name;
                newObj.ModifiedByInitial = userObj.Initial;
            }
            newObj.Modified_On = DateTime.Now;
            newObj = await _invoiceRepository.Update(newObj);

            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED && (newObj.Number == null || newObj.Number == 0))
            {
                try
                {
                    newObj.Number = await getInvoiceOrCreditNoteNumber();
                }
                catch(Exception ex)
                {
                    //if the issue occurs when generating number, then put back the invoice as draft
                    newObj.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoiceRepository.Update(newObj);
                    throw new Exception($"Invoice completion failed with following issue: {ex.Message}. Please try again!");
                }

                if (newObj.Completed_Date == null)
                {
                    newObj.Completed_Date = DateTime.Now;
                }

                newObj = await _invoiceRepository.Update(newObj);

                if (newObj.Type == Constants.INVOICE_TYPE_INVOICE)
                {
                    //so this invoice is newly created and completed now, so reduce the stocks now
                    await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                }
            }

            //when invoice is created, if order is in controlled state, then change it to invoiced
            if (newObj.Type == Constants.INVOICE_TYPE_INVOICE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _orderRepository.GetById(newObj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_INVOICED;
                    await _orderRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Invoice created");
                }
            }

            //when creditnote is created, if order is in invoiced state, then change it to invoiced
            if (newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                var orderObj = await _orderRepository.GetById(newObj.Order_Id);
                if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED)
                {
                    orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_CONTROLLED;
                    await _orderRepository.Update(orderObj);
                    //add history
                    await addOrderHistory(orderObj, "Credit note created");
                }
            }

            if (newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE && newObj.Status == Constants.INVOICE_STATUS_COMPLETED && newObj.Invoice_Ref != null)
            {
                //when credit note is created, delete the respective akonto rows from overview
                await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                //put back warehouse qties
                //THIS MUST BE CALLED BEFORE THE ReleaseInvoicedHoursAndOrderlines METHOD
                await putBackWarehouseQtiesOnDeletionOrCreditNoteCreation((int)newObj.Invoice_Ref);

                //if it is credit note, then release shopbox entries of its respective invoice
                await ReleaseInvoicedHoursAndOrderlines((int)newObj.Invoice_Ref);
            }

            return newObj;
        }

        private async Task<int> getInvoiceOrCreditNoteNumber()
        {
            int numStarts = 0;

            int lastNumberFromERP = await _syncForIntegrations.GetLastInvoiceNumberFromERP();
            if (lastNumberFromERP > 0)
            {
                lastNumberFromERP = lastNumberFromERP + 1;
                return lastNumberFromERP;
            }

            try
            {
                numStarts = Convert.ToInt32(_configuration["PO_InvoiceOrCreditNote_StartNumber"]); // 30000;
            }
            catch
            {

                numStarts = 0;
            }

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.InvoiceNumberStartsAt != null && systemConfig.InvoiceNumberStartsAt != 0)
            {
                numStarts = (int)systemConfig.InvoiceNumberStartsAt;
            }

            int numStarts_fromDB = 0;
            var allRecords = await _invoiceRepository.GetAll();
            if (allRecords != null && allRecords.Count() > 0)
            {
                numStarts_fromDB = allRecords.Max(x => x.Number ?? numStarts);
            }
            if (numStarts_fromDB == 0)
            {
                numStarts_fromDB = numStarts - 1;
            }
            else if (numStarts_fromDB < numStarts)
            {
                numStarts_fromDB = numStarts;
            }

            numStarts_fromDB = numStarts_fromDB + 1;// always set the last number so it will take the next number if you want 1001, then set 1000 in the DB settings table
            return numStarts_fromDB;
        }

        private async Task takeOutWarehouseQtiesOnInvoicing(int invoiceId)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0
                                                                                && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            await _orderOverviewServices.CalculateTotalStockOfProduct(records.ToList());
        }

        public async Task addOrderHistory(Order obj, string comments = null) // on order status change during invoice/credit note
        {
            OrderHistory orderHistory = new OrderHistory();
            orderHistory.OrderId = obj.Id;
            orderHistory.Status = obj.Status;
            orderHistory.UpdatedOn = DateTime.Now;
            orderHistory.UpdatedBy = _authServices.GetUserId();
            if (!string.IsNullOrEmpty(comments))
            {
                orderHistory.Comments = comments;
            }
            else
            {
                orderHistory.Comments = "Updated";
            }
            await _orderHistoryRepository.Add(orderHistory);
        }


        public async Task CheckIfCreditNoteAndReleaseInvoice(Invoice obj)
        {
            if (obj.Type == Constants.INVOICE_TYPE_CREDITNOTE && obj.Invoice_Ref != null)
            {
                var refObj = await _invoiceRepository.GetById(obj.Invoice_Ref ?? 0);
                if (refObj != null)
                {
                    refObj.Has_CreditNote = false;
                    await _invoiceRepository.Update(refObj);
                }
            }
        }

        public async Task ReleaseInvoicedHoursAndOrderlines(int invoiceId)
        {
            await releaseOverviewRecords(invoiceId);
            await releaseHours(invoiceId);
            await releaseProducts(invoiceId);

        }

        private async Task putBackWarehouseQtiesOnDeletionOrCreditNoteCreation(int invoiceId)
        {

            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0
                                                                                && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            await _orderOverviewServices.HandleOrderMaterialDeletionAndAdjustStocks(records.ToList());
        }

        private async Task releaseOverviewRecords(int invoiceId)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
            foreach (var item in records)
            {
                item.Invoice_Id = null;
                item.Invoice_Item_Id = null;
                await _orderOverviewRepository.Update(item);
            }
        }

        private async Task removedOverviewAkontoRowsWhenCreditNoteIsCreated(int invoiceId)
        {
            var invoiceObj = await _invoiceRepository.GetById(invoiceId);
            if (invoiceObj != null && invoiceObj.Is_Akonto != null && (bool)invoiceObj.Is_Akonto)
            {
                var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Is_Akonto != null && (bool)x.Is_Akonto);
                if (records != null)
                {
                    foreach (var item in records)
                    {
                        await _orderOverviewRepository.Delete(item);
                    }
                }
            }
        }

        private async Task releaseHours(int invoiceId)
        {
            var hours = await _hoursRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceId);
            foreach (var item in hours)
            {
                item.Invoice_Id = null;
                await _hoursRepository.Update(item);
            }
        }

        private async Task releaseProducts(int invoiceId)
        {
            var orderProducts = await _orderProductRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceId);
            foreach (var item in orderProducts)
            {
                item.Invoice_Id = null;
                item.Invoice_Item_Id = null;
                await _orderProductRepository.Update(item);
            }
        }

        #endregion

        public async Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId)
        {
            KidNumberStringObject kidNumberObject = new KidNumberStringObject();
            string customerAccNumber = string.Empty;
            var customerObj = await _companyRepository.GetById(customerId);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }
            kidNumberObject.KidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
            return kidNumberObject;
        }

        public void makeSureInvoicelineCalculationIsCorrect(InvoiceItem invoiceItem)
        {
            var qty = invoiceItem.Qty ?? 0;
            var salePrice = invoiceItem.Base_Price ?? 0;
            var discount = invoiceItem.Discount ?? 0;

            var sumExVat = qty * salePrice * (1 - discount / 100);
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            var difference = Math.Abs(sumExVat - (invoiceItem.Sum_Ex_Vat ?? 0));
            if (difference > 0.05M)
            {
                throw new Exception($"Mismatch found in sum excluding vat at row '{invoiceItem.Description}' with invoice qty {invoiceItem.Qty}, Difference={difference} !");
            }

            decimal vat = invoiceItem.Vat ?? 0;
            if (vat != 0)
            {
                vat = vat / 100;
            }

            var sumIncVat = sumExVat * (1 + vat);
            sumIncVat = Math.Round(sumIncVat, 2, MidpointRounding.AwayFromZero);
            var totalDifference = Math.Abs(sumIncVat - (invoiceItem.Price ?? 0));
            if (totalDifference > 0.05M)
            {
                throw new Exception($"Mismatch found in total sum at row '{invoiceItem.Description}' with invoice qty {invoiceItem.Qty}, Difference={totalDifference} !");
            }
        }

        public async Task ReleaseEntriesFromInvoiceOnCreationFailed(Invoice invoice)
        {
            if (invoice != null && invoice.Id != 0)
            {
                await _invoiceRepository.Delete(invoice);

                await _invoiceItemRepository.DeleteMultiple(x => x.Invoice_Id == invoice.Id);

                var invoiceHistoryObj = await _invoiceHistoryRepository.GetSingle(x => x.Invoice_Id == invoice.Id);
                if (invoiceHistoryObj != null)
                {
                    await _invoiceHistoryRepository.Delete(invoiceHistoryObj);
                    await _invoiceItemHistoryRepository.DeleteMultiple(x => x.InvoiceHistory_Id == invoiceHistoryObj.Id);
                }

                int order_id = invoice.Order_Id;
                var orderHours = await _hoursRepository.GetMultiple(x => x.Order_Id == order_id);
                var orderProducts = await _orderProductRepository.GetMultiple(x => x.OrderId == order_id);
                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoice.Id);

                foreach (var item in orderOverviews)
                {
                    //update the respective hour or product entry
                    if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                    {
                        var hourObj = orderHours.FirstOrDefault(x => x.Id == item.Entry_Id);
                        if (hourObj != null)
                        {
                            hourObj.Invoice_Id = null;
                            await _hoursRepository.Update(hourObj);
                        }
                    }

                    //update the respective product entry
                    if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                    {
                        var orderProductObj = orderProducts.FirstOrDefault(x => x.Id == item.Entry_Id);
                        if (orderProductObj != null)
                        {
                            orderProductObj.Invoice_Id = null;
                            orderProductObj.Invoice_Item_Id = null;
                            await _orderProductRepository.Update(orderProductObj);
                        }
                    }

                    //update overview entry as invoiced
                    item.Invoice_Id = null;
                    item.Invoice_Item_Id = null;
                    await _orderOverviewRepository.Update(item);
                }
            }
        }

        public async Task<bool> CanCreateInvoice(int order_id)
        {
            var orderOverviewsResult = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                                                && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                && (x.Is_Excluded_From_Invoice != true)
                                                && (x.Is_Excluded != true)
                                                // && (x.Is_Excluded == null || (x.Is_Excluded != null && !(bool)x.Is_Excluded))
                                                );
            var orderOverviews = orderOverviewsResult.OrderBy(x => x.Order_Index).ToList();
            if (orderOverviews != null && orderOverviews.Count > 0)
            {
                return true;
            }

            //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
            //have been used already
            var normalInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
            && (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));

            if (normalInvoices == null || normalInvoices.Count() == 0)
            {
                var akontoInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
            && x.Is_Akonto != null && (bool)x.Is_Akonto);
                var allInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                foreach (var akontoInvoice in akontoInvoices)
                {
                    var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                    if (akontoRows != null && akontoRows.Count() > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public async Task<IEnumerable<Invoice>> GetExistingStandardInvoices(int orderId)
        {
            var normalInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == orderId
               && x.Type == Constants.INVOICE_TYPE_INVOICE
               && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
               && (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));
            return normalInvoices;
        }

        public async Task<Invoice> CreateAkontoInvoice(int order_id)
        {
            Invoice invoice = new Invoice();
            var order = await _orderRepository.GetById(order_id);
            if (order == null)
            {
                return invoice;
            }
            invoice.Is_Akonto = true;
            invoice.Order_Id = order_id;
            invoice.OrderCustomer_Id = order.CustomerId;
            invoice.Your_Reference = order.Your_Reference;
            invoice.Type = Constants.INVOICE_TYPE_INVOICE;
            invoice.Invoice_Date = DateTime.Now;
            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
            invoice.Comments = order.Description;
            invoice.Tasks_Performed = order.Tasks_Performed;
            var customerObj = await _companyRepository.GetById(order.CustomerId);
            if (customerObj != null)
            {
                invoice.OrderCustomerData = JsonConvert.SerializeObject(customerObj);
                invoice.OrderCustomerName = customerObj.Name;

                if (customerObj.Company_Id != null && customerObj.Company_Id != 0)
                {
                    customerObj = await _companyRepository.GetById(customerObj.Company_Id ?? 0);
                }
                if (customerObj == null)
                {
                    customerObj = new Customer();
                }
                invoice.Customer_Id = customerObj.Id;
                invoice.CustomerData = JsonConvert.SerializeObject(customerObj);
                invoice.CustomerName = customerObj.Name;
                invoice.CustomerSupplyDiscountRate = customerObj.Supply_Discount_Rate;
            }

            //take and set the address
            var customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id &&
                                        x.IsDefault != null && (bool)x.IsDefault);
            if (customerAddress == null)
            {
                customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id);
            }
            if (customerAddress == null)
            {
                customerAddress = new CustomerAddress();
            }
            invoice.CustomerAddressData = JsonConvert.SerializeObject(customerAddress);

            var orderPaymentTerm = order.Payment_Term ?? 0;
            int defaultPaymentTerms = orderPaymentTerm != 0 ? orderPaymentTerm : (customerObj.PaymentTerm ?? 0);
            invoice.Payment_Term = defaultPaymentTerms;
            invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms);

            if (order.Contact_Id != null)
            {
                var contactObj = await _contactsRepository.GetById(order.Contact_Id ?? 0);
                if (contactObj != null)
                {
                    invoice.Your_Contact = $"{contactObj.FirstName} {contactObj.LastName}";
                }
            }

            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            var userId = _authServices.GetUserId();
            var userObj = await _usersRepository.GetById(userId);
            if (userObj != null)
            {
                invoice.CreatedBy = userId;
                invoice.Modified_By = userId;
                invoice.CreatedByName = userObj.Name;
                invoice.CreatedByInitial = userObj.Initial;
                invoice.ModifiedByName = userObj.Name;
                invoice.ModifiedByInitial = userObj.Initial;
            }
            invoice.Modified_On = DateTime.Now;
            invoice.CreatedOn = DateTime.Now;

            //set commonsetting data
            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id != 0);
            if (commonSetting == null)
            {
                commonSetting = new CommonSetting();
            }
            invoice.CommonSettingData = JsonConvert.SerializeObject(commonSetting);

            invoice = await _invoiceRepository.Add(invoice);

            //add default akonto invoice row
            InvoiceItem invoiceItem = new InvoiceItem();
            invoiceItem.Is_Akonto = true;
            invoiceItem.Invoice_Id = invoice.Id;
            invoiceItem.Order_Index = 0;
            invoiceItem.Description = "Akonto";
            invoiceItem.Qty = 1;
            invoiceItem.Entered_Qty = 1;
            invoiceItem.Cost = 0;
            invoiceItem.Net_Price = 0;
            invoiceItem.Vat = 25;
            var defaultUnitObj = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (defaultUnitObj != null)
            {
                invoiceItem.Unit_Id = defaultUnitObj.Id;
            }
            var unitObj = await _unitsRepository.GetById(invoiceItem.Unit_Id ?? 0);
            if (unitObj != null)
            {
                invoiceItem.ProductUnitName = unitObj.Name;
            }

            await _invoiceItemRepository.Add(invoiceItem);

            //add history
            await AddInvoiceHistory(invoice, new List<InvoiceItem> { invoiceItem });

            return invoice;
        }

        public async Task<string> ExportToUni(List<int> invoiceIds)
        {
            string filePath = string.Empty;
            List<InvoiceUniCustomerInfo> invoiceUniCustomerInfos = new List<InvoiceUniCustomerInfo>();
            List<InvoiceUniInvoiceInfo> invoiceUniInvoiceInfos = new List<InvoiceUniInvoiceInfo>();
            List<InvoiceUniLine> invoiceUniLines = new List<InvoiceUniLine>();
            var productTaxes = await _productTaxRepository.GetAll();
            var products = await _productRepository.GetAll();
            foreach (var invoice_id in invoiceIds)
            {
                var invoiceObj = await _invoiceRepository.GetById(invoice_id);
                if (invoiceObj != null)
                {
                    var customer = JsonConvert.DeserializeObject<Customer>(invoiceObj.CustomerData);
                    if (customer == null)
                    {
                        customer = new Customer();
                    }
                    var customerAddress = JsonConvert.DeserializeObject<CustomerAddress>(invoiceObj.CustomerAddressData);
                    if (customerAddress == null)
                    {
                        customerAddress = new CustomerAddress();
                    }
                    InvoiceUniCustomerInfo customerInfo = new InvoiceUniCustomerInfo();
                    customerInfo.Type = 30;
                    customerInfo.Address = customerAddress.Address1;
                    customerInfo.Address_2 = customerAddress.Address2;
                    customerInfo.City = customerAddress.City;
                    customerInfo.Customer_Name = customer.Name;
                    customerInfo.Customer_Number = customer.Custom_Number != null ? customer.Custom_Number.ToString() : string.Empty;
                    customerInfo.MVA_nummer = customer.OrganizationNumber;
                    customerInfo.Post_Code = customerAddress.PostCode != null ? customerAddress.PostCode.ToString() : string.Empty;
                    customerInfo.Telefon = customer.Phone;
                    invoiceUniCustomerInfos.Add(customerInfo);

                    InvoiceUniInvoiceInfo invoiceInfo = new InvoiceUniInvoiceInfo();
                    invoiceInfo.Type = 80;
                    invoiceInfo.Fakturanr = invoiceObj.Number != null ? invoiceObj.Number.ToString() : string.Empty;
                    invoiceInfo.Kundenr = customer.Custom_Number != null ? customer.Custom_Number.ToString() : string.Empty;
                    invoiceInfo.Status = 0;
                    invoiceInfo.Totalsum = invoiceObj.Total_Sum ?? 0;
                    invoiceInfo.Sum_moms = 0;//total of vat should be here
                    invoiceInfo.Navn = customer.Name;
                    invoiceInfo.Adresse = customerInfo.Address;
                    invoiceInfo.Adresse_2 = customerInfo.Address_2;
                    invoiceInfo.Postnr = customerInfo.Post_Code;
                    invoiceInfo.Poststed = customerInfo.City;
                    invoiceInfo.Referanse = invoiceObj.Your_Reference;
                    invoiceInfo.Fakt_dato = invoiceObj.Invoice_Date != null ? invoiceObj.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    invoiceInfo.Forfalls_dato = invoiceObj.Due_Date != null ? invoiceObj.Due_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                    invoiceUniInvoiceInfos.Add(invoiceInfo);

                    var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);

                    foreach (var item in invoiceItems)
                    {
                        InvoiceUniLine line = new InvoiceUniLine();
                        line.Type = 81;
                        line.Kundenr = customerInfo.Customer_Number;
                        var productObj = products.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (productObj != null)
                        {
                            line.Varenr = productObj.Number;
                        }
                        line.Antall = item.Qty ?? 0;
                        line.Pris = item.Price ?? 0;
                        line.Rabatt = item.Discount ?? 0;
                        line.kontonr = "3000";//verify this
                        decimal vat = 0;
                        var taxObj = productTaxes.FirstOrDefault(x => x.Percentage == (float)item.Vat);
                        if (taxObj != null && taxObj.Uni_Value != null)
                        {
                            vat = (decimal)taxObj.Uni_Value;
                        }
                        line.momskode = vat;
                        line.Varetekst = item.Description;
                        invoiceUniLines.Add(line);
                    }

                }
            }

            filePath = prepareUniCsv(invoiceUniCustomerInfos, invoiceUniInvoiceInfos, invoiceUniLines);
            foreach (var id in invoiceIds)
            {
                var invoiceObj = await _invoiceRepository.GetById(id);
                if (invoiceObj != null)
                {
                    invoiceObj.Exported_For_Uni = true;
                    await _invoiceRepository.Update(invoiceObj);
                }
            }

            return filePath;
        }

        private string prepareUniCsv(List<InvoiceUniCustomerInfo> customerInfos,
            List<InvoiceUniInvoiceInfo> invoiceInfos,
            List<InvoiceUniLine> invoiceUniLines)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "uni_export_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".csv";

            using (var writer = new StreamWriter(filePath))
            using (var csv = new CsvWriter(writer, CultureInfo.InvariantCulture))
            {
                csv.Configuration.Delimiter = ";";
                csv.Configuration.TrimOptions = TrimOptions.Trim;
                csv.Configuration.HasHeaderRecord = false;
                csv.WriteRecords(customerInfos);
                csv.WriteRecords(invoiceInfos);
                csv.WriteRecords(invoiceUniLines);
            }
            return filePath;
        }

        private Dictionary<string, string> initializeVismaInvoiceItemLine()
        {
            Dictionary<string, string> keyValuePairs = new Dictionary<string, string>();
            keyValuePairs.Add("VoNo", "");
            keyValuePairs.Add("VoDt", "");
            keyValuePairs.Add("Valdt", "");
            keyValuePairs.Add("VoTp", "");
            keyValuePairs.Add("DbAcNo", "");
            keyValuePairs.Add("DbTxCd", "");
            keyValuePairs.Add("CrAcNo", "");
            keyValuePairs.Add("CrTxCd", "");
            keyValuePairs.Add("Cur", "");
            keyValuePairs.Add("CurAm", "");
            keyValuePairs.Add("Am", "");
            keyValuePairs.Add("InvoNo", "");
            keyValuePairs.Add("DueDt", "");
            keyValuePairs.Add("Txt", "");
            keyValuePairs.Add("R2", "");
            keyValuePairs.Add("CID", "");

            return keyValuePairs;
        }

        private string CreateZipFile(string zipPath, List<ArchiveFile> fileList)
        {
            byte[] result;

            using (var packageStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(packageStream, ZipArchiveMode.Create, true))
                {
                    foreach (var virtualFile in fileList)
                    {
                        //Create a zip entry for each attachment
                        var zipFile = archive.CreateEntry(virtualFile.Name + "." + virtualFile.Extension);
                        using (var sourceFileStream = new MemoryStream(virtualFile.FileBytes))
                        using (var zipEntryStream = zipFile.Open())
                        {
                            sourceFileStream.CopyTo(zipEntryStream);
                        }
                    }
                }
                result = packageStream.ToArray();
            }
            File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = File.ReadAllBytes(filePath)
            };
        }


        public async Task AddInvoiceHistory(Invoice invoice, List<InvoiceItem> invoiceItems)
        {
            InvoiceHistory invoiceHistory = _mapper.Map<InvoiceHistory>(invoice);
            invoiceHistory.Id = 0;
            invoiceHistory.Invoice_Id = invoice.Id;
            invoiceHistory.Modified_On = DateTime.Now;

            invoiceHistory = await _invoiceHistoryRepository.Add(invoiceHistory);

            foreach (var item in invoiceItems)
            {
                var invoiceItemHistory = _mapper.Map<InvoiceItemHistory>(item);
                invoiceItemHistory.Id = 0;
                invoiceItemHistory.InvoiceHistory_Id = invoiceHistory.Id;
                await _invoiceItemHistoryRepository.Add(invoiceItemHistory);
            }
        }

        public async Task<string> ExportInvoicesAsExcel(MultipleIntIds ids)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Fakturaer_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (ids != null)
            {
                var invoices = await _invoiceRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (invoices != null && invoices.Count() > 0)
                {
                    var allOrders = await _orderRepository.GetAll();
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                    FileInfo file = new FileInfo(filePath);
                    using (ExcelPackage package = new ExcelPackage(file))
                    {
                        // add a new worksheet to the empty workbook
                        ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Fakturaer");

                        int row = 0;

                        //Headers
                        row++;
                        worksheet.Cells[$"A{row}"].Value = "Nummer";
                        worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"B{row}"].Value = "Faktura til";
                        worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"C{row}"].Value = "Kunde";
                        worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"D{row}"].Value = "Type";
                        worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"E{row}"].Value = "Ordre nummer";
                        worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"F{row}"].Value = "Fakturadato";
                        worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"G{row}"].Value = "Forfall";
                        worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"H{row}"].Value = "Sum u/MVA";
                        worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"I{row}"].Value = "DG%";
                        worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"J{row}"].Value = "Status";
                        worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                        foreach (var invoice in invoices)
                        {
                            row++;
                            worksheet.Cells[$"A{row}"].Value = invoice.Number;
                            worksheet.Cells[$"B{row}"].Value = invoice.CustomerName;
                            worksheet.Cells[$"C{row}"].Value = invoice.OrderCustomerName;
                            worksheet.Cells[$"D{row}"].Value = invoice.Type == 1 ? "Faktura" : invoice.Type == 2 ? "Kreditnota" : string.Empty; // invoice.P;
                            string orderNumber = string.Empty;
                            var orderObj = allOrders.FirstOrDefault(x => x.Id == invoice.Order_Id);
                            if (orderObj != null)
                            {
                                orderNumber = orderObj.Number != null && orderObj.Number > 0 ? orderObj.Number.ToString() : String.Empty;
                            }
                            worksheet.Cells[$"E{row}"].Value = orderNumber;
                            worksheet.Cells[$"F{row}"].Value = invoice.Invoice_Date != null ? invoice.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                            worksheet.Cells[$"G{row}"].Value = invoice.Due_Date != null ? invoice.Due_Date.Value.ToString("dd.MM.yyyy") : string.Empty;
                            worksheet.Cells[$"H{row}"].Value = invoice.Total_Sum == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)invoice.Total_Sum);
                            worksheet.Cells[$"I{row}"].Value = invoice.DG_Percentage == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)invoice.DG_Percentage);
                            string completionType = string.Empty;
                            switch (invoice.Completion_Type)
                            {
                                case 1:
                                    completionType = "Utkast";
                                    break;
                                case 2:
                                    completionType = "Nedlasting";
                                    break;
                                case 3:
                                    completionType = "EHF";
                                    break;
                                case 4:
                                    completionType = "E-post";
                                    break;
                            }

                            worksheet.Cells[$"J{row}"].Value = completionType;
                        }

                        for (int i = 1; i <= 9; i++)
                        {
                            worksheet.Column(i).Width = 20;
                        }


                        package.Save(); //Save the workbook.
                    }
                }
            }
            return filePath;
        }

        public async Task<SharePointIdAndAzurePath> UploadInvoicePdfToDMS(Invoice invoice, string fileName)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string pdfPath = Path.Combine(tempDir, fileName);
            if (File.Exists(pdfPath) && invoice.Number != null)
            {
                var orderObj = await _orderRepository.GetById(invoice.Order_Id);
                if (orderObj != null)
                {
                    string parentId = orderObj.SharePoint_Id;
                    if (string.IsNullOrEmpty(parentId))
                    {
                        parentId = orderObj.AzureSharePath;
                    }
                    if (!string.IsNullOrEmpty(parentId))
                    {
                        string invoiceFolderPath = await _documentManagementServices.FindOrCreateFolder(orderObj.SharePoint_Id, orderObj.AzureSharePath, Constants.ORDER_INVOICE_FOLDER);
                        if (invoiceFolderPath != null)
                        {
                            string respectiveInvoicePath = await _documentManagementServices.FindOrCreateFolder(invoiceFolderPath, invoiceFolderPath, invoice.Number.Value.ToString());
                            if (!string.IsNullOrEmpty(respectiveInvoicePath))
                            {
                                string newPdfPath = Path.Combine(tempDir, $"{Path.GetFileNameWithoutExtension(pdfPath)}-{DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss")}.pdf");

                                if (File.Exists(newPdfPath))
                                {
                                    File.Delete(newPdfPath);
                                }

                                File.Copy(pdfPath, newPdfPath, true);

                                if (File.Exists(newPdfPath))
                                {
                                    var result = await _documentManagementServices.UploadFile(respectiveInvoicePath, newPdfPath, null);
                                    return result;
                                }
                            }
                        }
                    }
                }
            }
            return null;
        }

        #region INVOICE_HTML_GENERATION_LOGIC
        public async Task<string> GenerateInvoiceHtmlContent(int orderId, int invoiceId, InvoiceAndInvoiceItems invoiceAndInvoiceItems)
        {
            Invoice invoiceObj = null;
            IEnumerable<InvoiceItem> listOfInvoiceItems = null;

            if(invoiceId != 0)
            {
                invoiceObj = await _invoiceRepository.GetSingle(x => x.Id == invoiceId);
                listOfInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceId);
            }
            else if(invoiceAndInvoiceItems != null)
            {
                invoiceObj = invoiceAndInvoiceItems.Invoice;
                listOfInvoiceItems = invoiceAndInvoiceItems.InvoiceItems;
            }

            if(invoiceObj == null)
            {
                throw new Exception("No Invoice is found!");
            }
            
            var orderObj = await _orderRepository.GetSingle(x => x.Id == invoiceObj.Order_Id);
            var systemInfomation = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemInfomation == null) systemInfomation = new SystemConfiguration();
            
            var allTranslations = await _translationRepository.GetAll();

            var orderEquipments = new List<EquipmentData>();
            var invoiceEquipmentsList = new InvoiceEquipmentModel();
            if(systemInfomation.HideEquipmentDetailsOnInvoice == null || systemInfomation.HideEquipmentDetailsOnInvoice == false)
            {
                var allOrderEquipments = await _orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderId);
                var allEquipments = await _equipmentRepository.GetAll();

                foreach (var orderEquipment in allOrderEquipments)
                {
                    var isExistingAlready = orderEquipments.Find(x => x.Equipment_Id == orderEquipment.Equipment_Id);
                    if (isExistingAlready == null)
                    {
                        var rawOrderEquipmentData = JsonConvert.SerializeObject(orderEquipment);
                        var orderEquipmentModel = JsonConvert.DeserializeObject<EquipmentData>(rawOrderEquipmentData);

                        var equipmentObj = allEquipments.FirstOrDefault(x => x.Id == orderEquipment.Equipment_Id);
                        if (equipmentObj != null)
                        {
                            orderEquipmentModel.Equipment_Machine = equipmentObj.Machine;
                            orderEquipmentModel.Equipment_Number = equipmentObj.Number;
                        }
                        orderEquipments.Add(orderEquipmentModel);
                    }
                }
            }
            
            if (orderEquipments != null && orderEquipments.Count() > 0)
            {
                var listOfMachineNames = orderEquipments.Where(x => !string.IsNullOrEmpty(x.Equipment_Machine)).Select(x => x.Equipment_Machine).ToList();
                var listOfMachineNumbers = orderEquipments.Where(x => !string.IsNullOrEmpty(x.Equipment_Number)).Select(x => x.Equipment_Number).ToList();
                invoiceEquipmentsList.MachineNames = string.Join(", ", listOfMachineNames);
                invoiceEquipmentsList.MachineNumbers = string.Join(", ", listOfMachineNumbers);
            }

            var allUnits = await _unitsRepository.GetAll();

            int invoiceFileType = systemInfomation.Invoice_Pdf_Template_File_Id != null ? (int)systemInfomation.Invoice_Pdf_Template_File_Id : 1;
            string[] pricesList = { "Net_Price", "Cost", "DB", "DG" };
            string[] discountList = { "Discount" };
            string[] vatList = { "Vat" };
            string[] priceAndUnitList = { "Price", "ProductUnitName" };

            //var invoiceObj = allInvoices.ToList().Find(x => x.Id == invoiceId);
            if (invoiceObj != null)
            {
                InvoicePayloadForHtmlCreationModel creationModel = new InvoicePayloadForHtmlCreationModel();
                var invoiceModel = JsonConvert.SerializeObject(invoiceObj);
                creationModel = JsonConvert.DeserializeObject<InvoicePayloadForHtmlCreationModel>(invoiceModel);
                string customerLocale = "En";
                if (invoiceObj.Customer_Id != null)
                {
                    var kidObj = await GenerateKidNunmber(invoiceObj.Number.ToString(), (int)invoiceObj.Customer_Id);
                    if (kidObj != null)
                    {
                        creationModel.KidNumber = kidObj.KidNumber;
                    }
                    if (creationModel.CustomerData != null)
                    {
                        creationModel.CustomerObjData = JsonConvert.DeserializeObject<Customer>(creationModel.CustomerData);
                        if (!string.IsNullOrEmpty(creationModel.CustomerObjData.Language))
                        {
                            string captilizeTheFirstWordInLang = firstCharToUpper(creationModel.CustomerObjData.Language);
                            customerLocale = captilizeTheFirstWordInLang;
                        }
                    }
                }
                string locale = customerLocale;
                // Add the translation data!!
                var translationsList = getInvoiceReportTranslationData(systemInfomation, allTranslations.ToList(), locale);

                var headers = invoiceReportHeaders(locale, allTranslations.ToList());

                if (systemInfomation.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfomation.DontShowProductNumberInInvoicePDFAndEHF) headers = headers.Where(x => x.Value != "Number").ToList();
                headers = headers.Where(x => !pricesList.Contains(x.Value)).ToList();

                //var listOfInvoiceItems = allInvoiceItems.Where(x => x.Invoice_Id == invoiceId);
                foreach (var element in listOfInvoiceItems)
                {
                    var number = !string.IsNullOrEmpty(element.Number) ? element.Number : element.ProductNumber;
                    element.Number = number;
                    var unitObj = allUnits.FirstOrDefault(x => x.Id == element.Unit_Id);
                    if (!string.IsNullOrEmpty(element.ProductUnitName)) element.ProductUnitName = unitObj != null ? unitObj.Name : string.Empty;
                    if (!string.IsNullOrEmpty(element.Comments))
                    {
                        element.Comments = element.Comments.Replace("\n", "<br />");
                    }
                }
                if (listOfInvoiceItems != null && listOfInvoiceItems.Count() > 0)
                {
                    if (invoiceFileType != 3)
                    {
                        bool anyHasDiscount = listOfInvoiceItems.Where(x => x.Discount > 0).Count() > 0;
                        if (!anyHasDiscount)
                        {
                            headers = headers.Where(x => !discountList.Contains(x.Value)).ToList();
                            headers[1].ReportWidth = "27%";
                        }

                        bool anyHasVat = listOfInvoiceItems.Where(x => x.Vat > 0).Count() > 0;
                        if (!anyHasVat)
                        {
                            headers = headers.Where(x => !vatList.Contains(x.Value)).ToList();
                            headers[1].ReportWidth = "27%";
                        }
                    }
                }
                listOfInvoiceItems = listOfInvoiceItems.Where(x => x.Parent_Row == null || (x.Parent_Row != null && x.Parent_Row <= 0));
                creationModel.TotalValues = CalculateTotalValues(listOfInvoiceItems.ToList());
                creationModel.InvoiceEquipmentModel = invoiceEquipmentsList;
                if (creationModel.CustomerAddressData != null)
                {
                    creationModel.CustomerAddressObjData = JsonConvert.DeserializeObject<CustomerAddress>(creationModel.CustomerAddressData);
                }
                if (creationModel.OrderCustomerData != null)
                {
                    creationModel.OrderCustomerObjData = JsonConvert.DeserializeObject<Customer>(creationModel.OrderCustomerData);
                }
                if (creationModel.ProjectData != null)
                {
                    creationModel.ProjectObjData = JsonConvert.DeserializeObject<Project>(creationModel.ProjectData);
                }
                if (creationModel.CommonSettingData != null)
                {
                    creationModel.CommonSettingObjData = JsonConvert.DeserializeObject<CommonSetting>(creationModel.CommonSettingData);
                }
                // have to add thousand separetor!
                //var orderObj = allOrders.Single(x => x.Id == invoiceObj.Order_Id);
                if (orderObj != null)
                {
                    creationModel.Order_Number = orderObj.Number.ToString();
                    creationModel.Order_Name = orderObj.Name;
                    creationModel.ProjectNameNumber = creationModel.Order_Number;
                    if (!string.IsNullOrEmpty(creationModel.ProjectNameNumber)) creationModel.ProjectNameNumber += creationModel.Order_Name;
                    else creationModel.ProjectNameNumber += creationModel.Order_Name;
                }

                creationModel.CurrencyName= await _currencyServices.GetDefaultCurrency();
                if (invoiceObj.InvoiceCurrencyId != null && invoiceObj.InvoiceCurrencyId > 0)
                {
                    var currencyObj = await _currencyListRepository.GetSingle(x => x.Id == invoiceObj.InvoiceCurrencyId);
                    if (currencyObj != null)
                    {
                        creationModel.CurrencyName = currencyObj.Name;
                    }
                }

                if (invoiceFileType == 3)
                {
                    headers = headers.Where(x => !priceAndUnitList.Contains(x.Value)).ToList();
                    foreach (var head in headers)
                    {
                        switch (head.Value)
                        {
                            case "Base_Price":
                                var translatedKey = allTranslations.ToList().Find(x => x.SectionKey == "products" && x.Key == "price");
                                if (translatedKey != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                            case "Sum_Ex_Vat":
                                var translatedKey1 = allTranslations.ToList().Find(x => x.SectionKey == "invoice" && x.Key == "sum");
                                if (translatedKey1 != null)
                                {
                                    string langText = $"{locale}_Value";
                                    PropertyInfo propertyInfo = translatedKey1.GetType().GetProperty(langText);
                                    object propertyValue = propertyInfo.GetValue(translatedKey1);

                                    head.Text = (string)propertyValue;
                                }
                                break;
                        }
                    }
                }
                string base64Content = string.Empty;
                if (invoiceFileType == 1)
                {
                    base64Content = defaulInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation);
                }
                else if (invoiceFileType == 2)
                {
                    base64Content = urdalInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation);
                }
                else if (invoiceFileType == 3)
                {
                    base64Content = truckTechInvoiceHTML(headers, listOfInvoiceItems.ToList(), creationModel, translationsList, systemInfomation);
                }
                return base64Content;
            }
            else
            {
                return string.Empty;
            }
        }

        public InvoiceTotalValues CalculateTotalValues(List<InvoiceItem> invoiceItems)
        {
            InvoiceTotalValues totalValues = new InvoiceTotalValues();
            decimal calculateMVA = 0;
            foreach (var invoiceItem in invoiceItems)
            {
                if (invoiceItem.Parent_Row == null || (invoiceItem.Parent_Row != null && invoiceItem.Parent_Row <= 0))
                {
                    decimal sumExVat = invoiceItem.Sum_Ex_Vat ?? 0;
                    decimal cost = invoiceItem.Cost ?? 0;
                    decimal db = invoiceItem.DB ?? 0;
                    decimal vat = invoiceItem.Vat ?? 0;

                    totalValues.Sum += Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                    totalValues.Cost += Math.Round(cost, 2, MidpointRounding.AwayFromZero);
                    totalValues.DB += Math.Round(db, 2, MidpointRounding.AwayFromZero);
                    calculateMVA += ((sumExVat * vat) / 100);
                }
            }
            totalValues.Mva = calculateMVA;
            totalValues.DG = Math.Round(((totalValues.DB * 100) / (totalValues.Sum)), 2, MidpointRounding.AwayFromZero);
            var grandTotal = Math.Round(totalValues.Sum + totalValues.Mva, 2, MidpointRounding.AwayFromZero);

            decimal totalSumRoundedValue = Math.Round(grandTotal, MidpointRounding.AwayFromZero);
            totalValues.Rounding_Value = Math.Round(totalSumRoundedValue - grandTotal, 2, MidpointRounding.AwayFromZero);

            totalValues.InvoiceTotal = grandTotal;
            totalValues.DG_Percentage = totalValues.DG;
            return totalValues;
        }

        private List<InvoiceReportProductHeader> invoiceReportHeaders(string locale, List<Translation> allTranslations)
        {
            List<InvoiceReportProductHeader> headers = new List<InvoiceReportProductHeader>();
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "product", Value = "Number", Width = "6%", ReportWidth = "10%", Class = "text-left" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "description", Value = "Description", Width = "8%", ReportWidth = "30%", Class = "text-left" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "qty", Value = "Qty", Width = "5%", ReportWidth = "8%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "product", Key = "unit", Value = "ProductUnitName", Width = "5%", ReportWidth = "8%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "costPrice", Value = "Net_Price", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "salesPrice", Value = "Base_Price", Width = "15%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "discount", Value = "Discount", Width = "6%", ReportWidth = "5%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "sumeksMva", Value = "Sum_Ex_Vat", Width = "11%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "products", Key = "vat", Value = "Vat", Width = "8%", ReportWidth = "5%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "invoice", Key = "priceIncVat", Value = "Price", Width = "11%", ReportWidth = "11%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "timer", Key = "cost", Value = "Cost", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "DB", Key = "DB", Value = "DB", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            headers.Add(new InvoiceReportProductHeader() { Text = "", SectionKey = "DG", Key = "DG", Value = "DG", Width = "10%", ReportWidth = "10%", Class = "text-right" });
            if (!IsAdminRole())
            {
                headers = headers.Where(x => x.Value != "Net_Price" && x.Value != "Cost" && x.Value != "DB" && x.Value != "DG").ToList();
            }

            foreach (var head in headers)
            {
                var translatedKey = allTranslations.Find(x => x.SectionKey == head.SectionKey && x.Key == head.Key);
                if (translatedKey != null || (head.Key == "DB" || head.Key == "DG"))
                {
                    if (head.Key == "DB")
                    {
                        head.Text = "DB";
                    }
                    else if (head.Key == "DG")
                    {
                        head.Text = "DG";
                    }
                    else
                    {
                        string langText = $"{locale}_Value";
                        PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                        object propertyValue = propertyInfo.GetValue(translatedKey);
                        head.Text = (string)propertyValue;
                    }
                }
            }
            return headers;
        }

        private dynamic getInvoiceReportTranslationData(SystemConfiguration config, List<Translation> allTranslations, string locale)
        {
            var translations = new List<InvoiceReportTranslatons>();
            translations.Add(new InvoiceReportTranslatons() { Property = "order_number", SectionKey = "invoice", Key = (config.HasProjectModule != null && (bool)config.HasProjectModule ? "order" : "project") });
            translations.Add(new InvoiceReportTranslatons() { Property = "custom_number", SectionKey = "invoice", Key = "customNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "payment_Term", SectionKey = "invoice", Key = "paymentTerm" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoice", SectionKey = "reports", Key = "invoice" });
            translations.Add(new InvoiceReportTranslatons() { Property = "our_ref", SectionKey = "invoice", Key = "ourReference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "yourContact", SectionKey = "invoice", Key = "yourContact" });
            translations.Add(new InvoiceReportTranslatons() { Property = "customer", SectionKey = "customer", Key = "customer" });
            translations.Add(new InvoiceReportTranslatons() { Property = "your_ref", SectionKey = "invoice", Key = "yourReference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoiced_date", SectionKey = "invoice", Key = "invoicedDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "due_date", SectionKey = "invoice", Key = "duedate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoice_num", SectionKey = "invoice", Key = "invoiceNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "acc_no", SectionKey = "settings", Key = "accountNo" });
            translations.Add(new InvoiceReportTranslatons() { Property = "referencecomment", SectionKey = "invoice", Key = "reference" });
            translations.Add(new InvoiceReportTranslatons() { Property = "projectTitle", SectionKey = "invoice", Key = (config.HasProjectModule != null && (bool)config.HasProjectModule ? "order" : "project") });
            translations.Add(new InvoiceReportTranslatons() { Property = "description", SectionKey = "invoice", Key = "description" });
            translations.Add(new InvoiceReportTranslatons() { Property = "done", SectionKey = "invoice", Key = "done" });
            translations.Add(new InvoiceReportTranslatons() { Property = "round", SectionKey = "invoice", Key = "round" });
            translations.Add(new InvoiceReportTranslatons() { Property = "totalInclVat", SectionKey = "invoice", Key = "totalInclVat" });
            translations.Add(new InvoiceReportTranslatons() { Property = "price", SectionKey = "products", Key = "price" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sum", SectionKey = "reports", Key = "sum" });
            translations.Add(new InvoiceReportTranslatons() { Property = "machineName", SectionKey = "reports", Key = "machineName" });
            translations.Add(new InvoiceReportTranslatons() { Property = "machineNumber", SectionKey = "reports", Key = "machineNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "orderNumber", SectionKey = "order", Key = "orderNumber" });
            translations.Add(new InvoiceReportTranslatons() { Property = "invoiceInformation", SectionKey = "reports", Key = "invoiceInformation" });
            translations.Add(new InvoiceReportTranslatons() { Property = "kid", SectionKey = "reports", Key = "kid" });
            translations.Add(new InvoiceReportTranslatons() { Property = "bankAccount", SectionKey = "reports", Key = "bankAccount" });
            translations.Add(new InvoiceReportTranslatons() { Property = "dueDate", SectionKey = "reports", Key = "dueDate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "amount", SectionKey = "reports", Key = "amount" });
            translations.Add(new InvoiceReportTranslatons() { Property = "billingInformation", SectionKey = "reports", Key = "billingInformation" });
            translations.Add(new InvoiceReportTranslatons() { Property = "vatRate", SectionKey = "reports", Key = "vatRate" });
            translations.Add(new InvoiceReportTranslatons() { Property = "basis", SectionKey = "reports", Key = "basis" });
            translations.Add(new InvoiceReportTranslatons() { Property = "mva", SectionKey = "reports", Key = "mva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sumExclMva", SectionKey = "reports", Key = "sumExclMva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "sumMva", SectionKey = "reports", Key = "sumMva" });
            translations.Add(new InvoiceReportTranslatons() { Property = "rounding", SectionKey = "reports", Key = "rounding" });
            translations.Add(new InvoiceReportTranslatons() { Property = "totalPay", SectionKey = "reports", Key = "totalPay" });
            translations.Add(new InvoiceReportTranslatons() { Property = "project", SectionKey = "invoice", Key = "project" });
            translations.Add(new InvoiceReportTranslatons() { Property = "reminder_date", SectionKey = "invoice", Key = "reminderDate" });


            dynamic expando = new ExpandoObject();
            var translationValues = (IDictionary<string, object>)expando;

            foreach (var transation in translations)
            {
                var translatedKey = allTranslations.Find(x => x.SectionKey == transation.SectionKey && x.Key == transation.Key);
                if (translatedKey != null)
                {
                    string langText = $"{locale}_Value";
                    PropertyInfo propertyInfo = translatedKey.GetType().GetProperty(langText);
                    object propertyValue = propertyInfo.GetValue(translatedKey);

                    translationValues[transation.Property] = (string)propertyValue;
                }
            }

            return expando;
        }

        public static string firstCharToUpper(string input)
        {
            var arr = input.ToCharArray();
            arr[0] = Char.ToUpperInvariant(arr[0]);
            return new String(arr);
        }

        private bool IsAdminRole()
        {
            return _authServices.IsAdmin();
        }

        private string defaulInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal)}</ td >";
                        }
                        else if (head.Value == "Vat")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize {(head.Value == "ProductUnitName" ? "text-center" : "")}' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.ProjectObjData == null) payload.ProjectObjData = new Project();
                if (payload.OrderCustomerObjData == null) payload.OrderCustomerObjData = new Customer();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = CommonHelper.Truncate(sumExVat, 2);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = CommonHelper.Truncate((decimal)sumMva, 2);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.ReminderDate != null)
                {
                    reminderDate = payload.ReminderDate.Value.ToString("dd.MM.yyyy");
                }

                string content = @"<html><head>
                    <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                    <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                    <style>
                    .bold {
                      font-weight: bold !important;
                    }
                    .v-top {
                      vertical-align: top !important;
                    }
                    .lineshift {
                      white-space: pre-line !important;
                    }
                    .borderbottom {
                      border-bottom: 1px solid !important;
                    }
                    .bordertop {
                      border-top:  0.5px solid black;
                    }
                    .bottom_border {
                      border-bottom: 0.5px solid black;
                    }
                    .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                      border: none;
                    }
                    .report_result table td {
                      padding: 5px !important;
                    }
                    .div_bottom_border {
                      border-bottom: 1px solid black;
                    }
                    .total {
                      border-bottom: 1px solid !important;
                      border-top: 1px solid !important;
                    }
                    .alignright {
                      text-align: right !important;
                    }
                    .padding-top {
                      padding-top: 4px;
                    }
                    thead { display: table-header-group; }
                    tfoot { display: table-row-group; }
                    .products_list tr { page-break-inside: avoid; }
                    .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                    .products_list tr td, .products_list tr th { font-size: 14px; }
                    tbody tr td { text-align: justify;word-break: break-word;}
                    .table-condensed>tbody>tr>td { padding: 2px !important; }
                    .table-condensed>tbody>tr>th { padding: 2px !important; }
                    .hide-element { display: none !important; }
                    .text-uppercase { text-transform: uppercase; }
                    .reminder-section-bottom-space { margin-bottom: 12px }
                    </style>
                  </head>
                  <body>
                  <div class='container-fluid'>
                    <div class='row'>
                      <div class='col-xs-6'>
                        <div class='col-xs-12'>
                          <br>
                          <div class='col-xs-12'>
                            <h4>" + payload.CustomerObjData.Name + @"</h4>
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address1 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.Address2 + @"
                          </div>
                          <div class='col-xs-12'>
                            " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + payload.CustomerAddressObjData.Country + @"
                          </div>
                          <div class='clearfix'></div>
                        </div>
                      </div>
                      <div class='col-xs-6'>
                        <div class='row'><br></div>
                        <div class='col-xs-5'>
                            " + translation.invoice + @":
                        </div>
                        <div class='col-xs-7'>
                            " + payload.Number + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + translation.due_date + @":
                        </div>
                        <div class='col-xs-7'>
                            " + dueDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + translation.payment_Term + @":
                        </div>
                        <div class='col-xs-7'>
                            " + payload.Payment_Term + @" dager
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                            " + translation.invoiced_date + @":
                        </div>
                        <div class='col-xs-7'>
                            " + invoiceDate + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.reminder_date + @":
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                            " + reminderDate + @"
                        </div>
                        <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                           " + translation.custom_number + @":
                        </div>
                        <div class='col-xs-7'>
                            " + payload.CustomerObjData.Custom_Number + @"
                        </div>
                        <div class='clearfix'>
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-5" : "hide-element") + @"'>
                            " + translation.project + @":
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-7" : "hide-element") + @"'>
                           " + payload.ProjectObjData.Number + @" " + payload.ProjectObjData.Name + @"
                        </div>
                        <div class='" + (!string.IsNullOrEmpty(translation.project) ? "clearfix" : "hide-element") + @"'></div>
                        <div class='col-xs-5'>
                            " + translation.order_number + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Order_Number + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.our_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OurReferenceName + @" <br>
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.your_ref + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.Your_Reference + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.customer + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.OrderCustomerObjData.Name + @"
                        </div>
                        <div class='clearfix'></div>
                        <div class='col-xs-5'>
                           " + translation.referencecomment + @":
                        </div>
                        <div class='col-xs-7'>
                           " + payload.ReferenceComment + @"
                        </div>
                        <div class='clearfix'></div>
                      </div>
                      <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                        <h5 class='text-uppercase'><strong>BETALINGSPÅMINNELSE</strong></h5>
                        <p>
                          Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.
                        </p>
                      </div>
                      <div class='col-xs-12 padding-top'>
                        <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                      </div>
                      <div class='col-xs-12 padding-top'>
                        <strong>" + translation.done + @": </strong>" + payload.Tasks_Performed + @"
                      </div>
                      <div class='col-xs-12 padding-top'>
                        <table class='table table-condensed products_list' style='width: 100%'>
                          <thead>
                            <tr>
                              " + getHeaders + @"
                            </tr>
                          </thead>
                          <tbody>
                            " + getContent + @"
                          </tbody>
                        </table>
                      </div>
                      <div class='col-xs-6'></div>
                      <div class='col-xs-6'>
                      <table style='width: 75%' class='pull-right'>
                      <tbody class='bordertop bottom_border'>
                        <tr>
                          <th colspan='2'>
                            <hr style='margin: 4px;border-top: 0'></hr>
                          </th>
                        </tr>
                        <tr>
                          <th width='65%'>Sum:</th>
                          <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat) + @"</td>
                        </tr>
                        <tr>
                          <th>MVA:</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva) + @"</td>
                        </tr>
                        <tr style='margin-top: 5%;'>
                        <th>" + translation.round + @":</th>
                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue) + @"
                        </td>
                      </tr>
                        <tr>
                          <th>" + translation.totalInclVat + @":</th>
                          <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue) + @"</td>
                        </tr>
                      </tbody>
                      </table>
                    </div>
                    </div>
                  </div>
                </body>
                </html>";
                return CommonHelper.Base64Encode(content);
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private string truckTechInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo)
        {
            try
            {
                string getHeaders = string.Empty;
                string getContent = string.Empty;
                foreach (var head in headers)
                {
                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                    {
                        getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                    else
                    {
                        getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                    }
                }
                foreach (var item in invoiceItems)
                {
                    getContent += "<tr>";
                    foreach (var head in headers)
                    {
                        string propertyName = head.Value;
                        PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                        if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            double propVal = decimal.ToDouble((decimal)propertyValue);
                            getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal)}</ td >";
                        }
                        else if (head.Value == "Vat")
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            decimal propVal = (decimal)propertyValue;
                            propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                            getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                        }
                        else
                        {
                            object propertyValue = propertyInfo.GetValue(item);
                            string propVal = (string)propertyValue;
                            getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                        }
                    }
                    getContent += "</tr>";
                    if (!string.IsNullOrEmpty(item.Comments))
                    {
                        getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                    }
                    // find mva-sats - if atleast one has 25% then 25% or 0%
                    if (invoiceItems.Any(x => x.Vat >= 25))
                    {
                        payload.TT_MvaSats = 25;
                    }
                }

                if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
                if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
                if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSetting();
                if (payload.InvoiceEquipmentModel == null) payload.InvoiceEquipmentModel = new InvoiceEquipmentModel();

                decimal sumExVat = payload.TotalValues.Sum;
                sumExVat = CommonHelper.Truncate(sumExVat, 2);
                decimal sumMva = payload.TotalValues.Mva;
                sumMva = CommonHelper.Truncate((decimal)sumMva, 2);
                var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

                decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
                decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

                string dueDate = string.Empty;
                if (payload.Due_Date != null)
                {
                    dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
                }
                string invoiceDate = string.Empty;
                if (payload.Invoice_Date != null)
                {
                    invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
                }
                string reminderDate = string.Empty;
                if (payload.ReminderDate != null)
                {
                    reminderDate = payload.ReminderDate.Value.ToString("dd.MM.yyyy");
                }

                string content = @"<html>
                      <head>
                        <meta charset='utf-8'>
                        <meta name='viewport' content='width=device-width, initial-scale=1'>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                          .table-custom-grey1 {
                            background-color: #cccccc !important;
                          }
                          .table-xs>:not(caption)>*>* {
                            padding: 0.125rem 0.125rem !important;
                          }
                          .table {
                            width: 100% !important;
                          }
                          .table-border {
                            border: 1px solid rgba(0,0,0,0.4) !important;
                          }
                          .table-sm>:not(caption)>*>* {
                            padding: 0.25rem 0.5rem !important;
                          }
                          .table-sm > thead > tr > th{
                            padding: 0.5rem !important;
                          } 
                          .table-borderless > :not(caption) > * > * {
                            border-bottom-width: 0 !important;
                            border: none !important;
                          }
                          .table-borderless > :not(:first-child) {
                            border-top-width: 0 !important;
                            border: none !important;
                          }
                          .col-xs-12  {
                            padding-right: 15px;
                            padding-left: 15px;
                          }
                          .fw-light {
                            font-weight: 300 !important;
                          }
                          .fw-lighter {
                            font-weight: lighter !important;
                          }
                          .fw-normal {
                            font-weight: 400 !important;
                          }
                          .fw-bold {
                            font-weight: 700 !important;
                          }
                          .fw-semibold {
                            font-weight: 600 !important;
                          }
                          .fw-bolder {
                            font-weight: bolder !important;
                          }
                          .hide-element { display: none !important; }
                        </style>
                      </head>
                      <body>
                        <div class='container-fluid mt-3'>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <h1 class='text-right'>
                                <span class='fw-bold'>" + translation.invoice + @"</span> 
                                <span class='fw-normal'>#" + payload.Number + @"</span>
                              </h1>
                            </div>
                          </div>
                          <div class='row mb-3'>
                            <div class='col-xs-6 pr-2'>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CustomerObjData.Name + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + payload.CustomerAddressObjData.Address1 + @"
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + payload.CustomerAddressObjData.Address2 + @"
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + payload.CustomerAddressObjData.Country + @"
                              </div>
                            </div>
                            <div class='col-xs-6 pr-2'>
                              <div class='col-xs-12 pl-3'>
                                <h4><strong>" + payload.CommonSettingObjData.PartyName + @"</strong></h4>
                              </div>
                              <div class='col-xs-12 pl-3'>
                                " + (!string.IsNullOrEmpty(payload.CommonSettingObjData.Post_Address) ? payload.CommonSettingObjData.Post_Address.Replace("\n", "<br />") : "") + @"
                              </div>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6 pr-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.invoiceInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.invoice_num + @"</td>
                                    <td class='text-right'>" + payload.Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.invoiced_date + @"</td>
                                    <td class='text-right'>" + invoiceDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.due_date + @"</td>
                                    <td class='text-right'>" + dueDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.custom_number + @"</td>
                                    <td class='text-right'>" + payload.CustomerObjData.Custom_Number + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.orderNumber + @"</td>
                                    <td class='text-right'>" + payload.Order_Number + @"</td>
                                  </tr>
                                  <tr class='" + (payload.IsReminderInvoice ? "" : "hide-element") + @"'>
                                    <td class='fw-bold'>" + translation.reminder_date + @"</td>
                                    <td class='text-right'>" + reminderDate + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.our_ref + @"</td>
                                    <td class='text-right'>" + payload.OurReferenceName + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.yourContact + @"</td>
                                    <td class='text-right'>" + payload.Your_Contact + @"<br></td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.your_ref + @"</td>
                                    <td class='text-right'>" + payload.Your_Reference + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.referencecomment + @"</td>
                                    <td class='text-right'>" + payload.ReferenceComment + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6 ps-5'>
                              <table class='table table-borderless table-sm table-border'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th colspan='2' class='text-center'>" + translation.billingInformation + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td class='fw-bold'>" + translation.amount + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.dueDate + @"</td>
                                    <td class='text-right'>" + payload.Due_Date + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='fw-bold'>" + translation.bankAccount + @"</td>
                                    <td class='text-right'>" + payload.CommonSettingObjData.Financial_Payment_Identifier + @"</td>
                                  </tr>
                                  <tr class='"+ (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "") + @"'>
                                    <td class='fw-bold'>" + translation.kid + @"</td>
                                    <td class='text-right'>" + payload.KidNumber + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                              " + (systemInfo.HideEquipmentDetailsOnInvoice != null && (bool)systemInfo.HideEquipmentDetailsOnInvoice ? "" : "<div class='row'><div class='col-xs-12 padding-top'><strong>" + translation.machineName + @": </strong>" + payload.InvoiceEquipmentModel.MachineNames + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.machineNumber + @": </strong>" + payload.InvoiceEquipmentModel.MachineNumbers + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.description + @": </strong>" + payload.Comments + @"</div><div class='col-xs-12 padding-top'><strong>" + translation.done + @": </strong>" + payload.Tasks_Performed + @"</div></div>") + @"
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-12'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    " + getHeaders + @"
                                  </tr>
                                </thead>
                                <tbody>
                                  " + getContent + @"
                                </tbody>
                              </table>
                            </div>
                          </div>
                          <div class='row'>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <thead class='table-custom-grey1'>
                                  <tr>
                                    <th class=''>" + translation.vatRate + @"</th>
                                    <th class=''>" + translation.basis + @"</th>
                                    <th class=''>" + translation.mva + @"</th>
                                  </tr>
                                </thead>
                                <tbody>
                                  <tr>
                                    <td>" + payload.TT_MvaSats + @"%</td>
                                    <td>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat) + @"</td>
                                    <td>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva) + @"</td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                            <div class='col-xs-6'>
                              <table class='table table-borderless table-sm'>
                                <tbody>
                                  <tr>
                                    <td class='text-right'>" + translation.sumExclMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.sumMva + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'>" + translation.rounding + @"</td>
                                    <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue) + " " + payload.CurrencyName + @"</td>
                                  </tr>
                                  <tr>
                                    <td class='text-right'><strong>" + translation.totalPay + @"</strong></td>
                                    <td class='text-right'><strong>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue) + " " + payload.CurrencyName + @"</strong></td>
                                  </tr>
                                </tbody>
                              </table>
                            </div>
                          </div>
                        </div>
                      </body>
                    </html>";

                return CommonHelper.Base64Encode(content);
            }
            catch (Exception e)
            {
                throw e.InnerException;
            }
        }

        private string urdalInvoiceHTML(List<InvoiceReportProductHeader> headers, List<InvoiceItem> invoiceItems,
          InvoicePayloadForHtmlCreationModel payload, dynamic translation, SystemConfiguration systemInfo)
        {
            string getHeaders = string.Empty;
            string getContent = string.Empty;
            foreach (var head in headers)
            {
                if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat" || head.Value == "Vat")
                {
                    getHeaders += $"<th class='th-fontsize text-right' width='{head.ReportWidth}'>{head.Text}</th>";
                }
                else
                {
                    getHeaders += $"<th class='th-fontsize' width='{head.ReportWidth}'>{head.Text}</th>";
                }
            }
            foreach (var item in invoiceItems)
            {
                getContent += "<tr>";
                foreach (var head in headers)
                {
                    string propertyName = head.Value;
                    PropertyInfo propertyInfo = item.GetType().GetProperty(propertyName);

                    if (head.Value == "Qty" || head.Value == "Price" || head.Value == "Base_Price" || head.Value == "Discount" || head.Value == "Sum_Ex_Vat")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        double propVal = decimal.ToDouble((decimal)propertyValue);
                        getContent += $"<td class='th-fontsize text-right' style = 'border-top:none;'>{CommonHelper.FormatNumberToNorwegianFormat(propVal)}</ td >";
                    }
                    else if (head.Value == "Vat")
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        decimal propVal = (decimal)propertyValue;
                        propVal = Math.Round(propVal, 0, MidpointRounding.AwayFromZero);
                        getContent += $"<td class= 'th-fontsize text-right' style='border-top:none;'>{(propVal != 0 ? propVal + "%" : "")}</td>";
                    }
                    else
                    {
                        object propertyValue = propertyInfo.GetValue(item);
                        string propVal = (string)propertyValue;
                        getContent += $"<td class='th-fontsize' style='border-top:none;'>{propVal}</td>";
                    }
                }
                getContent += "</tr>";
                if (!string.IsNullOrEmpty(item.Comments))
                {
                    getContent += $"<tr><td style='border-top:none;' class='{(systemInfo.DontShowProductNumberInInvoicePDFAndEHF != null && (bool)systemInfo.DontShowProductNumberInInvoicePDFAndEHF ? "hide-element" : "")}'></td></tr><tr><td colspan='{headers.Count}' style='border-top:none;font-style: italic;'>{item.Comments}</td></tr>";
                }
            }

            if (payload.CustomerObjData == null) payload.CustomerObjData = new Customer();
            if (payload.CustomerAddressObjData == null) payload.CustomerAddressObjData = new CustomerAddress();
            if (payload.CommonSettingObjData == null) payload.CommonSettingObjData = new CommonSetting();
            if (payload.ProjectObjData == null) payload.ProjectObjData = new Project();

            decimal sumExVat = payload.TotalValues.Sum;
            sumExVat = CommonHelper.Truncate(sumExVat, 2);
            decimal sumMva = payload.TotalValues.Mva;
            sumMva = CommonHelper.Truncate((decimal)sumMva, 2);
            var getTotalAmount = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);

            decimal totalSumRoundedValue = Math.Round(getTotalAmount, MidpointRounding.AwayFromZero);
            decimal roundValue = Math.Round(totalSumRoundedValue - getTotalAmount, 2, MidpointRounding.AwayFromZero);

            string dueDate = string.Empty;
            if(payload.Due_Date != null)
            {
                dueDate = payload.Due_Date.Value.ToString("dd.MM.yyyy");
            }
            string invoiceDate = string.Empty;
            if(payload.Invoice_Date != null)
            {
                invoiceDate = payload.Invoice_Date.Value.ToString("dd.MM.yyyy");
            }
            string reminderDate = string.Empty;
            if(payload.ReminderDate != null)
            {
                reminderDate = payload.ReminderDate.Value.ToString("dd.MM.yyyy");
            }

            string content = @"<html>
                        <head>
                        <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                        <link rel='stylesheet' href='https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css'>
                        <link rel='stylesheet' href='https://cdn.jsdelivr.net/npm/bootstrap-utilities@4.1.3/bootstrap-utilities.css'>
                        <style>
                        .bold {
                            font-weight: bold !important;
                        }
                        .v-top {
                            vertical-align: top !important;
                        }
                        .lineshift {
                            white-space: pre-line !important;
                        }
                        .borderbottom {
                            border-bottom: 1px solid !important;
                        }
                        .bordertop {
                            border-top:  0.5px solid black;
                        }
                        .bottom_border {
                            border-bottom: 0.5px solid black;
                        }
                        .table-borderless tbody tr td, .table-borderless tbody tr th, .table-borderless thead tr th {
                            border: none;
                        }
                        .report_result table td {
                            padding: 5px !important;
                        }
                        .div_bottom_border {
                            border-bottom: 1px solid black;
                        }
                        .total {
                            border-bottom: 1px solid !important;
                            border-top: 1px solid !important;
                        }
                        .alignright {
                            text-align: right !important;
                        }
                        .padding-top {
                            padding-top: 4px;
                        }
                        thead { display: table-header-group; }
                        tfoot { display: table-row-group; }
                        .products_list tr { page-break-inside: avoid; }
                        .total_table table tr, .total_table table tr td { page-break-inside: avoid; }
                        .products_list tr td, .products_list tr th { font-size: 14px; }
                        tbody tr td { text-align: justify;word-break: break-word;}
                        .table-condensed>tbody>tr>td { padding: 2px !important; }
                        .table-condensed>tbody>tr>th { padding: 2px !important; }
                        .hide-element { display: none !important; }
                        .text-uppercase { text-transform: uppercase; }
                        .reminder-section-bottom-space { margin-bottom: 12px }
                        .more-space {
                            margin-top: 20px;
                        }
                        .project-title-space {
                            margin-bottom: 6px;
                        }
                        .section-border {
                            border: 1px solid #7b7979;
                        }
                        table.invoice_table > thead > tr> th,
                        table.invoice_table > tbody > tr> td {
                            padding: 0.45rem 0.35rem;
                        }
                        table.invoice_table > thead > tr> th {
                            border-bottom: 1px solid #7b7979;
                        }
                        .product_section {
                            border: 1px solid #797979;
                        }
                        .bottom-right-section {
                            border-top: 1px solid #797979;
                            border-left: 1px solid #797979;
                            padding-top: 0.5rem;
                            padding-bottom: 0.5rem;
                        }
                        .mb-10 {
                            margin-bottom: 5rem;
                        }
                        .custom_margin_top {
                            margin-top: 10rem !important;
                            page-break-before: auto;
                        }
                        tr.mt-1 {
                            margin-top: 0.75rem !important;
                        }
                        </style>
                        </head>
                        <body>
                        <div class='container-fluid'>
                        <div class='row'>
                            <div class='col-xs-6'>
                            <br>
                            <div class='col-xs-12 p-0 section-border pb-2'>
                                <div class='col-xs-12 pl-3'>
                                <h4>" + payload.CustomerObjData.Name + @"</h4>
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address1 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.Address2 + @"
                                </div>
                                <div class='col-xs-12 pl-3'>
                                    " + payload.CustomerAddressObjData.PostCode + " " + payload.CustomerAddressObjData.City + " " + payload.CustomerAddressObjData.Country + @"
                                </div>
                                <div class='clearfix'></div>
                            </div>
                            </div>
                            <div class='col-xs-6'>
                            <div class='row'><br></div>
                            <div class='col-xs-5'>
                                " + translation.invoice + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.Number + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.due_date + @":
                            </div>
                            <div class='col-xs-7'>
                                " + dueDate + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.payment_Term + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.Payment_Term + @" dager
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.invoiced_date + @":
                            </div>
                            <div class='col-xs-7'>
                                " +  invoiceDate + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='" + (payload.IsReminderInvoice ? "col-xs-5" : "hide-element") + @"'>
                                " + translation.reminder_date + @":
                            </div>
                            <div class='" + (payload.IsReminderInvoice ? "col-xs-7" : "hide-element") + @"'>
                                " + reminderDate + @"
                            </div>
                            <div class='" + (payload.IsReminderInvoice ? "clearfix" : "hide-element") + @"'></div>
                            <div class='col-xs-5'>
                                " + translation.custom_number + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.CustomerObjData.Custom_Number + @"
                            </div>
                            <div class='clearfix'>
                            </div>
                            <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-5" : "hide-element") + @"'>
                                " + translation.project + @":
                            </div>
                            <div class='" + (!string.IsNullOrEmpty(translation.project) ? "col-xs-7" : "hide-element") + @"'>
                                " + payload.ProjectObjData.Number + @" " + payload.ProjectObjData.Name + @"
                            </div>
                            <div class='" + (!string.IsNullOrEmpty(translation.project) ? "clearfix" : "hide-element") + @"'></div>
                            <div class='col-xs-5'>
                                " + translation.order_number + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.Order_Number + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.our_ref + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.OurReferenceName + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.your_ref + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.Your_Reference + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.customer + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.OrderCustomerObjData.Name + @"
                            </div>
                            <div class='clearfix'></div>
                            <div class='col-xs-5'>
                                " + translation.referencecomment + @":
                            </div>
                            <div class='col-xs-7'>
                                " + payload.ReferenceComment + @"
                            </div>
                            <div class='clearfix'></div>
                            </div>
                            <div class='" + (payload.IsReminderInvoice ? "col-xs-12 padding-top reminder-section-bottom-space" : "hide-element") + @"'>
                            <h5 class='text-uppercase'><strong>BETALINGSPÅMINNELSE</strong></h5>
                            <p>
                                Vi kan ikke se å ha mottatt innbetaling for denne fakturaen. Vi ber om at utestående beløp betales inn omgående. Dersom dere har betalt i løpet av de siste dagene ber vi dere om å se bort i fra denne henvendelsen.
                            </p>
                            </div>
                            <div class='col-xs-12 padding-top project-title-space'>
                            <strong>" + translation.projectTitle + @": </strong>" + payload.ProjectNameNumber + @"
                            </div>
                            <div class='col-xs-12 padding-top'>
                            <strong>" + translation.description + @": </strong>" + payload.Comments + @"
                            </div>
                            <div class='col-xs-12 padding-top'>
                            <strong>" + translation.done + @": </strong>" + payload.Tasks_Performed + @"
                            </div>
                        </div>
                        </div>
                        <div class='container-fluid'>
                        <div class='row m-0'>
                            <div class='col-xs-12 p-0 product_section'>
                            <table class='invoice_table' style='width: 100%'>
                                <thead>
                                <tr>
                                    " + getHeaders + @"
                                </tr>
                                </thead>
                                <tbody>
                                    " + getContent + @"
                                </tbody>
                            </table>
                            <div class='row m-0 custom_margin_top'>
                                <div class='col-xs-6' id='bottom_left_sum_section'>
                                <table style='width: 100%'>
                                    <tbody class='bordertop'>
                                    <tr>
                                        <th colspan='2'>
                                        <hr style='margin: 4px;border-top: 0'></hr>
                                        </th>
                                    </tr>
                                    <tr>
                                        <th width='65%'>Sum:</th>
                                        <td width='35%' class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumExVat) + @"</td>
                                    </tr>
                                    <tr>
                                        <th>MVA:</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(sumMva) + @"</td>
                                    </tr>
                                    <tr style='margin-top: 5%;'>
                                        <th>" + translation.round + @":</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(roundValue) + @"
                                        </td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                                <div class='col-xs-6 bottom-right-section'>
                                <div class='mb-10'>
                                    <table style='width: 100%'>
                                    <tbody>
                                        <tr class='mt-1'>
                                        <th>Forfallsdato:</th>
                                        <td class='text-right'>" + dueDate + @"</td>
                                        </tr>
                                        <tr class='" + (systemInfo.DontGenerateKidInInvoice != null && (bool)systemInfo.DontGenerateKidInInvoice ? "hide-element" : "mt-1") + @"'>
                                        <th>KID:</th>
                                        <td class='text-right'>" + payload.KidNumber + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>Fakturanummer:</th>
                                        <td class='text-right'>" + payload.Number + @"</td>
                                        </tr>
                                        <tr class='mt-1'>
                                        <th>Bankkonto</th>
                                        <td class='text-right'>" + payload.CommonSettingObjData.Financial_Payment_Identifier + @"</td>
                                        </tr>
                                    </tbody>
                                    </table>
                                </div>
                                <table style='width: 100%'>
                                    <tbody>
                                    <tr>
                                        <th>" + translation.totalInclVat + @"</th>
                                        <td class='text-right'>" + CommonHelper.FormatNumberToNorwegianFormat(totalSumRoundedValue) + @"</td>
                                    </tr>
                                    </tbody>
                                </table>
                                </div>
                            </div>
                            </div>
                        </div>
                        </div>
                    </body>
                    </html>";
            return CommonHelper.Base64Encode(content);
        }
        #endregion

    }
}
