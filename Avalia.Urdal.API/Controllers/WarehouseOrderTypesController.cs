using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderTypesController : ControllerBase
    {
        private readonly IWarehouseOrderTypeServices _warehouseOrderTypeServices;
        public WarehouseOrderTypesController(IWarehouseOrderTypeServices warehouseOrderTypeServices)
        {
            _warehouseOrderTypeServices = warehouseOrderTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<WarehouseOrderType>> Get()
        {
            return await _warehouseOrderTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOrderType>> Get(int id)
        {
            var obj = await _warehouseOrderTypeServices.GetById(id);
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
            [FromServices] IPDOData<WarehouseOrderType> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseOrderType>> Post(WarehouseOrderType obj)
        {
            var newObj = await _warehouseOrderTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WarehouseOrderType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _warehouseOrderTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _warehouseOrderTypeServices.Update(obj, parameters);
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
            var obj = await _warehouseOrderTypeServices.GetById(id);
            if (obj != null)
            {
                return await _warehouseOrderTypeServices.Delete(obj);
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
                return await _warehouseOrderTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
