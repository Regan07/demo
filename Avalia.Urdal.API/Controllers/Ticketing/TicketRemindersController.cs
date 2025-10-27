using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Filters;
using System.Linq;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketRemindersController : ControllerBase
    {
        private readonly IDBRepository<TicketReminder> _dBRepository;
        private readonly IAuthServices _authServices;
        private readonly ITicketReminderHangfireServices _ticketReminderHangfireServices;
        public TicketRemindersController(IDBRepository<TicketReminder> dBRepository,
                                        IAuthServices authServices,
                                        ITicketReminderHangfireServices ticketReminderHangfireServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            _ticketReminderHangfireServices = ticketReminderHangfireServices;
        }

        [HttpGet("get_by_ticket/{ticket_id}")]
        public async Task<ActionResult<List<TicketReminder>>> GetByTicket(int ticket_id)
        {
            var result = await _dBRepository.GetMultiple(x => x.Ticket_Id == ticket_id);
            return result.OrderBy(x => x.Modified_At).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketReminder>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<TicketReminder> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TicketReminder>> Post(TicketReminder obj)
        {
            obj.Created_At = DateTime.Now;
            var newObj = await _dBRepository.Add(obj);

            string jobId = _ticketReminderHangfireServices.ScheduleTicketReminder(newObj, _authServices.GetDbName());
            newObj.HangfireJobId = jobId;
            newObj = await _dBRepository.Update(newObj);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TicketReminder>> Put(int id, [FromBody] TicketReminder model)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                model.Modified_At = DateTime.Now;
                var newObj = await _dBRepository.Update(model);

                string jobId = _ticketReminderHangfireServices.ScheduleTicketReminder(newObj, _authServices.GetDbName());
                newObj.HangfireJobId = jobId;
                newObj = await _dBRepository.Update(newObj);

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
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (!string.IsNullOrEmpty(obj.HangfireJobId))
                {
                    Hangfire.BackgroundJob.Delete(obj.HangfireJobId);
                }

                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIds ids)
        {
            if (ids != null && ids.ids != null)
            {

                foreach (var id in ids.ids)
                {
                    var obj = await _dBRepository.GetSingle(x => x.Id == id);

                    if (obj != null)
                    {
                        if (!string.IsNullOrEmpty(obj.HangfireJobId))
                        {
                            Hangfire.BackgroundJob.Delete(obj.HangfireJobId);
                        }

                        await _dBRepository.Delete(obj);
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
