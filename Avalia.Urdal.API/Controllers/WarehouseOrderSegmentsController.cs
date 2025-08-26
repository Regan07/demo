using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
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
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderSegmentsController : ControllerBase
    {
        private readonly IWarehouseOrderSegmentServices _warehouseOrderSegmentServices;
        public WarehouseOrderSegmentsController(IWarehouseOrderSegmentServices warehouseOrderSegmentServices)
        {
            _warehouseOrderSegmentServices = warehouseOrderSegmentServices;
        }

        [HttpGet]
        public async Task<IEnumerable<WarehouseOrderSegment>> Get()
        {
            return await _warehouseOrderSegmentServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseOrderSegment>> Get(int id)
        {
            var obj = await _warehouseOrderSegmentServices.GetById(id);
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
            [FromServices] IPDOData<WarehouseOrderSegment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseOrderSegment>> Post(WarehouseOrderSegment obj)
        {
            var newObj = await _warehouseOrderSegmentServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WarehouseOrderSegment>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _warehouseOrderSegmentServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _warehouseOrderSegmentServices.Update(obj, parameters);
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
            var obj = await _warehouseOrderSegmentServices.GetById(id);
            if (obj != null)
            {
                return await _warehouseOrderSegmentServices.Delete(obj);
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
                return await _warehouseOrderSegmentServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
