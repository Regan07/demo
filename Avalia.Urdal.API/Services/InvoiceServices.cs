using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DigitoolCommonModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using CsvHelper;
using CsvHelper.Configuration;
using GoApi.Invoices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Dynamic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Text.RegularExpressions;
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
        private readonly IDBRepository<InvoiceSetting> _invoiceSettingRepository;
        private readonly IDBRepository<Customer> _companyRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OrderType> _orderTypeListRepository;
        private readonly IDBRepository<ProductTax> _productTaxRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactsRepository;
        private readonly IDBRepository<ProductUnit> _unitsRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoryRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<InvoiceActivity> _invoiceActivitiesRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemsRepository;
        private readonly IDBRepository<DAL.Models.DeliveryTerm> _deliveryTermRepository;
        private readonly IDBRepository<PaymentMethodBankDetail> _paymentMethodBankRepository;
        private readonly IDBRepository<PackingList> _packingListsRepository;
        private readonly IDBRepository<PaymentMethod> _paymentMethodRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkflowRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<RentalInvoiceIssue> _rentalInvoiceIssueRepository;
        private readonly IDBRepository<OrderRentalApproval> _rentalApprovalRepository;
        private readonly IDBRepository<OrderRentalEquipment> _orderRentalEquipmentRepository;
        private readonly IDBRepository<OrderRentalEquipmentProduct> _orderRentalEquipmentProductRepository;
        private readonly IDBRepository<SalesAccount> _salesAccountRepository;

        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IInvoicePdfServices _invoicePdfServices;
        private readonly IEHFServices _ehfServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IOrderProductServices _orderProductServices;
        private readonly ICertificateServices _certificateServices;
        private readonly IDBRepository<ProductInvoiceAttachment> _productInvoiceAttachmentsRepository;
        private readonly IDBRepository<InvoiceAttachmentFile> _invoiceAttachmentsRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IDigitoolCommonDBRepository<PeppolOffline> _peppolOfflineRepository;

        public InvoiceServices(
            IAuthServices authServices,
            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<InvoiceHistory> invoiceHistoryRepository,
            IDBRepository<InvoiceItemHistory> invoiceItemHistoryRepository,
            IDBRepository<InvoiceSetting> invoiceSettingRepository,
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
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<OrderType> orderTypeListRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,
            IDBRepository<OrderHistory> orderHistoryRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<DrainFill> drainFillRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<InvoiceActivity> invoiceActivitiesRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<PackingListItem> packingListItemsRepository,
            IDBRepository<PackingList> packingListsRepository,
            IDBRepository<OrderRentalEquipment> orderRentalEquipmentRepository,
            IDBRepository<OrderRentalEquipmentProduct> orderRentalEquipmentProductRepository,
            IDBRepository<SalesAccount> salesAccountRepository,

            IDBRepository<Customer> customerRepository,
            IMapper mapper,
            IConfiguration configuration,
            ISyncForIntegrations syncForIntegrations,
            IDocumentManagementServices documentManagementServices,
            IOrderOverviewServices orderOverviewServices,
            IInvoicePdfServices invoicePdfServices,
            IEHFServices ehfServices,
            IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentsRepository,
            IDBRepository<InvoiceAttachmentFile> invoiceAttachmentsRepository,
            IDBRepository<DAL.Models.DeliveryTerm> deliveryTermRepository,
            IDBRepository<PaymentMethodBankDetail> paymentMethodBankRepository,
            IDBRepository<PaymentMethod> paymentMethodRepository,
            IDBRepository<ProductWorkFlow> productWorkflowRepository,
            IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
            IDBRepository<RentalInvoiceIssue> rentalInvoiceIssueRepository,
            IDBRepository<OrderRentalApproval> rentalApprovalRepository,
            IOrderProductServices orderProductServices,
            ICertificateServices certificateServices,
            IDigitoolCommonDBRepository<PeppolOffline> peppolOfflineRepository
           )
        {
            _authServices = authServices;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _invoiceHistoryRepository = invoiceHistoryRepository;
            _invoiceItemHistoryRepository = invoiceItemHistoryRepository;
            _invoiceSettingRepository = invoiceSettingRepository;
            _companyRepository = companyRepository;
            _productRepository = productRepository;
            _hoursRepository = hoursRepository;
            _orderProductRepository = orderProductRepository;
            _orderRepository = orderRepository;
            _productTaxRepository = productTaxRepository;
            _customerAddressRepository = customerAddressRepository;
            _usersRepository = usersRepository;
            _contactsRepository = contactsRepository;
            _unitsRepository = unitsRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _projectsRepository = projectsRepository;
            _orderHistoryRepository = orderHistoryRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _invoiceActivitiesRepository = invoiceActivitiesRepository;
            _orderTypeListRepository = orderTypeListRepository;
            _equipmentRepository = equipmentRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _orderRentalEquipmentRepository = orderRentalEquipmentRepository;
            _orderRentalEquipmentProductRepository = orderRentalEquipmentProductRepository;
            _salesAccountRepository = salesAccountRepository;

            _mapper = mapper;
            _configuration = configuration;
            _syncForIntegrations = syncForIntegrations;
            _documentManagementServices = documentManagementServices;
            _orderOverviewServices = orderOverviewServices;
            _systemConfigurationRepository = systemConfigurationRepository;
            _invoicePdfServices = invoicePdfServices;
            _translationRepository = translationRepository;
            _drainFillRepository = drainFillRepository;
            _currencyRepository = currencyRepository;
            _currencyListRepository = currencyListRepository;
            _productInvoiceAttachmentsRepository = productInvoiceAttachmentsRepository;
            _invoiceAttachmentsRepository = invoiceAttachmentsRepository;
            _packingListItemsRepository = packingListItemsRepository;
            _orderProductServices = orderProductServices;
            _deliveryTermRepository = deliveryTermRepository;
            _paymentMethodBankRepository = paymentMethodBankRepository;
            _packingListsRepository = packingListsRepository;
            _ehfServices = ehfServices;
            _paymentMethodRepository = paymentMethodRepository;
            _productWorkflowRepository = productWorkflowRepository;
            _customerRepository = customerRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _certificateServices = certificateServices;
            _rentalInvoiceIssueRepository = rentalInvoiceIssueRepository;
            _rentalApprovalRepository = rentalApprovalRepository;
            _peppolOfflineRepository = peppolOfflineRepository;
        }

        public async Task<Invoice> CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products, List<int> specificOrderLines, bool isVipps, DateTime? invoiceDate = null, CreateInsuranceInvoiceRequest insuranceRequest = null)
        {
            include_hours_and_products = true;//#8455 always consider the hours and products

            //check if any invoice exists without in sync with integrations
            var invoicesWithoutSyncAvailable = await _syncForIntegrations.NotSyncedInvoiceExists();
            if (invoicesWithoutSyncAvailable != null)
            {
                throw new Exception("Action not allowed! Invoices found that are not in sync with integrated ERP.");
            }

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

            var canCreateInvoice = await CanCreateInvoice(order_id, specificOrderLines);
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

                if (order.Status != null && order.Status > 0)
                {
                    var statusObj = await _orderStatusListRepository.GetSingle(x => x.Status == order.Status);
                    if (statusObj != null && statusObj.RestrictInvoiceCreation == true)
                    {
                        throw new Exception("Order's status didn't allow to create invoice!");
                    }
                }

                invoice = await constructNewInvoiceObj(order, isVipps, invoiceDate);

                // If this is an insurance company invoice, override the customer with the insurance company
                if (insuranceRequest != null && insuranceRequest.InsuranceCompanyId > 0)
                {
                    var insuranceCompany = await _companyRepository.GetById(insuranceRequest.InsuranceCompanyId);
                    if (insuranceCompany != null)
                    {
                        invoice.Customer_Id = insuranceCompany.Id;
                        invoice.CustomerData = JsonConvert.SerializeObject(insuranceCompany);
                        invoice.CustomerName = insuranceCompany.Name;
                        invoice.CustomerSupplyDiscountRate = insuranceCompany.Supply_Discount_Rate;

                        var insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id && x.Type == Constants.CUSTOMER_INVOICE_ADDRESS);
                        if (insuranceCustomerAddress == null)
                            insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id && x.IsDefault != null && (bool)x.IsDefault);
                        if (insuranceCustomerAddress == null)
                            insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id);
                        invoice.CustomerAddressData = JsonConvert.SerializeObject(insuranceCustomerAddress ?? new CustomerAddress());
                    }
                }

                invoice = await _invoiceRepository.Add(invoice);

                decimal totalSum = 0;
                decimal totalIncludingVat = 0;
                decimal mva = 0;
                decimal totalDB = 0;

                List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
                var allUnits = await _unitsRepository.GetAll();
                var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithType>();

                List<int> invoicedProductIdsForAutoAddingProductAttachments = new List<int>();

                var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
                //add akonto rows

                //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
                //have been used already
                // var normalInvoices = await GetExistingStandardInvoices(order_id);
                // normalInvoices = normalInvoices.Where(x => x.Id != invoice.Id);

                //_invoiceRepository.GetMultiple(x => x.Id != invoice.Id && x.Order_Id == order_id
                //&& x.Type == Constants.INVOICE_TYPE_INVOICE
                //&& (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
                //&& (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));

                // if (normalInvoices == null || normalInvoices.Count() == 0)
                {
                    var akontoInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
                                                                                   && (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                                                                                   && x.Has_CreditNote != true
                                                                                   && x.Is_Akonto == true);
                    var akontoInvoiceIds = akontoInvoices.Select(x => x.Id).ToList();

                    var allInvoiceItems = await _invoiceItemRepository.GetMultiple(x => akontoInvoiceIds.Contains(x.Invoice_Id)
                                                                                        && x.IsAddedToStandardInvoice != true
                                                                                        && x.Is_Akonto == true);
                    if (allInvoiceItems.Any())
                    {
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
                                invoiceItem.IsInformation = item.IsInformation;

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

                                if (item.Is_Akonto == true)
                                {
                                    invoiceItem.DB = 0;//If it is akonto then set to 0.  //keeping it positive on request by Vitali #8298
                                }
                                else
                                {
                                    invoiceItem.DB = item.DB;//keeping it positive on request by Vitali #8298
                                }
                                invoiceItem.DG = 0;//keeping it 0 on request by Vitali #8298

                                invoiceItem.IsAddedToStandardInvoice = true;
                                invoiceItem.AkontoInvoiceItemId = item.Id;

                                invoiceItem = await _invoiceItemRepository.Add(invoiceItem);
                                invoiceItems.Add(invoiceItem);
                                var sumExtVatVal = invoiceItem.Sum_Ex_Vat ?? 0;
                                var vatVal = invoiceItem.Vat ?? 0;
                                var sumExVAT = invoiceItem.Sum_Ex_Vat != null ? sumExtVatVal : 0;
                                totalSum = totalSum + sumExVAT;
                                var currrentMva = Math.Round((sumExVAT * vatVal / 100), 2, MidpointRounding.AwayFromZero);
                                mva = mva + currrentMva;
                                totalIncludingVat = totalIncludingVat + (sumExVAT + currrentMva);


                                // save akonto row as added into standard invoice
                                item.IsAddedToStandardInvoice = true;
                                await _invoiceItemRepository.Update(item);
                            }
                        }
                    }
                }

                //add from orderOverview
                if (include_hours_and_products)
                {
                    decimal exchangeRate = 1;
                    var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == order.InvoiceCurrencyId);
                    var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                    var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                    if (currencyExchangeRateObj != null)
                    {
                        exchangeRate = currencyExchangeRateObj.ExchangeRate;
                    }

                    var orderHours = await _hoursRepository.GetMultiple(x => x.Order_Id == order_id);
                    var orderProducts = await _orderProductRepository.GetMultiple(x => x.OrderId == order_id);

                    var orderOverviews = await getOrderLinesToInvoice(order_id, allOrderOverviews, specificOrderLines);

                    var orderLineIds = orderOverviews.Select(x => x.Id).ToList();
                    if (orderLineIds == null) orderLineIds = new List<int>();
                    var packedItems = await _packingListItemsRepository.GetMultiple(x => orderLineIds.Contains(x.OrderOverviewId));

                    Dictionary<int, int> parentRows = new Dictionary<int, int>();

                    foreach (var orderItem in orderOverviews)
                    {
                        var item = CommonHelper.Clone(orderItem);
                        // check if it has any partially picked qty!
                        // If YES, then make a split!
                        var packedObjs = packedItems.Where(x => x.OrderOverviewId == item.Id);
                        if (packedObjs.Any())
                        {
                            decimal totalPacked = packedObjs.Sum(x => x.PackedQty) ?? 0;
                            decimal restQty = ((item.Qty ?? 0) - totalPacked);

                            if (restQty > 0)
                            {
                                await splitNewRowFromUnPacked(order, item, restQty, exchangeRate);

                                // update the packitem with no rest as it has split!
                                foreach (var packedItem in packedObjs)
                                {
                                    packedItem.Qty = packedItem.PackedQty;
                                    await _packingListItemsRepository.Update(packedItem);
                                }

                                item.Qty = totalPacked;
                                item.To_Invoice = totalPacked;
                                item.IsPackedAndStockAdjusted = true; // Setting it to true! because whatever packed will be fully packed now!
                                item = _orderOverviewServices.DoAllSummingForOrderOverview(item, 0, exchangeRate);
                            }
                        }

                        // check if the OrderQty <> InvoiceQty
                        // If yes, then make a split!
                        if (item.Product_Id != null && item.Product_Id != 0 && (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL))
                        {
                            var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                            if (productObj != null && productObj.StockItem == true)
                            {
                                if (item.Qty != item.To_Invoice)
                                {
                                    decimal restQty = (item.Qty - item.To_Invoice) ?? 0;
                                    if (restQty > 0)
                                    {
                                        await splitNewRowFromUnPacked(order, item, restQty, exchangeRate);
                                        item.Qty = item.To_Invoice;
                                        item = _orderOverviewServices.DoAllSummingForOrderOverview(item, 0, exchangeRate);
                                    }
                                }
                            }
                        }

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
                            else
                            {
                                //this is needed for partial credit
                                invoiceItem.Hour_Ref_Id = item.Entry_Id;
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
                            //add product id for automaticcally adding product attachments 
                            if (item.Product_Id != null && item.Product_Id != 0)
                            {
                                var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                                if (productObj != null)
                                {
                                    invoicedProductIdsForAutoAddingProductAttachments.Add(productObj.Id);
                                }
                            }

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

                        //update content rows if current row is a package
                        List<OrderOverview> getChildRecords = new List<OrderOverview>();
                        _orderOverviewServices.GetAllChildrenForParent(allOrderOverviews.ToList(), item, getChildRecords);
                        foreach (var packageContent in getChildRecords)
                        {
                            packageContent.Invoice_Id = invoice.Id;
                            // packageContent.Invoice_Item_Id = invoiceItem.Id;
                            await _orderOverviewRepository.Update(packageContent);
                        }

                        //update content rows if current row is a package under fixedprice
                        var fixedPackageContents = allOrderOverviews.Where(x => x.Parent_Row == item.Id).ToList();
                        if (fixedPackageContents != null && fixedPackageContents.Count > 0)
                        {
                            foreach (var packageContent in fixedPackageContents)
                            {
                                packageContent.Invoice_Id = invoice.Id;
                                //packageContent.Invoice_Item_Id = invoiceItem.Id;
                                await _orderOverviewRepository.Update(packageContent);
                            }
                        }

                        invoiceItems.Add(invoiceItem);

                        decimal sumExtVatValue = invoiceItem.Sum_Ex_Vat ?? 0;
                        decimal vatVal = invoiceItem.Vat ?? 0;
                        totalSum = totalSum + sumExtVatValue;
                        decimal currentMva = Math.Round((sumExtVatValue * vatVal / 100), 2, MidpointRounding.AwayFromZero);
                        mva = mva + currentMva;
                        totalIncludingVat = totalIncludingVat + (sumExtVatValue + currentMva);
                        decimal dgSum = invoiceItem.DB ?? 0;
                        totalDB = totalDB + dgSum;
                    }
                }
                invoice.Type = totalSum >= 0 ? (isVipps ? Constants.INVOICE_TYPE_VIPPS_INVOICE : Constants.INVOICE_TYPE_INVOICE) : (isVipps ? Constants.INVOICE_TYPE_VIPPS_CREDITNOTE : Constants.INVOICE_TYPE_CREDITNOTE);//define whether it is an invoice or creditnote

                invoice.Total_Sum = totalSum;
                decimal grandTotal = Math.Round(totalIncludingVat, 2, MidpointRounding.AwayFromZero);
                invoice.Grand_Total = grandTotal;
                invoice.Rounding_Value = Math.Round((grandTotal - CommonHelper.Truncate(grandTotal, 0)), 2, MidpointRounding.AwayFromZero);

                invoice.DG_Sum = Math.Round(totalDB, 2, MidpointRounding.AwayFromZero);
                
                // Calculate DG_Percentage - handle division by zero
                if (invoice.Total_Sum != null && invoice.Total_Sum != 0)
                {
                    var dgPercentage = (invoice.DG_Sum ?? 0) * 100 / invoice.Total_Sum.Value;
                    invoice.DG_Percentage = Math.Round(dgPercentage, 2, MidpointRounding.AwayFromZero);
                }
                else
                {
                    invoice.DG_Percentage = 0;
                }

                if (grandTotal == 0)
                {
                    if(enabledIntegrations != null && (enabledIntegrations.Contains(Integrations.TRIPLETEX) || enabledIntegrations.Contains(Integrations.POWEROFFICE)))
                    {
                        //if tripletex or power office integration are enabled, don't do the 0 amount validation, since they allow it
                    }
                    else
                    {
                        //#23070
                        throw new Exception("The invoice amount cannot be 0.00");
                    }
                }

                invoice = await _invoiceRepository.Update(invoice);

                //add auto product attachments
                await autoAddProductAttachmentsAsInvoiceAttachments(invoice.Id, invoicedProductIdsForAutoAddingProductAttachments);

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

        public async Task<ActionResult<StralforsValidationErrorList>> ValidateStralfors(int invoice_id, StralforsValidationRequest request)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            StralforsValidationErrorList result = new StralforsValidationErrorList();

            Invoice invoice = await _invoiceRepository.GetById(invoice_id);

            DateTime? dueDate = invoice.Due_Date;
            if (request.DueDate != null)
            {
                dueDate = request.DueDate;
            }

            if (invoice != null)
            {
                invoice = await updateInvoiceCustomerData(invoice);

                Customer customerData = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
                CustomerAddress customerAddressData = JsonConvert.DeserializeObject<CustomerAddress>(invoice.CustomerAddressData);

                List<string> customerDetailfields = new List<string>();
                string t_custEmail = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);
                string t_custAddress = TranslationHelper.GetTextByTranslationKey("message.employee.address", lang, translations);
                string t_custZip = TranslationHelper.GetTextByTranslationKey("message.customer.zip", lang, translations);
                string t_custCity = TranslationHelper.GetTextByTranslationKey("message.customer.city", lang, translations);
                string t_custPhone = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);

                string t_errCustomerDetails = TranslationHelper.GetTextByTranslationKey("message.stralfors.errCustomerDetails", lang, translations);
                string t_errInvalidPhone = TranslationHelper.GetTextByTranslationKey("message.stralfors.errCustomerPhoneInvalid", lang, translations);
                string t_errValidEmail = TranslationHelper.GetTextByTranslationKey("message.stralfors.errValidEmail", lang, translations);
                string t_errInvalidEmailFormat = TranslationHelper.GetTextByTranslationKey("message.stralfors.errInvalidEmailFormat", lang, translations);
                string t_errOrgNotExist = TranslationHelper.GetTextByTranslationKey("message.stralfors.ehfNotAvailable", lang, translations);
                string t_errInvalidDueDate = TranslationHelper.GetTextByTranslationKey("message.stralfors.errInvalidDueDate", lang, translations);

                bool fieldDisabled = false;

                // customerDetailfields.Add("EHF/eFaktura tjeneste er nede akkurat nå. Prøv igjen senere.");
                // fieldDisabled = true;

                if (customerData != null)
                {
                    bool eInvoice = customerData.IsPrivateCustomer ?? false;
                    string phoneNumber = !string.IsNullOrEmpty(customerData.Phone) ? $"{(string.IsNullOrEmpty(customerData.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerData.Phone_Dialcode.Trim().Replace(" ", ""))}{customerData.Phone.Trim().Replace(" ", "")}" : null;

                    if (eInvoice)
                    {
                        // eFaktura - check valid address
                        if (string.IsNullOrEmpty(customerAddressData.Address1))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custAddress, customerData));
                            fieldDisabled = true;
                        }

                        // eFaktura - check valid city
                        if (string.IsNullOrEmpty(customerAddressData.City))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custCity, customerData));
                            fieldDisabled = true;
                        }

                        // eFaktura - check valid postcode
                        if (string.IsNullOrEmpty(customerAddressData.PostCode) || !IsValidPostal(customerAddressData.PostCode))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custZip, customerData));
                            fieldDisabled = true;
                        }

                        // eFaktura - check valid phone number
                        if (!string.IsNullOrEmpty(phoneNumber) && !IsValidPhoneNumber(phoneNumber))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidPhone, t_custPhone, customerData));
                            fieldDisabled = true;
                        }

                        // eFaktura - check valid email
                        string customerEmail = customerData.Invoice_Email;
                        if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
                        {
                            customerEmail = customerData.Email;
                        }
                        if (string.IsNullOrEmpty(customerEmail))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errValidEmail, string.Empty, customerData));
                        }
                        else
                        {
                            var validEmail = CommonHelper.IsValidEmail(customerEmail);
                            if (!validEmail)
                            {
                                customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidEmailFormat, string.Empty, customerData));
                                fieldDisabled = true; 
                            }
                        }
                    }
                    else
                    {
                        // Edi - check valid organisation
                        var org = await CheckOrganizationExists(customerData.OrganizationNumber);
                        if (org == null || (org != null && org.Value == null))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errOrgNotExist, string.Empty, customerData));
                            fieldDisabled = true;
                        }

                        // Edi - check valid address
                        if (string.IsNullOrEmpty(customerData.Address))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custAddress, customerData));
                            fieldDisabled = true;
                        }

                        // Edi - check valid city
                        if (string.IsNullOrEmpty(customerData.City))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custCity, customerData));
                            fieldDisabled = true;
                        }

                        // Edi - check valid postcode
                        if (string.IsNullOrEmpty(customerData.PostCode) || !IsValidPostal(customerData.PostCode))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errCustomerDetails, t_custZip, customerData));
                            fieldDisabled = true;
                        }

                        // Edi - check valid phone number
                        if (!string.IsNullOrEmpty(phoneNumber) && !IsValidPhoneNumber(phoneNumber))
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidPhone, t_custPhone, customerData));
                            fieldDisabled = true;
                        }

                        // eFaktura - check valid email
                        string customerEmail = customerData.Invoice_Email;
                        if (string.IsNullOrEmpty(customerEmail) || string.IsNullOrWhiteSpace(customerEmail))
                        {
                            customerEmail = customerData.Email;
                        }
                        if (!string.IsNullOrEmpty(customerEmail))
                        {
                            var validEmail = CommonHelper.IsValidEmail(customerEmail);
                            if (!validEmail)
                            {
                                customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidEmailFormat, string.Empty, customerData));
                                fieldDisabled = true;
                            }
                        }
                    }

                    // invoice due date
                    if ((bool)request.IsEInvoice)
                    {
                        if (dueDate.HasValue && dueDate.Value.Date < DateTime.Now.Date)
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidDueDate, string.Empty, customerData));
                            fieldDisabled = true;
                        }
                    } else
                    {
                        if (request.Type == Constants.INVOICE_TYPE_INVOICE && dueDate.HasValue && dueDate.Value.Date < DateTime.Now.Date)
                        {
                            customerDetailfields.Add(formatValidationErrorMessage(t_errInvalidDueDate, string.Empty, customerData));
                            fieldDisabled = true;
                        }
                    }

                    if (customerDetailfields.Count() > 0)
                    {
                        result.Messages = customerDetailfields;
                        result.Disabled = fieldDisabled;
                    }
                }
            }

            return result;
        }

        private string formatValidationErrorMessage(string message, string field, Customer customerData)
        {
            message = message.Replace("{customer_name}", customerData.Name);
            message = message.Replace("{fields}", string.Join(", ", field));
            return message;
        }

        private async Task<ActionResult<PeppolLookupMatch>> CheckOrganizationExists(string orgNumber)
        {
            // First check offline repository
            var offlineRecord = await _peppolOfflineRepository.GetSingle(x => x.OrganizationNumber == orgNumber);
            if (offlineRecord != null)
            {
                // Construct response from offline data matching PeppolLookupMatch format
                var offlineMatch = new PeppolLookupMatch
                {
                    participantID = new PeppolLookupParticipantID
                    {
                        scheme = "iso6523-actorid-upis",
                        value = $"0192:{orgNumber}",
                        isoffline = true
                    },
                    docTypes = new List<PeppolLookupDocType>
                    {
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2::CreditNote##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        },
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        }
                    },
                    entities = new List<PeppolLookupEntity>
                    {
                        new PeppolLookupEntity
                        {
                            name = new List<PeppolLookupName>
                            {
                                new PeppolLookupName
                                {
                                    name = offlineRecord.OrganizationName
                                }
                            },
                            countryCode = "NO",
                            regDate = "2021-01-01" // Static valid date since we don't store this
                        }
                    }
                };

                return offlineMatch;
            }
            return null;

            //try
            //{
            //    // If not found offline, proceed with live API check
            //    var httpClient = new HttpClient();
            //    var requestUri = new Uri($"https://directory.peppol.eu/search/1.0/json?q={orgNumber}");

            //    var response = await httpClient.GetAsync(requestUri);

            //    if (response.IsSuccessStatusCode)
            //    {
            //        var result = await response.Content.ReadAsStringAsync();
            //        if (!string.IsNullOrEmpty(result))
            //        {
            //            var responseObj = JsonConvert.DeserializeObject<PeppolLookupModel>(result);
            //            if (responseObj != null && responseObj.matches != null && responseObj.matches.Any())
            //            {
            //                foreach (var matchobj in responseObj.matches)
            //                {
            //                    if (matchobj.docTypes != null && matchobj.docTypes.Any())
            //                    {
            //                        if (matchobj.docTypes.Any(x => !string.IsNullOrEmpty(x.value) && x.value.ToLower().Contains("poacc:billing")))//if only this term is available in the doctype value, we can consider this.
            //                        {
            //                            var match = responseObj.matches.FirstOrDefault(x => !string.IsNullOrEmpty(x.participantID?.value) &&
            //                                        x.participantID.value.Contains(':') &&
            //                                        x.participantID.value.Split(':').Length == 2 &&
            //                                        x.participantID.value.Split(':')[1] == orgNumber);

            //                            return match;
            //                        }
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            //catch (Exception ex)
            //{

            //}
        }

        private async Task splitNewRowFromUnPacked(Order order, OrderOverview orderLine, decimal restQty, decimal exchangeRate)
        {

            List<OrderProduct> orderProducts = new List<OrderProduct>();

            var newOrderOverview = CommonHelper.Clone(orderLine);
            OrderProduct orderProduct = new OrderProduct();
            orderProduct.OrderId = order.Id;
            orderProduct.ProductId = newOrderOverview.Product_Id;
            orderProduct.Qty = restQty;
            orderProduct.ProductNumber = newOrderOverview.Number;
            orderProduct.Product_Text = newOrderOverview.Description;
            orderProduct.Cost = newOrderOverview.Net_Price;
            orderProduct.Price = newOrderOverview.Base_Price;
            orderProduct.Discount = newOrderOverview.Discount;
            orderProduct.Invoice_Id = null;
            orderProduct.Invoice_Item_Id = null;
            orderProduct.AddToFixedPriceRow = false;
            orderProduct.HasOnlyContent = false;
            orderProduct.IsPackage = false;
            orderProduct.Unit_Id = newOrderOverview.Unit_Id;
            orderProduct.Vat = newOrderOverview.Vat;
            orderProduct.VatCode = newOrderOverview.VatCode;
            orderProduct.Comments = string.Empty;
            orderProduct.RelatedInvoice_OrderOverviewId = null;

            orderProducts.Add(orderProduct);

            await _orderProductServices.BulkAddProductsToOrderOverview(order.Id, orderProducts, false, false, false);
        }

        private async Task autoAddProductAttachmentsAsInvoiceAttachments(int invoiceId, List<int> productIds)
        {
            if (productIds != null && productIds.Count() > 0)
            {
                var productAttachments = await _productInvoiceAttachmentsRepository.GetMultiple(x => productIds.Contains(x.ProductId));
                if (productAttachments != null && productAttachments.Count() > 0)
                {
                    foreach (var item in productAttachments)
                    {
                        InvoiceAttachmentFile invoiceAttachment = new InvoiceAttachmentFile();
                        invoiceAttachment.Invoice_Id = invoiceId;
                        invoiceAttachment.FileName = item.FileName;
                        invoiceAttachment.FilePath = item.FileStorageReference;
                        invoiceAttachment = await _invoiceAttachmentsRepository.Add(invoiceAttachment);
                    }
                }
            }
        }

        private async Task<List<OrderOverview>> getOrderLinesToInvoice(int order_id, IEnumerable<OrderOverview> allOrderOverviews, List<int> specificOrderLines)
        {
            var orderOverviewsResult = allOrderOverviews.Where(x => x.Order_Id == order_id
                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                    && x.Is_Excluded != true
                                                    && x.Is_Excluded_From_Invoice != true
                                                    && (x.PackageId == null || x.PackageId == 0)
                                                    && (x.MainPackageId == null || x.MainPackageId == 0)
                                                    && (x.Parent_Row == null || x.Parent_Row == 0) // exclude the children!
                                                    );//any change here need to be done in orderservice.cs order report as well, where 'unInvoicedExcludingVat' is calcualted

            var orderOverviews = orderOverviewsResult.ToList().OrderBy(x => x.Order_Index).ToList();

            if (specificOrderLines != null && specificOrderLines.Count > 0)
            {
                orderOverviews = orderOverviews.Where(x => specificOrderLines.Contains(x.Id)).ToList();
            }

            // Validate warehouse/location for stock items
            if (orderOverviews.Any())
            {
                var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && systemConfig.WarehouseEnabled == true)
                {
                    // Get all product IDs from order overviews with Entry_Type = 1 (PRODUCT)
                    var allProductIds = orderOverviews
                        .Where(x => x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                        .Select(x => x.Product_Id)
                        .ToList();

                    if (allProductIds.Any())
                    {
                        // Get products where StockItem = true and Type = 'product'
                        var stockProducts = await _productRepository.GetMultiple(x =>
                            x.StockItem != null &&
                            x.StockItem == true &&
                            x.Type == Constants.PRODUCT_TYPE_PRODUCT &&
                            allProductIds.Contains(x.Id)) ?? new List<Product>();

                        var stockProductIds = stockProducts.Select(p => p.Id).ToList();

                        // Check if any lines are missing warehouse or location
                        // Only for: Entry_Type = 1 (product), IsPackage is null or false, and Product is a stock item with Type = 'product'
                        var linesMissingWarehouseLocation = orderOverviews.Where(line =>
                            line.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT &&
                            (line.IsPackage == null || line.IsPackage == false) &&
                            stockProductIds.Contains(line.Product_Id ?? 0) &&
                            (line.WarehouseId == null || line.WarehouseId == 0 || line.LocationId == null || line.LocationId == 0)
                        ).ToList();

                        if (linesMissingWarehouseLocation.Any())
                        {
                            var missingLines = string.Join(", ", linesMissingWarehouseLocation.Select(x => $"'{x.Number}'"));
                            throw new Exception($"Cannot create invoice. The following order lines are missing warehouse/location selection: {missingLines}");
                        }
                    }
                }
            }
            return orderOverviews;
        }

        private async Task<Invoice> constructNewInvoiceObj(Order order, bool isVipps, DateTime? invoiceDate = null)
        {
            Invoice invoice = new Invoice();
            invoice.Order_Id = order.Id;
            invoice.OrderCustomer_Id = order.CustomerId;
            invoice.Your_Reference = order.Your_Reference;
            invoice.Type = isVipps ? Constants.INVOICE_TYPE_VIPPS_INVOICE : Constants.INVOICE_TYPE_INVOICE;
            if (invoiceDate != null)
            {
                invoice.Invoice_Date = invoiceDate;
            }
            else
            {
                invoice.Invoice_Date = DateTime.Now;
            }

            if (order.EndDate != null)
            {
                invoice.Completed_Date = order.EndDate; // SET order end date to invoice completed date if exists! #23849
            }
            else
            {
                invoice.Completed_Date = DateTime.Now;
            }

            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
            invoice.Comments = order.Description;
            invoice.Tasks_Performed = order.Tasks_Performed;
            invoice.ReferenceComment = order.InvoiceReference;

            //#22255 - set order nr on the invoice reference
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.SetOrderNrOnInvoiceReference != null && (bool)systemConfig.SetOrderNrOnInvoiceReference)
            {
                invoice.ReferenceComment = $"{order.Number} {order.InvoiceReference ?? string.Empty}";
            }

            invoice.InvoiceCurrencyId = order.InvoiceCurrencyId;

            //set if invoice total can be rounded or not
            if (invoice.InvoiceCurrencyId != null && invoice.InvoiceCurrencyId != 0)
            {
                var currencyExchangeRateList = await _currencyRepository.GetMultiple(x => x.CurrencyId == invoice.InvoiceCurrencyId);
                if (currencyExchangeRateList != null && currencyExchangeRateList.Count() > 0)
                {
                    var currencyObj = currencyExchangeRateList.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
                    if (currencyObj != null)
                    {
                        invoice.CurrencyRate = currencyObj.ExchangeRate;
                        if (currencyObj.DontDoRoundingInInvoice != null && currencyObj.DontDoRoundingInInvoice == true)
                        {
                            invoice.DontDoTotalRounding = true;
                        }
                    }
                }
            }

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
                    else
                    {
                        throw new Exception($"Invoice To customer with ID {order.InvoiceTo} does not exist. The customer may have been deleted.");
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
                throw new Exception("Customer not found");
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

            //Set ourreference
            int ourReferenceUserId = order.Our_Reference ?? 0;
            if (order.ProjectLead_Id != null && order.ProjectLead_Id != 0)
            {
                ourReferenceUserId = (int)order.ProjectLead_Id;
            }
            else
            {
                ourReferenceUserId = _authServices.GetUserId();
            }
            var ourReferenceUserObj = await _usersRepository.GetById(ourReferenceUserId);
            if (ourReferenceUserObj != null)
            {
                invoice.Our_Reference = ourReferenceUserId;
                invoice.OurReferenceName = ourReferenceUserObj.Name;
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

            // Project address
            var projectAddress = await _customerAddressRepository.GetById(order.ProjectAddressId ?? 0);
            if (projectAddress == null)
            {
                projectAddress = new CustomerAddress();
            }
            invoice.ProjectAddressData = JsonConvert.SerializeObject(projectAddress);

            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            int? defaultPaymentTerms = orderPaymentTerm != 0 ? orderPaymentTerm : (customerObj.PaymentTerm ?? 0);
            invoice.Payment_Term = defaultPaymentTerms;
            if (invoice.Invoice_Date != null)
            {
                invoice.Due_Date = invoice.Invoice_Date.Value.AddDays(defaultPaymentTerms ?? 0);
            }
            else
            {
                invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms ?? 0);
            }

            invoice.IsVipps = isVipps;
            if (isVipps)
            {
                invoice.Due_Date = DateTime.Now;
            }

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

            int Invoice_Pdf_Template_File_Id = Constants.INVOICE_PDF_TEMPLATE_DEFAULT;
            if (systemConfig != null && systemConfig.Invoice_Pdf_Template_File_Id != null)
            {
                Invoice_Pdf_Template_File_Id = systemConfig.Invoice_Pdf_Template_File_Id ?? Constants.INVOICE_PDF_TEMPLATE_DEFAULT;
            }

            if(Invoice_Pdf_Template_File_Id == Constants.INVOICE_PDF_TEMPLATE_NORFLO)
            {
                //if the invoice template is norflo, then take the accountnumber from norflo account helper
                var accountNumberNorflo = await NorfloAccountHelper.GetCurrencySpecificAccountNumber(invoice.InvoiceCurrencyId, _currencyListRepository, true);
                commonSetting.Financial_Payment_Identifier = accountNumberNorflo;
            }

            invoice.CommonSettingData = JsonConvert.SerializeObject(commonSetting);

            invoice.PaymentMethod1 = order.PaymentMethod1;
            int deliveryTermId = 0;
            if (order.DeliveryTerms_Id != null)
            {
                deliveryTermId = order.DeliveryTerms_Id != null ? (int)order.DeliveryTerms_Id : (int)customerObj.DeliveryTerms_Id;
            }

            invoice.DeliveryTerms_Id = deliveryTermId;
            var deliveryTerm = await _deliveryTermRepository.GetSingle(x => x.Id == deliveryTermId);
            if (deliveryTerm != null)
            {
                invoice.DeliveryTermName = deliveryTerm.Name;
            }

            //payment bank details!
            var paymentBank = await _paymentMethodBankRepository.GetSingle(x => x.PaymentMethod1Id == invoice.PaymentMethod1);
            if (paymentBank == null)
            {
                paymentBank = new PaymentMethodBankDetail();
            }
            invoice.PaymentMethodBankDetailData = JsonConvert.SerializeObject(paymentBank);
            return invoice;
        }

        private InvoiceItem constructInvoiceItem(OrderOverview item, Invoice invoice, IEnumerable<ProductUnit> allUnits, IEnumerable<DTO_ProductSimplifiedModel> allProducts, List<string> enabledIntegrations)
        {
            var invoiceItem = _mapper.Map<InvoiceItem>(item);
            invoiceItem.Qty = item.To_Invoice ?? 0;
            invoiceItem.Is_Hour_Or_UsedProduct = true;
            invoiceItem.Invoice_Id = invoice.Id;
            invoiceItem.SaleAccountId = item.SaleAccountId;
            invoiceItem.CostAccountId = item.CostAccountId;
            invoiceItem.VatCode = item.VatCode;
            invoiceItem.IsInformation = item.IsInformation;

            // Skip additional processing for information rows
            if (item.IsInformation == true)
            {
                return invoiceItem;
            }

            var unitObj = allUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
            if (unitObj != null)
            {
                invoiceItem.ProductUnitName = unitObj.Name;
            }

            if (item.Product_Id != null && item.Product_Id != 0)
            {
                // Adding drain and fill inorder to perform the stock adjustment!
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT || item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL)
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

            //only for uni, visma eaccounting integration enabled tenants
            if (enabledIntegrations != null && 
                    (enabledIntegrations.Contains(Integrations.UNIMICRO) 
                        || enabledIntegrations.Contains(Integrations.VISMA_EACCOUNTING) 
                        || enabledIntegrations.Contains(Integrations.TWENTY_FOUR_SEVEN)
                    )
                )
            {
                if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && (item.Product_Id == null || item.Product_Id == 0))
                {
                    throw new Exception($"Integration system wont allow freetext invoice lines! Remove or fix line: {item.Description}");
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


        public async Task<InvoiceAndInvoiceItems> ConstructVirtualInvoiceAndInvoiceItems(int order_id, List<int> specificOrderLineIds, DateTime invoiceDate, CreateInsuranceInvoiceRequest forInsuranceRequest = null)
        {
            InvoiceAndInvoiceItems result = new InvoiceAndInvoiceItems();

            var orderObj = await _orderRepository.GetById(order_id);
            if (orderObj == null)
            {
                throw new Exception("Order is not found!");
            }

            var canCreateInvoice = await CanCreateInvoice(order_id, specificOrderLineIds);
            if (!canCreateInvoice)
            {
                throw new Exception("No items found to create invoice.");
            }

            decimal totalSum = 0;
            decimal mva = 0;

            List<InvoiceItem> invoiceItems = new List<InvoiceItem>();
            var allUnits = await _unitsRepository.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();

            var invoice = await constructNewInvoiceObj(orderObj, false, invoiceDate);
            var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id);
            var orderOverviews = await getOrderLinesToInvoice(order_id, allOrderOverviews, specificOrderLineIds);

            if (orderOverviews == null || orderOverviews.Count == 0)
            {
                throw new Exception("No items found to create invoice.");
            }

            var enabledIntegrations = await _syncForIntegrations.GetEnabledIntegrations();

            foreach (var item in orderOverviews)
            {
                var invoiceItem = constructInvoiceItem(item, invoice, allUnits, allProducts, enabledIntegrations);
                if(forInsuranceRequest != null)
                {
                    //if it is for insurance, set the vat to 0%
                    invoiceItem.Vat = 0;
                }
                invoiceItems.Add(invoiceItem);

                decimal sumExtVatValue = invoiceItem.Sum_Ex_Vat ?? 0;
                decimal vatVal = invoiceItem.Vat ?? 0;
                totalSum = totalSum + sumExtVatValue;
                mva = mva + (sumExtVatValue * vatVal / 100);
            }

            // When called for insurance company invoice, override the customer with the insurance company
            // and append the customer-facing items (deductible + VAT) with qty = -1
            if (forInsuranceRequest != null)
            {
                var insuranceCompany = await _companyRepository.GetById(forInsuranceRequest.InsuranceCompanyId);
                if (insuranceCompany != null)
                {
                    invoice.Customer_Id = insuranceCompany.Id;
                    invoice.CustomerData = JsonConvert.SerializeObject(insuranceCompany);
                    invoice.CustomerName = insuranceCompany.Name;
                    invoice.CustomerSupplyDiscountRate = insuranceCompany.Supply_Discount_Rate;

                    var insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id && x.Type == Constants.CUSTOMER_INVOICE_ADDRESS);
                    if (insuranceCustomerAddress == null)
                        insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id && x.IsDefault != null && (bool)x.IsDefault);
                    if (insuranceCustomerAddress == null)
                        insuranceCustomerAddress = await _customerAddressRepository.GetSingle(x => x.Customer_Id == insuranceCompany.Id);
                    invoice.CustomerAddressData = JsonConvert.SerializeObject(insuranceCustomerAddress ?? new CustomerAddress());
                }

                var deductibleTranslationForIns = await _translationRepository.GetSingle(x => x.Key == "deductible" && x.SectionKey == "invoice");
                var defaultUnitObjForIns = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                int defaultUnitIdForIns = defaultUnitObjForIns?.Id ?? 0;
                string defaultUnitNameForIns = defaultUnitObjForIns?.Name ?? string.Empty;
                string deductibleDescIns = "Egenandel belastet kunde";

                var (deductibleItemIns, vatLinesIns) = await BuildInsuranceInvoiceItems(
                    forInsuranceRequest, 0,
                    defaultUnitIdForIns, defaultUnitNameForIns,
                    deductibleDescIns,
                    negativeQty: true);

                if (deductibleItemIns != null)
                {
                    invoiceItems.Add(deductibleItemIns);
                    totalSum += deductibleItemIns.Sum_Ex_Vat ?? 0;
                }
                totalSum += vatLinesIns.Sum(x => x.Sum_Ex_Vat ?? 0);
                mva += vatLinesIns.Sum(x => (x.Sum_Ex_Vat ?? 0) * (x.Vat ?? 0) / 100m);
            }

            decimal grandTotal = Math.Round(totalSum + mva, 0, MidpointRounding.AwayFromZero);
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
                //sync to tripletex
                invoiceObj = await _syncForIntegrations.SyncInvoice(invoiceObj);

                // update order status if needed
                await updateOrderStatusAfterInvoiceCompletion(invoiceObj.Id);

                //sync to orderoverview
                await _orderOverviewServices.AddFromInvoiceItems(invoiceObj, result);

                if (invoiceObj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    // add history for invoice creation
                    await AddInvoiceSendActivity(invoiceObj, Constants.INVOICE_COMPLETION_TYPE_COMPLETED, "Faktura opprettet", null, "");
                }

                if ((invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && invoiceObj.Status == Constants.INVOICE_STATUS_COMPLETED && items.DoStockReverse)
                {
                    // Add up the stock!
                    await PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(invoiceObj, null);
                }

                InvoiceAndInvoiceItems response = new InvoiceAndInvoiceItems();
                response.Invoice = invoiceObj;
                response.InvoiceItems = result;
                return response;
            }
            else return null;
        }

        private async Task<Invoice> updateInvoiceCustomerData(Invoice invoice)
        {
            Order order = await _orderRepository.GetById(invoice.Order_Id);
            if (order != null)
            {
                var customerData = JsonConvert.DeserializeObject<Customer>(invoice.CustomerData);
                var customerAddressData = JsonConvert.DeserializeObject<CustomerAddress>(invoice.CustomerAddressData);

                var customerObj = await _customerRepository.GetById(customerData.Id);
                if (customerObj != null)
                {
                    customerData.Address = customerObj.Address;
                    customerData.City = customerObj.City;
                    customerData.PostCode = customerObj.PostCode;
                    customerData.Email = customerObj.Email;
                    customerData.Invoice_Email = customerObj.Invoice_Email;
                    customerData.Phone = customerObj.Phone;
                    customerData.Phone_Dialcode = customerObj.Phone_Dialcode;
                    customerData.OrganizationNumber = customerObj.OrganizationNumber;

                    customerAddressData.Address1 = customerObj.Address;
                    customerAddressData.City = customerObj.City;
                    customerAddressData.PostCode = customerObj.PostCode;

                    invoice.CustomerData = JsonConvert.SerializeObject(customerData);
                    invoice.CustomerAddressData = JsonConvert.SerializeObject(customerAddressData);

                    invoice = await _invoiceRepository.Update(invoice);
                }
            }

            return invoice;
        }

        public async Task<InvoiceActivity> AddInvoiceSendActivity(Invoice invoiceObj, int type, string subject, List<string> recipients, string pdfName, string mailId = null, int openInvoiceLinkObjId = 0, string status = null)
        {
            InvoiceActivity invoiceActivity = new InvoiceActivity();
            invoiceActivity.MailId = mailId;
            invoiceActivity.Date_On = DateTime.Now;
            invoiceActivity.Invoice_Id = invoiceObj.Id;
            invoiceActivity.Subject = subject;
            invoiceActivity.Type = type;
            invoiceActivity.OpenInvoiceLinkId = openInvoiceLinkObjId;
            invoiceActivity.UserId = _authServices.GetUserId();
            if (recipients != null)
            {
                invoiceActivity.Recepient = JsonConvert.SerializeObject(recipients);
            }

            //upload the invoice pdf to sharepoint 
            try
            {
                var docUploadResult = await UploadInvoicePdfToDMS(invoiceObj, pdfName);
                if (docUploadResult != null)
                {
                    if (!string.IsNullOrEmpty(docUploadResult.SharePointId))
                    {
                        invoiceActivity.SharePointId = docUploadResult.SharePointId;
                    }
                    else if (!string.IsNullOrEmpty(docUploadResult.AzurePath))
                    {
                        invoiceActivity.AzurePath = docUploadResult.AzurePath;
                    }
                }
            }
            catch (Exception ex)
            {
                invoiceActivity.ErrorMessage = ex.Message;
            }

            if (!string.IsNullOrEmpty(status) && (type == Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EFAKTURA || type == Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EHF || type == Constants.INVOICE_COMPLETION_TYPE_STRALFORS_WEMAILNO || type == Constants.INVOICE_COMPLETION_TYPE_STRALFORS_EMAIL))
            {
                invoiceActivity.MailStatus = status;
            }

            return await _invoiceActivitiesRepository.Add(invoiceActivity);
        }

        #region Invoice_POST_PUT_Methods

        public async Task<Invoice> PerformInvoicePOSTMethod(Invoice obj, bool doReverseStock = true, bool updateOrderStatus = true)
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
            obj.ExportedForNordea = false;
            obj.ExportedForXledger = false;

            var newObj = await _invoiceRepository.Add(obj);

            var orderObj = await _orderRepository.GetById(newObj.Order_Id);

            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED
                && (newObj.Number == null || newObj.Number == 0))
            {
                try
                {
                    newObj.Number = await getInvoiceOrCreditNoteNumber();
                }
                catch (Exception ex)
                {
                    //if the issue occurs when generating number, then put back the invoice as draft
                    newObj.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoiceRepository.Update(newObj);
                    throw new Exception($"Invoice completion failed with following issue: {ex.Message}. Please try again!");
                }
                if (newObj.Completed_Date == null)
                {
                    if (orderObj != null && orderObj.EndDate != null)
                    {
                        newObj.Completed_Date = orderObj.EndDate;
                    }
                    else
                    {
                        newObj.Completed_Date = DateTime.Now;
                    }
                }
                await _invoiceRepository.Update(newObj);
                
                //remove invoice rental issues if any
                await ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(orderObj.Id);

                //check if rental lines are invoiced or credited and update the rental approval record accordingly
                await CheckIfRentalLinesAreInvoicedOrCreditedAndUpdateTheRentalApprovalRecordAccordingly(newObj);

                if (newObj.Type == Constants.INVOICE_TYPE_INVOICE || newObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    //so this invoice is newly created and completed now, so reduce the stocks now
                    await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                }

            }

            // await updateOrderStatusAfterInvoiceCompletion(newObj.Id, updateOrderStatus);

            if ((obj.Type == Constants.INVOICE_TYPE_CREDITNOTE || obj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && obj.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                //when credit note is created, delete the respective akonto rows from overview
                if (obj.Invoice_Ref != null) await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                //if (doReverseStock)
                //{
                //    //put back warehouse qties
                //    //THIS MUST BE CALLED BEFORE THE ReleaseInvoicedHoursAndOrderlines METHOD
                //    await PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(newObj, null);
                //}
                ////if it is credit note, then release shopbox entries of its respective invoice
                //if (obj.Invoice_Ref != null)
                //{
                //    var relatedInvoiceObj = await _invoiceRepository.GetById((int)obj.Invoice_Ref);
                //    await ReleaseInvoicedHoursAndOrderlines(relatedInvoiceObj, null);
                //}
            }

            if ((obj.Type == Constants.INVOICE_TYPE_CREDITNOTE || obj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && obj.Invoice_Ref != null)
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


        private async Task updateOrderStatusAfterInvoiceCompletion(int invoiceId, bool updateOrderStatus = true)
        {
            var newObj = await _invoiceRepository.GetById(invoiceId);
            if (newObj == null)
            {
                return;
            }

            var orderObj = await _orderRepository.GetById(newObj.Order_Id);
            if (orderObj == null)
            {
                return;
            }

            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED) 
            {
                //when invoice is created, if order is in controlled state, then change it to invoiced
                if ((newObj.Type == Constants.INVOICE_TYPE_INVOICE || newObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                    if (orderObj != null)
                    {
                        // When IsOrderInvoicedOnce is checked on tenant setting, which means if the invoice is completed then, just change the status of the Order to Invoiced or else, just check for CONTROLLED as today!
                        var isOrderInvoicedOnceFlagEnabled = systemConfig != null && systemConfig.IsOrderInvoicedOnce;

                        bool shouldSetOrderToInvoiced = (isOrderInvoicedOnceFlagEnabled || (orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)) && (newObj.Is_Akonto == null || newObj.Is_Akonto == false);
                        bool canStillCreateInvoice = false;
                        if (!shouldSetOrderToInvoiced)
                        {
                            if (orderObj.Status != null && orderObj.Status > 0)
                            {
                                var orderStatusObj = await _orderStatusListRepository.GetSingle(x => x.Status == orderObj.Status);
                                if (orderStatusObj != null && orderStatusObj.WhenInvoicing_SetOrderStatus_As_Invoiced == true
                                    && (newObj.Is_Akonto == null || newObj.Is_Akonto == false))
                                {
                                    shouldSetOrderToInvoiced = true;
                                }
                            }
                        }

                        var shouldSetToInvoicedOnlyWhenAllAreInvoiced = (systemConfig != null && systemConfig.AutoSetToInvoiceOnlyWhenAllAreInvoiced != null && (bool)systemConfig.AutoSetToInvoiceOnlyWhenAllAreInvoiced) || (orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED);

                        if (shouldSetToInvoicedOnlyWhenAllAreInvoiced && (newObj.Is_Akonto == null || newObj.Is_Akonto == false))//as on #21984 if only all lines are invoiced then we need to set order status to be invoiced.
                        {
                            shouldSetOrderToInvoiced = false;
                            canStillCreateInvoice = await CanCreateInvoice(orderObj.Id, null);
                            if (!canStillCreateInvoice)//if no invoice can be created then the order can be set to be invoiced
                            {
                                shouldSetOrderToInvoiced = true;
                            }
                        }

                        int? restOrderStatusId = null;

                        if (canStillCreateInvoice)
                        {
                            //If there are rows still left that can be invoiced, then check if there is any status set with "SetWhenPartiallyPicked", and use it as order status
                            var restOrderStatusObj = await _orderStatusListRepository.GetSingle(x => x.SetWhenPartiallyPicked != null && x.SetWhenPartiallyPicked == true);
                            if (restOrderStatusObj != null)
                            {
                                restOrderStatusId = restOrderStatusObj.Id;
                            }
                        }

                        var orderTypeId = orderObj.Type_Id ?? 0;
                        if (orderTypeId > 0) // #27165
                        {
                            var orderTypeObj = await _orderTypeListRepository.GetById(orderTypeId);
                            if (orderTypeObj != null && orderTypeObj.IsRental == true)
                            {
                                shouldSetOrderToInvoiced = systemConfig.IsRentalOrderInvoicedOnce;
                            }
                        }

                        if (shouldSetOrderToInvoiced || (restOrderStatusId != null && restOrderStatusId != 0))
                        {
                            orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_INVOICED;

                            if (restOrderStatusId != null && restOrderStatusId != 0)
                            {
                                orderObj.Status = restOrderStatusId;
                            }

                            orderObj.Updated_On = DateTime.Now;
                            orderObj.Updated_By = _authServices.GetUserId();

                            orderObj = await _orderRepository.Update(orderObj);
                        }

                        //add history
                        await addOrderHistory(orderObj, $"Invoice {newObj.Number} created");
                    }
                }

                //when creditnote is created, if order is in invoiced state, then change it to invoiced
                if ((newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || newObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && newObj.Status == Constants.INVOICE_STATUS_COMPLETED)
                {
                    if (orderObj != null && orderObj.Status == Constants.CUSTOMER_ORDER_STATUS_INVOICED)
                    {
                        if (updateOrderStatus)
                        {
                            orderObj.Status = Constants.CUSTOMER_ORDER_STATUS_CONTROLLED;
                            orderObj.Updated_On = DateTime.Now;
                            orderObj.Updated_By = _authServices.GetUserId();

                            await _orderRepository.Update(orderObj);
                        }

                        //add history
                        await addOrderHistory(orderObj, $"Credit note {newObj.Number} created");
                    }
                }
            }

        }
        public async Task<Invoice> PerformInvoicePUTMethod(Invoice obj, Dictionary<string, object> parameters, bool updateOrderStatus = true)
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
            if (obj.IsVipps == true)
            {
                newObj.Completion_Type = 5;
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
            newObj = await updateInvoiceCustomerData(newObj);

            var orderObj = await _orderRepository.GetById(newObj.Order_Id);

            if (newObj.Status == Constants.INVOICE_STATUS_COMPLETED && (newObj.Number == null || newObj.Number == 0))
            {
                try
                {
                    newObj.Number = await getInvoiceOrCreditNoteNumber();
                }
                catch (Exception ex)
                {
                    //if the issue occurs when generating number, then put back the invoice as draft
                    newObj.Status = Constants.INVOICE_STATUS_DRAFT;
                    await _invoiceRepository.Update(newObj);
                    throw new Exception($"Invoice completion failed with following issue: {ex.Message}. Please try again!");
                }

                if (newObj.Completed_Date == null)
                {
                    if (orderObj != null && orderObj.EndDate != null)
                    {
                        newObj.Completed_Date = orderObj.EndDate;
                    }
                    else
                    {
                        newObj.Completed_Date = DateTime.Now;
                    }
                }

                newObj = await _invoiceRepository.Update(newObj);

                //remove invoice rental issues if any
                await ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(orderObj.Id);
                
                //check if rental lines are invoiced or credited and update the rental approval record accordingly
                await CheckIfRentalLinesAreInvoicedOrCreditedAndUpdateTheRentalApprovalRecordAccordingly(newObj);

                if (newObj.Type == Constants.INVOICE_TYPE_INVOICE || newObj.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                {
                    //so this invoice is newly created and completed now, so reduce the stocks now
                    await takeOutWarehouseQtiesOnInvoicing(newObj.Id);
                }
            }

            // await updateOrderStatusAfterInvoiceCompletion(newObj.Id, updateOrderStatus);

            

            if ((newObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || newObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && newObj.Status == Constants.INVOICE_STATUS_COMPLETED) //  && 
            {
                //when credit note is created, delete the respective akonto rows from overview
                if (newObj.Invoice_Ref != null) await removedOverviewAkontoRowsWhenCreditNoteIsCreated((int)newObj.Invoice_Ref);

                ////put back warehouse qties
                ////THIS MUST BE CALLED BEFORE THE ReleaseInvoicedHoursAndOrderlines METHOD
                //await PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(newObj);

                ////if it is credit note, then release shopbox entries of its respective invoice
                //if (newObj.Invoice_Ref != null)
                //{
                //    var relatedInvoiceObj = await _invoiceRepository.GetById((int)newObj.Invoice_Ref);
                //    await ReleaseInvoicedHoursAndOrderlines(relatedInvoiceObj);
                //}
            }

            return newObj;
        }

        public async Task<InvoiceAndInvoiceItems> BulkSaveForCreditNote(int id, InvoiceItemBulkSave items, bool fromBulkSaveMethod = false)
        {
            InvoiceAndInvoiceItems response = new InvoiceAndInvoiceItems();
            List<InvoiceItem> result = new List<InvoiceItem>();
            if (items != null && items.Items != null)
            {
                var invoiceObj = await _invoiceRepository.GetById(id);
                if (invoiceObj == null)
                {
                    throw new Exception("No Invoice found!");
                }

                if(!fromBulkSaveMethod)
                {
                    //save it in db once
                    invoiceObj.DoReverseStock = items.DoStockReverse;
                    invoiceObj =  await _invoiceRepository.Update(invoiceObj);
                }

                if (invoiceObj.Invoice_Ref == null || invoiceObj.Invoice_Ref == 0)
                {
                    throw new Exception("The source invoice reference is missing");
                }

                var orderObj = await _orderRepository.GetById(invoiceObj.Order_Id);

                var parentInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Invoice_Ref);
                if (parentInvoiceItems == null)
                {
                    parentInvoiceItems = new List<InvoiceItem>();
                }

                var allInvoiceItems = items.Items;

                List<int> creditedInvoiceItems = new List<int>();
                if (allInvoiceItems != null)
                {
                    var selectAllRelatedParentIds = parentInvoiceItems.Select(x => x.Id).ToList();
                    if (selectAllRelatedParentIds == null) selectAllRelatedParentIds = new List<int>();
                    var relatedParentRecords = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Item_Id != null && selectAllRelatedParentIds.Contains(x.Invoice_Item_Id ?? 0));
                    foreach (var item in allInvoiceItems)
                    {
                        InvoiceItem newInvoiceItemObj = null;
                        var parentInvoiceItemObj = parentInvoiceItems.FirstOrDefault(x => x.Id == item.Id);
                        if(fromBulkSaveMethod && item.Id != 0 && item.ParentInvoiceItemId != null && item.ParentInvoiceItemId != 0)
                        {
                            //so for sure in this scenario the record is already saved in db
                            newInvoiceItemObj = item;
                            parentInvoiceItemObj = parentInvoiceItems.FirstOrDefault(x => x.Id == item.ParentInvoiceItemId);

                            //in this scenario set the do stock reverse flag from DB
                            items.DoStockReverse = invoiceObj.DoReverseStock ?? false;
                        }
                        else
                        {
                            
                            item.Invoice_Id = id;
                            item.Id = 0;
                            if(parentInvoiceItemObj != null)
                            {
                                item.ParentInvoiceItemId = parentInvoiceItemObj.Id;
                            }
                            newInvoiceItemObj = await _invoiceItemRepository.Add(item);
                        }

                        //set the matching invoice item to iscredited true
                        var parentOverview = new OrderOverview();
                        if (parentInvoiceItemObj != null)
                        {
                            parentOverview = relatedParentRecords.FirstOrDefault(x => x.Invoice_Item_Id == parentInvoiceItemObj.Id);

                            parentInvoiceItemObj.IsCredited = true;
                            await _invoiceItemRepository.Update(parentInvoiceItemObj);

                            creditedInvoiceItems.Add(parentInvoiceItemObj.Id);
                        }
                        if (parentOverview != null)
                        {
                            newInvoiceItemObj.ParentOrderOverviewId = parentOverview.Id;
                        }
                        result.Add(newInvoiceItemObj);
                    }
                }

                //sync to tripletex
                //#### THIS MUST BE CALLED BEFORE DOING FOLLOWING BUSINESS LOGIC, RIGHT AFTER SAVING InvoiceItems.
                invoiceObj = await _syncForIntegrations.SyncInvoice(invoiceObj);

                //update order status if needed
                await updateOrderStatusAfterInvoiceCompletion(invoiceObj.Id);

                response.Invoice = invoiceObj;

                //if it is credit note, then release invoiceitems of its respective invoice
                bool isPartialCredit = invoiceObj.IsPartialCredit == true;
                if (isPartialCredit)
                {
                    creditedInvoiceItems = result.Select(x => x.Id).ToList(); // reset if it is partial credit!
                    if (orderObj != null)
                    {
                        //if it is a partial credit, then create new orderlines
                        var orderProducts = await _orderOverviewServices.AddPartialInvoiceItemsToOverview(orderObj, result);
                        if (orderProducts.Any())
                        {
                            await _orderProductServices.BulkAddProductsToOrderOverview(orderObj.Id, orderProducts, false, false, false);
                        }
                    }
                }

                if (items.DoStockReverse)
                {
                    await PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(invoiceObj, creditedInvoiceItems);
                }
                else
                {
                    var invoiceId = isPartialCredit ? invoiceObj.Id : invoiceObj.Invoice_Ref;

                    var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);

                    if (creditedInvoiceItems != null && creditedInvoiceItems.Count > 0)
                    {
                        records = records.Where(x => x.Invoice_Item_Id != null && creditedInvoiceItems.Contains(x.Invoice_Item_Id ?? 0)).ToList();
                    }

                    records = records.Where(x => x.IsPackedAndStockAdjusted != true); // If it is packed then stock would have been reduced!

                    // set the flag that, stock was reduced on invoice but put back when credit note created!
                    foreach (var item in records)
                    {
                        item.StockNotAdjustedDuringCredit = true;
                        await _orderOverviewRepository.Update(item);
                    }
                }


                if (invoiceObj.IsPartialCredit != true)
                {
                    //according to #23069 if only the creditenote is a full credit, we will do release the orderlines 
                    if (invoiceObj.Invoice_Ref != null)
                    {
                        var relatedInvoiceObj = await _invoiceRepository.GetById((int)invoiceObj.Invoice_Ref);
                        await ReleaseInvoicedHoursAndOrderlines(relatedInvoiceObj, creditedInvoiceItems);
                    }
                }
            }
            response.InvoiceItems = result;
            return response;
        }

        private async Task<int> getInvoiceOrCreditNoteNumber()
        {
            int numStarts = 0;

            //NOTE: if tripletex, make sure an invoice exists in tripletex always, only then it will work
            int lastNumberFromERP = await _syncForIntegrations.GetLastInvoiceNumberFromERP();

            var tenantDomain = _authServices.GetDomain();
            if (tenantDomain == "dfgroup_as" && lastNumberFromERP == 0 )
            {
                lastNumberFromERP = 10419;//set this to 10419 so it gets next number as 10420
            }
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
            var allRecords = await _invoiceRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModel>();
            if (allRecords != null && allRecords.Any())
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
            if ((obj.Type == Constants.INVOICE_TYPE_CREDITNOTE || obj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) && obj.Invoice_Ref != null)
            {
                var refObj = await _invoiceRepository.GetById(obj.Invoice_Ref ?? 0);
                if (refObj != null)
                {
                    refObj.Has_CreditNote = false;
                    await _invoiceRepository.Update(refObj);


                    var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == refObj.Id);
                    if (invoiceItems != null && invoiceItems.Any())
                    {
                        foreach (var item in invoiceItems)
                        {
                            item.IsCredited = false;
                            await _invoiceItemRepository.Update(item);
                        }
                    }
                }

            }
        }

        public async Task ReleaseInvoicedHoursAndOrderlines(Invoice invoiceObj, List<int> invoiceItemsIds)
        {
            await releaseOverviewRecords(invoiceObj, invoiceItemsIds);
            await releaseHours(invoiceObj, invoiceItemsIds);
            await releaseProducts(invoiceObj, invoiceItemsIds);
            await releaseAkontoRows(invoiceObj, invoiceItemsIds);
        }

        // IMPORTANT!: UPON UPDATING ANYTHING TO THIS METHOD MAKE SURE TO MOVE IT TO
        // PACKING PROCESS method: SavePackingList in OrderOverviewSerives.cs
        private async Task takeOutWarehouseQtiesOnInvoicing(int invoiceId)
        {
            var records = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT && x.IsPackedAndStockAdjusted != true);

            // exclude the package content!
            // records = records.Where(x => (x.PackageId == null || x.PackageId == 0) && (x.Parent_Row == null || x.Parent_Row == 0));

            var productIds = records.Where(x => x.Product_Id != null).Select(x => x.Product_Id).ToList();
            if (productIds == null) productIds = new List<int?>();

            var stockAbleProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => productIds.Contains(x.Id) && x.StockItem != null && x.StockItem == true);

            var stockProductIds = stockAbleProducts.Select(x => x.Id).ToList();
            if (stockProductIds != null)
            {
                records = records.Where(x => stockProductIds.Contains(x.Product_Id ?? 0)); // Allow only STOCKITEM products for Stock reduction!
            }

            var materials = JsonConvert.SerializeObject(records);

            var recordClone = JsonConvert.DeserializeObject<List<OrderOverviewStockWrapper>>(materials);

            foreach (var item in recordClone)
            {
                item.QtyAlias = item.Qty ?? 0;
            }

            var packedRows = records;
            // Do it if only full credit!
            if (packedRows != null && packedRows.Any())
            {
                // call reverse packinglist to put back the stock!
                List<PackingListSaveModel> packedProducts = new List<PackingListSaveModel>();
                foreach (var item in packedRows)
                {
                    packedProducts.Add(new PackingListSaveModel() { OrderLineId = item.Id, Qty = item.Qty ?? 0, PackQty = item.Qty ?? 0 });
                }
                int orderId = packedRows.FirstOrDefault().Order_Id;
                await _orderOverviewServices.SavePackingList(orderId, 0, packedProducts);
            }

            // Stock handling for Drain & Fill!
            var orderOverviewsTypeDrainAndFill = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL);

            orderOverviewsTypeDrainAndFill = orderOverviewsTypeDrainAndFill.Where(x => x.IsPackedAndStockAdjusted != true); // If it is packed then stock would have been reduced!

            var typeDrainFillIds = orderOverviewsTypeDrainAndFill.Select(x => x.Entry_Id).ToList();
            var allDrainAndFillInvolved = await _drainFillRepository.GetMultiple(x => typeDrainFillIds.Contains(x.Id));

            foreach (var overviewDrainAndFill in orderOverviewsTypeDrainAndFill)
            {
                var drainFillObj = allDrainAndFillInvolved.FirstOrDefault(x => x.Id == overviewDrainAndFill.Entry_Id);
                if (drainFillObj != null)
                {
                    var drainFillProducts = _orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                    await _orderOverviewServices.DrainAndFillStockAdjustment(overviewDrainAndFill.Order_Id, drainFillProducts.StockableProducts);

                    drainFillObj.IsInvoiced = true;
                    await _drainFillRepository.Update(drainFillObj);
                }
            }

            if (packedRows != null && packedRows.Any())
            {
                int orderId = packedRows.FirstOrDefault().Order_Id;
                await generateCertificateAndShareToContacts(orderId, invoiceId);
            }
        }

        private async Task generateCertificateAndShareToContacts(int orderId, int invoiceId)
        {
            // generate the certificate and share it to customer contacts!
            var systemConfig = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.ENABLE_CERTIFICATE_GENERATION);
            bool certificateEnabled = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;
            if (certificateEnabled)
            {
                var systemConfigForCertificate = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.AUTO_SEND_CERTIFICATE_WHEN_INVOICED);
                bool autoSendCertificate = bool.TryParse(systemConfigForCertificate?.Value, out var parsed1) && parsed1;

                if (autoSendCertificate)
                {
                    await _certificateServices.AutoAddProductToCertificate(orderId, invoiceId, "no");
                }
            }
        }

        // IMPORTANT!: UPON UPDATING ANYTHING TO THIS METHOD MAKE SURE TO MOVE IT TO
        // PACKING PROCESS method: ReversePackingList in OrderOverviewSerives.cs
        public async Task PutBackWarehouseQtiesOnDeletionOrCreditNoteCreation(Invoice invoice, List<int> invoiceItemsIds)
        {
            var isPartialCreditNote = invoice.IsPartialCredit ?? false;
            var invoiceId = isPartialCreditNote ? invoice.Id : invoice.Invoice_Ref;

            var allRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == invoice.Order_Id && ((x.Product_Id != null && x.Product_Id != 0) || x.IsFixedPriceRow == true || x.IsFixedPriceRowForCredit == true) && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            var invoicedRecords = allRecords.Where(x => x.Invoice_Id == invoiceId && ((x.Product_Id != null && x.Product_Id != 0) || x.IsFixedPriceRow == true || x.IsFixedPriceRowForCredit == true) && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT);
            var updatedRecords = invoicedRecords.ToList();
            var records = new List<OrderOverview>();

            // IMPORTANT: Don't update the OrderOverview table from 'records' variable!, because it is used for Partial credit qty calculation for stock putback!

            if (invoiceItemsIds != null && invoiceItemsIds.Count > 0)
            {
                updatedRecords = updatedRecords.Where(x => x.Invoice_Item_Id != null && invoiceItemsIds.Contains(x.Invoice_Item_Id ?? 0)).ToList();
                // check if it has any package and include it's contents!
                if (updatedRecords.Any())
                {
                    //update content rows if current row is a package
                    foreach (var material in updatedRecords)
                    {
                        records.Add(material);
                        if (isPartialCreditNote)
                        {
                            var getParentObj = allRecords.FirstOrDefault(x => x.Id == material.RelatedInvoice_OrderOverviewId);
                            if (getParentObj != null)
                            {
                                if (getParentObj.IsPackage == true)
                                {
                                    List<OrderOverview> getChildRecords = new List<OrderOverview>();
                                    _orderOverviewServices.GetAllChildrenForParent(allRecords.ToList(), getParentObj, getChildRecords);
                                    decimal invoiceQty = (material.Qty ?? 0) * -1;
                                    foreach (var childRecord in getChildRecords)
                                    {
                                        childRecord.Qty = childRecord.OriginalQty * invoiceQty;
                                        childRecord.Qty *= -1;
                                    }
                                    records.AddRange(getChildRecords);
                                }
                                else if (getParentObj.Is_Parent_Row == true)
                                {
                                    var fixedPackageContents = allRecords.Where(x => x.Parent_Row == getParentObj.Id).ToList();
                                    if (fixedPackageContents != null && fixedPackageContents.Count > 0)
                                    {
                                        decimal invoiceQty = (material.Qty ?? 0) * -1;
                                        foreach (var childRecord in fixedPackageContents)
                                        {
                                            childRecord.Qty = childRecord.OriginalQty * invoiceQty;
                                            childRecord.Qty *= -1;
                                        }
                                        records.AddRange(fixedPackageContents);
                                    }
                                }
                            }
                        }
                        else
                        {
                            if (material.IsPackage == true)
                            {
                                List<OrderOverview> getChildRecords = new List<OrderOverview>();
                                _orderOverviewServices.GetAllChildrenForParent(allRecords.ToList(), material, getChildRecords);
                                records.AddRange(getChildRecords);
                            }
                            else if (material.Is_Parent_Row == true)
                            {
                                var fixedPackageContents = allRecords.Where(x => x.Parent_Row == material.Id).ToList();
                                if (fixedPackageContents != null && fixedPackageContents.Count > 0)
                                {
                                    records.AddRange(fixedPackageContents);
                                }
                            }
                        }
                    }
                }
            }

            if (!isPartialCreditNote)
            {
                var packedRows = records.Where(x => x.IsPackedAndStockAdjusted == true);
                // Do it if only full credit!
                if (packedRows != null && packedRows.Any())
                {
                    // call reverse packinglist to put back the stock!
                    List<PackingListSaveModel> packedProducts = new List<PackingListSaveModel>();
                    foreach (var item in packedRows)
                    {
                        packedProducts.Add(new PackingListSaveModel() { OrderLineId = item.Id, ReturnQty = item.Qty ?? 0 });
                    }
                    await _orderOverviewServices.ReversePackingList(invoice.Order_Id, packedProducts, true, true);
                }
            }
            else
            {
                var toBeReversedRecords = CommonHelper.Clone(records);
                var allRecordsClone = CommonHelper.Clone(allRecords);
                var relatedParentRecords = toBeReversedRecords.Where(x => x.RelatedInvoice_OrderOverviewId != null && x.RelatedInvoice_OrderOverviewId > 0).Select(x => x.RelatedInvoice_OrderOverviewId).ToList();
                if (relatedParentRecords.Any())
                {
                    var packedRows = allRecordsClone.Where(x => relatedParentRecords.Contains(x.Id)).ToList();
                    if (packedRows.Any())
                    {
                        var packedOverviewIds = packedRows.Select(x => x.Id).ToList();
                        if (packedOverviewIds == null) packedOverviewIds = new List<int>();

                        // If it is a package then get it's contents ids!
                        var contents = getContentIdsThatArePackedForPartial(packedRows.ToList(), allRecordsClone.ToList());
                        var contentIds = contents.Select(x => x.Id).ToList();
                        packedOverviewIds.AddRange(contentIds);

                        var packingListItems = await _packingListItemsRepository.GetMultiple(x => packedOverviewIds.Contains(x.OrderOverviewId));
                        if (packingListItems.Any())
                        {
                            // Modifiy the PackedQty!
                            foreach (var item in packedRows)
                            {
                                if (item.IsPackage == true)
                                {
                                    var getOriginalCreditedRow = toBeReversedRecords.FirstOrDefault(x => x.RelatedInvoice_OrderOverviewId == item.Id);
                                    if (getOriginalCreditedRow != null)
                                    {
                                        var list = new List<OrderOverview>() { item };
                                        var currentContents = getContentIdsThatArePackedForPartial(list, allRecordsClone.ToList());
                                        decimal invoiceQty = (getOriginalCreditedRow.Qty ?? 0) * -1;
                                        foreach (var childRecord in currentContents)
                                        {
                                            childRecord.Qty = childRecord.OriginalQty * invoiceQty;

                                            var packedItems = packingListItems.Where(x => x.OrderOverviewId == childRecord.Id).OrderByDescending(x => x.Id);
                                            if (packedItems != null)
                                            {
                                                await reverseThePackedQty(childRecord.Qty ?? 0, childRecord, packedItems.ToList());
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // If it is not package content!
                                    var packedItems = packingListItems.Where(x => x.OrderOverviewId == item.Id).OrderByDescending(x => x.Id);
                                    if (packedItems != null)
                                    {
                                        var getOriginalCreditedRow = toBeReversedRecords.FirstOrDefault(x => x.RelatedInvoice_OrderOverviewId == item.Id);
                                        if (getOriginalCreditedRow != null)
                                        {
                                            decimal qty = (getOriginalCreditedRow.Qty ?? 0) * -1;
                                            await reverseThePackedQty(qty, getOriginalCreditedRow, packedItems.ToList());
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // Because if it is partial credit all the records must go for reducing the stock!
            if (!isPartialCreditNote)
            {
                records = records.Where(x => x.IsPackedAndStockAdjusted != true).ToList(); // If it is packed then stock would have been reduced!
            }

            // Allow only STOCKITEM products for Stock reduction!
            var productIds = records.Where(x => x.Product_Id != null).Select(x => x.Product_Id).ToList();
            if (productIds == null) productIds = new List<int?>();
            var stockAbleProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => productIds.Contains(x.Id) && x.StockItem != null && x.StockItem == true);

            var stockProductIds = stockAbleProducts.Select(x => x.Id).ToList();
            if (stockProductIds != null)
            {
                records = records.Where(x => stockProductIds.Contains(x.Product_Id ?? 0)).ToList();
            }

            if (invoice.IsPartialCredit == true)
            {
                foreach (var record in records)
                {
                    record.Qty = (record.Qty ?? 0) * -1;
                }
            }

            await _orderOverviewServices.HandleOrderMaterialDeletionAndAdjustStocks(records.ToList(), isPartialCreditNote, false, null);

            // Drain and fill put back the stock which is taken out
            // Stock handling for Drain & Fill!
            // Just check if the material rows are created by Partial credit!
            var orderOverviewsTypeDrainAndFill = new List<OrderOverview>();
            var materials = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId && x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_DRAINFILL);

            if (!isPartialCreditNote)
            {
                var packedGasRows = materials.Where(x => x.IsPackedAndStockAdjusted == true);
                if (packedGasRows != null && packedGasRows.Any())
                {
                    // call reverse packinglist to put back the stock!
                    List<PackingListSaveModel> packedGasProducts = new List<PackingListSaveModel>();
                    foreach (var item in packedGasRows)
                    {
                        packedGasProducts.Add(new PackingListSaveModel() { OrderLineId = item.Id, Qty = item.Qty ?? 0 });
                    }
                    await _orderOverviewServices.ReversePackingList(invoice.Order_Id, packedGasProducts, true);
                }
            }

            orderOverviewsTypeDrainAndFill = materials.Where(x => x.IsPackedAndStockAdjusted != true).ToList(); // If it is packed then stock would have been reduced!

            var typeDrainFillIds = orderOverviewsTypeDrainAndFill.Select(x => x.Entry_Id).ToList();
            var allDrainAndFillInvolved = await _drainFillRepository.GetMultiple(x => typeDrainFillIds.Contains(x.Id));

            foreach (var overviewDrainAndFill in orderOverviewsTypeDrainAndFill)
            {
                var drainFillObj = allDrainAndFillInvolved.FirstOrDefault(x => x.Id == overviewDrainAndFill.Entry_Id);
                if (drainFillObj != null)
                {
                    decimal qty = overviewDrainAndFill.Qty ?? 0;
                    if (invoice.IsPartialCredit == true)
                    {
                        qty = qty * -1;
                    }
                    var drainFillProducts = _orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, qty, true, isPartialCreditNote);
                    await _orderOverviewServices.DrainAndFillStockAdjustment(invoice.Order_Id, drainFillProducts.StockableProducts);

                    if (!isPartialCreditNote)
                    {
                        drainFillObj.IsInvoiced = false;
                    }
                    await _drainFillRepository.Update(drainFillObj);
                }
            }
        }

        private async Task reverseThePackedQty(decimal qty, OrderOverview orderOverview, List<PackingListItem> packedItems)
        {
            decimal partialQty = qty;
            List<int> deletedItems = new List<int>();

            if (packedItems.Any() && partialQty > 0)
            {
                foreach (var packedItem in packedItems)
                {
                    var packedQty = packedItem.PackedQty ?? 0;

                    if (packedQty > 0 && partialQty > 0)
                    {
                        var toBeReduced = Math.Min(packedQty, partialQty);

                        packedItem.PackedQty -= toBeReduced;

                        partialQty -= toBeReduced;

                        if (packedItem.PackedQty <= 0)
                        {
                            deletedItems.Add(packedItem.PackingListId);
                            await _packingListItemsRepository.Delete(packedItem);
                        }
                        else
                        {
                            await _packingListItemsRepository.Update(packedItem);
                        }

                        if (partialQty == 0)
                        {
                            break;
                        }
                    }
                }
            }

            var totalPackedQty = packedItems.Sum(x => x.PackedQty ?? 0);
            var packedRow = await _orderOverviewRepository.GetById(orderOverview.Id);

            if (packedRow != null)
            {
                if (totalPackedQty <= 0 && packedRow.IsPacked == true)
                {
                    packedRow.IsPacked = false;
                    await _orderOverviewRepository.Update(packedRow);
                }

                // Check and update the IsPackedAndStockAdjusted flag
                var totalRestQty = orderOverview.Qty - totalPackedQty;
                if (totalRestQty > 0 && packedRow.IsPackedAndStockAdjusted == true)
                {
                    packedRow.IsPackedAndStockAdjusted = null;
                    await _orderOverviewRepository.Update(packedRow);
                }
            }

            // Removed the packing slip itself if all the items are removed!
            if (deletedItems.Any())
            {
                var allPackedItems = await _packingListItemsRepository.GetMultiple(x => deletedItems.Contains(x.PackingListId));
                var allPackedSlips = await _packingListsRepository.GetMultiple(x => deletedItems.Contains(x.Id));
                foreach (var packedId in deletedItems)
                {
                    var itemsExists = allPackedItems.Any(x => x.PackingListId == packedId);
                    if (!itemsExists)
                    {
                        // delete the slip!
                        var packedSlip = allPackedSlips.FirstOrDefault(x => x.Id == packedId);
                        await _packingListsRepository.Delete(packedSlip);
                    }
                }
            }
        }

        private List<OrderOverview> getContentIdsThatArePackedForPartial(List<OrderOverview> packedItems, List<OrderOverview> allRecords)
        {
            List<OrderOverview> contents = new List<OrderOverview>();
            foreach (var item in packedItems)
            {
                if (item.IsPackage == true)
                {
                    List<OrderOverview> getChildRecords = new List<OrderOverview>();
                    _orderOverviewServices.GetAllChildrenForParent(allRecords.ToList(), item, getChildRecords);

                    contents.AddRange(getChildRecords);
                }
            }
            var records = contents.Where(x => x.IsPackage != true).ToList();
            return records;
        }

        public async Task<bool> CanStockBePutBackWhenCreationOfCreditNote(int invoiceId)
        {
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceId);

            var productIds = orderOverviews.Select(x => x.Product_Id).ToList();

            var stockAbleProducts = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithType>(x => productIds.Contains(x.Id) && x.StockItem != null && x.StockItem == true);

            var stockProductIds = stockAbleProducts.Select(x => x.Id).ToList();
            if (stockProductIds != null)
            {
                orderOverviews = orderOverviews.Where(x => stockProductIds.Contains(x.Product_Id ?? 0)); // Allow only STOCKITEM products for Stock reduction!
            }

            return orderOverviews != null && orderOverviews.Count() > 0;
        }

        private async Task releaseOverviewRecords(Invoice invoiceObj, List<int> invoiceItemsIds)
        {
            var allRecords = await _orderOverviewRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);
            var records = allRecords.ToList();
            if (invoiceItemsIds != null && invoiceItemsIds.Count > 0)
            {
                records = records.Where(x => x.Invoice_Item_Id != null && invoiceItemsIds.Contains(x.Invoice_Item_Id ?? 0)).ToList();
            }
            foreach (var item in records)
            {
                item.Invoice_Id = null;
                item.Invoice_Item_Id = null;
                await _orderOverviewRepository.Update(item);

                //update content rows if current row is a package
                if (item.IsPackage == true)
                {
                    List<OrderOverview> getChildRecords = new List<OrderOverview>();
                    _orderOverviewServices.GetAllChildrenForParent(allRecords.ToList(), item, getChildRecords);
                    if (getChildRecords != null && getChildRecords.Any())
                    {
                        foreach (var child in getChildRecords)
                        {
                            child.Invoice_Id = null;
                            child.Invoice_Item_Id = null;
                            await _orderOverviewRepository.Update(child);
                        }
                    }

                }
                else if (item.Is_Parent_Row == true)
                {
                    var fixedPackageContents = allRecords.Where(x => x.Parent_Row == item.Id).ToList();
                    if (fixedPackageContents != null && fixedPackageContents.Count > 0)
                    {
                        foreach (var child in fixedPackageContents)
                        {
                            child.Invoice_Id = null;
                            child.Invoice_Item_Id = null;
                            await _orderOverviewRepository.Update(child);
                        }
                    }
                }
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

        private async Task releaseAkontoRows(Invoice invoiceObj, List<int> invoiceItemsIds)
        {
            //var invoiceObj = await _invoiceRepository.GetById(invoiceId);
            //if (invoiceObj != null)
            //{
            var orderId = invoiceObj.Order_Id;
            var orderInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == orderId);

            if (orderInvoices != null && orderInvoices.Any())
            {
                var orderInvoiceIds = orderInvoices.Select(x => x.Id).ToList();
                var akontoRows = await _invoiceItemRepository.GetMultiple(x => orderInvoiceIds.Contains(x.Invoice_Id) && x.Is_Akonto == true);

                if (invoiceItemsIds != null && invoiceItemsIds.Count > 0)
                {
                    akontoRows = akontoRows.Where(x => invoiceItemsIds.Contains(x.Id));
                }

                var currentInvoiceAkontoRows = akontoRows.Where(x => x.Invoice_Id == invoiceObj.Id);
                if (currentInvoiceAkontoRows != null && currentInvoiceAkontoRows.Any())
                {
                    if (currentInvoiceAkontoRows.Any(x => x.AkontoInvoiceItemId != null && x.AkontoInvoiceItemId > 0))
                    {
                        // new approach, can have multiple akontos
                        var currentInvoiceAkontoRowIds = currentInvoiceAkontoRows.Where(x => x.AkontoInvoiceItemId != null).Select(x => x.AkontoInvoiceItemId).ToList();
                        var parentAkontoRows = await _invoiceItemRepository.GetMultiple(x => currentInvoiceAkontoRowIds.Contains(x.Id));

                        if (parentAkontoRows != null && parentAkontoRows.Any())
                        {
                            foreach (var akontoRow in parentAkontoRows)
                            {
                                akontoRow.IsAddedToStandardInvoice = false;
                                await _invoiceItemRepository.Update(akontoRow);
                            }
                        }
                    }
                    else
                    {
                        // the order created by old approach, there must only one akanto
                        foreach (var akontoRow in akontoRows)
                        {
                            akontoRow.IsAddedToStandardInvoice = false;
                            await _invoiceItemRepository.Update(akontoRow);
                        }
                    }
                }
            }

            // }
        }

        private async Task releaseHours(Invoice invoiceObj, List<int> invoiceItemsIds)
        {
            var hours = await _hoursRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceObj.Id);
            if (hours.Any())
            {
                if (invoiceItemsIds != null && invoiceItemsIds.Count > 0)
                {
                    var invoiceItemRecords = await _invoiceItemRepository.GetMultiple(x => invoiceItemsIds.Contains(x.Id) && x.Hour_Ref_Id != null && x.Hour_Ref_Id != 0);
                    if (invoiceItemRecords != null && invoiceItemRecords.Count() > 0)
                    {
                        var hourIds = invoiceItemRecords.Select(x => (int)x.Hour_Ref_Id).ToList();
                        hours = hours.Where(x => hourIds.Contains(x.Id));
                    }
                }
                if (hours.Any())
                {
                    foreach (var item in hours)
                    {
                        item.Invoice_Id = null;
                        await _hoursRepository.Update(item);
                    }
                }

            }

        }

        private async Task releaseProducts(Invoice invoiceObj, List<int> invoiceItemsIds)
        {
            var orderProducts = await _orderProductRepository.GetMultiple(x => x.Invoice_Id != null && x.Invoice_Id == invoiceObj.Id);
            if (invoiceItemsIds != null && invoiceItemsIds.Count > 0)
            {
                orderProducts = orderProducts.Where(x => x.Invoice_Item_Id != null && invoiceItemsIds.Contains(x.Invoice_Item_Id ?? 0)).ToList();
            }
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

        public bool TestFunc(string num)
        {
            if (num == "100")
            {
                return true;
            }
            else
            {
                return false;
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

        public async Task<bool> CanCreateInvoice(int order_id, List<int> specificOrderLines)
        {
            //If poweroffice integration is enabled, then check if dimension sync is enabled, if yes then need to sync the equipment number in POGO as demension
            var orderEquipmentObj = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == order_id);
            if (orderEquipmentObj != null)
            {
                var equipmentObj = await _equipmentRepository.GetById(orderEquipmentObj.Equipment_Id);
                if (equipmentObj != null)
                {
                    await _syncForIntegrations.MakeSureEquipmentExtraDimension(equipmentObj);
                }
            }

            //validate invoice common setting details
            var order = await _orderRepository.GetById(order_id);
            if (order == null)
            {
                throw new Exception("Order not found!");
            }
            string locale = "no";
            var customerObj = await _companyRepository.GetById(order.CustomerId);
            if (customerObj != null)
            {
                if (order.InvoiceTo > 0)
                {
                    customerObj = await _companyRepository.GetById(order.InvoiceTo);
                    if (customerObj == null)
                    {
                        throw new Exception($"Invoice To customer with ID {order.InvoiceTo} does not exist. The customer may have been deleted.");
                    }
                }
                if (customerObj != null)
                {
                    locale = customerObj.Language;
                }
            }

            bool isPaymentMethod1Enabled = await _ehfServices.CheckIfPaymentMethod1IsEnabled();
            if (isPaymentMethod1Enabled)
            {
                await checkIfPaymentMethodEnabled(order.PaymentMethod1 ?? 0);
            }
            else
            {
                var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id != 0);
                InvoiceHelper.ValidateCommonSettingDataForInvoiceDetails(commonSetting, locale);
            }

            //check the orderoverview records
            var orderOverviewsResult = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                                                && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                && (x.Is_Excluded_From_Invoice != true)
                                                && (x.Is_Excluded != true)
                                                && (x.PackageId == null || x.PackageId == 0)
                                                && (x.MainPackageId == null || x.MainPackageId == 0)
                                                && (x.Parent_Row == null || x.Parent_Row == 0)
                                                // && (x.Is_Excluded == null || (x.Is_Excluded != null && !(bool)x.Is_Excluded))
                                                );

            if (specificOrderLines != null && specificOrderLines.Count > 0)
            {
                orderOverviewsResult = orderOverviewsResult.Where(x => specificOrderLines.Contains(x.Id)).ToList();
            }

            var orderOverviews = orderOverviewsResult.OrderBy(x => x.Order_Index).ToList();

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (orderOverviews != null && orderOverviews.Count > 0)
            {
                if (orderOverviews.Any(x => x.To_Invoice == 0))
                {
                    throw new Exception("Row with 0 qty found!");
                }

                // check for the material is selected with Warehouse, Location and if Batch
                if (systemConfig != null && systemConfig.WarehouseEnabled == true)
                {
                    var productWorkflows = await _productWorkflowRepository.GetAll();

                    var allProductIds = orderOverviews.Where(x => x.Product_Id != null && x.Product_Id != 0 && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT).Select(x => x.Product_Id).ToList();
                    var products = await _productRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>(x => x.StockItem != null && x.StockItem == true && allProductIds.Contains(x.Id)) ?? new List<DTO_ProductSimplifiedModelWithPriceAndVat>();

                    bool isMissingWarehouseLocation = orderOverviews.Any(line =>
                                    products.Any(product => product.Id == line.Product_Id &&
                                        (line.WarehouseId == null || line.WarehouseId == 0 || line.LocationId == null || line.LocationId == 0)));

                    var batchProducts = products.Where(x => (x.BatchRequired && x.IsPackage != true) || (x.IsPackage == true && x.Workflow_Id != null && _orderOverviewServices.IsWINPackage(systemConfig, x, productWorkflows.ToList()))).ToList();
                    if (batchProducts == null) batchProducts = new List<DTO_ProductSimplifiedModelWithPriceAndVat>();

                    bool isMissingBatch = orderOverviews.Any(line =>
                        batchProducts.Any(product => product.Id == line.Product_Id && string.IsNullOrEmpty(line.BatchNumber)));

                    bool missingSelection = (isMissingBatch);
                    if (missingSelection)
                    {
                        throw new Exception("One of the row(s) are missing with either Warehouse/Location/If batch!");
                    }
                }
                return true;
            }

            //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
            //have been used already
            //var normalInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            //                                                            && x.Type == Constants.INVOICE_TYPE_INVOICE
            //                                                            && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
            //                                                            && (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));

            // if (normalInvoices == null || normalInvoices.Count() == 0)
            {
                var akontoInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
                                                                                && (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
                                                                                && x.Has_CreditNote != true
                                                                                && x.Is_Akonto == true);
                var akontoInvoiceIds = akontoInvoices.Select(x => x.Id).ToList();

                var akontoInoviceRows = await _invoiceItemRepository.GetMultiple(x => akontoInvoiceIds.Contains(x.Invoice_Id)
                                                                                    && x.IsAddedToStandardInvoice != true
                                                                                    && x.Is_Akonto == true);

                if (akontoInoviceRows != null && akontoInoviceRows.Any())
                {
                    return true;
                }

                //var allInvoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                //foreach (var akontoInvoice in akontoInvoices)
                //{
                //    var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                //    if (akontoRows != null && akontoRows.Count() > 0)
                //    {
                //        return true;
                //    }
                //}
            }

            return false;
        }

        private async Task checkIfPaymentMethodEnabled(int paymentMethodId)
        {
            var paymentMethodObj = await _paymentMethodRepository.GetById(paymentMethodId);
            if (paymentMethodObj != null)
            {
                var paymentBankData = await _paymentMethodBankRepository.GetSingle(x => x.PaymentMethod1Id == paymentMethodObj.Id);
                if (paymentBankData != null)
                {
                    if (string.IsNullOrEmpty(paymentBankData.Financial_Payment_Identifier) || string.IsNullOrWhiteSpace(paymentBankData.Financial_Payment_Identifier))
                    {
                        throw new Exception("Account number is missing from PaymentBankDetails under systerm setting");
                    }
                }
                else
                {
                    throw new Exception("Account number is missing from PaymentBankDetails under systerm setting!");
                }
            }
            else
            {
                throw new Exception("Paymentmethod is missing from the Order!");
            }
        }

        public async Task<IEnumerable<Invoice>> GetExistingStandardInvoices(int orderId)
        {
            var normalInvoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == orderId
               && (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE)
               && (x.Has_CreditNote == null || (x.Has_CreditNote != null && !(bool)x.Has_CreditNote))
               && (x.Is_Akonto == null || (x.Is_Akonto != null && !(bool)x.Is_Akonto)));
            return normalInvoices;
        }

        public async Task<Invoice> CreateAkontoInvoice(int order_id)
        {
            Invoice invoice = new Invoice();
            var order = await _orderRepository.GetById(order_id);
            var getAkontoTranslation = await _translationRepository.GetSingle(x => x.Key == "akonto" && x.SectionKey == "invoice");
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
            invoice.Tasks_Performed = order.Tasks_Performed ?? string.Empty;
            invoice.ReferenceComment = order.InvoiceReference ?? string.Empty;

            //#22255 - set order nr on the invoice reference
            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && systemConfig.SetOrderNrOnInvoiceReference != null && (bool)systemConfig.SetOrderNrOnInvoiceReference)
            {
                invoice.ReferenceComment = $"{order.Number} {order.InvoiceReference ?? string.Empty}";
            }

            invoice.InvoiceCurrencyId = order.InvoiceCurrencyId;
            
            ////set if invoice total can be rounded or not
            //if (invoice.InvoiceCurrencyId != null && invoice.InvoiceCurrencyId != 0)
            //{
            //    var currencyExchangeRateList = await _currencyRepository.GetMultiple(x => x.CurrencyId == invoice.InvoiceCurrencyId);
            //    if (currencyExchangeRateList != null && currencyExchangeRateList.Count() > 0)
            //    {
            //        var currencyObj = currencyExchangeRateList.OrderByDescending(x => x.ValidFrom).FirstOrDefault(x => x.ValidFrom <= DateTime.Today);
            //        if (currencyObj != null)
            //        {
            //            invoice.CurrencyRate = currencyObj.ExchangeRate;
            //            if (currencyObj.DontDoRoundingInInvoice != null && currencyObj.DontDoRoundingInInvoice == true)
            //            {
            //                invoice.DontDoTotalRounding = true;
            //            }
            //        }
            //    }
            //}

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
                    else
                    {
                        throw new Exception($"Invoice To customer with ID {order.InvoiceTo} does not exist. The customer may have been deleted.");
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

            //Set ourreference
            int ourReferenceUserId = order.Our_Reference ?? 0;
            if (order.ProjectLead_Id != null && order.ProjectLead_Id != 0)
            {
                ourReferenceUserId = (int)order.ProjectLead_Id;
            }
            else
            {
                ourReferenceUserId = _authServices.GetUserId();
            }

            var ourReferenceUserObj = await _usersRepository.GetById(ourReferenceUserId);
            if (ourReferenceUserObj != null)
            {
                invoice.Our_Reference = ourReferenceUserId;
                invoice.OurReferenceName = ourReferenceUserObj.Name;
            }

            //take and set the address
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

            // Project Address
            var projectAddress = await _customerAddressRepository.GetById(order.ProjectAddressId ?? 0);
            if (projectAddress == null)
            {
                projectAddress = new CustomerAddress();
            }
            invoice.ProjectAddressData = JsonConvert.SerializeObject(projectAddress);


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

            invoice.PaymentMethod1 = order.PaymentMethod1;
            int deliveryTermId = 0;
            if (order.DeliveryTerms_Id != null)
            {
                deliveryTermId = order.DeliveryTerms_Id != null ? (int)order.DeliveryTerms_Id : (int)customerObj.DeliveryTerms_Id;
            }

            invoice.DeliveryTerms_Id = deliveryTermId;
            var deliveryTerm = await _deliveryTermRepository.GetSingle(x => x.Id == deliveryTermId);
            if (deliveryTerm != null)
            {
                invoice.DeliveryTermName = deliveryTerm.Name;
            }

            //payment bank details!
            var paymentBank = await _paymentMethodBankRepository.GetSingle(x => x.PaymentMethod1Id == invoice.PaymentMethod1);
            if (paymentBank == null)
            {
                paymentBank = new PaymentMethodBankDetail();
            }
            invoice.PaymentMethodBankDetailData = JsonConvert.SerializeObject(paymentBank);

            invoice = await _invoiceRepository.Add(invoice);

            decimal salesPriceForAkonto = 0;
            if (systemConfig != null && systemConfig.HasAkontoCalculation != null && (bool)systemConfig.HasAkontoCalculation)
            {
                var orderLinesFromOrder = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id && x.Product_Id != 0);
                var productIds = orderLinesFromOrder.Select(x => x.Product_Id).ToList();
                var allProducts = await _productRepository.GetMultiple(x => productIds.Contains(x.Id));

                for (int i = 0; i < orderLinesFromOrder.Count(); i++)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == orderLinesFromOrder.ElementAt(i).Product_Id);
                    if (productObj != null && productObj.AkontoValue != 0)
                    {
                        salesPriceForAkonto += orderLinesFromOrder.ElementAt(i).Qty * productObj.AkontoValue ?? 0;
                    }
                }
            }

            //add default akonto invoice row
            InvoiceItem invoiceItem = new InvoiceItem();
            invoiceItem.Is_Akonto = true;
            invoiceItem.Invoice_Id = invoice.Id;
            invoiceItem.Order_Index = 0;
            invoiceItem.Description = getAkontoTranslation != null ? getAkontoTranslation.No_Value : "Akonto";
            invoiceItem.Qty = 1;
            invoiceItem.Entered_Qty = 1;
            invoiceItem.Cost = 0;
            invoiceItem.Net_Price = 0;
            invoiceItem.Base_Price = Math.Round(salesPriceForAkonto, 2, MidpointRounding.AwayFromZero);
            invoiceItem.Vat = 25;
            var vatVal = invoiceItem.Vat ?? 0;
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

            if (systemConfig != null && systemConfig.HasAkontoCalculation != null && (bool)systemConfig.HasAkontoCalculation)
            {
                var sumEXVatVal = invoiceItem.Qty * invoiceItem.Base_Price;
                invoiceItem.Sum_Ex_Vat = sumEXVatVal;
                invoiceItem.Price = sumEXVatVal * (1 + (vatVal / 100));

                invoiceItem.DB = 0;// Akonto does not add any DB in itself.  // sumEXVatVal - invoiceItem.Cost;
                invoiceItem.DG = 0;
                if (sumEXVatVal > 0)
                {
                    invoiceItem.DG = (invoiceItem.DB * 100) / sumEXVatVal;
                }

                var sumExtVatVal = invoiceItem.Sum_Ex_Vat ?? 0;
                decimal totalSum = sumExtVatVal;
                decimal mva = (sumExtVatVal * vatVal / 100);

                decimal grandTotal = Math.Round(totalSum + mva, 0, MidpointRounding.AwayFromZero);
                invoice.Grand_Total = grandTotal;
                invoice = await _invoiceRepository.Update(invoice);
            }
            await _invoiceItemRepository.Add(invoiceItem);

            //add history
            await AddInvoiceHistory(invoice, new List<InvoiceItem> { invoiceItem });

            return invoice;
        }

        private async Task<(InvoiceItem deductibleItem, List<InvoiceItem> vatLines)> BuildInsuranceInvoiceItems(
            CreateInsuranceInvoiceRequest request,
            int invoiceId,
            int defaultUnitId,
            string defaultUnitName,
            string deductibleDescription,
            bool negativeQty = false,
            bool includeTransferLine = false)
        {
            decimal qtySign = negativeQty ? -1m : 1m;

            InvoiceItem deductibleItem = null;
            if (request.Deductible != 0)
            {
                decimal deductible = Math.Round(request.Deductible, 2, MidpointRounding.AwayFromZero);
                deductibleItem = new InvoiceItem();
                deductibleItem.Invoice_Id = invoiceId;
                deductibleItem.Order_Index = 0;
                deductibleItem.Description = deductibleDescription;
                deductibleItem.Qty = qtySign;
                deductibleItem.Entered_Qty = qtySign;
                deductibleItem.Cost = 0;
                deductibleItem.Net_Price = 0;
                deductibleItem.Base_Price = deductible;
                deductibleItem.Vat = 0;
                deductibleItem.Unit_Id = defaultUnitId;
                deductibleItem.ProductUnitName = defaultUnitName;
                decimal deductibleSumExVat = (deductibleItem.Qty ?? 0) * (deductibleItem.Base_Price ?? 0);
                deductibleItem.Sum_Ex_Vat = deductibleSumExVat;
                deductibleItem.Price = deductibleSumExVat * (1 + ((deductibleItem.Vat ?? 0) / 100m));
                deductibleItem.DB = 0;
                deductibleItem.DG = 0;
            }

            // Build VAT grouping lines: all OrderOverview records for the order, grouped by VAT rate
            var vatLines = new List<InvoiceItem>();
            var orderOverviewsRecords = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == request.OrderId);
            var orderOverviews = await getOrderLinesToInvoice(request.OrderId, orderOverviewsRecords, null);
            if (orderOverviews != null && orderOverviews.Any())
            {
                var vatGroups = orderOverviews
                    .GroupBy(x => x.Vat ?? 0)
                    .OrderBy(g => g.Key);

                int orderIndex = 2;
                foreach (var group in vatGroups)
                {
                    decimal vatRate = group.Key;
                    decimal sumExVat = group.Sum(x => x.Sum_Ex_Vat ?? 0);

                    InvoiceItem vatLineItem = new InvoiceItem();
                    vatLineItem.Invoice_Id = invoiceId;
                    vatLineItem.Order_Index = orderIndex++;
                    vatLineItem.Description = $"Mva {vatRate}% overført fra selskap";
                    vatLineItem.Qty = qtySign;
                    vatLineItem.Entered_Qty = qtySign;
                    vatLineItem.Cost = 0;
                    vatLineItem.Net_Price = 0;
                    vatLineItem.Base_Price = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);
                    vatLineItem.Vat = vatRate;
                    vatLineItem.Unit_Id = defaultUnitId;
                    vatLineItem.ProductUnitName = defaultUnitName;
                    decimal lineSum = (vatLineItem.Qty ?? 0) * (vatLineItem.Base_Price ?? 0);
                    vatLineItem.Sum_Ex_Vat = lineSum;
                    vatLineItem.Price = lineSum * (1 + (vatRate / 100m));
                    vatLineItem.DB = 0;
                    vatLineItem.DG = 0;

                    vatLines.Add(vatLineItem);
                }
            }

            if (includeTransferLine && orderOverviews != null && orderOverviews.Any())
            {
                decimal totalSumExVat = orderOverviews.Sum(x => x.Sum_Ex_Vat ?? 0);

                InvoiceItem transferItem = new InvoiceItem();
                transferItem.Invoice_Id = invoiceId;
                transferItem.Order_Index = vatLines.Count + 2;
                transferItem.Description = "Grunnlag mva overført fra selskap";
                transferItem.Qty = -1m;
                transferItem.Entered_Qty = -1m;
                transferItem.Cost = 0;
                transferItem.Net_Price = 0;
                transferItem.Base_Price = Math.Round(totalSumExVat, 2, MidpointRounding.AwayFromZero);
                transferItem.Vat = 0;
                transferItem.Unit_Id = defaultUnitId;
                transferItem.ProductUnitName = defaultUnitName;
                decimal transferLineSum = (transferItem.Qty ?? 0) * (transferItem.Base_Price ?? 0);
                transferItem.Sum_Ex_Vat = transferLineSum;
                transferItem.Price = transferLineSum;
                transferItem.DB = 0;
                transferItem.DG = 0;

                vatLines.Add(transferItem);
            }

            return (deductibleItem, vatLines);
        }

        private async Task validateVatAndSaleAccounts()
        {
            var allProductTaxes = (await _productTaxRepository.GetAll()).ToList();

            // There must be at least one product tax with 0% for the deductible line
            if (!allProductTaxes.Any(x => x.Percentage == 0))
            {
                throw new Exception("Insurance invoice setup error: No product tax record with 0% VAT found. Please add a 0% VAT tax in the system settings.");
            }

            var insuranceSaleAccounts = (await _salesAccountRepository.GetMultiple(x => x.Is_Default_For_Insurance_Deductible == true)).ToList();

            // For each distinct VAT percentage, at least one matching sale account must exist
            var distinctPercentages = allProductTaxes.Select(x => x.Percentage).Distinct();
            foreach (var percentage in distinctPercentages)
            {
                var taxIdsForPercentage = allProductTaxes
                    .Where(x => x.Percentage == percentage)
                    .Select(x => x.Id)
                    .ToHashSet();
                var hasMatch = insuranceSaleAccounts.Any(x => x.VatId != null && taxIdsForPercentage.Contains(x.VatId.Value));
                if (!hasMatch)
                {
                    throw new Exception($"Insurance invoice setup error: No sale account with 'Default for Insurance Deductible' flag found for VAT rate {percentage}%. Please configure one in Sales Accounts settings.");
                }
            }
        }

        public async Task<InvoiceAndInvoiceItems> CreateInsuranceCustomerInvoice(CreateInsuranceInvoiceRequest request, bool onlyPreview = false)
        {
            var order = await _orderRepository.GetById(request.OrderId);
            if (order == null)
            {
                return new InvoiceAndInvoiceItems { Invoice = new Invoice(), InvoiceItems = new List<InvoiceItem>() };
            }

            // Validate VAT tax records and insurance sale account configuration upfront (runs during preview too)
            await validateVatAndSaleAccounts();

            var deductibleTranslation = await _translationRepository.GetSingle(x => x.Key == "deductible" && x.SectionKey == "invoice");
            var defaultUnitObj = await _unitsRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            int defaultUnitId = defaultUnitObj?.Id ?? 0;
            string defaultUnitName = defaultUnitObj?.Name ?? string.Empty;
            string deductibleDescription = "Egenandel";

            var (deductibleItem, vatGroupLines) = await BuildInsuranceInvoiceItems(
                request, 0,
                defaultUnitId, defaultUnitName,
                deductibleDescription,
                negativeQty: false,
                includeTransferLine: true);

            var allItems = vatGroupLines.ToList();
            if (deductibleItem != null)
                allItems.Insert(0, deductibleItem);

            if (onlyPreview)
            {
                // Build a virtual invoice without persisting anything
                var virtualInvoice = await constructNewInvoiceObj(order, false);
                decimal previewTotalSum = allItems.Sum(x => x.Sum_Ex_Vat ?? 0);
                decimal previewMva = allItems.Sum(x => (x.Sum_Ex_Vat ?? 0) * (x.Vat ?? 0) / 100m);
                virtualInvoice.Total_Sum = previewTotalSum;
                virtualInvoice.Grand_Total = Math.Round(previewTotalSum + previewMva, 0, MidpointRounding.AwayFromZero);
                return new InvoiceAndInvoiceItems { Invoice = virtualInvoice, InvoiceItems = allItems };
            }

            //RIGHT BEFORE ADDING NEW ROWS, SET ALL EXISTING ROWS TO 0 VAT% (take and keep this and update values after invoice creation)
            var existingOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == order.Id && (x.Invoice_Id == null || x.Invoice_Id == 0));

            // Pre-load product taxes and insurance deductible sale accounts for SaleAccountId resolution
            var allProductTaxes = (await _productTaxRepository.GetAll()).ToList();
            var insuranceSaleAccounts = (await _salesAccountRepository.GetMultiple(x => x.Is_Default_For_Insurance_Deductible == true)).ToList();

            int? ResolveInsuranceSaleAccountId(decimal vatPercentage)
            {
                var matchingTaxIds = allProductTaxes
                    .Where(x => x.Percentage == vatPercentage)
                    .Select(x => x.Id)
                    .ToHashSet();
                if (matchingTaxIds.Count == 0) return null;
                return insuranceSaleAccounts.FirstOrDefault(x => x.VatId != null && matchingTaxIds.Contains(x.VatId.Value))?.Id;
            }

            // Save the deductible as a negative OrderProduct/OrderOverview for the insurance company's invoice.
            // It is NOT included in savedOrderOverviewIds so it won't appear on this customer invoice.
            if (deductibleItem != null)
            {
                decimal negDeductibleQty = -(deductibleItem.Qty ?? 0);
                await _orderOverviewServices.AddOrUpdateForInsurance(new List<OrderProduct>
                {
                    new OrderProduct
                    {
                        OrderId = request.OrderId,
                        Product_Text = "Egenandel belastet kunde",
                        Qty = negDeductibleQty,
                        Price = deductibleItem.Base_Price ?? 0,
                        Cost = 0,
                        Vat = deductibleItem.Vat ?? 0,
                        Unit_Id = deductibleItem.Unit_Id,
                        SaleAccountId = ResolveInsuranceSaleAccountId(deductibleItem.Vat ?? 0),
                    }
                });
            }

            // Save all customer invoice items as OrderProduct + OrderOverview records
            var insuranceOrderProducts = allItems.Select(item => new OrderProduct
            {
                OrderId = request.OrderId,
                Product_Text = item.Description,
                Qty = item.Qty ?? 0,
                Price = item.Base_Price ?? 0,
                Cost = 0,
                Vat = item.Vat ?? 0,
                Unit_Id = item.Unit_Id,
                SaleAccountId = ResolveInsuranceSaleAccountId(item.Vat ?? 0),
            }).ToList();

            var savedOrderOverviews = await _orderOverviewServices.AddOrUpdateForInsurance(insuranceOrderProducts);
            var savedOrderOverviewIds = savedOrderOverviews.Select(x => x.Id).ToList();

            // Create the invoice via the standard pathway using the saved OrderOverview IDs
            var invoice = await CreateInvoiceFromOrderOverview(request.OrderId, false, savedOrderOverviewIds, false);

            // SET ALL EXISTING ROWS TO 0 VAT%
            if (existingOrderOverviews != null && existingOrderOverviews.Count() > 0)
            {
                foreach (var orderOverviewObj in existingOrderOverviews)
                {
                    var orderOverview = CommonHelper.Clone(orderOverviewObj);
                    orderOverview.Vat = 0;
                    orderOverview.Modified_By = _authServices != null ? _authServices.GetUserId() : -1;
                    orderOverview.Modified_On = DateTime.Now;
                    orderOverview.SaleAccountId = ResolveInsuranceSaleAccountId(orderOverview.Vat ?? 0);
                    orderOverview = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverview);
                    await _orderOverviewRepository.Update(orderOverview);
                }
            }

            return new InvoiceAndInvoiceItems { Invoice = invoice, InvoiceItems = allItems };
        }

        public async Task<string> GetInvoiceSenderEmail(string locale, SmtpConfiguration _smtpConfiguration)
        {
            string fromAddress = _smtpConfiguration.From;
            var settingObj = await _invoiceSettingRepository.GetSingle(x => x.Id != 0);
            if (settingObj != null)
            {
                string senderName = null;
                if (string.IsNullOrEmpty(locale))
                {
                    locale = "No";
                }
                if (locale.ToLower() == "no")
                {
                    fromAddress = settingObj.From_Email;
                    senderName = settingObj.Sender_Name;
                    if (string.IsNullOrEmpty(fromAddress) || string.IsNullOrWhiteSpace(fromAddress))
                    {
                        throw new Exception("Sender Email address is missing in 'Nowergian' invoice settings!");
                    }
                }
                else
                {
                    fromAddress = settingObj.From_Email_English;
                    senderName = settingObj.Sender_Name_English;
                    if (string.IsNullOrEmpty(fromAddress) || string.IsNullOrWhiteSpace(fromAddress))
                    {
                        throw new Exception("Sender Email address is missing in 'English' invoice settings!");
                    }
                }

                if (string.IsNullOrEmpty(fromAddress) || string.IsNullOrWhiteSpace(fromAddress))
                {
                    throw new Exception("Sender Email address is missing! Please configure it in invoice settings.");
                }
                if (!string.IsNullOrEmpty(senderName) && !string.IsNullOrWhiteSpace(senderName))
                {
                    fromAddress = $"{senderName} <{fromAddress}>";
                }
            }
            return fromAddress;
        }

        public async Task<string> ExportToUni(List<int> invoiceIds)
        {
            string filePath = string.Empty;
            List<InvoiceUniCustomerInfo> invoiceUniCustomerInfos = new List<InvoiceUniCustomerInfo>();
            List<InvoiceUniInvoiceInfo> invoiceUniInvoiceInfos = new List<InvoiceUniInvoiceInfo>();
            List<InvoiceUniLine> invoiceUniLines = new List<InvoiceUniLine>();
            var productTaxes = await _productTaxRepository.GetAll();
            var products = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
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
                        var taxObj = productTaxes.FirstOrDefault(x => x.Percentage == item.Vat);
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

        public async Task<string> GenerateExcelReport(IEnumerable<InvoiceReportPaginationModel> records)
        {
            string reportName = "Faktura_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var allUsers = await _usersRepository.GetAll();

            var systemConfigObj = await _systemConfigurationRepository.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule ? true : false;

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    try
                    {
                        var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                        if (System.IO.File.Exists(imagePath))
                        {
                            var fileInfo = new FileInfo(imagePath);
                            Image img = Image.FromFile(imagePath);

                            decimal height = 100;
                            decimal width = (img.Width / img.Height) * height;
                            ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                            pic.AdjustPositionAndSize();
                            pic.SetPosition(1, 1);
                            pic.SetSize((int)width, (int)height);
                            row = 5;
                        }
                    }
                    catch (Exception ex)
                    {
                        row = 0;
                    }
                }

                string draftTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.draft", lang, translations);
                string downloadTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.download", lang, translations);
                string emailTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);

                string invoiceTranslationText = TranslationHelper.GetTextByTranslationKey("message.customer.invoice", lang, translations);
                string creditNoteTranslationText = TranslationHelper.GetTextByTranslationKey("message.invoice.creditNote", lang, translations);
                string avaliaPrint = "Print";

                row++;
                var columnIndex = 0;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.period", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.projectLeader", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.responsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.orderType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.invoiceTo", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey(havingProjectModule ? "message.common.order" : "message.layout.project", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoicedDate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.duedate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "NOK " + TranslationHelper.GetTextByTranslationKey("message.reports.exVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DB (NOK)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.currency", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DG%";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.totalExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DB";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.ourReference", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.yourReference", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Number != null && item.Number > 0 ? item.Number.ToString() : $"({draftTypeTranslationText})";

                    columnIndex += 1;
                    string invoicePeriod = string.Empty;
                    if (item.Invoice_Date != null)
                    {
                        invoicePeriod = $"{item.Invoice_Date.Value.ToString("yyyy/MM")}";
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = invoicePeriod;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProjectLead_Name;

                    columnIndex += 1;
                    string responsibleName = string.Empty;
                    if (item.Order_Responsible_Id != null)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Id == item.Order_Responsible_Id);
                        if (userObj != null)
                        {
                            responsibleName = userObj.Name;
                        }
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = responsibleName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Department_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Type_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CustomerName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderCustomerName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentSerialNumbers;

                    string typeText = string.Empty;
                    if (item.Type == 1) typeText = invoiceTranslationText;
                    else if (item.Type == 2) typeText = creditNoteTranslationText;
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = typeText;

                    columnIndex += 1;
                    var orderValues = new List<string>() { (item.Order_Number > 0 ? item.Order_Number.ToString() : string.Empty), item.Order_Name };
                    var orderValuesString = string.Join(" - ", orderValues.Where(x => !string.IsNullOrEmpty(x)).Select(x => x.ToString()));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = orderValuesString;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Invoice_Date != null ? item.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Due_Date != null ? item.Due_Date.Value.ToString("dd.MM.yyyy") : string.Empty;


                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.Total_Sum_Nok != null)
                        {
                            value = Math.Round(item.Total_Sum_Nok ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.DG_Sum_Nok != null)
                        {
                            value = Math.Round(item.DG_Sum_Nok ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Currency;

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.DG_Percentage != null)
                        {
                            value = Math.Round(item.DG_Percentage ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.Total_Sum != null)
                        {
                            value = Math.Round(item.Total_Sum ?? 0, 2, MidpointRounding.AwayFromZero);
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.DG_Sum != null)
                        {
                            value = Math.Round(item.DG_Sum ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    string statusText = string.Empty;
                    switch (item.Completion_Type)
                    {
                        case Constants.INVOICE_COMPLETION_TYPE_DRAFT:
                            statusText = draftTypeTranslationText;
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD:
                            statusText = downloadTypeTranslationText;
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF:
                            statusText = "EHF";
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND:
                            statusText = emailTypeTranslationText;
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_AVALIA_PRINT_SERVICE:
                            statusText = avaliaPrint;
                            break;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = statusText; // completion type

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OurReferenceName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Your_Reference;
                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;


                worksheet.Cells[$"N{row}"].Value = records.Sum(x => x.Total_Sum_Nok ?? 0);
                worksheet.Cells[$"N{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"O{row}"].Value = records.Sum(x => x.DG_Sum_Nok ?? 0);
                worksheet.Cells[$"O{row}"].Style.Numberformat.Format = "# ###.00";

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }

        public async Task<string> GenerateExcelReportPerInvoiceRow(IEnumerable<InvoiceReportModelPerInvoiceRow> records)
        {
            string reportName = "Faktura_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var allUsers = await _usersRepository.GetAll();

            var systemConfigObj = await _systemConfigurationRepository.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule ? true : false;

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                string draftTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.draft", lang, translations);
                string downloadTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.common.download", lang, translations);
                string emailTypeTranslationText = TranslationHelper.GetTextByTranslationKey("message.customer.email", lang, translations);

                string invoiceTranslationText = TranslationHelper.GetTextByTranslationKey("message.customer.invoice", lang, translations);
                string creditNoteTranslationText = TranslationHelper.GetTextByTranslationKey("message.invoice.creditNote", lang, translations);

                row++;
                var columnIndex = 0;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.period", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.projectLeader", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.responsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.orderType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.invoiceTo", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey(havingProjectModule ? "message.common.order" : "message.layout.project", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoicedDate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.duedate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.offerReport.productNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.offerReport.productName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productQty", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productSumExVat", lang, translations) + " (NOK)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productSumIncVat", lang, translations) + " (NOK)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DB (NOK)";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.currency", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productSumExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productSumIncVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.productSalesAccount", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DG%";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DB";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Number != null && item.Number > 0 ? item.Number.ToString() : $"({draftTypeTranslationText})";

                    columnIndex += 1;
                    string invoicePeriod = string.Empty;
                    if (item.Invoice_Date != null)
                    {
                        invoicePeriod = $"{item.Invoice_Date.Value.ToString("yyyy/MM")}";
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = invoicePeriod;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProjectLead_Name;

                    columnIndex += 1;
                    string responsibleName = string.Empty;
                    if (item.Order_Responsible_Id != null)
                    {
                        var userObj = allUsers.FirstOrDefault(x => x.Id == item.Order_Responsible_Id);
                        if (userObj != null)
                        {
                            responsibleName = userObj.Name;
                        }
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = responsibleName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Department_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Type_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.CustomerName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderCustomerName;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentSerialNumbers;

                    string typeText = string.Empty;
                    if (item.Type == 1) typeText = invoiceTranslationText;
                    else if (item.Type == 2) typeText = creditNoteTranslationText;
                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = typeText;

                    columnIndex += 1;
                    var orderValues = new List<string>() { (item.Order_Number > 0 ? item.Order_Number.ToString() : string.Empty), item.Order_Name };
                    var orderValuesString = string.Join(" - ", orderValues.Where(x => !string.IsNullOrEmpty(x)).Select(x => x.ToString()));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = orderValuesString;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Invoice_Date != null ? item.Invoice_Date.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Due_Date != null ? item.Due_Date.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Number;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Qty;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Sum_Ex_Vat_Nok;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";


                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Sum_Inc_Vat_Nok;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.DG_Sum_Nok;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Currency;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Sum_Ex_Vat;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Sum_Inc_Vat;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Product_Sales_Account;

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.DG_Percentage != null)
                        {
                            value = Math.Round(item.DG_Percentage ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        decimal? value = null;
                        if (item.DG_Sum != null)
                        {
                            value = Math.Round(item.DG_Sum ?? 0, 2, MidpointRounding.AwayFromZero);
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    string statusText = string.Empty;
                    switch (item.Completion_Type)
                    {
                        case Constants.INVOICE_COMPLETION_TYPE_DRAFT:
                            statusText = draftTypeTranslationText;
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_DOWNLOAD:
                            statusText = downloadTypeTranslationText;
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_EHF:
                            statusText = "EHF";
                            break;
                        case Constants.INVOICE_COMPLETION_TYPE_SAVE_AND_SEND:
                            statusText = emailTypeTranslationText;
                            break;
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = statusText; // completion type
                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;

                worksheet.Cells[$"Q{row}"].Value = records.Sum(x => x.Product_Sum_Ex_Vat_Nok ?? 0);
                worksheet.Cells[$"Q{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"R{row}"].Value = records.Sum(x => x.Product_Sum_Inc_Vat_Nok ?? 0);
                worksheet.Cells[$"R{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"S{row}"].Value = records.Sum(x => x.DG_Sum_Nok ?? 0);
                worksheet.Cells[$"S{row}"].Style.Numberformat.Format = "# ###.00";
                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }

        public async Task<string> GenerateExcelReserveReport(IEnumerable<InvoiceReserveModel> records)
        {
            string reportName = "Faktura_reserve_rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();

            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingsRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            var systemConfigObj = await _systemConfigurationRepository.GetSingle(x => x.Id > 0);
            var havingProjectModule = systemConfigObj != null && systemConfigObj.HasProjectModule != null && (bool)systemConfigObj.HasProjectModule ? true : false;

            var allStatus = await _orderStatusListRepository.GetAll();

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                row++;
                var columnIndex = 0;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.orderDepartment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.projectLeader", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.orderName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.productionOrder.orderStatus", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.currentStatus", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.costHours", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.costMaterials", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.costTotal", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invResWithMargin", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.saleTotalExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoicedExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.akontoExVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.orderOverview.fixedPrice", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.invoiceReserve", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.DB", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.DG", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Number > 0 ? item.Number.ToString() : string.Empty;
                    columnIndex += 1;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderDepartment;
                    columnIndex += 1;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProjectLeader;
                    columnIndex += 1;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer;
                    columnIndex += 1;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Name;
                    columnIndex += 1;
                    
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Order_Type;
                    columnIndex += 1;
                    
                    var orderStatus = item.OrderStatus ?? 0;
                    var orderStatusName = string.Empty;
                    if (orderStatus > 0)
                    {
                        var statusObj = allStatus.FirstOrDefault(x => x.Status == orderStatus);
                        if (statusObj != null && !string.IsNullOrEmpty(statusObj.Name))
                        {
                            if (statusObj.IsInternal == true)
                            {
                                orderStatusName = TranslationHelper.GetTextByTranslationKey($"message.orderStatus.{statusObj.Name}", lang, translations);
                            } 
                            else
                            {
                                orderStatusName = statusObj.Name ?? string.Empty;
                            }
                        }
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = orderStatusName;
                    columnIndex += 1;
                    
                    var currentStatus = Convert.ToInt32(item.CurrentStatus);
                    var currentStatusName = string.Empty;
                    if (currentStatus > 0)
                    {
                        var statusObj = allStatus.FirstOrDefault(x => x.Status == currentStatus);
                        if (statusObj != null && !string.IsNullOrEmpty(statusObj.Name))
                        {
                            if (statusObj.IsInternal == true)
                            {
                                currentStatusName = TranslationHelper.GetTextByTranslationKey($"message.orderStatus.{statusObj.Name}", lang, translations);
                            }
                            else
                            {
                                currentStatusName = statusObj.Name ?? string.Empty;
                            }
                        }
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentStatusName;
                    columnIndex += 1;
                    
                    {
                        var value = Math.Round(item.Cost_Hours ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Cost_Materials ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Cost_Total ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Invoice_Reserve_W_Margin ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Sales_Total_Ex_VAT ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Invoiced_Ex_VAT ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Akonto_Ex_VAT ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Fixed_Price ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Invoice_Reserve ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.DB ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.DG ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.DG_Percentage ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                }

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }

        private string prepareUniCsv(List<InvoiceUniCustomerInfo> customerInfos,
            List<InvoiceUniInvoiceInfo> invoiceInfos,
            List<InvoiceUniLine> invoiceUniLines)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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

        public async Task ClearRentalInvoiceIssuesOnSucessfulInvoiceCreation(int orderId)
        {
            var rentalIssues = await _rentalInvoiceIssueRepository.GetMultiple(x => x.OrderId == orderId);
            if (rentalIssues != null && rentalIssues.Count() > 0)
            {
                foreach (var issue in rentalIssues)
                {
                    await _rentalInvoiceIssueRepository.Delete(issue);
                }
            }
        }

        public async Task CheckIfRentalLinesAreInvoicedOrCreditedAndUpdateTheRentalApprovalRecordAccordingly(Invoice invoice)
        {
            if (invoice.Status == Constants.INVOICE_STATUS_COMPLETED)
            {
                int invoiceIdToReadOrderLines = invoice.Id;
                if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE && invoice.Invoice_Ref != null)
                {
                    invoiceIdToReadOrderLines = invoice.Invoice_Ref ?? 0;
                }
                //read orderoverviews with invoiceid and check if any has rentalequipmentid set, if yes take the uninvoiced rentalapprovals and set them as invoiced
                var orderOverviews = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithQtyAndCostAndSumExVatWithRentalId>(x => x.Invoice_Id == invoiceIdToReadOrderLines && x.EquipmentRentalId != null);
                if (orderOverviews != null && orderOverviews.Count() > 0)
                {
                    var rentalEquipmentIds = orderOverviews.Select(x => x.EquipmentRentalId).Distinct().ToList();
                    if (rentalEquipmentIds != null && rentalEquipmentIds.Count() > 0)
                    {
                        if (invoice.Type == Constants.INVOICE_TYPE_INVOICE)
                        {
                            var rentalApprovals = await _rentalApprovalRepository.GetMultiple(x => rentalEquipmentIds.Contains(x.OrderRentalEquipmentId)
                                                                && (x.IsInvoiced == null || x.IsInvoiced == false));
                            foreach (var approval in rentalApprovals)
                            {
                                approval.IsApproved = true;
                                approval.ApprovedBy = invoice.Modified_By ?? 0;
                                approval.ApprovedOn = DateTime.Now;
                                approval.IsInvoiced = true;

                                await _rentalApprovalRepository.Update(approval);

                                //update the rental equipment
                                var rentalEquipments = await _orderRentalEquipmentRepository.GetMultiple(x => rentalEquipmentIds.Contains(x.Id));
                                foreach (var rentalEquipment in rentalEquipments)
                                {
                                    rentalEquipment.IsInvoiced = true;
                                    await _orderRentalEquipmentRepository.Update(rentalEquipment);
                                }

                                //update the rental products
                                var rentalProductIds = orderOverviews.Where(x => x.EquipmentRentalProductId != null).Select(x => x.EquipmentRentalProductId).Distinct().ToList();
                                if(rentalProductIds != null && rentalProductIds.Count() > 0)
                                {
                                    var rentalProducts = await _orderRentalEquipmentProductRepository.GetMultiple(x => rentalProductIds.Contains(x.Id));
                                    foreach (var rentalProduct in rentalProducts)
                                    {
                                        rentalProduct.IsInvoiced = true;
                                        rentalProduct.InvoicedDate = invoice.Invoice_Date;
                                        await _orderRentalEquipmentProductRepository.Update(rentalProduct);
                                    }
                                }
                            }
                        }
                        else if (invoice.Type == Constants.INVOICE_TYPE_CREDITNOTE)
                        {
                            var rentalApprovals = await _rentalApprovalRepository.GetMultiple(x => rentalEquipmentIds.Contains(x.OrderRentalEquipmentId));
                            if (rentalApprovals.Any(x => x.IsInvoiced == null || x.IsInvoiced == false))
                            {
                                return;//allready uninvoiced rental lines exists, so nothing to do here
                            }
                            else
                            {
                                var lastApprovedRecord = rentalApprovals.OrderByDescending(x => x.Id).FirstOrDefault();
                                if (lastApprovedRecord != null)
                                {
                                    lastApprovedRecord.IsApproved = false;
                                    lastApprovedRecord.ApprovedBy = null;
                                    lastApprovedRecord.ApprovedOn = null;
                                    lastApprovedRecord.IsInvoiced = false;

                                    await _rentalApprovalRepository.Update(lastApprovedRecord);

                                    //update the rental equipment
                                    var rentalEquipments = await _orderRentalEquipmentRepository.GetMultiple(x => rentalEquipmentIds.Contains(x.Id));
                                    foreach (var rentalEquipment in rentalEquipments)
                                    {
                                        rentalEquipment.IsInvoiced = false;
                                        await _orderRentalEquipmentRepository.Update(rentalEquipment);
                                    }

                                    //update the rental products
                                    var rentalProductIds = orderOverviews.Where(x => x.EquipmentRentalProductId != null).Select(x => x.EquipmentRentalProductId).Distinct().ToList();
                                    if (rentalProductIds != null && rentalProductIds.Count() > 0)
                                    {
                                        var rentalProducts = await _orderRentalEquipmentProductRepository.GetMultiple(x => rentalProductIds.Contains(x.Id));
                                        foreach (var rentalProduct in rentalProducts)
                                        {
                                            rentalProduct.IsInvoiced = false;
                                            rentalProduct.InvoicedDate = null;
                                            await _orderRentalEquipmentProductRepository.Update(rentalProduct);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
        }

        public async Task<string> ExportInvoicesAsExcel(MultipleIntIds ids)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Fakturaer_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (ids != null)
            {
                var invoices = await _invoiceRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (invoices != null && invoices.Count() > 0)
                {
                    var allOrders = await _orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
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
                        worksheet.Cells[$"I{row}"].Value = "Sum w/MVA";
                        worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"J{row}"].Value = "DG%";
                        worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"K{row}"].Value = "DB";
                        worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"L{row}"].Value = "Status";
                        worksheet.Cells[$"L{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"M{row}"].Value = "Deres ref";
                        worksheet.Cells[$"M{row}"].Style.Font.Bold = true;
                        worksheet.Cells[$"N{row}"].Value = "Ref";
                        worksheet.Cells[$"N{row}"].Style.Font.Bold = true;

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
                            worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Cells[$"I{row}"].Value = invoice.Grand_Total == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)invoice.Grand_Total);
                            worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Cells[$"J{row}"].Value = invoice.DG_Percentage == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)invoice.DG_Percentage);
                            worksheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                            worksheet.Cells[$"K{row}"].Value = invoice.DG_Sum == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)invoice.DG_Sum);
                            worksheet.Cells[$"K{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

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

                            worksheet.Cells[$"L{row}"].Value = completionType;

                            worksheet.Cells[$"M{row}"].Value = invoice.Your_Contact;
                            worksheet.Cells[$"N{row}"].Value = invoice.ReferenceComment;
                        }
                        row++;

                        worksheet.Cells[$"G{row}"].Value = "Total";
                        worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                        var sumUVat = invoices.Sum(x => x.Total_Sum);
                        var sumWVat = invoices.Sum(x => x.Grand_Total);
                        worksheet.Cells[$"H{row}"].Value = sumUVat == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)sumUVat);
                        worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                        worksheet.Cells[$"I{row}"].Value = sumWVat == null ? string.Empty : CommonHelper.FormatNumberToNorwegianFormat((double)sumWVat);
                        worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                        for (int i = 1; i <= 14; i++)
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
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
                        if (!string.IsNullOrEmpty(invoiceFolderPath))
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

        public static bool IsValidPhoneNumber(string input)
        {
            // Accepts formats like +474712345678
            string pattern = @"^\+\d{6,}$";
            return Regex.IsMatch(input, pattern);
        }

        public static bool IsValidPostal(string input)
        {
            string pattern = @"^\d+$";
            return Regex.IsMatch(input, pattern);
        }
    }
}
