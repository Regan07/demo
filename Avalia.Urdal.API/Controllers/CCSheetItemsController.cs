using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CCSheetItemsController : ControllerBase
    {
        private readonly IDBRepository<CCSheetItem> _dBRepository;
        public CCSheetItemsController(IDBRepository<CCSheetItem> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<CCSheetItem>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CCSheetItem>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CCSheetItem> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<CCSheetItemPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            CCSheetPaginationRequest paginationRequest)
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
            parameters.Add("@ccsheet_id", paginationRequest.CCSheetId);
            parameters.Add("@location_id", paginationRequest.LocationId);
            int getOnlyMismatching = 0;
            if (paginationRequest.GetOnlyMismatching)
            {
                getOnlyMismatching = 1;
            }
            parameters.Add("@get_only_mismatching", getOnlyMismatching);
            parameters.Add("@search", searchTerm);
            PaginationResponse<CCSheetItemPaginationModel> paginationResult = new PaginationResponse<CCSheetItemPaginationModel>();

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

            paginationResult.items = await dBProcedureRepository.PaginateCCSheetItem(parameters);
            paginationResult.total = paginationResult.items == null || paginationResult.items.Count() == 0 ? 0 : paginationResult.items.FirstOrDefault().Total;
            return paginationResult;
        }

        [HttpPost]
        public async Task<ActionResult<CCSheetItem>> Post(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Product> productsRepository,
            CCSheetItem obj)
        {
            var ccsheetItems = await _dBRepository.GetMultiple(x => x.CCSheetId == obj.CCSheetId && x.ProductId == obj.ProductId && x.LocationId == obj.LocationId);
            if (ccsheetItems != null)
            {
                foreach (var item in ccsheetItems)
                {
                    if (!string.IsNullOrEmpty(item.BatchNumber))
                    {
                        if (item.BatchNumber == obj.BatchNumber)
                        {
                            throw new Exception("An item exists with same location and batchnumber!");
                        }
                    }
                    else if (string.IsNullOrEmpty(obj.BatchNumber) && string.IsNullOrEmpty(item.BatchNumber))
                    {
                        throw new Exception("An item exists with same location!");
                    }
                }
            }

            var productObj = await productsRepository.GetById(obj.ProductId);
            if (productObj != null)
            {
                if (obj.CostPrice == null || obj.CostPrice == 0)
                {
                    obj.CostPrice = productObj.CostPrice;
                }
                obj.SalesPrice = productObj.SalesPrice ?? 0;
            }

            obj.Created_By = authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CCSheetItem>> Put(int id,
            [FromServices] IAuthServices authServices,
            [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                newObj.Updated_By = authServices.GetUserId();
                newObj.Updated_On = DateTime.Now;

                newObj = await _dBRepository.Update(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
        [HttpPost]
        [Route("get_sheet_items")]
        public async Task<ActionResult<CCSheetItem>> GetSheetItems(CCSheetItemsFilter ccsheetItemsFilter,
           [FromServices] IDBRepository<Product> productsRepository, [FromServices] IDBRepository<WarehouseLocation> _warehouseLocationManipulations)
        {
            if (ccsheetItemsFilter.CCSheetId != 0)
            {
                var ccsheetItem = await _dBRepository.GetById(ccsheetItemsFilter.CCSheetId);
                return ccsheetItem;
            }
            else if (!string.IsNullOrEmpty(ccsheetItemsFilter.LocationName))
            {
                var warehouseLocations = _warehouseLocationManipulations.GetSingle(x => x.Name == ccsheetItemsFilter.LocationName);
                var ccsheetItem = await _dBRepository.GetSingle(x => x.ProductId == ccsheetItemsFilter.ProductId && x.BatchNumber == ccsheetItemsFilter.BatchNumber && warehouseLocations.Id == x.LocationId);
                return ccsheetItem;
            }
            else if (!string.IsNullOrEmpty(ccsheetItemsFilter.ProductBarCode) || !string.IsNullOrEmpty(ccsheetItemsFilter.ProductNumber) || ccsheetItemsFilter.ProductId != 0)
            {
                var productObj = await productsRepository.GetSingle(x => x.Barcode == ccsheetItemsFilter.ProductBarCode || x.Number == ccsheetItemsFilter.ProductNumber || x.Id == ccsheetItemsFilter.ProductId);
                CCSheetItem ccsheetProductItem;
                if (productObj != null)
                {
                    ccsheetProductItem = await _dBRepository.GetSingle(x => x.LocationId == ccsheetItemsFilter.LocationId && x.BatchNumber == ccsheetItemsFilter.BatchNumber && x.ProductId == productObj.Id);

                }
                else
                {
                    ccsheetProductItem = await _dBRepository.GetSingle(x => x.LocationId == ccsheetItemsFilter.LocationId && x.BatchNumber == ccsheetItemsFilter.BatchNumber);
                }
                return ccsheetProductItem;
            }
            else
            {
                return NotFound();
            }
        }
    }
}