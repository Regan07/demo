using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class InspectionWorkTypesController : ControllerBase
    {
        private readonly IInspectionWorkTypeServices _inspectionWorkTypeServices;
        public InspectionWorkTypesController(IInspectionWorkTypeServices inspectionWorkTypeServices)
        {
            _inspectionWorkTypeServices = inspectionWorkTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<InspectionWorkType>> Get()
        {
            return await _inspectionWorkTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InspectionWorkType>> Get(int id)
        {
            var obj = await _inspectionWorkTypeServices.GetById(id);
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
            [FromServices] IPDOData<InspectionWorkType> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<InspectionWorkType>> Post(InspectionWorkType obj)
        {
            var newObj = await _inspectionWorkTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InspectionWorkType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _inspectionWorkTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _inspectionWorkTypeServices.Update(obj, parameters);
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
            var obj = await _inspectionWorkTypeServices.GetById(id);
            if (obj != null)
            {
                var totalTypes = await _inspectionWorkTypeServices.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection work type");
                }
                return await _inspectionWorkTypeServices.Delete(obj);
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
                var totalTypes = await _inspectionWorkTypeServices.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection work type");
                }
                return await _inspectionWorkTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
