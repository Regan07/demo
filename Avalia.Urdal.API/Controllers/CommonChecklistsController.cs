using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CommonChecklistsController : ControllerBase
    {
        private readonly IDBRepository<CommonChecklist> _dBRepository;
        public CommonChecklistsController(IDBRepository<CommonChecklist> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public ActionResult<List<CommonChecklist>> Get()
        {
            return _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<CommonChecklist> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CommonChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CommonChecklist>> Post(
            [FromServices] IAuthServices authServices,
            CommonChecklist obj)
        {
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<CommonChecklist> Put(
             [FromServices] IAuthServices authServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var updatedOnVar = nameof(EquipmentChecklist.Updated_On).ToLower();
                if (parameters.ContainsKey(updatedOnVar))
                {
                    parameters[updatedOnVar] = DateTime.Now;
                }
                else
                {
                    obj.Updated_On = DateTime.Now;
                }
                var updatedByVar = nameof(EquipmentChecklist.Updated_By).ToLower();
                if (parameters.ContainsKey(updatedByVar))
                {
                    parameters[updatedByVar] = authServices.GetUserId();
                }
                obj.Updated_On = DateTime.Now;
                obj.Updated_By = authServices.GetUserId();
                var newObj = _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        
    }
}