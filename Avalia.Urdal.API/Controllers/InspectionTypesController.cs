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
    public class InspectionTypesController : ControllerBase
    {
        private readonly IInspectionControlTypeServices _inspectionControlTypeServices;
        public InspectionTypesController(IInspectionControlTypeServices inspectionControlTypeServices)
        {
            _inspectionControlTypeServices = inspectionControlTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<InspectionControlType>> Get()
        {
            return await _inspectionControlTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InspectionControlType>> Get(int id)
        {
            var obj = await _inspectionControlTypeServices.GetById(id);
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
            [FromServices] IPDOData<InspectionControlType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<InspectionControlType>> Post(InspectionControlType obj)
        {
            var newObj = await _inspectionControlTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InspectionControlType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _inspectionControlTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _inspectionControlTypeServices.Update(obj, parameters);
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
            var obj = await _inspectionControlTypeServices.GetById(id);
            if (obj != null)
            {
                var totalTypes = await _inspectionControlTypeServices.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection type");
                }
                return await _inspectionControlTypeServices.Delete(obj);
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
                var totalTypes = await _inspectionControlTypeServices.GetTotalCount();
                if (totalTypes == 1)
                {
                    throw new Exception("Can't delete the default inspection type");
                }
                return await _inspectionControlTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}