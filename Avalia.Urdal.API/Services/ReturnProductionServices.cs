using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using System.Linq;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.BLL.Models;

namespace Avalia.Urdal.API.Services
{
    public class ReturnProductionServices : IReturnProductionServices
    {
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<ProductionStockHistory> _productionStockHistoryManipulations;
        private readonly IDBRepository<ReturnProduction> _returnProductionManipulations;
        private readonly IDBRepository<ReturnProductionItem> _returnProductionItemManipulations;
        private readonly IDBRepository<ProductWorkFlow> _productWorkFlowRepository;
        private readonly IDBRepository<ProductStockHistory> _productStockHistoryManipulations;
        private readonly IDBRepository<WarehouseLocation> _wareHouseLocationManipulations;
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IAuthServices _authServices;
        
        public ReturnProductionServices(IDBRepository<Product> productManipulations,
                                        IDBRepository<Stock> stockManipulations,
                                        IDBRepository<ProductionStockHistory> productionStockHistoryManipulations,
                                        IDBRepository<ReturnProduction> returnProductionManipulations,
                                        IDBRepository<ReturnProductionItem> returnProductionItemManipulations,
                                        IDBRepository<ProductWorkFlow> productWorkFlowRepository,
                                        IDBRepository<ProductStockHistory> productStockHistoryManipulations,
                                        IDBRepository<WarehouseLocation> wareHouseLocationManipulations,
                                        IDBRepository<Warehouse> warehouseManipulations,
                                        IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
                                        IAuthServices authServices)
        {
            _productManipulations = productManipulations;
            _stockManipulations = stockManipulations;
            _productionStockHistoryManipulations = productionStockHistoryManipulations;
            _returnProductionManipulations = returnProductionManipulations;
            _returnProductionItemManipulations = returnProductionItemManipulations;
            _productWorkFlowRepository = productWorkFlowRepository;
            _productStockHistoryManipulations = productStockHistoryManipulations;
            _wareHouseLocationManipulations = wareHouseLocationManipulations;
            _warehouseManipulations = warehouseManipulations;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _authServices = authServices;
        }

        public async Task<bool> UseProductionProduct(ProductionProductUsage productionProduct, int transactionId)
        {
            if (productionProduct.ProductId != 0 && productionProduct.Qty != null && productionProduct.Qty != 0)
            {
                var allproducts = await _productManipulations.GetMultipleWithProjection<DTO_ProductSimplifiedManageReturnAndTakeOut>(x => x.Id == productionProduct.ProductId);
                var allWarehouses = await _warehouseManipulations.GetAll();
                var allWorkflows = await _productWorkFlowRepository.GetAll();

                bool stockAdjusted = false;
                decimal stockPrevoiusQty = 0;
                decimal qtyChange = 0;
                decimal stockAfterQty = 0;
                var productObj = allproducts.FirstOrDefault(x => x.Id == productionProduct.ProductId);
                if (productObj != null && productObj.StockItem == true)
                {

                    //need to remove the stock according to FIFO
                    decimal qty = productionProduct.Qty ?? 0;
                    decimal qtyToAdjust = qty * -1;
                    await downAdjustStocksAccordingToFIFOAsyncForProductionProductUsage(productObj, productionProduct, allWorkflows.ToList(), qtyToAdjust);

                    // Adjust directly to Stock Table
                    var stockObj = await _stockManipulations.GetSingle(x => x.ProductId == productionProduct.ProductId
                        && x.LocationId == productionProduct.LocationId
                        && x.WarehouseId == productionProduct.WarehouseId);

                    if (stockObj == null)
                    {
                        Stock stock = new Stock();
                        stock.OnStock = productionProduct.Qty ?? 0;
                        stock.ProductId = productionProduct.ProductId;
                        stock.WarehouseId = productionProduct.WarehouseId ?? 0;
                        stock.LocationId = productionProduct.LocationId ?? 0;
                        await _stockManipulations.Add(stock);

                        qtyChange = productionProduct.Qty ?? 0;
                        stockAfterQty = stock.OnStock;
                        stockPrevoiusQty = 0;
                        stockAdjusted = true;
                    }
                    else
                    {
                        stockPrevoiusQty = stockObj.OnStock;
                        stockObj.OnStock = stockObj.OnStock - (productionProduct.Qty ?? 0);
                        await _stockManipulations.Update(stockObj, new Dictionary<string, object>());

                        qtyChange = productionProduct.Qty ?? 0;
                        stockAfterQty = stockObj.OnStock;
                        stockAdjusted = true;
                    }

                    //add stock history
                    if (stockAdjusted)
                    {
                        decimal productWeight = productObj.Weight ?? 0;
                        var transactionType = Constants.RETURN_PRODUCTION_SECTION_TAKE; // STOCK_TRANSACTION_TYPE_TAKEN
                        await AddReturnStockHistoryAsync(productionProduct.ProductId, productWeight, qtyChange, stockAfterQty, stockPrevoiusQty, transactionType, transactionId);
                    }
                }

            }

            return true;
        }

        public async Task<ReturnProductionWrapper> ManageReturnAndTakeOutProductAsync(List<ReturnProductionItem> orderItems, ReturnProduction returnProduction,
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
                    if (productObj != null && productObj.StockItem == true)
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
                            receivedOrder.ReceivedBy = _authServices.GetUserId();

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
            else if (getWorkFlow != null && getWorkFlow.Is_Generate_WIN == true)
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

        private async Task downAdjustStocksAccordingToFIFOAsyncForProductionProductUsage(DTO_ProductSimplifiedManageReturnAndTakeOut productObj, ProductionProductUsage item, List<ProductWorkFlow> allWorkflows, decimal qtyToAdjust)
        {
            WarehouseReceivedOrder getExistingItem = null;

            //var getWorkFlow = allWorkflows.Find(x => x.Id == productObj.Workflow_Id);
            //if (productObj != null && productObj.BatchRequired)
            //{
            //    var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.Product_Id
            //                                                && x.LocationId == item.LocationId && x.BatchNumber != null
            //                                                && x.BatchNumber == item.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
            //    getExistingItem = list.ToList().OrderBy(x => x.ReceivedOn).FirstOrDefault();
            //}
            //else if (getWorkFlow != null && getWorkFlow.Is_Generate_WIN == true)
            //{
            //    var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId
            //                                            && x.ProductId == item.Product_Id &&
            //                                            x.LocationId == item.LocationId && x.BatchNumber != null
            //                                            && x.BatchNumber == item.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
            //    getExistingItem = list.ToList().OrderBy(x => x.ReceivedOn).FirstOrDefault();
            //}
            //else
            {
                var list = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == item.WarehouseId && x.ProductId == item.ProductId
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

                    await downAdjustStocksAccordingToFIFOAsyncForProductionProductUsage(productObj, item, allWorkflows, qtyAfterAdjustment);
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
            stock.ReceivedDate = DateTime.Now;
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
    }
}
