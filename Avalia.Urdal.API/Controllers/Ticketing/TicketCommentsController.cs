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
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using System.Text.RegularExpressions;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketCommentsController : ControllerBase
    {
        private readonly IDBRepository<TicketComment> _dBRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Ticket> _ticketsRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IConfiguration _configuration;
        private readonly ISmtpMailboxServices _smptpMailboxServices;
        private int userid;
        // private readonly IMicrosoftSMTPConfig _microsoftSMTPConfig;
        // private readonly IDBRepository<AppNotification> _appnotificationRepository;
        // private readonly IHubContext<CrmHub, ICrmHub> _crmHub;
        // private readonly IDynamicAdminRepository<SignalRModel> _signalrRepository;
        private readonly IDBRepository<MailConfiguration> _mailConfigurationManipulations;
        private readonly ITicketService _ticketService;



        public TicketCommentsController(IDBRepository<TicketComment> dBRepository,
            IAuthServices authServices,
            IDBRepository<Ticket> ticketsRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<User> usersRepository,
            IConfiguration configuration,
            ISmtpMailboxServices smptpMailboxServices,
            // IDBRepository<AppNotification> appnotificationRepository,
            // IHubContext<CrmHub, ICrmHub> crmHub,
            // IDynamicAdminRepository<SignalRModel> signalrRepository,
            IDBRepository<MailConfiguration> mailConfigurationManipulations,
             ITicketService ticketService)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
            _ticketsRepository = ticketsRepository;
            _systemConfigRepository = systemConfigRepository;
            _usersRepository = usersRepository;
            userid = _authServices.GetUserId();
            _configuration = configuration;
            _smptpMailboxServices = smptpMailboxServices;
            // _microsoftSMTPConfig = microsoftSMTPConfig;
            // _appnotificationRepository = appnotificationRepository;
            // _crmHub = crmHub;
            // _signalrRepository = signalrRepository;
            _mailConfigurationManipulations = mailConfigurationManipulations;
            _ticketService = ticketService;
        }

        [HttpGet("{ticket_id}")]
        public async Task<ActionResult<List<TicketComment>>> GetByTicket(int ticket_id)
        {
            var result = await _dBRepository.GetMultiple(x => x.Ticket_Id == ticket_id && x.Updated_By == userid);
            return result.OrderBy(x => x.Modified_At).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TicketComment>> Get(int id)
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
             [FromServices] IPDOData<TicketComment> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TicketComment>> Post(TicketComment obj)
        {
            obj.Updated_By = userid;
            obj.Created_At = DateTime.Now;
            obj.Modified_At = DateTime.Now;
            var URL = string.Empty;
            var domain = _authServices.GetDomain();
            var newObj = await _dBRepository.Add(obj);
            await sendMailstoMentionedPeople(obj.Ticket_Id, obj.Comment);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TicketComment>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var URL = string.Empty;
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                parameters["modified_at"] = DateTime.Now;
                parameters["updated_by"] = userid;
                var newObj = await _dBRepository.Update(obj, parameters);
                await sendMailstoMentionedPeople(obj.Ticket_Id, obj.Comment);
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

        private async Task sendMailstoMentionedPeople(int ticketId, string comment)
        {
            var mailAddresses = extractEmailsFromComment(comment);
            if (mailAddresses != null && mailAddresses.Count > 0)
            {
                var userObj = await _usersRepository.GetSingle(x => x.Id == userid);
                var ticketObj = await _ticketsRepository.GetSingle(x => x.Id == ticketId);
                _ticketService.NotifyOnTicketCommentsMentioned(ticketObj, mailAddresses, comment, userid);
            }

        }

        private string getTicketLink(string ticketNumber, string ticketId, string mailboxid, string conversationid)
        {
            string webUrl = string.Empty;
            if (!string.IsNullOrEmpty(ticketId) && !string.IsNullOrEmpty(mailboxid) && !string.IsNullOrEmpty(conversationid))
            {
                webUrl = $"{_configuration["WebUrl"]}tickets/actions/{ticketId}?mailboxid={mailboxid}&conversationid={conversationid}";
                return $"<a href='{webUrl}' style='color: #007BFF; text-decoration: none';>{ticketNumber}</a>";
            }
            else return webUrl;

        }

        private List<string> extractEmailsFromComment(string comment)
        {
            List<string> emailAddresses = new List<string>();
            Regex regex = new Regex(@"(?<=\bdata-user-email="")[^""]*", RegexOptions.IgnoreCase | RegexOptions.Singleline);
            foreach (Match match in regex.Matches(comment))
            {
                if (match.Success)
                {
                    if (CommonHelper.IsValidEmail(match.Value))
                    {
                        emailAddresses.Add(match.Value);
                    }
                }
            }
            return emailAddresses;
        }
    }
}
