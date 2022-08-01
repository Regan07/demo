using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class CCSheetServices : ICCSheetServices
    {
        private readonly IDBRepository<CCSheet> _cCSheetManipulations;
        private readonly IDBRepository<CCSheetItem> _cCSheetItemManipulations;
        private readonly IDBRepository<Stock> _stockManipulations;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrdersManipulations;
        private readonly IDBRepository<Warehouse> _warehouseManipulations;
        private readonly IDBRepository<WarehouseLocation> _warehouseLocationManipulations;
        private readonly IDBRepository<Product> _productManipulations;
        private readonly IDBRepository<ProductUnit> _productUnitManipulations;
        private readonly IDBRepository<User> _userManipulations;
        private readonly IAuthServices _authServices;

        public CCSheetServices(IDBRepository<CCSheet> cCSheetManipulations,
            IDBRepository<CCSheetItem> cCSheetItemManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<Warehouse> warehouseManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<ProductUnit> productUnitManipulations,
            IDBRepository<User> userManipulations,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IAuthServices authServices)
        {
            _cCSheetManipulations = cCSheetManipulations;
            _cCSheetItemManipulations = cCSheetItemManipulations;
            _stockManipulations = stockManipulations;
            _warehouseManipulations = warehouseManipulations;
            _warehouseLocationManipulations = warehouseLocationManipulations;
            _productManipulations = productManipulations;
            _productUnitManipulations = productUnitManipulations;
            _userManipulations = userManipulations;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _authServices = authServices;
        }

        public CCSheet CreateCCSheet(CCSheet sheet)
        {
            sheet.CreatedOn = DateTime.Now;
            sheet.ModifiedOn = DateTime.Now;
            sheet.ModifiedBy = _authServices.GetUserId();
            sheet.Status = Constants.CCSHEET_STATE_ON_GOING;

            var newObj = _cCSheetManipulations.Add(sheet);
            //copy all stock items
            CreateAllCCItems(newObj);
            return newObj;
        }

        public List<CCSheetListModel> GetCCSheetsList()
        {
            List<CCSheetListModel> result = new List<CCSheetListModel>();

            var allSheets = _cCSheetManipulations.GetAll();
            var allSheetItems = _cCSheetItemManipulations.GetAll();
            var warehouses = _warehouseManipulations.GetAll();
            foreach (var item in allSheets)
            {
                CCSheetListModel listModel = new CCSheetListModel();
                listModel.Id = item.Id;
                listModel.Comments = item.Comments;
                listModel.CreatedOn = item.CreatedOn;
                listModel.EditCount = item.EditCount;
                listModel.HavingConflict = item.HavingConflict;
                listModel.ModifiedOn = item.ModifiedOn;
                listModel.Status = item.Status;
                listModel.WarehouseId = item.WarehouseId;
                var currentSheetItems = allSheetItems.Where(x => x.CCSheetId == item.Id);
                if (currentSheetItems != null)
                {
                    var totalOfStock = currentSheetItems.Sum(x => (x.SalesPrice ?? 0) * x.OnStock);
                    listModel.Total = Math.Round(totalOfStock, 2);
                    var totalOfCounted = currentSheetItems.Sum(x => x.SalesPrice * x.Counted ?? 0);
                    listModel.Difference = Math.Round(totalOfCounted - totalOfStock, 2);
                    listModel.Total_Counted = totalOfCounted;
                }

                //warehouse
                var warehouseObj = warehouses.FirstOrDefault(x => x.Id == item.WarehouseId);
                if (warehouseObj != null)
                {
                    listModel.WarehouseName = warehouseObj.Name;
                }
                result.Add(listModel);
            }
            return result;
        }

        public CCSheetWrapper GetSheetStocks(int sheetId)
        {
            CCSheetWrapper wrapper = new CCSheetWrapper();
            var sheetObj = _cCSheetManipulations.GetSingle(x => x.Id == sheetId);
            if (sheetObj != null)
            {
                wrapper.Id = sheetObj.Id;
                wrapper.Date = sheetObj.CreatedOn;
                wrapper.EditCount = sheetObj.EditCount;
                wrapper.Status = sheetObj.Status;
                wrapper.WarehouseId = sheetObj.WarehouseId;
                wrapper.HavingConflict = sheetObj.HavingConflict ?? false;
                wrapper.Comments = sheetObj.Comments;

                if (sheetObj.ModifiedBy != null)
                {
                    wrapper.ModifiedBy = _userManipulations.GetSingle(x => x.Id == sheetObj.ModifiedBy);
                }

                var warehouseObj = _warehouseManipulations.GetSingle(x => x.Id == sheetObj.WarehouseId);
                if (warehouseObj != null)
                {
                    wrapper.WarehouseName = warehouseObj.Name;
                }

                wrapper.Stocks = new List<CCSheetItemModel>();

                var allLocations = _warehouseLocationManipulations.GetAll();

                var allStocks = _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheetObj.Id);
                var allProducts = _productManipulations.GetAll();
                var allProductUnits = _productUnitManipulations.GetAll();

                bool havingConflict = false;
                foreach (var item in allStocks)
                {
                    if (item.OnStock != item.Counted)
                    {
                        havingConflict = true;
                        //break;
                    }
                    CCSheetItemModel stock = new CCSheetItemModel();
                    stock.Id = item.Id;
                    stock.LocationId = item.LocationId;
                    var locationObj = allLocations.FirstOrDefault(x => x.Id == item.LocationId);
                    if (locationObj != null)
                    {
                        stock.LocationName = locationObj.Name;
                    }

                    stock.BatchNumber = item.BatchNumber;
                    stock.OnStock = item.OnStock;
                    stock.Counted = item.Counted;



                    stock.ProductId = item.ProductId;
                    stock.SalesPrice = item.SalesPrice;

                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    if (productObj != null)
                    {
                        // stock.BarCode = productObj.BarCode;
                        stock.ProductName = productObj.Name;
                        stock.ProductNumber = productObj.Number;
                        stock.ProductHasBatch = productObj.BatchRequired;

                        var productUnitObj = allProductUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                        if (productUnitObj != null)
                        {
                            stock.ProductUnit = productUnitObj.Name;
                        }
                    }
                    wrapper.Stocks.Add(stock);
                }

                //check for having conflict
                if (havingConflict && !wrapper.HavingConflict)
                {
                    sheetObj.HavingConflict = true;
                    _cCSheetManipulations.Update(sheetObj);

                    wrapper.HavingConflict = true;
                }
                wrapper.Stocks = wrapper.Stocks.OrderBy(x => x.LocationName).ThenBy(x => x.ProductNumber).ToList();
            }
            return wrapper;
        }

        public bool SaveCCSheet(CCSheetSaveModel model, string status, bool increaseEditCount)
        {
            var sheetObj = _cCSheetManipulations.GetSingle(x => x.Id == model.SheetId);
            if (sheetObj != null && model != null && model.Stocks != null)
            {
                sheetObj.Status = status;
                sheetObj.HavingConflict = false;
                var allProducts = _productManipulations.GetAll();
                foreach (var item in model.Stocks)
                {
                    if (item.OnStock.Equals(null)) item.OnStock = 0;
                    if (item.ProductId != 0 && item.LocationId != 0)
                    {
                        item.CCSheetId = sheetObj.Id;
                        if (item.OnStock != item.Counted)
                        {
                            sheetObj.HavingConflict = true;
                        }
                        if (item.Id == 0)
                        {
                            var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                            if (productObj != null)
                            {
                                item.SalesPrice = productObj.CostPrice;
                            }

                            _cCSheetItemManipulations.Add(item);
                        }
                        else
                        {
                            _cCSheetItemManipulations.Update(item, new Dictionary<string, object>());
                        }
                    }
                }

                if (increaseEditCount)
                {
                    sheetObj.EditCount++;
                }
                if (sheetObj.EditCount == 1)
                {
                    sheetObj.Status = Constants.CCSHEET_STATE_COUNTED;
                }
                else if (sheetObj.EditCount == 2)
                {
                    sheetObj.Status = Constants.CCSHEET_STATE_COMPLETED;
                }
                sheetObj.ModifiedOn = DateTime.Now;
                _cCSheetManipulations.Update(sheetObj, new Dictionary<string, object>());
            }
            return true;
        }

        public CCSheetItem AddNew(CCSheetItem item)
        {
            var sheetObj = _cCSheetManipulations.GetSingle(x => x.Id == item.CCSheetId);
            if (sheetObj != null && item.ProductId != 0 && item.LocationId != 0)
            {
                var productObj = _productManipulations.GetSingle(x => x.Id == item.ProductId);
                if (productObj != null)
                {
                    item.SalesPrice = productObj.CostPrice;
                }
                var newItem = _cCSheetItemManipulations.Add(item);
                return newItem;
            }

            return null;
        }
        public List<CCSheetListModel> GetAvailableSheetForPWA()
        {
            List<CCSheetListModel> result = new List<CCSheetListModel>();
            var getCCSheets = _cCSheetManipulations.GetAll().ToList();
            var getAllSheetItems = _cCSheetItemManipulations.GetAll();
            var getWarehouses = _warehouseManipulations.GetAll();
            if (getCCSheets != null)
            {
                for (int i = 0; i < getCCSheets.Count; i++)
                {
                    decimal getAllCountedCount = 0;
                    decimal getAllCountOnWarehouse = 0;
                    CCSheetListModel listModel = new CCSheetListModel();
                    var sheetItems = getAllSheetItems.FindAll(x => x.CCSheetId == getCCSheets[i].Id);
                    getAllCountedCount = sheetItems.FindAll(x => x.Counted != null).Count();

                    if (sheetItems != null)
                    {
                        getAllCountOnWarehouse = sheetItems.FindAll(x => x.OnStock > 0).Count();
                    }

                    // get warehouse name
                    var warehouseObj = getWarehouses.FirstOrDefault(x => x.Id == getCCSheets[i].WarehouseId);
                    if (warehouseObj != null)
                    {
                        listModel.WarehouseName = warehouseObj.Name;
                    }
                    listModel.CreatedOn = getCCSheets[i].CreatedOn;
                    if (getAllCountOnWarehouse != 0)
                    {
                        listModel.Counted = Math.Round((getAllCountedCount / getAllCountOnWarehouse) * 100);
                    }
                    else
                    {
                        listModel.Counted = 0;
                    }

                    listModel.Id = getCCSheets[i].Id;
                    listModel.WarehouseId = getCCSheets[i].WarehouseId;
                    listModel.Comments = getCCSheets[i].Comments;
                    listModel.EditCount = getCCSheets[i].EditCount;
                    listModel.HavingConflict = getCCSheets[i].HavingConflict;
                    listModel.ModifiedOn = getCCSheets[i].ModifiedOn;
                    listModel.Status = getCCSheets[i].Status;
                    result.Add(listModel);
                }
            }
            return result;
        }

        #region Private_Methods

        private void CreateAllCCItems(CCSheet sheet)
        {
            var allStocks = _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId && (x.ReceivedQty + x.AdjustedQty ?? 0) > 0);
            var allProducts = _productManipulations.GetAll();
            var allCCSheetItems = _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheet.Id);

            if (allStocks != null && allStocks.Any(x => x.BatchNumber == string.Empty))
            {
                var stocksWithEmptyBatchNumber = allStocks.Where(x => x.BatchNumber == string.Empty);
                foreach (var item in stocksWithEmptyBatchNumber)
                {
                    item.BatchNumber = null;
                }
            }

            var groupedList = allStocks.GroupBy(x => new { x.ProductId, x.LocationId, x.BatchNumber });
            foreach (var item in groupedList)
            {
                float costValue = 0;
                float productStock = 0;
                foreach (var currentReceivedItem in item)
                {
                    float receivedQties = currentReceivedItem.ReceivedQty;
                    float adjustedQties = currentReceivedItem.AdjustedQty != null ? (float)currentReceivedItem.AdjustedQty : 0;
                    var stock = receivedQties + adjustedQties;
                    if (stock > 0)
                    {
                        float costPrice = currentReceivedItem.CostPriceNOK ?? 0; // getProduct.CostPrice ?? 0;//for updating on live //  
                        costValue = costValue + (stock * costPrice);
                        productStock = productStock + stock;
                    }
                }
                if(productStock > 0)
                {
                    CCSheetItem sheetItem = new CCSheetItem();
                    sheetItem.CCSheetId = sheet.Id;
                    sheetItem.LocationId = item.Key.LocationId;
                    sheetItem.OnStock = productStock;
                    sheetItem.ProductId = item.Key.ProductId;
                    sheetItem.BatchNumber = item.Key.BatchNumber;
                    sheetItem.Counted = null;

                    sheetItem.SalesPrice = (float)Math.Round(costValue / (productStock == 0 ? 1 : productStock), 2);

                    var newItem = _cCSheetItemManipulations.Add(sheetItem);
                    allCCSheetItems.Add(newItem);
                }
            }

            //for (int i = 0; i < allStocks.Count; i++)
            //{
            //    var getProduct = allProducts.Find(x => x.Id == allStocks[i].ProductId);
            //    if(getProduct != null)
            //    {
            //        var getByLocation = new CCSheetItem();
            //        if (getProduct.BatchRequired)
            //        {
            //            getByLocation = allCCSheetItems.FirstOrDefault(x => x.ProductId == allStocks[i].ProductId && x.BatchNumber == allStocks[i].BatchNumber && x.LocationId == allStocks[i].LocationId);
            //        }
            //        else
            //        {
            //            getByLocation = allCCSheetItems.FirstOrDefault(x => x.ProductId == allStocks[i].ProductId && x.LocationId == allStocks[i].LocationId);
            //        }
            //        var onStock = (allStocks[i].ReceivedQty + allStocks[i].AdjustedQty ?? 0);
            //        if (getByLocation != null)
            //        {
            //            getByLocation.OnStock += onStock;
            //            var exsItem = _cCSheetItemManipulations.Update(getByLocation);
            //            var getIndex = allCCSheetItems.FindIndex(x => x.Id == exsItem.Id);
            //            if (getIndex != -1)
            //            {
            //                allCCSheetItems[getIndex] = exsItem;
            //            }
            //        }
            //        else if (onStock != 0)
            //        {
            //            CCSheetItem sheetItem = new CCSheetItem();
            //            sheetItem.CCSheetId = sheet.Id;
            //            sheetItem.LocationId = allStocks[i].LocationId;
            //            sheetItem.OnStock = onStock;
            //            sheetItem.ProductId = allStocks[i].ProductId;
            //            sheetItem.BatchNumber = allStocks[i].BatchNumber;
            //            sheetItem.Counted = null;

            //            var productObj = allProducts.FirstOrDefault(x => x.Id == sheetItem.ProductId);
            //            if (productObj != null)
            //            {
            //                sheetItem.SalesPrice = productObj.CostPrice ?? 0;
            //            }
            //            var newItem = _cCSheetItemManipulations.Add(sheetItem);
            //            allCCSheetItems.Add(newItem);
            //        }
            //    }
            //}
        }
        #endregion
    }
}
