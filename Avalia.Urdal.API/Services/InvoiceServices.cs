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
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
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
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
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
            IMapper mapper,
            IConfiguration configuration,
            ISyncForIntegrations syncForIntegrations,
            IDocumentManagementServices documentManagementServices,
            IOrderOverviewServices orderOverviewServices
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
            _mapper = mapper;
            _configuration = configuration;
            _syncForIntegrations = syncForIntegrations;
            _documentManagementServices = documentManagementServices;
            _orderOverviewServices = orderOverviewServices;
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
                invoice.Order_Id = order_id;
                invoice.OrderCustomer_Id = order.CustomerId;
                invoice.Your_Reference = order.Your_Reference;
                invoice.Type = Constants.INVOICE_TYPE_INVOICE;
                invoice.Invoice_Date = DateTime.Now;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                invoice.Comments = order.Description;
                invoice.Tasks_Performed = order.Tasks_Performed;
                invoice.ReferenceComment = order.InvoiceReference;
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
                        if(customerObj != null)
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

                if(isInvoiceToCustomerIsDifferent)//if the invoice to customer is different take the address from him
                {
                    customerAddress = null;
                }

                if(customerAddress == null)
                {
                    customerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == invoice.Customer_Id && x.Type == Constants.CUSTOMER_INVOICE_ADDRESS);
                }
                
                if(customerAddress == null)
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
                            if(relatedOrdreOverviewObj != null)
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

                    var orderOverviewsResult = allOrderOverviews.Where(x => x.Order_Id == order_id
                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                    // && (x.Is_Excluded == null || (x.Is_Excluded != null && !(bool)x.Is_Excluded))
                                                    && (x.Is_Excluded != true)
                                                    && (x.Is_Excluded_From_Invoice != true)
                                                    );
                    var orderOverviews = orderOverviewsResult.ToList().OrderBy(x => x.Order_Index).ToList();

                    if (specificOrderLines != null && specificOrderLines.Count > 0)
                    {
                        orderOverviews = orderOverviews.Where(x => specificOrderLines.Contains(x.Id)).ToList();
                    }

                    Dictionary<int, int> parentRows = new Dictionary<int, int>();

                    foreach (var item in orderOverviews)
                    {
                        var invoiceItem = _mapper.Map<InvoiceItem>(item);
                        invoiceItem.Qty = item.To_Invoice ?? 0;
                        invoiceItem.Is_Hour_Or_UsedProduct = true;
                        invoiceItem.Invoice_Id = invoice.Id;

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

                        //calculate the sale price if the earning was set
                        if(item.Earning_Percentage != null && item.Earning_Percentage != 0)
                        {

                            var salePrice = item.Base_Price ?? 0;
                            var salePriceInvEarning = salePrice + (Math.Round(salePrice * (decimal)item.Earning_Percentage / 100, 2, MidpointRounding.AwayFromZero));
                            invoiceItem.Base_Price = salePriceInvEarning;
                        }

                        //check the calculation once
                        makeSureInvoicelineCalculationIsCorrect(invoiceItem);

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

        public void makeSureInvoicelineCalculationIsCorrect(InvoiceItem invoiceItem)
        {
            var qty = invoiceItem.Qty ?? 0;
            var salePrice = invoiceItem.Base_Price ?? 0;
            var discount = invoiceItem.Discount ?? 0;

            var sumExVat = qty * salePrice * (1 - discount / 100);
            sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
            var difference = Math.Abs(sumExVat - (invoiceItem.Sum_Ex_Vat ?? 0) );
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
            if(defaultUnitObj != null)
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
                    if(string.IsNullOrEmpty(parentId))
                    {
                        parentId = orderObj.AzureSharePath;
                    }
                    if(!string.IsNullOrEmpty(parentId))
                    {
                        string invoiceFolderPath = await _documentManagementServices.FindOrCreateFolder(orderObj.SharePoint_Id, orderObj.AzureSharePath, Constants.ORDER_INVOICE_FOLDER);
                        if(invoiceFolderPath != null)
                        {
                            string respectiveInvoicePath = await _documentManagementServices.FindOrCreateFolder(invoiceFolderPath, invoiceFolderPath, invoice.Number.Value.ToString());
                            if(!string.IsNullOrEmpty(respectiveInvoicePath))
                            {
                                string newPdfPath = Path.Combine(tempDir, $"{Path.GetFileNameWithoutExtension(pdfPath)}-{DateTime.Now.ToString("dd.MM.yyyy HH.mm.ss")}.pdf");

                                if(File.Exists(newPdfPath))
                                {
                                    File.Delete(newPdfPath);
                                }

                                File.Copy(pdfPath, newPdfPath, true);

                                if(File.Exists(newPdfPath))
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

    }
}
