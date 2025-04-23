using AutoMapper;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Helpers;
using Hangfire;
using Newtonsoft.Json;
using System;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;

namespace Avalia.Urdal.API.Services.HangfireJobs.RecurringJobs
{
    public class ProductsToBePickedHangfireServices : IProductsToBePickedHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        public ProductsToBePickedHangfireServices(ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper)
        {
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task AvailableStockNotificationViaHangfire()
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            List<string> allowedTenants = new List<string>() { "processdrive", "processdrive_com", "avalia_no", "scanliftmaskin_no", "nosoas_no" };

            var allTenants = await adminDBRepository.GetMultiple(x => allowedTenants.Contains(x.Domain));

            if (allTenants.Any())
            {
                foreach (var tenant in allTenants)
                {
                    try
                    {
                        IDBRepository<Warehouse> _warehouseManipulations = new DBRepository<Warehouse>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<User> _userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<OrderOverview> _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<CommonSetting> _commonConfigRepository = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        var systemConfig = await _systemConfigV2Repository.GetSingle(x => x.KeyName == Constants.SENDNOTIFICATION_ABOUT_SALEORDER);
                        bool canSendNotification = bool.TryParse(systemConfig?.Value, out var parsed) && parsed;

                        if (canSendNotification)
                        {
                            List<StockPickReportForMail> stockPickReportForMail = new List<StockPickReportForMail>();
                            var productsToBePicked = await GenerateReportToBePickedFromBackOrder(tenant.DBName, new StockPickFilter(), true);


                            var allWarehouses = await _warehouseManipulations.GetAll();
                            var allUsers = await _userRepository.GetAll();
                            var commonConfig = await _commonConfigRepository.GetSingle(x => x.Id != 0);

                            List<int> overviewIds = new List<int>();

                            if (productsToBePicked != null && productsToBePicked.Any())
                            {
                                foreach (var saleOrderObj in productsToBePicked)
                                {
                                    foreach (var productObj in saleOrderObj.Products)
                                    {
                                        StockPickReportForMail pickReportForMail = _mapper.Map<StockPickReportForMail>(saleOrderObj);
                                        _mapper.Map(productObj, pickReportForMail);

                                        var warehouseObj = allWarehouses.FirstOrDefault(x => x.Id == productObj.WarehouseId);
                                        if (warehouseObj != null)
                                        {
                                            pickReportForMail.WarehouseResponsibleMail = warehouseObj.NotificationMail;
                                            if (warehouseObj.ResponsibleId != 0)
                                            {
                                                var responsibleObj = allUsers.FirstOrDefault(x => x.Id == warehouseObj.ResponsibleId);
                                                if (responsibleObj != null)
                                                {
                                                    pickReportForMail.WarehouseNotificationMail = responsibleObj.Email;
                                                }
                                            }
                                        }

                                        stockPickReportForMail.Add(pickReportForMail);
                                    }
                                }
                            }


                            if (stockPickReportForMail != null && stockPickReportForMail.Count > 0)
                            {
                                Dictionary<string, List<string>> emailContents = new Dictionary<string, List<string>>();

                                var byWarehouse = stockPickReportForMail.GroupBy(x => x.WarehouseId);
                                foreach (var item in byWarehouse)
                                {
                                    var warehouseData = item.FirstOrDefault();

                                    HashSet<string> warehouseEmailSet = new HashSet<string>();

                                    if (!string.IsNullOrEmpty(warehouseData.WarehouseNotificationMail))
                                    {
                                        warehouseEmailSet.Add(warehouseData.WarehouseNotificationMail);
                                    }
                                    if (!string.IsNullOrEmpty(warehouseData.WarehouseResponsibleMail))
                                    {
                                        warehouseEmailSet.Add(warehouseData.WarehouseResponsibleMail);
                                    }

                                    if (warehouseEmailSet.Any())
                                    {
                                        string warehouseContent = emailContentConstruction(item.ToList());

                                        var itemIds = item.Select(x => x.OrderItemId).ToList();
                                        overviewIds.AddRange(itemIds); // Adding this because, same product shouldn't be sent again!

                                        foreach (var email in warehouseEmailSet)
                                        {
                                            if (!emailContents.ContainsKey(email))
                                            {
                                                emailContents[email] = new List<string>();
                                            }

                                            emailContents[email].Add(warehouseContent);
                                        }
                                    }
                                }

                                foreach (var emailEntry in emailContents)
                                {
                                    string email = emailEntry.Key;
                                    if (!string.IsNullOrEmpty(email))
                                    {
                                        string warehouseContent = htmlHeadContent();
                                        warehouseContent += string.Join("<br />", emailEntry.Value);
                                        warehouseContent += htmlFootContent();

                                        string companyName = commonConfig != null ? commonConfig.PartyName : string.Empty;
                                        string subject = $"{companyName} Ordre klare for plukk";

                                        MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { email }, null, null, subject, warehouseContent, null);

                                        _logger.LogInfo($"Ordre klare for plukk sent TO: {email}");
                                    }
                                }

                                // update orderoverviewitem that, mail has been sent!
                                if (overviewIds.Any())
                                {
                                    var orderOverviewRecords = await _orderOverviewRepository.GetMultiple(x => overviewIds.Contains(x.Id));
                                    foreach (var item in orderOverviewRecords)
                                    {
                                        item.NotifiedUserForPicking = true;
                                        await _orderOverviewRepository.Update(item);
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"ProductsToBePickedHangfireServices: AvailableStockNotificationViaHangfire() -> Error: {ex.Message}, {ex.ToString()}");
                    }
                }
            }
        }

        private string htmlHeadContent()
        {
            string content = @"<!DOCTYPE html>
                        <html lang='en'>
                        <head>
                          <meta charset='utf-8'>
                          <meta name='viewport' content='width=device-width, initial-scale=1'>
                          <style>
                            body {
                                font-family: -apple-system,BlinkMacSystemFont,Segoe UI,Roboto,Oxygen,Ubuntu,Cantarell,Fira Sans,Droid Sans,Helvetica Neue,sans-serif;
                            }
                          	th {
                                border-color: #e2e8f0;
                                border-style: solid;
                                border-width: 1px 1px 2px;
                                background: #f8f8f8;
                            }
                            td {
                                border: 1px solid #e2e8f0;
                            }
                          </style>
                        </head>
                        <body>
                        <div class='container'>
                          <p>Hei</p><p>Følgende ordre er klare for plukk</p> <br>";
            return content;
        }
        private string htmlFootContent()
        {
            string webUrl = _configuration["WebUrl"];
            string content = $"Du vil finne rapport her: <br> {webUrl}warehouse_reports?reportType=5</div></body></html>";
            return content;
        }

        private string emailContentConstruction(List<StockPickReportForMail> productsToBePicked)
        {
            string webUrl = _configuration["WebUrl"];
            var groupBySaleOrderId = productsToBePicked.GroupBy(x => x.SaleOrderId);
            string mailBody = "";
            foreach (var saleOrder in groupBySaleOrderId)
            {
                var saleOrderObj = saleOrder.FirstOrDefault();
                mailBody += "<table border='0' cellpadding='0' cellspacing='0' width='50%' style='width: 60%;max - width:60%;'>";
                mailBody += "<tbody>";
                mailBody += "<tr>";
                mailBody += $"<th align='left'><a href='{webUrl}orders/2132/detail' target='_blank'>{saleOrderObj.SaleOrderNumber}</a></th>";
                mailBody += $"<th align='left' colspan=\"2\">{saleOrderObj.SaleOrderCustomerName}</th>";
                mailBody += "</tr>";

                foreach (var item in saleOrder)
                {
                    string soldQty = item.Qty != 0 ? CommonHelper.FormatNumberToNorwegianFormat(Math.Round((item.Qty ?? 0), 2, MidpointRounding.AwayFromZero)) : "0,00";
                    mailBody += "<tr>";
                    mailBody += $"<td align='left' width=\"20%\">{item.ProductNumber}</td>";
                    mailBody += $"<td align='left' width=\"65%\">{item.ProductName}</td>";
                    mailBody += $"<td align='right' width=\"15%\">{soldQty}</td>";
                    mailBody += "</tr>";

                }
                mailBody += "</tbody>";
                mailBody += "</table> <br>";
            }

            return mailBody;
        }

        public async Task<List<StockPickReport>> GenerateReportToBePickedFromBackOrder(string dbName, StockPickFilter filter, bool isMail)
        {
            List<StockPickReport> stockPickReports = new List<StockPickReport>();

            List<OrderOverview> toBePickedList = new List<OrderOverview>();

            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<Invoice> _invoiceRepository = new DBRepository<Invoice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<OrderOverview> _orderOverviewManipulations = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<WarehouseReceivedOrder> _receivedOrderManipulations = new DBRepository<WarehouseReceivedOrder>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Order> _saleOrdersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Customer> _customerManipulations = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Stock> _stockManipulations = new DBRepository<Stock>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Warehouse> _warehouseManipulations = new DBRepository<Warehouse>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var invoicesInDraft = await _invoiceRepository.GetMultiple(x => (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) && x.Status == Constants.INVOICE_STATUS_DRAFT);
            List<int> draftInvoices = new List<int>();
            if (invoicesInDraft != null && invoicesInDraft.Count() > 0)
            {
                draftInvoices = invoicesInDraft.Select(x => x.Id).ToList();
            }

            // take entries that are not picked!
            var orderOverviewItems = await _orderOverviewManipulations.GetMultiple(x =>
                                                        ((x.Invoice_Id == null || x.Invoice_Id == 0) || (x.Invoice_Id != null && draftInvoices.Contains((int)x.Invoice_Id))) &&
                                                        (x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false) &&
                                                        x.Qty > 0 &&
                                                        x.Product_Id.HasValue && x.Product_Id > 0 &&
                                                        x.SupplierId.HasValue && x.SupplierId > 0 &&
                                                        x.WarehouseId != null && x.WarehouseId > 0 &&
                                                        x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT
                                                    );

            if (filter.SaleOrderIds != null && filter.SaleOrderIds.Count() > 0)
            {
                orderOverviewItems = orderOverviewItems.Where(x => filter.SaleOrderIds.Contains(x.Order_Id));
            }

            if (filter.WarehouseIds != null && filter.WarehouseIds.Count() > 0)
            {
                orderOverviewItems = orderOverviewItems.Where(x => x.WarehouseId != null && x.WarehouseId > 0 && filter.WarehouseIds.Contains(x.WarehouseId ?? 0));
            }

            var involvedWarhouseItems = orderOverviewItems.Select(x => x.SupplierOrderItemIdRef).ToList();
            if (involvedWarhouseItems == null) involvedWarhouseItems = new List<int?>();

            var receivedOrders = await _receivedOrderManipulations.GetMultipleWithProjection<DTO_WarehouseReceivedOrderSimplifiedModel>(x => involvedWarhouseItems.Contains(x.OrderItemId));

            var involvedProducts = orderOverviewItems.Select(x => x.Product_Id).Distinct().ToList();
            if (involvedProducts == null) involvedProducts = new List<int?>();

            var involvedSaleOrders = orderOverviewItems.Select(x => x.Order_Id).Distinct().ToList();
            if (involvedSaleOrders == null) involvedSaleOrders = new List<int>();

            var saleOrders = await _saleOrdersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointId>(x => involvedSaleOrders.Contains(x.Id));
            if (saleOrders == null) saleOrders = new List<DTO_OrderSimplifiedModelWithParticipantsAndSharePointId>();

            var involvedCustomerIds = saleOrders.Select(x => x.CustomerId).Distinct().ToList();
            if (involvedCustomerIds == null) involvedCustomerIds = new List<int>();

            var allCustomers = await _customerManipulations.GetMultipleWithProjection<DTO_CustomerSimplifiedModel>(x => involvedCustomerIds.Contains(x.Id));
            if (allCustomers == null) allCustomers = new List<DTO_CustomerSimplifiedModel>();

            var mainStocks = await _stockManipulations.GetMultiple(x => involvedProducts.Contains(x.ProductId));

            if (orderOverviewItems != null)
            {
                var groupByProduct = orderOverviewItems.OrderByDescending(x => x.SupplierOrderItemIdRef).GroupBy(x => new { x.Product_Id, x.Order_Id });

                foreach (var productList in groupByProduct)
                {
                    var qtyReserved = productList.Sum(x => x.Qty);
                    var availableStock = mainStocks.Where(x => x.ProductId == productList.Key.Product_Id);
                    var qtyOnStock = (availableStock.Sum(x => x.OnStock));

                    decimal? availableQty = qtyOnStock;

                    foreach (var materialProduct in productList)
                    {
                        var qtyToPicked = materialProduct.Qty;
                        if (availableQty > 0)
                        {
                            if (materialProduct.SupplierOrderItemIdRef != null && materialProduct.SupplierOrderItemIdRef > 0)
                            {
                                var stockList = receivedOrders.Where(x => x.OrderItemId == materialProduct.SupplierOrderItemIdRef);
                                var totalReceivedStock = stockList.Sum(x => x.ReceivedQty + x.AdjustedQty);

                                if (totalReceivedStock > 0)
                                {
                                    // take the stock from WRO table for which we have direct connection!
                                    qtyToPicked -= totalReceivedStock;
                                    availableQty -= totalReceivedStock;
                                }
                                if (qtyToPicked > 0 && qtyToPicked <= availableQty)
                                {
                                    // we have enough stock
                                    availableQty -= qtyToPicked;
                                    qtyToPicked = 0;
                                }

                                if (qtyToPicked == 0)
                                {
                                    toBePickedList.Add(materialProduct);
                                }
                            }
                            else if (materialProduct.Qty <= availableQty)
                            {
                                // it is not directly ordered from sale order!
                                toBePickedList.Add(materialProduct);
                                availableQty -= materialProduct.Qty;
                            }
                        }
                    }
                }
            }

            if (toBePickedList != null)
            {
                var allWarehouses = await _warehouseManipulations.GetAllWithProjection<DTO_WarehouseSimplifiedModel>();

                var finalReportList = toBePickedList.GroupBy(x => x.Order_Id);
                foreach (var saleOrder in finalReportList)
                {
                    var saleOrderObj = saleOrders.FirstOrDefault(x => x.Id == saleOrder.Key);
                    StockPickReport pickReport = new StockPickReport();
                    pickReport.SaleOrderId = saleOrder.Key;
                    if (saleOrderObj != null)
                    {
                        pickReport.SaleOrderNumber = saleOrderObj.Number ?? 0;
                        pickReport.SaleOrderLeadId = saleOrderObj.ProjectLead_Id ?? 0;
                        pickReport.SaleOrderParticipant = saleOrderObj.Participant;
                        pickReport.SaleOrderResponsible = saleOrderObj.Responsible_Id ?? 0;
                        pickReport.SaleOrderSharepointId = saleOrderObj.SharePoint_Id;
                        pickReport.SaleOrderStatus = saleOrderObj.Status ?? 0;

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == saleOrderObj.CustomerId);
                        if (customerObj != null)
                        {
                            pickReport.SaleOrderCustomerName = customerObj.Name;
                        }

                    }
                    pickReport.Products = new List<StockPickReportProduct>();
                    foreach (var orderItem in saleOrder)
                    {
                        bool isMailAndExcludedSent = isMail ? orderItem.NotifiedUserForPicking != true : true;
                        if (isMailAndExcludedSent)
                        {
                            StockPickReportProduct stockPickReport = new StockPickReportProduct();
                            stockPickReport.ProductId = orderItem.Product_Id ?? 0;
                            stockPickReport.Qty = orderItem.Qty;
                            stockPickReport.OrderItemId = orderItem.Id;
                            stockPickReport.ProductNumber = orderItem.Number;
                            stockPickReport.ProductName = orderItem.Description;
                            stockPickReport.WarehouseId = orderItem.WarehouseId;

                            if (allWarehouses != null && allWarehouses.Any())
                            {
                                var warehouseObj = allWarehouses.FirstOrDefault(x => x.Id == stockPickReport.WarehouseId);
                                if (warehouseObj != null)
                                {
                                    stockPickReport.WarehouseName = warehouseObj.Name;
                                }
                            }

                            pickReport.Products.Add(stockPickReport);
                        }
                    }
                    if (pickReport.Products.Count > 0)
                    {
                        stockPickReports.Add(pickReport);
                    }
                }
            }
            return stockPickReports.Where(x => x.SaleOrderNumber > 0).OrderBy(x => x.SaleOrderId).ToList();
        }
    }
}
