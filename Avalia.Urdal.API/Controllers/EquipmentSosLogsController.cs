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
    public class EquipmentSosLogsController : ControllerBase
    {
        private readonly IDBRepository<EquipmentSosLog> _dbRepo;
        public EquipmentSosLogsController(IDBRepository<EquipmentSosLog> dbRepo)
        {
            _dbRepo = dbRepo;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentSosLog>> Get()
        {
            var result = await _dbRepo.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentSosLog>> Get(int id)
        {
            var obj = await _dbRepo.GetById(id);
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
            [FromServices] IPDOData<EquipmentSosLog> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentSosLog>> Post(EquipmentSosLog obj)
        {
            var newObj = await _dbRepo.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentSosLog>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dbRepo.GetById(id);
            if (obj != null)
            {
                var newObj = await _dbRepo.Update(obj, parameters);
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
            var obj = await _dbRepo.GetById(id);
            if (obj != null)
            {
                return await _dbRepo.Delete(obj);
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
                return await _dbRepo.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
