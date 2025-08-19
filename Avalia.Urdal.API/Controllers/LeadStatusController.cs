using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class LeadStatusController : Controller
    {
        private readonly ILeadStatusServices _commonManipulations;
        public LeadStatusController(ILeadStatusServices commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [PublicEndpoint]
        [HttpGet]
        public async Task<ActionResult<List<LeadStatus>>> Get()
        {
            var listOfLeadStatus = await _commonManipulations.GetAll();
            return listOfLeadStatus.ToList();
        }

        [PublicEndpoint]
        [HttpGet("{id}")]
        public async Task<ActionResult<LeadStatus>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<LeadStatus> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [PublicEndpoint]
        [HttpPost]
        public async Task<ActionResult<LeadStatus>> Post(LeadStatus obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [PublicEndpoint]
        [HttpPut("{id}")]
        public async Task<ActionResult<LeadStatus>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [PublicEndpoint]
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

        [PublicEndpoint]
        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
