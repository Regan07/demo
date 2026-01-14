using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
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

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class TimerController : ControllerBase
    {
        private readonly IDBRepository<Timer> _commonManipulations;
        private readonly ITimerServices _timerServices;

        public TimerController(
            IDBRepository<Timer> commonManipulations,
            ITimerServices timerServices
        )
        {
            _commonManipulations = commonManipulations;
            _timerServices = timerServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Timer>> Get()
        {
            var list = await _commonManipulations.GetAll();
            return list;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Timer>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Timer> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Timer>> Post(Timer obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Timer>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [HttpPost]
        [Route("toggle")]
        public async Task<ActionResult<TimerWithDateTimeNow>> Toggle([FromServices] IMapper mapper, TimerCheckRequest request)
        {
            var obj = await _timerServices.ToggleTimer(request.ModuleId, request.RecordId, request.UserId, request.StoppedBySystem ?? false, request.WorkTypeId);
            var data = mapper.Map<TimerWithDateTimeNow>(obj);
            if (data != null)
            {
                data.DateTimeNow = DateTime.Now;
            }
            return data;
        }

        [HttpPost]
        [Route("check")]
        public async Task<ActionResult<TimerWithDateTimeNow>> Check([FromServices] IMapper mapper, TimerCheckRequest request)
        {
            var obj = await _timerServices.HaveActiveTimer(request.UserId);
            var data = mapper.Map<TimerWithDateTimeNow>(obj);
            if (data != null)
            {
                data.DateTimeNow = DateTime.Now;
            }
            return data;
        }
    }
}
