using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReturnProductionsController : ControllerBase
    {
        private readonly IDBRepository<ReturnProduction> _returnProductionManipulations;
        private readonly IDBRepository<ReturnProductionItem> _returnProductionItemManipulations;
        private readonly IDBRepository<ProductionStockHistory> _productionStockHistoryManipulations;
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<ProductWorkFlow> _productWorkFlowRepository;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryManipulations;
        private readonly IDBRepository<WarehouseLocation> _wareHouseLocationManipulations;

        public ReturnProductionsController(IDBRepository<ReturnProduction> returnProductionManipulations,
            IDBRepository<ReturnProductionItem> returnProductionItemManipulations,
            IDBRepository<Warehouse> warehouseManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<ProductionStockHistory> productionStockHistoryManipulations,
            IDBRepository<ProductStockHistory> productStockHistoryManipulations,
            IDBRepository<WarehouseLocation> wareHouseLocationManipulations,
            IDBRepository<ProductWorkFlow> productWorkFlowRepository)
        {
            _returnProductionManipulations = returnProductionManipulations;
            _returnProductionItemManipulations = returnProductionItemManipulations;
            _productionStockHistoryManipulations = productionStockHistoryManipulations;
            _warehouseManipulations = warehouseManipulations;
            _productManipulations = productManipulations;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _stockManipulations = stockManipulations;
            _productWorkFlowRepository = productWorkFlowRepository;
            _productStockHistoryManipulations = productStockHistoryManipulations;
            _wareHouseLocationManipulations = wareHouseLocationManipulations;
        }

        [HttpGet]
        [Route("get_return_production")]
        public async Task<ActionResult<ReturnProductionView>> GetReturnProductionAsync(
            [FromServices] IDBProcedureRepository dBProcedureManipulations,
            [FromServices] IDBRepository<Product> productPackagesRepository,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            int order_id, int product_production_id, string status)
        {
            ReturnProductionView returnProductionWrapper = new ReturnProductionView();
            var returnProductionObj = await _returnProductionManipulations.GetSingle(x => x.Order_Id == order_id && x.Product_Production_Id == product_production_id && x.Status != null && x.Status.Equals(status));
            if (returnProductionObj != null)
            {
                returnProductionWrapper.ReturnProduction = returnProductionObj;
                returnProductionWrapper.ReturnProductionItems = new List<ReturnItemWithStocks>();
                returnProductionWrapper.TakeProductionItems = new List<ReturnItemWithStocks>();

                var productsStock = await dBProcedureManipulations.GetProductStockModels();
                var allProducts = await productPackagesRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnit>();
                var allUnits = await productUnitsRepository.GetAll();

                var returnProductionItems = await _returnProductionItemManipulations.GetMultiple(x => x.ReturnProduction_Id == returnProductionObj.Id && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_RETURN));
                if (returnProductionItems != null && returnProductionItems.Count() > 0)
                {
                    foreach (var item in returnProductionItems)
                    {
                        ReturnItemWithStocks returnItemWithStocks = new ReturnItemWithStocks();
                        returnItemWithStocks.Comments = item.Comments;
                        returnItemWithStocks.Id = item.Id;
                        returnItemWithStocks.LocationId = item.LocationId;
                        returnItemWithStocks.Product_Id = item.Product_Id;
                        returnItemWithStocks.Qty = item.Qty;
                        returnItemWithStocks.ReturnProduction_Id = item.ReturnProduction_Id;
                        returnItemWithStocks.Section = item.Section;
                        returnItemWithStocks.WarehouseId = item.WarehouseId;
                        returnItemWithStocks.ProductInStocks = productsStock.Where(x => x.ProductId == item.Product_Id && x.OnStock > 0).ToList();

                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (productObj != null && productObj.UnitId != null)
                        {
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                            if (unitObj != null)
                            {
                                returnItemWithStocks.Unit = unitObj.Name;
                            }
                        }
                        returnProductionWrapper.ReturnProductionItems.Add(returnItemWithStocks);
                    }
                }

                var takeProductionItems = await _returnProductionItemManipulations.GetMultiple(x => x.ReturnProduction_Id == returnProductionObj.Id && x.Section.Equals(Constants.RETURN_PRODUCTION_SECTION_TAKE));
                if (takeProductionItems != null && takeProductionItems.ToList().Count > 0)
                {
                    foreach (var item in takeProductionItems)
                    {
                        ReturnItemWithStocks returnItemWithStocks = new ReturnItemWithStocks();
                        returnItemWithStocks.Comments = item.Comments;
                        returnItemWithStocks.Id = item.Id;
                        returnItemWithStocks.LocationId = item.LocationId;
                        returnItemWithStocks.Product_Id = item.Product_Id;
                        returnItemWithStocks.Qty = item.Qty;
                        returnItemWithStocks.ReturnProduction_Id = item.ReturnProduction_Id;
                        returnItemWithStocks.Section = item.Section;
                        returnItemWithStocks.WarehouseId = item.WarehouseId;
                        returnItemWithStocks.ProductInStocks = productsStock.Where(x => x.ProductId == item.Product_Id && x.OnStock > 0).ToList();

                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (productObj != null && productObj.UnitId != null)
                        {
                            var unitObj = allUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                            if (unitObj != null)
                            {
                                returnItemWithStocks.Unit = unitObj.Name;
                            }
                        }

                        returnProductionWrapper.TakeProductionItems.Add(returnItemWithStocks);
                    }
                }
            }
            return returnProductionWrapper;
        }

        [HttpGet]
        [Route("is_having_return_production")]
        public async Task<ActionResult<bool>> HavingReturnProductionAsync(int order_id, int product_production_id, string status)
        {
            bool havingReturn = false;
            var returnProductionObj = await _returnProductionManipulations.GetSingle(x => x.Order_Id == order_id && x.Product_Production_Id == product_production_id && x.Status != null && x.Status.Equals(status));
            if (returnProductionObj != null)
            {
                havingReturn = true;
            }
            return havingReturn;
        }

        [HttpPost]
        [Route("save_return_production")]
        public async Task<ActionResult<ReturnProductionWrapper>> SaveReturnProductionAsync([FromServices] IDBRepository<Stock> stockManipulations,
            [FromServices] IDBRepository<WarehouseLocation> locationManipulations,
            [FromServices] IDBRepository<ReturnProductionHistory> returnProductionHistoryManipulations,
            [FromServices] IDBRepository<Product> productPackageManipulations,
            ReturnProductionWrapper model)
        {
            ReturnProductionWrapper productionWrapper = new ReturnProductionWrapper();
            if (model != null && model.ReturnProduction != null)
            {
                bool canDoReturn = false;
                if (model.TakeProductionItems != null && model.TakeProductionItems.Count > 0)
                {
                    if (model.TakeProductionItems.Any(x => x.Qty > 0))
                    {
                        canDoReturn = true;
                    }
                }
                if (model.ReturnProductionItems != null && model.ReturnProductionItems.Count > 0)
                {
                    if (model.ReturnProductionItems.Any(x => x.Qty > 0))
                    {
                        canDoReturn = true;
                    }
                }

                if (canDoReturn)
                {
                    var returnProduction = model.ReturnProduction;
                    if (returnProduction.Id == 0)
                    {
                        returnProduction = await _returnProductionManipulations.Add(returnProduction);
                    }
                    else
                    {
                        //update the return production record
                        var existingObj = await _returnProductionManipulations.GetSingle(x => x.Id == returnProduction.Id);
                        if (existingObj != null)
                        {
                            existingObj.Date = returnProduction.Date;
                            returnProduction = await _returnProductionManipulations.Update(existingObj, new Dictionary<string, object>());
                        }
                    }
                    productionWrapper.ReturnProduction = returnProduction;
                    productionWrapper.ReturnProductionItems = new List<ReturnProductionItem>();
                    productionWrapper.TakeProductionItems = new List<ReturnProductionItem>();

                    var allLocations = await locationManipulations.GetAll();
                    #region ReturnItems
                    //handle all return items
                    if (model.ReturnProductionItems != null && model.ReturnProductionItems.Count > 0)
                    {
                        productionWrapper = await ManageReturnAndTakeOutProductAsync(model.ReturnProductionItems, returnProduction, productionWrapper, model.ReturnProduction.Order_Id, 2);
                    }
                    #endregion ReturnItems

                    #region TakeItems
                    //handle all return items
                    if (model.TakeProductionItems != null && model.TakeProductionItems.Count > 0)
                    {
                        productionWrapper = await ManageReturnAndTakeOutProductAsync(model.TakeProductionItems, returnProduction, productionWrapper, model.ReturnProduction.Order_Id, 1);
                    }

                    #endregion TakeItems

                    //Add history
                    ReturnProductionHistory history = new ReturnProductionHistory();
                    history.Order_Id = productionWrapper.ReturnProduction.Order_Id;
                    history.Product_Production_Id = productionWrapper.ReturnProduction.Product_Production_Id;
                    history.Date_On = productionWrapper.ReturnProduction.Date;
                    history.Created_On = DateTime.Now;
                    history.Content = JsonConvert.SerializeObject(productionWrapper);
                    await returnProductionHistoryManipulations.Add(history);
                }

            }

            return productionWrapper;
        }

        #region PrivateMethod
        private async Task<ReturnProductionWrapper> ManageReturnAndTakeOutProductAsync(List<ReturnProductionItem> orderItems, ReturnProduction returnProduction,
            ReturnProductionWrapper productionWrapper, int transactionId, int type)
        {
            var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>();
            var allWarehouses = await _warehouseManipulations.GetAll();
            var allWorkflows = await _productWorkFlowRepository.GetAll();

            foreach (var item in orderItems)
            {
                if (item.Product_Id != 0 && item.Qty != null && item.Qty != 0)
                {
                    bool stockAdjusted = false;
                    decimal stockPrevoiusQty = 0;
                    decimal qtyChange = 0;
                    decimal stockAfterQty = 0;

                    item.ReturnProduction_Id = returnProduction.Id;
                    item.Section = type == 1 ? Constants.RETURN_PRODUCTION_SECTION_TAKE : Constants.RETURN_PRODUCTION_SECTION_RETURN;

                    // warehouse received order

                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                    if (productObj != null) 
                    {
                        if (type == Constants.RETURN_PRODUCTION_SECTION_TAKE_ID)
                        {
                            //need to remove the stock according to FIFO
                            decimal qty = item.Qty ?? 0;
                            decimal qtyToAdjust = qty * -1;
                            await downAdjustStocksAccordingToFIFOAsync(productObj, item, allWorkflows.ToList(), qtyToAdjust);
                        }
                        else if (type == Constants.RETURN_PRODUCTION_SECTION_RETURN_ID)
                        {
                            //add returned product as a new recorder record since it is qty will be in positive
                            WarehouseReceivedOrder receivedOrder = new WarehouseReceivedOrder();
                            receivedOrder.LocationId = item.LocationId ?? 0;
                            receivedOrder.ProductId = item.Product_Id;
                            receivedOrder.WarehouseId = item.WarehouseId ?? 0;
                            receivedOrder.BatchNumber = item.BatchNumber;
                            receivedOrder.ReceivedOn = DateTime.Now;

                            receivedOrder.ReceivedQty = item.Qty ?? 0;
                            receivedOrder.OrderItemId = item.Id;//returnproductionorderitem id
                            receivedOrder.IsFromProductionOrder = true;
                            receivedOrder.BatchNumber = item.BatchNumber;
                            receivedOrder.CostPrice = productObj.CostPrice;
                            receivedOrder.CostPriceNOK = productObj.CostPrice;
                            receivedOrder.Discounted = productObj.CostPrice;
                            receivedOrder.DiscountedNOK = productObj.CostPrice;
                            await _receivedOrdersManipulations.Add(receivedOrder);
                        }

                        // Adjust directly to Stock Table
                        var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == item.Product_Id
                            && x.LocationId == item.LocationId
                            && x.WarehouseId == item.WarehouseId);

                        if (stockObj == null)
                        {
                            Stock stock = new Stock();
                            stock.OnStock = item.Qty ?? 0;
                            stock.ProductId = item.Product_Id;
                            stock.WarehouseId = item.WarehouseId ?? 0;
                            stock.LocationId = item.LocationId ?? 0;
                            await _stockManipulations.Add(stock);

                            qtyChange = item.Qty ?? 0;
                            stockAfterQty = stock.OnStock;
                            stockPrevoiusQty = 0;
                            stockAdjusted = true;
                        }
                        else
                        {
                            stockPrevoiusQty = stockObj.OnStock;
                            if (type == Constants.RETURN_PRODUCTION_SECTION_TAKE_ID) stockObj.OnStock = stockObj.OnStock - (item.Qty ?? 0);
                            else stockObj.OnStock = stockObj.OnStock + (item.Qty ?? 0);
                            await _stockManipulations.Update(stockObj, new Dictionary<string, object>());

                            qtyChange = item.Qty ?? 0;
                            stockAfterQty = stockObj.OnStock;
                            stockAdjusted = true;
                        }

                        //calcualte total stock of product
                        await calculateTotalStockOfProductAsync(productObj);

                        //need to add product stock history
                        await updateProductStockHistoryAsync(item, productObj);
                    }
                    if (item.Id == 0)
                    {
                        //add return production item
                        var newItem = await _returnProductionItemManipulations.Add(item);
                        if (type == Constants.RETURN_PRODUCTION_SECTION_TAKE_ID)
                        {
                            productionWrapper.TakeProductionItems.Add(newItem);
                        }
                        else
                        {
                            productionWrapper.ReturnProductionItems.Add(newItem);
                        }

                    }
                    else
                    {
                        //this is already existing one, so validate the qty and adjust stock
                        var existingItem = await _returnProductionItemManipulations.GetSingle(x => x.Id == item.Id);
                        if (existingItem != null)
                        {

                            //update item
                            existingItem.Qty = item.Qty;
                            existingItem.Product_Id = item.Product_Id;
                            existingItem.Comments = item.Comments;
                            existingItem.Section = type == Constants.RETURN_PRODUCTION_SECTION_TAKE_ID ? Constants.RETURN_PRODUCTION_SECTION_TAKE : Constants.RETURN_PRODUCTION_SECTION_RETURN;
                            existingItem.LocationId = item.LocationId;
                            existingItem.WarehouseId = item.WarehouseId;
                            var updateItem = await _returnProductionItemManipulations.Update(existingItem, new Dictionary<string, object>());
                            if (type == 1)
                            {
                                productionWrapper.TakeProductionItems.Add(updateItem);
                            }
                            else
                            {
                                productionWrapper.ReturnProductionItems.Add(updateItem);
                            }
                        }
                    }

                    //add stock history
                    if (stockAdjusted)
                    {
                        decimal productWeight = 0;
                        var currentProductObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (currentProductObj != null)
                        {
                            productWeight = currentProductObj.Weight ?? 0;
                        }
                        var transactionType = type == Constants.RETURN_PRODUCTION_SECTION_TAKE_ID ? Constants.RETURN_PRODUCTION_SECTION_TAKE : Constants.RETURN_PRODUCTION_SECTION_RETURN;
                        await AddReturnStockHistoryAsync(item.Product_Id, productWeight, qtyChange, stockAfterQty, stockPrevoiusQty, transactionType, transactionId);
                    }
                }
            }
            return productionWrapper;
        }

        private async Task calculateTotalStockOfProductAsync(DTO_ProductSimplifiedManageReturnAndTakeOut productObj)
        {
            var products = await _stockManipulations.GetMultiple(x => x.ProductId == productObj.Id);
            if (products != null)
            {
                if (productObj != null)
                {
                    var getProductObj = await _productManipulations.GetSingle(x => x.Id == productObj.Id);
                    if (getProductObj != null)
                    {
                        getProductObj.Available = products.Sum(x => x.OnStock);
                        await _productManipulations.Update(getProductObj);
                    }
                }
            }
        }

        private async Task downAdjustStocksAccordingToFIFOAsync(DTO_ProductSimplifiedManageReturnAndTakeOut productObj, ReturnProductionItem item, List<ProductWorkFlow> allWorkflows, decimal qtyToAdjust)
        {
            WarehouseReceivedOrder getExistingItem = null;

            var getWorkFlow = allWorkflows.Find(x => x.Id == productObj.Workflow_Id);
            if (productObj != null && productObj.BatchRequired)
            {
                var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
                                                            && x.LocationId == item.LocationId && x.BatchNumber != null
                                                            && x.BatchNumber == item.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                getExistingItem = list.ToList().OrderBy(x => x.ReceivedOn).FirstOrDefault();
            }
            else if (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN))
            {
                var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId
                                                        && x.ProductId == item.Product_Id &&
                                                        x.LocationId == item.LocationId && x.BatchNumber != null
                                                        && x.BatchNumber == item.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                getExistingItem = list.ToList().OrderBy(x => x.ReceivedOn).FirstOrDefault();
            }
            else
            {
                var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
                                                            && x.LocationId == item.LocationId && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                getExistingItem = list.ToList().OrderBy(x => x.ReceivedOn).FirstOrDefault();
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
                    //calculate qty picked
                    decimal qtyPicked = getExistingItem.ReceivedQty + adjustedQty;

                    getExistingItem.AdjustedQty = getExistingItem.ReceivedQty * -1;
                    await _receivedOrdersManipulations.Update(getExistingItem);

                    await downAdjustStocksAccordingToFIFOAsync(productObj, item, allWorkflows, qtyAfterAdjustment);
                }
            }
        }

        private async Task AddReturnStockHistoryAsync(int productId, decimal weight, decimal qtyChange, decimal stockAfterQty, decimal stockPrevoiusQty, string transaction, int transaction_id)
        {
            DateTime date = DateTime.Now;
            ProductionStockHistory history = new ProductionStockHistory();
            history.Date = date;
            history.Product_Id = productId;
            history.Qty_Change = qtyChange;
            history.Stock_After = stockAfterQty;
            history.Stock_Before = stockPrevoiusQty;
            history.Transaction_Type = transaction;// Constants.STOCK_TRANSACTION_TYPE_RETURNED;
            history.Weight = weight;
            history.Transaction_Ref_Id = transaction_id;
            await _productionStockHistoryManipulations.Add(history);
        }

        private async Task updateProductStockHistoryAsync(ReturnProductionItem orderItem, DTO_ProductSimplifiedManageReturnAndTakeOut productObj)
        {
            var returnProductionItems = await _returnProductionManipulations.GetAll();
            ProductStockHistory stock = new ProductStockHistory();
            var returnProduction = returnProductionItems.FirstOrDefault(x => x.Id == orderItem.ReturnProduction_Id);
            if (returnProduction != null)
            {
                stock.OrderId = returnProduction.Order_Id;
            }
            stock.ProductId = orderItem.Product_Id;
            stock.WarehouseId = orderItem.WarehouseId ?? 0;
            stock.LocationId = orderItem.LocationId ?? 0;
            stock.BatchNumber = orderItem.BatchNumber;

            if (orderItem.Section == Constants.RETURN_PRODUCTION_SECTION_TAKE)
            {
                stock.Qty = -(orderItem.Qty ?? 0);
            }
            else
            {
                stock.Qty = orderItem.Qty ?? 0;
            }

            stock.Date = DateTime.Now;
            stock.Type = Constants.PRODUCTION;

            stock.OrderItemId = orderItem.Id;

            if (orderItem.LocationId != null)
            {
                var locationId = orderItem.LocationId ?? 0;
                var locationObj = await _wareHouseLocationManipulations.GetById(locationId);
                if (locationObj != null)
                {
                    stock.LocationName = locationObj.Name;
                }
            }

            if (productObj != null)
            {
                stock.CostPrice = productObj.CostPrice;
                stock.CostPriceNOK = productObj.CostPrice;
                stock.Discounted = productObj.CostPrice;
                stock.DiscountedNOK = productObj.CostPrice;
            }
            await _productStockHistoryManipulations.Add(stock);
        }

        #endregion

    }
}
