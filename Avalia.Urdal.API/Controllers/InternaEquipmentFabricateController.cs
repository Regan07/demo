using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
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
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InternalEquipmentFabricateController : ControllerBase
    {
        private readonly IInternalEquipmentFabricateServices _services;
        public InternalEquipmentFabricateController(
            IInternalEquipmentFabricateServices services)
        {
            _services = services;
        }

        [HttpGet]
        public async Task<IEnumerable<InternalEquipmentFabricate>> Get()
        {
            var result = await _services.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InternalEquipmentFabricate>> Get(int id)
        {
            var obj = await _services.GetById(id);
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
            [FromServices] IPDOData<InternalEquipmentFabricate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<InternalEquipmentFabricate>> GetActive(MultipleIntIds ids)
        {
            return await _services.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<InternalEquipmentFabricate>> Post(InternalEquipmentFabricate obj)
        {
            var newObj = await _services.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InternalEquipmentFabricate>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _services.GetById(id);
            if (obj != null)
            {
                var newObj = await _services.Update(obj, parameters);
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
            var obj = await _services.GetById(id);
            if (obj != null)
            {
                return await _services.Delete(obj);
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
                return await _services.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}