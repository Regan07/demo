using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Route("api/[controller]")]
    [ApiController]
    public class TicketNotesController : ControllerBase
    {
        private readonly IDBRepository<TicketNote> _dBRepository;
        private readonly IAuthServices _authServices;
        private int userid;
        public TicketNotesController(IDBRepository<TicketNote> dBRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            userid = _authServices.GetUserId();
        }

        [HttpGet("{ticket_id}")]
        public async Task<ActionResult<List<TicketNote>>> GetByTicket(int ticket_id)
        {
            var result = (await _dBRepository.GetMultiple(x => x.Ticket_Id == ticket_id && x.User_Id == userid)).ToList();
            return result.OrderBy(x => x.Created_At).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketNote>> Get(int id)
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
           [FromServices] IPDOData<TicketNote> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TicketNote>> Post(TicketNote obj)
        {
            obj.User_Id = userid;
            obj.Modified_At = DateTime.Now;
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TicketNote>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                parameters["modified_at"] = DateTime.Now;
                var newObj = await _dBRepository.Update(obj, parameters);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
