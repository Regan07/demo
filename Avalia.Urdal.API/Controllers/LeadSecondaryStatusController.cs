using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.API.Filters;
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
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class LeadSecondaryStatusController : Controller
    {
        private readonly ILeadSecondaryStatusServices _leadSecondaryStatusServices;
        public LeadSecondaryStatusController(ILeadSecondaryStatusServices leadSecondaryStatusServices)
        {
            _leadSecondaryStatusServices = leadSecondaryStatusServices;
        }

        [HttpGet]
        public async Task<IEnumerable<LeadSecondaryStatus>> Get()
        {
            return await _leadSecondaryStatusServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LeadSecondaryStatus>> Get(int id)
        {
            var obj = await _leadSecondaryStatusServices.GetById(id);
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<LeadSecondaryStatus> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<LeadSecondaryStatus>> Post(LeadSecondaryStatus obj)
        {
            var newObj = await _leadSecondaryStatusServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<LeadSecondaryStatus>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _leadSecondaryStatusServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _leadSecondaryStatusServices.Update(obj, parameters);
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
            var obj = await _leadSecondaryStatusServices.GetById(id);
            if (obj != null)
            {
                return await _leadSecondaryStatusServices.Delete(obj);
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
                return await _leadSecondaryStatusServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
