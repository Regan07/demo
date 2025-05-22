using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using DigitoolService.Lib.Helper;
using System.Runtime.Serialization.Json;
using DigitoolService.Lib.Model;
using System.Threading;
using DigitoolService.Lib.Services;
using System.Net.Http;
using System.Configuration;
using System.Text.RegularExpressions;
using DigitoolService.Lib.DTO;
using DigitoolWorkerService.Lib.Interface;
using Microsoft.Extensions.Configuration;

namespace DigitoolService.Lib
{
    public class TripletexServices : ITripletexServices
    {

        private readonly IConfiguration _configuration;

        public TripletexServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        private readonly string _tripletexDateFormat = "yyyy-MM-dd";

        public void Test_SyncSupplierInvoices(Tenant tenant, bool autoImportSuppplierIvoiceEnabled)
        {
            DBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, tenant);
            var allCustomers = customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexInfo>();

            DBRepository<TripletexSetting> tripletexSettingRepo = new DBRepository<TripletexSetting>(_configuration, tenant);
            var tripletexSetting = tripletexSettingRepo.GetSingle(x => x.Id != 0);
            if (tripletexSetting != null && !string.IsNullOrEmpty(tripletexSetting.Api_Url))
            {
                Console.WriteLine("Task running for : " + tenant.Domain);
                var apiUrl = "https://tripletex.no/v2";// tripletexSetting.Api_Url;
                var token = "MDpleUowYjJ0bGJrbGtJam94TkRBNE1qRTBOREUwTENKMGIydGxiaUk2SWpFeU56VmtaVGxqTFdNNE56WXROREl4T1MwNU5UQmhMV0kwWXpNd05XUXlaV1kyTlNKOQ==";// GetSessionToken(tripletexSetting, tenant);
                if (!string.IsNullOrEmpty(token))
                {
                    var currentDate = DateTime.Now;
                    DateTime from = currentDate.AddMonths(-2);

                    var supplierInvoicesList = GetSupplierInvoices(from, DateTime.Now.AddDays(1), apiUrl, token);//
                    if (supplierInvoicesList.Count > 0)
                    {

                    }
                    IEnumerable<DTO_OrderSimplifiedModelWithProjectRef> allOrders = new List<DTO_OrderSimplifiedModelWithProjectRef>();
                    if (autoImportSuppplierIvoiceEnabled)
                    {
                        DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                        allOrders = orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithProjectRef>();
                    }

                    DBRepository<Project> projectsRepository = new DBRepository<Project>(_configuration, tenant);
                    DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(_configuration, tenant);
                    DBRepository<OrderProduct> orderPorductRepository = new DBRepository<OrderProduct>(_configuration, tenant);


                    var allProjects = projectsRepository.GetAll();// GetAllWithProjection<DTO_ProjectSimplifiedModelWithTripletexInfo>();
                    var existSupplierInvoicesList = tripletexSupplierInvoiceRepo.GetMultiple(x => x.IsImported != true);

                    foreach (var existSupplierInvoice in existSupplierInvoicesList)
                    {
                        if (!existSupplierInvoice.IsImported)
                        {
                            string url = $"{apiUrl}/supplierInvoice/{existSupplierInvoice.SupplierInvoiceId}";
                            var invoice = getEntity<TripletexSupplierInvoiceModel>(url, token).value;

                            Console.WriteLine(JsonConvert.SerializeObject(invoice));

                            int supplierId = 0;
                            if (invoice.orderLines != null && invoice.orderLines.Count > 0)
                            {
                                if (invoice.supplier != null)
                                {
                                    var supplierObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id == invoice.supplier.id.ToString());
                                    if (supplierObj != null)
                                    {
                                        supplierId = supplierObj.Id;
                                    }
                                }

                                Project projectObj = null;

                                //first try to take the project reference from the PDF
                                //download the invoice pdf
                                TripletexProjectNumberAndOrderNumber projectAndOrderNumber = new TripletexProjectNumberAndOrderNumber();
                                Console.WriteLine(JsonConvert.SerializeObject(projectAndOrderNumber));

                                //if the project is still not found, try to take it from the payments object
                                if (projectObj == null && invoice.payments != null && invoice.payments.Count > 0)
                                {
                                    var paymentObj = getEntity<TripletexLedgerPosting>(invoice.payments[0].url, token);

                                    Log.Info(JsonConvert.SerializeObject(paymentObj));

                                    if (paymentObj != null && paymentObj.value != null && paymentObj.value.project != null)
                                    {
                                        projectObj = allProjects.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == paymentObj.value.project.id.ToString());
                                    }
                                }

                                if (projectObj != null)
                                {
                                    List<TripletexOrderLine> tripletexOrderLines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(existSupplierInvoice.OrderLines);
                                    if (tripletexOrderLines != null && tripletexOrderLines.Count > 0)
                                    {
                                        if (autoImportSuppplierIvoiceEnabled)
                                        {

                                            DTO_OrderSimplifiedModelWithProjectRef orderObj = null;
                                            if (projectAndOrderNumber != null && !string.IsNullOrEmpty(projectAndOrderNumber.OrderNumber))// (tripletexOrderLines[0].order != null && tripletexOrderLines[0].order.id != 0)
                                            {
                                                orderObj = allOrders.FirstOrDefault(x => x.Number != null && x.Number.ToString() == projectAndOrderNumber.OrderNumber);
                                            }
                                            Console.WriteLine("Order = " + JsonConvert.SerializeObject(orderObj));
                                            if (orderObj == null)
                                            {
                                                orderObj = allOrders.FirstOrDefault(x => x.Project_Id == projectObj.Id && x.IsMainOrder == true);
                                            }

                                            if (orderObj != null)
                                            {

                                                var orderProducts = new List<OrderProduct>();
                                                foreach (var orderLine in tripletexOrderLines)
                                                {
                                                    var orderProduct = new OrderProduct();
                                                    orderProduct.OrderId = orderObj.Id;
                                                    orderProduct.UserId = 0;
                                                    orderProduct.Product_Text = orderLine.description;
                                                    if (string.IsNullOrEmpty(orderProduct.Product_Text) && orderLine.product != null)
                                                    {
                                                        orderProduct.Product_Text = orderLine.product.name;
                                                    }
                                                    orderProduct.ProductNumber = orderLine.productnumber;
                                                    orderProduct.Qty = Math.Abs(orderLine.count);
                                                    orderProduct.DateUsed = DateTime.Today;
                                                    orderProduct.Cost = orderLine.unitCostCurrency;
                                                    orderProduct.Earning_Percentage = 0; // orderObj.Earning_Percentage
                                                    orderProduct.Price = orderLine.unitPriceExcludingVatCurrency;
                                                    orderProduct.Supplier_InvoiceId = invoice.id;
                                                    orderProduct.Supplier_InvoiceNumber = invoice.invoiceNumber;
                                                    orderProduct.Comments = string.Empty;
                                                    Console.WriteLine(JsonConvert.SerializeObject(orderProduct));
                                                    orderProducts.Add(orderProduct);
                                                }

                                                orderProducts = orderPorductRepository.AddMultiple(orderProducts);

                                                OrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration);
                                                orderOverviewServices.AddOrUpdateFromProduct(orderProducts, tenant);

                                                existSupplierInvoice.IsImported = true;
                                                existSupplierInvoice.OrderId = orderObj.Id;
                                                tripletexSupplierInvoiceRepo.Update(existSupplierInvoice);
                                            }
                                        }


                                    }

                                    Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);

                                }
                            }
                        }

                    }

                    //tripletexSetting.SupplierInvoicesSyncedAt = currentDate;
                    // tripletexSettingRepo.Update(tripletexSetting);

                    Thread.Sleep((int)TimeSpan.FromSeconds(10).TotalMilliseconds);
                }
            }
        }

        //public void FixOrderProductNumberAndId(Tenant tenant)
        //{
        //    DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(tenant.DBName);
        //    DBRepository<Product> productsRepository = new DBRepository<Product>(tenant.DBName);
        //    DBRepository<OrderOverview> overviewsRepository = new DBRepository<OrderOverview>(tenant.DBName);
        //    var supplierInvoicesList = tripletexSupplierInvoiceRepo.GetAll();
        //    var orderOverviews = overviewsRepository.GetMultiple(x => x.Invoice_Id == null);
        //    var allProducts = productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
        //    foreach (var supplierInvoice in supplierInvoicesList)
        //    {
        //        try
        //        {
        //            if (!string.IsNullOrEmpty(supplierInvoice.OrderLines))
        //            {
        //                Console.WriteLine($"updating inv {supplierInvoice.InvoiceNumber}");
        //                var orderLines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(supplierInvoice.OrderLines);
        //                if (orderLines != null && orderLines.Count > 0)
        //                {
        //                    int count = 0;
        //                    foreach (var orderLine in orderLines)
        //                    {
        //                        if (!string.IsNullOrEmpty(orderLine.productnumber))
        //                        {
        //                            var productObj = allProducts.FirstOrDefault(x => x.Number != null && x.Number.Trim() == orderLine.productnumber.Trim());
        //                            if (productObj != null)
        //                            {
        //                                if (supplierInvoice.IsImported && orderLine.product != null && !string.IsNullOrEmpty(orderLine.product.name))
        //                                {
        //                                    var orderOverviewObj = orderOverviews.FirstOrDefault(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == supplierInvoice.SupplierInvoiceId && x.Description == orderLine.product.name);
        //                                    if (orderOverviewObj != null && string.IsNullOrEmpty(orderOverviewObj.Number))
        //                                    {
        //                                        Console.WriteLine("Updating " + count);
        //                                        orderOverviewObj.Product_Id = productObj.Id;
        //                                        orderOverviewObj.Number = productObj.Number;
        //                                        overviewsRepository.Update(orderOverviewObj);
        //                                        count++;
        //                                    }
        //                                }
        //                            }
        //                        }
        //                    }
        //                }
        //            }
        //        }
        //        catch (Exception ex)
        //        {
        //            Console.WriteLine(ex.ToString());
        //        }
        //    }
        //}

        //public void CheckOrderLinesWithMoreRecords(Tenant tenant)
        //{
        //    DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(tenant.DBName);
        //   DBRepository<OrderOverview> orderOverviewRepo = new DBRepository<OrderOverview>(tenant.DBName);
        //   // DBRepository<OrderProduct> orderPorductRepository = new DBRepository<OrderProduct>(tenant.DBName);
        //    DBRepository<Order> ordersRepo = new DBRepository<Order>(tenant.DBName);
        //    var supplierInvoicesList = tripletexSupplierInvoiceRepo.GetAll();
        //    var allOrderOverviews = orderOverviewRepo.GetAll();

        //    int count = 0;
        //    foreach (var invoice in supplierInvoicesList)
        //    {
        //        if (invoice.IsImported && (invoice.OrderId == null || invoice.OrderId == 0))
        //        {
        //            if (!string.IsNullOrEmpty(invoice.OrderLines))
        //            {
        //                var orderlines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(invoice.OrderLines);
        //                var currentOrderOverviews = allOrderOverviews.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId == invoice.SupplierInvoiceId);
        //                //var orderProducts = new List<OrderProduct>();
        //                //var newOrderlines = orderlines.Skip(10);
        //                //foreach (var orderLine in newOrderlines)
        //                //{
        //                //    count++;
        //                //    Console.WriteLine(count + " - " + orderLine.description);
        //                //    var orderProduct = new OrderProduct();
        //                //    orderProduct.OrderId = orderObj.Id;
        //                //    orderProduct.Discount = orderObj.Products_Discount != null ? (decimal)orderObj.Products_Discount : 0;
        //                //    orderProduct.UserId = 0;
        //                //    orderProduct.Product_Text = orderLine.description;
        //                //    if (string.IsNullOrEmpty(orderProduct.Product_Text) && orderLine.product != null)
        //                //    {
        //                //        orderProduct.Product_Text = orderLine.product.name;
        //                //    }
        //                //    orderProduct.ProductNumber = orderLine.productnumber;
        //                //    orderProduct.Qty = Math.Abs(orderLine.count);
        //                //    orderProduct.DateUsed = DateTime.Today;
        //                //    orderProduct.Cost = orderLine.unitCostCurrency;
        //                //    orderProduct.Earning_Percentage = orderObj.Earning_Percentage;
        //                //    orderProduct.Price = orderLine.unitPriceExcludingVatCurrency;
        //                //    orderProduct.Supplier_InvoiceId = invoice.SupplierInvoiceId;
        //                //    orderProduct.Supplier_InvoiceNumber = invoice.InvoiceNumber;
        //                //    orderProduct.Comments = string.Empty;

        //                //    orderProducts.Add(orderProduct);


        //                //}

        //                //orderProducts = orderPorductRepository.AddMultiple(orderProducts);

        //                //OrderOverviewServices orderOverviewServices = new OrderOverviewServices();
        //                //orderOverviewServices.AddOrUpdateFromProduct(orderProducts, tenant);

        //                if (orderlines != null && orderlines.Count > 0 && orderlines.Count >= 10 && orderlines.Count != currentOrderOverviews.Count())
        //                {
        //                    count++;
        //                    bool isInvoiced = false;
        //                    if (currentOrderOverviews.Any(x => x.Invoice_Id != null && x.Invoice_Id != 0))
        //                    {
        //                        isInvoiced = true;
        //                    }

        //                    Console.WriteLine($"{count}) inv = {invoice.InvoiceNumber}, having rows = {orderlines.Count}, found rows = {currentOrderOverviews.Count()}, isInvoiced = {isInvoiced}");
        //                }
        //            }
        //        }
        //    }
        //}

        //public void FixOrderReferences(Tenant tenant)
        //{
        //    bool autoImportSuppplierIvoiceEnabled = true;
        //    DBRepository<TripletexSetting> tripletexSettingRepo = new DBRepository<TripletexSetting>(tenant.DBName);
        //    var tripletexSetting = tripletexSettingRepo.GetSingle(x => x.Id != 0);
        //    if (tripletexSetting != null && !string.IsNullOrEmpty(tripletexSetting.Api_Url))
        //    {
        //        var apiUrl = tripletexSetting.Api_Url;
        //        var token = GetSessionToken(tripletexSetting, tenant.DBName);
        //        if (!string.IsNullOrEmpty(token))
        //        {
        //            DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(tenant.DBName);
        //            var supplierInvoicesList = tripletexSupplierInvoiceRepo.GetAll();
        //            if (supplierInvoicesList.Count > 0)
        //            {
        //                IEnumerable<DTO_OrderSimplifiedModelWithProjectRef> allOrders = new List<DTO_OrderSimplifiedModelWithProjectRef>();
        //                if (autoImportSuppplierIvoiceEnabled)
        //                {
        //                    DBRepository<Order> orderRepository = new DBRepository<Order>(tenant.DBName);
        //                    allOrders = orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithProjectRef>();
        //                }
        //                Console.WriteLine("Supplier invoices found = " + supplierInvoicesList.Count);
        //                DBRepository<Project> projectsRepository = new DBRepository<Project>(tenant.DBName);

        //                DBRepository<OrderProduct> orderPorductRepository = new DBRepository<OrderProduct>(tenant.DBName);
        //                DBRepository<Product> productsRepository = new DBRepository<Product>(tenant.DBName);

        //                var allProjects = projectsRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithTripletexInfo>();
        //                var allProducts = productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithSalePrice>();
        //                foreach (var invoice in supplierInvoicesList)
        //                {
        //                    Console.WriteLine("Sup.inv id = " + invoice.SupplierInvoiceId);

        //                    if (!invoice.IsImported)
        //                    {
        //                        try
        //                        {
        //                            var supplierInvUrl = $"https://tripletex.no/v2/supplierInvoice/{invoice.SupplierInvoiceId}";
        //                            var supplierInvoiceResponse = getEntity<TripletexSupplierInvoiceModel>(supplierInvUrl, token);
        //                            if (supplierInvoiceResponse != null && supplierInvoiceResponse.value != null)
        //                            {
        //                                var supplierInvoice = supplierInvoiceResponse.value;
        //                                Console.WriteLine("Checking " + supplierInvoice.invoiceNumber);
        //                                DTO_ProjectSimplifiedModelWithTripletexInfo projectObj = null;
        //                                DTO_OrderSimplifiedModelWithProjectRef orderObj = null;
        //                                //fix order ref
        //                                if (invoice.OrderId == null || invoice.OrderId == 0)
        //                                {
        //                                    var projectAndOrderNumber = getProjectAndOrderNumberFromVoucher(supplierInvoice.voucher, token);
        //                                    if (projectAndOrderNumber != null && !string.IsNullOrEmpty(projectAndOrderNumber.OrderNumber))// (tripletexOrderLines[0].order != null && tripletexOrderLines[0].order.id != 0)
        //                                    {
        //                                        orderObj = allOrders.FirstOrDefault(x => x.Number != null && x.Number.ToString() == projectAndOrderNumber.OrderNumber);
        //                                        if (orderObj != null)
        //                                        {
        //                                            invoice.OrderId = orderObj.Id;
        //                                        }

        //                                        if (projectAndOrderNumber != null && !string.IsNullOrEmpty(projectAndOrderNumber.ProjectNumber))
        //                                        {
        //                                            projectObj = allProjects.FirstOrDefault(x => x.Number.ToString() == projectAndOrderNumber.ProjectNumber);
        //                                        }

        //                                    }
        //                                }

        //                                //fix amount
        //                                if (invoice.Amount == 0 || invoice.Amount == null)
        //                                {
        //                                    invoice.Amount = supplierInvoice.amountCurrency;
        //                                }
        //                                List<TripletexOrderLine> orderlines = new List<TripletexOrderLine>();
        //                                //fix product prices
        //                                if (!string.IsNullOrEmpty(invoice.OrderLines) && !invoice.IsImported)
        //                                {
        //                                    orderlines = JsonConvert.DeserializeObject<List<TripletexOrderLine>>(invoice.OrderLines);
        //                                    if (orderlines != null && orderlines.Count > 0)
        //                                    {
        //                                        foreach (var orderlineObj in orderlines)
        //                                        {
        //                                            if (!string.IsNullOrEmpty(orderlineObj.productnumber))
        //                                            {
        //                                                var productObj = allProducts.FirstOrDefault(x => x.Number != null && x.Number.Trim() == orderlineObj.productnumber.Trim());
        //                                                if (productObj != null)
        //                                                {
        //                                                    orderlineObj.unitPriceExcludingVatCurrency = productObj.SalesPrice ?? 0;//according to Kent, take the saleprice from our app if the product is found
        //                                                }
        //                                            }
        //                                        }
        //                                        invoice.OrderLines = JsonConvert.SerializeObject(orderlines);
        //                                    }

        //                                }

        //                                tripletexSupplierInvoiceRepo.Update(invoice);

        //                                if (!invoice.IsImported && projectObj != null && projectObj.HasSupplierInvoiceAutoImport != null && (bool)projectObj.HasSupplierInvoiceAutoImport && orderlines != null && orderlines.Count > 0)
        //                                {

        //                                    if (orderObj != null)
        //                                    {
        //                                        var orderProducts = new List<OrderProduct>();
        //                                        foreach (var orderLine in orderlines)
        //                                        {
        //                                            var orderProduct = new OrderProduct();
        //                                            orderProduct.OrderId = orderObj.Id;
        //                                            orderProduct.Discount = 0; // orderObj.Products_Discount != null ? (decimal)orderObj.Products_Discount :
        //                                            orderProduct.UserId = 0;
        //                                            orderProduct.Product_Text = orderLine.description;
        //                                            if (string.IsNullOrEmpty(orderProduct.Product_Text) && orderLine.product != null)
        //                                            {
        //                                                orderProduct.Product_Text = orderLine.product.name;
        //                                            }
        //                                            orderProduct.ProductNumber = orderLine.productnumber;
        //                                            orderProduct.Qty = Math.Abs(orderLine.count);
        //                                            orderProduct.DateUsed = DateTime.Today;
        //                                            orderProduct.Cost = orderLine.unitCostCurrency;
        //                                            orderProduct.Earning_Percentage = 0; // orderObj.Earning_Percentage
        //                                            orderProduct.Price = orderLine.unitPriceExcludingVatCurrency;
        //                                            orderProduct.Supplier_InvoiceId = supplierInvoice.id;
        //                                            orderProduct.Supplier_InvoiceNumber = supplierInvoice.invoiceNumber;
        //                                            orderProduct.Comments = string.Empty;

        //                                            orderProducts.Add(orderProduct);
        //                                        }

        //                                        orderProducts = orderPorductRepository.AddMultiple(orderProducts);

        //                                        OrderOverviewServices orderOverviewServices = new OrderOverviewServices();
        //                                        orderOverviewServices.AddOrUpdateFromProduct(orderProducts, tenant);

        //                                        invoice.IsImported = true;
        //                                        tripletexSupplierInvoiceRepo.Update(invoice);
        //                                    }
        //                                }
        //                            }

        //                        }
        //                        catch (Exception ex)
        //                        {
        //                            Console.WriteLine(ex.ToString());
        //                        }
        //                        Thread.Sleep((int)TimeSpan.FromSeconds(4).TotalMilliseconds);
        //                    }
        //                    else
        //                    {
        //                        Console.WriteLine("it is already imported");
        //                    }

        //                }
        //            }



        //        }
        //    }
        //}

        public void UpdateInvoidePaidStatus(Tenant tenant)
        {
            try
            {
                Log.Info("Checking Paid status for : " + tenant.Domain);

                DBRepository<TripletexSetting> tripletexSettingRepo = new DBRepository<TripletexSetting>(_configuration, tenant);
                var tripletexSetting = tripletexSettingRepo.GetSingle(x => x.Id != 0);
                if (tripletexSetting != null && !string.IsNullOrEmpty(tripletexSetting.Api_Url) &&
                                (tripletexSetting.SupplierInvoicesSyncedAt == null || tripletexSetting.SupplierInvoicesSyncedAt.Value.Date != DateTime.Now.Date))
                {
                    var apiUrl = tripletexSetting.Api_Url;
                    var token = GetSessionToken(tripletexSetting, tenant);
                    if (!string.IsNullOrEmpty(token))
                    {

                        DBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(_configuration, tenant);
                        var invoices = invoiceRepository.GetMultiple(x => !string.IsNullOrEmpty(x.Tripletex_Id) && x.Tripletex_Id != "-1" && x.IsPaid != true);
                        foreach (var item in invoices)
                        {
                            try
                            {
                                string url = tripletexSetting.Api_Url + $"/invoice/{item.Tripletex_Id}";

                                var response = MakeGETRequest(url, token);
                                var invoiceObj = JsonConvert.DeserializeObject<TripletexResponse<TripletexInvoice>>(response);
                                if (invoiceObj != null && invoiceObj.value != null && invoiceObj.value.isCredited != true)
                                {
                                    item.AmountOutstanding = invoiceObj.value.amountOutstandingTotal ?? 0;
                                    if (invoiceObj.value.amountOutstandingTotal != null && invoiceObj.value.amountOutstandingTotal == 0)
                                    {
                                        item.IsPaid = true;
                                    }
                                    invoiceRepository.Update(item);
                                }

                                Thread.Sleep(1000);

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

        public void SyncSupplierInvoices(Tenant tenant, bool autoImportSuppplierIvoiceEnabled, bool syncForEvery5Mins)
        {
            DBRepository<TripletexSetting> tripletexSettingRepo = new DBRepository<TripletexSetting>(_configuration, tenant);
            var tripletexSetting = tripletexSettingRepo.GetSingle(x => x.Id != 0);
            if (tripletexSetting != null && !string.IsNullOrEmpty(tripletexSetting.Api_Url) &&
                                (tripletexSetting.SupplierInvoicesSyncedAt == null || tripletexSetting.SupplierInvoicesSyncedAt.Value.Date != DateTime.Now.Date || syncForEvery5Mins))
            {
                Log.Info("Task running for : " + tenant.Domain);
                var apiUrl = tripletexSetting.Api_Url;
                var token = GetSessionToken(tripletexSetting, tenant);
                if (!string.IsNullOrEmpty(token))
                {
                    var currentDate = DateTime.Now;
                    DateTime from = DateTime.Now;// currentDate.AddDays(-1); // mondayOfLastWeek
                    if (tripletexSetting.SupplierInvoicesSyncedAt != null)
                    {
                        from = tripletexSetting.SupplierInvoicesSyncedAt.Value;
                    }
                    //if (currentDate.DayOfWeek == DayOfWeek.Sunday)
                    //{
                    //    from = currentDate.AddMonths(-2);//sync for two months only on Sundays
                    //}
                    //DateTime to = from.AddDays(1);// DateTime.Now.Date.AddDays(1);

                    if (syncForEvery5Mins)
                    {
                        from = from.AddDays(-14);
                    }
                    else
                    {
                        from = from.AddMonths(-2);
                    }

                    var supplierInvoicesList = GetSupplierInvoices(from, DateTime.Now.AddDays(1), apiUrl, token);//
                    if (supplierInvoicesList.Count > 0)
                    {
                        DBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, tenant);
                        IEnumerable<DTO_OrderSimplifiedModelWithProjectRef> allOrders = orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModelWithProjectRef>();
                        Log.Info("Supplier invoices found = " + supplierInvoicesList.Count);
                        DBRepository<Customer> customerRepository = new DBRepository<Customer>(_configuration, tenant);
                        DBRepository<Project> projectsRepository = new DBRepository<Project>(_configuration, tenant);
                        DBRepository<TripletexSupplierInvoice> tripletexSupplierInvoiceRepo = new DBRepository<TripletexSupplierInvoice>(_configuration, tenant);
                        DBRepository<OrderProduct> orderPorductRepository = new DBRepository<OrderProduct>(_configuration, tenant);
                        DBRepository<Product> productsRepository = new DBRepository<Product>(_configuration, tenant);
                        DBRepository<Department> departmentRepository = new DBRepository<Department>(_configuration, tenant);
                        var allDepartments = departmentRepository.GetAll();

                        var allCustomers = customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithTripletexInfo>();
                        var allProjects = projectsRepository.GetAll();// GetAllWithProjection<DTO_ProjectSimplifiedModelWithTripletexInfo>();

                        //NEVER CHANGE THIS FROM GETALL()
                        var existingSupplierInvoicesList = tripletexSupplierInvoiceRepo.GetAll();

                        var allProducts = productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithSalePrice>();

                        foreach (var invoice in supplierInvoicesList)
                        {
                            try
                            {
                                var existSupplierInvoice = existingSupplierInvoicesList.FirstOrDefault(x => x.SupplierInvoiceId == invoice.id);
                                if (existSupplierInvoice == null)
                                {
                                    Log.Info(JsonConvert.SerializeObject(invoice));

                                    var isInvoiceGotApproved = isInvoiceApproved(invoice, token);

                                    if (isInvoiceGotApproved)
                                    {
                                        int supplierId = 0;
                                        if (invoice.supplier != null)
                                        {
                                            var supplierObj = allCustomers.FirstOrDefault(x => x.Tripletex_Id == invoice.supplier.id.ToString());
                                            if (supplierObj != null)
                                            {
                                                supplierId = supplierObj.Id;
                                            }
                                        }

                                        Project projectObj = null;

                                        //first try to read the project reference and order reference from the orderline
                                        var projectAndOrderNumber = getProjectAndOrderNumberFromVoucher(invoice.voucher, token);
                                        Log.Info("projectAndOrderNumber (from Voucher) = " + JsonConvert.SerializeObject(projectAndOrderNumber));
                                        if (projectAndOrderNumber != null)
                                        {
                                            if (!string.IsNullOrEmpty(projectAndOrderNumber.ProjectNumber))
                                            {
                                                projectObj = allProjects.FirstOrDefault(x => x.Number.ToString() == projectAndOrderNumber.ProjectNumber);
                                            }
                                            else
                                            {
                                                Log.Info("No project number found from Voucher");
                                            }
                                        }

                                        //if (projectObj == null)
                                        // {
                                        //second try to take the project reference from the PDF
                                        //download the invoice pdf
                                        //var invoicePdf = downloadSupplierInoicePdf(tripletexSetting, token, invoice.id);
                                        //var projectAndOrderNumberFromPdf = extractProjectAndOrderNumbersFromPdf(invoicePdf);
                                        //if (projectAndOrderNumberFromPdf != null
                                        //    && (!string.IsNullOrEmpty(projectAndOrderNumberFromPdf.ProjectNumber) || !string.IsNullOrEmpty(projectAndOrderNumberFromPdf.OrderNumber)))
                                        //{
                                        //    Log.Info("projectAndOrderNumberFromPdf = " + JsonConvert.SerializeObject(projectAndOrderNumberFromPdf));
                                        //    projectAndOrderNumber = projectAndOrderNumberFromPdf;
                                        //    if (projectAndOrderNumber != null)
                                        //    {
                                        //        if (!string.IsNullOrEmpty(projectAndOrderNumber.ProjectNumber))
                                        //        {
                                        //            projectObj = allProjects.FirstOrDefault(x => x.Number.ToString() == projectAndOrderNumber.ProjectNumber);
                                        //        }
                                        //        else
                                        //        {
                                        //            Log.Info("No project number found from PDF");
                                        //        }
                                        //    }
                                        //}
                                        //   }
                                        int? fieldOfExpertiseId = null;
                                        //read the payment ledger
                                        if (invoice.payments != null && invoice.payments.Count > 0)
                                        {
                                            var paymentObj = getEntity<TripletexLedgerPosting>(invoice.payments[0].url, token);

                                            //Log.Info(JsonConvert.SerializeObject(paymentObj));

                                            if (paymentObj != null && paymentObj.value != null)
                                            {
                                                if (paymentObj.value.department != null)
                                                {
                                                    //if the department object exists, then set department -> expertise type on the orderoverview
                                                    var departmentObj = allDepartments.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == paymentObj.value.department.id.ToString());
                                                    if (departmentObj != null)
                                                    {
                                                        fieldOfExpertiseId = departmentObj.FieldOfExpertiseId;
                                                    }
                                                }
                                                //if the project is still not found, try to take it from the payments object
                                                if (projectObj == null && paymentObj.value.project != null)
                                                {
                                                    projectObj = allProjects.FirstOrDefault(x => x.Tripletex_Id != null && x.Tripletex_Id == paymentObj.value.project.id.ToString());
                                                }
                                            }
                                        }

                                        DTO_OrderSimplifiedModelWithProjectRef orderObj = null;


                                        if (projectAndOrderNumber != null && !string.IsNullOrEmpty(projectAndOrderNumber.OrderNumber))// (tripletexOrderLines[0].order != null && tripletexOrderLines[0].order.id != 0)
                                        {
                                            orderObj = allOrders.FirstOrDefault(x => x.Number != null && x.Number.ToString() == projectAndOrderNumber.OrderNumber);
                                        }

                                        if (orderObj == null && projectObj != null)
                                        {
                                            orderObj = allOrders.FirstOrDefault(x => x.Project_Id == projectObj.Id && x.IsMainOrder == true);
                                        }

                                        if (projectObj != null || orderObj != null)
                                        {
                                            List<TripletexOrderLine> tripletexOrderLines = new List<TripletexOrderLine>();
                                            if (invoice.orderLines != null && invoice.orderLines.Count > 0)
                                            {
                                                foreach (var line in invoice.orderLines)
                                                {
                                                    var orderLine = getEntity<TripletexOrderLine>(line.url, token);
                                                    if (orderLine != null && orderLine.value != null)
                                                    {
                                                        var orderlineObj = orderLine.value;
                                                        if (orderlineObj.product != null && !string.IsNullOrEmpty(orderlineObj.product.url))
                                                        {
                                                            var orderLineProduct = getEntity<TripletexProduct>(orderlineObj.product.url, token);
                                                            if (orderLineProduct != null && orderLineProduct.value != null)
                                                            {
                                                                orderlineObj.product = orderLineProduct.value;
                                                                orderlineObj.description = orderLineProduct.value.name;
                                                                orderlineObj.productnumber = orderLineProduct.value.number;

                                                                if (!string.IsNullOrEmpty(orderlineObj.productnumber))
                                                                {
                                                                    var productObj = allProducts.FirstOrDefault(x => x.Number != null && x.Number.Trim() == orderlineObj.productnumber.Trim());
                                                                    if (productObj != null)
                                                                    {
                                                                        orderlineObj.DigitoolProductId = productObj.Id;
                                                                        orderlineObj.unitPriceExcludingVatCurrency = productObj.SalesPrice ?? 0;//according to Kent, take the saleprice from our app if the product is found
                                                                    }
                                                                }
                                                            }
                                                            Thread.Sleep((int)TimeSpan.FromSeconds(3).TotalMilliseconds);
                                                        }
                                                        orderlineObj.discount = 0;//as Vitali confirmed on 4.9.2024, we are setting this to 0
                                                        tripletexOrderLines.Add(orderlineObj);
                                                    }
                                                }
                                            }

                                            // do add operation
                                            var newSupplierInvoiceObj = new TripletexSupplierInvoice()
                                            {
                                                InvoiceFrom = Constants.TRIPLETEX,
                                                SupplierId = supplierId,
                                                Amount = invoice.amount,
                                                AmountExcludingVat = invoice.amountExcludingVat,
                                                SupplierInvoiceId = invoice.id,
                                                InvoiceDate = invoice.invoiceDate,
                                                InvoiceNumber = invoice.invoiceNumber,
                                                IsImported = false,
                                                IsCreditNote = invoice.isCreditNote,
                                                OrderLines = tripletexOrderLines.Count > 0 ? JsonConvert.SerializeObject(tripletexOrderLines) : null,
                                                FieldOfExpertiseId = fieldOfExpertiseId
                                            };

                                            if (projectObj != null)
                                            {
                                                newSupplierInvoiceObj.ProjectId = projectObj.Id;
                                            }

                                            if (orderObj != null)
                                            {
                                                newSupplierInvoiceObj.OrderId = orderObj.Id;
                                            }

                                            if (newSupplierInvoiceObj.Amount == 0 || newSupplierInvoiceObj.Amount == null)
                                            {
                                                newSupplierInvoiceObj.Amount = invoice.amountCurrency;
                                            }

                                            if (newSupplierInvoiceObj.Amount != null && newSupplierInvoiceObj.Amount != 0)
                                            {
                                                newSupplierInvoiceObj.AmountExVatFromERP = Math.Round((decimal)newSupplierInvoiceObj.Amount / 1.25M, 2, MidpointRounding.AwayFromZero);
                                            }

                                            newSupplierInvoiceObj.SyncedOn = DateTime.Now;
                                            var supplierInvoiceObj = tripletexSupplierInvoiceRepo.Add(newSupplierInvoiceObj);

                                            if (existingSupplierInvoicesList == null)
                                            {
                                                existingSupplierInvoicesList = new List<TripletexSupplierInvoice>();
                                            }
                                            existingSupplierInvoicesList.Add(supplierInvoiceObj);

                                            if (autoImportSuppplierIvoiceEnabled && projectObj != null && projectObj.HasSupplierInvoiceAutoImport != null && (bool)projectObj.HasSupplierInvoiceAutoImport && tripletexOrderLines.Count > 0)
                                            {

                                                if (orderObj != null)
                                                {
                                                    var orderProducts = new List<OrderProduct>();
                                                    foreach (var orderLine in tripletexOrderLines)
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
                                                        orderProduct.Qty = orderLine.count * -1;
                                                        orderProduct.DateUsed = DateTime.Today;
                                                        orderProduct.Cost = orderLine.unitCostCurrency;
                                                        orderProduct.Earning_Percentage = 0; // orderObj.Earning_Percentage
                                                        orderProduct.Price = orderLine.unitPriceExcludingVatCurrency;
                                                        orderProduct.Supplier_InvoiceId = invoice.id;
                                                        orderProduct.Supplier_InvoiceNumber = invoice.invoiceNumber;
                                                        orderProduct.Comments = string.Empty;
                                                        orderProduct.FieldOfExpertiseId = fieldOfExpertiseId;

                                                        orderProducts.Add(orderProduct);
                                                    }

                                                    orderProducts = orderPorductRepository.AddMultiple(orderProducts);

                                                    OrderOverviewServices orderOverviewServices = new OrderOverviewServices(_configuration);
                                                    orderOverviewServices.AddOrUpdateFromProduct(orderProducts, tenant);

                                                    supplierInvoiceObj.IsImported = true;
                                                    supplierInvoiceObj.OrderId = orderObj.Id;
                                                    supplierInvoiceObj = tripletexSupplierInvoiceRepo.Update(supplierInvoiceObj);
                                                }
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Log.Info($"Invoice {invoice.id} is not approved yet");
                                    }

                                    Thread.Sleep((int)TimeSpan.FromSeconds(5).TotalMilliseconds);
                                }
                            }
                            catch (Exception ex)
                            {
                                Log.Error("ERROR : " + ex.ToString());
                            }
                            //else if (existSupplierInvoice != null && (existSupplierInvoice.OrderId == null || existSupplierInvoice.OrderId == 0))//temporary logic
                            //{
                            //    //var projectAndOrderNumber = getProjectAndOrderNumberFromVoucher(invoice.voucher, token);
                            //    //if (projectAndOrderNumber != null && !string.IsNullOrEmpty(projectAndOrderNumber.OrderNumber))// (tripletexOrderLines[0].order != null && tripletexOrderLines[0].order.id != 0)
                            //    //{
                            //    //    var orderObj = allOrders.Find(x => x.Number != null && x.Number.ToString() == projectAndOrderNumber.OrderNumber);
                            //    //    if(orderObj != null)
                            //    //    {
                            //    //        existSupplierInvoice.OrderId = orderObj.Id;
                            //    //        tripletexSupplierInvoiceRepo.Update(existSupplierInvoice);
                            //    //    }
                            //    //}
                            //}
                        }
                    }
                    //!!!IMPORTANT -> Don't update this when syncing for every 5 mins, otherwise 2 months syncing WONT happen.
                    if (!syncForEvery5Mins)
                    {
                        tripletexSetting.SupplierInvoicesSyncedAt = currentDate;
                        tripletexSettingRepo.Update(tripletexSetting);
                    }


                    Thread.Sleep((int)TimeSpan.FromSeconds(10).TotalMilliseconds);
                }
            }
        }

        private string downloadSupplierInoicePdf(TripletexSetting tripletexConfiguration, string token, int invoiceId)
        {
            string filePath = Path.Combine(Path.GetTempPath(), $"supplierInvoice_{invoiceId}.pdf");
            string url = $"{tripletexConfiguration.Api_Url}/supplierInvoice/{invoiceId}/pdf";
            if (string.IsNullOrEmpty(token))
            {
                throw new Exception("Tripletex authentication failed!");
            }

            try
            {
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Add("Authorization", $"Basic {token}");
                    byte[] bytes = httpClient.GetByteArrayAsync(url).Result;
                    File.WriteAllBytes(filePath, bytes);
                    Path.GetFileName(filePath);
                }
            }
            catch
            {
                return null;
            }


            return filePath;
        }

        public TripletexProjectNumberAndOrderNumber getProjectAndOrderNumberFromVoucher(TripletexEntity voucherEntity, string token)
        {
            TripletexProjectNumberAndOrderNumber projectNumberAndOrderNumber = new TripletexProjectNumberAndOrderNumber();
            var prefix = _configuration["TripletexProjectAndOrderReferencePrefix"];
            var voucherObj = getEntity<TripletexVoucherModel>(voucherEntity.url, token);
            if (voucherObj != null && voucherObj.value != null)
            {
                if (!string.IsNullOrEmpty(voucherObj.value.description))
                {
                    var description = voucherObj.value.description;

                    // Define the regular expression pattern
                    string pattern = $@"{prefix}(\d+)(?:-(\d+))?";

                    // Use Regex.Match to find the first match in the input string
                    Match match = Regex.Match(description, pattern);

                    if (match.Success)
                    {
                        // Extract the numbers (000 and 10143) from the match
                        string number1 = match.Groups[1].Value;
                        string number2 = match.Groups[2].Value;
                        projectNumberAndOrderNumber.ProjectNumber = number1;

                        //if ordernumber is empty then try with -- regex
                        if (string.IsNullOrEmpty(number2))
                        {
                            string patternWithDoubleDash = $@"{prefix}(\d+)(?:--(\d+))?";
                            match = Regex.Match(description, patternWithDoubleDash);
                            if (match.Success)
                            {
                                number2 = match.Groups[2].Value;
                            }
                        }
                        if (!string.IsNullOrEmpty(number2))
                        {
                            projectNumberAndOrderNumber.OrderNumber = number2;
                        }
                    }
                }

                //if project number was not extracted, then we need to try read from voucher postings
                if (string.IsNullOrEmpty(projectNumberAndOrderNumber.ProjectNumber))
                {
                    projectNumberAndOrderNumber.ProjectNumber = getProjectNumberFromVoucherPostings(voucherObj.value, token);
                }
            }

            return projectNumberAndOrderNumber;
        }

        private string getProjectNumberFromVoucherPostings(TripletexVoucherModel voucher, string token)
        {
            string projectNumber = string.Empty;

            if (voucher.postings != null && voucher.postings.Any())
            {
                try
                {
                    foreach (var posting in voucher.postings)
                    {
                        var postingObj = getEntity<TripletexVoucherPosting>(posting.url, token);
                        if (postingObj != null && postingObj.value != null)
                        {
                            var projectEntity = postingObj.value.project;
                            if (projectEntity != null && !string.IsNullOrEmpty(projectEntity.url))
                            {
                                var projectObj = getEntity<TripletexProject>(projectEntity.url, token);
                                if (projectObj != null && projectObj.value != null && !string.IsNullOrEmpty(projectObj.value.number))
                                {
                                    projectNumber = projectObj.value.number;
                                    break;
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log.Error("getProjectNumberFromVoucherPostings(): " + ex.ToString());
                }
            }
            return projectNumber;
        }

        public TripletexProjectNumberAndOrderNumber TestPNONExtraction(string voucherDescription)
        {
            TripletexProjectNumberAndOrderNumber projectNumberAndOrderNumber = new TripletexProjectNumberAndOrderNumber();
            var prefix = _configuration["TripletexProjectAndOrderReferencePrefix"];
            var description = voucherDescription;


            // Define the regular expression pattern
            string pattern = $@"{prefix}(\d+)(?:-(\d+))?";

            // Use Regex.Match to find the first match in the input string
            Match match = Regex.Match(description, pattern);

            if (match.Success)
            {
                // Extract the numbers (000 and 10143) from the match
                string number1 = match.Groups[1].Value;
                string number2 = match.Groups[2].Value;

                Console.WriteLine($"First Number: {number1}");
                Console.WriteLine($"Second Number: {number2}");
            }
            else
            {
                Console.WriteLine("No match found.");
            }

            //if (description.Contains(prefix, StringComparison.InvariantCultureIgnoreCase))
            //{
            //    String result = Regex.Replace(description, prefix, string.Empty, RegexOptions.IgnoreCase);// description.Replace(prefix, string.Empty);
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        result = result.Trim();
            //        if (!string.IsNullOrEmpty(result))
            //        {
            //            var numbers = result.Split('-');
            //            if (numbers != null && numbers.Count() > 0)
            //            {
            //                string projectNr = numbers[0];
            //                if (!string.IsNullOrEmpty(projectNr))
            //                {
            //                    projectNumberAndOrderNumber.ProjectNumber = projectNr.Trim();
            //                }
            //                string orderNr = string.Empty;
            //                if (numbers.Count() > 1)
            //                {
            //                    orderNr = numbers[1];
            //                    if (!string.IsNullOrEmpty(orderNr))
            //                    {
            //                        if (orderNr.Contains(" "))
            //                        {
            //                            var orderNumerSplitted = orderNr.Split(' ');
            //                            if (orderNumerSplitted.Count() > 0)
            //                            {
            //                                orderNr = orderNumerSplitted[0];
            //                            }
            //                        }
            //                        projectNumberAndOrderNumber.OrderNumber = orderNr.Trim();
            //                        return projectNumberAndOrderNumber;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}
            return projectNumberAndOrderNumber;
        }

        private string GetSessionToken(TripletexSetting tripletexConfiguration, Tenant tenant)
        {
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
            var uploadRequest = WebRequest.Create(authUrl);
            uploadRequest.Method = "PUT";

            // Upload the file.
            uploadRequest.ContentType = "application/json";
            var uploadStream = uploadRequest.GetRequestStream();

            var uploadResponse = uploadRequest.GetResponse();
            var uploadSerializer = new DataContractJsonSerializer(typeof(TripletexSessionResponseWrapper));
            var uploadInfo = (TripletexSessionResponseWrapper)uploadSerializer.ReadObject(uploadResponse.GetResponseStream());
            // Once the file is uploaded it can be used in object creation.
            uploadStream.Close();
            int userId = 0; // will fix it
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
            DBRepository<TripletexSetting> tripletexSettingRepo = new DBRepository<TripletexSetting>(_configuration, tenant);
            if (tripletexConfiguration.Id == 0)
            {
                tripletexSettingRepo.Add(tripletexConfiguration);
            }
            else
            {
                tripletexSettingRepo.Update(tripletexConfiguration);
            }

            return token;
        }

        public List<TripletexSupplierInvoiceModel> GetSupplierInvoices(DateTime from, DateTime to, string apiUrl, string authToken)
        {
            string url = $"{apiUrl}/supplierInvoice?invoiceDateFrom={from.ToString("yyyy-MM-dd")}&invoiceDateTo={to.ToString("yyyy-MM-dd")}";
            return GetTripletexEntities<TripletexSupplierInvoiceModel>(url, authToken);
        }

        private bool isInvoiceApproved(TripletexSupplierInvoiceModel invoice, string authToken)
        {
            bool isApproved = false;
            if (invoice != null && invoice.approvalListElements != null && invoice.approvalListElements.Count > 0)
            {
                var tripletexApprovedOrganizationLevelStrVal = _configuration["TripletexApprovedOrganizationLevel"];
                List<int> tripletexApprovedOrganizationLevelValues = tripletexApprovedOrganizationLevelStrVal.Split(',').Select(x => int.Parse(x)).ToList();
                foreach (var item in invoice.approvalListElements)
                {
                    Thread.Sleep(2000);//sleep for 2 secs
                    var approvedElement = getEntity<TripletexApprovalListElement>(item.url, authToken);
                    if (approvedElement != null && approvedElement.value != null && tripletexApprovedOrganizationLevelValues.Contains(approvedElement.value.organisationLevel) && approvedElement.value.status == 1)
                    {
                        isApproved = true;
                        break;
                    }
                }
            }
            return isApproved;
        }

        private TripletexResponse<T> getEntity<T>(string url, string authToken)
        {
            if (!url.StartsWith("https://"))
            {
                url = $"https://{url}";
            }
            var response = MakeGETRequest(url, authToken);
            var record = JsonConvert.DeserializeObject<TripletexResponse<T>>(response);
            return record;
        }

        public List<T> GetTripletexEntities<T>(string url, string authToken)
        {
            var response = MakeGETRequest(url, authToken);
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

        private string MakeGETRequest(string url, string authToken)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);
                if (!string.IsNullOrEmpty(authToken))
                {
                    request.Headers.Add("Authorization", $"Basic {authToken}");
                }
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                using (Stream stream = response.GetResponseStream())
                using (StreamReader reader = new StreamReader(stream))
                {
                    return reader.ReadToEnd();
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
                }

                throw new Exception("Tripletex error: " + errorMsg);
            }
        }
    }
}
