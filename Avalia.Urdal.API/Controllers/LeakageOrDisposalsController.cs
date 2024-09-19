using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.DAL;
using Avalia.Urdal.API.Services.Interfaces;
using NuGet.Common;
using System;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class LeakageOrDisposalsController : ControllerBase
    {
        private readonly IDBRepository<ChecklistLeakageOrRepair> _commonManipulations;
        private readonly IDBRepository<User> _userManipulations;
        private readonly IAuthServices _authServices;
        public LeakageOrDisposalsController(IDBRepository<ChecklistLeakageOrRepair> commonManipulations,
                IDBRepository<User> userManipulations,
                IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _userManipulations = userManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ChecklistLeakageOrRepair>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.ChecklistId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChecklistLeakageOrRepair>> Get(int id)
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
            [FromServices] IPDOData<ChecklistLeakageOrRepair> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpGet]
        [Route("get_by_checklist_and_module/{checklistId}/{moduleId}")]
        public async Task<IEnumerable<ChecklistLeakageOrRepair>> GetByChecklistAndModule(int checklistId, int moduleId)
        {
            return await _commonManipulations.GetMultiple(x => x.ChecklistId == checklistId && x.ModuleId == moduleId);
        }

        [HttpPost]
        public async Task<ActionResult<ChecklistLeakageOrRepair>> Post(ChecklistLeakageOrRepair obj)
        {
            obj.UpdatedBy = _authServices.GetUserId();
            obj.UpdatedOn = DateTime.Now;
            if (obj.Id == 0)
            {
                obj.CreatedBy = _authServices.GetUserId();
                obj.CreatedOn = DateTime.Now;
                return await _commonManipulations.Add(obj);
            } else
            {
                var data = await _commonManipulations.GetById(obj.Id);
                obj.CreatedOn = data.CreatedOn;
                obj.CreatedBy = data.CreatedBy;
                return await _commonManipulations.Update(obj);
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task Post(List<ChecklistLeakageOrRepair> objs)
        {
            if (objs != null)
            {
                foreach (var obj in objs)
                {
                    obj.UpdatedBy = _authServices.GetUserId();
                    obj.UpdatedOn = DateTime.Now;
                    if (obj.Id == 0)
                    {
                        obj.CreatedBy = _authServices.GetUserId();
                        obj.CreatedOn = DateTime.Now;
                        await _commonManipulations.Add(obj);
                    }
                    else
                    {
                        var data = await _commonManipulations.GetById(obj.Id);
                        obj.CreatedOn = data.CreatedOn;
                        obj.CreatedBy = data.CreatedBy;
                        await _commonManipulations.Update(obj);
                    }
                }
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ChecklistLeakageOrRepair>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
