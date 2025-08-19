using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class TimeRangeController : ControllerBase
    {
        private readonly ITimeRangeServices _timeRangeServices;
        public TimeRangeController(ITimeRangeServices timeRangeServices)
        {
            _timeRangeServices = timeRangeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<TimeRange>> Get()
        {
            return await _timeRangeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TimeRange>> Get(int id)
        {
            var obj = await _timeRangeServices.GetById(id);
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
            [FromServices] IPDOData<TimeRange> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TimeRange>> Post(TimeRange obj)
        {
            var newObj = await _timeRangeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TimeRange>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _timeRangeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _timeRangeServices.Update(obj, parameters);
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
            var obj = await _timeRangeServices.GetById(id);
            if (obj != null)
            {
                return await _timeRangeServices.Delete(obj);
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
                return await _timeRangeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
