using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;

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
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IAuthServices _authServices;

        public CCSheetsController(ICCSheetServices ccServices,
            IDBRepository<CCSheet> commonManipulations,
            IDBRepository<WarehouseOrder> orderManipulations,
            IDBProcedureRepository dBProcedureManipulations,
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _ccServices = ccServices;
            _commonManipulations = commonManipulations;
            _orderManipulations = orderManipulations;
            _dBProcedureManipulations = dBProcedureManipulations;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<CCSheetListModel>>> Get()
        {
            return await _ccServices.GetCCSheetsList();
        }

        [HttpGet]
        [Route("get_ccsheets_for_pwa")]
        public async Task<ActionResult<List<CCSheetListModel>>> GetForPWA()
        {
            return await _ccServices.GetAvailableSheetForPWA();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CCSheet>> Get(int id)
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
        [Route("get_ccsheet/{id}")]
        public async Task<ActionResult<CCSheetWrapper>> GetCCSheet(int id, bool get_for_counting = false)//sheet id
        {
            var obj = await _ccServices.GetSheetStocks(id);
            //if already counted once and coming to count again, change the status to recount
            if (get_for_counting && obj.EditCount == 1)
            {
                obj.Status = Constants.CCSHEET_STATE_RECOUNT;
                var sheetObj = await _commonManipulations.GetById(id);
                if (sheetObj != null)
                {
                    sheetObj.Status = Constants.CCSHEET_STATE_RECOUNT;
                    await _commonManipulations.Update(sheetObj);
                }
            }
            return obj;
        }

        [HttpGet]
        [Route("get_ccsheet_view/{id}")]
        public async Task<ActionResult<CCSheetWrapper>> GetCCSheetView(int id, bool get_for_counting = false)//sheet id
        {
            var obj = await _ccServices.GetSheetView(id);
            //if already counted once and coming to count again, change the status to recount
            if (get_for_counting && obj.EditCount == 1)
            {
                obj.Status = Constants.CCSHEET_STATE_RECOUNT;
                var sheetObj = await _commonManipulations.GetById(id);
                if (sheetObj != null)
                {
                    sheetObj.Status = Constants.CCSHEET_STATE_RECOUNT;
                    await _commonManipulations.Update(sheetObj);
                }
            }
            return obj;
        }

        [HttpPost]
        [Route("get_sheet_items_for_product/{sheetId}")]
        public async Task<ActionResult<CCSheetItemViewModel>> GetSheetItemsForProduct(int sheetId, CCSheetItemsFilter ccsheetItemsFilter)
        {
            return await _ccServices.FindCCSheetItemFromPWA(sheetId, ccsheetItemsFilter);
        }

        [HttpPost]
        [Route("generate_as_xlsx/{id}")]
        public async Task<ActionResult<string>> GenerateExcel(int id, Excel_File_Options excel_File_Options)
        {
            var filePath = await _ccServices.GenerateExcel(id, excel_File_Options);
            if (filePath == null) return NotFound();
            return Path.GetFileName(filePath);
        }

        [HttpGet]
        [Route("search_product_for_new_add")]
        public async Task<IEnumerable<CCSheetAddNewSearchResult>> SearchProductForNewAdd(int ccsheet_id, string groupIds)
        {
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@ccsheet_id", ccsheet_id);
            parameters.Add("@groupids", groupIds);
            parameters.Add("@term", string.Empty);
            return await _dBProcedureManipulations.GetCCSheetAddNewSearchResult(parameters);
        }

        [HttpGet]
        [Route("is_all_rows_counted/{ccsheet_id}")]
        public async Task<bool> IsAllRowsCounted(
            [FromServices] IDBRepository<CCSheetItem> ccsheetItemsRepository,
            int ccsheet_id)
        {
            var items = await ccsheetItemsRepository.GetMultiple(x => x.CCSheetId == ccsheet_id && (x.LocationId == 0 || x.Counted == null));
            if (items != null && items.Count() > 0)//if any row exists without location or counted set, then not all rows are count yet, so return false
            {
                return false;
            }
            else
            {
                return true;
            }
        }

        [HttpPost]
        [Route("having_incomplete_sheet/{id}")]
        public async Task<ActionResult<bool>> HavingInCompleteSheet(int id, CheckHavingInCompleteCCSheetModel model)
        {
            var obj = await _commonManipulations.GetSingle(x => x.WarehouseId == id && x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING));
            if (obj != null)
            {
                var productGroupIds = model.ProductGroupIds;
                if (productGroupIds != null && productGroupIds.Any() && !string.IsNullOrEmpty(obj.ProductGroupIds))
                {
                    var groupIds = JsonConvert.DeserializeObject<List<int>>(obj.ProductGroupIds);
                    var unUsedGroups = productGroupIds.Where(x => groupIds.Contains(x)).ToList();
                    return unUsedGroups.Count > 0;
                }
                else if (model.LocationIds != null && model.LocationIds.Any() && !string.IsNullOrEmpty(obj.LocationIds))
                {
                    var locationIdsValue = model.LocationIds;
                    var locationIds = JsonConvert.DeserializeObject<List<int>>(obj.LocationIds);
                    var unUsedLocations = locationIdsValue.Where(x => locationIds.Contains(x)).ToList();
                    return unUsedLocations.Count > 0;
                }
                else return true;
            }
            else
            {
                return false;
            }
        }

        [HttpGet]
        [Route("lock_pick_product/{productId}/{warehouseId}")]
        public async Task<ActionResult<bool>> LockPickingIfOpenCCSheetFound(int productId, int warehouseId)
        {
            if (productId > 0 && warehouseId > 0)
            {
                return await _ccServices.CheckIfWeHaveAnOpenCCSheet(productId, warehouseId);
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CCSheet> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        public async Task<ActionResult<CCSheet>> Post(CCSheet obj)
        {
            return await _ccServices.CreateCCSheet(obj);
        }

        [HttpPost]
        [Route("add_new")]
        public async Task<ActionResult<CCSheetItem>> AddNew(CCSheetItem items)
        {
            var newObj = await _ccServices.AddNew(items);
            await _ccServices.AddCCSheetCountHistory(newObj);
            return newObj;
        }

        [HttpPost]
        [Route("save_ccsheet")]
        public async Task<ActionResult<bool>> SaveCCSheet(CCSheetSaveModel model)
        {
            return await _ccServices.SaveCCSheet(model, Constants.CCSHEET_STATE_ON_GOING, false);
        }

        [HttpPost]
        [Route("complete_ccsheet")]
        public async Task<ActionResult<bool>> CompleteCCSheet(CCSheetSaveModel model)
        {
            return await _ccServices.SaveCCSheet(model, Constants.CCSHEET_STATE_COMPLETED, true);
        }

        [HttpPost]
        [Route("save_counted/{id}")]
        public async Task<ActionResult<CCSheetSaveCountedModel>> SaveCounted(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<CCSheetItem> ccItemsManipulations, int id, decimal? count)
        {

            var obj = await ccItemsManipulations.GetById(id);
            if (obj != null)
            {
                obj.Counted = count;
                obj.Updated_On = DateTime.Now;
                obj.Updated_By = authServices.GetUserId();
                var updatedObj = await ccItemsManipulations.Update(obj, new Dictionary<string, object>());

                await _ccServices.AddCCSheetCountHistory(updatedObj);

                CCSheetSaveCountedModel result = new CCSheetSaveCountedModel();
                result.CCSheetItem = updatedObj;
                var anyNotCountedRecords = await ccItemsManipulations.GetMultiple(x => x.CCSheetId == obj.CCSheetId && (x.Counted == null || x.LocationId == 0));
                if (anyNotCountedRecords != null && anyNotCountedRecords.Count() > 0)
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
        public async Task<ActionResult<CCSheetItem>> SaveCountedForPWA(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<CCSheetItem> ccItemsManipulations,
                int id, decimal count, int isContinueCouting)
        {
            var obj = await ccItemsManipulations.GetById(id);
            if (obj != null)
            {
                if (isContinueCouting == 1)
                {
                    if (obj.Counted == null) obj.Counted = 0;
                    obj.Counted += count;
                }
                else obj.Counted = count;
                obj.Updated_On = DateTime.Now;
                obj.Updated_By = authServices.GetUserId();
                var updatedObj = await ccItemsManipulations.Update(obj, new Dictionary<string, object>());

                await _ccServices.AddCCSheetCountHistory(updatedObj);

                return updatedObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_adjustment_order/{id}")]
        public async Task<ActionResult<CreateAdjustmentOrderModel>> CreateAdjustmentOrder([FromServices] IDBRepository<CCSheetItem> ccItemsManipulation,
            [FromServices] IDBRepository<Stock> stockManipulation,
            [FromServices] IDBRepository<Product> productManipulation,
            [FromServices] IDBRepository<WarehouseLocation> locationManipulation,
            int id)
        {
            CreateAdjustmentOrderModel createAdjustmentOrderModel = new CreateAdjustmentOrderModel();
            var obj = await _commonManipulations.GetById(id);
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
                var allCcItems = await ccItemsManipulation.GetMultiple(x => x.CCSheetId == obj.Id);
                var allStocks = await stockManipulation.GetAll();
                var allProducts = await productManipulation.GetAllWithProjection<DTO_ProductSimplifiedModelWithMinStockAndBatchRequired>();
                var allLocations = await locationManipulation.GetAll();
                foreach (var item in allCcItems)
                {
                    if (item.OnStock != item.Counted)
                    {
                        WarehouseOrderItemsModelForPwa orderItem = new WarehouseOrderItemsModelForPwa();
                        orderItem.ProductId = item.ProductId;
                        decimal counted = item.Counted ?? 0;
                        orderItem.Qty = counted - item.OnStock;
                        orderItem.ReceivedQty = item.Counted - item.OnStock;
                        orderItem.LocationId = item.LocationId;
                        orderItem.CostPrice = item.CostPrice;
                        orderItem.CostPriceNOK = item.CostPrice;
                        orderItem.Discounted = item.CostPrice;
                        orderItem.DiscountedNOK = item.CostPrice;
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
        public async Task<ActionResult<WarehouseOrder>> SaveAdjustmentOrder([FromServices] IStockServices stockServices, SaveAdjustmentOrderModel saveAdjustmentOrderModel)
        {
            var obj = await _commonManipulations.GetById(saveAdjustmentOrderModel.CCSheetId);
            if (obj != null)
            {
                var orderExistsAlready = await _orderManipulations.GetSingle(x => x.CCSheet_Id != null && x.CCSheet_Id == obj.Id);
                if (orderExistsAlready != null)
                {
                    throw new Exception("Adjustment order is already created for this CCSheet!");
                }

                saveAdjustmentOrderModel.Order.Number = await GetOrderNumber();
                saveAdjustmentOrderModel.Order.CCSheet_Id = obj.Id;
                var orderObj = await _orderManipulations.Add(saveAdjustmentOrderModel.Order);
                if (orderObj != null)
                {
                    await stockServices.UpdateStockAndAddItems(orderObj.Id, saveAdjustmentOrderModel.OrderItems, false, false);
                    //increase edit count of cc sheet obj
                    obj.EditCount++;
                    obj.Status = Constants.CCSHEET_STATE_COMPLETED_AND_ADJUSTED;
                    await _commonManipulations.Update(obj, new Dictionary<string, object>());
                }

                return orderObj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<CCSheet>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.ModifiedOn = DateTime.Now;
                return await _commonManipulations.Update(obj, parameters);
            }
            else
            {
                return NotFound();
            }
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

        [HttpPost]
        [Route("generate_pdf")]
        public ActionResult<string> GeneratePdf(HtmlContentModel htmlContent)
        {
            return Path.GetFileName(GeneratePdfReport(htmlContent));
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<CCSheetPaginationModel>>> PaginateAndFilter(
           [FromServices] IDBProcedureRepository dBProcedureRepository,
           [FromServices] IWarehouseServices warehousServices,
           CCSheetListPaginationRequest paginationRequest)
        {
            var myWarehouses = await warehousServices.GetMyWarehouses();
            if (myWarehouses != null && myWarehouses.Count() > 0)
            {
                int start = 0;
                int length = 10;
                string searchTerm = string.Empty;

                int sortOrder = 0;//0 - ASC , 1 - DESC
                if (paginationRequest.descending)
                {
                    sortOrder = 1;
                }

                start = paginationRequest.page;
                length = paginationRequest.rowsPerPage;

                if (!string.IsNullOrEmpty(paginationRequest.search))
                {
                    searchTerm = paginationRequest.search;
                }

                DynamicParameters parameters = new DynamicParameters();

                // Warehouse filter
                var Warehouses = string.Empty;
                if (paginationRequest.Warehouses != null && paginationRequest.Warehouses.Any())
                {
                    Warehouses = JsonConvert.SerializeObject(paginationRequest.Warehouses);
                } else
                {
                    var myWarehousesIds = myWarehouses.Select(x => x.Id).ToList();
                    Warehouses = JsonConvert.SerializeObject(myWarehousesIds);
                }
                parameters.Add("@warehouses", Warehouses);

                // Status filter
                var Statuses = string.Empty;
                if (paginationRequest.Statuses != null && paginationRequest.Statuses.Any())
                {
                    Statuses = JsonConvert.SerializeObject(paginationRequest.Statuses);
                }
                parameters.Add("@statuses", Statuses);

                parameters.Add("@search", searchTerm);
                PaginationResponse<CCSheetPaginationModel> paginationResult = new PaginationResponse<CCSheetPaginationModel>();

                if (length < 0) length = Int32.MaxValue;

                if (length == 0)
                {
                    length = 1;//for safety
                }

                int offset = (start * length) - length;
                if (offset < 0)
                {
                    offset = 0;
                }

                parameters.Add("@offset", offset);
                parameters.Add("@limit", length);

                parameters.Add("@sortcolumn", paginationRequest.sortBy);
                parameters.Add("@order", sortOrder);

                paginationResult.items = await dBProcedureRepository.PaginateCCSheetList(parameters);
                paginationResult.total = paginationResult.items == null || paginationResult.items.Count() == 0 ? 0 : paginationResult.items.FirstOrDefault().Total;
                return paginationResult;
            }
            else
            {
                return new PaginationResponse<CCSheetPaginationModel>();
            }
        }

        private string GeneratePdfReport(HtmlContentModel contentModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            if (string.IsNullOrEmpty(contentModel.VisibleFileName) && !string.IsNullOrEmpty(contentModel.FileName))
            {
                contentModel.VisibleFileName = contentModel.FileName;
            }
            string fileNameWrapper = string.IsNullOrEmpty(contentModel.VisibleFileName) ? "report_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") : contentModel.VisibleFileName;
            string filePath = tempDir + fileNameWrapper + ".pdf";

            var footerTemplateFile = _hostingEnvironment.WebRootPath + "/PdfTemplates/CCSheetPageCountFooter.txt";
            var footerText = string.Empty;
            //Read License template file 
            using (var sr = new StreamReader(footerTemplateFile, Encoding.UTF8))
            {
                footerText = sr.ReadToEnd();
            }

            string htmlContent = CommonHelper.Base64Decode(contentModel.Content);
            var view = contentModel.IsLandscape ? PdfPageOrientation.Landscape : PdfPageOrientation.Default;
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                Orientation = view,
                Margins = new PdfPageMargins() { Top = 18 },
                PdfToolPath = _configuration["WkHtmlExePath"],
                PageHeaderHtml = "<html></html>",
                PageFooterHtml = footerText
            });

            return filePath;
        }

        private async Task<string> GetOrderNumber()
        {
            string number = string.Empty;
            var prefix = _configuration["OrderNumberPrefix"];
            int numStarts = 1000;
            var allOrders = await _orderManipulations.GetAllWithProjection<DTO_WarehouseOrderSimplifiedModel>();
            if (allOrders != null && allOrders.Any())
            {
                List<int> numbersList = new List<int>();
                foreach (var item in allOrders)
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
                if (numbersList.Any())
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