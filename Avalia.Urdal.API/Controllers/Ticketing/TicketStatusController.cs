using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.API.Filters;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketStatusController : ControllerBase
    {
        private readonly IDBRepository<TicketStatus> _dBRepository;
        private readonly ITicketStatusService _ticketStatusService;
        public TicketStatusController(IDBRepository<TicketStatus> dBRepository, ITicketStatusService ticketStatusService)
        {
            _dBRepository = dBRepository;
            _ticketStatusService = ticketStatusService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TicketStatus>>> Get()
        {
            var listOfObjects = await _ticketStatusService.GetMultiple();
            return listOfObjects;

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketStatus>> Get(int id)
        {
            var obj = await _ticketStatusService.GetSingle(id);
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
            [FromServices] IPDOData<TicketStatus> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<ActionResult<List<TicketStatus>>> GetActive()
        {
            var listOfTicketStatus = await _ticketStatusService.GetActive();
            return listOfTicketStatus;
        }

        [HttpPost]
        public async Task<ActionResult<TicketStatus>> Post(TicketStatus obj)
        {
            var newObject = await _ticketStatusService.Add(obj);
            if (newObject != null)
            {
                return newObject;
            }
            else
            {
                return NotFound();
            }

        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TicketStatus>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _ticketStatusService.Update(id, parameters);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var deletedStatus = await _ticketStatusService.Delete(id);
            if (deletedStatus)
            {
                return deletedStatus;
            }
            else
            {
                return false;
            }
        }


        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIds ids)
        {
            var deletedStatus = await _ticketStatusService.DeleteMultipleObjects(ids);
            if (deletedStatus)
            {
                return deletedStatus;
            }
            else
            {
                return false;
            }
        }
    }
}
