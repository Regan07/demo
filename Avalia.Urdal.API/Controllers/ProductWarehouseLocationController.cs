using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
    public class ProductWarehouseLocationController : ControllerBase
    {

        private readonly IDBRepository<ProductWarehouseLocation> _commonManipulations;
        public ProductWarehouseLocationController(IDBRepository<ProductWarehouseLocation> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductWarehouseLocation>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductWarehouseLocation>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_by_product/{product_id}")]
        public async Task<ActionResult<List<ProductWithDefaultLocation>>> GetByProduct(
            [FromServices] IDBRepository<Warehouse> warehouseManipulation,
            [FromServices] IDBRepository<WarehouseLocation> locationManipulation,
            int product_id)
        {
            var warehouses = await warehouseManipulation.GetAll();
            var locations = await locationManipulation.GetAll();
            List<ProductWithDefaultLocation> result = new List<ProductWithDefaultLocation>();
            var defaultLocations = await _commonManipulations.GetMultiple(x => x.ProductId == product_id);
            foreach (var defaultLocation in defaultLocations)
            {
                var cloneObj = JsonConvert.SerializeObject(defaultLocation);
                ProductWithDefaultLocation productWithDefault = new ProductWithDefaultLocation();
                productWithDefault = JsonConvert.DeserializeObject<ProductWithDefaultLocation>(cloneObj);
                var warehouseObj = warehouses.FirstOrDefault(x => x.Id == productWithDefault.WarehouseId);
                if (warehouseObj != null)
                {
                    productWithDefault.WarehouseName = warehouseObj.Name;
                }
                var locationObj = locations.FirstOrDefault(x => x.Id == productWithDefault.LocationId);
                if (locationObj != null)
                {
                    productWithDefault.LocationName = locationObj.Name;
                }
                productWithDefault.Locations = locations.Where(x => x.WarehouseId == defaultLocation.WarehouseId).ToList();
                result.Add(productWithDefault);
            }
            return result;
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<ProductWarehouseLocation> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        await _commonManipulations.Update(list[i]);
                    }
                    else
                    {
                        await _commonManipulations.Add(list[i]);
                    }
                }
            }
            return true;
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<ProductWarehouseLocation> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductWarehouseLocation>> Post(ProductWarehouseLocation obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductWarehouseLocation>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
