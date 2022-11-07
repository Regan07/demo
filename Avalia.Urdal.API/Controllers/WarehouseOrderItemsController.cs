using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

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
        private readonly IStockServices _stockServices;
        private readonly IAuthServices _authService;

        public WarehouseOrderItemsController(IDBRepository<WarehouseOrderItem> commonManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrderManipulations,
            IDBRepository<WarehouseOrder> orderManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<WarehouseAdjustOrder> adjustOrderManipulations,
            IStockServices stockServices,
            IAuthServices authService
            )
        {
            _commonManipulations = commonManipulations;
            _receivedOrderManipulations = receivedOrderManipulations;
            _orderManipulations = orderManipulations;
            _stockManipulations = stockManipulations;
            _adjustOrderManipulations = adjustOrderManipulations;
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
            [FromServices] IDBRepository<Product> productsRepo,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepo,
            [FromServices] IDBRepository<WarehousePurchaseOrder> purchaseOrdersRepo,
            [FromServices] IDBRepository<CurrencyList> currencyListRepository,
            [FromServices] IDBRepository<WarehouseLocation> warehouseLocationRepository,
            [FromServices] IDBRepository<OrderOverview> materialsRepository,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepository,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IMapper mapper,
            int id)//Order Id
        {
            List<WarehouseOrderItemsModelForWeb> orderItemsModels = new List<WarehouseOrderItemsModelForWeb>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            var orderObj = await _orderManipulations.GetSingle(x => x.Id == id);
            var allMaterials = await materialsRepository.GetAll();
            var allCurrencies = await currencyListRepository.GetAll();
            var allCustomers = await customerRepository.GetAll();
            var allUnits = await unitMatrixRepository.GetAll();
            List<int> orderItemIds = new List<int>();
            List<int> productIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Count() > 0)
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
                productIds = orderItems.Select(x => x.ProductId).ToList();
            }
            var allReceivedOrderItems = await _receivedOrderManipulations.GetAll();
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var purchasedItems = await purchaseOrdersRepo.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var allAdjustedItems = await _adjustOrderManipulations.GetAll();
            var pickedItems = allAdjustedItems.Where(x => orderItemIds.Contains(x.OrderItemId));
            var allStocks = await _stockManipulations.GetMultiple(x => productIds.Contains(x.ProductId));
            var allProducts = await productsRepo.GetMultiple(x => productIds.Contains(x.Id));
            var allProductSuppliers = await productSuppliersRepo.GetMultiple(x => x.ProductId != null && productIds.Contains(x.ProductId ?? 0));
            var allLocations = await warehouseLocationRepository.GetAll();
            foreach (var item in orderItems)
            {
                WarehouseOrderItemsModelForWeb orderItemsModel = new WarehouseOrderItemsModelForWeb();
                orderItemsModel.Comments = item.Comments;
                orderItemsModel.Id = item.Id;
                orderItemsModel.OrderId = item.OrderId;
                orderItemsModel.ProductId = item.ProductId;
                orderItemsModel.MinQty = item.MinQty;
                orderItemsModel.UnitQty = item.UnitQty;
                orderItemsModel.UnitId = item.UnitId;
                orderItemsModel.Qty = item.Qty;
                orderItemsModel.CustmerOrderMaterialId = item.CustmerOrderMaterialId;
                orderItemsModel.CustomerOrderId = item.CustomerOrderId;
                orderItemsModel.CostPriceNOK = item.CostPriceNOK;
                orderItemsModel.CostPrice = item.CostPrice;
                orderItemsModel.Discount = item.Discount;
                orderItemsModel.Discounted = item.Discounted;

                var productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == item.ProductId && x.SupplierId == orderObj.SupplierId);
                var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.SupplierId);

                //if(productSupplier != null)
                //{
                //    orderItemsModel.DiscountedPrice = productSupplier.Discounted ?? 0;
                //}
                // else
                // {
                orderItemsModel.DiscountedPrice = item.CostPrice ?? 0;
                // }

                var totalOrdered = (orderItemsModel.Qty * orderItemsModel.UnitQty) ?? 0;

                // calculate with discount
                float discountedPrice = orderItemsModel.DiscountedPrice;
                float discounted = 0;
                if (item.Discount != null && item.Discount > 0)
                {
                    float discount = (float)item.Discount;
                    discounted = (discountedPrice - ((discountedPrice * discount) / 100));
                    if (discounted != 0)
                    {
                        discountedPrice = discounted;
                    }
                }
                orderItemsModel.TotalPrice = (float)Math.Round(totalOrdered * discountedPrice, 2);

                if (productSupplier != null && productSupplier.CurrencyId > 0)
                {
                    var getCurrencyName = allCurrencies.FirstOrDefault(x => x.Id == productSupplier.CurrencyId);
                    orderItemsModel.SupplierCurrency = getCurrencyName != null ? getCurrencyName.Name : string.Empty;
                    orderItemsModel.SupplierCurrencyId = productSupplier.CurrencyId ?? 0;
                }
                else
                {
                    if (customerObj != null)
                    {
                        var getCurrencyName = allCurrencies.FirstOrDefault(x => x.Id == customerObj.InvoiceCurrencyId);
                        orderItemsModel.SupplierCurrency = getCurrencyName != null ? getCurrencyName.Name : string.Empty;
                        orderItemsModel.SupplierCurrencyId = customerObj.InvoiceCurrencyId ?? 0;
                    }
                }
                //var getMaterialIds = new List<int>();
                //if (item.CustmerOrderMaterialId != null)
                //{
                //    getMaterialIds = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                //}
                List<WarehouseReceivedOrder> receivedOrders = new List<WarehouseReceivedOrder>();
                //if (getMaterialIds.Count > 0)
                //{
                //    var convertItems = JsonConvert.SerializeObject(purchasedItems);
                //    var purchasedOrderItems = JsonConvert.DeserializeObject<List<WarehouseReceivedOrder>>(convertItems);
                //    receivedOrders = purchasedOrderItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                //} 
                //else
                //{
                receivedOrders = receivedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                //}

                //prepare received orders
                orderItemsModel.ReceivedOrders = new List<WarehouseReceivedOrderViewModel>();
                foreach (var receivedOrder in receivedOrders)
                {
                    var viewModel = mapper.Map<WarehouseReceivedOrderViewModel>(receivedOrder);
                    viewModel.ReceivedQty = (float)((float)viewModel.ReceivedQty > 0 ? (float)viewModel.ReceivedQty / (viewModel.UnitQty != null ? viewModel.UnitQty : 1) : 0);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }
                    orderItemsModel.ReceivedOrders.Add(viewModel);
                }

                var pickedOrders = pickedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.AdjustedOn).ToList();
                orderItemsModel.PickedOrders = new List<WarehouseAdjustOrderViewModel>();
                foreach (var pickedOrder in pickedOrders)
                {
                    var viewModel = mapper.Map<WarehouseAdjustOrderViewModel>(pickedOrder);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }
                    orderItemsModel.PickedOrders.Add(viewModel);
                }
                orderItemsModel.ReceivedQty = item.ReceivedQty;
                var adjustOrder = allAdjustedItems.FirstOrDefault(x => x.OrderItemId == item.Id);
                if (adjustOrder != null)
                {
                    var viewModel = mapper.Map<WarehouseAdjustOrderViewModel>(adjustOrder);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }

                    var stockObjs = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId
                    && x.LocationId == viewModel.LocationId);
                    if (stockObjs != null)
                    {
                        viewModel.AvailableStockQty = stockObjs.Sum(x => x.OnStock);
                    }


                    var stockPerBatch = calculateOnStockPerBatchNumber(allReceivedOrderItems, viewModel.BatchNumber,
                                                item.ProductId, orderObj.WarehouseId, viewModel.LocationId);
                    if (stockPerBatch != null)
                    {
                        viewModel.StockQtyPerBatchNumber = stockPerBatch ?? 0;
                    }

                    orderItemsModel.AdjustOrder = viewModel;
                }
                else
                {
                    orderItemsModel.AdjustOrder = new WarehouseAdjustOrderViewModel();
                }

                var materials = new List<int>();
                int materialId = 0;
                if (item.CustmerOrderMaterialId != null)
                {
                    materials = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                    materialId = materials != null && materials.Count > 0 ? materials[0] : 0;
                }

                //OrderMaterial orderProduct = null;
                //if (item.CustomerOrderId != null)
                //{
                //    orderProduct = allMaterials.FirstOrDefault(x => x.OrderId == item.CustomerOrderId && x.Id == materialId);
                //}

                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (product != null)
                {
                    //if (orderProduct != null)
                    //{
                    //    orderItemsModel.ProductNumber = orderProduct.Number;
                    //    orderItemsModel.ProductText = orderProduct.ProductText;
                    //} else
                    //{
                    if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
                    {
                        orderItemsModel.ProductNumber = item.ProductNumber;
                        orderItemsModel.ProductText = item.ProductText;
                    }
                    else
                    {
                        orderItemsModel.ProductNumber = product.Number;
                        orderItemsModel.ProductName = product.Name;
                    }

                    //}
                    orderItemsModel.Available = product.Available != null ? product.Available : 0;
                    orderItemsModel.MinStock = product.MinStock != null ? product.MinStock : 0;
                    orderItemsModel.IsBatch = product.BatchRequired;
                    orderItemsModel.Barcode = product.Barcode;
                    orderItemsModel.SalesPrice = product.SalesPrice;
                }

                var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (productObj != null)
                {
                    orderItemsModel.OnStock = productObj.OnStock;
                    // orderItemsModel.LocationId = productObj.LocationId;
                }
                else
                {
                    orderItemsModel.OnStock = null;
                    // orderItemsModel.LocationId = null;
                }
                orderItemsModel.RestQty = item.RestQty;

                orderItemsModels.Add(orderItemsModel);
            }
            if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
            {
                return orderItemsModels.OrderBy(x => x.ProductNumber).ThenBy(x => x.ProductText).ToList();
            }
            else
            {
                return orderItemsModels;
            }
        }

        private float? calculateOnStockPerBatchNumber(IEnumerable<WarehouseReceivedOrder> allReceivedOrderItems,
            string batchNumber,
            int product_id, int warehouse_id, int location_id)
        {
            float? onStock = 0;
            var getBatchNumbers = allReceivedOrderItems.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id
            && x.BatchNumber == batchNumber
            && x.WarehouseId == warehouse_id && x.LocationId == location_id);

            var receivedQties = getBatchNumbers.Sum(x => x.ReceivedQty);
            var adjustedQties = getBatchNumbers.Sum(x => x.AdjustedQty ?? 0);
            onStock = receivedQties + adjustedQties;

            return onStock;
        }

        [HttpGet]
        [Route("get_by_order_for_report/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItemViewModel>>> GetByOrderForReport(
            [FromServices] IDBRepository<Product> productsRepo,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepo,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepo,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepo,
            [FromServices] IDBRepository<WarehouseLocation> locationsRepo,
            [FromServices] IDBRepository<CurrencyList> currencyListRepo,
            [FromServices] IDBRepository<OrderOverview> materialsRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            int id)//Order Id
        {
            List<WarehouseOrderItemViewModel> orderItemsModels = new List<WarehouseOrderItemViewModel>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            var orderObj = await _orderManipulations.GetSingle(x => x.Id == id);
            var allMaterials = await materialsRepository.GetAll();
            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Count() > 0)
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var allStocks = await _stockManipulations.GetAll();
            var allProducts = await productsRepo.GetAll();
            var allUnits = await productUnitsRepo.GetAll();
            var allUnitMatrices = await unitMatrixRepo.GetAll();
            var allCurrencies = await currencyListRepo.GetAll();
            var allCustomers = await customersRepository.GetAll();
            var allProductSuppliers = await productSuppliersRepo.GetAll();
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var allLocations = await locationsRepo.GetAll();
            foreach (var item in orderItems)
            {
                WarehouseOrderItemViewModel orderItemsModel = new WarehouseOrderItemViewModel();
                orderItemsModel.Comments = item.Comments;
                orderItemsModel.Id = item.Id;
                orderItemsModel.OrderId = item.OrderId;
                orderItemsModel.ProductId = item.ProductId;
                orderItemsModel.Qty = item.Qty;
                orderItemsModel.ReceivedQty = item.ReceivedQty;
                orderItemsModel.Discount = item.Discount;
                orderItemsModel.Discounted = item.Discounted;

                var materials = new List<int>();
                int materialId = 0;
                if (item.CustmerOrderMaterialId != null)
                {
                    materials = JsonConvert.DeserializeObject<List<int>>(item.CustmerOrderMaterialId);
                    materialId = materials != null && materials.Count > 0 ? materials[0] : 0;
                }

                //OrderMaterial orderProduct = null;
                //if (item.CustomerOrderId != null)
                //{
                //    orderProduct = allMaterials.FirstOrDefault(x => x.OrderId == item.CustomerOrderId && x.Id == materialId);
                //}

                var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                if (product != null)
                {
                    //if (orderProduct != null)
                    //{
                    //    orderItemsModel.ProductNumber = orderProduct.Number;
                    //    orderItemsModel.ProductName = orderProduct.ProductText;
                    //}
                    if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
                    {
                        orderItemsModel.ProductNumber = item.ProductNumber;
                        orderItemsModel.ProductText = item.ProductText;
                    }
                    else
                    {
                        orderItemsModel.ProductNumber = product.Number;
                        orderItemsModel.ProductName = product.Name;
                    }
                    orderItemsModel.Barcode = product.Barcode;
                    var unitMatrixObj = allUnitMatrices.FirstOrDefault(x => x.Id == item.UnitId);
                    if (unitMatrixObj != null && unitMatrixObj.UnitId != null)
                    {
                        var unitObj = allUnits.FirstOrDefault(x => x.Id == unitMatrixObj.UnitId);
                        if (unitObj != null)
                        {
                            orderItemsModel.UnitName = unitObj.Name;
                        }
                    }

                    orderItemsModel.DiscountedPrice = item.CostPrice != null ? (float)item.CostPrice : 0;
                    var productSupplier = allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id && x.SupplierId == orderObj.SupplierId && x.CurrencyId > 0);
                    if (productSupplier == null)
                    {
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == orderObj.SupplierId);
                        if (customerObj != null)
                        {
                            productSupplier = new ProductSupplier() { ArticleName = string.Empty, CurrencyId = customerObj.InvoiceCurrencyId }; // allProductSuppliers.FirstOrDefault(x => x.ProductId == product.Id);
                        }
                    }
                    if (productSupplier != null)
                    {
                        orderItemsModel.SupplierNumber = productSupplier.ArticleNumber;

                        var currency = allCurrencies.FirstOrDefault(x => x.Id == productSupplier.CurrencyId);
                        if (currency != null)
                        {
                            orderItemsModel.Currency = currency.Name;
                        }
                    }
                }

                var totalOrdered = (item.Qty * item.UnitQty) ?? 0;
                // calculate with discount
                float discountedPrice = orderItemsModel.DiscountedPrice;
                float discounted = 0;
                if (item.Discount != null && item.Discount > 0)
                {
                    float discount = (float)item.Discount;
                    discounted = (discountedPrice - ((discountedPrice * discount) / 100));
                    if (discounted != 0)
                    {
                        discountedPrice = discounted;
                    }
                }

                orderItemsModel.TotalPrice = (float)Math.Round(totalOrdered * discountedPrice, 2);

                var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId);
                if (productObj != null)
                {
                    orderItemsModel.OnStock = productObj.OnStock;
                    // orderItemsModel.LocationId = productObj.LocationId;
                }
                else
                {
                    orderItemsModel.OnStock = null;
                    // orderItemsModel.LocationId = null;
                }

                orderItemsModel.LocationsView = new List<LocationViewModel>();

                List<LocationViewModel> locationsView = new List<LocationViewModel>();
                var stockObj = allStocks.Where(x => x.ProductId == item.ProductId && x.WarehouseId == orderObj.WarehouseId).GroupBy(x => x.LocationId).ToList();
                if (stockObj != null && stockObj.Count > 0)
                {
                    foreach (var stock in stockObj)
                    {
                        var stockLocationObj = stock.FirstOrDefault();
                        LocationViewModel location = new LocationViewModel();
                        location.StockQty = stock.Sum(x => x.OnStock);
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == stockLocationObj.LocationId);
                        if (locationObj != null)
                        {
                            location.Name = locationObj.Name;
                        }
                        locationsView.Add(location);
                    }
                }
                orderItemsModel.LocationsView = locationsView;

                orderItemsModel.ReceivedLocations = new List<WarehouseItemsReceivedAt>();

                List<WarehouseReceivedOrder> receivedOrders = new List<WarehouseReceivedOrder>();
                receivedOrders = receivedItems.Where(x => x.OrderItemId == item.Id).OrderBy(x => x.ReceivedOn).ToList();
                foreach (var receivedOrder in receivedOrders)
                {

                    var viewModel = new WarehouseItemsReceivedAt();
                    viewModel.ReceivedQty = receivedOrder.ReceivedQty;
                    viewModel.UnitQty = receivedOrder.UnitQty;
                    viewModel.LocationId = receivedOrder.LocationId;

                    viewModel.ReceivedQty = (float)((float)viewModel.ReceivedQty > 0 ? (float)viewModel.ReceivedQty / (viewModel.UnitQty != null ? viewModel.UnitQty : 1) : 0);
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == viewModel.LocationId);
                    if (locationObj != null)
                    {
                        viewModel.LocationName = locationObj.Name;
                    }
                    orderItemsModel.ReceivedLocations.Add(viewModel);
                }

                orderItemsModels.Add(orderItemsModel);
            }
            if (orderObj.Type == Constants.ORDER_TYPE_SUPPLIER)
            {
                return orderItemsModels.OrderBy(x => x.ProductNumber).ThenBy(x => x.ProductText).ToList();
            }
            else
            {
                return orderItemsModels;
            }
        }

        [HttpGet]
        [Route("get_by_order_pwa/{id}")]
        public async  Task<ActionResult<List<WarehouseOrderItem>>> GetByOrder(
            [FromServices]IDBRepository<Product> productsRepo,
            [FromServices]IDBRepository<ProductUnit> productUnitsRepo,
            int id)//Order Id
        {
            List<WarehouseOrderItem> orderItemsModels = new List<WarehouseOrderItem>();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
            var orderObj = await _orderManipulations.GetById(id);
            var units = await productUnitsRepo.GetAll();
            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Count() > 0)
            {
                orderItemIds = orderItems.Select(x => x.Id).ToList();
            }
            var receivedItems = await _receivedOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var pickedItems = await _adjustOrderManipulations.GetMultiple(x => orderItemIds.Contains(x.OrderItemId));
            var allStocks = await _stockManipulations.GetAll();
            var allProducts = await productsRepo.GetAll();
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
                    orderItemsModel.IsBatch = product.BatchRequired;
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
            int product_id, int location_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
           // var allOrderMaterials = _orderMaterialsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id && x.LocationId == location_id);
            var getBatchNumbers = await _receivedOrderManipulations.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.ProductId == product_id && x.LocationId == location_id);

            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
            {
                ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                model.BatchNumber = groupedByBatchNumber.Key;
                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                model.OnStock = receivedQties + adjustedQties;

                //var orderMaterials = allOrderMaterials.Where(x => x.BatchNumber == model.BatchNumber && !x.IsApproved);
                //if(orderMaterials != null)
                //{
                //    var customerOrderQties = orderMaterials.Sum(x => x.Qty ?? 0);
                //    var onStock = (float)model.OnStock;
                //    model.OnStock =  onStock - (float)customerOrderQties;
                //}
                if(model.OnStock != null && model.OnStock > 0)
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
            [FromServices]IDBRepository<OrderOverview> _orderMaterialsRepository,
            int product_id)
        {
            List<ReceivedOrderWrapper> listOfBatches = new List<ReceivedOrderWrapper>();
            var allOrderMaterials = await _orderMaterialsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.BatchNumber) && x.Product_Id == product_id);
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

        [HttpGet]
        [Route("get_products_with_locations/{order_id}")]
        public async Task<ActionResult<List<ProductWithLocations>>> GetProductWithLocations(int order_id,
            [FromServices]IDBRepository<Product> productsRepo,
            [FromServices]IDBRepository<WarehouseLocation> locationsRepo)
        {
            List<ProductWithLocations> result = new List<ProductWithLocations>();
            var allProducts = await productsRepo.GetAll();
            var allLocations = await locationsRepo.GetAll();
            var orderItems = await _commonManipulations.GetMultiple(x => x.OrderId == order_id);
            var orderObj = await _orderManipulations.GetById(order_id);
            List<int> orderItemIds = new List<int>();
            if (orderObj != null && orderItems != null && orderItems.Count() > 0)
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
                    productWithLocations.IsBatch = productObj.BatchRequired;

                    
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseOrderItem>> Post(WarehouseOrderItem obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<WarehouseOrderItem>>> BulkSave(int id, WarehouseOrderItemBulkSave objs)
        {
            List<WarehouseOrderItem> result = new List<WarehouseOrderItem>();
            if (objs != null && objs.Items != null)
            {
                result = await _stockServices.UpdateStockAndAddItems(id, objs.Items, false, false);
            }

            return result;
        }

        [HttpPost]
        [Route("quick_change_location")]
        public async Task<ActionResult<bool>> QuickChangeLocation(QuickLocationChange quickLocation,
            [FromServices] IWarehouseServices warehouseServices,
            [FromServices] IAuthServices authServices)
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
            _stockServices.QuickChangeLocationOnStock(order, quickLocation);
            return true;
        }

        [HttpPost]
        [Route("complete_adjustment_order/{id}")]
        public async Task<ActionResult<bool>> CompleteAdjustmentOrder(int id)
        {
            if (id > 0)
            {
                var getOrder = await _orderManipulations.GetById(id);
                var getItems = await _commonManipulations.GetMultiple(x => x.OrderId == id);
                float allReceived = 0;
                float grandTotalCount = 0;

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

        [HttpPost]
        [Route("create_order_from_material/{id}/{type}")]
        public async Task<ActionResult<bool>> CreateSupplierOrderFromMaterials(int id, int type,
            [FromServices]IDBRepository<Order> customerOrderRepo,
            [FromServices]IDBRepository<Product> productRepo,
            [FromServices]IWarehouseServices warehouseServices,
            [FromServices]IDBRepository<Warehouse> warehouseRepo,
            [FromServices]IDBRepository<OrderOverview> customerOrderMaterialsRepo,
            [FromServices] IDBRepository<ProductSupplier> productSuppliersRepo,
            [FromServices] IDBRepository<UnitMatrix> unitMatrixRepo)
        {
            var products = await productRepo.GetAll();
            var defaultWarehouse = await warehouseRepo.GetSingle(x => x.IsActive && x.Id > 0);
            var getCustomerOrder = await customerOrderRepo.GetById(id);
            var orderMaterials = await customerOrderMaterialsRepo.GetMultiple(x => x.Order_Id == id && x.Product_Id != null);
            var materialProductIds = orderMaterials.Select(x => x.Product_Id).ToList();
            var unitMatrix = await unitMatrixRepo.GetAll();
            var productSuppliers = await productSuppliersRepo.GetAll();
            var workProducts = products.Where(x => materialProductIds.Contains(x.Id) && x.Type == Constants.PRODUCT_TYPE_WORK).Select(x => x.Id).ToList();
            // create order for all products
            orderMaterials = orderMaterials.Where(x => (x.IsPackage == null || (x.IsPackage != null && !(bool)x.IsPackage)) && !workProducts.Contains(x.Product_Id ?? 0) && (x.SupplierOrderItemId == null || x.SupplierOrderItemId <= 0) && x.Invoice_Id == null && (x.IsFreight == null || (x.IsFreight != null && !(bool)x.IsFreight))).ToList();
            if (type == 2)
            {
                // create order for not enough stock products
                orderMaterials = orderMaterials.Where(x => getProductsNotOnStock(products.FirstOrDefault(y => y.Id == x.Product_Id))).ToList();
            }
            var supplierProducts = orderMaterials.GroupBy(x => x.SupplierId).ToList();
            foreach (var supplier in supplierProducts)
            {
                if (supplier.Key != null && supplier.Key.Value > 0)
                {
                    var getSupplierOrderNumber = await warehouseServices.GetOrderNumber();
                    var order = await createSupplierOrder(supplier.Key.Value, getSupplierOrderNumber);
                    foreach (var product in supplier)
                    {
                        var unitObj = unitMatrix.FirstOrDefault(x => x.ProductId == product.Product_Id && x.IsSupplier != null && (bool)x.IsSupplier);
                        var productSupplier = productSuppliers.FirstOrDefault(x => x.ProductId == product.Product_Id && x.IsMain);
                        var getOrderItem = createSupplierOrderItems(order, product, defaultWarehouse.Id, unitObj, productSupplier);
                        product.SupplierOrderId = order.Id;
                        product.SupplierOrderItemId = getOrderItem.Id;
                        await customerOrderMaterialsRepo.Update(product);
                    }
                }
            }
            return true; 
        }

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

        private async Task<WarehouseOrderItem> createSupplierOrderItems(WarehouseOrder order, OrderOverview orderMaterial, int warehouseId,
                UnitMatrix unit, ProductSupplier supplier)
        {
            WarehouseOrderItem orderItem = new WarehouseOrderItem();

            int productId = orderMaterial.Product_Id ?? 0;
            int customerOrderId = orderMaterial.Order_Id;

            decimal qty = orderMaterial.Qty ?? 0;

            orderItem.ProductId = productId;
            orderItem.OrderId = order.Id;
            orderItem.Qty = (float)qty;
            var constructIds = new List<int> { orderMaterial.Id };
            orderItem.CustmerOrderMaterialId = JsonConvert.SerializeObject(constructIds);
            orderItem.CustomerOrderId = customerOrderId;
            if (unit != null)
            {
                orderItem.UnitId = unit.Id;
                orderItem.MinQty = unit.MinQty;
                orderItem.UnitQty = unit.Qty;
                if (supplier != null)
                {
                    orderItem.CostPriceNOK = supplier.RealCostNOK;
                }
            }
            var getItemObj = await _commonManipulations.Add(orderItem);

            if (order.WarehouseId == 0)
            {
                int materialWarehouseId = orderMaterial.WarehouseId ?? 0;
                order.WarehouseId = materialWarehouseId > 0 ? materialWarehouseId : warehouseId;
                await _orderManipulations.Update(order);
            }
            return getItemObj;
        }

        private bool getProductsNotOnStock(Product product)
        {
            if (product.StockItem != null && (bool)product.StockItem) return false;
            else return true;
        }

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