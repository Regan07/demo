using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NuGet.Versioning;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderItemsController : ControllerBase
    {
        private readonly IDBRepository<WarehouseOrderItem> _commonManipulations;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrderManipulations;
        private readonly IDBRepository<WarehouseOrder> _orderManipulations;
        private readonly IDBRepository<WarehouseAdjustOrder> _adjustOrderManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationManipulations;
        private readonly IStockServices _stockServices;
        private readonly IAuthServices _authService;

        public WarehouseOrderItemsController(IDBRepository<WarehouseOrderItem> commonManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrderManipulations,
            IDBRepository<WarehouseOrder> orderManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<WarehouseAdjustOrder> adjustOrderManipulations,
            IDBRepository<Warehouse> warehouseManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationManipulations,
            IStockServices stockServices,
            IAuthServices authService
            )
        {
            _commonManipulations = commonManipulations;
            _receivedOrderManipulations = receivedOrderManipulations;
            _orderManipulations = orderManipulations;
            _stockManipulations = stockManipulations;
            _adjustOrderManipulations = adjustOrderManipulations;
            _warehouseManipulations = warehouseManipulations;
            _warehouseLocationManipulations = warehouseLocationManipulations;
            _stockServices = stockServices;
            _authService = authService;
        }

        [HttpGet]
        public async Task<IEnumerable<WarehouseOrderItem>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_order/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItemsModelForWeb>>> GetByOrder(
            [FromServices] IWarehouseServices warehouseServices,
            int id)//Order Id
        {
            return await warehouseServices.GetWarehouseOrderItemsByOrderId(id);
        }

        [HttpGet]
        [Route("get_stock_by_warehouse/{productId}/{warehouseId}")]
        public async Task<ActionResult<decimal>> GetStockByWarehouse(
            [FromServices] IWarehouseServices warehouseServices,
            int productId, int warehouseId)//Order Id
        {
            return await warehouseServices.GetStockByWarehouseAndProduct(productId, warehouseId);
        }

        [HttpGet]
        [Route("get_by_order_for_report/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItemViewModel>>> GetByOrderForReport(
            [FromServices] IWarehouseServices warehouseServices,
            int id)//Order Id
        {
            return await warehouseServices.GetWarehouseOrderItemsForReportByOrderId(id);
        }

        [HttpGet]
        [Route("get_by_order_pwa/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItem>>> GetByOrder(
            [FromServices] IDBRepository<Product> productsRepo,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepo,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkFlowRepo,
            [FromServices] IDBRepository<SystemConfiguration> systemConfirRepo,
            [FromServices] IDBRepository<ProductWarehouseLocation> defaultLocationRepo,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepo,
            int id)//Order Id
        {
            List<WarehouseOrderItem> orderItemsModels = new List<WarehouseOrderItem>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            var orderObj = await _orderManipulations.GetById(id);
            var units = await productUnitsRepo.GetAll();
            var allWorkflows = await productWorkFlowRepo.GetAll();
            var systemConfig = await systemConfirRepo.GetSingle(x => x.Id != 0);
            var defaultLocations = await defaultLocationRepo.GetMultiple(x => x.WarehouseId == orderObj.WarehouseId);
            var allLocations = await warehouseLocationRepo.GetMultiple(x => x.WarehouseId == orderObj.WarehouseId);

            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Count() > 0)
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var pickedItems = await _adjustOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var allStocks = await _stockManipulations.GetAll();
            var allProducts = await productsRepo.GetAllWithProjection<DTO_ProductSimplifiedModeForOrderPWA>();
            foreach (var item in orderItems)
            {
                WarehouseOrderItemsModelForPwa orderItemsModel = new WarehouseOrderItemsModelForPwa();
                orderItemsModel.Comments = item.Comments;
                orderItemsModel.Id = item.Id;
                orderItemsModel.OrderId = item.OrderId;
                orderItemsModel.ProductId = item.ProductId;
                orderItemsModel.MinQty = item.MinQty;
                orderItemsModel.UnitQty = item.UnitQty;
                orderItemsModel.UnitId = item.UnitId;
                orderItemsModel.Qty = item.Qty;
                orderItemsModel.ReceivedOrders = receivedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                orderItemsModel.PickedOrders = pickedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.AdjustedOn).ToList();
                orderItemsModel.ReceivedQty = item.ReceivedQty;
                orderItemsModel.ProductNumber = item.ProductNumber;
                orderItemsModel.ProductText = item.ProductText;
                orderItemsModel.CostPriceNOK = item.CostPriceNOK;
                orderItemsModel.CostPrice = item.CostPrice;
                orderItemsModel.Discount = item.Discount;
                orderItemsModel.Discounted = item.Discounted;
                orderItemsModel.DiscountedNOK = item.DiscountedNOK;
                var adjustOrder = await _adjustOrderManipulations.GetSingle(x => x.OrderItemId == item.Id);
                if (adjustOrder != null)
                {
                    orderItemsModel.AdjustOrder = await _adjustOrderManipulations.GetSingle(x => x.OrderItemId == item.Id);
                }
                else
                {
                    orderItemsModel.AdjustOrder = new WarehouseAdjustOrder();
                }

                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (product != null)
                {
                    orderItemsModel.ProductNumber = product.Number;
                    orderItemsModel.ProductName = product.Name;
                    orderItemsModel.Available = product.Available;
                    orderItemsModel.MinStock = product.MinStock;
                    orderItemsModel.SalesPrice = product.SalesPrice;
                    var unitValue = units.Where(x => x.Id == item.UnitId).FirstOrDefault();
                    if (unitValue != null)
                    {
                        orderItemsModel.UnitName = unitValue.Name;
                    }
                    else
                    {
                        orderItemsModel.UnitName = "";
                    }

                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == product.Workflow_Id);
                    if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                    {
                        orderItemsModel.IsBatch = product.BatchRequired || (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN));
                    }
                    else
                    {
                        orderItemsModel.IsBatch = product.BatchRequired;
                    }
                    var productDefaultLocation = defaultLocations.FirstOrDefault(x => x.ProductId == product.Id);
                    if (productDefaultLocation != null)
                    {
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == productDefaultLocation.LocationId);
                        if (locationObj != null)
                        {
                            orderItemsModel.DefaultLocationName = locationObj.Name;
                        }
                    }
                    orderItemsModel.Barcode = product.Barcode;
                }

                var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (productObj != null)
                {
                    orderItemsModel.OnStock = productObj.OnStock;
                }
                else
                {
                    orderItemsModel.OnStock = null;
                }
                orderItemsModel.ReceivedOn = item.ReceivedOn;

                orderItemsModels.Add(orderItemsModel);
            }
            return orderItemsModels;
        }

        [HttpGet]
        [Route("get_received_items_by_order/{id}")]
        public async Task<ActionResult<List<WarehouseReceivedOrder>>> GetReceivedItemsByOrder(int id)//Order Id
        {
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            List<int> orderItemIds = new List<int>();
            if (orderItems != null && orderItems.Count() > 0)
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var result = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            return result.OrderBy(x => x.ReceivedOn).ToList();
        }

        [HttpGet]
        [Route("is_batchnumber_exists")]
        public async Task<ActionResult<bool>> CheckIfBatchNumberExists(string batchNumber, int productId, int locationId)//Order Id
        {
            var allReceivedOrder = await _receivedOrderManipulations.GetMultiple(x => x.ProductId == productId);
            var totalBatchNumbers = allReceivedOrder.Where(x => x.LocationId == locationId && x.BatchNumber == batchNumber && (x.ReceivedQty + x.AdjustedQty) > 0).ToList();
            if (totalBatchNumbers != null && totalBatchNumbers.Count > 0) return true;
            return false;
        }

        [HttpGet]
        [Route("get_batchnumbers_by_location")]
        public async Task<ActionResult<List<ReceivedOrderWrapper>>> GetBatchNumbersByLocation(
            // [FromServices]IDBRepository<OrderMaterial> _orderMaterialsRepository,
            int product_id, int location_id, int order_id, int orderoverview_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
            // var allOrderMaterials = _orderMaterialsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id && x.LocationId == location_id);
            // Get only available batches
            var getBatchNumbers = await _receivedOrderManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && ((x.ReceivedQty + x.AdjustedQty) > 0) && x.ProductId == product_id && x.LocationId == location_id);
            getBatchNumbers = getBatchNumbers.OrderBy(x => x.ReceivedOn);

            if (order_id != 0 && orderoverview_id != 0)
            {
                var warehouseOrderItems = await _commonManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => x.SaleOrderId != null && x.SaleOrderId == order_id && x.SaleOrderlineId != null && x.SaleOrderlineId == orderoverview_id);
                if(warehouseOrderItems != null && warehouseOrderItems.Count() > 0)
                {
                    var orderItemIds = warehouseOrderItems.Select(x => x.Id);
                    getBatchNumbers = getBatchNumbers.Where(x => orderItemIds.Contains(x.OrderItemId));
                }
                else
                {
                    //return only those items which are not reserved
                    var reservedwarehouseOrderItems = await _commonManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => x.ProductId == product_id && x.SaleOrderId != null && x.SaleOrderlineId != null);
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
                foreach(var batchObj in groupedByBatchNumber)
                {
                    var availableQty = batchObj.ReceivedQty + batchObj.AdjustedQty;
                    totalQty += availableQty ?? 0;
                    if (batchObj.DiscountedNOK != null)
                    {
                        totalUnitCost += (decimal)(availableQty * batchObj.DiscountedNOK);
                    }
                }
                model.UnitCost = totalUnitCost != 0 ? Math.Round(totalUnitCost / totalQty, 2, MidpointRounding.AwayFromZero) : 0;

                //var orderMaterials = allOrderMaterials.Where(x => x.BatchNumber == model.BatchNumber && !x.IsApproved);
                //if(orderMaterials != null)
                //{
                //    var customerOrderQties = orderMaterials.Sum(x => x.Qty ?? 0);
                //    var onStock = (float)model.OnStock;
                //    model.OnStock =  onStock - (float)customerOrderQties;
                //}
                if (model.OnStock != null && model.OnStock > 0)
                {
                    listOfBatches.Add(model);
                }
            }
            return listOfBatches;
            //foreach (var batch in getBatchNumbers)
            //{

            //    var getOnStock = batch.ReceivedQty + batch.AdjustedQty;
            //    //if (getOnStock > 0)
            //    //{
            //        var getExsIndex = listOfBatches.FindIndex(x => x.BatchNumber == batch.BatchNumber);
            //        if (getExsIndex != -1)
            //        {
            //            var getExsStock = listOfBatches[getExsIndex].OnStock + getOnStock;
            //            listOfBatches[getExsIndex].OnStock = getExsStock;
            //        }
            //        else
            //        {
            //            if (!string.IsNullOrEmpty(batch.BatchNumber))
            //            {
            //                listOfBatches.Add(new ReceivedOrderWrapper { BatchNumber = batch.BatchNumber, OnStock = getOnStock });
            //            }
            //        }
            //   // }
            //}
            //return listOfBatches;
        }



        [HttpGet]
        [Route("get_batchnumbers_by_product")]
        public async Task<ActionResult<List<ReceivedOrderWrapper>>> GetBatchNumbersByProduct(
            [FromServices] IDBRepository<OrderOverview> _orderMaterialsRepository,
            int product_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
            //var allOrderMaterials = await _orderMaterialsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.Product_Id == product_id);
            var getBatchNumbers = await _receivedOrderManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id);

            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
            {
                ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                model.BatchNumber = groupedByBatchNumber.Key;
                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                model.OnStock = receivedQties + adjustedQties;

                //var orderMaterials = allOrderMaterials.Where(x => x.BatchNumber == model.BatchNumber);
                //if (orderMaterials != null)
                //{
                //    var customerOrderQties = orderMaterials.Sum(x => x.Qty ?? 0);
                //    var onStock = (float)model.OnStock;
                //    model.OnStock = onStock - (float)customerOrderQties;
                //}
                if (model.OnStock != null && model.OnStock > 0)
                {
                    listOfBatches.Add(model);
                }
            }
            return listOfBatches;
        }

        [HttpPost]
        [Route("batch_exists")]
        public async Task<ActionResult<List<BatchExistsWrapper>>> BatchExistsWarehouseAndLocation(BatchExistsWrapper batchExists)
        {
            List<BatchExistsWrapper> listOfBatches = new List<BatchExistsWrapper>();
            var getBatchNumbers = await _receivedOrderManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.BatchNumber == batchExists.BatchNumber && x.ProductId == batchExists.ProductId);

            var warehouseIds = getBatchNumbers.Select(x => x.WarehouseId).ToList();
            var locationIds = getBatchNumbers.Select(x => x.LocationId).ToList();

            var warehouses = await _warehouseManipulations.GetMultiple(x => warehouseIds.Contains(x.Id));
            var locations = await _warehouseLocationManipulations.GetMultiple(x => locationIds.Contains(x.Id));

            if (batchExists.OrderId != 0)
            {
                //return only those items which are not reserved
                var reservedwarehouseOrderItems = await _commonManipulations.GetMultipleWithProjection<DTO_WarehouseOrderItemSimplifiedModel>(x => x.ProductId == batchExists.ProductId && x.SaleOrderId != null && x.SaleOrderlineId != null);
                if (reservedwarehouseOrderItems != null && reservedwarehouseOrderItems.Count() > 0)
                {
                    var orderItemIds = reservedwarehouseOrderItems.Select(x => x.Id);
                    getBatchNumbers = getBatchNumbers.Where(x => !orderItemIds.Contains(x.OrderItemId));//return only those items which are not reserved
                }
            }

            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => new { x.WarehouseId, x.LocationId });
            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
            {
                BatchExistsWrapper model = new BatchExistsWrapper();
                model.BatchNumber = batchExists.BatchNumber;
                model.WarehouseId = groupedByBatchNumber.Key.WarehouseId;

                var warehouseObj = warehouses.FirstOrDefault(x => x.Id == model.WarehouseId);
                if (warehouseObj != null)
                {
                    model.WarehouseName = warehouseObj.Name;
                }

                model.OrderId = batchExists.OrderId;
                model.LocationId = groupedByBatchNumber.Key.LocationId;
                var locationObj = locations.FirstOrDefault(x => x.Id == model.LocationId);
                if (locationObj != null)
                {
                    model.LocationName = locationObj.Name;
                }
                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                model.OnStock = receivedQties + adjustedQties;
                if (model.OnStock != null && model.OnStock > 0)
                {
                    listOfBatches.Add(model);
                }
            }
            return listOfBatches;
        }

        [HttpGet]
        [Route("get_products_with_locations/{order_id}")]
        public async Task<ActionResult<List<ProductWithLocations>>> GetProductWithLocations(int order_id,
            [FromServices] IDBRepository<Product> productsRepo,
            [FromServices] IDBRepository<WarehouseLocation> locationsRepo,
            [FromServices] IDBRepository<ProductWorkFlow> productWorkFlowRepo,
            [FromServices] IDBRepository<SystemConfiguration> systemConfirRepo)
        {
            List<ProductWithLocations> result = new List<ProductWithLocations>();
            var allProducts = await productsRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithWorkflowId>();
            var allLocations = await locationsRepo.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == order_id);
            var orderObj = await _orderManipulations.GetById(order_id);
            var allWorkflows = await productWorkFlowRepo.GetAll();
            var systemConfig = await systemConfirRepo.GetSingle(x => x.Id != 0);

            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Any())
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var groupByProduct = orderItems.GroupBy(x => x.ProductId);
            foreach (var item in groupByProduct)
            {
                ProductWithLocations productWithLocations = new ProductWithLocations();

                var orderItem = item.FirstOrDefault();
                var productObj = allProducts.FirstOrDefault(x => x.Id == item.Key);
                var receivedOrders = receivedItems.Where(x => x.OrderItemId == orderItem.Id).OrderBy(x => x.ReceivedOn).ToList();
                if (productObj != null)
                {
                    productWithLocations.ProductId = productObj.Id;
                    productWithLocations.ProductName = productObj.Name;
                    productWithLocations.ProductNumber = productObj.Number;

                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
                    if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                    {
                        productWithLocations.IsBatch = productObj.BatchRequired || (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN));
                    }
                    else
                    {
                        productWithLocations.IsBatch = productObj.BatchRequired;
                    }

                    productWithLocations.Locations = new List<ReceivedQtyByLocation>();
                    foreach (var order in receivedOrders)
                    {
                        ReceivedQtyByLocation location = new ReceivedQtyByLocation();
                        location.Id = order.LocationId;
                        location.ReceivedQty = order.ReceivedQty;
                        var getLocation = allLocations.Where(x => x.Id == location.Id).FirstOrDefault();
                        if (getLocation != null)
                        {
                            location.Name = getLocation.Name;
                        }
                        productWithLocations.Locations.Add(location);
                    }
                    productWithLocations.OrderedQty = item.Sum(x => x.Qty);
                    productWithLocations.ReceivedQty = receivedOrders.Sum(x => x.ReceivedQty);


                }
                result.Add(productWithLocations);
            }
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOrderItem>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WarehouseOrderItem> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseOrderItem>> Post(WarehouseOrderItem obj)
        {
            obj.CreatedBy = _authService.GetUserId();
            obj.CreatedOn = DateTime.Now;
            obj.ModifiedBy = obj.CreatedBy;
            obj.ModifiedOn = DateTime.Now;
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItem>>> BulkSave(int id, WarehouseOrderItemBulkSave objs, bool orderItemCostUpdated = false,
            bool isNewProduct = false)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            if (objs != null && objs.Items != null)
            {
                result = await _stockServices.UpdateStockAndAddItems(id, objs.Items, false, isNewProduct, orderItemCostUpdated);
            }

            return result;
        }

        [HttpPost]
        [Route("set_initial_stock")]
        public async Task<ActionResult<bool>> SetInitialStock(InitialStockWrapper stockWrapper)
        {
            if (stockWrapper != null)
            {
                return await _stockServices.CreateInitialStockForProduct(stockWrapper);
            }

            return false;
        }

        [HttpPost]
        [Route("quick_change_location")]
        public async Task<ActionResult<bool>> QuickChangeLocation(QuickLocationChange quickLocation,
            [FromServices] IWarehouseServices warehouseServices,
            [FromServices] IDBRepository<ProductWarehouseLocation> _productDefaultLocationRepository,
            [FromServices] IDBRepository<CCSheetItem> _ccsheetItemsRepository,
            [FromServices] IAuthServices authServices)
        {
            if (quickLocation != null && quickLocation.ToLocationId > 0)
            {
                if (quickLocation.FromLocationId != quickLocation.ToLocationId)
                {
                    WarehouseOrder order = new WarehouseOrder();
                    order.Number = await warehouseServices.GetOrderNumber();
                    order.Type = Constants.ORDER_TYPE_TRANSFER;
                    order.OrderDate = DateTime.Now;
                    order.UpdatedBy = authServices.GetUserId();
                    order.UpdatedOn = DateTime.Now;
                    order.Priority = Constants.ORDER_PRIORITY_LOW;
                    order.Status = Constants.ORDER_STATE_RECEIVED;
                    order.WarehouseId = quickLocation.WarehouseId;
                    order.DestinationWarehouseId = quickLocation.WarehouseId;
                    order = await _orderManipulations.Add(order);
                    await _stockServices.QuickChangeLocationOnStock(order, quickLocation);
                    if (quickLocation.FromCCSheet && quickLocation.CCSheetItemId != 0)
                    {
                        var ccsheetItem = await _ccsheetItemsRepository.GetById(quickLocation.CCSheetItemId);
                        if (ccsheetItem != null)
                        {
                            ccsheetItem.LocationId = quickLocation.ToLocationId;
                            await _ccsheetItemsRepository.Update(ccsheetItem);
                        }
                    }
                }
                if (quickLocation.SetAsDefaultLocation)
                {
                    var defaultLocation = await _productDefaultLocationRepository.GetSingle(x => x.ProductId == quickLocation.ProductId && x.WarehouseId == quickLocation.WarehouseId);
                    if (defaultLocation == null)
                    {
                        ProductWarehouseLocation withDefaultLocation = new ProductWarehouseLocation();
                        withDefaultLocation.ProductId = quickLocation.ProductId;
                        withDefaultLocation.WarehouseId = quickLocation.WarehouseId;
                        withDefaultLocation.LocationId = quickLocation.ToLocationId;
                        await _productDefaultLocationRepository.Add(withDefaultLocation);
                    }
                    else if (defaultLocation != null && defaultLocation.LocationId != quickLocation.ToLocationId)
                    {
                        defaultLocation.LocationId = quickLocation.ToLocationId;
                        await _productDefaultLocationRepository.Update(defaultLocation);
                    }
                }
                return true;
            }
            else return false;

        }

        [HttpPost]
        [Route("reverse_received/{receivedId}")]
        public async Task<ActionResult> ReverseReceivedQty(int receivedId)
        {
            if (receivedId < 0) return BadRequest();
            await _stockServices.ReverseReceivedQtyFromSupplierOrder(receivedId);
            return Ok();
        }

        [HttpPost]
        [Route("complete_adjustment_order/{id}")]
        public async Task<ActionResult<bool>> CompleteAdjustmentOrder(int id)
        {
            if (id > 0)
            {
                var getOrder = await _orderManipulations.GetById(id);
                var getItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
                decimal allReceived = 0;
                decimal grandTotalCount = 0;

                foreach (var item in getItems)
                {
                    grandTotalCount += item.Qty;
                    allReceived += item.ReceivedQty ?? 0;
                }
                if (grandTotalCount == allReceived)
                {
                    if (getOrder != null)
                    {
                        getOrder.Status = Constants.ORDER_STATE_RECEIVED;
                    }
                    await _orderManipulations.Update(getOrder, new Dictionary<string, object>());
                }
            }

            return true;
        }

        [HttpPost]
        [Route("bulk_save_pwa/{id}/{isNewProduct}")]
        public async Task<ActionResult<WarehouseOrder>> BulkSavePWA(int id, bool isNewProduct, WarehouseOrderItemBulkSave objs)
        {
            if (objs != null && objs.Items != null)
            {
                await _stockServices.UpdateStockAndAddItems(id, objs.Items, true, isNewProduct);
            }
            var getOrder = await _orderManipulations.GetById(id);
            if (getOrder != null) return getOrder;
            else return new WarehouseOrder();
        }

        [HttpPut]
        [Route("update_cost_price/{id}")]
        public async Task<ActionResult<bool>> UpdateCostPrice(int id, CCSheetItem objs,
             [FromServices] IDBRepository<CCSheetItem> _ccsheetItemsRepository)
        {
            var ccsheetObj = await _ccsheetItemsRepository.GetById(id);
            if (ccsheetObj != null)
            {
                ccsheetObj.CostPrice = objs.CostPrice;
                await _ccsheetItemsRepository.Update(ccsheetObj);
            }
            return true;
        }

        //[HttpPost]
        //[Route("create_order_from_material/{id}/{type}")]
        //public async Task<ActionResult<bool>> CreateSupplierOrderFromMaterials(int id, int type,
        //    [FromServices] IDBRepository<Order> customerOrderRepo,
        //    [FromServices] IDBRepository<Product> productRepo,
        //    [FromServices] IWarehouseServices warehouseServices,
        //    [FromServices] IDBRepository<Warehouse> warehouseRepo,
        //    [FromServices] IDBRepository<OrderOverview> customerOrderMaterialsRepo,
        //    [FromServices] IDBRepository<ProductSupplier> productSuppliersRepo,
        //    [FromServices] IDBRepository<UnitMatrix> unitMatrixRepo)
        //{
        //    var products = await productRepo.GetAllWithProjection<DTO_ProductSimplifiedModelWithType>();
        //    var defaultWarehouse = await warehouseRepo.GetSingle(x => x.IsActive && x.Id > 0);
        //    var getCustomerOrder = await customerOrderRepo.GetById(id);
        //    var orderMaterials = await customerOrderMaterialsRepo.GetMultiple(x => x.Order_Id == id && x.Product_Id != null);
        //    var materialProductIds = orderMaterials.Select(x => x.Product_Id).ToList();
        //    var unitMatrix = await unitMatrixRepo.GetAll();
        //    var productSuppliers = await productSuppliersRepo.GetAll();
        //    var workProducts = products.Where(x => materialProductIds.Contains(x.Id) && x.Type == Constants.PRODUCT_TYPE_WORK).Select(x => x.Id).ToList();
        //    // create order for all products
        //    orderMaterials = orderMaterials.Where(x => (x.IsPackage == null || (x.IsPackage != null && !(bool)x.IsPackage)) && !workProducts.Contains(x.Product_Id ?? 0) && (x.SupplierOrderItemId == null || x.SupplierOrderItemId <= 0) && x.Invoice_Id == null && (x.IsFreight == null || (x.IsFreight != null && !(bool)x.IsFreight))).ToList();
        //    if (type == 2)
        //    {
        //        // create order for not enough stock products
        //        orderMaterials = orderMaterials.Where(x => getProductsNotOnStock(products.FirstOrDefault(y => y.Id == x.Product_Id))).ToList();
        //    }
        //    var supplierProducts = orderMaterials.GroupBy(x => x.SupplierId).ToList();
        //    foreach (var supplier in supplierProducts)
        //    {
        //        if (supplier.Key != null && supplier.Key.Value > 0)
        //        {
        //            var getSupplierOrderNumber = await warehouseServices.GetOrderNumber();
        //            var order = await createSupplierOrder(supplier.Key.Value, getSupplierOrderNumber);
        //            foreach (var product in supplier)
        //            {
        //                var unitObj = unitMatrix.FirstOrDefault(x => x.ProductId == product.Product_Id && x.IsSupplier != null && (bool)x.IsSupplier);
        //                var productSupplier = productSuppliers.FirstOrDefault(x => x.ProductId == product.Product_Id && x.IsMain);
        //                var getOrderItem = createSupplierOrderItems(order, product, defaultWarehouse.Id, unitObj, productSupplier);
        //                product.SupplierOrderId = order.Id;
        //                product.SupplierOrderItemId = getOrderItem.Id;
        //                await customerOrderMaterialsRepo.Update(product);
        //            }
        //        }
        //    }
        //    return true;
        //}

        private async Task<WarehouseOrder> createSupplierOrder(int supplierId, string orderNumber)
        {
            WarehouseOrder order = new WarehouseOrder();
            order.Type = Constants.ORDER_TYPE_SUPPLIER;
            order.SupplierId = supplierId;
            order.OrderDate = DateTime.Now;
            order.Priority = Constants.ORDER_PRIORITY_MEDIUM;
            order.Status = Constants.ORDER_STATE_DRAFT;
            order.Number = orderNumber;
            order.UpdatedOn = DateTime.Now;
            order.UpdatedBy = _authService.GetUserId();
            return await _orderManipulations.Add(order);
        }

        //private async Task<WarehouseOrderItem> createSupplierOrderItems(WarehouseOrder order, OrderOverview orderMaterial, int warehouseId,
        //        UnitMatrix unit, ProductSupplier supplier)
        //{
        //    WarehouseOrderItem orderItem = new WarehouseOrderItem();

        //    int productId = orderMaterial.Product_Id ?? 0;
        //    int customerOrderId = orderMaterial.Order_Id;

        //    decimal qty = orderMaterial.Qty ?? 0;

        //    orderItem.ProductId = productId;
        //    orderItem.OrderId = order.Id;
        //    orderItem.Qty = qty;
        //    var constructIds = new List<int> { orderMaterial.Id };
        //    orderItem.CustmerOrderMaterialId = JsonConvert.SerializeObject(constructIds);
        //    orderItem.CustomerOrderId = customerOrderId;
        //    if (unit != null)
        //    {
        //        orderItem.UnitId = unit.Id;
        //        orderItem.MinQty = unit.MinQty;
        //        orderItem.UnitQty = unit.Qty;
        //        if (supplier != null)
        //        {
        //            orderItem.CostPriceNOK = supplier.RealCostNOK;
        //        }
        //    }
        //    var getItemObj = await _commonManipulations.Add(orderItem);

        //    if (order.WarehouseId == 0)
        //    {
        //        int materialWarehouseId = orderMaterial.WarehouseId ?? 0;
        //        order.WarehouseId = materialWarehouseId > 0 ? materialWarehouseId : warehouseId;
        //        await _orderManipulations.Update(order);
        //    }
        //    return getItemObj;
        //}

        //private bool getProductsNotOnStock(DTO_ProductSimplifiedModelWithType product)
        //{
        //    if (product.StockItem != null && (bool)product.StockItem) return false;
        //    else return true;
        //}

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}