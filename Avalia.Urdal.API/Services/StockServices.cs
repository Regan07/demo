using AutoMapper;
using Avalia.Urdal.API._24SevenIntegration.AccountReference;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using GoApi.Reporting.Usage;
using Microsoft.AspNetCore.Http.Metadata;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services
{
    public class StockServices : IStockServices
    {
        private readonly IDBRepository<WarehouseOrder> _orderManipulations;
        private readonly IDBRepository<UnitMatrix> _unitMatrixManipulations;
        private readonly IDBRepository<ProductUnit> _unitManipulations;
        private readonly IDBRepository<WarehouseOrderItem> _orderItemsManipulations;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IDBRepository<WarehouseAdjustOrder> _adjustOrdersManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<ProductStockHistory> _stockHistoryManipulations;
        private readonly IDBRepository<OrderOverview> _orderMaterialManipulations;
        private readonly IDBRepository<Order> _customerOrderManipulations;
        private readonly IDBRepository<Customer> _customerManipulations;
        private readonly IDBRepository<ProductSupplier> _productSupplierManipulations;
        private readonly IDBRepository<WarehousePurchaseOrder> _purchaseOrdersManipulations;
        private readonly IDBRepository<OrderProduct> _orderProductsRepository;
        private readonly IDBRepository<ProductWorkFlow> _productWorkFlowRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigSettings;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;

        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<ProductGroup> _productGroupManipulations;
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationsManipulations;

        private readonly IDBRepository<ProductStockTracking> _productStocksTrackingRepository;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryRepository;
        private readonly IDBRepository<Currency> _currenciesRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<Translation> _transaltionRepository;

        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationsManipulations;
        private readonly IDBRepository<SupplierOrderCostHistory> _supplierOrderCostHistoryManipulations;
        private readonly IDBRepository<StockSnapshot> _stockSnapshotManipulations;
        private readonly IDBRepository<StockSnapshotPrice> _stockSnapshotPricesManipulations;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;

        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IMapper _mapper;
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly IWarehouseServices _warehouseServices;
        private readonly IFIFOCostCalculationServices _fifoCostCalculationServices;
        private readonly IMailServices _mailServices;

        public StockServices(IDBRepository<WarehouseOrder> orderManipulations,
            IDBRepository<WarehouseOrderItem> orderItemsManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<ProductStockHistory> stockHistoryManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<UnitMatrix> unitMatrixManipulations,
            IDBRepository<Warehouse> warehouseManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationsManipulations,
            IDBRepository<WarehouseAdjustOrder> adjustOrdersManipulations,
            IDBRepository<WarehousePurchaseOrder> purchaseOrdersManipulations,
            IDBRepository<OrderOverview> orderMaterialManipulations,
            IDBRepository<Order> customerOrderManipulations,
            IDBRepository<Customer> customerManipulations,
            IDBRepository<ProductStockTracking> productStocksTrackingRepository,
            IDBRepository<ProductSupplier> productSupplierManipulations,
            IDBRepository<Currency> currenciesRepository,
            IDBRepository<ProductGroup> productGroupManipulations,
            IDBRepository<ProductUnit> unitManipulations,
            IDBRepository<OrderProduct> orderProductsRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<Translation> transaltionRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<ProductWorkFlow> productWorkFlowRepository,
            IDBRepository<SystemConfiguration> systemConfigSettings,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<ProductStockHistory> productStockHistoryRepository,
            IDBRepository<ProductWarehouseLocation> productWarehouseLocationsManipulations,
            IDBRepository<SupplierOrderCostHistory> supplierOrderCostHistoryManipulations,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<StockSnapshot> stockSnapshotManipulations,
            IDBRepository<StockSnapshotPrice> stockSnapshotPricesManipulations,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IFIFOCostCalculationServices fifoCostCalculationServices,
            ISmtpMailboxServices smtpMailboxServices,
            IMapper mapper,
            ILoggerManager logger,
            IAuthServices authServices,
            IOrderOverviewServices orderOverviewServices,
            ISyncForIntegrations syncForIntegrations,
            IWarehouseServices warehouseServices,
            IMailServices mailServices)
        {
            _unitMatrixManipulations = unitMatrixManipulations;
            _orderManipulations = orderManipulations;
            _orderItemsManipulations = orderItemsManipulations;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _stockManipulations = stockManipulations;
            _stockHistoryManipulations = stockHistoryManipulations;
            _productManipulations = productManipulations;
            _warehouseManipulations = warehouseManipulations;
            _warehouseLocationsManipulations = warehouseLocationsManipulations;
            _adjustOrdersManipulations = adjustOrdersManipulations;
            _orderMaterialManipulations = orderMaterialManipulations;
            _customerOrderManipulations = customerOrderManipulations;
            _customerManipulations = customerManipulations;
            _productStocksTrackingRepository = productStocksTrackingRepository;
            _productGroupManipulations = productGroupManipulations;
            _productSupplierManipulations = productSupplierManipulations;
            _purchaseOrdersManipulations = purchaseOrdersManipulations;
            _currenciesRepository = currenciesRepository;
            _orderProductsRepository = orderProductsRepository;
            _unitManipulations = unitManipulations;
            _transaltionRepository = transaltionRepository;
            _smtpMailboxServices = smtpMailboxServices;
            _currencyRepository = currencyRepository;
            _productStockHistoryRepository = productStockHistoryRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _mapper = mapper;
            _logger = logger;
            _authServices = authServices;
            _orderOverviewServices = orderOverviewServices;
            _syncForIntegrations = syncForIntegrations;
            _warehouseServices = warehouseServices;
            _invoicesRepository = invoicesRepository;
            _productWarehouseLocationsManipulations = productWarehouseLocationsManipulations;
            _supplierOrderCostHistoryManipulations = supplierOrderCostHistoryManipulations;
            _currencyListRepository = currencyListRepository;
            _stockSnapshotManipulations = stockSnapshotManipulations;
            _stockSnapshotPricesManipulations = stockSnapshotPricesManipulations;
            _orderStatusListRepository = orderStatusListRepository;

            _dBProcedureRepository = dBProcedureRepository;
            _fifoCostCalculationServices = fifoCostCalculationServices;
            _productWorkFlowRepository = productWorkFlowRepository;
            _systemConfigSettings = systemConfigSettings;
            _fifoCostCalculationServices = fifoCostCalculationServices;
            _mailServices = mailServices;
        }

        public async Task<List<StockWrapper>> GetStockIndex(StockListFilter filter, List<StockPaginationResult> procedureStocks)
        {
            List<StockWrapper> stocks = new List<StockWrapper>();
            IEnumerable<Stock> allStocks = new List<Stock>();

            bool isFilterApplied = false;

            //filter stocks
            if (filter.Warehouse != null && filter.Warehouse != 0)
            {
                allStocks = await _stockManipulations.GetMultiple(x => x.WarehouseId == filter.Warehouse);
                isFilterApplied = true;
            }
            else if (filter.WarehouseIds != null && filter.WarehouseIds.Any())
            {
                allStocks = await _stockManipulations.GetMultiple(x => filter.WarehouseIds.Contains(x.WarehouseId));
            }
            else
            {
                allStocks = await _stockManipulations.GetAll();
            }

            if (filter.LocationIds != null && filter.LocationIds.Any())
            {
                allStocks = allStocks.Where(x => filter.LocationIds.Contains(x.LocationId));
            }
            if (!string.IsNullOrEmpty(filter.LocationSearchTerm))
            {
                isFilterApplied = true;
            }

            var allWarehouse = await _warehouseManipulations.GetAllWithProjection<DTO_WarehouseSimplifiedModel>();
            var allReceivedOrders = await _receivedOrdersManipulations.GetAllWithProjection<DTO_WarehouseReceivedOrderSimplifiedModel>();

            var allOrders = await _orderManipulations.GetMultipleWithProjection<DTO_WarehouseOrderSimplifiedModelWithWarehouseId>(x => x.Type.Equals(Constants.ORDER_TYPE_SUPPLIER) &&
                (x.Status.Equals(Constants.ORDER_STATE_ORDERED) || x.Status.Equals(Constants.ORDER_STATE_READY) ||
                x.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS) || x.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED)));

            List<int> warehouseIds = new List<int>();
            //warehouse filter
            if (filter.Warehouse != null && filter.Warehouse != 0)
            {
                allOrders = allOrders.Where(x => x.WarehouseId == filter.Warehouse).ToList();
                warehouseIds.Add(filter.Warehouse ?? 0);
            }
            else if (filter.WarehouseIds != null && filter.WarehouseIds.Count() > 0)
            {
                allWarehouse = allWarehouse.Where(x => filter.WarehouseIds.Contains(x.Id));
                warehouseIds.AddRange(filter.WarehouseIds);
            }

            List<int> filterProductIds = new List<int>();
            if (filter.ProductId != null && filter.ProductId > 0)
            {
                filterProductIds.Add(filter.ProductId ?? 0);
            }
            if (filter.ProductIds != null && filter.ProductIds.Count() > 0)
            {
                filterProductIds.AddRange(filter.ProductIds);
            }

            var getAllOrderMaterials = await _dBProcedureRepository.GetOrderOverviewForStockListPage(filterProductIds, warehouseIds, filter.LocationIds);

            var allWareHouseLocations = await _warehouseLocationsManipulations.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModelWithWarehouseId>();


            List<int> allOrderIds = new List<int>();
            if (allOrders != null)
            {
                allOrderIds = allOrders.Select(x => x.Id).ToList();
            }
            var allOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => allOrderIds.Contains(x.OrderId));

            IEnumerable<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference> reservedWarehouseOrderItems = null;
            if (filter.ProductId != null && filter.ProductId != 0)
            {
                //it is enough to take this only when filter is applied for a particular product
                reservedWarehouseOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference>(x => x.ProductId == filter.ProductId && x.SaleOrderId != null && x.SaleOrderId != 0 && x.SaleOrderlineId != null && x.SaleOrderlineId != 0);
                if (reservedWarehouseOrderItems != null && reservedWarehouseOrderItems.Count() > 0 && getAllOrderMaterials != null && getAllOrderMaterials.Count() > 0)
                {
                    //apply this logic to omit the invoiced orderlines from showing on stock
                    var orderOverviewIds = getAllOrderMaterials.Select(x => x.Id);
                    reservedWarehouseOrderItems = reservedWarehouseOrderItems.Where(x => orderOverviewIds.Contains((int)x.SaleOrderlineId));
                }
            }

            var availableStocks = procedureStocks;
            if (availableStocks != null && availableStocks.Count > 0)
            {
                foreach (var item in availableStocks)
                {
                    StockWrapper product = _mapper.Map<StockWrapper>(item);

                    var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.Product_Id == product.ProductId);
                    // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                    var qty = getCustomerOrderMaterials.Sum(x => (x.Qty ?? 0));
                    List<int> customerOrders = getCustomerOrderMaterials.Select(x => x.Order_Id).Distinct().ToList();
                    product.OnCustomerOrder = qty;
                    product.ListOfCustomerOrders = customerOrders;
                    product.StocksPerLocation = new List<StockPerLocation>();

                    var currentProductStocks = allStocks.Where(x => x.ProductId == item.ProductId);

                    var groupedByLocation = currentProductStocks.GroupBy(x => x.LocationId).ToList();
                    foreach (var itemByLocation in groupedByLocation)
                    {
                        var locationObj = allWareHouseLocations.FirstOrDefault(x => x.Id == itemByLocation.Key);
                        var listOfBatches = new List<DTO_WarehouseReceivedOrderSimplifiedModel>();
                        if (locationObj != null)
                        {
                            listOfBatches = allReceivedOrders.Where(x => x.ProductId == product.ProductId && x.WarehouseId == locationObj.WarehouseId && x.LocationId == locationObj.Id).ToList();
                            listOfBatches = listOfBatches.OrderBy(x => x.BatchNumber).ToList();
                        }

                        var groupedByWareHouse = itemByLocation.GroupBy(x => x.WarehouseId);
                        foreach (var itemByWarehouse in groupedByWareHouse)
                        {
                            foreach (var entry in itemByWarehouse)
                            {
                                List<ReceivedOrderWrapper> receivedOrderWrappers = new List<ReceivedOrderWrapper>();
                                var warehouseObj = allWarehouse.FirstOrDefault(x => x.Id == entry.WarehouseId);
                                if (locationObj != null && warehouseObj != null)
                                {
                                    StockPerLocation stockPerLocation = new StockPerLocation();
                                    stockPerLocation.LocationId = locationObj.Id;
                                    stockPerLocation.LocationName = locationObj.Name;
                                    stockPerLocation.WarehouseId = warehouseObj.Id;
                                    stockPerLocation.WarehouseName = warehouseObj.Name;
                                    // Add batch number onstock details
                                    var groupedByBatch = listOfBatches.Where(x => x.WarehouseId == warehouseObj.Id && x.LocationId == locationObj.Id).GroupBy(x => x.BatchNumber).ToList();
                                    foreach (var batch in groupedByBatch)
                                    {
                                        if (!string.IsNullOrEmpty(batch.Key))
                                        {
                                            var getListOfQty = batch.Where(x => x.BatchNumber == batch.Key).ToList();
                                            var getOnStock = getListOfQty.Sum(x => x.ReceivedQty + x.AdjustedQty);
                                            // var getListOnCustomerOrder = getAllOrderMaterials.Where(x => !x.IsApproved && x.ProductId == entry.ProductId && x.WarehouseId == entry.WarehouseId && x.LocationId == entry.LocationId && x.BatchNumber == batch.Key);

                                            var getListOnCustomerOrderPerBatch = getAllOrderMaterials
                                                                                            .Select(x => new
                                                                                            {
                                                                                                x.Qty,
                                                                                                x.Product_Id,
                                                                                                x.WarehouseId,
                                                                                                x.LocationId,
                                                                                                BatchNumbers = !string.IsNullOrEmpty(x.BatchNumber) ? JsonDocument.Parse(x.BatchNumber).RootElement.EnumerateArray().Select(element => element.GetString()).ToList() : new List<string>()
                                                                                            })
                                                                                            .Where(x => x.Product_Id == item.ProductId && x.WarehouseId == entry.WarehouseId && x.LocationId == entry.LocationId && x.BatchNumbers.Contains(batch.Key));

                                            // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                                            var onCustomerQtyPerBatch = getListOnCustomerOrderPerBatch.Sum(x => (x.Qty ?? 0));

                                            //if (getOnStock > 0)
                                            //{
                                            decimal OnCustomerOrderVal = 0;
                                            OnCustomerOrderVal = onCustomerQtyPerBatch;
                                            receivedOrderWrappers.Add(new ReceivedOrderWrapper { BatchNumber = batch.Key, OnStock = getOnStock, OnCustomerOrder = OnCustomerOrderVal });
                                            stockPerLocation.ReceivedOrderWithBatches = receivedOrderWrappers;
                                            // }
                                        }
                                    }

                                    List<int> saleOrderIdsToReadNumbers = new List<int>();
                                    //do this logic only when filter is applied for a single product
                                    if (filter.ProductId != null && filter.ProductId != 0 && reservedWarehouseOrderItems != null && reservedWarehouseOrderItems.Count() > 0)
                                    {
                                        foreach (var reservedWarehouseOrderItem in reservedWarehouseOrderItems)
                                        {
                                            var receivedOrderItems = listOfBatches.Where(x => x.OrderItemId == reservedWarehouseOrderItem.Id);
                                            if (receivedOrderItems != null && receivedOrderItems.Count() > 0)
                                            {
                                                var sumOfStock = receivedOrderItems.Sum(x => x.ReceivedQty + x.AdjustedQty);
                                                if (sumOfStock != null && sumOfStock != 0)
                                                {
                                                    var itemsWithoutBatch = receivedOrderItems.Where(x => string.IsNullOrEmpty(x.BatchNumber));
                                                    if (itemsWithoutBatch != null && itemsWithoutBatch.Count() > 0)
                                                    {
                                                        var sumOfStockForItemsWithoutBatch = itemsWithoutBatch.Sum(x => x.ReceivedQty + x.AdjustedQty);
                                                        if (sumOfStockForItemsWithoutBatch != null && sumOfStockForItemsWithoutBatch != 0)
                                                        {
                                                            var getListOnCustomerOrderPerBatch = getAllOrderMaterials.Where(x => x.Order_Id == reservedWarehouseOrderItem.SaleOrderId && x.Product_Id == item.ProductId && x.WarehouseId == entry.WarehouseId && x.LocationId == entry.LocationId);
                                                            // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                                                            var onCustomerQtyPerBatch = getListOnCustomerOrderPerBatch.Sum(x => (x.Qty ?? 0));

                                                            var receivedOrderPerSaleOrder = new ReceivedOrderWrapper { SaleOrderId = reservedWarehouseOrderItem.SaleOrderId, OnStock = sumOfStockForItemsWithoutBatch, OnCustomerOrder = onCustomerQtyPerBatch };
                                                            if (stockPerLocation.ReceivedOrderWithSaleOrderReferences == null)
                                                            {
                                                                stockPerLocation.ReceivedOrderWithSaleOrderReferences = new List<ReceivedOrderWrapper>();
                                                            }
                                                            stockPerLocation.ReceivedOrderWithSaleOrderReferences.Add(receivedOrderPerSaleOrder);
                                                            saleOrderIdsToReadNumbers.Add((int)reservedWarehouseOrderItem.SaleOrderId);
                                                        }
                                                    }
                                                    var itemsWithBatchNumber = receivedOrderItems.Where(x => !string.IsNullOrEmpty(x.BatchNumber));
                                                    if (itemsWithBatchNumber != null && itemsWithBatchNumber.Count() > 0 && stockPerLocation.ReceivedOrderWithBatches.Count > 0)
                                                    {
                                                        var groupedByBatchNumberList = itemsWithBatchNumber.GroupBy(x => x.BatchNumber);
                                                        foreach (var groupedByBatchNumber in groupedByBatchNumberList)
                                                        {
                                                            var stockPerPerlocationObj = stockPerLocation.ReceivedOrderWithBatches.FirstOrDefault(x => x.BatchNumber == groupedByBatchNumber.Key);
                                                            if (stockPerPerlocationObj != null)
                                                            {
                                                                stockPerPerlocationObj.SaleOrderId = reservedWarehouseOrderItem.SaleOrderId;
                                                                saleOrderIdsToReadNumbers.Add((int)reservedWarehouseOrderItem.SaleOrderId);
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    //set sale order number for reserved stock items
                                    if (saleOrderIdsToReadNumbers != null && saleOrderIdsToReadNumbers.Count > 0)
                                    {
                                        var saleOrderObjs = await _customerOrderManipulations.GetMultipleWithProjection<DTO_OrderSimplifiedModel>(x => saleOrderIdsToReadNumbers.Contains(x.Id));
                                        foreach (var saleOrderObj in saleOrderObjs)
                                        {
                                            if (stockPerLocation.ReceivedOrderWithSaleOrderReferences != null && stockPerLocation.ReceivedOrderWithSaleOrderReferences.Count > 0)
                                            {
                                                var saleOrderReferenceStocks = stockPerLocation.ReceivedOrderWithSaleOrderReferences.Where(x => x.SaleOrderId != null && x.SaleOrderId == saleOrderObj.Id);
                                                foreach (var saleOrderReferenceStock in saleOrderReferenceStocks)
                                                {
                                                    saleOrderReferenceStock.SaleOrderNumber = saleOrderObj.Number;
                                                }
                                            }
                                            if (stockPerLocation.ReceivedOrderWithBatches != null && stockPerLocation.ReceivedOrderWithBatches.Count > 0)
                                            {
                                                var saleOrderReferenceStocks = stockPerLocation.ReceivedOrderWithBatches.Where(x => x.SaleOrderId != null && x.SaleOrderId == saleOrderObj.Id);
                                                foreach (var saleOrderReferenceStock in saleOrderReferenceStocks)
                                                {
                                                    saleOrderReferenceStock.SaleOrderNumber = saleOrderObj.Number;
                                                }
                                            }
                                        }
                                    }

                                    var getOnStockOnLocation = itemByWarehouse.Sum(x => x.OnStock);
                                    stockPerLocation.OnStock = getOnStockOnLocation;
                                    var getListOnCustomerOrder = getAllOrderMaterials.Where(x => x.Product_Id == item.ProductId && x.WarehouseId == entry.WarehouseId && x.LocationId == entry.LocationId);
                                    // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                                    var onCustomerQty = getListOnCustomerOrder.Sum(x => (x.Qty ?? 0));
                                    stockPerLocation.OnCustomerOrder = onCustomerQty;
                                    stockPerLocation.Available = getOnStockOnLocation;
                                    product.StocksPerLocation.Add(stockPerLocation);
                                }
                            }
                        }
                    }
                    stocks.Add(product);
                }


            }

            // _logger.LogInfo("Before calculating on_order" + DateTime.Now.ToString());

            //calculate on_order with all ordered or partially received items
            if (allOrderItems != null && allOrderItems.Any())
            {
                var allProductSuppliers = await _productSupplierManipulations.GetAllWithProjection<DTO_ProductSupplierSimplifiedModel>();
                var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModel>();

                var productIds = availableStocks.Select(x => x.ProductId);
                allOrderItems = allOrderItems.Where(x => productIds.Contains(x.ProductId)).ToList();
                foreach (var item in allOrderItems)
                {
                    var orderObj = allOrders.FirstOrDefault(x => x.Id == item.OrderId);
                    if (orderObj != null)
                    {
                        var existingObj = stocks.FirstOrDefault(x => x.ProductId == item.ProductId);
                        if (existingObj == null)
                        {
                            var productObj = availableStocks.FirstOrDefault(x => x.Id == item.ProductId);
                            if (productObj != null)
                            {
                                StockWrapper product = new StockWrapper();
                                product.ProductId = productObj.Id;
                                product.ProductNumber = productObj.ProductNumber;
                                product.Description = productObj.Description;
                                product.SaleUnitName = productObj.SaleUnitName;

                                var productSuppliers = allProductSuppliers.Where(x => x.ProductId == productObj.Id);
                                if (productSuppliers != null && productSuppliers.Count() > 0)
                                {
                                    var productSupplierObj = productSuppliers.OrderByDescending(x => x.IsMain).FirstOrDefault();
                                    if (productSupplierObj != null)
                                    {
                                        var supplier = allCustomers.FirstOrDefault(x => x.Id == productSupplierObj.SupplierId);
                                        if (supplier != null)
                                        {
                                            product.SupplierName = supplier.Name;
                                        }
                                        product.SupplierArticleNumber = productSupplierObj.ArticleNumber;
                                    }
                                }
                                // product.RetailPrice = productObj.RetailPrice;

                                product.StocksPerLocation = new List<StockPerLocation>();

                                var existingStockPerLocation = product.StocksPerLocation.FirstOrDefault(x => x.WarehouseId == orderObj.WarehouseId);
                                if (existingStockPerLocation == null)
                                {
                                    var warehouseObj = allWarehouse.FirstOrDefault(x => x.Id == orderObj.WarehouseId);
                                    if (warehouseObj != null)
                                    {
                                        StockPerLocation stockPerLocation = new StockPerLocation();
                                        stockPerLocation.LocationId = 0;
                                        stockPerLocation.LocationName = string.Empty;
                                        stockPerLocation.WarehouseId = warehouseObj.Id;
                                        stockPerLocation.WarehouseName = warehouseObj.Name;
                                        decimal unitQty = item.UnitQty ?? 0;
                                        stockPerLocation.OnOrder = (item.Qty * unitQty) - ((item.ReceivedQty ?? 0) * unitQty);
                                        if (stockPerLocation.OnOrder > 0)
                                        {
                                            if (stockPerLocation.WarehouseOrderIds == null) stockPerLocation.WarehouseOrderIds = new List<int>();
                                            stockPerLocation.WarehouseOrderIds.Add(item.OrderId);
                                        }
                                        else
                                        {
                                            stockPerLocation.WarehouseOrderIds = new List<int>();
                                        }
                                        product.StocksPerLocation.Add(stockPerLocation);
                                    }

                                }
                                else
                                {
                                    if (existingStockPerLocation.WarehouseOrderIds == null) existingStockPerLocation.WarehouseOrderIds = new List<int>();
                                    decimal unitQty = item.UnitQty ?? 0;
                                    existingStockPerLocation.OnOrder = existingStockPerLocation.OnOrder + ((item.Qty * unitQty) - ((item.ReceivedQty ?? 0) * unitQty));
                                    if (existingStockPerLocation.OnOrder > 0)
                                    {
                                        existingStockPerLocation.WarehouseOrderIds.Add(item.OrderId);
                                    }
                                    else
                                    {
                                        existingStockPerLocation.WarehouseOrderIds = new List<int>();
                                    }

                                }

                                product.OnOrder = product.StocksPerLocation.Sum(x => x.OnOrder);
                                if (product.ListOfWarehouseOrders == null) product.ListOfWarehouseOrders = new List<int>();
                                if (product.StocksPerLocation != null)
                                {
                                    foreach (var stockObj in product.StocksPerLocation)
                                    {
                                        if (stockObj.WarehouseOrderIds != null)
                                        {
                                            var getIds = stockObj.WarehouseOrderIds.Select(x => x).ToList();
                                            foreach (var id in getIds)
                                            {
                                                var getIndex = product.ListOfWarehouseOrders.IndexOf(id);
                                                if (getIndex == -1) product.ListOfWarehouseOrders.Add(id);
                                            }
                                        }
                                    }
                                }
                                stocks.Add(product);
                            }
                        }
                        else
                        {
                            var existingStockPerLocation = existingObj.StocksPerLocation.FirstOrDefault(x => x.WarehouseId == orderObj.WarehouseId);
                            if (existingStockPerLocation == null)
                            {
                                // var locationObj = allWareHouseLocations.FirstOrDefault(x => x.Id == existingObj.Location_Id);
                                var warehouseObj = allWarehouse.FirstOrDefault(x => x.Id == orderObj.WarehouseId);
                                if (warehouseObj != null)
                                {
                                    StockPerLocation stockPerLocation = new StockPerLocation();
                                    stockPerLocation.LocationId = 0;// locationObj.Id;
                                    stockPerLocation.LocationName = string.Empty;// locationObj.Name;
                                    stockPerLocation.WarehouseId = warehouseObj.Id;
                                    stockPerLocation.WarehouseName = warehouseObj.Name;
                                    decimal unitQty = item.UnitQty ?? 0;
                                    stockPerLocation.OnOrder = (item.Qty * unitQty) - ((item.ReceivedQty ?? 0) * unitQty);
                                    if (stockPerLocation.OnOrder > 0)
                                    {
                                        if (stockPerLocation.WarehouseOrderIds == null) stockPerLocation.WarehouseOrderIds = new List<int>();
                                        stockPerLocation.WarehouseOrderIds.Add(item.OrderId);
                                    }
                                    else
                                    {
                                        stockPerLocation.WarehouseOrderIds = new List<int>();
                                    }
                                    existingObj.StocksPerLocation.Add(stockPerLocation);
                                }

                            }
                            else
                            {
                                if (existingStockPerLocation.WarehouseOrderIds == null) existingStockPerLocation.WarehouseOrderIds = new List<int>();
                                decimal unitQty = item.UnitQty ?? 0;
                                existingStockPerLocation.OnOrder = existingStockPerLocation.OnOrder + ((item.Qty * unitQty) - ((item.ReceivedQty ?? 0) * unitQty));
                                if (existingStockPerLocation.OnOrder > 0)
                                {
                                    existingStockPerLocation.WarehouseOrderIds.Add(item.OrderId);
                                }
                                else
                                {
                                    existingStockPerLocation.WarehouseOrderIds = new List<int>();
                                }
                            }

                            existingObj.OnOrder = existingObj.StocksPerLocation.Sum(x => x.OnOrder);
                            if (existingObj.ListOfWarehouseOrders == null) existingObj.ListOfWarehouseOrders = new List<int>();
                            if (existingObj.StocksPerLocation != null)
                            {
                                foreach (var stockObj in existingObj.StocksPerLocation)
                                {
                                    if (stockObj.WarehouseOrderIds != null)
                                    {
                                        var getIds = stockObj.WarehouseOrderIds.Select(x => x).ToList();
                                        foreach (var id in getIds)
                                        {
                                            var getIndex = existingObj.ListOfWarehouseOrders.IndexOf(id);
                                            if (getIndex == -1) existingObj.ListOfWarehouseOrders.Add(id);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }

            // _logger.LogInfo("After calculating on_order" + DateTime.Now.ToString());
            foreach (var item in stocks)
            {
                if (filter.LocationIds != null && filter.LocationIds.Any())
                {
                    item.StocksPerLocation = item.StocksPerLocation.Where(x => x.LocationId > 0 && filter.LocationIds.Contains(x.LocationId)).OrderBy(x => x.WarehouseName).ThenBy(x => x.LocationName).ToList();
                }
                else
                {
                    item.StocksPerLocation = item.StocksPerLocation.OrderBy(x => x.WarehouseName).ThenBy(x => x.LocationName).ToList();
                }

                // show only the warehouse and location when it has stock and reserved stock!
                if (item.StocksPerLocation != null)
                {
                    if (filter?.IncludeZeroStock != true)
                    {
                        item.StocksPerLocation = item.StocksPerLocation.Where(x => x.OnStock != 0 || x.OnCustomerOrder != 0).ToList();
                    }
                }
            }

            stocks = isFilterApplied ? stocks.Where(x => x.StocksPerLocation != null && x.StocksPerLocation.Any()).ToList() : stocks;

            return stocks;
        }

        public async Task<List<PackageProductWithSupplierName>> GetLowStockProposalData(List<int> supplierIds, int warehouseId)
        {
            var warehouseObj = await _warehouseManipulations.GetSingle(x => x.Id == warehouseId);

            if (warehouseObj == null)
            {
                throw new Exception("Warehouse not found...");
            }

            var productDefaultWarehouses = await _productWarehouseLocationsManipulations.GetMultiple(x => x.WarehouseId == warehouseObj.Id);

            var productIdsFromDefaultWarehoseLocations = productDefaultWarehouses.Select(x => x.ProductId).ToList();

            var getProductSuppliers = await _dBProcedureRepository.GetAllMainProductSuppliers(warehouseId);
            var getAllProductSuppliers = CommonHelper.Clone(getProductSuppliers);
            if (supplierIds != null && supplierIds.Any())
            {
                getProductSuppliers = getProductSuppliers.Where(x => supplierIds.Contains(x.SupplierId)).ToList();
            }

            var allProducts = await _productManipulations.GetMultiple(x => x.StockItem == true && x.IsNonStockableItem != true && productIdsFromDefaultWarehoseLocations.Contains(x.Id));

            var allWorkflows = await _productWorkFlowRepository.GetAll();

            List<int> allProductIds = new List<int>();
            List<int> totalProductIds = new List<int>();

            totalProductIds = allProducts.Select(x => x.Id).ToList(); // getProductSuppliers.Select(x => x.ProductId ?? 0).ToList();

            if (getProductSuppliers != null && getProductSuppliers.Any())
            {
                allProductIds = getProductSuppliers.Select(x => x.ProductId ?? 0).ToList();
            }

            List<int> productsWithNoSupplier = new List<int>();
            if (((supplierIds != null && supplierIds.Any() && supplierIds.Contains(-100)) || (supplierIds == null || supplierIds != null && supplierIds.Count == 0)))
            {
                var suppliersIds = getAllProductSuppliers.Select(x => (int)x.ProductId).ToList();
                productsWithNoSupplier = totalProductIds.Where(x => !suppliersIds.Contains(x)).ToList();
            }
            IEnumerable<DTO_OrderOverviewSimplifiedModelForLowStock> orderMaterials = new List<DTO_OrderOverviewSimplifiedModelForLowStock>();
            if (allProductIds.Any() || productsWithNoSupplier.Any())
            {
                var orderMaterialsList = await _dBProcedureRepository.GetMaterialsForLowStockProposal();
                orderMaterials = orderMaterialsList.Where(x => (allProductIds.Contains((int)x.Product_Id) || productsWithNoSupplier.Contains((int)x.Product_Id)));
            }
            IEnumerable<UnitMatrix> productUnitMatices = new List<UnitMatrix>();
            if (allProductIds.Any() || productsWithNoSupplier.Any())
            {
                var productUnitMaticesList = await _unitMatrixManipulations.GetAll();
                productUnitMatices = productUnitMaticesList.Where(x => (allProductIds.Contains((int)x.ProductId) || productsWithNoSupplier.Contains((int)x.ProductId)));

            }

            var getAllSupplierProducts = new List<Product>();
            if ((allProductIds != null && allProductIds.Any()) || (productsWithNoSupplier != null && productsWithNoSupplier.Any()))
            {
                getAllSupplierProducts = allProducts.Where(x => (x.StockItem != null && (bool)x.StockItem)
                    && (allProductIds.Contains(x.Id) || productsWithNoSupplier.Contains(x.Id)) && ((x.IsPackage) || !x.IsPackage)).ToList();
            }

            var allOrderItems = await _dBProcedureRepository.GetWarehouseOrderItems();

            var productUnits = await _unitManipulations.GetAll();

            var getStockData = await _stockManipulations.GetMultiple(x => (allProductIds.Contains(x.ProductId) || productsWithNoSupplier.Contains(x.ProductId)));

            var onOrderQuantities = allOrderItems.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.Sum(x => x.Qty * (x.UnitQty ?? 0) - ((x.ReceivedQty ?? 0 * (x.UnitQty ?? 0)))));

            List<PackageProductWithSupplierName> getProductWithMinStock = new List<PackageProductWithSupplierName>();

            // Pre-cache data to avoid repetitive LINQ queries
            var stockDataLookup = new Dictionary<int, List<Stock>>();
            if (getStockData != null && getStockData.Any())
            {
                stockDataLookup = getStockData.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.ToList());
            }

            var productUnitMatrixesLookup = new Dictionary<int?, List<UnitMatrix>>();
            if (productUnitMatices != null && productUnitMatices.Any())
            {
                productUnitMatrixesLookup = productUnitMatices.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.ToList());
            }
            var onOrderQuantitiesLookup = onOrderQuantities.ToDictionary(x => x.Key, x => x.Value);

            var orderMaterialsLookup = new Dictionary<int?, List<DTO_OrderOverviewSimplifiedModelForLowStock>>();
            if (orderMaterials != null && orderMaterials.Any())
            {
                orderMaterialsLookup = orderMaterials.GroupBy(x => x.Product_Id).ToDictionary(g => g.Key, g => g.ToList());
            }

            var allWorkflowsLookup = new Dictionary<int, ProductWorkFlow>();
            if (allWorkflows != null && allWorkflows.Any())
            {
                allWorkflowsLookup = allWorkflows.ToDictionary(x => x.Id, x => x);
            }

            var productUnitsLookup = new Dictionary<int, ProductUnit>();
            if (productUnits != null && productUnits.Any())
            {
                productUnitsLookup = productUnits.ToDictionary(x => x.Id, x => x);
            }

            var productSuppliersLookup = new Dictionary<int?, DTO_ProductSupplierSimplifiedModelForLowStock>();
            if (getProductSuppliers != null && getProductSuppliers.Any())
            {
                productSuppliersLookup = getProductSuppliers.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.FirstOrDefault());
            }

            // Create lookup for warehouse-specific min/order qty settings
            var productWarehouseLocationsLookup = new Dictionary<int, ProductWarehouseLocation>();
            if (productDefaultWarehouses != null && productDefaultWarehouses.Any())
            {
                productWarehouseLocationsLookup = productDefaultWarehouses
                    .GroupBy(x => x.ProductId)
                    .ToDictionary(g => g.Key, g => g.FirstOrDefault());
            }

            // Process each product
            foreach (var product in getAllSupplierProducts)
            {
                decimal availableStockCount = 0;
                decimal onStockCount = 0;
                decimal onOrderQty = 0;
                decimal minStock = 0;

                // Get stock data
                if (stockDataLookup.TryGetValue(product.Id, out var stockObjs))
                {
                    availableStockCount = stockObjs.Sum(x => x.OnStock);
                    onStockCount = stockObjs.Sum(x => x.OnStock);
                }

                // Get on order quantity
                onOrderQty = onOrderQuantitiesLookup.TryGetValue(product.Id, out var orderedQty) ? orderedQty : 0;

                // Create package product
                var packageProduct = new PackageProductWithSupplierName { UnitMatrices = new List<UnitMatrixViewModel>() };

                // Get unit matrices
                if (productUnitMatrixesLookup.TryGetValue(product.Id, out var unitMatrixes))
                {
                    foreach (var item in unitMatrixes)
                    {
                        var matrixViewModel = _mapper.Map<UnitMatrixViewModel>(item);
                        if (productUnitsLookup.TryGetValue(matrixViewModel.UnitId ?? 0, out var productUnitObj))
                        {
                            matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                        }
                        packageProduct.UnitMatrices.Add(matrixViewModel);
                    }
                }

                // Process supplier unit and get warehouse-specific min/order qty
                var unitObj = packageProduct.UnitMatrices.FirstOrDefault(x => x.IsSupplier == true);
                decimal warehouseMinQty = 0;
                decimal warehouseOrderQty = 0;
                
                // Get min/order qty from ProductWarehouseLocation
                if (productWarehouseLocationsLookup.TryGetValue(product.Id, out var warehouseLocation))
                {
                    warehouseMinQty = warehouseLocation.MinQty ?? 0;
                    warehouseOrderQty = warehouseLocation.OrderQty ?? 0;
                }
                
                if (unitObj != null)
                {
                    decimal qty = unitObj.Qty ?? 0;
                    // Use warehouse-specific minQty only
                    decimal minqty = warehouseMinQty; // unitObj.MinQty ?? 0;
                    minStock = qty * minqty;
                }

                // Get customer order quantity
                decimal onCustomerOrderQty = 0;
                if (orderMaterialsLookup.TryGetValue(product.Id, out var productOrders))
                {
                    onCustomerOrderQty = GetOnCustomerStockValuePerProduct(product.Id, productOrders);
                }

                // Calculate final stock
                decimal finalStockValue = availableStockCount;
                if (onCustomerOrderQty != 0 || onOrderQty != 0)
                {
                    availableStockCount -= onCustomerOrderQty;
                    finalStockValue = (finalStockValue + onOrderQty) - onCustomerOrderQty;
                }

                // Check stock against minimum stock
                if (minStock != 0 && finalStockValue < minStock)
                {
                    var workflow = allWorkflowsLookup.TryGetValue(product.Workflow_Id ?? 0, out var isGenerateWIN) ? isGenerateWIN.Is_Generate_WIN : false;

                    var productObj = _mapper.Map<ProductWithWorkflowWIN>(product);
                    // Use warehouse-specific min/order qty only
                    productObj.MinQty = warehouseMinQty;
                    productObj.OrderQty = warehouseOrderQty;
                    productObj.UnitId = unitObj?.UnitId;
                    productObj.UnitQty = unitObj?.Qty;
                    productObj.UnitMatrixId = unitObj?.Id;
                    productObj.ProductWorkflow_Is_Generate_Win = workflow == true;

                    packageProduct.Product = productObj;
                    packageProduct.OnOrderQty = onOrderQty;
                    packageProduct.OnCustomerOrder = onCustomerOrderQty;
                    packageProduct.Product.Available = availableStockCount;
                    packageProduct.OnStockQty = onStockCount;

                    // Get supplier data
                    if (productSuppliersLookup.TryGetValue(product.Id, out var supplier))
                    {
                        packageProduct.SupplierDiscount = supplier.Discounted ?? 0;
                        packageProduct.CostPriceNok = supplier.RealCostNOK ?? 0;
                        packageProduct.SupplierArticleNumber = supplier.ArticleNumber;
                        packageProduct.SupplierCurrency = supplier.CurrencyName;
                        packageProduct.SupplierCurrencyId = supplier.CurrencyId;
                        packageProduct.SupplierId = supplier.SupplierId;
                        packageProduct.SupplierName = supplier.SupplierName;
                        packageProduct.SupplierNumber = supplier.SupplierNumber;
                        packageProduct.DefaultLocation = supplier.DefaultLocation;
                    }
                    else
                    {
                        packageProduct.SupplierName = "No supplier";
                    }

                    getProductWithMinStock.Add(packageProduct);
                }
            }
            getProductWithMinStock = getProductWithMinStock.OrderBy(x => x.SupplierName).ToList();

            return getProductWithMinStock;
        }

        public string ConstructLowStockProposalXlsx(List<PackageProductWithSupplierName> lowStockProposal)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Low_Stock_Proposal_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Low_stock_proposal");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Supplier number";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Product Number";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Description";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Location";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Supplier product number";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "On stock";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"G{row}"].Value = "Available";
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"H{row}"].Value = "Minimum";
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"I{row}"].Value = "Order qty";
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"J{row}"].Value = "On order qty";
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;


                foreach (var lowStockObj in lowStockProposal)
                {
                    row++;
                    worksheet.Cells[$"A{row}"].Value = lowStockObj.SupplierNumber;
                    worksheet.Cells[$"B{row}"].Value = lowStockObj.Product.Number;
                    worksheet.Cells[$"C{row}"].Value = lowStockObj.Product.Name;
                    worksheet.Cells[$"D{row}"].Value = lowStockObj.DefaultLocation;
                    worksheet.Cells[$"E{row}"].Value = lowStockObj.SupplierArticleNumber;
                    worksheet.Cells[$"F{row}"].Value = lowStockObj.OnStockQty;
                    worksheet.Cells[$"G{row}"].Value = lowStockObj.Product.Available;
                    worksheet.Cells[$"H{row}"].Value = lowStockObj.Product.MinQty;
                    worksheet.Cells[$"I{row}"].Value = lowStockObj.Product.OrderQty;
                    worksheet.Cells[$"J{row}"].Value = lowStockObj.OnOrderQty;
                }

                for (int i = 1; i <= 10; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public decimal GetOnCustomerStockValuePerProduct(int productId, IEnumerable<DTO_OrderOverviewSimplifiedModelForLowStock> orderMaterials)
        {
            //logic is taken from stockservices.cs
            decimal onCustomerOrder = 0;
            if (orderMaterials.Any())
            {
                var getCustomerOrderMaterials = orderMaterials.Where(x => x.Product_Id != null && x.Product_Id == productId && x.Invoice_Id == null && x.IsPackedAndStockAdjusted != true);
                var qty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);

                onCustomerOrder = qty;
            }
            return onCustomerOrder;
        }

        public async Task<InventoryResponseModel> InventoryReportData(InventoryRequestModel requestModel)
        {
            InventoryResponseModel inventoryRecord = new InventoryResponseModel();
            List<InventoryRecord> inventoryRecords = new List<InventoryRecord>();
            inventoryRecord.InventoryRecords = new List<InventoryRecord>();

            if (requestModel.ReportDate != null)
            {
                DateTime reportDate = requestModel.ReportDate.Value.Date;

                DynamicParameters parameters = new DynamicParameters();

                string query = queryToGetInventoryRecords();

                parameters.Add("@date", reportDate);

                List<InventoryReportModel> getRecords = (List<InventoryReportModel>)await _dBProcedureRepository.ExecuteCustomScript<InventoryReportModel>(query, parameters);

                if (requestModel.WarehouseIds != null && requestModel.WarehouseIds.Count > 0)
                {
                    getRecords = getRecords.Where(x => requestModel.WarehouseIds.Contains(x.WarehouseId ?? 0)).ToList();
                }

                if (requestModel.ProductGroupIds != null && requestModel.ProductGroupIds.Count > 0)
                {
                    getRecords = getRecords.Where(x => x.ProductGroupId != 0 && requestModel.ProductGroupIds.Contains(x.ProductGroupId ?? 0)).ToList();
                }

                if (getRecords != null && getRecords.Any())
                {
                    var groupByRecords = getRecords.GroupBy(x => new { x.ProductId, x.WarehouseId, x.LocationId });

                    foreach (var item in groupByRecords)
                    {
                        InventoryRecord inventory = new InventoryRecord();

                        decimal costValue = 0;
                        decimal productStock = 0;
                        var existsForThisDay = item.FirstOrDefault(x => x.Date.Date == reportDate && x.WarehouseId == item.Key.WarehouseId && x.LocationId == item.Key.LocationId);
                        if (existsForThisDay != null)
                        {
                            costValue = existsForThisDay.UpdatedQuantityValue;
                            productStock = existsForThisDay.Quantity;
                        }
                        else
                        {
                            var existInPast = item.OrderByDescending(x => x.Date.Date).FirstOrDefault(x => x.Date.Date < reportDate && x.WarehouseId == item.Key.WarehouseId && x.LocationId == item.Key.LocationId);
                            if (existInPast != null)
                            {
                                costValue = existInPast.UpdatedQuantityValue;
                                productStock = existInPast.Quantity;
                            }
                        }

                        if (productStock > 0)
                        {
                            var getProduct = item.FirstOrDefault(x => x.ProductId == item.Key.ProductId);
                            if (getProduct != null)
                            {
                                inventory.ProductNumber = getProduct.ProductNumber;
                                inventory.ProductDescription = getProduct.ProductName;

                                inventory.ProductGroupName = getProduct.ProductGroupName;

                                inventory.MainSupplierName = getProduct.CustomerName;

                                inventory.ProductGroupName = getProduct.ProductGroupName;

                                inventory.Warehouse = getProduct.WarehouseName;

                                inventory.Location = getProduct.LocationName;

                                inventory.Available = productStock;
                                inventory.TotalInventory = productStock * costValue;

                                inventory.CostPrice = costValue;

                                inventoryRecords.Add(inventory);
                            }
                        }
                    }

                    inventoryRecord.InventoryRecords = new List<InventoryRecord>();
                    if (requestModel.GroupByProductGroup != null && (bool)requestModel.GroupByProductGroup)
                    {
                        var groupList = inventoryRecords.GroupBy(x => x.ProductGroupName);
                        var groupedByInventoryRecords = new List<InventoryRecord>();
                        foreach (var item in groupList)
                        {
                            InventoryRecord inventory = new InventoryRecord();
                            inventory.ProductGroupName = item.Key;
                            inventory.TotalInventory = item.Sum(x => x.TotalInventory);
                            inventory.CostPrice = item.Sum(x => x.CostPrice);
                            inventory.Difference = inventory.TotalInventory - inventory.CostPrice;
                            if (string.IsNullOrEmpty(item.Key) && (inventory.CostPrice <= 0 && inventory.TotalInventory <= 0))
                            {

                            }
                            else groupedByInventoryRecords.Add(inventory);
                        }
                        inventoryRecord.InventoryRecords = groupedByInventoryRecords;
                        inventoryRecord.TotalInventory = inventoryRecord.InventoryRecords.Sum(x => x.TotalInventory);
                        inventoryRecord.TotalWarehouses = inventoryRecords.GroupBy(x => x.Warehouse).Count();
                        inventoryRecord.TotalLocations = inventoryRecords.GroupBy(x => x.Location).Count();
                    }
                    else
                    {
                        inventoryRecord.InventoryRecords = inventoryRecords;
                        inventoryRecord.InventoryRecords = inventoryRecord.InventoryRecords.OrderBy(x => x.ProductNumber)
                                .ThenBy(x => x.Warehouse)
                                .ThenBy(x => x.Location).ToList();
                        inventoryRecord.TotalInventory = inventoryRecord.InventoryRecords.Sum(x => x.TotalInventory);
                        inventoryRecord.TotalWarehouses = inventoryRecord.InventoryRecords.GroupBy(x => x.Warehouse).Count();
                        inventoryRecord.TotalLocations = inventoryRecord.InventoryRecords.GroupBy(x => x.Location).Count();
                    }
                }
            }

            return inventoryRecord;
        }

        public async Task<List<ProductUsageResponse>> GetProductUsageData(ProductUsageReportRequestModel reportRequestModel)
        {
            List<int> groupIds = reportRequestModel.ProductGroupIds;
            List<int> warehouseIds = reportRequestModel.WarehouseIds;

            var unitMatrices = await _unitMatrixManipulations.GetAll();
            var allProductWarehouseLocations = await _productWarehouseLocationsManipulations.GetAll();
            if (warehouseIds != null && warehouseIds.Any())
            {
                allProductWarehouseLocations = allProductWarehouseLocations.Where(x => warehouseIds.Contains(x.WarehouseId)).ToList();
            }

            var allWarehouses = await _warehouseManipulations.GetAll();
            var getProducts = await _productManipulations.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithNameAndGroupId>(x => x.StockItem == true);
            var allStockProductsAsync = await _stockManipulations.GetMultiple(x => x.OnStock > 0);
            var allStockProducts = allStockProductsAsync.GroupBy(x => x.ProductId).ToList();
            var allReceivedOrderItems = await _receivedOrdersManipulations.GetMultipleWithProjection<DTO_WarehouseReceivedOrderSimplifiedModel>(x => ((x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0) || (x.ReceivedQty == 0 && x.AdjustedQty != 0));

            DateTime last12MonthDate = reportRequestModel.FromDate;
            DateTime tillDate = reportRequestModel.ToDate;
            var unitsList = await _unitManipulations.GetAll();
            var getRecordsAsync = await _stockHistoryManipulations.GetMultiple(x => x.Type == Constants.CUSTOMER && x.ReceivedDate >= last12MonthDate && x.ReceivedDate <= tillDate);
            var getRecords = getRecordsAsync.GroupBy(x => x.ProductId).ToList();
            if (groupIds != null && groupIds.Count > 0)
            {
                var getFilteredProductsAsync = getProducts.Where(x => groupIds.Contains(x.Group_Id ?? 0));
                var getFilteredProducts = getFilteredProductsAsync.Select(x => x.Id).ToList();
                if (getFilteredProducts == null)
                {
                    getFilteredProducts = new List<int>();
                }
                else if (getFilteredProducts != null && getFilteredProducts.Count > 0)
                {
                    var recordsAsync = getRecordsAsync.Where(x => getFilteredProducts.Contains(x.ProductId));
                    getRecords = recordsAsync.GroupBy(x => x.ProductId).ToList();

                    allStockProducts = allStockProducts.Where(x => getFilteredProducts.Contains(x.Key)).ToList();
                }
            }

            // #27176 - 
            var orderOverviewItems = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewForWarehouseProductUsage>(x => x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT
                                                                                                                                              && x.Product_Id != null && x.Product_Id > 0
                                                                                                                                              && x.Created_On != null && x.Created_On >= reportRequestModel.FromDate && x.Created_On <= reportRequestModel.ToDate
                                                                                                                                              // && x.Invoice_Id != null && x.Invoice_Id > 0
                                                                                                                                              );

            if (reportRequestModel.InvoicedFilter != null && reportRequestModel.InvoicedFilter > 0)
            {
                if (reportRequestModel.InvoicedFilter == 1) // invoiced only
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id != null && x.Invoice_Id > 0).ToList();
                }
                else if (reportRequestModel.InvoicedFilter == 2)  // uninvoiced only
                {
                    orderOverviewItems = orderOverviewItems.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0).ToList();
                }
            }


            var getCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
            var getGroups = await _productGroupManipulations.GetAll();

            List<int> supplierIds = reportRequestModel.SupplierIds;

            var getProductSupplier = new List<DTO_ProductSupplierSimplifiedModel>();
            if (supplierIds != null && supplierIds.Any())
            {
                var listOfSuppliers = await _productSupplierManipulations.GetMultipleWithProjection<DTO_ProductSupplierSimplifiedModel>(x => supplierIds.Contains(x.SupplierId) && x.IsMain == true);
                getProductSupplier = listOfSuppliers.ToList();
            }
            else
            {
                var listOfSuppliers = await _productSupplierManipulations.GetMultipleWithProjection<DTO_ProductSupplierSimplifiedModel>(x => x.IsMain == true);
                getProductSupplier = listOfSuppliers.ToList();
            }

            List<ProductUsageResponse> usageList = new List<ProductUsageResponse>();

            var productIds = getRecords.Select(x => x.Key).ToList();

            var noUsageProducts = allStockProducts.Where(x => !productIds.Contains(x.Key)).ToList();
            foreach (var noUsage in noUsageProducts)
            {
                getRecords.Add(GetIGrouping(noUsage.Key, new ProductStockHistory() { Qty = 0 }));
            }

            foreach (var item in getRecords)
            {
                var productId = item.Key;
                
                var getProduct = getProducts.FirstOrDefault(x => x.Id == productId);
                if (getProduct == null)
                {
                    continue; // if the product not found then skip followings
                }

                var saleUnit = unitMatrices.FirstOrDefault(x => x.ProductId == productId && x.IsSaleUnit == true);
                var supplierUnits = unitMatrices.Where(x => x.ProductId == productId && x.IsSupplier == true).ToList();

                var saleUnitName = string.Empty;
                if (saleUnit != null)
                {
                    var saleUnitObj = unitsList.FirstOrDefault(x => x.Id == saleUnit.UnitId);
                    if (saleUnitObj != null)
                    {
                        saleUnitName = saleUnitObj.Name;
                    }
                }

                var productGroup = getGroups.FirstOrDefault(x => x.Id == getProduct.Group_Id);
                var productGroupName = productGroup?.Name ?? string.Empty;

                if (getProduct != null && warehouseIds != null && warehouseIds.Count > 0)
                {
                    var getItem = item.First();
                    if (getItem != null && !warehouseIds.Contains(getItem.WarehouseId))
                    {
                        continue;
                    }
                }

                if (supplierUnits != null && supplierUnits.Any())
                {
                    var sameProductInvoicedLines = orderOverviewItems.Where(x => x.Product_Id == productId);

                    var currentReceivedItems = allReceivedOrderItems.Where(x => x.ProductId == productId).ToList();
                    decimal productStockOverAllWarehouse = calculateAvailableCount(currentReceivedItems);
                    
                    foreach (var supplierUnit in supplierUnits)
                    {
                        ProductUsageResponse usage = new ProductUsageResponse();
                        usage.ProductId = getProduct.Id;
                        usage.ProductNumber = getProduct.Number;
                        usage.ProductDescription = getProduct.Name;
                        usage.ProductGroupName = productGroupName;
                        usage.SalesUnit = saleUnitName;
                        usage.StockItem = getProduct.StockItem ?? false;

                        // find supplier obj
                        var getSupplierRecord = getProductSupplier.FirstOrDefault(x => x.ProductId == getProduct.Id);
                        if (getSupplierRecord != null)
                        {
                            var getSupplierObj = getCustomers.FirstOrDefault(x => x.Id == getSupplierRecord.SupplierId);
                            if (getSupplierObj != null)
                            {
                                usage.MainSupplierName = getSupplierObj.Name;
                                usage.MainSupplierId = getSupplierObj.Id;
                            }
                        }

                        // find supplier unit obj
                        var supplierUnitObj = unitsList.FirstOrDefault(x => x.Id == supplierUnit.UnitId);
                        usage.PackageQty = supplierUnit.Qty ?? 0;
                        usage.OrderUnit = supplierUnitObj?.Name ?? string.Empty;

                        bool includeUsageInReport = false;
                        var sameUnitInvoicedLines = sameProductInvoicedLines.Where(x => x.Unit_Id == supplierUnit.UnitId);
                        if (reportRequestModel.InvoicedFilter != null && reportRequestModel.InvoicedFilter > 0)
                        {
                            if (sameProductInvoicedLines.Any() && sameUnitInvoicedLines.Any())
                            {
                                includeUsageInReport = true;
                            }
                        }
                        else
                        {
                            includeUsageInReport = true;
                        }

                        if (includeUsageInReport)
                        {
                            // Add total cost and total sale price calculations - filter by same unit
                            decimal totalCost = 0;
                            decimal totalSalePrice = 0;

                            if (sameUnitInvoicedLines != null && sameUnitInvoicedLines.Any())
                            {
                                totalCost = sameUnitInvoicedLines.Sum(x => (x.Qty ?? 0) * (x.Net_Price ?? 0));
                                totalSalePrice = sameUnitInvoicedLines.Sum(x => (x.Qty ?? 0) * (x.Base_Price ?? 0));
                            }

                            usage.Total_Cost = totalCost;
                            usage.Total_Sale_Price = totalSalePrice;

                            // Find ProductWarehouseLocation by ProductId and UnitId
                            var productWarehouseLocations = allProductWarehouseLocations.Where(x => x.ProductId == productId && x.UnitId == supplierUnit.UnitId);
                            if (productWarehouseLocations != null && productWarehouseLocations.Any())
                            {
                                foreach (var productWarehouseLocation in productWarehouseLocations)
                                {
                                    var model = CommonHelper.Clone(usage);

                                    var warehouseObj = allWarehouses.FirstOrDefault(x => x.Id == productWarehouseLocation.WarehouseId);
                                    model.WarehouseName = warehouseObj?.Name ?? string.Empty;
                                    
                                    // 
                                    model.MinimumQty = productWarehouseLocation.MinQty ?? 0;
                                    model.OrderQty = productWarehouseLocation.OrderQty ?? 0;

                                    // Calculate Available count based on stock
                                    var currentWarehouseReceivedItems = currentReceivedItems.Where(x => x.WarehouseId == productWarehouseLocation.WarehouseId).ToList();
                                    decimal productStockOnWarehouse = calculateAvailableCount(currentWarehouseReceivedItems);
                                    model.Available = productStockOverAllWarehouse;

                                    //
                                    var warehouseUsageItems = item.Where(x => x.WarehouseId == productWarehouseLocation.WarehouseId);
                                    var usageQty = warehouseUsageItems.Sum(x => x.Qty);
                                    model.MonthsUsage = usageQty;
                                    var costPrice = warehouseUsageItems.Sum(x => x.CostPriceNOK);
                                    var soldQty = usageQty * -1;
                                    if (soldQty > 0)
                                    {
                                        model.CostPerUnit = (costPrice / soldQty) ?? 0;
                                    }

                                    usageList.Add(model);
                                }
                            } 
                            else
                            {
                                var model = CommonHelper.Clone(usage);

                                //
                                model.MinimumQty = 0;
                                model.OrderQty = 0;
                                
                                //
                                model.Available = productStockOverAllWarehouse;

                                //
                                var usageQty = item.Sum(x => x.Qty);
                                model.MonthsUsage = usageQty;
                                var costPrice = item.Sum(x => x.CostPriceNOK);
                                var soldQty = usageQty * -1;
                                if (soldQty > 0)
                                {
                                    model.CostPerUnit = (costPrice / soldQty) ?? 0;
                                }

                                usageList.Add(model);

                            }
                        }
                    }
                }
            }

            if (supplierIds != null && supplierIds.Any())
            {
                return usageList.Where(x => supplierIds.Contains(x.MainSupplierId)).OrderBy(x => x.ProductNumber).ToList();
            }
            return usageList.OrderBy(x => x.ProductNumber).ToList();
        }

        private decimal calculateAvailableCount(List<DTO_WarehouseReceivedOrderSimplifiedModel> receivedItems)
        {
            decimal availableCount = 0;
            if (receivedItems != null && receivedItems.Any())
            {
                foreach (var currentReceivedItem in receivedItems)
                {
                    decimal receivedQties = currentReceivedItem.ReceivedQty;
                    decimal adjustedQties = currentReceivedItem.AdjustedQty ?? 0;
                    var stock = receivedQties + adjustedQties;
                    // if (stock > 0)
                    // {
                    availableCount = availableCount + stock;
                    // }
                }
            }
            return availableCount;
        }

        private IGrouping<int, ProductStockHistory> GetIGrouping(int key, ProductStockHistory item)
        {
            return new[] { item }.GroupBy(val => key).First();
        }

        public async Task<string> ExportTurnoverData(InventoryRequestModel model)
        {
            var data = await InventoryReportData(model);
            return ConstructInventoryDataXlsx(data, model);
        }

        private string ConstructInventoryDataXlsx(InventoryResponseModel inventory, InventoryRequestModel filterModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Lagerverdirapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Lagerverdirapport");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"B{row}"].Value = "Total Inventory value";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Lager";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "lokasjoner";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                row++;
                decimal totalInventory = Math.Round(inventory.TotalInventory, 2, MidpointRounding.AwayFromZero);
                worksheet.Cells[$"B{row}"].Value = totalInventory;
                worksheet.Cells[$"B{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"D{row}"].Value = inventory.TotalWarehouses;
                worksheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                worksheet.Cells[$"E{row}"].Value = inventory.TotalLocations;
                worksheet.Cells[$"E{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;

                row++;
                if (filterModel.GroupByProductGroup != null && (bool)filterModel.GroupByProductGroup)
                {
                    worksheet = ConstructInventoryReportGroupedByProductGroup(worksheet, row, inventory);
                }
                else
                {
                    worksheet = ConstructInventoryReport(worksheet, row, inventory);
                }
                worksheet.Cells.AutoFitColumns();

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private ExcelWorksheet ConstructInventoryReportGroupedByProductGroup(ExcelWorksheet worksheet, int row, InventoryResponseModel inventory)
        {
            worksheet.Cells[$"A{row}"].Value = "Product Group";
            worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"B{row}"].Value = "Cost price";
            worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"C{row}"].Value = "Total Inventory";
            worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
            //worksheet.Cells[$"D{row}"].Value = "Difference";
            //worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

            foreach (var item in inventory.InventoryRecords)
            {
                row++;
                worksheet.Cells[$"A{row}"].Value = item.ProductGroupName;

                decimal costPrice = Math.Round(item.CostPrice, 2, MidpointRounding.AwayFromZero);
                worksheet.Cells[$"B{row}"].Value = costPrice;
                worksheet.Cells[$"B{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[$"B{row}"].Style.Numberformat.Format = "# ###.00";

                decimal inventoryTotal = Math.Round(item.TotalInventory, 2, MidpointRounding.AwayFromZero);
                worksheet.Cells[$"C{row}"].Value = inventoryTotal;
                worksheet.Cells[$"C{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[$"C{row}"].Style.Numberformat.Format = "# ###.00";

                //decimal inventoryDifference = Math.Round(item.Difference, 2, MidpointRounding.AwayFromZero);
                //var inventoryDifferenceValue = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(inventoryDifference, 2, MidpointRounding.AwayFromZero));
                //worksheet.Cells[$"D{row}"].Value = inventoryDifferenceValue;
                //worksheet.Cells[$"D{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            }
            return worksheet;
        }

        private ExcelWorksheet ConstructInventoryReport(ExcelWorksheet worksheet, int row, InventoryResponseModel inventory)
        {
            worksheet.Cells[$"A{row}"].Value = "Prod.nr";
            worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"B{row}"].Value = "Description";
            worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"C{row}"].Value = "Product Group";
            worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"D{row}"].Value = "Vendor";
            worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"E{row}"].Value = "Warehouse";
            worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"F{row}"].Value = "Location";
            worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"G{row}"].Value = "Available";
            worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"H{row}"].Value = "Cost price";
            worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
            worksheet.Cells[$"I{row}"].Value = "Total Inventory";
            worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
            //worksheet.Cells[$"J{row}"].Value = "Difference";
            //worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

            foreach (var item in inventory.InventoryRecords)
            {
                row++;
                worksheet.Cells[$"A{row}"].Value = item.ProductNumber;
                worksheet.Cells[$"B{row}"].Value = item.ProductDescription;
                worksheet.Cells[$"C{row}"].Value = item.ProductGroupName;
                worksheet.Cells[$"D{row}"].Value = item.MainSupplierName;
                worksheet.Cells[$"E{row}"].Value = item.Warehouse;
                worksheet.Cells[$"F{row}"].Value = item.Location;
                worksheet.Cells[$"G{row}"].Value = item.Available;

                decimal costPrice = Math.Round(item.CostPrice, 2, MidpointRounding.AwayFromZero);
                worksheet.Cells[$"H{row}"].Value = costPrice;
                worksheet.Cells[$"H{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[$"H{row}"].Style.Numberformat.Format = "# ###.00";

                decimal inventoryTotal = Math.Round(item.TotalInventory, 2, MidpointRounding.AwayFromZero);
                worksheet.Cells[$"I{row}"].Value = inventoryTotal;
                worksheet.Cells[$"I{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                worksheet.Cells[$"I{row}"].Style.Numberformat.Format = "# ###.00";

                //decimal inventoryDifference = Math.Round(item.Difference, 2, MidpointRounding.AwayFromZero);
                //var inventoryDifferenceValue = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(inventoryDifference, 2, MidpointRounding.AwayFromZero));
                //worksheet.Cells[$"J{row}"].Value = inventoryDifferenceValue;
                //worksheet.Cells[$"J{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
            }

            return worksheet;
        }

        public async Task<string> ExportMonthUsageData(ProductUsageReportRequestModel reportRequestModel)
        {
            var data = await GetProductUsageData(reportRequestModel);
            return await ConstructMonthUsageDataXlsx(data);
        }

        private async Task<string> ConstructMonthUsageDataXlsx(List<ProductUsageResponse> usageData)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Monthusagerapport" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            var allTranslations = await _transaltionRepository.GetAll();
            var lang = _authServices.GetSystemLang();

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Monthusagerapport");
                int row = 0;
                int columnIndex = 0;
                //Headers
                row++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.prodNo", lang, allTranslations);// "Prod.nr";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.description", lang, allTranslations);  // "Beskrivelse";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.productGroup", lang, allTranslations); // "Produktgruppe";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.vendor", lang, allTranslations); // "Vendor";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.isStockItem", lang, allTranslations); // "Lagervare";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.salesUnit", lang, allTranslations); // "Salgsenhet";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.orderUnit", lang, allTranslations); // "Order unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.packageQty", lang, allTranslations); // "Package qty";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.layout.warehouse", lang, allTranslations); // "Package qty";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.minQty", lang, allTranslations); // "Min.ant.";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.orderQty", lang, allTranslations); // "Best. ant.";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.product.available", lang, allTranslations); // "Tilgjengelig";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.usage", lang, allTranslations); // "12m forbruk";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.costPerUnit", lang, allTranslations); // "Cost per unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.totalInvoiced", lang, allTranslations); // "Cost per unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.reports.totalProfit", lang, allTranslations); // "Cost per unit";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;



                foreach (var item in usageData)
                {
                    columnIndex = 0;
                    row++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProductNumber;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProductDescription;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ProductGroupName;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.MainSupplierName;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.StockItem;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.SalesUnit;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderUnit;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.PackageQty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.WarehouseName ?? string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.MinimumQty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.OrderQty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Available;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(item.MonthsUsage, 2, MidpointRounding.AwayFromZero), true);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(item.CostPerUnit, 2, MidpointRounding.AwayFromZero), true);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Right;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(item.Total_Sale_Price ?? 0, 2, MidpointRounding.AwayFromZero), true);
                    columnIndex++;

                    var profit = (item.Total_Sale_Price ?? 0) - (item.Total_Cost ?? 0);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(profit, 2, MidpointRounding.AwayFromZero), true);
                    columnIndex++;

                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<List<OpenOrder>> GetOpenOrders(int productId)
        {
            List<OpenOrder> openOrders = new List<OpenOrder>();
            List<OpenOrderData> customerOrders = new List<OpenOrderData>();
            var productObj = await _productManipulations.GetById(productId);
            
            // Get excluded order status IDs (closed or release reserved stock)
            var excludedStatuses = await _orderStatusListRepository.GetMultiple(x => x.IsClosed == true || x.Release_Reserved_Stock == true);
            var excludedStatusIdsList = excludedStatuses.Select(x => x.Status).ToList();

            // Get order materials with proper filters - matching stored procedure logic
            // Exclude: invoiced items, packed items, supplier order created by backorder, excluded items
            var getAllOrderMaterials = await _orderMaterialManipulations.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelForOrderReport>(
                x => x.Product_Id != null
                && x.Product_Id == productId
                && x.IsPackedAndStockAdjusted != true
                && x.Is_Excluded_From_Invoice != true
                && x.Is_Excluded != true
                && (x.Invoice_Id == null || x.Invoice_Id == 0)  // Not invoiced
            );
            
            // Filter to only include order materials where:
            // 1. Invoice_Id is null/0, OR
            // 2. Invoice exists but is draft status (Type = 1 and Status = 'draft')
            var invoiceIds = getAllOrderMaterials
                .Where(x => x.Invoice_Id != null && x.Invoice_Id > 0)
                .Select(x => x.Invoice_Id.Value)
                .Distinct()
                .ToList();
            
            List<int> draftInvoiceIds = new List<int>();
            if (invoiceIds.Any())
            {
                var draftInvoices = await _invoicesRepository.GetMultiple(x => invoiceIds.Contains(x.Id) && x.Type == 1 && x.Status == "draft");
                draftInvoiceIds = draftInvoices.Select(x => x.Id).ToList();
            }
            
            // Filter order materials to only those with no invoice or draft invoice
            var validOrderMaterials = getAllOrderMaterials.Where(x => x.Invoice_Id == null || x.Invoice_Id == 0 || draftInvoiceIds.Contains(x.Invoice_Id.Value)).ToList();

            // Get all customer orders excluding closed ones - matching stored procedure logic
            // Using DTO_OrderSimplifiedModelWithProjectIdAndStatus to get Status property
            var getAllOrders = await _customerOrderManipulations.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>(x => !excludedStatusIdsList.Contains(x.Status ?? 0));
            
            var getAllWarehouseOrders = await _orderManipulations.GetAllWithProjection<DTO_WarehouseOrderSimplifiedModelWithMinimalRequiredFields>();
            var getAllCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModel>();

            // Get supplier orders with proper status filtering
            var allOrders = await _orderManipulations.GetMultipleWithProjection<DTO_WarehouseOrderSimplifiedModel>(
                x => x.Type.Equals(Constants.ORDER_TYPE_SUPPLIER) &&
                (x.Status.Equals(Constants.ORDER_STATE_ORDERED) || 
                 x.Status.Equals(Constants.ORDER_STATE_READY) || 
                 x.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS) || 
                 x.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED))
            );

            List<int> allOrderIds = new List<int>();
            if (allOrders != null)
            {
                allOrderIds = allOrders.Select(x => x.Id).ToList();
            }
            var allOrderItems = await _orderItemsManipulations.GetMultiple(x => allOrderIds.Contains(x.OrderId) && x.ProductId == productId);

            if (productObj != null)
            {
                // Process customer order materials - only for non-closed orders
                if (validOrderMaterials != null && validOrderMaterials.Any())
                {
                    var groupedByOrderList = validOrderMaterials.GroupBy(x => x.Order_Id);
                    foreach (var groupedByOrder in groupedByOrderList)
                    {
                        var qty = groupedByOrder.Sum(x => x.Qty ?? 0);
                        if (qty > 0)
                        {
                            var orderObj = getAllOrders.FirstOrDefault(x => x.Id == groupedByOrder.Key);
                            // Orders are already filtered by closed status in query above, but defensive check
                            if (orderObj != null && !excludedStatusIdsList.Contains(orderObj.Status ?? 0))
                            {
                                OpenOrder openOrder = new OpenOrder();
                                openOrder.OrderId = orderObj.Id;
                                openOrder.IsSaleOrder = true;
                                openOrder.OrderOverviewIds = groupedByOrder.Select(x => x.Id).ToList();
                                openOrder.Type = Constants.CUSTOMER_ORDER_TYPE_ORDER;
                                openOrder.OrderNumber = orderObj.Number.ToString();
                                var getCustomer = getAllCustomers.FirstOrDefault(x => x.Id == orderObj.CustomerId);
                                if (getCustomer != null)
                                {
                                    openOrder.CustomerName = getCustomer.Name;
                                }
                                openOrder.Qty = qty;
                                // Note: DTO_OrderSimplifiedModelWithProjectIdAndStatus doesn't have StartDate/EndDate
                                // If needed, we should fetch those separately or use a different DTO
                                openOrder.OrderDate = orderObj.StartDate;
                                openOrder.EstimateDeliveryDate = orderObj.EndDate;
                                openOrder.ProductCostPrice = productObj.CostPrice;
                                openOrder.ProductSalesPrice = productObj.SalesPrice;

                                openOrders.Add(openOrder);
                            }
                        }
                    }
                }

                // Calculate on_order with all ordered or partially received supplier order items
                if (allOrderItems != null && allOrderItems.Any())
                {
                    var groupedByOrderList = allOrderItems.GroupBy(x => x.OrderId);
                    foreach (var groupedByOrder in groupedByOrderList)
                    {
                        decimal totalQty = groupedByOrder.Sum(x => x.Qty - (x.ReceivedQty ?? 0));
                        if (totalQty > 0)
                        {
                            var orderObj = getAllWarehouseOrders.FirstOrDefault(x => x.Id == groupedByOrder.Key);
                            if (orderObj != null)
                            {
                                OpenOrder openOrder = new OpenOrder();
                                openOrder.OrderId = orderObj.Id;
                                openOrder.OrderNumber = orderObj.Number;
                                var getCustomer = getAllCustomers.FirstOrDefault(x => x.Id == orderObj.SupplierId);
                                if (getCustomer != null)
                                {
                                    openOrder.CustomerName = getCustomer.Name;
                                }
                                openOrder.Qty = totalQty;
                                openOrder.OrderDate = orderObj.OrderDate;
                                openOrder.EstimateDeliveryDate = orderObj.Estimated_Date;
                                openOrder.Type = orderObj.Type;
                                openOrder.ProductCostPrice = productObj.CostPrice;
                                openOrder.ProductSalesPrice = productObj.SalesPrice;

                                openOrders.Add(openOrder);
                            }
                        }
                    }
                }
            }
            return openOrders;
        }

        public async Task<bool> CreateInitialStockForProduct(InitialStockWrapper initialStock)
        {
            WarehouseOrder order = new WarehouseOrder();
            order.Number = await _warehouseServices.GetOrderNumber();
            order.Type = Constants.ORDER_TYPE_ADJUSTMENT;
            order.OrderDate = DateTime.Now;
            order.UpdatedBy = _authServices.GetUserId();
            order.UpdatedOn = DateTime.Now;
            order.Priority = Constants.ORDER_PRIORITY_LOW;
            order.Status = Constants.ORDER_STATE_IN_PROGRESS;
            order.WarehouseId = initialStock.WarehouseId;
            order = await _orderManipulations.Add(order);

            var productObj = await _productManipulations.GetSingle(x => x.Id == initialStock.ProductId);

            List<WarehouseOrderItemSaveModel> warehouseOrderItems = new List<WarehouseOrderItemSaveModel>();
            WarehouseOrderItemSaveModel itemSaveModel = new WarehouseOrderItemSaveModel();
            itemSaveModel.ProductId = initialStock.ProductId;
            if (productObj != null)
            {
                itemSaveModel.ProductNumber = productObj.Number;
                itemSaveModel.ProductText = productObj.Name;
            }
            itemSaveModel.Qty = initialStock.Qty;
            itemSaveModel.OrderId = order.Id;
            itemSaveModel.ReceivedQty = initialStock.Qty;
            itemSaveModel.AdjustOrder = new WarehouseAdjustOrder() { ProductId = initialStock.ProductId, LocationId = initialStock.LocationId };
            warehouseOrderItems.Add(itemSaveModel);

            await ManageAdjustmentOrder(order, warehouseOrderItems, true, false);

            await calculateTotalStockOfProduct(warehouseOrderItems);

            return true;
        }

        public async Task<List<WarehouseOrderItem>> UpdateStockAndAddItems(int orderId,
            List<WarehouseOrderItemSaveModel> orderItems, bool isFromPWA,
            bool isNewProduct, bool orderItemCostUpdated = false)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();

            var order = await _orderManipulations.GetById(orderId);

            if (order != null && order.Status != null && order.Type != null)
            {
                switch (order.Type)
                {
                    case Constants.ORDER_TYPE_ADJUSTMENT:
                        {
                            //handle adjustment order
                            if (isFromPWA && order.Status == Constants.ORDER_STATE_DRAFT)
                            {
                                order.Status = Constants.ORDER_STATE_IN_PROGRESS;
                                await _orderManipulations.Update(order, new Dictionary<string, object>());
                            }
                            result = await ManageAdjustmentOrder(order, orderItems, isNewProduct, isFromPWA);
                        }
                        break;
                    case Constants.ORDER_TYPE_SUPPLIER:
                        {
                            result = await ManageSupplierOrder(order, orderItems, isFromPWA, orderItemCostUpdated);
                            await updateProductsIntoSaleOrder(order, result);
                            await UpdateOrderIndexSupplierOrderItems(orderId);
                        }
                        break;
                    case Constants.ORDER_TYPE_RETURN:
                        {
                            result = await ManageReturnOrder(order, orderItems);
                        }
                        break;
                    case Constants.ORDER_TYPE_TRANSFER:
                        {
                            if (isFromPWA && order.Status == Constants.ORDER_STATE_REQUEST)
                            {
                                order.Status = Constants.ORDER_STATE_IN_PROGRESS;
                                await _orderManipulations.Update(order, new Dictionary<string, object>());
                            }
                            result = await ManageTransferOrder(order, orderItems);
                        }
                        break;
                }
                await calculateTotalStockOfProduct(orderItems);
            }
            return result;
        }

        #region Private_Methods

        private async Task UpdateOrderIndexSupplierOrderItems(int warehouseOrderId) 
        {
            var orderItems = await _orderItemsManipulations.GetMultiple(x => x.OrderId == warehouseOrderId);
            if (orderItems != null && orderItems.Any()) 
            {
                // Separate items with and without OrderIndex
                var itemsWithIndex = orderItems.Where(x => x.OrderIndex.HasValue && x.OrderIndex.Value > 0).ToList();
                var itemsWithoutIndex = orderItems.Where(x => !x.OrderIndex.HasValue || x.OrderIndex.Value == 0).ToList();
                
                // Only process items that don't have an OrderIndex set
                if (itemsWithoutIndex.Any())
                {
                    // Find the highest existing OrderIndex to continue from
                    int nextIndex = 1;
                    if (itemsWithIndex.Any())
                    {
                        nextIndex = itemsWithIndex.Max(x => x.OrderIndex.Value) + 1;
                    }
                    
                    // Sort items without index by Id to maintain consistent ordering
                    itemsWithoutIndex = itemsWithoutIndex.OrderBy(x => x.Id).ToList();
                    
                    // Assign OrderIndex to items that don't have one
                    foreach (var item in itemsWithoutIndex)
                    {
                        item.OrderIndex = nextIndex;
                        await _orderItemsManipulations.Update(item);
                        nextIndex++;
                    }
                }
            }
        }

        private async Task updateProductsIntoSaleOrder(WarehouseOrder order, List<WarehouseOrderItem> orderItems)
        {
            if (order.Status == Constants.ORDER_STATE_ORDERED || order.Status == Constants.ORDER_STATE_READY)
            {
                var saleOrderLineIds = orderItems.Where(x => x.SaleOrderId != null && x.SaleOrderId != 0).Select(x => x.SaleOrderId ?? 0).ToList();
                saleOrderLineIds = saleOrderLineIds.Distinct().ToList();
                var saleOrders = await _customerOrderManipulations.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithCurrencyId>(x => saleOrderLineIds.Contains(x.Id));
                var allOrderOverviews = await _orderMaterialManipulations.GetMultiple(x => saleOrderLineIds.Contains(x.Order_Id));
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>();

                var allOrderItemIdsOnCurrentOrder = orderItems.Select(x => x.Id);
                if (allOrderItemIdsOnCurrentOrder == null) allOrderItemIdsOnCurrentOrder = new List<int>();
                var warehouseReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => allOrderItemIdsOnCurrentOrder.Contains(x.OrderItemId));

                foreach (var item in orderItems)
                {
                    if (item.SaleOrderId != null && item.SaleOrderId != 0)
                    {
                        bool addNew = false;
                        if (item.SaleOrderlineId != null && item.SaleOrderlineId != 0)
                        {
                            var orderOverviewObj = allOrderOverviews.FirstOrDefault(x => x.Id == item.SaleOrderlineId);
                            if (orderOverviewObj != null)
                            {
                                if (orderOverviewObj.Order_Id == item.SaleOrderId)
                                {
                                    // orderOverviewObj.Qty = (decimal)(item.Qty * (item.UnitQty ?? 0)); // since they can receive more if needed!

                                    if (item.DiscountedNOK != null)
                                    {
                                        var productObj = allProducts.FirstOrDefault(x => x.Id == orderOverviewObj.Product_Id);
                                        if (productObj != null)
                                        {
                                            decimal newCostPrice = calculateAvgCostPriceNOK(orderOverviewObj, item, warehouseReceivedOrders.ToList(), productObj);

                                            var saleOrderObj = saleOrders.FirstOrDefault(x => x.Id == orderOverviewObj.Order_Id);
                                            orderOverviewObj.Net_Price = await GetCurrencyConvertedCostPrice(saleOrderObj, newCostPrice);
                                        }
                                    }


                                    orderOverviewObj = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverviewObj);
                                    //calculate the cost earning since new net price was set
                                    orderOverviewObj.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverviewObj);

                                    await _orderMaterialManipulations.Update(orderOverviewObj);
                                }
                                else if (orderOverviewObj.Invoice_Id == null || orderOverviewObj.Invoice_Id == 0)
                                {
                                    //the order must have been deleted, so just delete this orderline and add new
                                    // await _orderMaterialManipulations.Delete(orderOverviewObj);
                                    //addNew = true;
                                }

                            }
                        }
                        else
                        {
                            addNew = true;
                        }
                        if (addNew)
                        {
                            OrderProduct orderProduct = new OrderProduct();
                            orderProduct.ProductId = item.ProductId;
                            orderProduct.WarehouseId = order.WarehouseId;
                            orderProduct.UserId = _authServices.GetUserId();
                            orderProduct.DateUsed = DateTime.Now.Date;
                            orderProduct.OrderId = (int)item.SaleOrderId;
                            orderProduct.Supplier_Id = order.SupplierId;
                            orderProduct.Qty = (item.Qty * (item.UnitQty ?? 0));
                            orderProduct.Cost = item.DiscountedNOK; // item.CostPriceNOK;

                            var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                            if (productObj != null)
                            {
                                orderProduct.ProductId = productObj.Id;
                                orderProduct.ProductNumber = productObj.Number;
                                orderProduct.Product_Text = productObj.Name;

                                var saleOrderObj = saleOrders.FirstOrDefault(x => x.Id == orderProduct.OrderId);
                                orderProduct.Price = await GetCurrencyConvertedCostPrice(saleOrderObj, productObj.SalesPrice ?? 0);
                            }
                            orderProduct = await _orderProductsRepository.Add(orderProduct);
                            var orderLines = await _orderOverviewServices.AddOrUpdateFromProduct(new List<OrderProduct> { orderProduct }, null);
                            if (orderLines != null && orderLines.Count > 0)
                            {
                                item.SaleOrderlineId = orderLines[0].Id;
                                item.ModifiedOn = DateTime.Now;
                                item.ModifiedBy = _authServices.GetUserId();
                                await _orderItemsManipulations.Update(item);

                                //update orderoverview with supplier order item reference
                                var orderOverviewObj = orderLines[0];
                                orderOverviewObj.SupplierOrderItemIdRef = item.Id;
                                await _orderMaterialManipulations.Update(orderOverviewObj);
                            }
                        }
                    }
                }
            }
        }

        private async Task calculateTotalStockOfProduct(List<WarehouseOrderItemSaveModel> orderItems)
        {
            if (orderItems != null && orderItems.Any())
            {
                foreach (var item in orderItems)
                {
                    var stocks = await _stockManipulations.GetMultiple(x => x.ProductId == item.ProductId);
                    var getProduct = await _productManipulations.GetById(item.ProductId);
                    if (stocks != null)
                    {
                        if (getProduct != null)
                        {
                            getProduct.Available = stocks.Sum(x => x.OnStock);
                            await _productManipulations.Update(getProduct);
                        }
                    }
                }
            }
        }

        private async Task<List<WarehouseOrderItem>> ManageSupplierOrder(WarehouseOrder order, List<WarehouseOrderItemSaveModel> orderItems, bool isFromPWA, bool orderItemCostUpdated = false)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            var oldStatus = _warehouseServices.FindOrderStatusTextByValue(order.Status);
            if (isFromPWA) order.Status = Constants.ORDER_STATE_PARTIALLY_RECEIVED;

            var supplierOrderItemIds = orderItems.Select(x => x.Id);

            if (order.Status.Equals(Constants.ORDER_STATE_DRAFT) || order.Status.Equals(Constants.ORDER_STATE_READY) || order.Status.Equals(Constants.ORDER_STATE_ORDERED))
            {
                result = await AddOrUpdateOrderItems(order, orderItems);
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS) || order.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED))
            {
                var allReceivedOrders = await _receivedOrdersManipulations.GetAll();
                var allPurchasedOrders = await _purchaseOrdersManipulations.GetAll();
                bool allReceived = true;
                string orderStatus = Constants.ORDER_STATE_IN_PROGRESS;
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
                var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
                var allCurrencies = await _currenciesRepository.GetAll();
                var allProductSuppliers = await _productSupplierManipulations.GetAll();
                var allOrderOverviews = await _orderMaterialManipulations.GetMultiple(x => supplierOrderItemIds.Contains(x.SupplierOrderItemIdRef ?? 0)); // await _orderMaterialManipulations.GetAll();

                foreach (var item in orderItems)
                {
                    var currentItemReceived = allReceivedOrders.Where(x => x.OrderItemId == item.Id).ToList();
                    if (item.CustmerOrderMaterialId != null)
                    {
                        List<int> materialList = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                        if (materialList.Count > 0)
                        {
                            var receivedItems = allPurchasedOrders.Where(x => x.OrderItemId == item.Id).ToList();
                            var purchasedItems = JsonConvert.SerializeObject(receivedItems);
                            currentItemReceived = JsonConvert.DeserializeObject<List<WarehouseReceivedOrder>>(purchasedItems);
                        }
                    }

                    decimal sofarReceivedCount = 0;
                    if (currentItemReceived != null && currentItemReceived.Count > 0)
                    {
                        sofarReceivedCount = currentItemReceived.Sum(x => x.ReceivedQty / x.UnitQty ?? 0);
                    }
                    decimal totalReceivedCount = sofarReceivedCount + (item.ReceivedQty ?? 0);

                    if (item.Qty > totalReceivedCount)
                    {
                        allReceived = false;
                    }

                    if (item.ReceivedQty != null)
                    {
                        //add received order
                        for (int i = 0; i < item.ReceivedOrders.Count; i++)
                        {
                            var recOrder = item.ReceivedOrders[i];
                            var getMaterialIds = new List<int>();
                            if (item.CustmerOrderMaterialId != null)
                            {
                                getMaterialIds = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                            }
                            if (getMaterialIds.Count > 0)
                            {
                                if (recOrder.Id == 0)
                                {
                                    var orderPurchase = await AddPurchaseOrder(item, i, recOrder);
                                    ReceiveOfPurchasedItemOnMaterialBasedOnQties(orderPurchase, getMaterialIds);
                                }
                            }
                            else
                            {
                                WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                                receivedOrder.OrderItemId = item.Id;
                                receivedOrder.LocationId = recOrder.LocationId;
                                receivedOrder.ProductId = item.ProductId;
                                receivedOrder.WarehouseId = order.WarehouseId;
                                receivedOrder.BatchNumber = recOrder.BatchNumber;
                                receivedOrder.UnitQty = item.UnitQty;
                                receivedOrder.ReceivedQty = (item.ReceivedQty * item.UnitQty ?? 0);
                                receivedOrder.AdjustedQty = 0;
                                if (recOrder.ReceivedOn == DateTime.MinValue)
                                {
                                    receivedOrder.ReceivedOn = DateTime.Now;
                                }
                                else
                                {
                                    receivedOrder.ReceivedOn = recOrder.ReceivedOn;
                                }
                                receivedOrder.Discount = recOrder.Discount;
                                receivedOrder.Discounted = recOrder.Discounted;
                                receivedOrder.DiscountedNOK = recOrder.DiscountedNOK;
                                receivedOrder.CostPrice = recOrder.CostPrice;
                                receivedOrder.CostPriceNOK = recOrder.CostPriceNOK;

                                if (recOrder.Id == 0)
                                {
                                    receivedOrder.SupplierId = order.SupplierId;
                                    await updateSupplierOnStock(order, item.ProductId, receivedOrder, allProducts.ToList(), allCustomers.ToList(), allCurrencies.ToList(), allProductSuppliers.ToList());
                                    // FIFO LOGIC

                                    receivedOrder.ExpiryDate = recOrder.ExpiryDate;
                                    receivedOrder.UsedQty = 0;
                                    receivedOrder.ReceivedBy = _authServices.GetUserId();
                                    await _receivedOrdersManipulations.Add(receivedOrder);

                                    //update respective sale order line for location
                                    if (item.SaleOrderId != null)
                                    {
                                        var orderOverViewWithLocation = allOrderOverviews.FirstOrDefault(x => x.SupplierOrderItemIdRef == item.Id && x.LocationId != null && x.LocationId == receivedOrder.LocationId);
                                        if (orderOverViewWithLocation != null)
                                        {
                                            // orderOverViewWithLocation.Qty = orderOverViewWithLocation.Qty + (decimal)receivedOrder.ReceivedQty;
                                            // orderOverViewWithLocation.To_Invoice = orderOverViewWithLocation.Qty;
                                            if (!string.IsNullOrEmpty(receivedOrder.BatchNumber))
                                            {
                                                var batchNumbers = new List<string>();
                                                try
                                                {
                                                    batchNumbers = JsonConvert.DeserializeObject<List<string>>(orderOverViewWithLocation.BatchNumber);
                                                }
                                                catch
                                                {
                                                }

                                                if (batchNumbers == null)
                                                {
                                                    batchNumbers = new List<string>();
                                                }

                                                if (!batchNumbers.Contains(receivedOrder.BatchNumber)) batchNumbers.Add(receivedOrder.BatchNumber);

                                                orderOverViewWithLocation.BatchNumber = JsonConvert.SerializeObject(batchNumbers);
                                            }


                                            orderOverViewWithLocation = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverViewWithLocation);

                                            //calculate the cost earning since new net price was set
                                            orderOverViewWithLocation.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverViewWithLocation);

                                            await _orderMaterialManipulations.Update(orderOverViewWithLocation);

                                            //check for any extra row if all qties are received
                                            var totalQties = item.Qty * (item.UnitQty ?? 0);
                                            var allOrderLinesWithLocation = allOrderOverviews.Where(x => x.SupplierOrderItemIdRef == item.Id && x.LocationId != null && x.LocationId != 0);
                                            var sumOfQtiesFromAllOrderLinesWithLocation = allOrderLinesWithLocation.Where(x => x.Qty != null).Sum(x => x.Qty);
                                            if (totalQties == sumOfQtiesFromAllOrderLinesWithLocation)
                                            {
                                                var orderOverviewObjs = allOrderOverviews.Where(x => x.SupplierOrderItemIdRef == item.Id && (x.LocationId == null || x.LocationId == 0));
                                                foreach (var orderOverviewObj in orderOverviewObjs)
                                                {
                                                    await _orderMaterialManipulations.Delete(orderOverviewObj);
                                                }
                                            }
                                            else
                                            {
                                                //reduce the qty from line without location
                                                var orderOverviewObj = allOrderOverviews.FirstOrDefault(x => x.SupplierOrderItemIdRef == item.Id && (x.LocationId == null || x.LocationId == 0));
                                                if (orderOverviewObj != null)
                                                {
                                                    // orderOverviewObj.Qty = orderOverviewObj.Qty - (decimal)receivedOrder.ReceivedQty;
                                                    //orderOverviewObj.To_Invoice = orderOverviewObj.Qty;


                                                    orderOverviewObj = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverviewObj);
                                                    //calculate the cost earning since new net price was set
                                                    orderOverviewObj.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverviewObj);

                                                    await _orderMaterialManipulations.Update(orderOverviewObj);
                                                }
                                            }
                                        }
                                        else
                                        {
                                            var orderOverviewObj = allOrderOverviews.FirstOrDefault(x => x.SupplierOrderItemIdRef == item.Id && (x.LocationId == null || x.LocationId == 0));
                                            if (orderOverviewObj != null)
                                            {
                                                if (!string.IsNullOrEmpty(receivedOrder.BatchNumber))
                                                {
                                                    var batchNumbers = new List<string>();
                                                    try
                                                    {
                                                        batchNumbers = JsonConvert.DeserializeObject<List<string>>(orderOverViewWithLocation.BatchNumber);
                                                    }
                                                    catch
                                                    {
                                                    }

                                                    if (batchNumbers == null)
                                                    {
                                                        batchNumbers = new List<string>();
                                                    }

                                                    if (!batchNumbers.Contains(receivedOrder.BatchNumber)) batchNumbers.Add(receivedOrder.BatchNumber);

                                                    orderOverViewWithLocation.BatchNumber = JsonConvert.SerializeObject(batchNumbers);
                                                }

                                                if (orderOverviewObj.Qty == receivedOrder.ReceivedQty)
                                                {
                                                    orderOverviewObj.LocationId = receivedOrder.LocationId;
                                                    await _orderMaterialManipulations.Update(orderOverviewObj);
                                                }
                                                else
                                                {
                                                    var orderObj = await _customerOrderManipulations.GetById(orderOverviewObj.Order_Id);
                                                    decimal exchangeRate = 1;
                                                    if (orderObj != null)
                                                    {
                                                        var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == orderObj.InvoiceCurrencyId);
                                                        var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                                                        var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                                                        if (currencyExchangeRateObj != null)
                                                        {
                                                            exchangeRate = currencyExchangeRateObj.ExchangeRate;
                                                        }
                                                    }

                                                    var originalQty = orderOverviewObj.Qty ?? 0;
                                                    orderOverviewObj.Qty = receivedOrder.ReceivedQty;
                                                    orderOverviewObj.To_Invoice = orderOverviewObj.Qty;
                                                    orderOverviewObj.LocationId = receivedOrder.LocationId;


                                                    orderOverviewObj = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverviewObj, 0, exchangeRate);

                                                    //calculate the cost earning since new net price was set
                                                    orderOverviewObj.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverviewObj);
                                                    await _orderMaterialManipulations.Update(orderOverviewObj);

                                                    var remainingQty = originalQty - receivedOrder.ReceivedQty;
                                                    if (remainingQty > 0)
                                                    {
                                                        //make new orderline
                                                        var newOrderlineObj = CommonHelper.Clone(orderOverviewObj);
                                                        newOrderlineObj.Qty = remainingQty;
                                                        newOrderlineObj.To_Invoice = newOrderlineObj.Qty;
                                                        newOrderlineObj.LocationId = null;
                                                        newOrderlineObj.SupplierOrderItemIdRef = item.Id;

                                                        newOrderlineObj = _orderOverviewServices.DoAllSummingForOrderOverview(newOrderlineObj, 0, exchangeRate);

                                                        //calculate the cost earning since new net price was set
                                                        newOrderlineObj.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(newOrderlineObj);

                                                        newOrderlineObj = await _orderMaterialManipulations.Add(newOrderlineObj);
                                                        await _orderOverviewServices.SetOrderIndexForNewRows(newOrderlineObj);
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

                    }
                    if (totalReceivedCount > 0) { 
                        orderStatus = Constants.ORDER_STATE_PARTIALLY_RECEIVED;
                    } 

                    item.ReceivedQty = totalReceivedCount;
                }

                // Update order item prices for partially received orders
                await UpdateOrderItemPrices(order, orderItems);

                var oldOrder = CommonHelper.Clone(order);
                if (allReceived)
                {
                    order.Status = Constants.ORDER_STATE_RECEIVED;
                    var updatedOrder = await _orderManipulations.Update(order, new Dictionary<string, object>());
                    await updateOrderTrackStatus(oldOrder, updatedOrder);

                    result = await AddOrUpdateOrderItems(order, orderItems);
                }
                else
                {
                    order.Status = orderStatus;
                    var updatedOrder = await _orderManipulations.Update(order, new Dictionary<string, object>());
                    result = await AddOrUpdateOrderItems(order, orderItems);

                    await updateOrderTrackStatus(oldOrder, updatedOrder);
                }
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_RECEIVED))
            {
                // Update order item prices for fully received orders
                await UpdateOrderItemPrices(order, orderItems);
            }

            // #20586 - update the orderitems cost price to overview
            if (orderItemCostUpdated)
            {
                var supplierOrderItemsList = await _orderItemsManipulations.GetMultiple(x => supplierOrderItemIds.Contains(x.Id));
                var saleOrderIds = supplierOrderItemsList.Where(x => x.SaleOrderId != null && x.SaleOrderId != 0).Select(x => x.SaleOrderId);
                saleOrderIds = saleOrderIds.Distinct();
                var saleOrders = await _customerOrderManipulations.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithCurrencyId>(x => saleOrderIds.Contains(x.Id));
                var allOrderOverviewsFromSupplierOrder = await _orderMaterialManipulations.GetMultiple(x => supplierOrderItemIds.Contains(x.SupplierOrderItemIdRef ?? 0));
                var allOrderItemIdsOnCurrentOrder = orderItems.Select(x => x.Id);
                if (allOrderItemIdsOnCurrentOrder == null) allOrderItemIdsOnCurrentOrder = new List<int>();
                var warehouseReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => allOrderItemIdsOnCurrentOrder.Contains(x.OrderItemId));
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>();
                foreach (var item in orderItems)
                {
                    var orderOverviewObj = allOrderOverviewsFromSupplierOrder.FirstOrDefault(x => x.SupplierOrderItemIdRef == item.Id);
                    if (orderOverviewObj != null)
                    {
                        var productObj = allProducts.FirstOrDefault(x => x.Id == orderOverviewObj.Product_Id);
                        if (productObj != null)
                        {
                            decimal newCostPriceNok = calculateAvgCostPriceNOK(orderOverviewObj, item, warehouseReceivedOrders.ToList(), productObj);
                            var saleOrderObj = saleOrders.FirstOrDefault(x => x.Id == orderOverviewObj.Order_Id);
                            orderOverviewObj.Net_Price = await GetCurrencyConvertedCostPrice(saleOrderObj, newCostPriceNok);

                            orderOverviewObj = _orderOverviewServices.DoAllSummingForOrderOverview(orderOverviewObj);

                            //calculate the cost earning since new net price was set
                            orderOverviewObj.CostEarning_Percentage = _orderOverviewServices.GetCostMarginFromCostAndSalePrice(orderOverviewObj);

                            await _orderMaterialManipulations.Update(orderOverviewObj);
                        }
                    }

                    var supplierOrderItem = supplierOrderItemsList.FirstOrDefault(x => x.Id == item.Id);
                    if (supplierOrderItem != null)
                    {
                        supplierOrderItem.CostPrice = item.CostPrice;
                        supplierOrderItem.CostPriceNOK = item.CostPriceNOK;
                        supplierOrderItem.Discounted = item.Discounted;
                        supplierOrderItem.DiscountedNOK = item.DiscountedNOK;
                        supplierOrderItem.ModifiedOn = DateTime.Now;
                        supplierOrderItem.ModifiedBy = _authServices.GetUserId();
                        await _orderItemsManipulations.Update(supplierOrderItem);
                    }
                }
            }
            if (isFromPWA)
            {
                var newStatus = _warehouseServices.FindOrderStatusTextByValue(order.Status);
                var newStatusTransaltion = _warehouseServices.FindOrderStatusTranslationByValue(order.Status);
                if (oldStatus != newStatus && order.Status != Constants.ORDER_STATE_RECEIVED)
                {
                    string action = $"Status Changed from '{oldStatus}' to '{newStatus}'";
                    await _warehouseServices.AddWarehouseOrderTrackingActivity(order.Id, action, null, null, newStatusTransaltion);
                }
            }

            // Update the cost price history on supplier order!
            await Task.Run(() => addSupplierCostHistory(order, orderItems, _authServices.GetUserId()));

            return result;
        }

        private async Task updateCostOnStockSnapshot(int historyId, decimal updatedCost)
        {
            var snapshotPrices = await _stockSnapshotPricesManipulations.GetMultiple(x => x.ProductStockHistoryId == historyId);
            if (snapshotPrices != null && snapshotPrices.Any())
            {
                foreach (var item in snapshotPrices)
                {
                    item.CostPrice = updatedCost;
                    await _stockSnapshotPricesManipulations.Update(item);
                }
            }
        }

        private async Task updateOrderTrackStatus(WarehouseOrder obj, WarehouseOrder newObj)
        {
            var oldStatus = obj != null ? _warehouseServices.FindOrderStatusTextByValue(obj.Status) : string.Empty;
            var newStatus = newObj != null ? _warehouseServices.FindOrderStatusTextByValue(newObj.Status) : string.Empty;
            var newStatusTranslation = newObj != null ? _warehouseServices.FindOrderStatusTextByValue(newObj.Status) : string.Empty;

            if (oldStatus != newStatus)
            {
                string action = $"Status Changed from '{oldStatus}' to '{newStatus}'";
                await _warehouseServices.AddWarehouseOrderTrackingActivity(newObj.Id, action, null, null, newStatusTranslation);
            }
        }
        private async void addSupplierCostHistory(WarehouseOrder order, List<WarehouseOrderItemSaveModel> orderItems, int userId)
        {
            var allSupplierHistories = await _supplierOrderCostHistoryManipulations.GetMultiple(x => x.OrderId == order.Id);
            allSupplierHistories = allSupplierHistories.ToList();
            foreach (var item in orderItems)
            {
                if (item.ReceivedQty != null && item.ReceivedOrders != null && item.ReceivedOrders.Count() > 0)
                {
                    // add history by orderreceivedid
                    for (int i = 0; i < item.ReceivedOrders.Count; i++)
                    {
                        var recOrder = item.ReceivedOrders[i];

                        var supplierPriceHistory = allSupplierHistories.LastOrDefault(x => x.OrderReceivedId == recOrder.Id);
                        if (supplierPriceHistory == null || (supplierPriceHistory != null && supplierPriceHistory.DiscountedNok != recOrder.DiscountedNOK))
                        {
                            SupplierOrderCostHistory supplierOrder = new SupplierOrderCostHistory();
                            supplierOrder.OrderId = order.Id;
                            supplierOrder.OrderItemId = item.Id;
                            supplierOrder.OrderReceivedId = recOrder.Id;
                            supplierOrder.UnitId = item.UnitId;
                            supplierOrder.UnitQty = recOrder.UnitQty;
                            supplierOrder.Discounted = recOrder.Discounted;
                            supplierOrder.DiscountedNok = recOrder.DiscountedNOK;
                            supplierOrder.CreatedBy = userId;
                            supplierOrder.CreatedOn = DateTime.Now;
                            supplierOrder.Costprice = recOrder.CostPrice;
                            supplierOrder.CostPriceNok = recOrder.CostPriceNOK;
                            await _supplierOrderCostHistoryManipulations.Add(supplierOrder);
                        }
                    }
                }
                else
                {
                    var supplierPriceHistory = allSupplierHistories.LastOrDefault(x => x.OrderItemId == item.Id);

                    if (supplierPriceHistory == null || (supplierPriceHistory != null && supplierPriceHistory.DiscountedNok != item.DiscountedNOK))
                    {
                        // add history by orderitemid
                        SupplierOrderCostHistory supplierOrder = new SupplierOrderCostHistory();
                        supplierOrder.OrderId = order.Id;
                        supplierOrder.OrderItemId = item.Id;
                        supplierOrder.OrderReceivedId = 0;
                        supplierOrder.UnitId = item.UnitId;
                        supplierOrder.UnitQty = item.UnitQty;
                        supplierOrder.Discounted = item.Discounted;
                        supplierOrder.DiscountedNok = item.DiscountedNOK;
                        supplierOrder.CreatedBy = userId;
                        supplierOrder.CreatedOn = DateTime.Now;
                        supplierOrder.Costprice = item.CostPrice;
                        supplierOrder.CostPriceNok = item.CostPriceNOK;
                        await _supplierOrderCostHistoryManipulations.Add(supplierOrder);
                    }
                }
            }
        }

        private async Task<WarehousePurchaseOrder> AddPurchaseOrder(WarehouseOrderItemSaveModel item, int receivedIndex, WarehouseReceivedOrder recOrder)
        {
            WarehousePurchaseOrder receivedOrder = new WarehousePurchaseOrder();
            receivedOrder.OrderItemId = item.Id;
            receivedOrder.ProductId = item.ProductId;
            receivedOrder.BatchNumber = recOrder.BatchNumber;
            receivedOrder.ReceivedOn = DateTime.Now;
            receivedOrder.CustomerOrderId = item.CustomerOrderId ?? 0;
            var materialList = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
            receivedOrder.CustmerOrderMaterialId = materialList[receivedIndex];

            receivedOrder.UnitQty = item.UnitQty;
            receivedOrder.ReceivedQty = (item.ReceivedQty * item.UnitQty ?? 0);
            receivedOrder.ReceivedOn = DateTime.Now;

            receivedOrder.ExpiryDate = recOrder.ExpiryDate;
            receivedOrder.CostPrice = item.CostPrice;
            receivedOrder.CostPriceNOK = item.CostPriceNOK;
            receivedOrder.Discounted = item.Discounted;
            receivedOrder.DiscountedNOK = item.DiscountedNOK;

            await _purchaseOrdersManipulations.Add(receivedOrder);
            return receivedOrder;
        }

        //private bool ReceiveOfPurchasedItemOnMaterial(WarehousePurchaseOrder purchaseOrder)
        //{
        //    if (purchaseOrder != null)
        //    {
        //        var materaials = await _orderMaterialManipulations.GetAll();
        //        var getMaterialObj = materaials.Find(x => x.Id == purchaseOrder.CustmerOrderMaterialId);
        //        if (getMaterialObj != null)
        //        {
        //            var materialQty = getMaterialObj.Qty;
        //            var receivedQty = (decimal)purchaseOrder.ReceivedQty;

        //            if (materialQty > receivedQty)
        //            {
        //                OrderMaterial material = new OrderMaterial();
        //                var cloneItem = JsonConvert.SerializeObject(getMaterialObj);
        //                material = JsonConvert.DeserializeObject<OrderMaterial>(cloneItem);
        //                material.Id = 0;
        //                material.Qty = Math.Abs((materialQty ?? 0) - (receivedQty));
        //                material.InvoiceQty = material.Qty;
        //                var relatedItem = await _orderMaterialManipulations.Add(material);

        //                var getOrderItem = await _orderItemsManipulations.GetById(purchaseOrder.OrderItemId);
        //                if (getOrderItem != null)
        //                {
        //                    List<int> materialList = JsonConvert.DeserializeObject<List<int>>(getOrderItem.CustmerOrderMaterialId);
        //                    materialList.Add(relatedItem.Id);
        //                    getOrderItem.CustmerOrderMaterialId = JsonConvert.SerializeObject(materialList);
        //                    await _orderItemsManipulations.Update(getOrderItem);
        //                }
        //            }

        //            getMaterialObj.Qty = receivedQty;
        //            getMaterialObj.PickedQty = receivedQty;
        //            getMaterialObj.InvoiceQty = receivedQty;
        //            getMaterialObj.OriginalQty = receivedQty;
        //            getMaterialObj.Total = getMaterialObj.Qty * getMaterialObj.Price;
        //            getMaterialObj.BatchNumber = purchaseOrder.BatchNumber;
        //            if (getMaterialObj.Discount > 0)
        //            {
        //                var getValue = (getMaterialObj.Total * getMaterialObj.Discount / 100);
        //                getMaterialObj.Total = getMaterialObj.Total - getValue;
        //            }
        //            getMaterialObj.DG = calculateDGValue(getMaterialObj);
        //            await _orderMaterialManipulations.Update(getMaterialObj);
        //        }
        //    }
        //    return true;
        //}

        private bool ReceiveOfPurchasedItemOnMaterialBasedOnQties(WarehousePurchaseOrder purchaseOrder, List<int> materialIds)
        {
            //if (purchaseOrder != null)
            //{

            //    var materials = await _orderMaterialManipulations.GetMultiple(x => x.Order_Id == purchaseOrder.CustomerOrderId && materialIds.Contains(x.Id));//&& x.Qty != x.PickedQty).OrderBy(x => x.AlignIndex).ToList();
            //    var receivedQty = (decimal)purchaseOrder.ReceivedQty;
            //    List<int> alreadyCheckedIds = new List<int>();
            //    while (receivedQty != 0)
            //    {
            //        var materialObj = materials.FirstOrDefault(x => !alreadyCheckedIds.Contains(x.Id));// && x.Qty != x.PickedQty
            //        if (materialObj != null)
            //        {
            //            if (materialObj.Qty != null)//this condition cannot be added in the above if statement, it must be here
            //            {
            //                alreadyCheckedIds.Add(materialObj.Id);

            //                decimal materialQty = (decimal)materialObj.Qty;

            //                if (materialQty > receivedQty)
            //                {
            //                    //if the rec.qty is lesser than materialqty, then split the material row, and add the whole rec.qty in the current material row
            //                    OrderOverview material = new OrderOverview();
            //                    var cloneItem = JsonConvert.SerializeObject(materialObj);
            //                    material = JsonConvert.DeserializeObject<OrderOverview>(cloneItem);
            //                    material.Id = 0;
            //                    material.Qty = Math.Abs(materialQty - receivedQty);
            //                    material.To_Invoice = material.Qty;
            //                    var relatedItem = await _orderMaterialManipulations.Add(material);

            //                    var getOrderItem = await _orderItemsManipulations.GetById(purchaseOrder.OrderItemId);
            //                    if (getOrderItem != null)
            //                    {
            //                        List<int> materialList = JsonConvert.DeserializeObject<List<int>>(getOrderItem.CustmerOrderMaterialId);
            //                        materialList.Add(relatedItem.Id);
            //                        getOrderItem.CustmerOrderMaterialId = JsonConvert.SerializeObject(materialList);
            //                        await _orderItemsManipulations.Update(getOrderItem);
            //                    }

            //                    materialObj.Qty = receivedQty;
            //                    materialObj.To_Invoice = receivedQty;
            //                    materialObj.OriginalQty = receivedQty;
            //                    materialObj.Price = materialObj.Qty * materialObj.Price;
            //                    materialObj.BatchNumber = purchaseOrder.BatchNumber;
            //                    if (materialObj.Discount > 0)
            //                    {
            //                        var getValue = (materialObj.Total * materialObj.Discount / 100);
            //                        materialObj.Total = materialObj.Total - getValue;
            //                    }
            //                    materialObj.DG = calculateDGValue(materialObj);
            //                    await _orderMaterialManipulations.Update(materialObj);
            //                    break;//end the loop
            //                }
            //                else
            //                {
            //                    //if the rec.qty is greater than or equal to material qty, just update the material.qty as rec.qty in the current material
            //                    materialObj.Qty = materialQty;
            //                    materialObj.PickedQty = materialQty;
            //                    materialObj.InvoiceQty = materialQty;
            //                    materialObj.OriginalQty = materialQty;
            //                    materialObj.Total = materialQty * materialObj.Price;
            //                    materialObj.BatchNumber = purchaseOrder.BatchNumber;
            //                    if (materialObj.Discount > 0)
            //                    {
            //                        var getValue = (materialObj.Total * materialObj.Discount / 100);
            //                        materialObj.Total = materialObj.Total - getValue;
            //                    }
            //                    materialObj.DG = calculateDGValue(materialObj);
            //                    await _orderMaterialManipulations.Update(materialObj);

            //                    //set the remanining qty in the rec.qty now to loop again
            //                    receivedQty = receivedQty - materialQty;
            //                    if (receivedQty <= 0)
            //                    {
            //                        break;
            //                    }
            //                }
            //            }
            //            else
            //            {
            //                alreadyCheckedIds.Add(materialObj.Id);
            //            }
            //        }
            //        else
            //        {
            //            break;
            //        }
            //    }

            //}
            return true;
        }

        private decimal calculateDGValue(OrderOverview material)
        {
            decimal price = material.Cost ?? 0;
            decimal salesPrice = material.Price ?? 0;
            decimal discount = material.Discount ?? 0;
            decimal getDGValue = 0;
            if (salesPrice > 0)
            {
                getDGValue = price > 0 ? ((salesPrice - price) / salesPrice) * 100 : 0;
            }
            if (discount > 0)
            {
                var getResult = salesPrice * (100 - discount) / 100;
                decimal dgValue = 0;
                if (getResult > 0)
                {
                    dgValue = ((getResult - price) / getResult) * 100;
                }
                getDGValue = dgValue;
            }
            return getDGValue;
        }

        private async Task<List<WarehouseOrderItem>> ManageAdjustmentOrder(WarehouseOrder order,
            List<WarehouseOrderItemSaveModel> orderItems, bool isNewProduct, bool isFromPWA)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            if (order.Status.Equals(Constants.ORDER_STATE_DRAFT))
            {
                result = await AddOrUpdateOrderItems(order, orderItems);
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS)
                || order.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED))
            {
                decimal allReceived = 0;
                decimal grandTotalCount = 0;

                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
                var allWarehouses = await _warehouseManipulations.GetAll();
                var allWorkflows = await _productWorkFlowRepository.GetAll();
                var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);

                // If product is newly added on the order from PWA
                if (isNewProduct)
                {
                    var getResultItems = new List<WarehouseOrderItemSaveModel>();
                    foreach (var item in orderItems)
                    {
                        if (item.Id == 0 && item.ProductId != 0)
                        {
                            item.OrderId = order.Id;
                            var newObj = await AddOrUpdateOrderItem(order, item, allProducts.ToList(), allWorkflows.ToList(), systemConfig);
                            item.Id = newObj.Id;
                        }
                    }
                }

                foreach (var item in orderItems)
                {
                    grandTotalCount += item.Qty;
                    allReceived += item.ReceivedQty ?? 0;

                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);

                    //if the qty is in positive add it as a new rec.order record
                    if (item.ReceivedQty != null && item.ReceivedQty > 0)
                    {
                        WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                        receivedOrder.LocationId = item.AdjustOrder.LocationId;
                        receivedOrder.ProductId = item.ProductId;
                        receivedOrder.WarehouseId = order.WarehouseId;
                        receivedOrder.BatchNumber = item.AdjustOrder.BatchNumber;
                        if (item.ReceivedOn != null)
                        {
                            receivedOrder.ReceivedOn = (DateTime)item.ReceivedOn;
                        }
                        else
                        {
                            receivedOrder.ReceivedOn = DateTime.Now;
                        }
                        receivedOrder.ReceivedQty = item.ReceivedQty ?? 0;
                        receivedOrder.AdjustedQty = 0;
                        receivedOrder.OrderItemId = item.Id;
                        // FIFO LOGIC
                        receivedOrder.SupplierId = 0;
                        receivedOrder.UsedQty = 0;
                        if (item.CostPrice != null)
                        {
                            receivedOrder.CostPrice = item.CostPrice;
                            receivedOrder.CostPriceNOK = item.CostPriceNOK;
                            receivedOrder.Discounted = item.Discounted;
                            receivedOrder.DiscountedNOK = item.DiscountedNOK;
                        }
                        else if (productObj != null)
                        {
                            receivedOrder.CostPrice = productObj.CostPrice;
                            receivedOrder.CostPriceNOK = productObj.CostPrice;
                            receivedOrder.Discounted = productObj.CostPrice;
                            receivedOrder.DiscountedNOK = productObj.CostPrice;
                        }

                        if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                        {
                            if (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
                            {
                                receivedOrder.Is_WIN = true;
                            }
                            else
                            {
                                receivedOrder.Is_WIN = false;
                            }
                        }
                        else
                        {
                            receivedOrder.Is_WIN = false;
                        }
                        receivedOrder.ReceivedBy = _authServices.GetUserId();
                        await _receivedOrdersManipulations.Add(receivedOrder);
                    }
                    else if (item.ReceivedQty != null && item.ReceivedQty <= 0)//if the qty is down adjusted need to follow FIFO
                    {
                        await downAdjustStocksAccordingToFIFO(productObj, order, item, allWorkflows.ToList(), systemConfig, item.ReceivedQty ?? 0, null);
                    }

                    await UpdateOnStock(order, item, allProducts.ToList());
                }

                var oldOrder = CommonHelper.Clone(order);

                if (grandTotalCount == allReceived && !isFromPWA)
                {
                    order.Status = Constants.ORDER_STATE_RECEIVED;
                }
                else if (allReceived != 0 && grandTotalCount > allReceived)
                {
                    order.Status = Constants.ORDER_STATE_PARTIALLY_RECEIVED;
                }
                await _orderManipulations.Update(order, new Dictionary<string, object>());

                var updatedOrder = await _orderManipulations.Update(order, new Dictionary<string, object>());
                result = await AddOrUpdateOrderItems(order, orderItems);

                await updateOrderTrackStatus(oldOrder, updatedOrder);
            }
            return result;
        }

        public async Task ReverseReceivedQtyFromSupplierOrder(int receivedId)
        {
            WarehouseReceivedOrder getExistingItem = await _receivedOrdersManipulations.GetSingle(x => x.Id == receivedId && (x.ReceivedQty + x.AdjustedQty) > 0);
            if (getExistingItem != null)
            {
                int orderId = 0;
                WarehouseOrderItem orderItem = await _orderItemsManipulations.GetSingle(x => x.Id == getExistingItem.OrderItemId);
                if (orderItem != null)
                {
                    orderId = orderItem.OrderId;

                    var orderObj = await _orderManipulations.GetById(orderId);
                    if (orderObj != null)
                    {
                        var oldOrder = CommonHelper.Clone(orderObj);
                        var receivedQty = getExistingItem.ReceivedQty + getExistingItem.AdjustedQty;
                        var totalReceived = getExistingItem.ReceivedQty;
                        if (receivedQty < totalReceived)
                        {
                            throw new Exception("Oops! Qty has been used already!");
                        }
                        // remove receivedqty!
                        orderItem.ReceivedQty = 0;
                        await _orderItemsManipulations.Update(orderItem);

                        // It is not used so reverse it!
                        await _receivedOrdersManipulations.Delete(getExistingItem);

                        var allItems = await _orderItemsManipulations.GetMultiple(x => x.OrderId == orderId);
                        if (allItems != null && allItems.Any())
                        {
                            var selectIds = allItems.Select(x => x.Id).ToList();

                            var receivedItems = await _receivedOrdersManipulations.GetMultiple(x => selectIds.Contains(x.OrderItemId) && (x.ReceivedQty + x.AdjustedQty) > 0);

                            if (receivedItems != null && receivedItems.Any())
                            {
                                orderObj.Status = Constants.ORDER_STATE_PARTIALLY_RECEIVED;
                            }
                            else
                            {
                                orderObj.Status = Constants.ORDER_STATE_ORDERED;
                            }
                            var updatedOrder = await _orderManipulations.Update(orderObj);

                            // Added status history!
                            await updateOrderTrackStatus(oldOrder, updatedOrder);
                        }

                        // update stock and adjust the history!
                        WarehouseOrderItemSaveModel orderItemSaveModel = new WarehouseOrderItemSaveModel();
                        orderItemSaveModel.AdjustOrder = new WarehouseAdjustOrder();
                        orderItemSaveModel.AdjustOrder.LocationId = getExistingItem.LocationId;
                        orderItemSaveModel.AdjustOrder.BatchNumber = getExistingItem.BatchNumber;
                        orderItemSaveModel.ProductId = getExistingItem.ProductId;
                        orderItemSaveModel.ReceivedQty = getExistingItem.ReceivedQty * -1;
                        orderItemSaveModel.Id = getExistingItem.OrderItemId;

                        orderItemSaveModel.CostPrice = getExistingItem.CostPrice;
                        orderItemSaveModel.CostPriceNOK = getExistingItem.CostPriceNOK;
                        orderItemSaveModel.Discounted = getExistingItem.Discounted;
                        orderItemSaveModel.DiscountedNOK = getExistingItem.DiscountedNOK;

                        var productObjs = await _productManipulations.GetMultipleWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>(x => x.Id == getExistingItem.ProductId);
                        await UpdateOnStock(orderObj, orderItemSaveModel, productObjs.ToList());
                    }
                    else
                    {
                        throw new Exception("No supplierorder found!");
                    }
                }
            }
            else
            {
                throw new Exception("Oops! Qty has been used already!");
            }
        }

        private async Task downAdjustStocksAccordingToFIFO(DTO_ProductSimplifiedManageReturnAndTakeOut productObj, WarehouseOrder order, WarehouseOrderItemSaveModel item,
            List<ProductWorkFlow> allWorkflows, SystemConfiguration systemConfig,
            decimal qtyToAdjust, WarehouseAdjustOrder pickOrder, bool isFromAdjustOrder = false)
        {
            WarehouseReceivedOrder getExistingItem = null;
            var getWorkFlow = allWorkflows.Find(x => x.Id == productObj.Workflow_Id);
            if (!isFromAdjustOrder)
            {
                if (productObj != null && productObj.BatchRequired)
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == item.AdjustOrder.LocationId && x.BatchNumber != null
                                                                && x.BatchNumber == item.AdjustOrder.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
                else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == item.AdjustOrder.LocationId && x.BatchNumber != null
                                                                && x.BatchNumber == item.AdjustOrder.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
                else
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == item.AdjustOrder.LocationId && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
            }
            else if (pickOrder != null)
            {
                if (productObj != null && productObj.BatchRequired)
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == pickOrder.LocationId && x.BatchNumber != null
                                                                && x.BatchNumber == pickOrder.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
                else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == pickOrder.LocationId && x.BatchNumber != null
                                                                && x.BatchNumber == pickOrder.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }
                else
                {
                    var existingItemAsync = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId
                                                                && x.LocationId == pickOrder.LocationId && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    getExistingItem = existingItemAsync.OrderBy(x => x.ReceivedOn).FirstOrDefault();
                }

                if (getExistingItem != null && pickOrder.Id != 0)
                {
                    //set the cost price from the warehouse rec.order to picked order, so that we can use it when receiving for to location
                    pickOrder.CostPrice = getExistingItem.CostPrice;
                    pickOrder.CostPriceNOK = getExistingItem.CostPriceNOK;
                    pickOrder.Discounted = getExistingItem.Discounted;
                    pickOrder.DiscountedNOK = getExistingItem.DiscountedNOK;
                    await _adjustOrdersManipulations.Update(pickOrder);
                }
            }

            if (getExistingItem != null)
            {
                decimal adjustedQty = getExistingItem.AdjustedQty ?? 0;
                decimal qtyAfterAdjustment = getExistingItem.ReceivedQty + adjustedQty + qtyToAdjust;
                if (qtyAfterAdjustment >= 0)
                {
                    getExistingItem.AdjustedQty = adjustedQty + qtyToAdjust;
                    await _receivedOrdersManipulations.Update(getExistingItem);
                }
                else
                {
                    getExistingItem.AdjustedQty = getExistingItem.ReceivedQty * -1;
                    await _receivedOrdersManipulations.Update(getExistingItem);
                    await downAdjustStocksAccordingToFIFO(productObj, order, item, allWorkflows, systemConfig, qtyAfterAdjustment, pickOrder, isFromAdjustOrder);
                }
            }
        }

        private async Task<List<WarehouseOrderItem>> ManageReturnOrder(WarehouseOrder order, List<WarehouseOrderItemSaveModel> orderItems)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            if (order.Status.Equals(Constants.ORDER_STATE_DRAFT))
            {
                result = await AddOrUpdateOrderItems(order, orderItems);
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS))
            {
                var oldOrder = CommonHelper.Clone(order);
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
                var allWorkflows = await _productWorkFlowRepository.GetAll();
                var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);

                order.Status = Constants.ORDER_STATE_RECEIVED;
            
                await _orderManipulations.Update(order, new Dictionary<string, object>());
       
                var updatedOrder = await _orderManipulations.Update(order, new Dictionary<string, object>());
                await updateOrderTrackStatus(oldOrder, updatedOrder);

                foreach (var item in orderItems)
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    decimal? qtyToAdjust = -item.ReceivedQty;
                    await downAdjustStocksAccordingToFIFO(productObj, order, item, allWorkflows.ToList(), systemConfig, qtyToAdjust ?? 0, null);
                    //it is not needed for return order, because if only there exists stock we can do return
                    //else
                    //{
                    //    receivedOrder.ReceivedQty = item.ReceivedQty ?? 0;
                    //    receivedOrder.AdjustedQty = 0;
                    //    receivedOrder.OrderItemId = item.Id;
                    //    // FIFO LOGIC
                    //    receivedOrder.SupplierId = 0;
                    //    receivedOrder.UsedQty = 0;
                    //    receivedOrder.CostPrice = 0;
                    //    receivedOrder.CostPriceNOK = 0;
                    //    await _receivedOrdersManipulations.Add(receivedOrder);
                    //}
                    decimal? actualReceivedValue = item.ReceivedQty;
                    item.ReceivedQty = -item.ReceivedQty;
                    await UpdateOnStock(order, item, allProducts.ToList());
                    //need to set to correct value to save in DB
                    item.ReceivedQty = actualReceivedValue;
                }
                result = await AddOrUpdateOrderItems(order, orderItems);
            }
            return result;
        }

        public async Task<bool> TransferOrderToMyWarehouse(TransferToOwnWarehouse payload)
        {
            // Create new TransferOrder!
            var orderObj = new WarehouseOrder();
            orderObj.Number = await _warehouseServices.GetOrderNumber();
            orderObj.Type = Constants.ORDER_TYPE_TRANSFER;
            orderObj.OrderDate = payload.OrderDate;
            orderObj.UpdatedBy = _authServices.GetUserId();
            orderObj.UpdatedOn = DateTime.Now;
            orderObj.Priority = Constants.ORDER_PRIORITY_MEDIUM;
            orderObj.Status = Constants.ORDER_STATE_RECEIVED;
            orderObj.WarehouseId = payload.WarehouseId;
            orderObj.DestinationWarehouseId = payload.DestinationWarehouseId;
            orderObj = await _orderManipulations.Add(orderObj);

            if (payload.TransferOwnProducts.Any())
            {
                var productIds = payload.TransferOwnProducts.Select(x => x.ProductId).ToList();
                if (!productIds.Any()) productIds = new List<int>();
                var allReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => productIds.Contains(x.ProductId));
                var allProducts = await _productManipulations.GetMultipleWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>(x => productIds.Contains(x.Id));
                var allCustomers = await _customerManipulations.GetMultipleWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>(x => x.Id == orderObj.SupplierId);
                var allCurrencies = await _currenciesRepository.GetAll();
                var allWorkflows = await _productWorkFlowRepository.GetAll();
                var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);

                List<QuickLocationChange> list = new List<QuickLocationChange>();
                foreach (var item in payload.TransferOwnProducts)
                {
                    await MakeTheStockMovement(orderObj, item, allProducts.ToList(), systemConfig, allCustomers.ToList(), allCurrencies.ToList(), allReceivedOrders.ToList(), allWorkflows.ToList());
                }
            }
            return true;
        }

        private async Task<List<WarehouseOrderItem>> ManageTransferOrder(WarehouseOrder order, List<WarehouseOrderItemSaveModel> orderItems, bool isNewProduct = false)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            var allWorkflows = await _productWorkFlowRepository.GetAll();
            var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);
            if (order.Status.Equals(Constants.ORDER_STATE_DRAFT))
            {
                result = await AddOrUpdateOrderItems(order, orderItems);
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_REQUEST))
            {
                result = await AddOrUpdateOrderItems(order, orderItems);
                if (!order.RequestSent)
                {
                    // send mail
                    var allWarehouses = await _warehouseManipulations.GetAll();
                    var getWarehouse = allWarehouses.FirstOrDefault(x => x.Id == order.WarehouseId);
                    List<string> mailAddress = new List<string>();
                    if (getWarehouse != null)
                    {
                        mailAddress.Add(getWarehouse.NotificationMail);
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, mailAddress,
                            null, null,
                            "Hi Hei. Nytt produkt forespørsel er blitt sendt til lager.",
                            "Hi Hei. Nytt produkt forespørsel er blitt sendt til lager.", null, false, (int)ModuleIdConstants.WAREHOUSE_ORDER, order.Id);
                        order.RequestSent = true;
                        await _orderManipulations.Update(order, new Dictionary<string, object>());
                    }
                }
            }
            else if (order.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS)
                || order.Status.Equals(Constants.ORDER_STATE_PARTIALLY_PICKED)
                || order.Status.Equals(Constants.ORDER_STATE_PICKED)
                || order.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED))
            {
                decimal allReceived = 0;
                decimal allPicked = 0;
                decimal grandTotalCount = 0;

                var allPickedOrders = await _adjustOrdersManipulations.GetAll();
                var allReceivedOrders = await _receivedOrdersManipulations.GetAll();
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
                var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
                var allCurrencies = await _currenciesRepository.GetAll();

                await _orderManipulations.Update(order, new Dictionary<string, object>());

                // If product is newly added on the order from PWA
                if (isNewProduct)
                {
                    var getResultItems = new List<WarehouseOrderItemSaveModel>();
                    foreach (var item in orderItems)
                    {
                        if (item.Id == 0 && item.ProductId != 0)
                        {
                            item.OrderId = order.Id;
                            item.CreatedBy = _authServices.GetUserId();
                            item.CreatedOn = DateTime.Now;
                            item.ModifiedBy = item.CreatedBy;
                            item.ModifiedOn = DateTime.Now;
                            var newObj = await _orderItemsManipulations.Add(item);
                            item.Id = newObj.Id;
                            getResultItems.Add(item);
                        }
                    }
                    orderItems = getResultItems;
                }

                foreach (var item in orderItems)
                {
                    grandTotalCount = grandTotalCount + item.Qty;

                    allPicked = allPicked + item.PickedOrders.Sum(x => x.PickedQty);
                    allReceived = allReceived + item.ReceivedOrders.Sum(x => x.ReceivedQty);
                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
                    if (item.PickedQty != null)
                    {
                        bool isWINOrBatch = false;
                        if ((systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule) && getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
                        {
                            isWINOrBatch = true;
                        }

                        //add picked order
                        foreach (var pickOrder in item.PickedOrders)
                        {
                            WarehouseAdjustOrder pickedOrder = new WarehouseAdjustOrder();
                            pickedOrder.OrderItemId = item.Id;
                            pickedOrder.LocationId = pickOrder.LocationId;
                            pickedOrder.ProductId = item.ProductId;
                            pickedOrder.BatchNumber = pickOrder.BatchNumber;
                            pickedOrder.PickedQty = item.PickedQty ?? 0;
                            pickedOrder.AdjustedOn = DateTime.Now;
                            pickedOrder.Id = pickOrder.Id;
                            pickedOrder.Is_WIN = isWINOrBatch;

                            if (pickedOrder.Id == 0)
                            {
                                pickedOrder = await _adjustOrdersManipulations.Add(pickedOrder);

                                //need to add logic to adjust the stock while picking
                                WarehouseReceivedOrder sourceObj;
                                if (productObj.BatchRequired)
                                {
                                    sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == pickedOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == pickedOrder.LocationId);
                                }
                                else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                                {
                                    sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == pickedOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == pickedOrder.LocationId);
                                }
                                else
                                {
                                    sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId && x.LocationId == pickedOrder.LocationId);
                                }
                                if (sourceObj != null)
                                {
                                    //sourceObj.AdjustedQty = sourceObj.AdjustedQty - pickedOrder.PickedQty;
                                    // await _receivedOrdersManipulations.Update(sourceObj);

                                    decimal qtyToAdjust = -pickedOrder.PickedQty;
                                    await downAdjustStocksAccordingToFIFO(productObj, order, item, allWorkflows.ToList(), systemConfig, qtyToAdjust, pickedOrder, true);

                                    WarehouseReceivedOrder warehouseReceivedOrder = new WarehouseReceivedOrder();
                                    warehouseReceivedOrder = MapModel(sourceObj);
                                    warehouseReceivedOrder.Id = 0;
                                    warehouseReceivedOrder.ReceivedQty = -pickedOrder.PickedQty;
                                    await updateTransferOnStock(order, item.ProductId, warehouseReceivedOrder, allProducts.ToList(), allCustomers.ToList(), allCurrencies.ToList());
                                }

                            }

                        }
                    }

                    if (item.ReceivedOrders != null && item.ReceivedOrders.Count > 0)
                    {
                        //add received order
                        foreach (var recOrder in item.ReceivedOrders)
                        {
                            if (recOrder.Id == 0)
                            {
                                int? fromLocationId = null;

                                WarehouseAdjustOrder forDestinationObj;
                                if (productObj.BatchRequired)
                                {
                                    forDestinationObj = allPickedOrders.FirstOrDefault(x => x.OrderItemId == item.Id && x.LocationId == item.AdjustOrder.LocationId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId);
                                }
                                else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                                {
                                    forDestinationObj = allPickedOrders.FirstOrDefault(x => x.OrderItemId == item.Id && x.LocationId == item.AdjustOrder.LocationId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId);
                                }
                                else
                                {
                                    forDestinationObj = allPickedOrders.FirstOrDefault(x => x.OrderItemId == item.Id && x.LocationId == item.AdjustOrder.LocationId && x.ProductId == item.ProductId);
                                }
                                if (forDestinationObj != null)
                                {
                                    WarehouseReceivedOrder sourceObj;
                                    if (productObj.BatchRequired)
                                    {
                                        sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == forDestinationObj.LocationId);
                                    }
                                    else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                                    {
                                        sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == forDestinationObj.LocationId);
                                    }
                                    else
                                    {
                                        sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId && x.LocationId == forDestinationObj.LocationId);
                                    }
                                    if (sourceObj != null)
                                    {
                                        // sourceObj.AdjustedQty = sourceObj.AdjustedQty - recOrder.ReceivedQty;
                                        // await _receivedOrdersManipulations.Update(sourceObj);
                                        fromLocationId = sourceObj.LocationId;
                                    }
                                }

                                if (recOrder.LocationId != 0)
                                {
                                    WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                                    receivedOrder.OrderItemId = item.Id;
                                    receivedOrder.LocationId = recOrder.LocationId;
                                    receivedOrder.ProductId = item.ProductId;
                                    receivedOrder.WarehouseId = order.DestinationWarehouseId ?? 0;
                                    receivedOrder.BatchNumber = recOrder.BatchNumber;
                                    receivedOrder.ReceivedQty = recOrder.ReceivedQty;
                                    receivedOrder.AdjustedQty = 0;
                                    receivedOrder.ReceivedOn = DateTime.Now;
                                    receivedOrder.CostPrice = recOrder.CostPrice != null ? recOrder.CostPrice : productObj.CostPrice;
                                    receivedOrder.CostPriceNOK = recOrder.CostPriceNOK != null ? recOrder.CostPriceNOK : productObj.CostPrice;
                                    receivedOrder.Discounted = recOrder.Discounted != null ? recOrder.Discounted : productObj.CostPrice;
                                    receivedOrder.DiscountedNOK = recOrder.DiscountedNOK != null ? recOrder.DiscountedNOK : productObj.CostPrice;

                                    if ((systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule) && getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
                                    {
                                        receivedOrder.Is_WIN = true;
                                    }
                                    else
                                    {
                                        receivedOrder.Is_WIN = false;
                                    }

                                    await updateTransferOnStock(order, item.ProductId, receivedOrder, allProducts.ToList(), allCustomers.ToList(), allCurrencies.ToList(), fromLocationId);

                                    receivedOrder.ReceivedBy = _authServices.GetUserId();
                                    await _receivedOrdersManipulations.Add(receivedOrder);
                                }
                            }
                        }
                    }
                }

                var oldOrder = CommonHelper.Clone(order);
                if (grandTotalCount == allPicked)
                {
                    order.Status = Constants.ORDER_STATE_PICKED;

                }
                else if (allPicked != 0 && grandTotalCount > allPicked)
                {
                    order.Status = Constants.ORDER_STATE_PARTIALLY_PICKED;
                }

                if (grandTotalCount == allReceived)
                {
                    order.Status = Constants.ORDER_STATE_RECEIVED;
                }
                else if (allReceived != 0 && grandTotalCount > allReceived)
                {
                    order.Status = Constants.ORDER_STATE_PARTIALLY_RECEIVED;
                }

                var updatedOrder = await _orderManipulations.Update(order, new Dictionary<string, object>());
                if (!isNewProduct) result = await AddOrUpdateOrderItems(order, orderItems);

                await updateOrderTrackStatus(oldOrder, updatedOrder);
            }
            return result;
        }

        public async Task<bool> QuickChangeLocationOnStock(WarehouseOrder order, QuickLocationChange locationChange)
        {
            var allReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => x.ProductId == locationChange.ProductId);
            var allProducts = await _productManipulations.GetMultipleWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>(x => x.Id == locationChange.ProductId);
            var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var allCurrencies = await _currenciesRepository.GetAll();
            var allWorkflows = await _productWorkFlowRepository.GetAll();
            var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);

            if (locationChange.HasReserved)
            {
                // Get only the reserved products and change the location!
                List<int> productIds = new List<int>();
                if (locationChange.ProductId > 0)
                {
                    productIds.Add(locationChange.ProductId);
                }
                var getAllOrderMaterials = await _dBProcedureRepository.GetOrderOverviewForStockListPage(productIds);
                var getListOnCustomerOrder = getAllOrderMaterials.Where(x => x.Product_Id == locationChange.ProductId && x.WarehouseId == locationChange.WarehouseId && x.LocationId == locationChange.FromLocationId);
                // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                var onCustomerQty = getListOnCustomerOrder.Sum(x => (x.Qty ?? 0));
                if (locationChange.MoveAllReservedQty && locationChange.ProductId > 0)
                {
                    decimal stockMoveQty = locationChange.Qty;
                    if (stockMoveQty <= onCustomerQty)
                    {
                        stockMoveQty = onCustomerQty;
                    }

                    if (stockMoveQty <= 0)
                    {
                        throw new Exception("Not having enough reserved stock to move to the new location! Please adjust the qty entered.");
                    }

                    var overviewIds = getListOnCustomerOrder.Select(x => x.Id);
                    if (overviewIds != null && overviewIds.Any())
                    {
                        var overviewObjs = await _orderMaterialManipulations.GetMultiple(x => overviewIds.Contains(x.Id));

                        // Update location to the reserved overviews!
                        foreach (var overview in getListOnCustomerOrder)
                        {
                            var overviewObj = overviewObjs.FirstOrDefault(x => x.Id == overview.Id);
                            if (overviewObj != null)
                            {
                                overviewObj.LocationId = locationChange.ToLocationId;
                                await _orderMaterialManipulations.Update(overviewObj);
                            }
                        }
                    }

                    var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == locationChange.ProductId && x.WarehouseId == locationChange.WarehouseId && x.LocationId == locationChange.ToLocationId);
                    if (stockObj == null)
                    {
                        stockObj = new Stock();
                        stockObj.ProductId = locationChange.ProductId;
                        stockObj.WarehouseId = locationChange.WarehouseId;
                        stockObj.LocationId = locationChange.ToLocationId;
                        stockObj.OnStock = 0;
                        stockObj = await _stockManipulations.Add(stockObj);
                    }

                    if (locationChange.Qty > 0)
                    {
                        await MakeTheStockMovement(order, locationChange, allProducts.ToList(), systemConfig, allCustomers.ToList(), allCurrencies.ToList(), allReceivedOrders.ToList(), allWorkflows.ToList());
                    }
                }
                else
                {
                    var availableStock = locationChange.OnStock + onCustomerQty;
                    var qtyToBVerified = availableStock - locationChange.Qty;
                    if (qtyToBVerified >= 0)
                    {
                        var remainingQty = availableStock - qtyToBVerified;
                        if (remainingQty > 0)
                        {
                            locationChange.Qty = remainingQty;
                        }
                        else
                        {
                            throw new Exception("No Qty to move to the new location due to reservation!");
                        }
                    }
                    else
                    {
                        throw new Exception("No Qty to move to the new location due to reservation!");
                    }
                }
            }

            if (!locationChange.MoveAllReservedQty)
            {
                await MakeTheStockMovement(order, locationChange, allProducts.ToList(), systemConfig, allCustomers.ToList(), allCurrencies.ToList(), allReceivedOrders.ToList(), allWorkflows.ToList());
            }

            return true;
        }

        private async Task MakeTheStockMovement(WarehouseOrder order, QuickLocationChange locationChange,
            List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts, SystemConfiguration systemConfig,
            List<DTO_CustomerSimplifiedModelWithCurrencyId> allCustomers, List<Currency> allCurrencies,
            List<WarehouseReceivedOrder> allReceivedOrders, List<ProductWorkFlow> allWorkflows)
        {
            List<WarehouseOrderItemSaveModel> warehouseOrderItems = new List<WarehouseOrderItemSaveModel>();
            WarehouseOrderItemSaveModel itemSaveModel = new WarehouseOrderItemSaveModel();
            itemSaveModel.ProductId = locationChange.ProductId;
            itemSaveModel.Qty = locationChange.Qty;
            var orderItemId = 0;
            if (itemSaveModel.ProductId != 0)
            {
                itemSaveModel.OrderId = order.Id;
                itemSaveModel.CreatedBy = _authServices.GetUserId();
                itemSaveModel.CreatedOn = DateTime.Now;
                itemSaveModel.ModifiedOn = DateTime.Now;
                itemSaveModel.ModifiedBy = _authServices.GetUserId();
                var newObj = await _orderItemsManipulations.Add(itemSaveModel);
                itemSaveModel.Id = newObj.Id;
                orderItemId = itemSaveModel.Id;
            }
            if (locationChange.ToWarehouseId == 0)
            {
                locationChange.ToWarehouseId = locationChange.WarehouseId;
            }
            itemSaveModel.PickedQty = locationChange.Qty;
            itemSaveModel.PickedOrders = new List<WarehouseAdjustOrder>() { new WarehouseAdjustOrder() { OrderItemId = orderItemId, LocationId = locationChange.FromLocationId,
                    PickedQty = locationChange.Qty, ProductId = locationChange.ProductId, BatchNumber = locationChange.BatchNumber } };
            itemSaveModel.AdjustOrder = new WarehouseAdjustOrder() { LocationId = locationChange.FromLocationId, OrderItemId = orderItemId };
            itemSaveModel.ReceivedOrders = new List<WarehouseReceivedOrder>() { new WarehouseReceivedOrder() { ProductId = locationChange.ProductId, ReceivedQty = locationChange.Qty,
                    WarehouseId = locationChange.ToWarehouseId, LocationId = locationChange.ToLocationId, BatchNumber = locationChange.BatchNumber} };
            warehouseOrderItems.Add(itemSaveModel);
            foreach (var item in warehouseOrderItems)
            {
                var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (item.PickedQty != null)
                {
                    //add picked order
                    foreach (var pickOrder in item.PickedOrders)
                    {
                        WarehouseAdjustOrder pickedOrder = new WarehouseAdjustOrder();
                        pickedOrder.OrderItemId = item.Id;
                        pickedOrder.LocationId = pickOrder.LocationId;
                        pickedOrder.ProductId = item.ProductId;
                        pickedOrder.BatchNumber = pickOrder.BatchNumber;
                        pickedOrder.PickedQty = item.PickedQty ?? 0;
                        pickedOrder.AdjustedOn = DateTime.Now;
                        pickedOrder.Id = pickOrder.Id;
                        if (pickedOrder.Id == 0)
                        {
                            pickedOrder = await _adjustOrdersManipulations.Add(pickedOrder);
                            //need to add logic to adjust the stock while picking
                            WarehouseReceivedOrder sourceObj;
                            if (productObj.BatchRequired)
                            {
                                sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == pickedOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == pickedOrder.LocationId);
                            }
                            else
                            {
                                sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId && x.LocationId == pickedOrder.LocationId);
                            }
                            if (sourceObj != null)
                            {
                                //sourceObj.AdjustedQty = sourceObj.AdjustedQty - pickedOrder.PickedQty;
                                // _receivedOrdersManipulations.Update(sourceObj);
                                decimal qtyToAdjust = -pickedOrder.PickedQty;
                                await downAdjustStocksAccordingToFIFO(productObj, order, item, allWorkflows.ToList(), systemConfig, qtyToAdjust, pickedOrder, true);
                                WarehouseReceivedOrder warehouseReceivedOrder = new WarehouseReceivedOrder();
                                warehouseReceivedOrder = MapModel(sourceObj);
                                warehouseReceivedOrder.Id = 0;
                                warehouseReceivedOrder.ReceivedQty = -pickedOrder.PickedQty;
                                await updateTransferOnStock(order, item.ProductId, warehouseReceivedOrder, allProducts.ToList(), allCustomers.ToList(), allCurrencies.ToList());
                            }
                        }
                    }
                }
                if (item.ReceivedOrders != null && item.ReceivedOrders.Count > 0)
                {
                    var allPickedOrders = await _adjustOrdersManipulations.GetAll();
                    //add received order
                    foreach (var recOrder in item.ReceivedOrders)
                    {
                        if (recOrder.Id == 0)
                        {
                            int? fromLocationId = null;
                            WarehouseAdjustOrder forDestinationObj;
                            WarehouseReceivedOrder sourceObj = null;
                            if (productObj.BatchRequired)
                            {
                                forDestinationObj = allPickedOrders.FirstOrDefault(x => x.OrderItemId == item.Id && x.LocationId == item.AdjustOrder.LocationId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId);
                            }
                            else
                            {
                                forDestinationObj = allPickedOrders.FirstOrDefault(x => x.OrderItemId == item.Id && x.LocationId == item.AdjustOrder.LocationId && x.ProductId == item.ProductId);
                            }
                            if (forDestinationObj != null)
                            {
                                if (productObj.BatchRequired)
                                {
                                    sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.BatchNumber == recOrder.BatchNumber && x.ProductId == item.ProductId && x.LocationId == forDestinationObj.LocationId);
                                }
                                else
                                {
                                    sourceObj = allReceivedOrders.FirstOrDefault(x => x.WarehouseId == order.WarehouseId && x.ProductId == item.ProductId && x.LocationId == forDestinationObj.LocationId);
                                }
                                if (sourceObj != null)
                                {
                                    fromLocationId = sourceObj.LocationId;
                                }

                                if (recOrder.LocationId != 0 && sourceObj != null)
                                {
                                    WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                                    receivedOrder = MapModel(sourceObj);
                                    receivedOrder.Id = 0;
                                    receivedOrder.OrderItemId = item.Id;
                                    receivedOrder.LocationId = recOrder.LocationId;
                                    receivedOrder.ProductId = item.ProductId;
                                    receivedOrder.WarehouseId = locationChange.ToWarehouseId;
                                    receivedOrder.BatchNumber = recOrder.BatchNumber;
                                    receivedOrder.ReceivedQty = recOrder.ReceivedQty;
                                    receivedOrder.AdjustedQty = 0;
                                    receivedOrder.ReceivedOn = DateTime.Now;
                                    receivedOrder.SupplierId = 0;
                                    receivedOrder.CostPrice = sourceObj != null ? sourceObj.CostPrice : productObj.CostPrice;
                                    receivedOrder.CostPriceNOK = sourceObj != null ? sourceObj.CostPriceNOK : productObj.CostPrice;
                                    receivedOrder.Discounted = sourceObj != null ? sourceObj.Discounted : productObj.CostPrice;
                                    receivedOrder.DiscountedNOK = sourceObj != null ? sourceObj.DiscountedNOK : productObj.CostPrice;
                                    await updateTransferOnStock(order, item.ProductId, receivedOrder, allProducts.ToList(), allCustomers.ToList(), allCurrencies.ToList(), fromLocationId);

                                    receivedOrder.ReceivedBy = _authServices.GetUserId();
                                    await _receivedOrdersManipulations.Add(receivedOrder);
                                }
                            }
                        }
                    }
                }
            }
        }

        public async Task<List<ProductInStockModel>> GetProductStock(int product_id, int? warehouse_id, int? location_id, int order_id, int orderoverview_id)
        {
            List<ProductInStockModel> productInStockModels = new List<ProductInStockModel>();
            var warehouses = await _warehouseServices.GetMyWarehouses();

            if (warehouses == null || warehouses.Count == 0)
            {
                return productInStockModels;
            }

            //check if any reserved is available
            if (order_id != 0 && orderoverview_id != 0)
            {
                var reservedStockForSaleOrders = await GetWarehouseReservedStocksForSaleOrder(order_id, orderoverview_id);
                if (reservedStockForSaleOrders != null && reservedStockForSaleOrders.Count > 0)
                {
                    foreach (var item in reservedStockForSaleOrders)
                    {
                        ProductInStockModel productInStock = new ProductInStockModel();
                        productInStock.Warehouse_Id = item.WarehouseId;
                        productInStock.LocationId = item.LocationId;
                        productInStock.Id = product_id;
                        productInStock.IsDefault = true;

                        var warehouseObj = warehouses.FirstOrDefault(x => x.Id == item.WarehouseId);
                        if (warehouseObj != null)
                        {
                            productInStock.Warehouse_Name = warehouseObj.Name;
                            productInStock.Warehouse_DepartmentId = warehouseObj.DepartmentId;
                        }
                        productInStock.On_Stock = item.OnStock;
                        productInStockModels.Add(productInStock);
                    }
                    return productInStockModels;
                }
            }

            List<WarehouseReservedStockForSaleOrder> warehouseReservedStockForSaleOrders = null;
            if (order_id != 0)
            {
                //if order_id is not 0 , it means the request has come from orderoverview, so take the reserved 
                warehouseReservedStockForSaleOrders = await GetWarehouseReservedStocksForSaleOrder(product_id);
            }

            var stocks = await _stockManipulations.GetMultiple(x => x.ProductId == product_id);
            var invoicesInDraft = await _invoicesRepository.GetMultiple(x => (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) && x.Status == Constants.INVOICE_STATUS_DRAFT);
            List<int> draftInvoices = new List<int>();
            if (invoicesInDraft != null && invoicesInDraft.Count() > 0)
            {
                draftInvoices = invoicesInDraft.Select(x => x.Id).ToList();
            }
            var orderMaterials = await _orderMaterialManipulations.GetMultiple(x => x.Product_Id == product_id && ((x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                                || (x.Invoice_Id != null && draftInvoices.Contains((int)x.Invoice_Id))) && (x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false));

            var defaultWarehouse = await _productWarehouseLocationsManipulations.GetSingle(x => x.ProductId == product_id);

            if (warehouse_id != null && warehouse_id != 0)
            {
                stocks = stocks.Where(x => x.WarehouseId == warehouse_id).ToList();
                orderMaterials = orderMaterials.Where(x => x.WarehouseId == warehouse_id).ToList();
            }

            if (location_id != null && location_id != 0)
            {
                stocks = stocks.Where(x => x.LocationId == location_id).ToList();
                orderMaterials = orderMaterials.Where(x => x.LocationId == location_id).ToList();
            }

            if (warehouseReservedStockForSaleOrders != null && warehouseReservedStockForSaleOrders.Count > 0)
            {
                //exclude the orderlines that are already in warehouseReservedStockForSaleOrders, otherwise two times stock will be reduced
                var orderOverviewIds = warehouseReservedStockForSaleOrders.Where(x => x.OrderOverviewId != 0).Select(x => x.OrderOverviewId);
                if (orderOverviewIds.Count() > 0)
                {
                    orderMaterials = orderMaterials.Where(x => !orderOverviewIds.Contains(x.Id));
                }
            }

            var groupedByWarehouse = stocks.GroupBy(x => x.WarehouseId);
            foreach (var warehouse in warehouses)
            {
                ProductInStockModel stockModel = new ProductInStockModel();

                stockModel.Warehouse_Name = warehouse.Name;
                stockModel.Warehouse_DepartmentId = warehouse.DepartmentId;
                stockModel.Warehouse_Id = warehouse.Id;
                stockModel.IsDefault = warehouse.IsDefault;
                stockModel.Id = product_id;
                var warehouseStocks = stocks.Where(x => x.WarehouseId == warehouse.Id).ToList();
                if (warehouseStocks == null)
                {
                    warehouseStocks = new List<Stock>();
                }
                decimal On_Stock = warehouseStocks.Sum(x => x.OnStock);

                if (defaultWarehouse != null && defaultWarehouse.WarehouseId > 0)
                {
                    stockModel.IsDefault = false;
                    if (stockModel.Warehouse_Id == defaultWarehouse.WarehouseId)
                    {
                        stockModel.IsDefault = true;
                    }
                }
                var getCustomerOrderInStock = orderMaterials.Where(x => x.Id != orderoverview_id && x.WarehouseId == warehouse.Id).ToList();
                if (getCustomerOrderInStock != null && getCustomerOrderInStock.Count() > 0)
                {
                    var onCustomerOrderQty = getCustomerOrderInStock.Sum(x => x.Qty ?? 0);
                    On_Stock = On_Stock - onCustomerOrderQty;
                }
                stockModel.On_Stock = On_Stock;

                if (warehouseReservedStockForSaleOrders != null && warehouseReservedStockForSaleOrders.Count > 0)
                {
                    var reservedStockObjs = warehouseReservedStockForSaleOrders.Where(x => x.WarehouseId == stockModel.Warehouse_Id);
                    if (reservedStockObjs != null && reservedStockObjs.Count() > 0)
                    {
                        var onStockReserved = reservedStockObjs.Sum(x => x.OnStock);
                        if (onStockReserved != 0)
                        {
                            stockModel.On_Stock = stockModel.On_Stock - onStockReserved;
                        }
                    }
                }

                productInStockModels.Add(stockModel);
            }
            return productInStockModels;
        }

        public async Task<List<PackageProductWithSupplierName>> GetProductsForBackOrder(List<int> supplierIds, int warehouseid)
        {
            var orderMaterials = await _orderMaterialManipulations.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithBackOrderModel>(x =>
                                        x.Product_Id.HasValue && x.Product_Id > 0 &&
                                        x.SupplierId.HasValue && x.SupplierId > 0 &&
                                        x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT &&
                                        (x.Invoice_Id == null || x.Invoice_Id == 0) &&
                                        (x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false) &&
                                        (x.SupplierOrderItemIdRef == null || x.SupplierOrderItemIdRef == 0) &&
                                        x.IsSupplierOrderCreatedByBackOrder != true
                                    );

            var getMaterialsByReserved = await _orderMaterialManipulations.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithBackOrderModel>(x =>
                x.SupplierOrderItemIdRef != null && x.SupplierOrderItemIdRef != 0 &&
                x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false &&
                x.Invoice_Id == null || x.Invoice_Id == 0);

            var checkMaterialsHaveReceivedTheStock = getMaterialsByReserved.Select(x => x.Product_Id);
            if (checkMaterialsHaveReceivedTheStock == null) checkMaterialsHaveReceivedTheStock = new List<int?>();

            if (supplierIds != null && supplierIds.Count() > 0)
            {
                orderMaterials = orderMaterials.Where(x => supplierIds.Contains(x.SupplierId ?? 0));
            }

            orderMaterials = orderMaterials.OrderBy(x => x.Created_On);

            var involvedProducts = orderMaterials.Select(x => x.Product_Id).Distinct().ToList();
            if (involvedProducts == null) involvedProducts = new List<int?>();

            var involvedSaleOrderIds = orderMaterials.Select(x => x.Order_Id).Distinct().ToList();
            if (involvedSaleOrderIds == null) involvedSaleOrderIds = new List<int>();

            var saleOrderList = await _customerOrderManipulations.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithName>(x => involvedSaleOrderIds.Contains(x.Id));

            var mainStocks = await _stockManipulations.GetMultiple(x => involvedProducts.Contains(x.ProductId));

            var warehouseReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => checkMaterialsHaveReceivedTheStock.Contains(x.ProductId));

            var productsList = await _productManipulations.GetMultiple(x => involvedProducts.Contains(x.Id));

            var productWarehouseLocations = await _productWarehouseLocationsManipulations.GetMultiple(x => x.WarehouseId == warehouseid);

            var allWorkflows = await _productWorkFlowRepository.GetAll();

            var getProductSuppliers = await _productSupplierManipulations.GetMultiple(x => involvedProducts.Contains(x.ProductId));
            if (getProductSuppliers == null) getProductSuppliers = new List<ProductSupplier>();

            var getAllProductSuppliers = CommonHelper.Clone(getProductSuppliers);

            var allCustomers = await _customerManipulations.GetAllWithProjection<DTO_CustomerSimplifiedModel>();

            var productUnits = await _unitManipulations.GetAll();

            var currencyListObj = await _currencyListRepository.GetAll();

            var groupByProduct = orderMaterials.GroupBy(x => new { x.Product_Id, x.Order_Id });

            IEnumerable<UnitMatrix> productUnitMatices = new List<UnitMatrix>();
            productUnitMatices = await _unitMatrixManipulations.GetAll();
            List<PackageProductWithSupplierName> getProductWithMinStock = new List<PackageProductWithSupplierName>();
            if (groupByProduct != null)
            {
                decimal alreadyReservedQty = 0;
                // have to send SaleOrderNumber as well!
                foreach (var productList in groupByProduct)
                {
                    var reservedList = getMaterialsByReserved.Where(x => x.Product_Id == productList.Key.Product_Id);
                    foreach (var item in reservedList)
                    {
                        var productReserved = warehouseReceivedOrders.Where(x => x.ProductId == item.Product_Id && x.OrderItemId == item.SupplierOrderItemIdRef);
                        if (productReserved != null && productReserved.Any())
                        {
                            var totalReserved = productReserved.Sum(x => x.ReceivedQty + x.AdjustedQty);
                            if (totalReserved > 0)
                            {
                                var takeOnlyMaterialReserved = item.Qty >= totalReserved ? totalReserved : item.Qty;
                                if (takeOnlyMaterialReserved > 0)
                                {
                                    // to make sure that the stock is available only for independant ordermaterials
                                    alreadyReservedQty += takeOnlyMaterialReserved ?? 0;
                                }
                            }
                        }
                    }

                    var qtyReserved = productList.Sum(x => x.Qty);
                    var availableStock = mainStocks.Where(x => x.ProductId == productList.Key.Product_Id);
                    var qtyOnStock = availableStock.Sum(x => x.OnStock);

                    qtyOnStock -= alreadyReservedQty;

                    var productModel = productsList.FirstOrDefault(x => x.Id == productList.Key.Product_Id);

                    var saleOrderObj = saleOrderList.FirstOrDefault(x => x.Id == productList.Key.Order_Id);

                    if (productModel != null && saleOrderObj != null)
                    {
                        decimal? availableQty = qtyOnStock;
                        decimal? suggestQty = qtyReserved - qtyOnStock;

                        if (suggestQty > 0)
                        {
                            foreach (var materialProduct in productList)
                            {
                                if (materialProduct.Qty <= availableQty)
                                {
                                    availableQty -= materialProduct.Qty;
                                    continue;
                                }

                                if (availableQty > 0)
                                {
                                    decimal toBeSuggested = (materialProduct.Qty ?? 0) - (availableQty ?? 0);
                                    if (toBeSuggested > 0)
                                    {
                                        // Suggest the remaining quantity to be added
                                        PackageProductWithSupplierName materialItem = suggestMaterialForBackOrder(productModel, materialProduct, saleOrderObj, productWarehouseLocations, productUnitMatices, productUnits, getAllProductSuppliers, allWorkflows, currencyListObj, allCustomers);
                                        materialItem.SuggestQty = toBeSuggested;
                                        materialItem.Product.Available = qtyOnStock;
                                        getProductWithMinStock.Add(materialItem);
                                    }
                                    availableQty = 0; // Reset availableQty since it's been fully used
                                }
                                else
                                {
                                    // Suggest the whole quantity of the material product
                                    PackageProductWithSupplierName materialItem = suggestMaterialForBackOrder(productModel, materialProduct, saleOrderObj, productWarehouseLocations, productUnitMatices, productUnits, getAllProductSuppliers, allWorkflows, currencyListObj, allCustomers);
                                    materialItem.SuggestQty = materialProduct.Qty ?? 0;
                                    materialItem.Product.Available = qtyOnStock;
                                    getProductWithMinStock.Add(materialItem);
                                }
                            }
                        }
                    }
                }
            }

            return getProductWithMinStock.Where(x => x.SupplierId > 0).OrderBy(x => x.SupplierId).ThenBy(x => x.Product.Number).ThenBy(x => x.SaleOrderNumber).ToList();
        }

        public async Task<List<StockWrapper>> GetStockDataForProducts(StockListFilter paginationRequest)
        {
            var productIdsList = paginationRequest.ProductIds;
            if (productIdsList != null && productIdsList.Any())
            {
                List<int> listOfWarehouseIds = new List<int>();
                List<int> listOfLocationIds = new List<int>();
                if (paginationRequest.Warehouse > 0)
                {
                    listOfWarehouseIds = new List<int>() { (int)paginationRequest.Warehouse };

                    paginationRequest.WarehouseIds = listOfWarehouseIds;
                }
                else
                {
                    var myWarehouses = await _warehouseServices.GetMyWarehouses();
                    if (myWarehouses != null && myWarehouses.Count() > 0)
                    {
                        paginationRequest.WarehouseIds = myWarehouses.Select(x => x.Id).ToList();
                    }
                }
                paginationRequest.LocationIds = listOfLocationIds;

                string warehouseIds = string.Empty;
                string locationIds = string.Empty;
                if (listOfWarehouseIds != null && listOfWarehouseIds.Count > 0)
                {
                    warehouseIds = JsonConvert.SerializeObject(listOfWarehouseIds);
                }
                string productIds = string.Empty;
                if (productIdsList != null && productIdsList.Count > 0)
                {
                    productIds = JsonConvert.SerializeObject(productIdsList);
                }
                DynamicParameters parameters = new DynamicParameters();
                parameters.Add("@searchterm", string.Empty);
                parameters.Add("@warehouseIds", warehouseIds);
                parameters.Add("@locationIds", locationIds);
                parameters.Add("@offset", 0);
                parameters.Add("@limit", Int32.MaxValue);
                parameters.Add("@productIds", productIds);
                parameters.Add("@sortcolumn", "productnumber");
                parameters.Add("@sortOrder", "ASC");
                parameters.Add("@exclusiveSearch", true);
                parameters.Add("@groupId", 0);
                parameters.Add("@supplierId", 0);

                var stocksResponse = await _dBProcedureRepository.GetStocksPagination(parameters);
                var stocks = stocksResponse.ToList();
                var stockRecords = await GetStockIndex(paginationRequest, stocks);
                var productList = stockRecords.Where(x => productIdsList.Contains(x.ProductId)).ToList();
                return productList;
            }
            return new List<StockWrapper>();
        }

        private PackageProductWithSupplierName suggestMaterialForBackOrder(
            Product productModel,
            DTO_OrderOverviewSimplifiedModelWithBackOrderModel materialProduct,
            DTO_OrderSimplifiedModelWithName saleOrderObj,
            IEnumerable<ProductWarehouseLocation> productWarehouseLocations,
            IEnumerable<UnitMatrix> productUnitMatices,
            IEnumerable<ProductUnit> productUnits,
            IEnumerable<ProductSupplier> getProductSuppliers,
            IEnumerable<ProductWorkFlow> allWorkflows,
            IEnumerable<CurrencyList> currencyListObj,
            IEnumerable<DTO_CustomerSimplifiedModel> allCustomers)
        {
            PackageProductWithSupplierName packageProduct = new PackageProductWithSupplierName();
            var productSerialize = JsonConvert.SerializeObject(productModel);
            ProductWithWorkflowWIN productObj = JsonConvert.DeserializeObject<ProductWithWorkflowWIN>(productSerialize);
            packageProduct.UnitMatrices = new List<UnitMatrixViewModel>();

            var productUnitMatrixes = productUnitMatices.Where(x => x.ProductId == productModel.Id);
            if (productUnitMatrixes != null && productUnitMatrixes.Any())
            {
                foreach (var item in productUnitMatrixes)
                {
                    var matrixViewModel = _mapper.Map<UnitMatrixViewModel>(item);
                    var productUnitObj = productUnits.FirstOrDefault(x => x.Id == matrixViewModel.UnitId);
                    if (productUnitObj != null)
                    {
                        matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                    }
                    packageProduct.UnitMatrices.Add(matrixViewModel);
                }
            }

            var unitObj = packageProduct.UnitMatrices.FirstOrDefault(x => x.UnitId == materialProduct.Unit_Id);
            if (unitObj != null)
            {
                // productObj.MinQty = unitObj.MinQty;
                // productObj.OrderQty = unitObj.OrderQty;
                productObj.UnitId = unitObj.UnitId;
                productObj.UnitQty = unitObj.Qty;
                productObj.UnitMatrixId = unitObj.Id;

            }

            var productWarehouseLocation = productWarehouseLocations.FirstOrDefault(x => x.ProductId == productModel.Id);
            productObj.MinQty = productWarehouseLocation?.MinQty ?? 0;
            productObj.OrderQty = productWarehouseLocation?.OrderQty ?? 0;

            var isGenerateWIN = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
            if (isGenerateWIN != null && isGenerateWIN.Is_Generate_WIN != null && (bool)isGenerateWIN.Is_Generate_WIN)
            {
                productObj.ProductWorkflow_Is_Generate_Win = true;
            }
            else
            {
                productObj.ProductWorkflow_Is_Generate_Win = false;
            }

            packageProduct.Product = productObj;
            packageProduct.OnCustomerOrder = 0;
            packageProduct.Product.Available = 0;

            packageProduct.SuggestQty = 0;
            packageProduct.SaleOrderId = materialProduct.Order_Id;
            packageProduct.SaleOrderItemId = materialProduct.Id;
            packageProduct.SaleOrderQty = materialProduct.Qty ?? 0;
            packageProduct.SaleOrderNumber = saleOrderObj.Number;
            packageProduct.Product.CostPrice = materialProduct.Net_Price;

            var getSupplierCurrency = currencyListObj.FirstOrDefault(x => x.Id == saleOrderObj.InvoiceCurrencyId);
            if (getSupplierCurrency != null)
            {
                packageProduct.SupplierCurrency = getSupplierCurrency.Name;
            }
            packageProduct.SupplierCurrencyId = saleOrderObj.InvoiceCurrencyId;

            var getSupplier = getProductSuppliers.FirstOrDefault(x => x.ProductId == productModel.Id && x.SupplierId == materialProduct.SupplierId);
            if (getSupplier != null)
            {
                packageProduct.SupplierDiscount = getSupplier.Discounted ?? 0;
                packageProduct.CostPriceNok = getSupplier.RealCostNOK ?? 0;
                packageProduct.SupplierArticleNumber = getSupplier.ArticleNumber;

                packageProduct.SupplierId = materialProduct.SupplierId ?? 0;
                var supplierObj = allCustomers.FirstOrDefault(x => x.Id == materialProduct.SupplierId);
                if (supplierObj != null)
                {
                    packageProduct.SupplierName = supplierObj.Name;
                }
            }
            else
            {
                packageProduct.SupplierName = "No supplier";
            }

            return packageProduct;
        }

        private async Task<List<WarehouseReservedStockForSaleOrder>> GetWarehouseReservedStocksForSaleOrder(int order_id, int orderoverview_id)
        {
            IEnumerable<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference> reservedWarehoueOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference>(x => x.SaleOrderId != null && x.SaleOrderId == order_id && x.SaleOrderlineId != null && x.SaleOrderlineId == orderoverview_id);

            if (reservedWarehoueOrderItems != null && reservedWarehoueOrderItems.Count() > 0)
            {
                return await constructWarehouseReservedStockForSaleOrders(reservedWarehoueOrderItems);
            }
            return null;
        }

        private async Task<List<WarehouseReservedStockForSaleOrder>> GetWarehouseReservedStocksForSaleOrder(int productId)
        {
            var reservedWarehoueOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference>(x => x.ProductId == productId && x.SaleOrderlineId != null && x.SaleOrderlineId != 0);

            if (reservedWarehoueOrderItems != null && reservedWarehoueOrderItems.Count() > 0)
            {
                return await constructWarehouseReservedStockForSaleOrders(reservedWarehoueOrderItems);
            }
            return null;
        }

        private async Task<List<WarehouseReservedStockForSaleOrder>> constructWarehouseReservedStockForSaleOrders(IEnumerable<DTO_WarehouseOrderItemSimplifiedModelWithSaleOrderReference> reservedWarehoueOrderItems)
        {
            List<WarehouseReservedStockForSaleOrder> warehouseReservedStockForSaleOrders = new List<WarehouseReservedStockForSaleOrder>();
            var orderItemsIds = reservedWarehoueOrderItems.Select(x => x.Id).ToList();
            //this orderline has stock reserved, so we need to handle it
            var receivedOrderItems = await _receivedOrdersManipulations.GetMultipleWithProjection<DTO_WarehouseReceivedOrderSimplifiedModel>(x => orderItemsIds.Contains(x.OrderItemId));
            foreach (var item in reservedWarehoueOrderItems)
            {
                var currentReceivedItems = receivedOrderItems.Where(x => x.OrderItemId == item.Id);
                var receivedOrderItemsGroupedByWarehouseAndLocation = currentReceivedItems.GroupBy(x => new { x.WarehouseId, x.LocationId });
                foreach (var grouped in receivedOrderItemsGroupedByWarehouseAndLocation)
                {
                    var onStock = grouped.Sum(x => x.ReceivedQty + (x.AdjustedQty ?? 0));
                    if (onStock != 0)
                    {
                        var firstRecord = grouped.FirstOrDefault();
                        WarehouseReservedStockForSaleOrder warehouseReservedStockForSaleOrder = new WarehouseReservedStockForSaleOrder();
                        warehouseReservedStockForSaleOrder.OrderId = item.SaleOrderId ?? 0;
                        warehouseReservedStockForSaleOrder.OrderOverviewId = item.SaleOrderlineId ?? 0;
                        warehouseReservedStockForSaleOrder.ProductId = firstRecord.ProductId;
                        warehouseReservedStockForSaleOrder.WarehouseId = firstRecord.WarehouseId;
                        warehouseReservedStockForSaleOrder.LocationId = firstRecord.LocationId;
                        warehouseReservedStockForSaleOrder.OnStock = grouped.Sum(x => x.ReceivedQty + (x.AdjustedQty ?? 0));

                        warehouseReservedStockForSaleOrders.Add(warehouseReservedStockForSaleOrder);
                    }
                }
            }

            return warehouseReservedStockForSaleOrders;
        }

        public async Task<List<ProductInStockModel>> GetLocationByOverview(int product_id, int warehouse_id, int order_id, int orderoverview_id, string search_term = "", bool forpwa = false, int existing_location_id = 0)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();

            var myWarehouseIds = new List<int>();
            var myWarehouses = await _warehouseServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                myWarehouseIds = myWarehouses.Select(x => x.Id).ToList();
            }

            var warehouseLocations = await _warehouseLocationsManipulations.GetMultiple(x => myWarehouseIds.Contains(x.WarehouseId) && x.WarehouseId == warehouse_id);

            var reservedStocksForSaleOrderForCurrentOrderLine = await GetWarehouseReservedStocksForSaleOrder(order_id, orderoverview_id);
            if (reservedStocksForSaleOrderForCurrentOrderLine != null && reservedStocksForSaleOrderForCurrentOrderLine.Count > 0)
            {
                //if the stock reserved is found the take it and return only that
                foreach (var item in reservedStocksForSaleOrderForCurrentOrderLine)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Warehouse_Id = item.WarehouseId;
                    productInStock.LocationId = item.LocationId;
                    productInStock.Id = product_id;
                    var locationObj = warehouseLocations.FirstOrDefault(x => x.Id == item.LocationId);
                    if (locationObj != null)
                    {
                        productInStock.Location_Name = locationObj.Name;
                    }
                    productInStock.IsDefault = true;
                    productInStock.On_Stock = item.OnStock;
                    productInStockModel.Add(productInStock);
                }
                return productInStockModel;
            }

            List<WarehouseReservedStockForSaleOrder> warehouseReservedStockForSaleOrders = null;
            if (order_id != 0)
            {
                //if order_id is not 0 , it means the request has come from orderoverview, so take the reserved 
                warehouseReservedStockForSaleOrders = await GetWarehouseReservedStocksForSaleOrder(product_id);
            }

            var stocks = await _stockManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            var productDefaultWarehouseLocation = await _productWarehouseLocationsManipulations.GetSingle(x => x.ProductId == product_id && x.WarehouseId == warehouse_id);

            if (forpwa)
            {
                var existingLocation = warehouseLocations.FirstOrDefault(x => x.Id == existing_location_id);

                search_term = search_term ?? "";
                warehouseLocations = warehouseLocations.OrderBy(x => x.IsDefault);

                WarehouseLocation existingLocationObj = null;
                WarehouseLocation defaultLocationObj = null;

                if (existingLocation != null)
                {
                    existingLocationObj = warehouseLocations.FirstOrDefault(x => existingLocation.Id == x.Id);
                }

                if (productDefaultWarehouseLocation != null)
                {
                    defaultLocationObj = warehouseLocations.FirstOrDefault(x => productDefaultWarehouseLocation.LocationId == x.Id);
                }

                warehouseLocations = warehouseLocations.Where(x => x.Name.Contains(search_term)).Take(50);
                if (defaultLocationObj != null || existingLocationObj != null)
                {
                    var listOflocations = warehouseLocations.ToList();
                    if (defaultLocationObj != null) listOflocations.Add(defaultLocationObj);
                    if (existingLocationObj != null) listOflocations.Add(existingLocationObj);
                    warehouseLocations = listOflocations;
                }
            }

            if (stocks != null && stocks.Count() > 0)
            {
                if (warehouseLocations.Count() > 0)
                {
                    var invoicesInDraft = await _invoicesRepository.GetMultipleWithProjection<DTO_InvoiceSimplifiedModel>(x => (x.Type == Constants.INVOICE_TYPE_INVOICE || x.Type == Constants.INVOICE_TYPE_VIPPS_INVOICE) && x.Status == Constants.INVOICE_STATUS_DRAFT);
                    List<int> draftInvoices = new List<int>();
                    if (invoicesInDraft != null && invoicesInDraft.Count() > 0)
                    {
                        draftInvoices = invoicesInDraft.Select(x => x.Id).ToList();
                    }
                    var getAllOrderMaterials = await _orderMaterialManipulations.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelForStockListPage>(x => x.Product_Id == product_id && x.WarehouseId != null && x.WarehouseId == warehouse_id
                                                                                && ((x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                                    || (x.Invoice_Id != null && draftInvoices.Contains((int)x.Invoice_Id)))
                                                                                && (x.IsPackedAndStockAdjusted == null || x.IsPackedAndStockAdjusted == false));

                    if (warehouseReservedStockForSaleOrders != null && warehouseReservedStockForSaleOrders.Count > 0)
                    {
                        //exclude the orderlines that are already in warehouseReservedStockForSaleOrders, otherwise two times stock will be reduced
                        var orderOverviewIds = warehouseReservedStockForSaleOrders.Where(x => x.OrderOverviewId != 0).Select(x => x.OrderOverviewId);
                        if (orderOverviewIds.Count() > 0)
                        {
                            getAllOrderMaterials = getAllOrderMaterials.Where(x => x.Id != orderoverview_id && !orderOverviewIds.Contains(x.Id));
                        }
                    }

                    foreach (var location in warehouseLocations)
                    {
                        ProductInStockModel productInStock = new ProductInStockModel();
                        productInStock.Warehouse_Id = warehouse_id;
                        productInStock.LocationId = location.Id;
                        productInStock.Id = product_id;
                        productInStock.Location_Name = location.Name;
                        productInStock.IsDefault = location.IsDefault;

                        var productStockInLocation = stocks.FirstOrDefault(x => x.LocationId == location.Id);
                        productInStock.On_Stock = productStockInLocation != null ? productStockInLocation.OnStock : 0;

                        if (productDefaultWarehouseLocation != null && productDefaultWarehouseLocation.LocationId > 0)
                        {
                            productInStock.IsDefault = false;
                            if (productInStock.LocationId == productDefaultWarehouseLocation.LocationId)
                            {
                                productInStock.IsDefault = true;
                            }
                        }

                        var getListOnCustomerOrder = getAllOrderMaterials.Where(x => x.Product_Id == product_id && x.WarehouseId == warehouse_id && x.LocationId == productInStock.LocationId);
                        if (getListOnCustomerOrder != null && getListOnCustomerOrder.Count() > 0)
                        {
                            var onCustomerQty = getListOnCustomerOrder.Sum(x => x.Qty ?? 0);
                            productInStock.On_Stock = productInStock.On_Stock - onCustomerQty;
                        }

                        if (warehouseReservedStockForSaleOrders != null && warehouseReservedStockForSaleOrders.Count > 0)
                        {
                            var reservedStockObjs = warehouseReservedStockForSaleOrders.Where(x => x.WarehouseId == productInStock.Warehouse_Id && x.LocationId == productInStock.LocationId);
                            if (reservedStockObjs != null && reservedStockObjs.Count() > 0)
                            {
                                var onStockReserved = reservedStockObjs.Sum(x => x.OnStock);
                                if (onStockReserved != 0)
                                {
                                    productInStock.On_Stock = productInStock.On_Stock - onStockReserved;
                                }
                            }
                        }

                        productInStockModel.Add(productInStock);
                    }
                }
            }
            else
            {
                foreach (var location in warehouseLocations)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = location.Id;
                    productInStock.IsDefault = location.IsDefault;
                    productInStock.Location_Name = location.Name;
                    productInStock.On_Stock = 0;
                    if (productDefaultWarehouseLocation != null && productDefaultWarehouseLocation.LocationId > 0)
                    {
                        productInStock.IsDefault = false;
                        if (productInStock.LocationId == productDefaultWarehouseLocation.LocationId)
                        {
                            productInStock.IsDefault = true;
                        }
                    }
                    productInStockModel.Add(productInStock);
                }
            }


            return productInStockModel;
        }

        private async Task<WarehouseOrderItem> AddOrUpdateOrderItem(WarehouseOrder order, WarehouseOrderItemSaveModel orderItem,
            List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts, List<ProductWorkFlow> allWorkflows, SystemConfiguration systemConfig)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            orderItem.OrderId = order.Id;
            orderItem.CreatedOn = DateTime.Now;
            orderItem.CreatedBy = _authServices.GetUserId();
            orderItem.ModifiedBy = _authServices.GetUserId();
            orderItem.ModifiedOn = DateTime.Now;
            var newObj = await _orderItemsManipulations.Add(orderItem);
            var getMaterialIds = new List<int>();
            if (!string.IsNullOrEmpty(orderItem.CustmerOrderMaterialId))
            {
                getMaterialIds = JsonConvert.DeserializeObject<List<int>>(orderItem.CustmerOrderMaterialId);
            }
            if (orderItem.CustmerOrderMaterialId == null || getMaterialIds.Count <= 0) // add this for purchase order logic
            {
                if (order.Type == Constants.ORDER_TYPE_ADJUSTMENT || order.Type == Constants.ORDER_TYPE_RETURN || order.Type == Constants.ORDER_TYPE_TRANSFER)
                {
                    if (orderItem.AdjustOrder != null && orderItem.AdjustOrder.LocationId != 0)
                    {
                        bool isWINOrBatch = false;
                        var getProduct = allProducts.Find(x => x.Id == orderItem.ProductId);
                        if (getProduct != null)
                        {
                            var getWorkFlow = allWorkflows.Find(x => x.Id == getProduct.Workflow_Id);
                            if ((systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule) && getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
                            {
                                isWINOrBatch = true;
                            }
                        }
                        WarehouseAdjustOrder warehouseAdjustOrder = new WarehouseAdjustOrder();
                        warehouseAdjustOrder.OrderItemId = newObj.Id;
                        warehouseAdjustOrder.ProductId = orderItem.ProductId;
                        warehouseAdjustOrder.LocationId = orderItem.AdjustOrder.LocationId;
                        warehouseAdjustOrder.BatchNumber = orderItem.AdjustOrder.BatchNumber;
                        warehouseAdjustOrder.AdjustedOn = DateTime.Now;
                        warehouseAdjustOrder.Is_WIN = isWINOrBatch;
                        await _adjustOrdersManipulations.Add(warehouseAdjustOrder);
                    }
                }
            }

            return newObj;
        }

        private async Task<List<WarehouseOrderItem>> AddOrUpdateOrderItems(WarehouseOrder order,
            List<WarehouseOrderItemSaveModel> orderItems)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            var allOrderList = await _orderItemsManipulations.GetAll();
            var allWorkflows = await _productWorkFlowRepository.GetAll();
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithWorkflow>();
            var systemConfig = await _systemConfigSettings.GetSingle(x => x.Id != 0);
            foreach (var item in orderItems)
            {
                if (item.Id == 0 && item.ProductId != 0)
                {
                    item.OrderId = order.Id;
                    item.CreatedBy = _authServices.GetUserId();
                    item.CreatedOn = DateTime.Now;
                    item.ModifiedOn = DateTime.Now;
                    item.ModifiedBy = _authServices.GetUserId();
                    
                    // Set OrderIndex for supplier orders to maintain drag-and-drop ordering from UI
                    if (order.Type == Constants.ORDER_TYPE_SUPPLIER && item.OrderIndex.HasValue)
                    {
                        item.OrderIndex = item.OrderIndex;
                    }
                    
                    var newObj = await _orderItemsManipulations.Add(item);
                    var getMaterialIds = new List<int>();
                    if (item.CustmerOrderMaterialId != null)
                    {
                        getMaterialIds = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                    }
                    if (item.CustmerOrderMaterialId == null || getMaterialIds.Count <= 0) // add this for purchase order logic
                    {
                        if (order.Type == Constants.ORDER_TYPE_ADJUSTMENT || order.Type == Constants.ORDER_TYPE_RETURN || order.Type == Constants.ORDER_TYPE_TRANSFER)
                        {
                            if (item.AdjustOrder != null && item.AdjustOrder.LocationId != 0)
                            {
                                bool isWINOrBatch = false;
                                var getProduct = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                                if (getProduct != null)
                                {
                                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == getProduct.Workflow_Id);
                                    if ((systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule) && getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
                                    {
                                        isWINOrBatch = true;
                                    }
                                }

                                WarehouseAdjustOrder warehouseAdjustOrder = new WarehouseAdjustOrder();
                                warehouseAdjustOrder.OrderItemId = newObj.Id;
                                warehouseAdjustOrder.ProductId = item.ProductId;
                                warehouseAdjustOrder.LocationId = item.AdjustOrder.LocationId;
                                warehouseAdjustOrder.BatchNumber = item.AdjustOrder.BatchNumber;
                                warehouseAdjustOrder.AdjustedOn = DateTime.Now;
                                warehouseAdjustOrder.CostPrice = item.AdjustOrder.CostPrice;
                                warehouseAdjustOrder.CostPriceNOK = item.AdjustOrder.CostPriceNOK;
                                warehouseAdjustOrder.Discounted = item.AdjustOrder.Discounted;
                                warehouseAdjustOrder.DiscountedNOK = item.AdjustOrder.DiscountedNOK;
                                warehouseAdjustOrder.Is_WIN = isWINOrBatch;
                                await _adjustOrdersManipulations.Add(warehouseAdjustOrder);
                            }
                        }
                    }
                    result.Add(newObj);
                }
                else
                {
                    var oldItem = allOrderList.FirstOrDefault(x => x.Id == item.Id);
                    if (oldItem != null)
                    {
                        oldItem.ReceivedOn = item.ReceivedOn;
                        oldItem.Comments = item.Comments;
                        oldItem.OrderId = item.OrderId;
                        oldItem.ProductId = item.ProductId;
                        oldItem.Qty = item.Qty;
                        oldItem.ReceivedQty = item.ReceivedQty ?? 0;
                        oldItem.RestQty = item.RestQty;
                        oldItem.UnitId = item.UnitId;
                        oldItem.MinQty = item.MinQty;
                        oldItem.UnitQty = item.UnitQty;
                        oldItem.CostPrice = item.CostPrice;
                        oldItem.CostPriceNOK = item.CostPriceNOK;
                        oldItem.ProductNumber = item.ProductNumber;
                        oldItem.ProductText = item.ProductText;
                        oldItem.Discount = item.Discount;
                        oldItem.Discounted = item.Discounted;
                        oldItem.DiscountedNOK = item.DiscountedNOK;
                        oldItem.SaleOrderId = item.SaleOrderId;
                        oldItem.ModifiedBy = _authServices.GetUserId();
                        oldItem.ModifiedOn = DateTime.Now;
                        
                        // Update OrderIndex for supplier orders to maintain drag-and-drop ordering from UI
                        if (order.Type == Constants.ORDER_TYPE_SUPPLIER && item.OrderIndex.HasValue)
                        {
                            oldItem.OrderIndex = item.OrderIndex;
                        }

                        var updatedObj = await _orderItemsManipulations.Update(oldItem, new Dictionary<string, object>());
                        var getMaterialIds = new List<int>();
                        if (item.CustmerOrderMaterialId != null)
                        {
                            getMaterialIds = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                        }
                        if (item.CustmerOrderMaterialId == null || getMaterialIds.Count <= 0) // add this for purchase order logic
                        {
                            if (order.Type == Constants.ORDER_TYPE_ADJUSTMENT || order.Type == Constants.ORDER_TYPE_RETURN || order.Type == Constants.ORDER_TYPE_TRANSFER)
                            {
                                if (item.AdjustOrder != null && item.AdjustOrder.LocationId != 0)
                                {
                                    WarehouseAdjustOrder warehouseAdjustOrder = new WarehouseAdjustOrder();
                                    warehouseAdjustOrder.OrderItemId = updatedObj.Id;
                                    warehouseAdjustOrder.ProductId = item.ProductId;
                                    warehouseAdjustOrder.LocationId = item.AdjustOrder.LocationId;
                                    warehouseAdjustOrder.Id = item.AdjustOrder.Id;
                                    warehouseAdjustOrder.BatchNumber = item.AdjustOrder.BatchNumber;
                                    warehouseAdjustOrder.AdjustedOn = item.AdjustOrder.AdjustedOn;
                                    warehouseAdjustOrder.PickedQty = item.AdjustOrder.PickedQty;
                                    warehouseAdjustOrder.CostPrice = item.AdjustOrder.CostPrice;
                                    warehouseAdjustOrder.CostPriceNOK = item.AdjustOrder.CostPriceNOK;
                                    warehouseAdjustOrder.Discounted = item.AdjustOrder.Discounted;
                                    warehouseAdjustOrder.DiscountedNOK = item.AdjustOrder.DiscountedNOK;
                                    await _adjustOrdersManipulations.Update(warehouseAdjustOrder, new Dictionary<string, object>());
                                }
                            }
                        }
                        result.Add(updatedObj);
                    }
                }
            }
            return result;
        }

        private async Task UpdateOnStock(WarehouseOrder order, WarehouseOrderItemSaveModel item, List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts)
        {
            var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == item.ProductId
                && x.LocationId == item.AdjustOrder.LocationId
                && x.WarehouseId == order.WarehouseId);

            var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);

            var whsIdToSyncWithSb = 0;
            var whsIdToSyncWithOc = 0;
            /*get warehouseId and set*/
            var warehouseObj = await _warehouseManipulations.GetSingle(x => x.SyncToShopbox != null && (bool)x.SyncToShopbox);
            if (warehouseObj != null)
            {
                whsIdToSyncWithSb = warehouseObj.Id;
            }
            var warehouseObjForOC = await _warehouseManipulations.GetSingle(x => x.SyncToOpencart != null && (bool)x.SyncToOpencart);
            if (warehouseObjForOC != null)
            {
                whsIdToSyncWithOc = warehouseObjForOC.Id;
            }

            if (stockObj == null)
            {
                Stock stock = new Stock();
                stock.OnStock = item.ReceivedQty ?? 0;
                stock.ProductId = item.ProductId;
                stock.WarehouseId = order.WarehouseId;
                stock.LocationId = item.AdjustOrder.LocationId;
                await _stockManipulations.Add(stock);
            }
            else
            {
                stockObj.OnStock = stockObj.OnStock + (item.ReceivedQty ?? 0);
                await _stockManipulations.Update(stockObj, new Dictionary<string, object>());
            }

            if (whsIdToSyncWithSb != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithSb))
            {
                await _syncForIntegrations.OnStock_Update(productObj, whsIdToSyncWithSb, 0);
            }

            if (whsIdToSyncWithOc != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithOc))
            {
                await _syncForIntegrations.OnStock_Update(productObj, 0, whsIdToSyncWithOc);
            }

            if (stockObj != null)
            {
                await _syncForIntegrations.OnStock_Update(productObj, 0, 0);
            }

            await AddAdjustReturnHistory(order, item, allProducts);
        }

        private async Task updateSupplierOnStock(WarehouseOrder order, int productId, WarehouseReceivedOrder warehouseReceivedOrder,
            List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts, List<DTO_CustomerSimplifiedModelWithCurrencyId> allCustomers, List<Currency> allCurrencies,
            List<ProductSupplier> productSuppliers)
        {
            if (warehouseReceivedOrder != null && warehouseReceivedOrder.Id == 0)
            {
                var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == productId
                    && x.LocationId == warehouseReceivedOrder.LocationId
                    && x.WarehouseId == order.WarehouseId);

                var productObj = allProducts.FirstOrDefault(x => x.Id == productId);

                var whsIdToSyncWithSb = 0;
                var whsIdToSyncWithOc = 0;
                /*get warehouseId and set*/
                var warehouseObj = await _warehouseManipulations.GetSingle(x => x.SyncToShopbox != null && (bool)x.SyncToShopbox);
                if (warehouseObj != null)
                {
                    whsIdToSyncWithSb = warehouseObj.Id;
                }
                var warehouseObjForOC = await _warehouseManipulations.GetSingle(x => x.SyncToOpencart != null && (bool)x.SyncToOpencart);
                if (warehouseObjForOC != null)
                {
                    whsIdToSyncWithOc = warehouseObjForOC.Id;
                }

                if (stockObj == null)
                {
                    Stock stock = new Stock();
                    stock.OnStock = warehouseReceivedOrder.ReceivedQty;
                    stock.ProductId = productId;
                    stock.WarehouseId = order.WarehouseId;
                    stock.LocationId = warehouseReceivedOrder.LocationId;
                    await _stockManipulations.Add(stock);
                }
                else
                {
                    stockObj.OnStock = stockObj.OnStock + warehouseReceivedOrder.ReceivedQty;
                    await _stockManipulations.Update(stockObj, new Dictionary<string, object>());
                }
                var productSupplier = productSuppliers.FirstOrDefault(x => x.ProductId == productId && x.SupplierId == order.SupplierId);

                await AddSupplierTransferHistory(order.Id, productId, warehouseReceivedOrder, allProducts, productSupplier, true);
                await trackProductStock(order, warehouseReceivedOrder, allProducts, allCustomers, allCurrencies, true);

                if (whsIdToSyncWithSb != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithSb))
                {
                    await _syncForIntegrations.OnStock_Update(productObj, whsIdToSyncWithSb, 0);
                }

                if (whsIdToSyncWithOc != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithOc))
                {
                    await _syncForIntegrations.OnStock_Update(productObj, 0, whsIdToSyncWithOc);
                }

                if (stockObj != null)
                {
                    await _syncForIntegrations.OnStock_Update(productObj, 0, 0);
                }
            }
        }

        private async Task updateTransferOnStock(WarehouseOrder order, int productId,
            WarehouseReceivedOrder warehouseReceivedOrder,
            List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts, List<DTO_CustomerSimplifiedModelWithCurrencyId> allCustomers, List<Currency> allCurrencies, int? fromLocationId = null)
        {
            if (warehouseReceivedOrder != null && warehouseReceivedOrder.Id == 0)
            {
                int orderId = order.Id;
                var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == productId
                    && x.LocationId == warehouseReceivedOrder.LocationId
                    && x.WarehouseId == warehouseReceivedOrder.WarehouseId);

                var productObj = allProducts.FirstOrDefault(x => x.Id == productId);

                var whsIdToSyncWithSb = 0;
                var whsIdToSyncWithOc = 0;
                /*get warehouseId and set*/
                var warehouseObj = await _warehouseManipulations.GetSingle(x => x.SyncToShopbox != null && (bool)x.SyncToShopbox);
                if (warehouseObj != null)
                {
                    whsIdToSyncWithSb = warehouseObj.Id;
                }
                var warehouseObjForOC = await _warehouseManipulations.GetSingle(x => x.SyncToOpencart != null && (bool)x.SyncToOpencart);
                if (warehouseObjForOC != null)
                {
                    whsIdToSyncWithOc = warehouseObjForOC.Id;
                }

                if (stockObj == null)
                {
                    Stock stock = new Stock();
                    stock.OnStock = warehouseReceivedOrder.ReceivedQty;
                    stock.ProductId = productId;
                    stock.WarehouseId = warehouseReceivedOrder.WarehouseId;
                    stock.LocationId = warehouseReceivedOrder.LocationId;
                    await _stockManipulations.Add(stock);
                }
                else
                {
                    stockObj.OnStock = stockObj.OnStock + warehouseReceivedOrder.ReceivedQty;
                    await _stockManipulations.Update(stockObj, new Dictionary<string, object>());
                }
                await AddSupplierTransferHistory(orderId, productId, warehouseReceivedOrder, allProducts, null, false, fromLocationId);
                await trackProductStock(order, warehouseReceivedOrder, allProducts, allCustomers, allCurrencies, false, fromLocationId);

                if (whsIdToSyncWithSb != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithSb))
                {
                    await _syncForIntegrations.OnStock_Update(productObj, whsIdToSyncWithSb, 0);
                }

                if (whsIdToSyncWithOc != 0 && stockObj != null && stockObj.WarehouseId.Equals(whsIdToSyncWithOc))
                {
                    await _syncForIntegrations.OnStock_Update(productObj, 0, whsIdToSyncWithOc);
                }

                if (stockObj != null)
                {
                    await _syncForIntegrations.OnStock_Update(productObj, 0, 0);
                }
            }
        }

        private async Task AddSupplierTransferHistory(int orderId, int productId,
            WarehouseReceivedOrder warehouseReceivedOrder, List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts,
            ProductSupplier productSupplier, bool fromSupplier, int? fromLocationId = null)
        {
            if (warehouseReceivedOrder != null && warehouseReceivedOrder.Id == 0)
            {
                ProductStockHistory stock = new ProductStockHistory();
                stock.OrderId = orderId;
                stock.ProductId = productId;
                stock.WarehouseId = warehouseReceivedOrder.WarehouseId;
                stock.LocationId = warehouseReceivedOrder.LocationId;
                stock.BatchNumber = warehouseReceivedOrder.BatchNumber;

                stock.Qty = warehouseReceivedOrder.ReceivedQty;

                stock.Date = DateTime.Now;

                if (fromSupplier)
                {
                    stock.ReceivedDate = warehouseReceivedOrder.ReceivedOn;
                    if (stock.ReceivedDate == null)
                    {
                        stock.ReceivedDate = DateTime.Now;
                    }
                } else
                {
                    stock.ReceivedDate = DateTime.Now;
                }

                if (stock.ReceivedDate != null && stock.ReceivedDate.Value.TimeOfDay == TimeSpan.Zero)
                {
                    stock.ReceivedDate = stock.ReceivedDate.Value.Date.Add(stock.Date.TimeOfDay);
                }

                stock.Type = Constants.WAREHOUSE;

                stock.OrderItemId = warehouseReceivedOrder.OrderItemId;

                var locationObj = await _warehouseLocationsManipulations.GetById(stock.LocationId);
                if (locationObj != null)
                {
                    stock.LocationName = locationObj.Name;
                }

                if (fromLocationId != null)
                {
                    var fromLocationObj = await _warehouseLocationsManipulations.GetById(fromLocationId ?? 0);
                    if (fromLocationObj != null)
                    {
                        stock.FromLocationName = fromLocationObj.Name;
                        stock.FromLocation = fromLocationId;
                    }
                }

                if (warehouseReceivedOrder.CostPrice != null && warehouseReceivedOrder.CostPrice != 0)
                {
                    stock.CostPrice = warehouseReceivedOrder.CostPrice;
                    stock.CostPriceNOK = warehouseReceivedOrder.CostPriceNOK;

                    stock.Discounted = warehouseReceivedOrder.Discounted;
                    stock.DiscountedNOK = warehouseReceivedOrder.DiscountedNOK;
                }
                else if (productSupplier != null)
                {
                    stock.CostPrice = productSupplier.Discounted;
                    stock.CostPriceNOK = productSupplier.RealCostNOK;
                    stock.Discounted = productSupplier.Discounted;
                    stock.DiscountedNOK = productSupplier.RealCostNOK;
                }
                else
                {
                    var productObj = allProducts.FirstOrDefault(x => x.Id == productId);
                    if (productObj != null)
                    {
                        stock.CostPrice = productObj.CostPrice;
                        stock.CostPriceNOK = productObj.CostPrice;
                        stock.Discounted = productObj.CostPrice;
                        stock.DiscountedNOK = productObj.CostPrice;
                    }
                }

                await _stockHistoryManipulations.Add(stock);
            }
        }

        private async Task trackProductStock(WarehouseOrder order,
                                        WarehouseReceivedOrder warehouseReceivedOrder,
                                        List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts,
                                        List<DTO_CustomerSimplifiedModelWithCurrencyId> allCustomers,
                                        List<Currency> currencies,
                                        bool fromSupplier,
                                        int? fromLocationId = null)
        {
            if (warehouseReceivedOrder != null && warehouseReceivedOrder.Id == 0)
            {
                int orderId = order.Id;
                int productId = warehouseReceivedOrder.ProductId;
                ProductStockTracking stock = new ProductStockTracking();
                stock.OrderId = orderId;
                stock.SupplierId = order.SupplierId;

                var supplierObj = allCustomers.FirstOrDefault(x => x.Id == order.SupplierId);
                if (supplierObj != null)
                {
                    stock.CurrencyId = supplierObj.CurrencyId;
                }

                stock.ProductId = productId;
                stock.WarehouseId = warehouseReceivedOrder.WarehouseId;
                stock.LocationId = warehouseReceivedOrder.LocationId;
                stock.BatchNumber = warehouseReceivedOrder.BatchNumber;
                stock.Qty = warehouseReceivedOrder.ReceivedQty;
                stock.Date = DateTime.Now;
                stock.Type = order.Type;

                stock.OrderItemId = warehouseReceivedOrder.OrderItemId;

                var locationObj = await _warehouseLocationsManipulations.GetById(stock.LocationId);
                if (locationObj != null)
                {
                    stock.LocationName = locationObj.Name;
                }

                if (fromLocationId != null)
                {
                    var fromLocationObj = await _warehouseLocationsManipulations.GetById(fromLocationId ?? 0);
                    if (fromLocationObj != null)
                    {
                        stock.FromLocationName = fromLocationObj.Name;
                        stock.FromLocation = fromLocationId;
                    }
                }
                var productObj = allProducts.FirstOrDefault(x => x.Id == productId);
                if (productObj != null)
                {
                    stock.CostPrice = warehouseReceivedOrder.CostPrice;// productObj.CostPrice;
                    //var costPriceNOK = warehouseReceivedOrder. GetPriceInNOK(stock.CurrencyId, stock.CostPrice ?? 0, currencies);
                    stock.CostPriceNOK = warehouseReceivedOrder.CostPriceNOK;
                    stock.Discounted = warehouseReceivedOrder.Discounted;
                    stock.DiscountedNOK = warehouseReceivedOrder.DiscountedNOK;
                }
                await _productStocksTrackingRepository.Add(stock);
            }
        }

        //private decimal GetPriceInNOK(int? currencyId, float costPrice, List<Currency> currencies)
        //{
        //    if (currencyId != null)
        //    {
        //        var currencyObj = currencies.Where(x => x.CurrencyId == currencyId && x.ValidFrom <= DateTime.Now.Date).OrderByDescending(x => x.ValidFrom).FirstOrDefault();
        //        if (currencyObj != null)
        //        {
        //            var priceInNOK = costPrice * currencyObj.ExchangeRate;
        //            return (decimal)priceInNOK;
        //        }
        //        else return (decimal)costPrice;
        //    }
        //    else return (decimal)costPrice;
        //}

        private async Task AddAdjustReturnHistory(WarehouseOrder order, WarehouseOrderItemSaveModel item, List<DTO_ProductSimplifiedManageReturnAndTakeOut> allProducts)
        {
            if (item != null)
            {
                ProductStockHistory stock = new ProductStockHistory();
                stock.OrderId = order.Id;
                stock.ProductId = item.ProductId;
                stock.WarehouseId = order.WarehouseId;
                stock.LocationId = item.AdjustOrder.LocationId;
                stock.BatchNumber = item.AdjustOrder.BatchNumber;
                stock.Qty = item.ReceivedQty ?? 0;
                stock.Date = DateTime.Now;
                if (item.ReceivedOn != null)
                {
                    stock.ReceivedDate = item.ReceivedOn;
                } else
                {
                    stock.ReceivedDate = DateTime.Now;
                }
                if (stock.ReceivedDate != null && stock.ReceivedDate.Value.TimeOfDay == TimeSpan.Zero)
                {
                    stock.ReceivedDate = stock.ReceivedDate.Value.Date.Add(stock.Date.TimeOfDay);
                }
                stock.Type = Constants.WAREHOUSE;
                stock.OrderItemId = item.Id;

                var locationObj = await _warehouseLocationsManipulations.GetById(stock.LocationId);
                if (locationObj != null)
                {
                    stock.LocationName = locationObj.Name;
                }
                var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);

                if (item.CostPrice != null && item.CostPrice != 0)
                {
                    stock.CostPrice = item.CostPrice;
                    stock.CostPriceNOK = item.CostPriceNOK;
                    stock.Discounted = item.Discounted;
                    stock.DiscountedNOK = item.DiscountedNOK;
                }
                else if (productObj != null)
                {
                    stock.CostPrice = productObj.CostPrice;
                    stock.CostPriceNOK = productObj.CostPrice;
                    stock.Discounted = productObj.CostPrice;
                    stock.DiscountedNOK = productObj.CostPrice;
                }
                await _stockHistoryManipulations.Add(stock);
            }
        }

        private WarehouseReceivedOrder MapModel(WarehouseReceivedOrder sourceObj)
        {
            WarehouseReceivedOrder warehouseReceivedOrder = CommonHelper.Clone<WarehouseReceivedOrder>(sourceObj);
            return warehouseReceivedOrder;
        }

        private decimal calculateAvgCostPriceNOK(OrderOverview orderOverviewObj, WarehouseOrderItem warehouseOrderItem, List<WarehouseReceivedOrder> receivedOrders, DTO_ProductSimplifiedModelWithPriceAndVat productObj)
        {
            decimal newAvgCostPrice = orderOverviewObj != null ? orderOverviewObj.Net_Price ?? 0 : 0;

            if (receivedOrders != null && receivedOrders.Count > 0)
            {
                //if receiving is happening, then calculate the price from received orders
                var currentReceivedOrders = receivedOrders.Where(x => x.OrderItemId == warehouseOrderItem.Id && (x.ReceivedQty + x.AdjustedQty) > 0).OrderBy(x => x.ReceivedOn);
                if (currentReceivedOrders != null && currentReceivedOrders.Any())
                {
                    decimal remainingQty = orderOverviewObj.Qty ?? 0;
                    decimal totalUnitCost = 0;
                    decimal totalQty = 0;
                    foreach (var receivedItem in currentReceivedOrders)
                    {
                        var availableQty = receivedItem.ReceivedQty + receivedItem.AdjustedQty;
                        totalQty += availableQty ?? 0;
                        totalUnitCost += (decimal)(availableQty * receivedItem.DiscountedNOK);
                        remainingQty -= availableQty ?? 0;
                    }
                    if (remainingQty > 0)
                    {
                        totalUnitCost += remainingQty * productObj.CostPrice ?? 0;

                        totalQty = totalQty + remainingQty;//add this to find correct average of the price
                    }

                    if (totalQty > 0)
                    {
                        newAvgCostPrice = Math.Round((totalUnitCost / totalQty), 2, MidpointRounding.AwayFromZero);
                    }
                }
            }
            else
            {
                //if receiving is not started, we can simply take the price of the warehouse orderitem
                newAvgCostPrice = warehouseOrderItem.DiscountedNOK ?? 0;
            }


            return newAvgCostPrice;
        }

        private async Task<decimal> GetCostPrice(OrderOverview orderOverviewObj, DTO_ProductSimplifiedModelWithPriceAndVat productObj)
        {
            var batchNumbers = await GetBatchnumbersByLocation((int)orderOverviewObj.Product_Id, (int)orderOverviewObj.LocationId, orderOverviewObj.Order_Id, orderOverviewObj.Id);
            /* Logic to construct costprice */
            List<string> selectedBatchNumbers = new List<string>();
            if (!string.IsNullOrEmpty(orderOverviewObj.BatchNumber))
            {
                selectedBatchNumbers = JsonConvert.DeserializeObject<List<string>>(orderOverviewObj.BatchNumber);
            }
            var selectedBatchObjs = batchNumbers.Where(x => selectedBatchNumbers.Contains(x.BatchNumber)).ToList();
            decimal orderLineCostPrice = orderOverviewObj.Net_Price ?? 0;
            if (selectedBatchNumbers != null && selectedBatchNumbers.Count > 0)
            {
                decimal totalCost = 0;
                decimal remainingQty = orderOverviewObj.Qty ?? 0;

                foreach (var batch in batchNumbers)
                {
                    if (selectedBatchNumbers.Contains(batch.BatchNumber))
                    {
                        decimal batchOnStock = Math.Min(batch.OnStock ?? 0, remainingQty);
                        decimal batchCostPrice = batch.UnitCost ?? 0;
                        totalCost += batchOnStock * batchCostPrice;
                        remainingQty -= batchOnStock;
                    }
                }
                if (remainingQty > 0)
                {
                    totalCost += remainingQty * productObj.CostPrice ?? 0;
                }
                orderLineCostPrice = totalCost / orderOverviewObj.Qty ?? 0;
            }
            else
            {
                orderLineCostPrice = productObj.CostPrice ?? 0;
            }
            /**/
            return orderLineCostPrice;
        }

        private async Task<decimal> GetCurrencyConvertedCostPrice(DTO_OrderSimplifiedModelWithCurrencyId saleOrderObj, decimal costPrice)
        {
            if (saleOrderObj != null && saleOrderObj.InvoiceCurrencyId != null && saleOrderObj.InvoiceCurrencyId > 0)
            {
                var currencies = await _currencyRepository.GetMultiple(x => x.CurrencyId == saleOrderObj.InvoiceCurrencyId);
                var currencyList = currencies.OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRate = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRate != null)
                {
                    costPrice = Math.Round((costPrice / currencyExchangeRate.ExchangeRate), 2, MidpointRounding.AwayFromZero);
                }
            }
            return costPrice;
        }
        private async Task<List<ReceivedOrderWrapper>> GetBatchnumbersByLocation(int product_id, int location_id, int order_id, int orderoverview_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
            // var allOrderMaterials = _orderMaterialsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id && x.LocationId == location_id);
            // Get only available batches
            var getBatchNumbers = await _receivedOrdersManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && ((x.ReceivedQty + x.AdjustedQty) > 0) && x.ProductId == product_id && x.LocationId == location_id);
            getBatchNumbers = getBatchNumbers.OrderBy(x => x.ReceivedOn);

            if (order_id != 0 && orderoverview_id != 0)
            {
                var warehouseOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => x.SaleOrderId != null && x.SaleOrderId == order_id && x.SaleOrderlineId != null && x.SaleOrderlineId == orderoverview_id);
                if (warehouseOrderItems != null && warehouseOrderItems.Count() > 0)
                {
                    var orderItemIds = warehouseOrderItems.Select(x => x.Id);
                    getBatchNumbers = getBatchNumbers.Where(x => orderItemIds.Contains(x.OrderItemId));
                }
                else
                {
                    //return only those items which are not reserved
                    var reservedwarehouseOrderItems = await _orderItemsManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => x.ProductId == product_id && x.SaleOrderId != null && x.SaleOrderlineId != null);
                    if (reservedwarehouseOrderItems != null && reservedwarehouseOrderItems.Count() > 0)
                    {
                        var orderItemIds = reservedwarehouseOrderItems.Select(x => x.Id);
                        getBatchNumbers = getBatchNumbers.Where(x => !orderItemIds.Contains(x.OrderItemId));//return only those items which are not reserved
                    }
                }
            }

            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
            {
                ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                model.BatchNumber = groupedByBatchNumber.Key;
                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                model.OnStock = receivedQties + adjustedQties;
                decimal totalUnitCost = 0;
                decimal totalQty = 0;
                foreach (var batchObj in groupedByBatchNumber)
                {
                    var availableQty = batchObj.ReceivedQty + batchObj.AdjustedQty;
                    totalQty += availableQty ?? 0;
                    totalUnitCost += (decimal)(availableQty * batchObj.DiscountedNOK);
                }
                model.UnitCost = totalUnitCost != 0 ? Math.Round(totalUnitCost / totalQty, 2, MidpointRounding.AwayFromZero) : 0;

                if (model.OnStock != null && model.OnStock > 0)
                {
                    listOfBatches.Add(model);
                }
            }
            return listOfBatches;
        }

        private string queryToGetInventoryRecords()
        {
            var queryToGetResults = @"WITH CTE_ProductSupplier AS (
	                                    SELECT PS.*
	                                    FROM ProductSupplier PS
	                                    WHERE PS.IsMain = 1 
	                                    AND PS.Id = (SELECT MIN(Id) FROM ProductSupplier WHERE ProductId = PS.ProductId AND IsMain = 1)
                                    )
                                    SELECT 
                                        SSP.*, 
                                        COALESCE(SP.UpdatedQuantityValue, 0) AS UpdatedQuantityValue,
                                        PR.Number AS ProductNumber, 
                                        PR.Name AS ProductName, 
                                        Customer.Name AS CustomerName,
                                        PG.Name AS ProductGroupName, 
                                        PG.Id AS ProductGroupId, 
                                        Warehouse.Name AS WarehouseName,
                                        WarehouseLocation.Name AS LocationName 
                                    FROM StockSnapshot SSP
                                    LEFT JOIN Warehouse ON Warehouse.Id = SSP.WarehouseId
                                    LEFT JOIN WarehouseLocation ON WarehouseLocation.Id = SSP.LocationId
                                    INNER JOIN Product PR ON PR.Id = SSP.ProductId AND PR.IsActive = 1
                                    LEFT JOIN ProductGroup PG ON PG.Id = PR.Group_Id
                                    LEFT JOIN CTE_ProductSupplier PS ON PR.Id = PS.ProductId
                                    LEFT JOIN Customer ON Customer.Id = PS.SupplierId
                                    LEFT JOIN (
                                        SELECT StockSnapshotId, COALESCE(SUM(Qty * CostPrice) / NULLIF(SUM(Qty), 0), 0) AS UpdatedQuantityValue
                                        FROM StockSnapshotPrice 
                                        GROUP BY StockSnapshotId
                                    ) SP ON SP.StockSnapshotId = SSP.Id
                                    WHERE CONVERT(DATE, SSP.Date) <= @date;";
            return queryToGetResults;
        }

        private async Task UpdateOrderItemPrices(WarehouseOrder order, List<WarehouseOrderItemSaveModel> orderItems)
        {
            var productIds = orderItems.Select(x => x.ProductId).Distinct().ToList();
            if (productIds == null) productIds = new List<int>();

            var allOrderItemList = await _orderItemsManipulations.GetMultiple(x => x.OrderId == order.Id && productIds.Contains(x.ProductId));
            var allAdjustOrderList = await _adjustOrdersManipulations.GetMultiple(x => productIds.Contains(x.ProductId));
            var productStockHistory = await _productStockHistoryRepository.GetMultiple(x => x.OrderId == order.Id && productIds.Contains(x.ProductId));

            foreach (var item in orderItems)
            {
                // Update WarehouseOrderItem
                var orderItem = allOrderItemList.FirstOrDefault(x => x.Id == item.Id);
                if (orderItem != null)
                {
                    orderItem.Discount = item.Discount;
                    orderItem.Discounted = item.Discounted;
                    orderItem.DiscountedNOK = item.DiscountedNOK;
                    orderItem.CostPrice = item.CostPrice;
                    orderItem.CostPriceNOK = item.CostPriceNOK;
                    orderItem.ModifiedBy = _authServices.GetUserId();
                    orderItem.ModifiedOn = DateTime.Now;
                    await _orderItemsManipulations.Update(orderItem);
                }

                // Update WarehouseAdjustOrder
                var warehouseAdjustOrderItem = allAdjustOrderList.FirstOrDefault(x => x.OrderItemId == item.Id);
                if (warehouseAdjustOrderItem != null)
                {
                    warehouseAdjustOrderItem.Discounted = item.Discounted;
                    warehouseAdjustOrderItem.DiscountedNOK = item.DiscountedNOK;
                    warehouseAdjustOrderItem.CostPrice = item.CostPrice;
                    warehouseAdjustOrderItem.CostPriceNOK = item.CostPriceNOK;
                    await _adjustOrdersManipulations.Update(warehouseAdjustOrderItem);
                }

                if (item.ReceivedQty != null && item.ReceivedOrders != null)
                {
                    for (int i = 0; i < item.ReceivedOrders.Count; i++)
                    {
                        var recOrder = item.ReceivedOrders[i];
                        // Update WarehouseReceivedOrder price details!
                        var obj = await _receivedOrdersManipulations.GetById(recOrder.Id);
                        decimal oldDiscountedNOKPrice = obj?.DiscountedNOK ?? 0;
                        if (obj != null)
                        {
                            obj.Discount = recOrder.Discount;
                            obj.Discounted = recOrder.Discounted;
                            obj.DiscountedNOK = recOrder.DiscountedNOK;
                            obj.CostPrice = recOrder.CostPrice;
                            obj.CostPriceNOK = recOrder.CostPriceNOK;
                            await _receivedOrdersManipulations.Update(obj);
                        }

                        // Update the productstockhistory if exists and price is not same!
                        var stockHistory = productStockHistory.FirstOrDefault(x =>
                            x.OrderId == item.OrderId &&
                            x.DiscountedNOK == oldDiscountedNOKPrice && // to differentitate, if it is from same orderitem but has split!
                            x.OrderItemId == recOrder.OrderItemId &&
                            x.Qty == recOrder.ReceivedQty &&
                            x.ProductId == recOrder.ProductId &&
                            x.WarehouseId == recOrder.WarehouseId &&
                            x.LocationId == recOrder.LocationId);

                        if (stockHistory != null)
                        {
                            stockHistory.CostPrice = recOrder.CostPrice;
                            stockHistory.CostPriceNOK = recOrder.CostPriceNOK;
                            stockHistory.Discounted = recOrder.Discounted;
                            stockHistory.DiscountedNOK = recOrder.DiscountedNOK;
                            await _productStockHistoryRepository.Update(stockHistory);

                            await updateCostOnStockSnapshot(stockHistory.Id, stockHistory.DiscountedNOK ?? 0);
                        }
                    }
                }
            }
        }

        #endregion Private_Methods
    }
}
