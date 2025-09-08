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
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.BLL;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectStatusListsController : ControllerBase
    {

        private readonly IProjectStatusListServices _projectStatusListServices;
        public ProjectStatusListsController(IProjectStatusListServices projectStatusListServices)
        {
            _projectStatusListServices = projectStatusListServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ProjectStatusList>> Get()
        {
            return await _projectStatusListServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectStatusList>> Get(int id)
        {
            var obj = await _projectStatusListServices.GetById(id);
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
            [FromServices] IPDOData<ProjectStatusList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProjectStatusList>> Post(ProjectStatusList obj)
        {
            var newObj = await _projectStatusListServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectStatusList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _projectStatusListServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _projectStatusListServices.Update(obj, parameters);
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
            var obj = await _projectStatusListServices.GetById(id);
            if (obj != null)
            {
                return await _projectStatusListServices.Delete(obj);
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
                return await _projectStatusListServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
