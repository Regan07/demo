using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models.Ticketing;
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
using System.Linq;
using Avalia.Urdal.BLL.Models;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailConfigurationsController : ControllerBase
    {
        private readonly IDBRepository<MailConfiguration> _dBRepository;
        private readonly IDBRepository<Ticket> _ticketRepository;

        public MailConfigurationsController(IDBRepository<MailConfiguration> dBRepository, IDBRepository<Ticket> tickeRepository)
        {
            _dBRepository = dBRepository;
            _ticketRepository = tickeRepository;
        }

        [HttpGet]
        public async Task<ActionResult<List<MailConfiguration>>> Get()
        {
            var mailConfigurations = await _dBRepository.GetAll();
            return mailConfigurations.ToList();
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult<MailConfiguration>> Get(int id)
        {
            var mailConfigure = await _dBRepository.GetSingle(x => x.Id == id);

            if (mailConfigure != null)
            {
                return mailConfigure;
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
           [FromServices] IPDOData<MailConfiguration> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<MailConfiguration>> Post(MailConfiguration mailConfigure)
        {
            TicketTestConnectionResult testResult = new TicketTestConnectionResult();
            if (!string.IsNullOrEmpty(mailConfigure.UserName))
            {
                testResult = MailKitHelper.TestConnection(mailConfigure);
            }


            if (testResult.ConnectionSuccess)
            {
                if (mailConfigure != null)
                {
                    mailConfigure.TypeOfAuth = Constants.NORMAL_AUTH;
                }

                var updateTicketsMailboxEmail = await _ticketRepository.GetMultiple(x => x.MailBoxEmail.Contains(mailConfigure.UserName));
                if (updateTicketsMailboxEmail != null)
                {
                    foreach (var ticket in updateTicketsMailboxEmail)
                    {
                        ticket.MailBoxEmail = mailConfigure.UserName;
                        await _ticketRepository.Update(ticket);
                    }
                }

                return await _dBRepository.Add(mailConfigure);

            }

            return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MailConfiguration>> Put(int id, MailConfiguration obj)
        {
            var mailConfigure = await _dBRepository.GetSingle(x => x.Id == id);
            if (mailConfigure != null)
            {
                obj.Id = mailConfigure.Id;
                obj.Modified_At = DateTime.Now;
                return await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_from_inline/{id}")]
        public async Task<ActionResult<MailConfiguration>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        [HttpPost("test_connection")]
        public ActionResult<TicketTestConnectionResult> TestConnection(MailConfiguration mailConfigure)
        {
            return MailKitHelper.TestConnection(mailConfigure);
        }
    }
}
