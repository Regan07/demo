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
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentInspectionTypesController : ControllerBase
    {
        private readonly IDBRepository<EquipmentInspectionType> _commonManipulations;
        public EquipmentInspectionTypesController(IDBRepository<EquipmentInspectionType> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentInspectionType>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentInspectionType>> Get(int id)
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
            [FromServices] IPDOData<EquipmentInspectionType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentInspectionType>> Post(EquipmentInspectionType obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpGet]
        [Route("get_by_equipment/{equipment_id}")]
        public async Task<IEnumerable<EquipmentInspectionType>> GetByEquipment(int equipment_id)
        {
            var obj = await _commonManipulations.GetMultiple(x => x.EquipmentId == equipment_id);
            return obj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<EquipmentInspectionType>>> BulkUpdate(int id, [FromBody] List<EquipmentInspectionType> list)
        {
            var result = new List<EquipmentInspectionType>();
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].EquipmentId != 0)
                    {
                        list[i].EquipmentId = id;
                        var obj = new EquipmentInspectionType();
                        if (list[i].Id != 0)
                        {
                            obj = await _commonManipulations.Update(list[i]);
                        }
                        else
                        {
                            obj = await _commonManipulations.Add(list[i]);
                        }
                        result.Add(obj);
                    }
                }
            }
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentInspectionType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
    }
}