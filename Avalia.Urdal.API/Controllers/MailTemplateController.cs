using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailTemplateController : Controller
    {
        private readonly IDBRepository<MailTemplate> _commonManipulations;
        public MailTemplateController(IDBRepository<MailTemplate> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<MailTemplate>>> Get()
        {
            var listOfWorkflowStates = await _commonManipulations.GetAll();
            return listOfWorkflowStates.OrderBy(x => x.Title).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailTemplate>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<MailTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<MailTemplate>> Post(MailTemplate obj,
            [FromServices] IAuthServices authServices)
        {
            if (obj != null)
            {
                obj.CreatedOn = DateTime.Now;
                obj.CreatedBy = authServices.GetUserId();
                obj.UpdatedOn = DateTime.Now;
                obj.UpdatedBy = authServices.GetUserId();
            }
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MailTemplate>> Put(int id, [FromBody] Dictionary<string, object> parameters,
            [FromServices] IAuthServices authServices)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = authServices.GetUserId();
                var updated = await _commonManipulations.Update(updateDataModel);
                return updated;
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
