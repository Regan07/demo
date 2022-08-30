using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CCSheetsController : ControllerBase
    {
        private readonly ICCSheetServices _ccServices;
        private readonly IDBRepository<CCSheet> _commonManipulations;
        private readonly IDBRepository<WarehouseOrder> _orderManipulations;
        private readonly IDBProcedureRepository _dBProcedureManipulations;
        private readonly IConfiguration _configuration;

        public CCSheetsController(ICCSheetServices ccServices,
            IDBRepository<CCSheet> commonManipulations,
            IDBRepository<WarehouseOrder> orderManipulations,
            IDBProcedureRepository dBProcedureManipulations,
            IConfiguration configuration)
        {
            _ccServices = ccServices;
            _commonManipulations = commonManipulations;
            _orderManipulations = orderManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _configuration = configuration;
        }

        [HttpGet]
        public ActionResult<List<CCSheetListModel>> Get()
        {
            return _ccServices.GetCCSheetsList();
        }

        [HttpGet]
        [Route("get_ccsheets_for_pwa")]
        public ActionResult<List<CCSheetListModel>> GetForPWA()
        {
            return _ccServices.GetAvailableSheetForPWA();
        }

        [HttpGet("{id}")]
        public ActionResult<CCSheet> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_ccsheet/{id}")]
        public ActionResult<CCSheetWrapper> GetCCSheet(int id, bool get_for_counting = false)//sheet id
        {
            var obj = _ccServices.GetSheetStocks(id);
            //if already counted once and coming to count again, change the status to recount
            if (get_for_counting && obj.EditCount == 1)
            {
                obj.Status = Constants.CCSHEET_STATE_RECOUNT;
                var sheetObj = _commonManipulations.GetSingle(x => x.Id == id);
                if(sheetObj != null)
                {
                    sheetObj.Status = Constants.CCSHEET_STATE_RECOUNT;
                    _commonManipulations.Update(sheetObj);
                }
            }
            return obj;
        }

        [HttpGet]
        [Route("search_product_for_new_add")]
        public ActionResult<List<CCSheetAddNewSearchResult>> SearchProductForNewAdd(int ccsheet_id)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@ccsheet_id", ccsheet_id);
            parameters.Add("@term", string.Empty);
            return _dBProcedureManipulations.GetCCSheetAddNewSearchResult(parameters);
        }

        [HttpGet]
        [Route("having_incomplete_sheet/{id}")]
        public ActionResult<bool> HavingInCompleteSheet(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.WarehouseId == id && x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING));
            if (obj != null)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CCSheet> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }


        [HttpPost]
        public ActionResult<CCSheet> Post(CCSheet obj)
        {
            return _ccServices.CreateCCSheet(obj);
        }

        [HttpPost]
        [Route("add_new")]
        public ActionResult<CCSheetItem> AddNew(CCSheetItem items)
        {
            return _ccServices.AddNew(items);
        }

        [HttpPost]
        [Route("save_ccsheet")]
        public ActionResult<bool> SaveCCSheet(CCSheetSaveModel model)
        {
            return _ccServices.SaveCCSheet(model, Constants.CCSHEET_STATE_ON_GOING, false);
        }

        [HttpPost]
        [Route("complete_ccsheet")]
        public ActionResult<bool> CompleteCCSheet(CCSheetSaveModel model)
        {
            return _ccServices.SaveCCSheet(model, Constants.CCSHEET_STATE_COMPLETED, true);
        }

        [HttpPost]
        [Route("save_counted/{id}")]
        public ActionResult<CCSheetSaveCountedModel> SaveCounted([FromServices] IDBRepository<CCSheetItem> ccItemsManipulations, int id, float? count)
        {
            
            var obj = ccItemsManipulations.GetById(id);
            if (obj != null)
            {
                obj.Counted = count;
                var updatedObj = ccItemsManipulations.Update(obj, new Dictionary<string, object>());
                CCSheetSaveCountedModel result = new CCSheetSaveCountedModel();
                result.CCSheetItem = updatedObj;
                var anyNotCountedRecords = ccItemsManipulations.GetMultiple(x => x.CCSheetId == obj.CCSheetId && x.Counted == null);
                if(anyNotCountedRecords != null && anyNotCountedRecords.Count > 0)
                {
                    result.AllCounted = false;
                }
                else
                {
                    result.AllCounted = true;
                }

                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("save_counted_pwa/{id}")]
        public ActionResult<CCSheetItem> SaveCountedForPWA([FromServices] IDBRepository<CCSheetItem> ccItemsManipulations, 
                int id, float count, int isContinueCouting)
        {
            var obj = ccItemsManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (isContinueCouting == 1)
                {
                    if (obj.Counted == null) obj.Counted = 0;
                    obj.Counted += count;
                }
                else obj.Counted = count;
                var updatedObj = ccItemsManipulations.Update(obj, new Dictionary<string, object>());
                return updatedObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_adjustment_order/{id}")]
        public ActionResult<CreateAdjustmentOrderModel> CreateAdjustmentOrder([FromServices] IDBRepository<CCSheetItem> ccItemsManipulation,
            [FromServices] IDBRepository<Stock> stockManipulation,
            [FromServices] IDBRepository<Product> productManipulation,
            [FromServices] IDBRepository<WarehouseLocation> locationManipulation,
            int id)
        {
            CreateAdjustmentOrderModel createAdjustmentOrderModel = new CreateAdjustmentOrderModel();
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                createAdjustmentOrderModel.CCSheetId = obj.Id;
                WarehouseOrder order = new WarehouseOrder();
                order.Type = Constants.ORDER_TYPE_ADJUSTMENT;

                order.OrderDate = DateTime.Now;
                order.Priority = Constants.ORDER_PRIORITY_MEDIUM;
                order.Status = Constants.ORDER_STATE_IN_PROGRESS;
                order.WarehouseId = obj.WarehouseId;

                createAdjustmentOrderModel.Order = order;

                List<WarehouseOrderItemsModel> orderItems = new List<WarehouseOrderItemsModel>();
                var allCcItems = ccItemsManipulation.GetMultiple(x => x.CCSheetId == obj.Id);
                var allStocks = stockManipulation.GetAll();
                var allProducts = productManipulation.GetAll();
                var allLocations = locationManipulation.GetAll();
                foreach (var item in allCcItems)
                {
                    if (item.OnStock != item.Counted)
                    {
                        WarehouseOrderItemsModelForPwa orderItem = new WarehouseOrderItemsModelForPwa();
                        orderItem.ProductId = item.ProductId;
                        float counted = item.Counted ?? 0;
                        orderItem.Qty = counted - item.OnStock;
                        orderItem.ReceivedQty = item.Counted - item.OnStock;
                        orderItem.LocationId = item.LocationId;
                        var productObj = allStocks.FirstOrDefault(x => x.ProductId == item.ProductId && x.WarehouseId == obj.WarehouseId && x.LocationId == item.LocationId);
                        if (productObj != null)
                        {
                            orderItem.OnStock = productObj.OnStock;
                        }
                        else
                        {
                            orderItem.OnStock = null;
                        }

                        var product = allProducts.FirstOrDefault(x => x.Id == item.ProductId);
                        if (product != null)
                        {
                            orderItem.ProductNumber = product.Number;
                            orderItem.ProductName = product.Name;
                            orderItem.MinStock = product.MinStock;
                        }

                        var locationObj = allLocations.FirstOrDefault(x => x.Id == item.LocationId);
                        if (locationObj != null)
                        {
                            orderItem.LocationName = locationObj.Name;
                            orderItem.AdjustOrder = new WarehouseAdjustOrder();
                            orderItem.AdjustOrder.LocationId = locationObj.Id;
                            orderItem.AdjustOrder.BatchNumber = null;
                            if (product != null && product.BatchRequired)
                            {
                                orderItem.AdjustOrder.BatchNumber = item.BatchNumber;
                            }
                        }

                        orderItems.Add(orderItem);
                    }
                }

                createAdjustmentOrderModel.OrderItems = orderItems;

                return createAdjustmentOrderModel;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("save_adjustment_order")]
        public ActionResult<WarehouseOrder> SaveAdjustmentOrder([FromServices] IStockServices stockServices, SaveAdjustmentOrderModel saveAdjustmentOrderModel)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == saveAdjustmentOrderModel.CCSheetId);
            if (obj != null)
            {
                saveAdjustmentOrderModel.Order.Number = GetOrderNumber();
                var orderObj = _orderManipulations.Add(saveAdjustmentOrderModel.Order);
                if (orderObj != null)
                {
                    stockServices.UpdateStockAndAddItems(orderObj.Id, saveAdjustmentOrderModel.OrderItems, false, false);
                    //increase edit count of cc sheet obj
                    obj.EditCount++;
                    obj.Status = Constants.CCSHEET_STATE_COMPLETED_AND_ADJUSTED;
                    _commonManipulations.Update(obj, new Dictionary<string, object>());
                }

                return orderObj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPut("{id}")]
        public ActionResult<CCSheet> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.ModifiedOn = DateTime.Now;
                return _commonManipulations.Update(obj, parameters);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }


        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private string GetOrderNumber()
        {
            string number = string.Empty;
            var prefix = _configuration["OrderNumberPrefix"];
            int numStarts = 1000;
            var allOffers = _orderManipulations.GetAll();
            if (allOffers != null && allOffers.Count > 0)
            {
                List<int> numbersList = new List<int>();
                foreach (var item in allOffers)
                {
                    if (!string.IsNullOrEmpty(item.Number) && item.Number.Contains(prefix))
                    {
                        var splitted = item.Number.Split(prefix)[1];
                        if (!string.IsNullOrEmpty(splitted))
                        {
                            numbersList.Add(Convert.ToInt32(splitted));
                        }
                    }
                }
                if (numbersList.Count > 0)
                {
                    numStarts = numbersList.Max();
                    numStarts = numStarts + 1;
                }
            }

            number = $"{prefix}{numStarts}";

            return number;

        }
    }
}