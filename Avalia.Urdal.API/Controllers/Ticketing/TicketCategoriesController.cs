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
    public class TicketCategoriesController : ControllerBase
    {
        private readonly IDBRepository<TicketCategory> _dBRepository;
        private readonly ITicketCategoriesService _ticketCategoryServices;
        public TicketCategoriesController(IDBRepository<TicketCategory> dBRepository, ITicketCategoriesService ticketCategoryServices)
        {
            _dBRepository = dBRepository;
            _ticketCategoryServices = ticketCategoryServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<TicketCategory>>> Get()
        {
            var listOfObjects = await _ticketCategoryServices.GetMultiple();
            return listOfObjects;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketCategory>> Get(int id)
        {
            var obj = await _ticketCategoryServices.GetSingle(id);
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
           [FromServices] IPDOData<TicketCategory> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<ActionResult<List<TicketCategory>>> GetActive()
        {
            var listOfTicketCategory = await _ticketCategoryServices.GetActive();
            return listOfTicketCategory;
        }

        [HttpPost]
        public async Task<ActionResult<TicketCategory>> Post(TicketCategory obj)
        {
            var newObject = await _ticketCategoryServices.Add(obj);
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
        public async Task<ActionResult<TicketCategory>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _ticketCategoryServices.Update(id, parameters);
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
            var deletedStatus = await _ticketCategoryServices.Delete(id);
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
            var deletedStatus = await _ticketCategoryServices.DeleteMultipleObjects(ids);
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
