using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductUnitMatrixController : ControllerBase
    {

        private readonly IDBRepository<UnitMatrix> _commonManipulations;
        public ProductUnitMatrixController(IDBRepository<UnitMatrix> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<UnitMatrix>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_product/{product_id}")]
        public async Task<IEnumerable<UnitMatrix>> GetByProduct(int product_id)
        {
            return await _commonManipulations.GetMultiple(x => x.ProductId != null && x.ProductId == product_id);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<UnitMatrix>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<UnitMatrix> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_unitmatrixes_for_supplier_order/{supplier_order_id}")]
        public async Task<List<UnitMatrixViewModel>> GetUnitMatrixForSupplierOrder(
            [FromServices] IDBRepository<WarehouseOrderItem> warehouseOrderItemsRepository,
            [FromServices] IDBRepository<ProductUnit> productUnitsRepository,
            [FromServices] IMapper mapper,
            int supplier_order_id)
        {
            List<UnitMatrixViewModel> result = new List<UnitMatrixViewModel>();
            var productUnits = await productUnitsRepository.GetAll();
            var warehouseOrderItems = await warehouseOrderItemsRepository.GetMultipleWithProjection<DTO_WarehouseOrderSimplifiedModelOnlyWithProductId>(x =>x.OrderId == supplier_order_id);
            if(warehouseOrderItems != null && warehouseOrderItems.Any())
            {
                var productIds = warehouseOrderItems.Select(x => x.ProductId);
                var unitMatrixes = await _commonManipulations.GetMultiple(x => x.ProductId != null && productIds.Contains((int)x.ProductId));
                if(unitMatrixes != null && unitMatrixes.Any())
                {
                    foreach (var item in unitMatrixes)
                    {
                        var matrixViewModel = mapper.Map<UnitMatrixViewModel>(item); 
                        var productUnitObj = productUnits.FirstOrDefault(x => x.Id == matrixViewModel.UnitId);
                        if (productUnitObj != null)
                        {
                            matrixViewModel.ProductUnit_Name = productUnitObj.Name;
                        }
                        result.Add(matrixViewModel);
                    }
                }
                
            }
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<UnitMatrix>> Post(UnitMatrix obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<UnitMatrix>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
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
        [Route("bulk_save")]
        public async Task<ActionResult<List<UnitMatrix>>> BulkUpdate([FromBody] List<UnitMatrix> list)
        {
            var result = new List<UnitMatrix>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var obj = await _commonManipulations.Update(list[i]);
                        result.Add(obj);
                    }
                    else
                    {
                        var obj = await _commonManipulations.Add(list[i]);
                        result.Add(obj);
                    }
                }
            }
            return result;
        }
    }
}
