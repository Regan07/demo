using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.ReportServices;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class StocksController : ControllerBase
    {
        private readonly IDBRepository<Stock> _commonManipulations;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationManipulations;
        private readonly IDBRepository<OrderOverview> _orderMaterialsManipulations;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrdersRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _warehouseReceiveRepository;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IStockServices _stockServices;
        private readonly ILoggerManager _logger;

        public StocksController(IDBRepository<Stock> commonManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationManipulations,
            IDBRepository<OrderOverview> orderMaterialsManipulations,
             IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<WarehouseReceivedOrder> warehouseReceiveRepository,
            IStockServices stockServices,
            ILoggerManager logger)
        {
            _commonManipulations = commonManipulations;
            _warehouseLocationManipulations = warehouseLocationManipulations;
            _orderMaterialsManipulations = orderMaterialsManipulations;
            _warehouseOrdersRepository = warehouseOrdersRepository;
            _warehouseOrderItemsRepository = warehouseOrderItemsRepository;
            _ordersRepository = ordersRepository;
            _warehouseReceiveRepository = warehouseReceiveRepository;
            _stockServices = stockServices;
            _logger = logger;
        }

        //[HttpGet]
        //public ActionResult<List<StockWrapper>> Get()
        //{
        //    return await _stockServices.GetStockIndex(new StockListFilter());
        //}

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Stock> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(async () => await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query)));
            return result;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<ActionResult<PaginationResponse<StockWrapper>>> Filter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            StockListFilter paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var parameters = constructPaginationParams(paginationRequest);

            var stocksPagination = await dBProcedureRepository.GetStocksPagination(parameters);
            var stocks = stocksPagination.ToList();
            var results = await _stockServices.GetStockIndex(paginationRequest, stocks);
            
            var finalResult = new PaginationResponse<StockWrapper>()
            {
                total = 0,
                items = results
            };

            var paginateItemsCount = finalResult.items != null && finalResult.items.Any() ? finalResult.items.Count() : 0;
            if (paginateItemsCount > 0 && paginateItemsCount > paginationRequest.rowsPerPage)
            {
                finalResult.HasNextPage = true;

                // to remove the last item from list
                var list = finalResult.items.ToList();
                list.RemoveAt(list.Count - 1);
                finalResult.items = list.AsEnumerable();
            }

            return finalResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            StockListFilter paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;

            var parameters = constructPaginationParams(paginationRequest);
            return await dBProcedureRepository.GetPaginateStocksCount(parameters);
        }

        private DynamicParameters constructPaginationParams(StockListFilter paginationRequest)
        {
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";//0 - ASC , 1 - DESC
           
            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }
            DynamicParameters parameters = new DynamicParameters();
            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;


            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;
            
            parameters.Add("@searchterm", searchTerm);
            parameters.Add("@warehouse", paginationRequest.Warehouse ?? 0);
            parameters.Add("@productid", paginationRequest.ProductId ?? 0);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy ?? "productnumber");

            parameters.Add("@sortOrder", sortOrder);

            return parameters;
        }

        [HttpPost]
        [Route("get_inventory_report")]
        public async Task<InventoryResponseModel> GetInventoryReport(InventoryRequestModel filter)
        {
            return await _stockServices.InventoryReportData(filter);
        }

        [HttpPost]
        [Route("get_product_usage_report")]
        public async Task<List<ProductUsageResponse>> GetProductUsageReport([FromBody] List<int> productGroupIds)
        {
            return await _stockServices.GetProductUsageData(productGroupIds);
        }

        [HttpPost]
        [Route("generate_excel_inventory")]
        public async Task<string> GenerateExcelTurnover(InventoryRequestModel model)
        {
            var filePath = await _stockServices.ExportTurnoverData(model);
            return Path.GetFileName(filePath);
        }

        //[HttpGet]
        //[Route("update_existing_available_for_product")]
        //public ActionResult<bool> UpdateAvailableValueOnProduct()
        //{
        //    return _stockServices.UpdateAvailableQtyOnExistingProducts(new List<int>(0), new List<Product>());
        //}

        [HttpPost]
        [Route("generate_excel_monthusage")]
        public async Task<string> GenerateMonthUsageReport([FromBody] List<int> productGroupIds)
        {
            var filePath = await _stockServices.ExportMonthUsageData(productGroupIds);
            return Path.GetFileName(filePath);
        }

        [HttpGet]
        [Route("get_open_orders/{productId}")]
        public async Task<List<OpenOrder>> OpenOrders(int productId)
        {
            return await _stockServices.GetOpenOrders(productId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Stock>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_by_product/{id}")]
        public async Task<ActionResult<Stock>> GetByProduct(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.ProductId == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_product_by_warehouse")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouse(int product_id, int warehouse_id)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            //var getAllOrderMaterials = await _orderMaterialsManipulations.GetMultiple(x => x.Product_Id == product_id && x.Invoice_Id == null);
            var getAllLocationsEnumList = await _warehouseLocationManipulations.GetAll();
            var getAllLocations = getAllLocationsEnumList.OrderBy(x => x.Name).ToList();
            if (stockObj != null)
            {
                foreach (var stock in stockObj)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = stock.LocationId;
                    var getLocation = getAllLocations.Find(x => x.Id == stock.LocationId);
                    if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                    else productInStock.Location_Name = "";
                    // Reduce picked qty from Customer Order
                    //var getCustomerOrder = getOrderMaterials.Find(x => x.LocationId == stock.LocationId && (x.OrderIndex == null || x.OrderIndex <= 0));
                    //if (getCustomerOrder != null)
                    //{
                    //    var onCustomerQty = getCustomerOrder.Qty ?? 0;
                    //    decimal onMaterialPickedQty = 0;
                    //    onMaterialPickedQty += getCustomerOrder.PickedQty ?? 0;
                    //    var getSplittedItems = getAllOrderMaterials.Where(x => x.OrderIndex == getCustomerOrder.Id).ToList();
                    //    onMaterialPickedQty += getSplittedItems.Sum(x => x.PickedQty ?? 0);

                    //    var getOnCustomerOrderStock = onCustomerQty - onMaterialPickedQty;

                    //    productInStock.On_Stock = (stock.OnStock - (float)getOnCustomerOrderStock);
                    //} 
                    //else productInStock.On_Stock = stock.OnStock;
                    productInStock.On_Stock = stock.OnStock;
                    productInStockModel.Add(productInStock);
                }
            }

            return productInStockModel;
        }

        [HttpGet]
        [Route("get_product_by_warehouse_for_orderoverview")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouseForOrderOverview(
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationsManipulations,
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            int product_id, int warehouse_id, string search_term = "", bool forpwa = false, int existing_location_id = 0)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stocks = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            var warehouseLocations = await _warehouseLocationManipulations.GetMultiple(x => x.WarehouseId == warehouse_id);
            var productDefaultWarehouseLocation = await productWarehouseLocationsManipulations.GetSingle(x => x.ProductId == product_id && x.WarehouseId == warehouse_id);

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
                    var invoicesInDraft = await invoicesRepository.GetMultiple(x => x.Type == Constants.INVOICE_TYPE_INVOICE && x.Status == Constants.INVOICE_STATUS_DRAFT);
                    List<int> draftInvoices = new List<int>();
                    if (invoicesInDraft != null && invoicesInDraft.Count() > 0)
                    {
                        draftInvoices = invoicesInDraft.Select(x => x.Id).ToList();
                    }
                    var getAllOrderMaterials = await _orderMaterialsManipulations.GetMultiple(x => x.Product_Id == product_id && x.WarehouseId != null && x.WarehouseId == warehouse_id
                                                                                && ((x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                                    || (x.Invoice_Id != null && draftInvoices.Contains((int)x.Invoice_Id))));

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

        [HttpGet]
        [Route("get_product_by_warehouse_and_location")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouse(int product_id, int warehouse_id, int locationid)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _warehouseReceiveRepository.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id && x.LocationId == locationid);
            var locations = stockObj.GroupBy(x => x.LocationId);
            var getAllLocations = _warehouseLocationManipulations.GetAll().Result.OrderBy(x => x.Name).ToList();
            if (locations != null)
            {
                foreach (var locationItem in locations)
                {
                    foreach (var item in locationItem)
                    {
                        item.BatchNumber = string.IsNullOrEmpty(item.BatchNumber) ? null : item.BatchNumber;
                    }
                    var batchNumbers = locationItem.GroupBy(x => x.BatchNumber);
                    foreach (var batchItem in batchNumbers)
                    {
                        ProductInStockModel productInStock = new ProductInStockModel();
                        productInStock.Id = product_id;
                        productInStock.Warehouse_Id = warehouse_id;
                        productInStock.LocationId = locationItem.Key;
                        var getLocation = getAllLocations.Find(x => x.Id == locationItem.Key);
                        if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                        else productInStock.Location_Name = "";
                        productInStock.BatchNumber = batchItem.Key;
                        productInStock.On_Stock = batchItem.Sum(x => (x.ReceivedQty + x.AdjustedQty));
                        productInStockModel.Add(productInStock);
                    }
                }
            }
            return productInStockModel;
        }


        [HttpGet]
        [Route("get_product_by_warehouse_for_ccsheet")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouseForCCSheet(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<CCSheet> ccSheetRepository,
            int product_id, int warehouse_id, int ccsheet_id)
        {
            var ccSheetObj = await ccSheetRepository.GetById(ccsheet_id);
            if (ccSheetObj == null)
            {
                throw new Exception("Respective CCSheet is not found!");
            }

            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(product_id);
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            //var getAllOrderMaterials = await _orderMaterialsManipulations.GetMultiple(x => x.Product_Id == product_id && x.Invoice_Id == null);
            var getAllLocationsEnumList = await _warehouseLocationManipulations.GetAll();
            var getAllLocations = getAllLocationsEnumList.OrderBy(x => x.Name).ToList();
            if (stockObj != null)
            {
                foreach (var stock in stockObj)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = stock.LocationId;
                    var getLocation = getAllLocations.Find(x => x.Id == stock.LocationId);
                    if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                    else productInStock.Location_Name = "";

                    var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.WarehouseId == warehouse_id && x.Product_Id == product_id);
                    var reservedQty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);

                    //calculate the available always before the below code
                    productInStock.Available = stock.OnStock - reservedQty;

                    productInStock.On_Stock = stock.OnStock;

                    if (ccSheetObj.IncludeReservedProducts != null && (bool)ccSheetObj.IncludeReservedProducts && productInStock.On_Stock != 0)
                    {
                        productInStock.On_Stock = productInStock.On_Stock - reservedQty;
                    }

                    productInStockModel.Add(productInStock);
                }
            }

            return productInStockModel;
        }

        [HttpGet]
        [Route("get_product_by_warehouse_and_location_ccsheet")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouseForCCSheet(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<CCSheet> ccSheetRepository,
            int product_id, int warehouse_id, int locationid, int ccsheet_id)
        {

            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(product_id);

            var ccSheetObj = await ccSheetRepository.GetById(ccsheet_id);
            if(ccSheetObj == null)
            {
                throw new Exception("Respective CCSheet is not found!");
            }

            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _warehouseReceiveRepository.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id && x.LocationId == locationid);
            var locations = stockObj.GroupBy(x => x.LocationId);
            var getAllLocations = _warehouseLocationManipulations.GetAll().Result.OrderBy(x => x.Name).ToList();
            if (locations != null)
            {
                foreach (var locationItem in locations)
                {
                    foreach (var item in locationItem)
                    {
                        item.BatchNumber = string.IsNullOrEmpty(item.BatchNumber) ? null : item.BatchNumber;
                    }
                    var batchNumbers = locationItem.GroupBy(x => x.BatchNumber);
                    foreach (var batchItem in batchNumbers)
                    {
                        ProductInStockModel productInStock = new ProductInStockModel();
                        productInStock.Id = product_id;
                        productInStock.Warehouse_Id = warehouse_id;
                        productInStock.LocationId = locationItem.Key;
                        var getLocation = getAllLocations.Find(x => x.Id == locationItem.Key);
                        if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                        else productInStock.Location_Name = "";
                        productInStock.BatchNumber = batchItem.Key;
                        decimal? onStock = batchItem.Sum(x => (x.ReceivedQty + x.AdjustedQty));
                        productInStock.On_Stock = onStock;

                        var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.LocationId == locationid && x.Product_Id == product_id);
                        var reservedQty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);

                        //calculate the available always before the below code
                        productInStock.Available = (onStock ?? 0) - reservedQty;

                        if (ccSheetObj.IncludeReservedProducts != null && (bool)ccSheetObj.IncludeReservedProducts && productInStock.On_Stock != 0)
                        {
                            productInStock.On_Stock = productInStock.On_Stock - reservedQty;
                        }

                        productInStockModel.Add(productInStock);
                    }
                }
            }
            return productInStockModel;
        }

        [HttpGet]
        [Route("get_product_stock_count")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetProductStock(
            [FromServices] IDBRepository<Warehouse> warehouseRepository,
            [FromServices] IDBRepository<Invoice> invoicesRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationsManipulations,
            int product_id, int? warehouse_id, int? location_id)
        {
            List<ProductInStockModel> productInStockModels = new List<ProductInStockModel>();
            var stocks = await _commonManipulations.GetMultiple(x => x.ProductId == product_id);
            var invoicesInDraft = await invoicesRepository.GetMultiple(x => x.Type == Constants.INVOICE_TYPE_INVOICE && x.Status == Constants.INVOICE_STATUS_DRAFT);
            List<int> draftInvoices = new List<int>();
            if (invoicesInDraft != null && invoicesInDraft.Count() > 0)
            {
                draftInvoices = invoicesInDraft.Select(x => x.Id).ToList();
            }
            var orderMaterials = await _orderMaterialsManipulations.GetMultiple(x => x.Product_Id == product_id && ((x.Invoice_Id == null || x.Invoice_Id == 0)
                                                                        || (x.Invoice_Id != null && draftInvoices.Contains((int)x.Invoice_Id))));

            var warehouses = await warehouseRepository.GetMultiple(x => x.IsActive);
            var defaultWarehouse = await productWarehouseLocationsManipulations.GetSingle(x => x.ProductId == product_id);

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

            var groupedByWarehouse = stocks.GroupBy(x => x.WarehouseId);
            foreach (var warehouse in warehouses)
            {
                ProductInStockModel stockModel = new ProductInStockModel();

                stockModel.Warehouse_Name = warehouse.Name;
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
                var getCustomerOrderInStock = orderMaterials.Where(x => x.WarehouseId == warehouse.Id).ToList();
                if (getCustomerOrderInStock != null && getCustomerOrderInStock.Count() > 0)
                {
                    var onCustomerOrderQty = getCustomerOrderInStock.Sum(x => x.Qty ?? 0);
                    On_Stock = On_Stock - onCustomerOrderQty;
                }
                stockModel.On_Stock = On_Stock;
                productInStockModels.Add(stockModel);
            }
            return productInStockModels;
        }

        [HttpGet]
        [Route("get_warehouse_locations_with_stock")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetWarehouseWithLocations(int product_id,
            int warehouse_id, string search_term)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);
            var allLocations = new List<WarehouseLocation>();

            if (!string.IsNullOrEmpty(search_term))
            {
                var allLocationsEnumList = await _warehouseLocationManipulations.GetMultiple(x => x.WarehouseId == warehouse_id
                    && x.Name != null && x.Name.ToLower().Contains(search_term.ToLower()));

                allLocations = allLocationsEnumList.OrderBy(x => x.Name).Take(50).ToList();
            }
            else
            {
                var allLocationsEnumList = await _warehouseLocationManipulations.GetMultiple(x => x.WarehouseId == warehouse_id);
                allLocations = allLocationsEnumList.OrderBy(x => x.Name).Take(50).ToList();
            }
            if (stockObj != null)
            {
                foreach (var location in allLocations)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = location.Id;
                    productInStock.Location_Name = location.Name;
                    var getStock = stockObj.FirstOrDefault(x => x.LocationId == location.Id);
                    if (getStock != null)
                    {
                        productInStock.On_Stock = getStock.OnStock;
                    }
                    else
                    {
                        productInStock.On_Stock = 0;
                    }
                    productInStockModel.Add(productInStock);
                }
            }

            return productInStockModel;
        }

        [HttpGet]
        [Route("check_if_valid_location")]
        public async Task<ActionResult<int>> CheckIfWarehouseHasLocation(int warehouseid,
            string locationName)
        {
            var locations = await _warehouseLocationManipulations.GetMultiple(x => x.WarehouseId == warehouseid);
            if (locations != null)
            {
                var locationObj = locations.FirstOrDefault(x => x.Name == locationName);
                if (locationObj != null)
                {
                    return locationObj.Id;
                }
                else return 0;
            }
            else return 0;
        }

        [HttpPost]
        [Route("generate_xlsx_report")]
        public async Task<ActionResult<string>> GenerateXslxReport([FromServices] IDBProcedureRepository dBProcedureRepository, StockListFilter filter)
        {
            GenerateStockReport generateStockReport = new GenerateStockReport();
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@searchterm", string.Empty);
            parameters.Add("@warehouse", 0);
            parameters.Add("@offset", 0);
            parameters.Add("@limit", Int32.MaxValue);
            parameters.Add("@productid", filter.ProductId ?? 0);
            parameters.Add("@sortcolumn", "productnumber");
            parameters.Add("@sortOrder", "ASC");

            var stocksResponse = await dBProcedureRepository.GetStocksPagination(parameters);
            var stocks = stocksResponse.ToList();
            var stockRecords = await _stockServices.GetStockIndex(filter, stocks);
            var filePath = generateStockReport.GenerateReport(stockRecords);
            return Path.GetFileName(filePath);
        }

        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> Download(string fileName)//file id
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                return Content("File not exists!");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
            return File(memory, mimeType, Path.GetFileName(filePath));
        }

        [HttpGet("get_available_products_by_supplier/{supplierId}/{isMainSupplier}")]
        public async Task<ActionResult<List<PackageProduct>>> GetAvailableProducts(int supplierId, int isMainSupplier,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IDBRepository<UnitMatrix> unitmatricesRepository,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepository,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<OrderOverview> orderMaterialsRepository)
        {
            var currencyListObj = await currencyListRepository.GetAll();
            var getProductSuppliers = await productSuppliersRepository.GetMultiple(x => x.SupplierId == supplierId);
            if (isMainSupplier == 1)
            {
                getProductSuppliers = getProductSuppliers.Where(x => x.IsMain).ToList();
            }
            var allWorkflows = await productWorkflowRepository.GetAll();
            List<int> allProductIds = new List<int>();
            if (getProductSuppliers != null && getProductSuppliers.Count() > 0)
            {
                allProductIds = getProductSuppliers.Select(x => x.ProductId ?? 0).ToList();
            }

            List<OrderOverview> orderMaterials = new List<OrderOverview>();
            if (allProductIds.Count > 0)
            {
                var orderMaterialsEnumList = await orderMaterialsRepository.GetMultiple(x => x.Product_Id != null && allProductIds.Contains(x.Product_Id ?? 0));
                orderMaterials = orderMaterialsEnumList.ToList();
            }

            var productUnitMatices = new List<UnitMatrix>();
            if (allProductIds.Count > 0)
            {
                var productUnitMaticesEnumist = await unitmatricesRepository.GetMultiple(x => allProductIds.Contains((int)x.ProductId));
                productUnitMatices = productUnitMaticesEnumist.ToList();
            }

            var getAllSupplierProducts = new List<Product>();
            if (allProductIds != null && allProductIds.Count > 0)
            {
                var listOfProducts = await productsRepository.GetMultiple(x => (x.StockItem != null && (bool)x.StockItem) && allProductIds.Contains(x.Id) && !x.IsPackage);
                getAllSupplierProducts = listOfProducts.ToList();
            }

            var allWarehouseOrders = await _warehouseOrdersRepository.GetMultiple(x => x.Type.Equals(Constants.ORDER_TYPE_SUPPLIER) &&
          (x.Status.Equals(Constants.ORDER_STATE_ORDERED) || x.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS) || x.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED)));

            List<int> allOrderIds = new List<int>();
            if (allWarehouseOrders != null)
            {
                allOrderIds = allWarehouseOrders.Select(x => x.Id).ToList();
            }
            var allOrderItemsEnumList = await _warehouseOrderItemsRepository.GetMultiple(x => allOrderIds.Contains(x.OrderId));
            var allOrderItems = allOrderItemsEnumList.ToList();

            var getStockData = await _commonManipulations.GetAll();
            List<PackageProduct> getProductWithMinStock = new List<PackageProduct>();
            for (int i = 0; i < getAllSupplierProducts.Count; i++)
            {
                var productSerialize = JsonConvert.SerializeObject(getAllSupplierProducts[i]);
                ProductWithWorkflowWIN productObj = JsonConvert.DeserializeObject<ProductWithWorkflowWIN>(productSerialize);
                PackageProduct packageProduct = new PackageProduct();
                var stockObjs = getStockData.Where(x => x.ProductId == getAllSupplierProducts[i].Id);
                decimal availableStockCount = stockObjs.Sum(x => x.OnStock);
                decimal onOrderQty = getOnOrderedStockValuesPerProduct(getAllSupplierProducts[i].Id, allOrderItems);
                decimal minStock = 0;
                var unitObj = productUnitMatices.FirstOrDefault(x => x.ProductId == getAllSupplierProducts[i].Id && x.IsSupplier == true);
                if (unitObj != null)
                {
                    decimal qty = unitObj.Qty ?? 0;
                    decimal minqty = unitObj.MinQty ?? 0;
                    minStock = (qty * minqty);
                }
                var onCustomerOrderQty = getOnCustomerStockValuePerProduct(getAllSupplierProducts[i].Id, orderMaterials);
                decimal finalStockValue = availableStockCount;
                if (onCustomerOrderQty != 0 || onOrderQty != 0)
                {
                    availableStockCount = availableStockCount - onCustomerOrderQty;
                    finalStockValue = (finalStockValue + onOrderQty) - onCustomerOrderQty;
                }
                if (minStock != 0 && finalStockValue <= minStock)
                {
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
                    packageProduct.Product.Available = availableStockCount;
                    var getSupplier = getProductSuppliers.FirstOrDefault(x => x.ProductId == getAllSupplierProducts[i].Id && x.SupplierId == supplierId);
                    if (getSupplier != null)
                    {
                        packageProduct.SupplierDiscount = getSupplier.Discounted ?? 0;
                        packageProduct.SupplierArticleNumber = getSupplier.ArticleNumber;
                        var getSupplierCurrency = currencyListObj.FirstOrDefault(x => x.Id == getSupplier.CurrencyId);
                        if (getSupplierCurrency != null)
                        {
                            packageProduct.SupplierCurrency = getSupplierCurrency.Name;
                        }
                    }
                    getProductWithMinStock.Add(packageProduct);
                }
            }
            return getProductWithMinStock;
        }


        [HttpPost]
        [Route("get_available_products_for_low_stock_proposal/")]
        public async Task<ActionResult<List<PackageProductWithSupplierName>>> GetAvailableProducts(
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IDBRepository<UnitMatrix> unitmatricesRepository,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepository,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<OrderOverview> orderMaterialsRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromBody] List<int> supplierIds)
        {
            var currencyListObj = await currencyListRepository.GetAll();
            // var allCustomerOrders = await _ordersRepository.GetAll();
            var getProductSuppliers = await productSuppliersRepository.GetMultiple(x => x.IsMain);
            var getAllProductSuppliers = CommonHelper.Clone(getProductSuppliers);
            var allCustomers = await customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
            if (supplierIds != null && supplierIds.Count > 0)
            {
                getProductSuppliers = getProductSuppliers.Where(x => supplierIds.Contains(x.SupplierId)).ToList();
            }

            var allProducts = await productsRepository.GetMultiple(x => x.StockItem != null && (bool)x.StockItem);
            var allWorkflows = await productWorkflowRepository.GetAll();
            List<int> allProductIds = new List<int>();
            List<int> totalProductIds = new List<int>();

            totalProductIds = allProducts.Select(x => x.Id).ToList(); // getProductSuppliers.Select(x => x.ProductId ?? 0).ToList();

            if (getProductSuppliers != null && getProductSuppliers.Count() > 0)
            {
                allProductIds = getProductSuppliers.Select(x => x.ProductId ?? 0).ToList();
            }

            List<int> productsWithNoSupplier = new List<int>();
            if (((supplierIds != null && supplierIds.Count > 0 && supplierIds.Contains(-100)) || (supplierIds == null || supplierIds != null && supplierIds.Count == 0)))
            {
                var suppliersIds = getAllProductSuppliers.Select(x => (int)x.ProductId).ToList();
                productsWithNoSupplier = totalProductIds.Where(x => !suppliersIds.Contains(x)).ToList();
            }
            IEnumerable<OrderOverview> orderMaterials = new List<OrderOverview>();
            if (allProductIds.Count > 0 || productsWithNoSupplier.Count > 0)
            {
                orderMaterials = await orderMaterialsRepository.GetMultiple(x => x.Product_Id != null && (allProductIds.Contains((int)x.Product_Id) || productsWithNoSupplier.Contains((int)x.Product_Id)));
            }
            IEnumerable<UnitMatrix> productUnitMatices = new List<UnitMatrix>();
            if (allProductIds.Count > 0 || productsWithNoSupplier.Count > 0)
            {
                productUnitMatices = await unitmatricesRepository.GetMultiple(x => (allProductIds.Contains((int)x.ProductId) || productsWithNoSupplier.Contains((int)x.ProductId)));
            }

            var getAllSupplierProducts = new List<Product>();
            if ((allProductIds != null && allProductIds.Count > 0) || (productsWithNoSupplier != null && productsWithNoSupplier.Count > 0))
            {
                getAllSupplierProducts = allProducts.Where(x => (x.StockItem != null && (bool)x.StockItem)
                    && (allProductIds.Contains(x.Id) || productsWithNoSupplier.Contains(x.Id)) && ((x.IsPackage) || !x.IsPackage)).ToList();
            }

            var allWarehouseOrders = await _warehouseOrdersRepository.GetMultiple(x => x.Type.Equals(Constants.ORDER_TYPE_SUPPLIER) &&
               (x.Status.Equals(Constants.ORDER_STATE_ORDERED) || x.Status.Equals(Constants.ORDER_STATE_READY) ||
               x.Status.Equals(Constants.ORDER_STATE_IN_PROGRESS) || x.Status.Equals(Constants.ORDER_STATE_PARTIALLY_RECEIVED)));

            List<int> allOrderIds = new List<int>();
            if (allWarehouseOrders != null)
            {
                allOrderIds = allWarehouseOrders.Select(x => x.Id).ToList();
            }
            var allOrderItems = await _warehouseOrderItemsRepository.GetMultiple(x => allOrderIds.Contains(x.OrderId));

            var getStockData = await _commonManipulations.GetAll();
            List<PackageProductWithSupplierName> getProductWithMinStock = new List<PackageProductWithSupplierName>();

            for (int i = 0; i < getAllSupplierProducts.Count; i++)
            {
                var productSerialize = JsonConvert.SerializeObject(getAllSupplierProducts[i]);
                ProductWithWorkflowWIN productObj = JsonConvert.DeserializeObject<ProductWithWorkflowWIN>(productSerialize);
                PackageProductWithSupplierName packageProduct = new PackageProductWithSupplierName();
                var stockObjs = getStockData.Where(x => x.ProductId == getAllSupplierProducts[i].Id);
                decimal availableStockCount = stockObjs.Sum(x => x.OnStock);
                decimal onOrderQty = getOnOrderedStockValuesPerProduct(getAllSupplierProducts[i].Id, allOrderItems);
                decimal minStock = 0;
                var unitObj = productUnitMatices.FirstOrDefault(x => x.ProductId == getAllSupplierProducts[i].Id && x.IsSupplier == true);
                if (unitObj != null)
                {
                    decimal qty = unitObj.Qty ?? 0;
                    decimal minqty = unitObj.MinQty ?? 0;
                    minStock = qty * minqty;
                }
                var onCustomerOrderQty = getOnCustomerStockValuePerProduct(getAllSupplierProducts[i].Id, orderMaterials);
                decimal finalStockValue = availableStockCount;
                if (onCustomerOrderQty != 0 || onOrderQty != 0)
                {
                    availableStockCount = availableStockCount - onCustomerOrderQty;
                    finalStockValue = (finalStockValue + onOrderQty) - onCustomerOrderQty;
                }
                if (minStock != 0 && finalStockValue < minStock)
                {
                    packageProduct.OnCustomerOrder = onCustomerOrderQty;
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
                    packageProduct.OnCustomerOrder = onCustomerOrderQty;
                    packageProduct.Product.Available = availableStockCount;

                    var getSupplier = getProductSuppliers.FirstOrDefault(x => x.ProductId == getAllSupplierProducts[i].Id);
                    if (getSupplier != null)
                    {
                        packageProduct.SupplierDiscount = getSupplier.Discounted ?? 0;
                        packageProduct.SupplierArticleNumber = getSupplier.ArticleNumber;
                        var getSupplierCurrency = currencyListObj.FirstOrDefault(x => x.Id == getSupplier.CurrencyId);
                        if (getSupplierCurrency != null)
                        {
                            packageProduct.SupplierCurrency = getSupplierCurrency.Name;
                        }

                        packageProduct.SupplierId = getSupplier.SupplierId;
                        var supplierObj = allCustomers.FirstOrDefault(x => x.Id == getSupplier.SupplierId);
                        if (supplierObj != null)
                        {
                            packageProduct.SupplierName = supplierObj.Name;
                        }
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


        private decimal getOnCustomerStockValuePerProduct(int productId, IEnumerable<OrderOverview> orderMaterials)
        {
            //logic is taken from stockservices.cs
            var getCustomerOrderMaterials = orderMaterials.Where(x => x.Product_Id != null && x.Product_Id == productId && x.Invoice_Id == null);
            var qty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);

            var onCustomerOrder = qty;
            return onCustomerOrder;
        }

        private decimal getOnOrderedStockValuesPerProduct(int productId, IEnumerable<WarehouseOrderItem> warehouseOrderItems)
        {
            var currentProductItems = warehouseOrderItems.Where(x => x.ProductId == productId).ToList();
            if (currentProductItems != null && currentProductItems.Count > 0)
            {
                var onOrder = currentProductItems.Sum(x => x.Qty * (x.UnitQty ?? 0) - ((x.ReceivedQty ?? 0 * (x.UnitQty ?? 0))));
                return onOrder;
            }
            else
            {
                return 0;
            }
        }
    }
}