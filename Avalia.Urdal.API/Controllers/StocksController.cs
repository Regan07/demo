using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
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
using Avalia.Urdal.DAL.ViewModels;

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
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<ProductWarehouseLocation> _productDefaultLocationRepository;
        private readonly IStockServices _stockServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IFIFOCostCalculationServices _fifoCostCalculationServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly ILoggerManager _logger;
        private readonly IWarehouseServices _warehousServices;

        public StocksController(IDBRepository<Stock> commonManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationManipulations,
            IDBRepository<OrderOverview> orderMaterialsManipulations,
            IDBRepository<WarehouseOrder> warehouseOrdersRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<WarehouseReceivedOrder> warehouseReceiveRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<ProductWarehouseLocation> productDefaultLocationRepository,
            IStockServices stockServices,
            IOrderOverviewServices orderOverviewServices,
            IFIFOCostCalculationServices fifoCostCalculationServices,
            IDBProcedureRepository dBProcedureRepository,
            IWarehouseServices warehousServices,
            ILoggerManager logger)
        {
            _commonManipulations = commonManipulations;
            _warehouseLocationManipulations = warehouseLocationManipulations;
            _orderMaterialsManipulations = orderMaterialsManipulations;
            _warehouseOrdersRepository = warehouseOrdersRepository;
            _warehouseOrderItemsRepository = warehouseOrderItemsRepository;
            _ordersRepository = ordersRepository;
            _warehouseReceiveRepository = warehouseReceiveRepository;
            _productsRepository = productsRepository;
            _productDefaultLocationRepository = productDefaultLocationRepository;
            _stockServices = stockServices;
            _orderOverviewServices = orderOverviewServices;
            _fifoCostCalculationServices = fifoCostCalculationServices;
            _warehousServices = warehousServices;
            _dBProcedureRepository = dBProcedureRepository;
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<ActionResult<PaginationResponse<StockWrapper>>> Filter(StockListFilter paginationRequest)
        {
            return await stockFilter(paginationRequest);
        }

        [HttpPost]
        [Route("filter_stock_for_order")]
        public async Task<ActionResult<List<StockWrapper>>> FilterStockForOrder(StockListFilter paginationRequest)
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
                    var myWarehouses = await _warehousServices.GetMyWarehouses();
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
                var stockRecords = await _stockServices.GetStockIndex(paginationRequest, stocks);
                var productList = stockRecords.Where(x => productIdsList.Contains(x.ProductId)).ToList();
                return productList;
            }
            return null;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(StockListFilter paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;
            var myWarehouses = await _warehousServices.GetMyWarehouses();

            var allWarehouseLocations = new List<WarehouseLocation>();
            if (!string.IsNullOrEmpty(paginationRequest.LocationSearchTerm))
            {
                var locations = await _warehouseLocationManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Contains(paginationRequest.LocationSearchTerm.ToLower()));
                allWarehouseLocations = locations.ToList();
            }
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                paginationRequest.WarehouseIds = myWarehouses.Select(x => x.Id).ToList();

                if (paginationRequest.WarehouseIds != null && paginationRequest.WarehouseIds.Any())
                {
                    var filteredLocationIds = allWarehouseLocations.Where(x => paginationRequest.WarehouseIds.Contains(x.WarehouseId)).Select(x => x.Id);
                    paginationRequest.LocationIds = filteredLocationIds.ToList();

                    // just take only the location's warehouse not any all my warehouses when location search performed!
                    if (allWarehouseLocations != null && allWarehouseLocations.Any())
                    {
                        paginationRequest.WarehouseIds = allWarehouseLocations.Select(x => x.WarehouseId).ToList();
                    }
                }

                var parameters = constructPaginationParams(paginationRequest, myWarehouses);
                return await _dBProcedureRepository.GetPaginateStocksCount(parameters);
            }
            else return 0;
        }

        private async Task<PaginationResponse<StockWrapper>> stockFilter(StockListFilter paginationRequest)
        {
            if (paginationRequest.rowsPerPage <= 0) paginationRequest.rowsPerPage = Int32.MaxValue - 1;
            var myWarehouses = await _warehousServices.GetMyWarehouses();
            var allWarehouseLocations = new List<WarehouseLocation>();
            if (!string.IsNullOrEmpty(paginationRequest.LocationSearchTerm))
            {
                var locations = await _warehouseLocationManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.Name) && x.Name.Contains(paginationRequest.LocationSearchTerm));
                allWarehouseLocations = locations.ToList();
            }

            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                paginationRequest.WarehouseIds = myWarehouses.Select(x => x.Id).ToList();

                if (paginationRequest.WarehouseIds != null && paginationRequest.WarehouseIds.Any())
                {
                    var filteredLocationIds = allWarehouseLocations.Where(x => paginationRequest.WarehouseIds.Contains(x.WarehouseId)).Select(x => x.Id);
                    paginationRequest.LocationIds = filteredLocationIds.ToList();

                    // just take only the location's warehouse not any all my warehouses when location search performed!
                    if (allWarehouseLocations != null && allWarehouseLocations.Any())
                    {
                        paginationRequest.WarehouseIds = allWarehouseLocations.Select(x => x.WarehouseId).ToList();
                    }
                }

                var parameters = constructPaginationParams(paginationRequest, myWarehouses);
                var stocksPagination = await _dBProcedureRepository.GetStocksPagination(parameters);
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
            else
            {
                return new PaginationResponse<StockWrapper>();
            }
        }

        private DynamicParameters constructPaginationParams(StockListFilter paginationRequest, List<Warehouse> myWarehouses)
        {
            string searchTerm = string.Empty;

            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";//0 - ASC , 1 - DESC
           
            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            bool isExclusiveSearchByWarehouse = false;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }
            DynamicParameters parameters = new DynamicParameters();
            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;


            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            List<int> listOfWarehouseIds = new List<int>();
            if (paginationRequest.Warehouse > 0)
            {
                isExclusiveSearchByWarehouse = true;
                listOfWarehouseIds = new List<int>() { (int)paginationRequest.Warehouse };
            } else
            {
                listOfWarehouseIds = myWarehouses.Select(x => x.Id).ToList();
            }
            string warehouseIds = string.Empty;
            if (listOfWarehouseIds != null && listOfWarehouseIds.Count > 0)
            {
                warehouseIds = JsonConvert.SerializeObject(listOfWarehouseIds);
            }
            string locationIds = string.Empty;
            if (paginationRequest.LocationIds != null && paginationRequest.LocationIds.Count > 0)
            {
                locationIds = JsonConvert.SerializeObject(paginationRequest.LocationIds);
            }

            string productIds = string.Empty;
            if (paginationRequest.ProductId != null && paginationRequest.ProductId != 0)
            {
                List<int> productIdsList = new List<int>() { paginationRequest.ProductId ?? 0 };
                productIds = JsonConvert.SerializeObject(productIdsList);
            }

            parameters.Add("@searchterm", searchTerm);
            parameters.Add("@warehouseIds", warehouseIds);
            parameters.Add("@locationIds", locationIds);
            parameters.Add("@productIds", productIds);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            parameters.Add("@sortcolumn", paginationRequest.sortBy ?? "productnumber");

            parameters.Add("@sortOrder", sortOrder);
            parameters.Add("@exclusiveSearch", isExclusiveSearchByWarehouse);

            parameters.Add("@groupId", paginationRequest.GroupId ?? 0);
            parameters.Add("@supplierId", paginationRequest.MainSupplier ?? 0);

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
        public async Task<List<ProductUsageResponse>> GetProductUsageReport(ProductUsageReportRequestModel reportRequestModel)
        {
            return await _stockServices.GetProductUsageData(reportRequestModel);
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
        public async Task<string> GenerateMonthUsageReport(ProductUsageReportRequestModel reportRequestModel)
        {
            var filePath = await _stockServices.ExportMonthUsageData(reportRequestModel);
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
            var getAllLocations = await _warehouseLocationManipulations.GetAll();
            if (stockObj != null)
            {
                foreach (var stock in stockObj)
                {
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = stock.LocationId;
                    var getLocation = getAllLocations.FirstOrDefault(x => x.Id == stock.LocationId);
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
            int product_id, int warehouse_id, int order_id, int orderoverview_id, string search_term = "", bool forpwa = false, int existing_location_id = 0)
        {
            return await _stockServices.GetLocationByOverview(product_id, warehouse_id, order_id, orderoverview_id, search_term, forpwa, existing_location_id);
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

            List<int> productIds = new List<int>();
            if (product_id > 0)
            {
                productIds.Add(product_id);
            }
            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(productIds);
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
        [Route("get_product_by_warehouse_for_ccsheet_with_stock")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouseForCCSheetWithStock(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<CCSheet> ccSheetRepository,
            int product_id, int warehouse_id, int ccsheet_id)
        {
            var ccSheetObj = await ccSheetRepository.GetById(ccsheet_id);
            if (ccSheetObj == null)
            {
                throw new Exception("Respective CCSheet is not found!");
            }

            List<int> productIds = new List<int>();
            if (product_id > 0)
            {
                productIds.Add(product_id);
            }
            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(productIds);

            var productObj = new Product();
            if (product_id > 0)
            {
                productObj = await _productsRepository.GetSingle(x => x.Id == product_id);
            }

            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var allStocks = _warehouseReceiveRepository.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id).Result.OrderBy(x => x.ReceivedOn);
            if (allStocks != null)
            {
                foreach (var item in allStocks)
                {
                    item.BatchNumber = string.IsNullOrEmpty(item.BatchNumber) ? null : item.BatchNumber;
                }
            }
            var getAllLocationsEnumList = await _warehouseLocationManipulations.GetAll();
            var getAllLocations = getAllLocationsEnumList.OrderBy(x => x.Name).ToList();

            var groupedList = allStocks.GroupBy(x => new { x.LocationId, x.BatchNumber });
            foreach (var item in groupedList)
            {
                decimal costValue = 0;
                decimal productStock = 0;

                var listOfStocks = item.ToList();

                var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.WarehouseId == warehouse_id && x.Product_Id == product_id && x.LocationId == item.Key.LocationId);
                var reservedQty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);
                var stockAndCost = new FIFOStockValue();
                if (ccSheetObj.IncludeReservedProducts != null && (bool)ccSheetObj.IncludeReservedProducts)
                {
                    // This is to remove the reserved stock from the calculation logic!
                    stockAndCost = _fifoCostCalculationServices.CalculateWeightedAvgCost(listOfStocks, true, getCustomerOrderMaterials.ToList());
                }
                else
                {
                    stockAndCost = _fifoCostCalculationServices.CalculateWeightedAvgCost(listOfStocks, false, null);
                }

                productStock = stockAndCost.StockQty ?? 0;
                costValue = stockAndCost.CostPrice ?? 0;

                ProductInStockModel productInStock = new ProductInStockModel();
                productInStock.Id = product_id;
                productInStock.Warehouse_Id = warehouse_id;
                productInStock.LocationId = item.Key.LocationId;
                var getLocation = getAllLocations.Find(x => x.Id == item.Key.LocationId);
                if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                else productInStock.Location_Name = "";

                if (ccSheetObj.IncludeReservedProducts != true)
                {
                    productInStock.Available = productStock - reservedQty;
                }

                productInStock.On_Stock = productStock;

                decimal onStockVal = productInStock.On_Stock ?? 0;

                productInStock.CostPrice = Math.Round(costValue, 2, MidpointRounding.AwayFromZero);

                if (productInStock.CostPrice <= 0)
                {
                    productInStock.CostPrice = productObj.CostPrice;
                }
                productInStockModel.Add(productInStock);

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
            List<int> productIds = new List<int>();
            if (product_id > 0)
            {
                productIds.Add(product_id);
            }
            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(productIds);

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
        [Route("get_product_by_warehouse_and_location_ccsheet_with_stock")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetByWarehouseForCCSheetWithStock(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<CCSheet> ccSheetRepository,
            int product_id, int warehouse_id, int locationid, int ccsheet_id)
        {
            List<int> productIds = new List<int>();
            if (product_id > 0)
            {
                productIds.Add(product_id);
            }
            var getAllOrderMaterials = await dBProcedureRepository.GetOrderOverviewForStockListPage(productIds);

            var ccSheetObj = await ccSheetRepository.GetById(ccsheet_id);
            if (ccSheetObj == null)
            {
                throw new Exception("Respective CCSheet is not found!");
            }

            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var allStocks = await _warehouseReceiveRepository.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id && x.LocationId == locationid);
            if (allStocks != null)
            {
                foreach (var item in allStocks)
                {
                    item.BatchNumber = string.IsNullOrEmpty(item.BatchNumber) ? null : item.BatchNumber;
                }
            }
            var getAllLocations = _warehouseLocationManipulations.GetAll().Result.OrderBy(x => x.Name).ToList();
            var groupedList = allStocks.GroupBy(x => new { x.LocationId, x.BatchNumber });
            var productObj = await _productsRepository.GetSingle(x => x.Id == product_id);

            if (groupedList.Any())
            {
                foreach (var item in groupedList)
                {
                    decimal costValue = 0;
                    decimal productStock = 0;

                    var listOfStocks = item.ToList();

                    var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.LocationId == locationid && x.Product_Id == product_id);
                    var reservedQty = getCustomerOrderMaterials.Sum(x => x.Qty ?? 0);

                    var stockAndCost = new FIFOStockValue();
                    if (ccSheetObj.IncludeReservedProducts != null && (bool)ccSheetObj.IncludeReservedProducts)
                    {
                        // This is to remove the reserved stock from the calculation logic!
                        stockAndCost = _fifoCostCalculationServices.CalculateWeightedAvgCost(listOfStocks, true, getCustomerOrderMaterials.ToList());
                    }
                    else
                    {
                        stockAndCost = _fifoCostCalculationServices.CalculateWeightedAvgCost(listOfStocks, false, null);
                    }

                    productStock = stockAndCost.StockQty ?? 0;
                    costValue = stockAndCost.CostPrice ?? 0;

                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = item.Key.LocationId;
                    var getLocation = getAllLocations.Find(x => x.Id == item.Key.LocationId);
                    if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                    else productInStock.Location_Name = "";
                    productInStock.BatchNumber = item.Key.BatchNumber;

                    if (ccSheetObj.IncludeReservedProducts != true)
                    {
                        productInStock.Available = productStock - reservedQty;
                    }
                    productInStock.On_Stock = productStock;
                    productInStock.CostPrice = Math.Round(costValue, 2, MidpointRounding.AwayFromZero);
                    if (productInStock.CostPrice <= 0)
                    {
                        productInStock.CostPrice = productObj.CostPrice ?? 0;
                    }
                    productInStockModel.Add(productInStock);
                }
            }
            else
            {
                ProductInStockModel productInStock = new ProductInStockModel();
                productInStock.Id = product_id;
                productInStock.Warehouse_Id = warehouse_id;
                productInStock.LocationId = locationid;
                var getLocation = getAllLocations.Find(x => x.Id == locationid);
                if (getLocation != null) productInStock.Location_Name = getLocation.Name;
                else productInStock.Location_Name = "";
                productInStock.BatchNumber = "";
                productInStock.On_Stock = 0;
                productInStock.CostPrice = productObj.CostPrice ?? 0;

                productInStockModel.Add(productInStock);
            }
            return productInStockModel;
        }

        [HttpGet]
        [Route("get_product_default_warehouse_location")]
        public async Task<ActionResult<ProductWarehouseLocation>> GetProductDefaultWarehouseLocation(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepo,
            [FromServices] IDBRepository<Warehouse> warehouseRepo,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepo,
            int product_id)
        {
            var productDefaultLocations = await productWarehouseLocationRepo.GetMultiple(x => x.ProductId == product_id);

            var allWarehouses = await warehouseRepo.GetAll();
            var allWarehouseLocations = await warehouseLocationRepo.GetAll();

            return await orderOverviewServices.GetProductDefaultWarehouseAndLocation(productDefaultLocations, allWarehouses, allWarehouseLocations, product_id);
        }


        [HttpGet]
        [Route("get_product_stock_count")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetProductStock(int product_id, int? warehouse_id, int? location_id, int order_id, int orderoverview_id)
        {
            return await _stockServices.GetProductStock(product_id, warehouse_id, location_id, order_id, orderoverview_id);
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
        [Route("get_warehouse_locations_with_stock_and_default_location_pwa")]
        public async Task<ActionResult<List<ProductInStockModel>>> GetWarehouseWithLocations(int product_id, int warehouse_id)
        {
            List<ProductInStockModel> productInStockModel = new List<ProductInStockModel>();
            var stockObj = await _commonManipulations.GetMultiple(x => x.WarehouseId == warehouse_id && x.ProductId == product_id);

            var stockableLocationIds = stockObj.Select(x => x.LocationId).ToList();

            var allLocationsEnumList = await _warehouseLocationManipulations.GetMultiple(x => stockableLocationIds.Contains(x.Id));

            if (stockObj != null)
            {
                foreach (var location in allLocationsEnumList)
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

            // If no stock is found, then get default location and show!
            if (productInStockModel.Count == 0)
            {
                var defaultLocationForProduct = await _productDefaultLocationRepository.GetSingle(x => x.ProductId == product_id && x.WarehouseId == warehouse_id);
                if (defaultLocationForProduct != null)
                {
                    var locationObj = await _warehouseLocationManipulations.GetSingle(x => x.Id == defaultLocationForProduct.LocationId);
                    ProductInStockModel productInStock = new ProductInStockModel();
                    productInStock.Id = product_id;
                    productInStock.Warehouse_Id = warehouse_id;
                    productInStock.LocationId = defaultLocationForProduct.LocationId;
                    if (locationObj != null)
                    {
                        productInStock.Location_Name = locationObj.Name;
                    }
                    productInStock.On_Stock = 0;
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
        public async Task<ActionResult<string>> GenerateXslxReport([FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IWarehouseServices warehousServices,
            StockListFilter filter)
        {
            GenerateStockReport generateStockReport = new GenerateStockReport();
            var stockRecords = new List<StockWrapper>();
            var myWarehouses = await warehousServices.GetMyWarehouses();

            var allWarehouseLocations = new List<WarehouseLocation>();
            bool isExclusiveSearchByWarehouse = false;
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                List<int> listOfWarehouseIds = new List<int>();
                List<int> listOfLocationIds = new List<int>();
                if (filter.Warehouse > 0)
                {
                    isExclusiveSearchByWarehouse = true;
                    listOfWarehouseIds = new List<int>() { (int)filter.Warehouse };
                }
                else
                {
                    listOfWarehouseIds = myWarehouses.Select(x => x.Id).ToList();
                }

                if (listOfWarehouseIds != null && listOfWarehouseIds.Any())
                {
                    if (!string.IsNullOrEmpty(filter.LocationSearchTerm))
                    {
                        var locations = await _warehouseLocationManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.Name) && x.Name.Contains(filter.LocationSearchTerm));
                        allWarehouseLocations = locations.ToList();
                    }

                    var filteredLocationIds = allWarehouseLocations.Where(x => listOfWarehouseIds.Contains(x.WarehouseId)).Select(x => x.Id);
                    listOfLocationIds = filteredLocationIds.ToList();

                    // just take only the location's warehouse not any all my warehouses when location search performed!
                    if (allWarehouseLocations != null && allWarehouseLocations.Any())
                    {
                        listOfWarehouseIds = allWarehouseLocations.Select(x => x.WarehouseId).ToList();
                    }
                }

                filter.WarehouseIds = listOfWarehouseIds;
                filter.LocationIds = listOfLocationIds;
                string warehouseIds = string.Empty;
                string locationIds = string.Empty;
                if (listOfWarehouseIds != null && listOfWarehouseIds.Count > 0)
                {
                    warehouseIds = JsonConvert.SerializeObject(listOfWarehouseIds);
                }
                if (listOfLocationIds != null && listOfLocationIds.Count > 0)
                {
                    locationIds = JsonConvert.SerializeObject(listOfLocationIds);
                }

                string productIds = string.Empty;
                if (filter.ProductId != null && filter.ProductId != 0)
                {
                    List<int> productIdsList = new List<int>() { filter.ProductId ?? 0 };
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
                parameters.Add("@exclusiveSearch", isExclusiveSearchByWarehouse);
                parameters.Add("@groupId", 0);
                parameters.Add("@supplierId", 0);

                var stocksResponse = await dBProcedureRepository.GetStocksPagination(parameters);
                var stocks = stocksResponse.ToList();
                stockRecords = await _stockServices.GetStockIndex(filter, stocks);
            }
            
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
        public async Task<ActionResult<List<PackageProduct>>> GetAvailableProducts(int supplierId, int isMainSupplier, int warehouseId,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<Warehouse> warehouseRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IDBRepository<UnitMatrix> unitmatricesRepository,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepository,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<OrderOverview> orderMaterialsRepository,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepository,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            [FromServices] IMapper mapper)
        {

            var warehouseObj = await warehouseRepository.GetSingle(x => x.Id == warehouseId);

            if (warehouseObj == null)
            {
                throw new Exception("Warehouse not found...");
            }

            var productDefaultWarehouses = await productWarehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouseObj.Id);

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

            List<DTO_OrderOverviewSimplifiedModelForLowStock> orderMaterials = new List<DTO_OrderOverviewSimplifiedModelForLowStock>();
            if (allProductIds.Count > 0)
            {
                var orderMaterialsEnumList = await _dBProcedureRepository.GetMaterialsForLowStockProposal();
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

            var allOrderItems = await _dBProcedureRepository.GetWarehouseOrderItems();

            var getStockData = await _commonManipulations.GetAll();

            var productUnits = await productUnitsRepository.GetAll();
            var unitMatrixes = await unitMatrixRepository.GetMultiple(x => x.ProductId != null && x.ProductId != 0 && allProductIds.Contains((int)x.ProductId));

            List<PackageProduct> getProductWithMinStock = new List<PackageProduct>();
            for (int i = 0; i < getAllSupplierProducts.Count; i++)
            {
                var productId = getAllSupplierProducts[i].Id;

                var productSerialize = JsonConvert.SerializeObject(getAllSupplierProducts[i]);
                ProductWithWorkflowWIN productObj = JsonConvert.DeserializeObject<ProductWithWorkflowWIN>(productSerialize);
                PackageProduct packageProduct = new PackageProduct();
                var stockObjs = getStockData.Where(x => x.ProductId == productId);
                decimal availableStockCount = stockObjs.Sum(x => x.OnStock);
                decimal onOrderQty = getOnOrderedStockValuesPerProduct(productId, allOrderItems);
                decimal minStock = 0;

                var productUnitMatrixes = unitMatrixes.Where(x => x.ProductId == productObj.Id);
                var productDefaultWarehouse = productDefaultWarehouses.FirstOrDefault(x => x.ProductId == productId);
                UnitMatrix unitObj = null;

                if (productDefaultWarehouse != null)
                {
                    unitObj = productUnitMatrixes.FirstOrDefault(x => x.ProductId == productId && x.UnitId == productDefaultWarehouse.UnitId && x.IsSupplier == true);
                }

                if (unitObj == null)
                {
                    unitObj = productUnitMatices.FirstOrDefault(x => x.ProductId == productId && x.IsSupplier == true);
                }

                if (unitObj != null)
                {

                    decimal qty = unitObj.Qty ?? 0;
                    
                    // decimal minqty = unitObj.MinQty ?? 0;
                    // minStock = (qty * minqty);

                    // productObj.MinQty = unitObj.MinQty;
                    // productObj.OrderQty = unitObj.OrderQty;

                    var defaultWarehouseLocation = productDefaultWarehouses.FirstOrDefault(x => x.ProductId == productId && unitObj.UnitId == x.UnitId);
                    if (defaultWarehouseLocation != null)
                    {
                       productObj.OrderQty = defaultWarehouseLocation.OrderQty;
                       productObj.MinQty = defaultWarehouseLocation.MinQty;

                       decimal minqty = defaultWarehouseLocation.MinQty ?? 0;
                       minStock = qty * minqty;
                    }

                    productObj.UnitId = unitObj.UnitId;
                    productObj.UnitQty = unitObj.Qty;
                    productObj.UnitMatrixId = unitObj.Id;
                }
                var onCustomerOrderQty = getOnCustomerStockValuePerProduct(productId, orderMaterials.Where(x => x.Product_Id == getAllSupplierProducts[i].Id));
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

                    packageProduct.UnitMatrices = new List<UnitMatrixViewModel>();

                    if (productUnitMatrixes != null && productUnitMatrixes.Any())
                    {
                        foreach (var item in productUnitMatrixes)
                        {
                            var matrixViewModel = mapper.Map<UnitMatrixViewModel>(item);
                            var productUnitObj = productUnits.FirstOrDefault(x => x.Id == matrixViewModel.UnitId);
                            if (productUnitObj != null)
                            {
                                matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                            }
                            packageProduct.UnitMatrices.Add(matrixViewModel);
                        }
                    }

                    packageProduct.Product = productObj;
                    packageProduct.Product.Available = availableStockCount;
                    var getSupplier = getProductSuppliers.FirstOrDefault(x => x.ProductId == productId && x.SupplierId == supplierId);
                    if (getSupplier != null)
                    {
                        packageProduct.SupplierDiscount = getSupplier.Discounted ?? 0;
                        packageProduct.CostPriceNok = getSupplier.RealCostNOK ?? 0;
                        packageProduct.SupplierArticleNumber = getSupplier.ArticleNumber;
                        var getSupplierCurrency = currencyListObj.FirstOrDefault(x => x.Id == getSupplier.CurrencyId);
                        if (getSupplierCurrency != null)
                        {
                            packageProduct.SupplierCurrency = getSupplierCurrency.Name;
                        }
                        packageProduct.SupplierCurrencyId = getSupplier.CurrencyId;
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
            [FromServices] IDBRepository<Warehouse> warehouseRepository,
            [FromServices] IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepository,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkflowRepository,
            [FromServices] IDBRepository<UnitMatrix> unitmatricesRepository,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            [FromServices] IMapper mapper,
            [FromBody] List<int> supplierIds, int warehouseId)
        {
            var warehouseObj = await warehouseRepository.GetSingle(x => x.Id == warehouseId);

            if (warehouseObj == null)
            {
                throw new Exception("Warehouse not found...");
            }

            _logger.LogInfo("Low stock proposal started: " + DateTime.Now);

            var productDefaultWarehouses = await productWarehouseLocationRepository.GetMultiple(x => x.WarehouseId == warehouseObj.Id);

            var productIdsFromDefaultWarehoseLocations = productDefaultWarehouses.Select(x => x.ProductId).ToList();

            _logger.LogInfo("finished productDefaultWarehouses: " + DateTime.Now);

            var getProductSuppliers = await _dBProcedureRepository.GetAllMainProductSuppliers();
            var getAllProductSuppliers = CommonHelper.Clone(getProductSuppliers);
            if (supplierIds != null && supplierIds.Any())
            {
                getProductSuppliers = getProductSuppliers.Where(x => supplierIds.Contains(x.SupplierId)).ToList();
            }

            _logger.LogInfo("finished getProductSuppliers: " + DateTime.Now);

            var allProducts = await productsRepository.GetMultiple(x => x.StockItem == true && productIdsFromDefaultWarehoseLocations.Contains(x.Id));

            _logger.LogInfo("finished allProducts: " + DateTime.Now);

            var allWorkflows = await productWorkflowRepository.GetAll();

            _logger.LogInfo("finished allWorkflows: " + DateTime.Now);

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

                _logger.LogInfo("finished orderMaterialsList: " + DateTime.Now);
            }
            IEnumerable<UnitMatrix> productUnitMatices = new List<UnitMatrix>();
            if (allProductIds.Any() || productsWithNoSupplier.Any())
            {
                var productUnitMaticesList = await unitmatricesRepository.GetAll();
                productUnitMatices = productUnitMaticesList.Where(x => (allProductIds.Contains((int)x.ProductId) || productsWithNoSupplier.Contains((int)x.ProductId)));

                _logger.LogInfo("finished productUnitMaticesList: " + DateTime.Now);
            }

            var getAllSupplierProducts = new List<Product>();
            if ((allProductIds != null && allProductIds.Any()) || (productsWithNoSupplier != null && productsWithNoSupplier.Any()))
            {
                getAllSupplierProducts = allProducts.Where(x => (x.StockItem != null && (bool)x.StockItem)
                    && (allProductIds.Contains(x.Id) || productsWithNoSupplier.Contains(x.Id)) && ((x.IsPackage) || !x.IsPackage)).ToList();
            }

            _logger.LogInfo("finished getAllSupplierProducts: " + DateTime.Now);

            var allOrderItems = await _dBProcedureRepository.GetWarehouseOrderItems();

            _logger.LogInfo("finished allOrderItems: " + DateTime.Now);

            var productUnits = await productUnitsRepository.GetAll();

            _logger.LogInfo("finished productUnits: " + DateTime.Now);

            var getStockData = await _commonManipulations.GetMultiple(x => (allProductIds.Contains(x.ProductId) || productsWithNoSupplier.Contains(x.ProductId)));

            _logger.LogInfo("finished getStockData: " + DateTime.Now);

            var onOrderQuantities = allOrderItems.GroupBy(x => x.ProductId).ToDictionary(g => g.Key, g => g.Sum(x => x.Qty * (x.UnitQty ?? 0) - ((x.ReceivedQty ?? 0 * (x.UnitQty ?? 0)))));

            _logger.LogInfo("finished onOrderQuantities: " + DateTime.Now);

            List<PackageProductWithSupplierName> getProductWithMinStock = new List<PackageProductWithSupplierName>();

            _logger.LogInfo("prepare groupby: " + DateTime.Now);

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

            _logger.LogInfo("before all loop: " + DateTime.Now);

            // Process each product
            foreach (var product in getAllSupplierProducts)
            {
                decimal availableStockCount = 0;
                decimal onOrderQty = 0;
                decimal minStock = 0;

                // Get stock data
                if (stockDataLookup.TryGetValue(product.Id, out var stockObjs))
                {
                    availableStockCount = stockObjs.Sum(x => x.OnStock);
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
                        var matrixViewModel = mapper.Map<UnitMatrixViewModel>(item);
                        if (productUnitsLookup.TryGetValue(matrixViewModel.UnitId ?? 0, out var productUnitObj))
                        {
                            matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                        }
                        packageProduct.UnitMatrices.Add(matrixViewModel);
                    }
                }

                // Process supplier unit
                var unitObj = packageProduct.UnitMatrices.FirstOrDefault(x => x.IsSupplier == true);
                if (unitObj != null)
                {
                    decimal qty = unitObj.Qty ?? 0;
                    decimal minqty = unitObj.MinQty ?? 0;
                    minStock = qty * minqty;
                }

                // Get customer order quantity
                decimal onCustomerOrderQty = 0;
                if (orderMaterialsLookup.TryGetValue(product.Id, out var productOrders))
                {
                    onCustomerOrderQty = getOnCustomerStockValuePerProduct(product.Id, productOrders);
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

                    var productObj = mapper.Map<ProductWithWorkflowWIN>(product);
                    productObj.MinQty = unitObj?.MinQty;
                    productObj.OrderQty = unitObj?.OrderQty;
                    productObj.UnitId = unitObj?.UnitId;
                    productObj.UnitQty = unitObj?.Qty;
                    productObj.UnitMatrixId = unitObj?.Id;
                    productObj.ProductWorkflow_Is_Generate_Win = workflow == true;

                    packageProduct.Product = productObj;
                    packageProduct.OnOrderQty = onOrderQty;
                    packageProduct.OnCustomerOrder = onCustomerOrderQty;
                    packageProduct.Product.Available = availableStockCount;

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
                    }
                    else
                    {
                        packageProduct.SupplierName = "No supplier";
                    }

                    getProductWithMinStock.Add(packageProduct);
                }
            }
            getProductWithMinStock = getProductWithMinStock.OrderBy(x => x.SupplierName).ToList();

            _logger.LogInfo("after all loop: " + DateTime.Now);
            return getProductWithMinStock;
        }

        [HttpPost]
        [Route("get_products_for_back_order")]
        public async Task<List<PackageProductWithSupplierName>> GetProductsForBackOrder([FromBody] List<int> supplierIds)
        {
            return await _stockServices.GetProductsForBackOrder(supplierIds);
        }

        [HttpPost]
        [Route("get_cost_for_product_by_fifo")]
        public async Task<ActionResult<decimal>> CalculateCostPriceForFIFO(CalculateFIFOPriceModel priceModel)
        {
            return await _orderOverviewServices.CalculateFIFOPriceForProduct(priceModel);
        }

        private decimal getOnCustomerStockValuePerProduct(int productId, IEnumerable<DTO_OrderOverviewSimplifiedModelForLowStock> orderMaterials)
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

        private decimal getOnOrderedStockValuesPerProduct(int productId, List<DTO_WarehouseOrderItemSimplifiedModel> warehouseOrderItems)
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