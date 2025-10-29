using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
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
        private readonly IDBRepository<ProductGroup> _productGroupRepo;
        private readonly IDBRepository<ProductWorkFlow> _workFlowManipulations;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepo;
        private readonly IDBRepository<ProductWarehouseLocation> _productWarehouseLocationRepo;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IWarehouseServices _warehouseServices;
        private readonly IFIFOCostCalculationServices _fifoCostCalculationServices;
        private readonly IDBRepository<ProductStockHistory> _stockHistoryManipulations;
        private readonly IDBRepository<CCSheetCountHistory> _ccSheetCountHistoryRepository;

        public CCSheetServices(IDBRepository<CCSheet> cCSheetManipulations,
            IDBRepository<CCSheetItem> cCSheetItemManipulations,
            IDBRepository<Stock> stockManipulations,
            IDBRepository<Warehouse> warehouseManipulations,
            IDBRepository<WarehouseLocation> warehouseLocationManipulations,
            IDBRepository<Product> productManipulations,
            IDBRepository<ProductUnit> productUnitManipulations,
            IDBRepository<User> userManipulations,
            IDBRepository<ProductGroup> productGroupRepo,
            IDBRepository<WarehouseReceivedOrder> receivedOrdersManipulations,
            IDBRepository<ProductWorkFlow> workFlowManipulations,
            IDBRepository<SystemConfiguration> systemConfigRepo,
            IDBRepository<ProductWarehouseLocation> productWarehouseLocationRepo,
            IDBRepository<ProductStockHistory> stockHistoryManipulations,
            IDBProcedureRepository dBProcedureRepository,
            IAuthServices authServices,
            IFIFOCostCalculationServices fifoCostCalculationServices,
            IWarehouseServices warehouseServices,
            IDBRepository<CCSheetCountHistory> ccSheetCountHistoryRepository)
        {
            _cCSheetManipulations = cCSheetManipulations;
            _cCSheetItemManipulations = cCSheetItemManipulations;
            _stockManipulations = stockManipulations;
            _warehouseManipulations = warehouseManipulations;
            _warehouseLocationManipulations = warehouseLocationManipulations;
            _productManipulations = productManipulations;
            _productUnitManipulations = productUnitManipulations;
            _userManipulations = userManipulations;
            _productGroupRepo = productGroupRepo;
            _receivedOrdersManipulations = receivedOrdersManipulations;
            _workFlowManipulations = workFlowManipulations;
            _systemConfigRepo = systemConfigRepo;
            _dBProcedureRepository = dBProcedureRepository;
            _productWarehouseLocationRepo = productWarehouseLocationRepo;
            _authServices = authServices;
            _warehouseServices = warehouseServices;
            _fifoCostCalculationServices = fifoCostCalculationServices;
            _stockHistoryManipulations = stockHistoryManipulations;
            _ccSheetCountHistoryRepository = ccSheetCountHistoryRepository;
        }

        public async Task<CCSheet> CreateCCSheet(CCSheet sheet)
        {
            sheet.CreatedOn = DateTime.Now;
            sheet.ModifiedOn = DateTime.Now;
            sheet.ModifiedBy = _authServices.GetUserId();
            sheet.Status = Constants.CCSHEET_STATE_ON_GOING;

            if (!string.IsNullOrEmpty(sheet.GroupIds) && string.IsNullOrEmpty(sheet.LocationIds))
            {
                var locationGroups = JsonConvert.DeserializeObject<List<int>>(sheet.GroupIds);
                if (locationGroups != null && locationGroups.Count > 0)
                {
                    var locations = await _warehouseLocationManipulations.GetMultiple(x => x.GroupId != null && locationGroups.Contains((int)x.GroupId) && x.WarehouseId == sheet.WarehouseId);
                    if (locations != null && locations.Any())
                    {
                        var allLocationIds = locations.Select(x => x.Id).ToList();
                        sheet.LocationIds = JsonConvert.SerializeObject(allLocationIds);
                    }
                }
            }

            var newObj = await _cCSheetManipulations.Add(sheet);
            if (newObj.IsQuickCount != true)
            {
                //copy all stock items
                await CreateAllCCItems(newObj);
            }
            return newObj;
        }

        public async Task<List<CCSheetListModel>> GetCCSheetsList()
        {
            List<CCSheetListModel> result = new List<CCSheetListModel>();

            var allSheets = await _cCSheetManipulations.GetAll();
            var allSheetItems = await _cCSheetItemManipulations.GetAll();
            var warehouses = await _warehouseManipulations.GetAll();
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
                    var totalOfStock = currentSheetItems.Sum(x => (x.CostPrice ?? 0) * x.OnStock);
                    listModel.Total = Math.Round(totalOfStock, 2, MidpointRounding.AwayFromZero);
                    var totalOfCounted = currentSheetItems.Sum(x => x.CostPrice * x.Counted ?? 0);
                    listModel.Difference = Math.Round(totalOfCounted - totalOfStock, 2, MidpointRounding.AwayFromZero);
                    listModel.Total_Counted = totalOfCounted;
                }

                // CCSheet type => partial/full/quick
                listModel.Type = Constants.CCSHEET_TYPE_FULL;
                if (item.ProductGroupIds != null)
                {
                    var groups = JsonConvert.DeserializeObject<List<int>>(item.ProductGroupIds);
                    if (groups.Count > 0)
                    {
                        listModel.Type = Constants.CCSHEET_TYPE_PER_PRODUCT_GROUP;
                    }
                }
                if (item.IsQuickCount != null && (bool)item.IsQuickCount)
                {
                    listModel.Type = Constants.CCSHEET_TYPE_QUICK;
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

        public async Task<CCSheetWrapper> GetSheetStocks(int sheetId)
        {
            CCSheetWrapper wrapper = new CCSheetWrapper();
            var allProductGroups = await _productGroupRepo.GetAll();
            var allLocations = await _warehouseLocationManipulations.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
            var allWorkflows = await _workFlowManipulations.GetAll();
            var systemConfig = await _systemConfigRepo.GetSingle(x => x.Id != 0);

            var getAllOrderMaterials = await _dBProcedureRepository.GetOrderOverviewForStockListPage();

            var sheetObj = await _cCSheetManipulations.GetById(sheetId);
            if (sheetObj != null)
            {

                var allStocksFromReceivedOrders = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheetObj.WarehouseId);

                wrapper.Id = sheetObj.Id;
                wrapper.Date = sheetObj.CreatedOn;
                wrapper.EditCount = sheetObj.EditCount;
                wrapper.Status = sheetObj.Status;
                wrapper.WarehouseId = sheetObj.WarehouseId;
                wrapper.HavingConflict = sheetObj.HavingConflict ?? false;
                wrapper.Comments = sheetObj.Comments;
                wrapper.ModifiedOn = sheetObj.ModifiedOn;

                if (sheetObj.ModifiedBy != null)
                {
                    wrapper.ModifiedBy = await _userManipulations.GetById(sheetObj.ModifiedBy ?? 0);
                }

                var warehouseObj = await _warehouseManipulations.GetById(sheetObj.WarehouseId);
                if (warehouseObj != null)
                {
                    wrapper.WarehouseName = warehouseObj.Name;
                }

                wrapper.ProductGroupNames = new List<string>();
                if (sheetObj.ProductGroupIds != null)
                {
                    wrapper.ProductGroupIds = sheetObj.ProductGroupIds;
                    List<string> groupNames = new List<string>();
                    var groups = JsonConvert.DeserializeObject<List<int>>(sheetObj.ProductGroupIds);
                    foreach (var group in groups)
                    {
                        var groupItem = allProductGroups.FirstOrDefault(x => x.Id == group);
                        if (groupItem != null)
                        {
                            groupNames.Add(groupItem.Name);
                        }
                    }
                    wrapper.ProductGroupNames = groupNames;
                }
                if (!string.IsNullOrEmpty(sheetObj.LocationIds))
                {
                    wrapper.LocationIds = sheetObj.LocationIds;
                    List<string> locationNames = new List<string>();
                    var locations = JsonConvert.DeserializeObject<List<int>>(sheetObj.LocationIds);
                    foreach (var location in locations)
                    {
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == location);
                        if (locationObj != null)
                        {
                            locationNames.Add(locationObj.Name);
                        }
                    }
                    wrapper.LocationNames = locationNames;
                }
                // CCSheet type => partial/full/quick
                wrapper.Type = Constants.CCSHEET_TYPE_FULL;
                if (sheetObj.ProductGroupIds != null)
                {
                    var groups = JsonConvert.DeserializeObject<List<int>>(sheetObj.ProductGroupIds);
                    if (groups.Count > 0)
                    {
                        wrapper.Type = Constants.CCSHEET_TYPE_PER_PRODUCT_GROUP;
                    }
                }
                if (sheetObj.IsQuickCount != null && (bool)sheetObj.IsQuickCount)
                {
                    wrapper.Type = Constants.CCSHEET_TYPE_QUICK;
                }

                if (sheetObj.LocationIds != null || sheetObj.GroupIds != null)
                {
                    var locationGroups = new List<int>();
                    var locations = new List<int>();
                    if (sheetObj.GroupIds != null) locationGroups = JsonConvert.DeserializeObject<List<int>>(sheetObj.GroupIds);
                    if (sheetObj.LocationIds != null) locations = JsonConvert.DeserializeObject<List<int>>(sheetObj.LocationIds);
                    if (locationGroups.Count > 0 || locations.Count > 0)
                    {
                        wrapper.Type = Constants.CCSHEET_TYPE_PER_LOCATION;
                    }
                }

                wrapper.Stocks = new List<CCSheetItemModel>();

                var allStocks = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheetObj.Id);
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnitIdAndGroupId>();
                var allProductUnits = await _productUnitManipulations.GetAll();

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

                    //calculate Available
                    decimal actualOnStockValue = 0;
                    var stockItems = allStocksFromReceivedOrders.Where(x => x.ProductId == item.ProductId && x.LocationId == item.LocationId);
                    foreach (var currentReceivedItem in stockItems)
                    {
                        decimal receivedQties = currentReceivedItem.ReceivedQty;
                        decimal adjustedQties = currentReceivedItem.AdjustedQty ?? 0;
                        actualOnStockValue = actualOnStockValue + ( receivedQties + adjustedQties);
                    }
                    var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.Product_Id == item.ProductId && x.LocationId == item.LocationId);
                    // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                    var qty = getCustomerOrderMaterials.Sum(x => (x.Qty ?? 0) - (x.PackedQty ?? 0));
                    stock.Available = actualOnStockValue - qty;

                    stock.ProductId = item.ProductId;
                    stock.SalesPrice = item.CostPrice;

                    var productObj = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                    if (productObj != null)
                    {
                        stock.ProductBarcode = productObj.Barcode;
                        stock.ProductName = productObj.Name;
                        stock.ProductNumber = productObj.Number;
                        stock.ProductCostPrice = productObj.CostPrice ?? 0;

                        var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);

                        if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                        {
                            stock.ProductHasBatch = productObj.BatchRequired || (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN));
                        }
                        else
                        {
                            stock.ProductHasBatch = productObj.BatchRequired;
                        }
                        var productUnitObj = allProductUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                        if (productUnitObj != null)
                        {
                            stock.ProductUnit = productUnitObj.Name;
                        }

                        var productGroupObj = allProductGroups.FirstOrDefault(x => x.Id == productObj.Group_Id);
                        if (productGroupObj != null)
                        {
                            stock.ProductGroupNumber = productGroupObj.Name;
                            stock.ProductGroupName = productGroupObj.Number;
                        }
                    }
                    wrapper.Stocks.Add(stock);
                }

                //check for having conflict
                if (havingConflict && !wrapper.HavingConflict)
                {
                    sheetObj.HavingConflict = true;
                    await _cCSheetManipulations.Update(sheetObj);

                    wrapper.HavingConflict = true;
                }
                wrapper.Stocks = wrapper.Stocks.OrderBy(x => x.LocationName).ThenBy(x => x.ProductNumber).ToList();
            }
            return wrapper;
        }

        public async Task<CCSheetWrapper> GetSheetView(int sheetId)
        {
            CCSheetWrapper wrapper = new CCSheetWrapper();
            var allProductGroups = await _productGroupRepo.GetAll();
            var allLocations = await _warehouseLocationManipulations.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();

            var sheetObj = await _cCSheetManipulations.GetById(sheetId);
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
                    wrapper.ModifiedBy = await _userManipulations.GetById(sheetObj.ModifiedBy ?? 0);
                }

                var warehouseObj = await _warehouseManipulations.GetById(sheetObj.WarehouseId);
                if (warehouseObj != null)
                {
                    wrapper.WarehouseName = warehouseObj.Name;
                }

                wrapper.ProductGroupNames = new List<string>();
                if (sheetObj.ProductGroupIds != null)
                {
                    wrapper.ProductGroupIds = sheetObj.ProductGroupIds;
                    List<string> groupNames = new List<string>();
                    var groups = JsonConvert.DeserializeObject<List<int>>(sheetObj.ProductGroupIds);
                    foreach (var group in groups)
                    {
                        var groupItem = allProductGroups.FirstOrDefault(x => x.Id == group);
                        if (groupItem != null)
                        {
                            groupNames.Add(groupItem.Name);
                        }
                    }
                    wrapper.ProductGroupNames = groupNames;
                }
                if (!string.IsNullOrEmpty(sheetObj.LocationIds))
                {
                    wrapper.LocationIds = sheetObj.LocationIds;
                    List<string> locationNames = new List<string>();
                    var locations = JsonConvert.DeserializeObject<List<int>>(sheetObj.LocationIds);
                    foreach (var location in locations)
                    {
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == location);
                        if (locationObj != null)
                        {
                            locationNames.Add(locationObj.Name);
                        }
                    }
                    wrapper.LocationNames = locationNames;
                }
                // CCSheet type => partial/full/quick
                wrapper.Type = Constants.CCSHEET_TYPE_FULL;
                if (sheetObj.ProductGroupIds != null)
                {
                    var groups = JsonConvert.DeserializeObject<List<int>>(sheetObj.ProductGroupIds);
                    if (groups.Count > 0)
                    {
                        wrapper.Type = Constants.CCSHEET_TYPE_PER_PRODUCT_GROUP;
                    }
                }
                if (sheetObj.IsQuickCount != null && (bool)sheetObj.IsQuickCount)
                {
                    wrapper.Type = Constants.CCSHEET_TYPE_QUICK;
                }

                if (sheetObj.LocationIds != null || sheetObj.GroupIds != null)
                {
                    var locationGroups = new List<int>();
                    var locations = new List<int>();
                    if (sheetObj.GroupIds != null) locationGroups = JsonConvert.DeserializeObject<List<int>>(sheetObj.GroupIds);
                    if (sheetObj.LocationIds != null) locations = JsonConvert.DeserializeObject<List<int>>(sheetObj.LocationIds);
                    if (locationGroups.Count > 0 || locations.Count > 0)
                    {
                        wrapper.Type = Constants.CCSHEET_TYPE_PER_LOCATION;
                    }
                }

                wrapper.Stocks = new List<CCSheetItemModel>();

                var allStocks = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheetObj.Id);
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnitIdAndGroupId>();
                var allProductUnits = await _productUnitManipulations.GetAll();

                bool havingConflict = allStocks.Any(x => x.OnStock != x.Counted);

                //check for having conflict
                if (havingConflict && !wrapper.HavingConflict)
                {
                    sheetObj.HavingConflict = true;
                    await _cCSheetManipulations.Update(sheetObj);

                    wrapper.HavingConflict = true;
                }
            }
            return wrapper;
        }

        public async Task<CCSheetItemViewModel> FindCCSheetItemFromPWA(int sheetId, CCSheetItemsFilter ccsheetItemsFilter)
        {
            if (sheetId != 0 && ccsheetItemsFilter != null)
            {
                var allLocations = await _warehouseLocationManipulations.GetAllWithProjection<DTO_WarehouseLocationSimplifiedModel>();
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithUnitIdAndGroupId>();
                var allWorkflows = await _workFlowManipulations.GetAll();
                var systemConfig = await _systemConfigRepo.GetSingle(x => x.Id != 0);
                var allCCSheetItems = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheetId);
                var allProductUnits = await _productUnitManipulations.GetAll();
                var allProductGroups = await _productGroupRepo.GetAll();

                DTO_ProductSimplifiedModelWithUnitIdAndGroupId productObj;
                if (ccsheetItemsFilter.ProductId > 0)
                {
                    productObj = allProducts.FirstOrDefault(x => x.Id == ccsheetItemsFilter.ProductId);
                } 
                else
                {
                    productObj = allProducts.FirstOrDefault(x => (!string.IsNullOrEmpty(x.Barcode) && x.Barcode.Equals(ccsheetItemsFilter.ProductSearchTerm)) || (!string.IsNullOrEmpty(x.Number) && x.Number.Equals(ccsheetItemsFilter.ProductSearchTerm)));
                }

                CCSheetItemViewModel stock = new CCSheetItemViewModel();
                if (productObj != null)
                {
                    if (productObj.BatchRequired)
                    {
                        var ccsheetItemObj = allCCSheetItems.FirstOrDefault(x => x.ProductId == productObj.Id && x.LocationId == ccsheetItemsFilter.LocationId && x.BatchNumber == ccsheetItemsFilter.BatchNumber);
                        if (ccsheetItemObj != null)
                        {
                            var serializeItem = JsonConvert.SerializeObject(ccsheetItemObj);
                            stock = JsonConvert.DeserializeObject<CCSheetItemViewModel>(serializeItem);
                        }
                    }
                    else
                    {
                        var ccsheetItemObj = allCCSheetItems.FirstOrDefault(x => x.ProductId == productObj.Id && x.LocationId == ccsheetItemsFilter.LocationId);
                        if (ccsheetItemObj != null)
                        {
                            var serializeItem = JsonConvert.SerializeObject(ccsheetItemObj);
                            stock = JsonConvert.DeserializeObject<CCSheetItemViewModel>(serializeItem);
                        }
                    }

                    if (stock != null && stock.Id != 0)
                    {
                        var locationObj = allLocations.FirstOrDefault(x => x.Id == stock.LocationId);
                        if (locationObj != null)
                        {
                            stock.LocationName = locationObj.Name;
                        }
                        stock.SalesPrice = stock.CostPrice;

                        stock.ProductBarcode = productObj.Barcode;
                        stock.ProductName = productObj.Name;
                        stock.ProductNumber = productObj.Number;
                        stock.ProductCostPrice = productObj.CostPrice ?? 0;

                        var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);

                        if (systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule)
                        {
                            stock.ProductHasBatch = productObj.BatchRequired || (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN));
                        }
                        else
                        {
                            stock.ProductHasBatch = productObj.BatchRequired;
                        }
                        var productUnitObj = allProductUnits.FirstOrDefault(x => x.Id == productObj.UnitId);
                        if (productUnitObj != null)
                        {
                            stock.ProductUnit = productUnitObj.Name;
                        }

                        var productGroupObj = allProductGroups.FirstOrDefault(x => x.Id == productObj.Group_Id);
                        if (productGroupObj != null)
                        {
                            stock.ProductGroupNumber = productGroupObj.Name;
                            stock.ProductGroupName = productGroupObj.Number;
                        }
                        return stock;
                    }
                }
                return null;
            }
            else
            {
                return null;
            }
        }

        public async Task<bool> CheckIfWeHaveAnOpenCCSheet(int productId, int warehouseId)
        {
            {
                var openSheets = await _cCSheetManipulations.GetMultiple(x => x.WarehouseId == warehouseId && x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING));
                if (openSheets != null && openSheets.Any())
                {
                    bool checkIfValueTrue = false;
                    foreach (var ccsheet in openSheets)
                    {
                        if (!checkIfValueTrue)
                        {
                            var productObj = await _productManipulations.GetById(productId);
                            if (productObj != null)
                            {
                                if (!string.IsNullOrEmpty(ccsheet.ProductGroupIds))
                                {
                                    var groupIds = JsonConvert.DeserializeObject<List<int>>(ccsheet.ProductGroupIds);
                                    var isUsedGroup = groupIds.Contains(productObj.Group_Id ?? 0);
                                    checkIfValueTrue = isUsedGroup;
                                }
                                else
                                {
                                    checkIfValueTrue = true;
                                }
                            }
                            else
                            {
                                checkIfValueTrue = true;
                            }
                        }
                    }
                    return checkIfValueTrue;
                }
                else return false;
            }
        }

        public async Task<bool> SaveCCSheet(CCSheetSaveModel model, string status, bool increaseEditCount)
        {
            var sheetObj = await _cCSheetManipulations.GetById(model.SheetId);
            if (sheetObj != null && model != null && model.Stocks != null)
            {
                var userId = _authServices.GetUserId();
                sheetObj.Status = status;
                sheetObj.HavingConflict = false;
                var allProducts = await _productManipulations.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndVat>();
                var allExistingItems = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == model.SheetId);
                foreach (var item in model.Stocks)
                {
                    if (item.OnStock.Equals(null)) item.OnStock = 0;
                    bool condition = (status == Constants.CCSHEET_STATE_ON_GOING) ? true : item.LocationId != 0;
                    if (item.ProductId != 0 && condition)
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
                                if (item.SalesPrice == null || item.SalesPrice == 0)
                                {
                                    item.SalesPrice = productObj.SalesPrice;
                                }
                                if (item.CostPrice == null || item.CostPrice == 0)
                                {
                                    item.CostPrice = productObj.CostPrice;
                                }
                            }

                            var param = new Dictionary<string, object>();
                            var itemObjBatch = allExistingItems.FirstOrDefault(x => x.ProductId == item.ProductId && x.LocationId == item.LocationId && x.BatchNumber == item.BatchNumber);
                            var itemObj = allExistingItems.FirstOrDefault(x => x.ProductId == item.ProductId && x.LocationId == item.LocationId);
                            if (productObj.BatchRequired && itemObjBatch != null)
                            {
                                if (itemObjBatch.Counted == null) itemObjBatch.Counted = 0;
                                if (item.Counted != null)
                                {
                                    itemObjBatch.Counted += item.Counted;
                                }
                                else
                                {
                                    itemObjBatch.Counted++;
                                }
                                param.Add("counted", itemObjBatch.Counted);
                                itemObjBatch.Updated_By = userId;
                                itemObjBatch.Updated_On = DateTime.Now;
                                var updatedObj = await _cCSheetItemManipulations.Update(itemObjBatch, param);
                                
                                await AddCCSheetCountHistory(updatedObj);
                            }
                            else if (!productObj.BatchRequired && itemObj != null)
                            {
                                // check if the product and location or batch already exists!
                                if (itemObj.Counted == null) itemObj.Counted = 0;
                                if (item.Counted != null)
                                {
                                    itemObj.Counted += item.Counted;
                                }
                                else
                                {
                                    itemObj.Counted++;
                                }
                                param.Add("counted", itemObj.Counted);
                                itemObj.Updated_By = userId;
                                itemObj.Updated_On = DateTime.Now;
                                var updatedObj = await _cCSheetItemManipulations.Update(itemObj, param);

                                await AddCCSheetCountHistory(updatedObj);
                            }
                            else
                            {
                                item.Created_By = userId;
                                item.Created_On = DateTime.Now;
                                var updatedObj = await _cCSheetItemManipulations.Add(item);

                                await AddCCSheetCountHistory(updatedObj);
                            }
                        }
                        else
                        {
                            //item.Updated_By = userId;
                            //item.Updated_On = DateTime.Now;
                            //await _cCSheetItemManipulations.Update(item, new Dictionary<string, object>());
                        }
                    }
                }

                if (increaseEditCount)
                {
                    sheetObj.EditCount++;
                }
                if (increaseEditCount && sheetObj.IsQuickCount != null && (bool)sheetObj.IsQuickCount)
                {
                    sheetObj.EditCount = 2;
                    sheetObj.Status = Constants.CCSHEET_STATE_COMPLETED;

                    await updateGlobalCostPriceWhenStockMatchesWithCount(sheetObj, allProducts.ToList());
                }
                else
                {
                    if (sheetObj.EditCount == 1)
                    {
                        sheetObj.Status = Constants.CCSHEET_STATE_COUNTED;
                    }
                    else if (sheetObj.EditCount == 2)
                    {
                        sheetObj.Status = Constants.CCSHEET_STATE_COMPLETED;

                        await updateGlobalCostPriceWhenStockMatchesWithCount(sheetObj, allProducts.ToList());
                    }
                }

                sheetObj.ModifiedOn = DateTime.Now;
                await _cCSheetManipulations.Update(sheetObj, new Dictionary<string, object>());
            }
            return true;
        }

        public async Task<CCSheetItem> AddNew(CCSheetItem item)
        {
            var sheetObj = await _cCSheetManipulations.GetById(item.CCSheetId);
            if (sheetObj != null && item.ProductId != 0 && item.LocationId != 0)
            {
                var productObj = await _productManipulations.GetById(item.ProductId);
                if (productObj != null)
                {
                    item.CostPrice = productObj.CostPrice;
                    item.SalesPrice = productObj.SalesPrice;
                }

                item.Created_On = DateTime.Now;
                item.Created_By = _authServices.GetUserId();

                var newItem = await _cCSheetItemManipulations.Add(item);
                return newItem;
            }

            return null;
        }
        public async Task<List<CCSheetListModel>> GetAvailableSheetForPWA()
        {
            List<CCSheetListModel> result = new List<CCSheetListModel>();
            var getCCSheetsResult = await _cCSheetManipulations.GetAll();
            var getAllSheetItems = await _cCSheetItemManipulations.GetAll();
            var getWarehouses = await _warehouseManipulations.GetAll();
            if (getCCSheetsResult != null)
            {
                var getCCSheets = getCCSheetsResult.ToList();
                List<int> myWarehouseIds = new List<int>();
                var myWarehouses = await _warehouseServices.GetMyWarehouses();
                if (myWarehouses != null && myWarehouses.Any())
                {
                    myWarehouseIds = myWarehouses.Select(x => x.Id).ToList();
                }
                getCCSheets = getCCSheets.Where(x => myWarehouseIds.Contains(x.WarehouseId)).ToList();
                for (int i = 0; i < getCCSheets.Count; i++)
                {
                    decimal getAllCountedCount = 0;
                    decimal getAllCountOnWarehouse = 0;
                    CCSheetListModel listModel = new CCSheetListModel();
                    var sheetItems = getAllSheetItems.Where(x => x.CCSheetId == getCCSheets[i].Id);
                    getAllCountedCount = sheetItems.Where(x => x.Counted != null).Count();

                    if (sheetItems != null)
                    {
                        getAllCountOnWarehouse = sheetItems.Where(x => x.OnStock > 0).Count();
                        // if the counted is list greater than items with stock, then set all the items to avoid wrong percentage result!
                        if (getAllCountedCount >= getAllCountOnWarehouse)
                        {
                            getAllCountOnWarehouse = sheetItems.Count();
                        }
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
                        listModel.Counted = Math.Round((getAllCountedCount / getAllCountOnWarehouse) * 100, MidpointRounding.AwayFromZero);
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

        public async Task<string> GenerateExcel(int ccsheet_id, Excel_File_Options excel_File_Options)
        {
            var obj = await GetSheetStocks(ccsheet_id);

            var allStocks = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == obj.WarehouseId);

            if (obj == null) return null;
            if (obj.Stocks != null && obj.Stocks.Count > 0)
            {
                string tempDir = CommonHelper.GetTempFolderPath();
                string filePath = tempDir + excel_File_Options.FileName + ".xlsx";
                if (File.Exists(filePath))
                {
                    File.Delete(filePath);
                }
                FileInfo file = new FileInfo(filePath);
                using (ExcelPackage package = new ExcelPackage(file))
                {
                    // add a new worksheet to the empty workbook
                    ExcelWorksheet worksheet = package.Workbook.Worksheets.Add(excel_File_Options.FileName);

                    int row = 0;

                    // Add Ccsheet obj info
                    row += 1;
                    worksheet.Cells[$"A{row}"].Value = $"Lager: {obj.WarehouseName}";
                    worksheet.Cells[$"A{row}:E{row}"].Merge = true;
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                    var modifiedByBame = obj.ModifiedBy != null ? obj.ModifiedBy.Name : "";
                    worksheet.Cells[$"F{row}"].Value = $"Fullført av: {modifiedByBame}";
                    worksheet.Cells[$"F{row}:J{row}"].Merge = true;
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                    bool productGroupCreatedRow = false;
                    if (obj.ProductGroupNames != null && obj.ProductGroupNames.Count > 0)
                    {
                        row += 1;
                        productGroupCreatedRow = true;
                        worksheet.Cells[$"A{row}"].Value = $"Gruppe: {String.Join(", ", obj.ProductGroupNames)}";
                        worksheet.Cells[$"A{row}:E{row}"].Merge = true;
                        worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    }

                    if (obj.LocationNames != null && obj.LocationNames.Count > 0)
                    {
                        if (!productGroupCreatedRow) row += 1;
                        worksheet.Cells[$"F{row}"].Value = $"Lokasjoner: {String.Join(", ", obj.LocationNames)}";
                        worksheet.Cells[$"F{row}:J{row}"].Merge = true;
                        worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    }

                    row += 1;
                    worksheet.Cells[$"A{row}"].Value = $"Kommentarer: {obj.Comments}";
                    worksheet.Cells[$"A{row}:E{row}"].Merge = true;
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = $"Fullført på: {Convert.ToDateTime(obj.ModifiedOn).ToString("dd.MM.yyyy HH:mm:ss")}";
                    worksheet.Cells[$"F{row}:J{row}"].Merge = true;
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                    row += 1;
                    decimal totalSum = 0;
                    if (obj.Stocks != null && obj.Stocks.Count > 0)
                    {
                        totalSum = obj.Stocks.Sum(x => (x.Counted ?? 0) * (x.SalesPrice ?? 0));
                    }
                    worksheet.Cells[$"A{row}"].Value = $"Totalt verdi: {CommonHelper.FormatNumberToNorwegianFormat(totalSum)}";
                    worksheet.Cells[$"A{row}:E{row}"].Merge = true;
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                    row += 2;
                    //Headers
                    worksheet.Cells[$"A{row}"].Value = "Produkt";
                    worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"B{row}"].Value = "Batchnr.";
                    worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"C{row}"].Value = "Gruppe";
                    worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"D{row}"].Value = "Lokasjon";
                    worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"E{row}"].Value = "Enhet";
                    worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"F{row}"].Value = "På lager";
                    worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"G{row}"].Value = "Telt";
                    worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"H{row}"].Value = "Kost";
                    worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"I{row}"].Value = "Totalt";
                    worksheet.Cells[$"I{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"J{row}"].Value = "Cost price new";
                    worksheet.Cells[$"J{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"K{row}"].Value = "Total counted value";
                    worksheet.Cells[$"K{row}"].Style.Font.Bold = true;
                    worksheet.Cells[$"L{row}"].Value = "Diff";
                    worksheet.Cells[$"L{row}"].Style.Font.Bold = true;

                    //Hours
                    foreach (var ccsheetItem in obj.Stocks)
                    {
                        List<string> productInfo = new List<string>() { ccsheetItem.ProductNumber, ccsheetItem.ProductName };
                        List<string> productGroupInfo = new List<string>() { ccsheetItem.ProductGroupNumber, ccsheetItem.ProductGroupName };
                        row++;
                        worksheet.Cells[$"A{row}"].Value = String.Join(" - ", productInfo.Where(x => !string.IsNullOrEmpty(x)));

                        worksheet.Cells[$"B{row}"].Value = ccsheetItem.BatchNumber;

                        worksheet.Cells[$"C{row}"].Value = String.Join(" - ", productGroupInfo.Where(x => !string.IsNullOrEmpty(x)));

                        worksheet.Cells[$"D{row}"].Value = ccsheetItem.LocationName;

                        worksheet.Cells[$"E{row}"].Value = ccsheetItem.ProductUnit;

                        worksheet.Cells[$"F{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(ccsheetItem.OnStock);

                        worksheet.Cells[$"G{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(ccsheetItem.Counted ?? 0);

                        worksheet.Cells[$"H{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(ccsheetItem.SalesPrice ?? 0);

                        var totalValue = Math.Round((ccsheetItem.SalesPrice * ccsheetItem.OnStock) ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"I{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(totalValue);

                        // Get total stock with its received price details inorder to do the subtraction!
                        // Get total stock with its received price details inorder to do the subtraction!
                        //var totalStockList = allStocks.Where(x => x.ProductId == ccsheetItem.ProductId && x.LocationId == ccsheetItem.LocationId).GroupBy(x => x.LocationId.ToString());
                        //if (!string.IsNullOrEmpty(ccsheetItem.BatchNumber))
                        //{
                        //    totalStockList = allStocks.Where(x => x.ProductId == ccsheetItem.ProductId && x.LocationId == ccsheetItem.LocationId && x.BatchNumber == ccsheetItem.BatchNumber).GroupBy(x => x.BatchNumber);
                        //}
                        //decimal totalVal = 0;
                        //foreach (var totalItem in totalStockList)
                        //{
                        //    foreach (var currentReceivedItem in totalItem)
                        //    {
                        //        decimal receivedQty = currentReceivedItem.ReceivedQty;
                        //        if (receivedQty > 0)
                        //        {
                        //            totalVal += receivedQty * currentReceivedItem.CostPriceNOK ?? 0;
                        //        }
                        //    }
                        //}

                        // Calculate the cost price for counted qties!
                        var groupedList = allStocks.Where(x => (x.ReceivedQty + x.AdjustedQty ?? 0) > 0 && x.ProductId == ccsheetItem.ProductId && x.LocationId == ccsheetItem.LocationId).GroupBy(x => x.LocationId.ToString());
                        if (!string.IsNullOrEmpty(ccsheetItem.BatchNumber))
                        {
                            groupedList = allStocks.Where(x => (x.ReceivedQty + x.AdjustedQty ?? 0) > 0 && x.ProductId == ccsheetItem.ProductId && x.LocationId == ccsheetItem.LocationId && x.BatchNumber == ccsheetItem.BatchNumber).GroupBy(x => x.BatchNumber);
                        }
                        decimal countedVal = ccsheetItem.Counted ?? 0;
                        decimal costValue = 0;
                        decimal restStock = countedVal;
                        foreach (var item in groupedList)
                        {
                            if (restStock > 0)
                            {
                                foreach (var currentReceivedItem in item)
                                {
                                    decimal receivedQty = currentReceivedItem.ReceivedQty;
                                    decimal adjustedQty = currentReceivedItem.AdjustedQty ?? 0;
                                    decimal availableStock = receivedQty + adjustedQty;

                                    if (availableStock > 0)
                                    {
                                        if (restStock <= availableStock)
                                        {
                                            // Allocate the remaining stock and calculate cost value
                                            decimal costPrice = currentReceivedItem.DiscountedNOK ?? 0; // currentReceivedItem.CostPriceNOK ?? 0;
                                            costValue += restStock * costPrice;
                                            restStock = 0; // No remaining stock needed
                                            break; // Exit the loop as the required quantity is fulfilled
                                        }
                                        else
                                        {
                                            // Allocate available stock and update the remaining required quantity
                                            decimal costPrice = currentReceivedItem.DiscountedNOK ?? 0; // currentReceivedItem.CostPriceNOK ?? 0;
                                            costValue += availableStock * costPrice;
                                            restStock -= availableStock; // Update remaining required quantity
                                        }
                                    }
                                }
                            }
                        }

                        // if counted value is more than onstock then consider the price from product view!
                        costValue += restStock > 0 ? (restStock * ccsheetItem.ProductCostPrice) : 0;

                        var newCostPrice = countedVal > 0 ? Math.Round((costValue / countedVal), 2, MidpointRounding.AwayFromZero) : 0;
                        worksheet.Cells[$"J{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(newCostPrice);

                        var totalCountedVal = Math.Round((newCostPrice * ccsheetItem.Counted) ?? 0, 2, MidpointRounding.AwayFromZero);
                        worksheet.Cells[$"K{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(totalCountedVal);

                        worksheet.Cells[$"L{row}"].Value = CommonHelper.FormatNumberToNorwegianFormat(Math.Round(totalCountedVal - totalValue, 2, MidpointRounding.AwayFromZero));

                    }
                    worksheet.Cells.AutoFitColumns();

                    package.Save(); //Save the workbook.
                }
                return filePath;
            }
            else 
            {
                throw new Exception("Ccsheet contains no items!"); 
            }
        }

        public async Task AddCCSheetCountHistory(CCSheetItem ccsheetItem)
        {
            if(ccsheetItem.Id != 0 && ccsheetItem.Counted != null)
            {
                CCSheetCountHistory cCSheetCountHistory = await _ccSheetCountHistoryRepository.GetSingle(x => x.CCSheetItemId == ccsheetItem.Id);
                if (cCSheetCountHistory == null)
                {
                    cCSheetCountHistory = new CCSheetCountHistory();
                }
                cCSheetCountHistory.ProductId = ccsheetItem.ProductId;
                cCSheetCountHistory.CCSheetId = ccsheetItem.CCSheetId;
                cCSheetCountHistory.LocationId = ccsheetItem.LocationId;
                cCSheetCountHistory.BatchNumber = ccsheetItem.BatchNumber;
                cCSheetCountHistory.Counted = ccsheetItem.Counted;
                cCSheetCountHistory.OnStock = ccsheetItem.OnStock;
                cCSheetCountHistory.CountedBy = _authServices.GetUserId();
                cCSheetCountHistory.CountedOn = DateTime.Now;
                if (cCSheetCountHistory.Id == 0)
                {
                    await _ccSheetCountHistoryRepository.Add(cCSheetCountHistory);
                }
                else
                {
                    await _ccSheetCountHistoryRepository.Update(cCSheetCountHistory);
                }
            }
        }

        #region Private_Methods
        private async Task CreateAllCCItems(CCSheet sheet)
        {
            if (sheet != null)
            {
                var userId = _authServices.GetUserId();
                var ccSheetAddedProducts = new List<CCSheetItem>();
                var ccSheetLocationIds = new List<int>();

                //filter by location
                if (!string.IsNullOrEmpty(sheet.LocationIds))
                {
                    ccSheetLocationIds = JsonConvert.DeserializeObject<List<int>>(sheet.LocationIds);
                }

                if (sheet.IncludeZeroStockProducts == true)
                {
                    var allProductsWarehouseLocations = await _productWarehouseLocationRepo.GetMultiple(x => x.WarehouseId == sheet.WarehouseId);

                    if (ccSheetLocationIds.Any())
                    {
                        allProductsWarehouseLocations = allProductsWarehouseLocations.Where(x => ccSheetLocationIds.Contains(x.LocationId)).ToList();
                    }

                    var productsWithDefaultLocations = allProductsWarehouseLocations.Select(x => x.ProductId).Distinct().ToList();

                    if (productsWithDefaultLocations.Any())
                    {
                        var allProductsList = await _productManipulations.GetMultiple(x => x.StockItem == true && x.IsActive == true);
                        allProductsList = allProductsList.Where(x => productsWithDefaultLocations.Contains(x.Id)).ToList();

                        var allStocks = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId && productsWithDefaultLocations.Contains(x.ProductId));

                        if (!string.IsNullOrEmpty(sheet.ProductGroupIds))
                        {
                            var productGroups = JsonConvert.DeserializeObject<List<int>>(sheet.ProductGroupIds);
                            if (productGroups != null && productGroups.Any())
                            {
                                allProductsList = allProductsList.Where(x => productGroups.Contains(x.Group_Id ?? 0)).ToList();
                            }
                        }

                        var productIds = allProductsWarehouseLocations.Select(x => x.ProductId).Distinct().ToList();
                        var productsOnWarehouseAndLocation = allProductsList.Where(x => productIds.Contains(x.Id)).ToList();

                        foreach (var product in productsOnWarehouseAndLocation)
                        {
                            var defaultLocations = allProductsWarehouseLocations.Where(x => x.ProductId == product.Id).Select(x => x.LocationId).Distinct().ToList();

                            // Check if stock is zero
                            decimal stockQty = allStocks == null ? 0 : allStocks.Where(x => x.ProductId == product.Id && defaultLocations.Contains(x.LocationId)).Sum(x => (x.ReceivedQty + x.AdjustedQty) ?? 0);
                            var isZeroStock = stockQty == 0;
                            if (isZeroStock)
                            {
                                var productWarehouseLocations = allProductsWarehouseLocations.Where(x => x.ProductId == product.Id).ToList();
                                if (productWarehouseLocations.Any())
                                {
                                    foreach (var productWarehouseLocation in productWarehouseLocations)
                                    {
                                        var existingItem = ccSheetAddedProducts.FirstOrDefault(x => x.ProductId == productWarehouseLocation.ProductId && x.LocationId == productWarehouseLocation.LocationId);

                                        if (existingItem == null)
                                        {
                                            var sheetItem = new CCSheetItem
                                            {
                                                CCSheetId = sheet.Id,
                                                ProductId = product.Id,
                                                LocationId = productWarehouseLocation.LocationId,
                                                OnStock = 0,
                                                Counted = null,
                                                Created_By = userId,
                                                Created_On = DateTime.Now,
                                                CostPrice = product.CostPrice,
                                                SalesPrice = product.SalesPrice
                                            };

                                            var newItem = await _cCSheetItemManipulations.Add(sheetItem);
                                            ccSheetAddedProducts.Add(newItem);
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                else
                {
                    var getAllOrderMaterials = await _dBProcedureRepository.GetOrderOverviewForStockListPage();
                    var allStocks = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId);// && (x.ReceivedQty + x.AdjustedQty ?? 0) > 0
                    var availableProductIds = allStocks.Select(x => x.ProductId).Distinct();

                    // Get all stock items or active products
                    var allProductsList = (await _productManipulations.GetMultiple(x => (x.StockItem != null && (bool)x.StockItem) || availableProductIds.Contains(x.Id))).ToList();
                    
                    // Exclude products counted in the last cycle if the flag is enabled
                    if (sheet.ExcludeProductsCountedInLastCycle == true)
                    {
                        var lastCountedProductIds = await GetProductIdsFromLastCCSheet(sheet.WarehouseId, sheet.Id);
                        if (lastCountedProductIds != null && lastCountedProductIds.Any())
                        {
                            allProductsList = allProductsList.Where(x => !lastCountedProductIds.Contains(x.Id)).ToList();
                        }
                    }

                    List<Product> allProducts = new List<Product>();
                    if (allProductsList.Any())
                    {
                        allProducts = allProductsList.Where(x => x.IsActive == true).ToList();
                    }
                    var checkProductGroupCondition = false;
                    var allProductsByGroup = new List<Product>();
                    if (sheet != null && sheet.ProductGroupIds != null)
                    {
                        var productGroups = JsonConvert.DeserializeObject<List<int>>(sheet.ProductGroupIds);
                        if (productGroups != null && productGroups.Any())
                        {
                            var allProductsByGroupResult = allProducts.Where(x => productGroups.Contains(x.Group_Id ?? 0)); // await _productManipulations.GetMultiple(x => productGroups.Contains(x.Group_Id ?? 0));
                            allProductsByGroup = allProductsByGroupResult.ToList();
                            checkProductGroupCondition = true;
                        }
                    }
                    var allCCSheetItemsResult = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheet.Id);
                    var allCCSheetItems = allCCSheetItemsResult.ToList();

                    if (allStocks != null && allStocks.Any(x => x.BatchNumber == string.Empty))
                    {
                        var stocksWithEmptyBatchNumber = allStocks.Where(x => x.BatchNumber == string.Empty);
                        foreach (var item in stocksWithEmptyBatchNumber)
                        {
                            item.BatchNumber = null;
                        }
                    }

                    //filter by location
                    if (ccSheetLocationIds.Any())
                    {
                        allStocks = allStocks.Where(x => ccSheetLocationIds.Contains(x.LocationId));
                    }

                    var groupedList = allStocks.GroupBy(x => new { x.ProductId, x.LocationId, x.BatchNumber });

                    foreach (var item in groupedList)
                    {
                        var getProductObj = allProducts.FirstOrDefault(x => x.Id == item.Key.ProductId);
                        if (getProductObj != null)
                        {
                            decimal costValue = 0;
                            decimal productStock = 0;

                            var listOfStocks = item.ToList();

                            var getCustomerOrderMaterials = getAllOrderMaterials.Where(x => x.WarehouseId == sheet.WarehouseId && x.Product_Id == getProductObj.Id && x.LocationId == item.Key.LocationId);
                            // Calculate unpacked quantity only: Qty - PackedQty (handles partial packing)
                            var reservedQty = getCustomerOrderMaterials.Sum(x => (x.Qty ?? 0) - (x.PackedQty ?? 0));
                            var stockAndCost = new FIFOStockValue();
                            if (sheet.IncludeReservedProducts != null && (bool)sheet.IncludeReservedProducts)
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

                            if (productStock != 0)
                            {
                                CCSheetItem sheetItem = new CCSheetItem();
                                sheetItem.CCSheetId = sheet.Id;
                                sheetItem.LocationId = item.Key.LocationId;
                                sheetItem.OnStock = productStock;
                                sheetItem.ProductId = item.Key.ProductId;
                                sheetItem.BatchNumber = item.Key.BatchNumber;
                                sheetItem.Counted = null;
                                sheetItem.Created_By = userId;
                                sheetItem.Created_On = DateTime.Now;

                                sheetItem.CostPrice = Math.Round(costValue, 2, MidpointRounding.AwayFromZero);
                                if (sheetItem.CostPrice <= 0)
                                {
                                    sheetItem.CostPrice = getProductObj.CostPrice;
                                }
                                sheetItem.SalesPrice = getProductObj.SalesPrice;

                                if (checkProductGroupCondition)
                                {
                                    var productObj = allProductsByGroup.Find(x => x.Id == item.Key.ProductId);
                                    if (productObj != null)
                                    {
                                        var newItem = await _cCSheetItemManipulations.Add(sheetItem);
                                        allCCSheetItems.Add(newItem);

                                        ccSheetAddedProducts.Add(newItem);
                                    }
                                }
                                else
                                {
                                    var newItem = await _cCSheetItemManipulations.Add(sheetItem);
                                    allCCSheetItems.Add(newItem);

                                    ccSheetAddedProducts.Add(newItem);
                                }
                            }
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Retrieves the list of product IDs that were counted in the last completed CCSheet for the specified warehouse.
        /// </summary>
        /// <param name="warehouseId">The warehouse ID to filter CCSheets</param>
        /// <param name="currentSheetId">The current CCSheet ID to exclude from the search</param>
        /// <returns>List of product IDs from the last CCSheet, or null if no previous sheet exists</returns>
        private async Task<List<int>> GetProductIdsFromLastCCSheet(int warehouseId, int currentSheetId)
        {
            // Get all previous CCSheets for this warehouse, excluding the current one
            var previousSheets = await _cCSheetManipulations.GetMultiple(x => x.Id != currentSheetId && x.WarehouseId == warehouseId);
            if (previousSheets == null || !previousSheets.Any())
            {
                return null;
            }

            // Get the most recent CCSheet by creation date
            var lastSheet = previousSheets.OrderByDescending(x => x.CreatedOn).FirstOrDefault();
            if (lastSheet == null)
            {
                return null;
            }

            // Get all items from the last CCSheet
            var lastSheetItems = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == lastSheet.Id);
            if (lastSheetItems == null || !lastSheetItems.Any())
            {
                return null;
            }

            // Return distinct product IDs
            return lastSheetItems.Select(x => x.ProductId).Distinct().ToList();
        }

        // Add a logic to update the CostPrices!
        private async Task updateGlobalCostPriceWhenStockMatchesWithCount(CCSheet sheet, List<DTO_ProductSimplifiedModelWithPriceAndVat> allProducts)
        {
            var allExistingItems = await _cCSheetItemManipulations.GetMultiple(x => x.CCSheetId == sheet.Id && x.OnStock == x.Counted); // Only equal records so that we can update the cost price on global cost price!
            var systemConfig = await _systemConfigRepo.GetSingle(x => x.Id != 0);
            var allWorkflows = await _workFlowManipulations.GetAll();
            if (allExistingItems != null && allExistingItems.Any())
            {
                var userId = _authServices.GetUserId();
                foreach (var sheetItem in allExistingItems)
                {
                    IEnumerable<WarehouseReceivedOrder> getExistingItems = null;
                    var productObj = allProducts.FirstOrDefault(x => x.Id == sheetItem.ProductId);
                    var getWorkFlow = allWorkflows.FirstOrDefault(x => x.Id == productObj.Workflow_Id);
                    if (productObj != null && productObj.BatchRequired)
                    {
                        getExistingItems = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId && x.ProductId == sheetItem.ProductId
                                                                        && x.LocationId == sheetItem.LocationId && !string.IsNullOrEmpty(x.BatchNumber)
                                                                        && x.BatchNumber == sheetItem.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    }
                    else if (systemConfig != null && systemConfig.HasProductionModule != null && (bool)systemConfig.HasProductionModule && (getWorkFlow != null && (getWorkFlow.Is_Generate_WIN != null && (bool)getWorkFlow.Is_Generate_WIN)))
                    {
                        getExistingItems = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId && x.ProductId == sheetItem.ProductId
                                                                        && x.LocationId == sheetItem.LocationId && !string.IsNullOrEmpty(x.BatchNumber)
                                                                        && x.BatchNumber == sheetItem.BatchNumber && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    }
                    else
                    {
                        getExistingItems = await _receivedOrdersManipulations.GetMultiple(x => x.WarehouseId == sheet.WarehouseId && x.ProductId == sheetItem.ProductId
                                                                        && x.LocationId == sheetItem.LocationId && (x.ReceivedQty + (x.AdjustedQty ?? 0)) > 0);
                    }

                    // Check if cost price needs to be updated
                    bool needsCostPriceUpdate = getExistingItems.Any(item => item.DiscountedNOK != sheetItem.CostPrice);
                    decimal actualNetStock = sheetItem.OnStock;
                    if (actualNetStock > 0 && needsCostPriceUpdate)
                    {
                        decimal totalAvailableQty = 0;
                        // Calculate total available stock that needs cost price update
                        foreach (var item in getExistingItems)
                        {
                            if (item.DiscountedNOK != sheetItem.CostPrice)
                            {
                                decimal availableQty = item.ReceivedQty + (item.AdjustedQty ?? 0);
                                totalAvailableQty += availableQty;
                            }
                        }
                        if (totalAvailableQty > 0)
                        {
                            // Step 1: Deduct existing stock by setting AdjustedQty to neutralize the stock
                            foreach (var item in getExistingItems)
                            {
                                if (item.DiscountedNOK != sheetItem.CostPrice)
                                {
                                    decimal availableQty = item.ReceivedQty + (item.AdjustedQty ?? 0);
                                    if (availableQty > 0)
                                    {
                                        // Set AdjustedQty to negative ReceivedQty to neutralize this stock entry
                                        item.AdjustedQty = -item.ReceivedQty;
                                        await _receivedOrdersManipulations.Update(item);
                                    }
                                }
                            }

                            // Create single consolidated history entry for total stock deduction (old price)
                            var firstItem = getExistingItems.First(x => x.DiscountedNOK != sheetItem.CostPrice);
                            await AddStockHistoryForCostPriceAdjustment(sheet, firstItem, allProducts, -actualNetStock);

                            // Step 2: Add new stock entry with updated cost price
                            // Use the first existing item as template for new entry
                            var templateItem = getExistingItems.First();
                            var newReceivedOrder = new WarehouseReceivedOrder
                            {
                                WarehouseId = sheet.WarehouseId,
                                ProductId = sheetItem.ProductId,
                                OrderItemId = 0, // No reference to original supplier order - this is a CCSheet adjustment
                                LocationId = sheetItem.LocationId,
                                BatchNumber = sheetItem.BatchNumber,
                                ReceivedQty = totalAvailableQty,
                                AdjustedQty = 0,
                                ReceivedOn = DateTime.Now,
                                UnitQty = templateItem.UnitQty,
                                ExpiryDate = templateItem.ExpiryDate,
                                CostPrice = sheetItem.CostPrice,
                                CostPriceNOK = sheetItem.CostPrice,
                                SupplierId = null,
                                IsFromProductionOrder = false,
                                Is_WIN = false,
                                Discount = 0,
                                Discounted = sheetItem.CostPrice,
                                DiscountedNOK = sheetItem.CostPrice,
                                ReceivedBy = userId
                            };
                            var addedItem = await _receivedOrdersManipulations.Add(newReceivedOrder);

                            // Create single consolidated history entry for stock addition (new price)
                            await AddStockHistoryForCostPriceAdjustment(sheet, addedItem, allProducts, actualNetStock);
                        }
                    }
                }
            }
        }

        private async Task AddStockHistoryForCostPriceAdjustment(CCSheet ccsheetObj, WarehouseReceivedOrder item, List<DTO_ProductSimplifiedModelWithPriceAndVat> allProducts, decimal qtyChange)
        {
            if (item != null)
            {
                ProductStockHistory stock = new ProductStockHistory();
                stock.OrderId = ccsheetObj.Id;
                stock.ProductId = item.ProductId;
                stock.WarehouseId = ccsheetObj.WarehouseId;
                stock.LocationId = item.LocationId;
                stock.BatchNumber = item.BatchNumber;
                stock.Qty = qtyChange; // Positive for addition, negative for deduction
                stock.Date = DateTime.Now;
                stock.ReceivedDate = DateTime.Now;
                stock.Type = Constants.CCSHEET;
                stock.OrderItemId = item.Id;

                var locationObj = await _warehouseLocationManipulations.GetById(stock.LocationId);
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

        #endregion
    }
}
