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
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        public InvoiceServices(IDBRepository<Invoice> invoiceRepository,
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
            IMapper mapper,
            IConfiguration configuration
           )
        {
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
            _mapper = mapper;
            _configuration = configuration;
        }

        public Invoice CreateInvoiceFromOrderOverview(int order_id, bool include_hours_and_products)
        {
            include_hours_and_products = true;//#8455 always consider the hours and products
            if (!CanCreateInvoice(order_id))
            {
                throw new Exception("No items found to create invoice.");
            }

            Invoice invoice = new Invoice();
            try
            {
                var order = _orderRepository.GetSingle(x => x.Id == order_id);
                if (order == null)
                {
                    return invoice;
                }
                invoice.Order_Id = order_id;
                invoice.Your_Reference = order.Your_Reference;
                invoice.Type = Constants.INVOICE_TYPE_INVOICE;
                invoice.Invoice_Date = DateTime.Now;
                invoice.Status = Constants.INVOICE_STATUS_DRAFT;
                invoice.Comments = order.Description;
                invoice.Tasks_Performed = order.Tasks_Performed;
                var orderPaymentTerm = order.Payment_Term ?? 0;

                var customerObj = _companyRepository.GetSingle(x => x.Id == order.CustomerId);
                if (customerObj != null)
                {
                    if (customerObj.Company_Id != null && customerObj.Company_Id != 0)
                    {
                        customerObj = _companyRepository.GetSingle(x => x.Id == customerObj.Company_Id);
                    }
                    invoice.Customer_Id = customerObj.Id;
                }
                int? defaultPaymentTerms = orderPaymentTerm != 0 ? orderPaymentTerm : (customerObj.PaymentTerm ?? 0);
                invoice.Payment_Term = defaultPaymentTerms;
                invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms ?? 0);

                if (order.Contact_Id != null)
                {
                    var contactObj = _contactsRepository.GetSingle(x => x.Id == order.Contact_Id);
                    if (contactObj != null)
                    {
                        invoice.Your_Contact = $"{contactObj.FirstName} {contactObj.LastName}";
                    }
                }

                if (customerObj == null)
                {
                    customerObj = new Customer();
                }

                invoice.Modified_On = DateTime.Now;

                invoice = _invoiceRepository.Add(invoice);
                decimal totalSum = 0;
                decimal mva = 0;

                List<InvoiceItem> invoiceItems = new List<InvoiceItem>();

                //add akonto rows

                //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
                //have been used already
                var normalInvoices = _invoiceRepository.GetMultiple(x => x.Id != invoice.Id && x.Order_Id == order_id
                && x.Type == Constants.INVOICE_TYPE_INVOICE
                && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
                && (x.Is_Akonto == null || !(bool)x.Is_Akonto));

                if (normalInvoices == null || normalInvoices.Count == 0)
                {
                    var akontoInvoices = _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
                && x.Type == Constants.INVOICE_TYPE_INVOICE
                && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
                && x.Is_Akonto != null && (bool)x.Is_Akonto);
                    var allInvoiceItems = _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                    foreach (var akontoInvoice in akontoInvoices)
                    {
                        var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                        foreach (var item in akontoRows)
                        {
                            InvoiceItem invoiceItem = new InvoiceItem();
                            invoiceItem.Is_Akonto = item.Is_Akonto;
                            invoiceItem.Invoice_Id = invoice.Id;
                            invoiceItem.Qty = item.Qty;
                            invoiceItem.Entered_Qty = invoiceItem.Qty;
                            invoiceItem.Description = item.Description;
                            invoiceItem.Number = item.Number;
                            invoiceItem.Comments = item.Comments;

                            invoiceItem.Discount = item.Discount;
                            invoiceItem.Unit_Id = item.Unit_Id;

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

                            invoiceItem = _invoiceItemRepository.Add(invoiceItem);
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
                    var orderHours = _hoursRepository.GetMultiple(x => x.Order_Id == order_id);
                    var orderProducts = _orderProductRepository.GetMultiple(x => x.OrderId == order_id);

                    var orderOverviews = _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                                                    && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                    && (x.Is_Excluded == null || !(bool)x.Is_Excluded)
                                                    ).OrderBy(x => x.Order_Index).ToList();

                    Dictionary<int, int> parentRows = new Dictionary<int, int>();

                    foreach (var item in orderOverviews)
                    {
                        var invoiceItem = _mapper.Map<InvoiceItem>(item);
                        invoiceItem.Qty = item.To_Invoice ?? 0;
                        invoiceItem.Is_Hour_Or_UsedProduct = true;
                        invoiceItem.Invoice_Id = invoice.Id;

                        //update the respective hour or product entry
                        if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                        {
                            var hourObj = orderHours.FirstOrDefault(x => x.Id == item.Entry_Id);
                            if (hourObj != null)
                            {
                                invoiceItem.Hour_Ref_Id = hourObj.Id;

                                hourObj.Invoice_Id = invoice.Id;
                                _hoursRepository.Update(hourObj);
                            }
                        }

                        if (item.Parent_Row != null && item.Parent_Row != 0)
                        {
                            if (parentRows.ContainsKey((int)item.Parent_Row))
                            {
                                invoiceItem.Parent_Row = parentRows[(int)item.Parent_Row];
                            }
                        }

                        invoiceItem = _invoiceItemRepository.Add(invoiceItem);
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
                                _orderProductRepository.Update(orderProductObj);
                            }
                        }

                        //update overview entry as invoiced
                        item.Invoice_Id = invoice.Id;
                        item.Invoice_Item_Id = invoiceItem.Id;
                        _orderOverviewRepository.Update(item);

                        invoiceItems.Add(invoiceItem);

                        decimal sumExtVatValue = invoiceItem.Sum_Ex_Vat ?? 0;
                        decimal vatVal = invoiceItem.Vat ?? 0;
                        totalSum = totalSum + sumExtVatValue;
                        mva = mva + (sumExtVatValue * vatVal / 100);
                    }
                }
                decimal grandTotal = CommonHelper.Truncate(totalSum + mva, 0);
                invoice.Grand_Total = grandTotal;
                invoice = _invoiceRepository.Update(invoice);

                //add history
                AddInvoiceHistory(invoice, invoiceItems);
                
            }
            catch(Exception ex)
            {
                releaseEntriesFromInvoiceOnCreationFailed(invoice);
                throw new Exception("Invoice creation failed due to following error :" + ex.Message);
            }

            return invoice;
        }

        private void releaseEntriesFromInvoiceOnCreationFailed(Invoice invoice)
        {
            if (invoice != null && invoice.Id != 0)
            {
                _invoiceRepository.Delete(invoice);

                _invoiceItemRepository.DeleteMultiple(x => x.Invoice_Id == invoice.Id);

                var invoiceHistoryObj = _invoiceHistoryRepository.GetSingle(x => x.Invoice_Id == invoice.Id);
                if(invoiceHistoryObj != null)
                {
                    _invoiceHistoryRepository.Delete(invoiceHistoryObj);
                    _invoiceItemHistoryRepository.DeleteMultiple(x => x.InvoiceHistory_Id == invoiceHistoryObj.Id);
                }

                int order_id = invoice.Order_Id;
                var orderHours = _hoursRepository.GetMultiple(x => x.Order_Id == order_id);
                var orderProducts = _orderProductRepository.GetMultiple(x => x.OrderId == order_id);
                var orderOverviews = _orderOverviewRepository.GetMultiple(x =>x.Invoice_Id == invoice.Id);

                foreach (var item in orderOverviews)
                {
                    //update the respective hour or product entry
                    if (item.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR)
                    {
                        var hourObj = orderHours.FirstOrDefault(x => x.Id == item.Entry_Id);
                        if (hourObj != null)
                        {
                            hourObj.Invoice_Id = null;
                            _hoursRepository.Update(hourObj);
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
                            _orderProductRepository.Update(orderProductObj);
                        }
                    }

                    //update overview entry as invoiced
                    item.Invoice_Id = null;
                    item.Invoice_Item_Id = null;
                    _orderOverviewRepository.Update(item);
                }
            }
        }

        public bool CanCreateInvoice(int order_id)
        {
            var orderOverviews = _orderOverviewRepository.GetMultiple(x => x.Order_Id == order_id
                                                && (x.Invoice_Id == null || x.Invoice_Id == 0)
                                                && (x.Is_Excluded == null || !(bool)x.Is_Excluded)
                                                ).OrderBy(x => x.Order_Index).ToList();
            if (orderOverviews != null && orderOverviews.Count > 0)
            {
                return true;
            }

            //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
            //have been used already
            var normalInvoices = _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
            && (x.Is_Akonto == null || !(bool)x.Is_Akonto));

            if (normalInvoices == null || normalInvoices.Count == 0)
            {
                var akontoInvoices = _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
            && x.Is_Akonto != null && (bool)x.Is_Akonto);
                var allInvoiceItems = _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                foreach (var akontoInvoice in akontoInvoices)
                {
                    var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                    if(akontoRows != null && akontoRows.Count() > 0)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        public Invoice CreateInvoiceFromOrder(int order_id, bool include_hours_and_products)
        {
            Invoice invoice = new Invoice();
            var order = _orderRepository.GetSingle(x => x.Id == order_id);
            if (order == null)
            {
                return invoice;
            }
            invoice.Order_Id = order_id;
            invoice.Your_Reference = order.Your_Reference;
            invoice.Type = Constants.INVOICE_TYPE_INVOICE;
            invoice.Invoice_Date = DateTime.Now;
            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
            int defaultPaymentTerms = 10;
            invoice.Payment_Term = defaultPaymentTerms;//10 days by default
            invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms);
            invoice.Comments = order.Description;
            invoice.Tasks_Performed = order.Tasks_Performed;
            var customerObj = _companyRepository.GetSingle(x => x.Id == order.CustomerId);
            if (customerObj != null)
            {
                if (customerObj.Company_Id != null)
                {
                    customerObj = _companyRepository.GetSingle(x => x.Id == customerObj.Company_Id);
                }
                invoice.Customer_Id = customerObj.Id;
            }
            if (order.Contact_Id != null)
            {
                var contactObj = _contactsRepository.GetSingle(x => x.Id == order.Contact_Id);
                if (contactObj != null)
                {
                    invoice.Your_Contact = $"{contactObj.FirstName} {contactObj.LastName}";
                }
            }

            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            invoice.Modified_On = DateTime.Now;

            invoice = _invoiceRepository.Add(invoice);
            decimal totalSum = 0;
            decimal mva = 0;

            List<InvoiceItem> invoiceItems = new List<InvoiceItem>();

            //add akonto rows

            //check if a normal invoice is created already, if yes dont consider the akonto rows, because those rows must
            //have been used already
            var normalInvoices = _invoiceRepository.GetMultiple(x => x.Id != invoice.Id && x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
            && (x.Is_Akonto == null || !(bool)x.Is_Akonto));

            if (normalInvoices == null || normalInvoices.Count == 0)
            {
                var akontoInvoices = _invoiceRepository.GetMultiple(x => x.Order_Id == order_id
            && x.Type == Constants.INVOICE_TYPE_INVOICE
            && (x.Has_CreditNote == null || !(bool)x.Has_CreditNote)
            && x.Is_Akonto != null && (bool)x.Is_Akonto);
                var allInvoiceItems = _invoiceItemRepository.GetMultiple(x => x.Is_Akonto != null && (bool)x.Is_Akonto);
                foreach (var akontoInvoice in akontoInvoices)
                {
                    var akontoRows = allInvoiceItems.Where(x => x.Invoice_Id == akontoInvoice.Id && x.Is_Akonto != null && (bool)x.Is_Akonto);
                    foreach (var item in akontoRows)
                    {
                        InvoiceItem invoiceItem = new InvoiceItem();
                        invoiceItem.Is_Akonto = item.Is_Akonto;
                        invoiceItem.Invoice_Id = invoice.Id;
                        invoiceItem.Qty = item.Qty;
                        invoiceItem.Entered_Qty = invoiceItem.Qty;
                        invoiceItem.Description = item.Description;
                        invoiceItem.Number = item.Number;
                        invoiceItem.Comments = item.Comments;

                        invoiceItem.Discount = item.Discount;
                        invoiceItem.Unit_Id = item.Unit_Id;

                        invoiceItem.Vat = item.Vat;
                        invoiceItem.Base_Price = item.Base_Price * -1;
                        invoiceItem.Net_Price = item.Net_Price ?? 0;

                        invoiceItem.Sum_Ex_Vat = item.Sum_Ex_Vat * -1;
                        invoiceItem.Price = item.Price * -1;
                        invoiceItem.Cost = item.Cost;
                        invoiceItem.DB = item.DB;//keeping it positive on request by Vitali #8298
                        invoiceItem.DG = 0;//keeping it 0 on request by Vitali #8298

                        invoiceItem = _invoiceItemRepository.Add(invoiceItem);
                        invoiceItems.Add(invoiceItem);
                        var sumExVAT = (invoiceItem.Sum_Ex_Vat != null ? (decimal)invoiceItem.Sum_Ex_Vat : 0);
                        totalSum = totalSum + sumExVAT;
                        mva = mva + (decimal)(sumExVAT * invoiceItem.Vat / 100);
                    }
                }
            }

            //add used products
            if (include_hours_and_products)
            {
                var usedProducts = _orderProductRepository.GetMultiple(x => x.OrderId == order_id && x.Invoice_Id == null);
                if (usedProducts != null && usedProducts.Count > 0)
                {
                    var allProducts = _productRepository.GetAll();
                    var productTaxes = _productTaxRepository.GetAll();
                    var allUnits = _unitsRepository.GetAll();
                    {
                        var productsWithIds = usedProducts.Where(x => x.ProductId != null && x.ProductId != 0).ToList();
                        var productIds = productsWithIds.Select(x => x.ProductId);
                        var currentProducts = allProducts.Where(x => productIds.Contains(x.Id)).OrderBy(x => x.Number);

                        foreach (var productObj in currentProducts)
                        {
                            var item = productsWithIds.Where(x => x.ProductId == productObj.Id);
                            var itemObj = item.FirstOrDefault();
                            int productId = productObj.Id;
                            InvoiceItem invoiceItem = new InvoiceItem();
                            invoiceItem.Is_Hour_Or_UsedProduct = true;
                            invoiceItem.Invoice_Id = invoice.Id;
                            invoiceItem.Qty = (decimal)item.Sum(x => x.Qty);
                            invoiceItem.Entered_Qty = invoiceItem.Qty;
                            if (customerObj.Supply_Discount_Rate != null)
                            {
                                invoiceItem.Discount = (decimal)customerObj.Supply_Discount_Rate;
                            }
                            else
                            {
                                invoiceItem.Discount = 0;
                            }

                            invoiceItem.Vat = 25;
                            invoiceItem.Base_Price = 0;
                            if (itemObj.Price != null)
                            {
                                invoiceItem.Base_Price = (decimal)itemObj.Price;
                            }
                            invoiceItem.Net_Price = 0;
                            if (itemObj.Cost != null)
                            {
                                invoiceItem.Net_Price = (decimal)itemObj.Cost;
                            }

                            invoiceItem.Product_Id = productObj.Id;
                            invoiceItem.Number = productObj.Number;
                            invoiceItem.Description = productObj.Name;

                            var taxObj = productTaxes.FirstOrDefault(x => x.Id == productObj.ProductTax_Id);
                            if (taxObj != null)
                            {
                                invoiceItem.Vat = (decimal)taxObj.Percentage;
                            }
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                            if (unitObj != null)
                            {
                                invoiceItem.Unit_Id = unitObj.Id;
                            }
                            decimal salePrice = invoiceItem.Base_Price ?? 0;
                            decimal qty = invoiceItem.Qty ?? 0;
                            decimal vat = invoiceItem.Vat ?? 0;
                            if (vat != 0)
                            {
                                vat = vat / 100;
                            }
                            var sumExVat = (decimal)qty * salePrice * (1 - invoiceItem.Discount / 100);
                            var sumIncVat = (decimal)sumExVat * (1 + vat);
                            var sumVat = (decimal)sumExVat * vat;
                            invoiceItem.Sum_Ex_Vat = (decimal)sumExVat;
                            // invoiceItem.Vat = sumVat;
                            invoiceItem.Price = (decimal)sumIncVat;
                            if (invoiceItem.Net_Price != null && invoiceItem.Entered_Qty != null)
                            {
                                invoiceItem.Cost = (decimal)invoiceItem.Net_Price * invoiceItem.Entered_Qty;
                            }
                            if (invoiceItem.Cost != null)
                            {
                                invoiceItem.DB = invoiceItem.Sum_Ex_Vat - invoiceItem.Cost;
                            }
                            if (invoiceItem.DB != null)
                            {
                                if (sumExVat == 0)
                                {
                                    sumExVat = 1;
                                }
                                invoiceItem.DG = (decimal)invoiceItem.DB * 100 / sumExVat;
                            }

                            //_logger.LogInfo(JsonConvert.SerializeObject(invoiceItem));
                            invoiceItem = _invoiceItemRepository.Add(invoiceItem);
                            invoiceItems.Add(invoiceItem);

                            foreach (var singletem in item)
                            {
                                singletem.Invoice_Id = invoice.Id;
                                singletem.Invoice_Item_Id = invoiceItem.Id;
                                _orderProductRepository.Update(singletem);
                            }

                            totalSum = totalSum + (decimal)invoiceItem.Sum_Ex_Vat;
                            mva = mva + (decimal)(invoiceItem.Sum_Ex_Vat * invoiceItem.Vat / 100);
                        }
                    }

                    {
                        //from free text products
                        var productsWithoutIds = usedProducts.Where(x => x.ProductId == null || x.ProductId == 0);
                        productsWithoutIds = productsWithoutIds.OrderBy(x => x.Product_Text).ToList();
                        var groupedByProductList = productsWithoutIds.GroupBy(x => x.Product_Text.ToLower());

                        foreach (var item in groupedByProductList)
                        {
                            var itemObj = item.FirstOrDefault();
                            InvoiceItem invoiceItem = new InvoiceItem();
                            invoiceItem.Is_Hour_Or_UsedProduct = true;
                            invoiceItem.Invoice_Id = invoice.Id;
                            invoiceItem.Qty = (decimal)item.Sum(x => x.Qty);
                            invoiceItem.Entered_Qty = invoiceItem.Qty;
                            invoiceItem.Description = itemObj.Product_Text;

                            if (customerObj.Supply_Discount_Rate != null)
                            {
                                invoiceItem.Discount = (decimal)customerObj.Supply_Discount_Rate;
                            }
                            else
                            {
                                invoiceItem.Discount = 0;
                            }

                            invoiceItem.Vat = 25;
                            invoiceItem.Base_Price = 0;
                            if (itemObj.Price != null)
                            {
                                invoiceItem.Base_Price = (decimal)itemObj.Price;
                            }
                            invoiceItem.Net_Price = 0;
                            if (itemObj.Cost != null)
                            {
                                invoiceItem.Net_Price = (decimal)itemObj.Cost;
                            }
                            var productUnitId = _configuration.GetValue<int>("Stk_Unit_Id");
                            invoiceItem.Unit_Id = productUnitId;
                            decimal salePrice = invoiceItem.Base_Price ?? 0;
                            decimal qty = invoiceItem.Qty ?? 0;
                            decimal vat = invoiceItem.Vat ?? 0;
                            if (vat != 0)
                            {
                                vat = vat / 100;
                            }

                            //new calculation from front-end logic
                            var sumExVat = qty * salePrice * (1 - invoiceItem.Discount / 100);
                            var sumIncVat = sumExVat * (1 + vat);
                            var sumVat = sumExVat * vat;
                            invoiceItem.Sum_Ex_Vat = sumExVat;
                            //invoiceItem.Vat = sumVat;
                            invoiceItem.Price = sumIncVat;
                            if (invoiceItem.Net_Price != null && invoiceItem.Entered_Qty != null)
                            {
                                invoiceItem.Cost = invoiceItem.Net_Price * invoiceItem.Entered_Qty;
                            }
                            if (invoiceItem.Cost != null)
                            {
                                invoiceItem.DB = invoiceItem.Sum_Ex_Vat - invoiceItem.Cost;
                            }
                            if (invoiceItem.DB != null)
                            {
                                if (sumExVat == 0)
                                {
                                    sumExVat = 1;
                                }
                                invoiceItem.DG = invoiceItem.DB * 100 / sumExVat;
                            }


                            //_logger.LogInfo(JsonConvert.SerializeObject(invoiceItem));
                            invoiceItem = _invoiceItemRepository.Add(invoiceItem);
                            invoiceItems.Add(invoiceItem);

                            foreach (var singletem in item)
                            {
                                singletem.Invoice_Id = invoice.Id;
                                singletem.Invoice_Item_Id = invoiceItem.Id;
                                _orderProductRepository.Update(singletem);
                            }

                            totalSum = totalSum + (decimal)invoiceItem.Sum_Ex_Vat;
                            mva = mva + (decimal)(invoiceItem.Sum_Ex_Vat * invoiceItem.Vat / 100);
                        }
                    }
                }

                //Invoice hours
                var hours = _hoursRepository.GetMultiple(x => x.Work_Id != null && x.Type == Constants.HOUR_TYPE_WORKING && x.Order_Id != null && x.Order_Id == order_id
                                                        && x.State == Constants.HOUR_STATE_APPROVED && x.Invoice_Id == null);
                if (hours != null && hours.Count > 0)
                {
                    var allWorkTypes = _workTypeRepository.GetAll();
                    var users = _usersRepository.GetAll();
                    hours = hours.OrderBy(x => x.Start_Date).ToList();
                    // var groupedByWorkTypeList = hours.GroupBy(x => x.Work_Id);
                    foreach (var hour in hours)
                    {
                        var workTypeObj = allWorkTypes.FirstOrDefault(x => x.Id == hour.Work_Id);
                        if (workTypeObj != null)
                        {
                            InvoiceItem invoiceItem = new InvoiceItem();
                            invoiceItem.Is_Hour_Or_UsedProduct = true;
                            invoiceItem.Hour_Ref_Id = hour.Id;
                            invoiceItem.Invoice_Id = invoice.Id;
                            invoiceItem.Entered_Qty = 0;
                            if (hour.Amount != null)
                            {
                                invoiceItem.Entered_Qty = (decimal)hour.Amount;
                            }
                            invoiceItem.Qty = 0;
                            if (hour.To_Invoice != null)
                            {
                                invoiceItem.Qty = (decimal)hour.To_Invoice;
                            }
                            invoiceItem.Discount = 0;
                            if (customerObj.Hours_Discount_Rate != null)
                            {
                                invoiceItem.Discount = (decimal)customerObj.Hours_Discount_Rate;
                            }
                            invoiceItem.Number = workTypeObj.Number;
                            invoiceItem.Description = workTypeObj.Name;
                            invoiceItem.Vat = 25;
                            invoiceItem.Net_Price = 0;
                            if (workTypeObj.Price != null)
                            {
                                invoiceItem.Net_Price = (decimal)workTypeObj.Price;
                            }
                            invoiceItem.Base_Price = 0;
                            if (workTypeObj.Sale_Price != null)
                            {
                                invoiceItem.Base_Price = (decimal)workTypeObj.Sale_Price;
                            }

                            var hoursUnitId = _configuration.GetValue<int>("Hours_Unit_Id");
                            invoiceItem.Unit_Id = hoursUnitId;

                            decimal salePrice = invoiceItem.Base_Price ?? 0;
                            decimal qty = invoiceItem.Qty ?? 0;
                            decimal vat = invoiceItem.Vat ?? 0;
                            if (vat != 0)
                            {
                                vat = vat / 100;
                            }

                            //new calculation from front-end logic
                            var sumExVat = qty * salePrice * (1 - invoiceItem.Discount / 100);
                            var sumIncVat = sumExVat * (1 + vat);
                            var sumVat = sumExVat * vat;
                            invoiceItem.Sum_Ex_Vat = sumExVat;
                            //invoiceItem.Vat = sumVat;
                            invoiceItem.Price = sumIncVat;
                            if (invoiceItem.Net_Price != null && invoiceItem.Entered_Qty != null)
                            {
                                invoiceItem.Cost = invoiceItem.Net_Price * invoiceItem.Entered_Qty;
                            }
                            if (invoiceItem.Cost != null)
                            {
                                invoiceItem.DB = invoiceItem.Sum_Ex_Vat - invoiceItem.Cost;
                            }
                            if (invoiceItem.DB != null)
                            {
                                if (sumExVat == 0)
                                {
                                    sumExVat = 1;
                                }
                                invoiceItem.DG = invoiceItem.DB * 100 / sumExVat;
                            }

                            string comments = string.Empty;
                            string initial = string.Empty;
                            var userObj = users.FirstOrDefault(x => x.Id == hour.User_Id);
                            if (userObj != null)
                            {
                                initial = userObj.Initial;
                                comments = $"({initial})";
                            }
                            if (hour.Start_Date != null)
                            {
                                comments = comments + $" ({hour.Start_Date.Value.ToString("dd.MM.yyyy")})";
                            }
                            comments = comments + $" {hour.Comments}";
                            invoiceItem.Comments = comments;

                            //_logger.LogInfo(JsonConvert.SerializeObject(invoiceItem));
                            invoiceItem = _invoiceItemRepository.Add(invoiceItem);
                            invoiceItems.Add(invoiceItem);

                            hour.Invoice_Id = invoice.Id;
                            _hoursRepository.Update(hour);

                            totalSum = totalSum + (decimal)invoiceItem.Sum_Ex_Vat;
                            mva = mva + (decimal)(invoiceItem.Sum_Ex_Vat * invoiceItem.Vat / 100);
                        }
                    }
                }
            }



            decimal grandTotal = CommonHelper.Truncate(totalSum + mva, 0);
            invoice.Grand_Total = grandTotal;
            invoice = _invoiceRepository.Update(invoice);

            //add history
            AddInvoiceHistory(invoice, invoiceItems);

            return invoice;
        }

        public Invoice CreateAkontoInvoice(int order_id)
        {
            Invoice invoice = new Invoice();
            var order = _orderRepository.GetSingle(x => x.Id == order_id);
            if (order == null)
            {
                return invoice;
            }
            invoice.Is_Akonto = true;
            invoice.Order_Id = order_id;
            invoice.Your_Reference = order.Your_Reference;
            invoice.Type = Constants.INVOICE_TYPE_INVOICE;
            invoice.Invoice_Date = DateTime.Now;
            invoice.Status = Constants.INVOICE_STATUS_DRAFT;
            invoice.Comments = order.Description;
            invoice.Tasks_Performed = order.Tasks_Performed;
            var customerObj = _companyRepository.GetSingle(x => x.Id == order.CustomerId);
            if (customerObj != null)
            {
                if (customerObj.Company_Id != null)
                {
                    customerObj = _companyRepository.GetSingle(x => x.Id == customerObj.Company_Id);
                }
                invoice.Customer_Id = customerObj.Id;
            }
            var orderPaymentTerm = order.Payment_Term ?? 0;
            int defaultPaymentTerms = orderPaymentTerm != 0 ? orderPaymentTerm : (customerObj.PaymentTerm ?? 0);
            invoice.Payment_Term = defaultPaymentTerms;
            invoice.Due_Date = DateTime.Now.AddDays(defaultPaymentTerms);

            if (order.Contact_Id != null)
            {
                var contactObj = _contactsRepository.GetSingle(x => x.Id == order.Contact_Id);
                if (contactObj != null)
                {
                    invoice.Your_Contact = $"{contactObj.FirstName} {contactObj.LastName}";
                }
            }

            if (customerObj == null)
            {
                customerObj = new Customer();
            }

            invoice.Modified_On = DateTime.Now;

            invoice = _invoiceRepository.Add(invoice);

            //add default akonto invoice row
            InvoiceItem invoiceItem = new InvoiceItem();
            invoiceItem.Is_Akonto = true;
            invoiceItem.Invoice_Id = invoice.Id;
            invoiceItem.Order_Index = 0;
            invoiceItem.Description = "Akonto";
            invoiceItem.Qty = 1;
            invoiceItem.Entered_Qty = 1;
            invoiceItem.Unit_Id = 1;//set stk unit type here
            invoiceItem.Cost = 0;
            invoiceItem.Net_Price = 0;
            invoiceItem.Vat = 25;
            var stkUnitId = _configuration.GetValue<int>("Stk_Unit_Id");
            invoiceItem.Unit_Id = stkUnitId;

            _invoiceItemRepository.Add(invoiceItem);

            //add history
            AddInvoiceHistory(invoice, new List<InvoiceItem> { invoiceItem });

            return invoice;
        }

        public string ExportToUni(List<int> invoiceIds)
        {
            string filePath = string.Empty;
            List<InvoiceUniCustomerInfo> invoiceUniCustomerInfos = new List<InvoiceUniCustomerInfo>();
            List<InvoiceUniInvoiceInfo> invoiceUniInvoiceInfos = new List<InvoiceUniInvoiceInfo>();
            List<InvoiceUniLine> invoiceUniLines = new List<InvoiceUniLine>();
            var productTaxes = _productTaxRepository.GetAll();
            var products = _productRepository.GetAll();
            foreach (var invoice_id in invoiceIds)
            {
                var invoiceObj = _invoiceRepository.GetSingle(x => x.Id == invoice_id);
                if (invoiceObj != null)
                {
                    var customer = _companyRepository.GetSingle(x => x.Id == invoiceObj.Customer_Id);
                    if (customer == null)
                    {
                        customer = new Customer();
                    }
                    var customerAddress = _customerAddressRepository.GetSingle(x => x.Customer_Id == customer.Id &&
                        x.IsDefault != null && (bool)x.IsDefault);
                    if (customerAddress == null)
                    {
                        customerAddress = _customerAddressRepository.GetSingle(x => x.Customer_Id == customer.Id);
                    }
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

                    var invoiceItems = _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);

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
                var invoiceObj = _invoiceRepository.GetSingle(x => x.Id == id);
                if (invoiceObj != null)
                {
                    invoiceObj.Exported_For_Uni = true;
                    _invoiceRepository.Update(invoiceObj);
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

        public string CreateInvoiceKIDNumber(string invoiceNumber, string customerAccNo)
        {
            int[][] sumTable = { new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9},
                                 new int[] { 0, 2, 4, 6, 8, 1, 3, 5, 7, 9 }
                               };
            if (string.IsNullOrEmpty(invoiceNumber))
            {
                invoiceNumber = "00000";
            }
            if (customerAccNo == null)
            {
                customerAccNo = string.Empty;
            }
            int customerAccLength = 6;
            customerAccNo = customerAccNo.PadLeft(customerAccLength, '0');
            if (customerAccNo.Length > customerAccLength)
            {
                customerAccNo = customerAccNo.Substring(0, customerAccLength);
            }
            invoiceNumber = invoiceNumber + "00" + customerAccNo;//as informed by Vitali

            var value = checkKidDigit(invoiceNumber);
            invoiceNumber = invoiceNumber + value;
            return invoiceNumber;
        }

        private int checkKidDigit(string _serialNumber)
        {
            List<int> serialNumberArray = new List<int>();
            var modCheck = _serialNumber.Length % 2;
            var loopCounter = 0;
            while (loopCounter < _serialNumber.Length)
            {
                var digit = Convert.ToInt32(_serialNumber.Substring(loopCounter, 1));
                serialNumberArray.Add(digit);
                loopCounter++;
            }

            for (var i = 0; i < serialNumberArray.Count; i++)
            {
                var check = i + 1;
                if ((check % 2) == modCheck)
                {
                    serialNumberArray[i] = serialNumberArray[i] * 2;
                }
            }

            loopCounter = 0;
            var additiveResult = 0;
            var arrayItemValue = 0;
            var checkSum = 0;

            while (loopCounter < _serialNumber.Length)
            {
                arrayItemValue = serialNumberArray[loopCounter];
                if (arrayItemValue > 9)
                {
                    additiveResult = 1 + (arrayItemValue % 10);
                }
                else
                {
                    additiveResult = arrayItemValue;
                }
                checkSum = checkSum + additiveResult;
                loopCounter++;
            }

            var checkDigit = 0;
            if ((checkSum % 10) > 0)
            {
                checkDigit = 10 - (checkSum % 10);
            }
            return checkDigit;
        }

        public void AddInvoiceHistory(Invoice invoice, List<InvoiceItem> invoiceItems)
        {
            InvoiceHistory invoiceHistory = _mapper.Map<InvoiceHistory>(invoice);
            invoiceHistory.Id = 0;
            invoiceHistory.Invoice_Id = invoice.Id;
            invoiceHistory.Modified_On = DateTime.Now;

            invoiceHistory = _invoiceHistoryRepository.Add(invoiceHistory);

            foreach (var item in invoiceItems)
            {
                var invoiceItemHistory = _mapper.Map<InvoiceItemHistory>(item);
                invoiceItemHistory.Id = 0;
                invoiceItemHistory.InvoiceHistory_Id = invoiceHistory.Id;
                _invoiceItemHistoryRepository.Add(invoiceItemHistory);
            }
        }
    }
}
