using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class DefaultTermAndContentController : ControllerBase
    {

        private readonly IDBRepository<DefaultTermAndContent> _commonManipulations;
        public DefaultTermAndContentController(IDBRepository<DefaultTermAndContent> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<DefaultTermAndContent>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DefaultTermAndContent>> Get(int id)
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
        [Route("get_multiple_by_location")]
        public async Task<IEnumerable<DefaultTermAndContent>> GetMultiple([FromBody] List<int> location_ids)
        {
            var objs = await _commonManipulations.GetMultiple(x => location_ids.Contains(x.LocationId));
            return objs;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DefaultTermAndContent> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DefaultTermAndContent>> Post(DefaultTermAndContent obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.LocationId == obj.LocationId);
            if(existingObj != null)
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
            else
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            
        }

    }
}
