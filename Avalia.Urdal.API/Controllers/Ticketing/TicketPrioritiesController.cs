using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
using Avalia.Urdal.API.Services.Ticketing.Interfaces;


namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketPrioritiesController : ControllerBase
    {
        private readonly ITicketPriorityService _ticketPriorityService;
        public TicketPrioritiesController(ITicketPriorityService ticketPriorityService)
        {
            _ticketPriorityService = ticketPriorityService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TicketPriority>>> Get()
        {
            var listOfObjects = await _ticketPriorityService.GetMultiple();
            return listOfObjects;

        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketPriority>> Get(int id)
        {
            var obj = await _ticketPriorityService.GetSingle(id);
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
            [FromServices] IPDOData<TicketPriority> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<ActionResult<List<TicketPriority>>> GetActive()
        {
            var listOfTicketPriority = await _ticketPriorityService.GetActive();
            return listOfTicketPriority;
        }

        [HttpPost]
        public async Task<ActionResult<TicketPriority>> Post(TicketPriority obj)
        {
            var newObject = await _ticketPriorityService.Add(obj);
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
        public async Task<ActionResult<TicketPriority>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _ticketPriorityService.Update(id, parameters);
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
            var obj = await _ticketPriorityService.GetSingle(id);
            if (obj != null)
            {
                return await _ticketPriorityService.Delete(id);
            }
            return false;
        }


        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIds ids)
        {
            var deletedStatus = await _ticketPriorityService.DeleteMultipleObjects(ids);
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
