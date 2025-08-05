using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class ChecklistCommentsController : Controller
    {
        private readonly IDBRepository<ChecklistComment> _commonManipulations;
        public ChecklistCommentsController(IDBRepository<ChecklistComment> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ChecklistComment>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.ChecklistId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChecklistComment>> Get(int id)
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

        [HttpGet("get_by_checklist/{id}")]
        public async Task<ChecklistComment> GetByChecklist(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.ChecklistId == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return new ChecklistComment();
            }
        }

        [HttpPost]
        public async Task<ActionResult<ChecklistComment>> Post(ChecklistComment obj, [FromServices] IAuthServices authServices)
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
        public async Task<ActionResult<ChecklistComment>> Put(int id, [FromBody] Dictionary<string, object> parameters, [FromServices] IAuthServices authServices)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                var updateDataModel = CommonHelper.Clone(newObj);
                updateDataModel.UpdatedOn = DateTime.Now;
                updateDataModel.UpdatedBy = authServices.GetUserId();

                updateDataModel = await _commonManipulations.Update(updateDataModel);
                return updateDataModel;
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
