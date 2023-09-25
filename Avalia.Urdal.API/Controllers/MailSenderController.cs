using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailSenderController : Controller
    {
        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<int>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    [FromServices] IDBRepository<MailSentHistory> _mailSentHistoryRepo,
                                                    [FromServices] IAuthServices _authServices,
                                                    MailSentHistory share)
        {
            try
            {

                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

                string body = string.Empty;
                string getBody = string.Empty;
                if (!string.IsNullOrEmpty(share.Body))
                {
                    body = share.Body;
                    getBody = Regex.Replace(body, @"\r\n?|\n", "<br />");
                }

                string fromAddress = share.FromAddress;
                if (string.IsNullOrEmpty(fromAddress)) fromAddress = _smtpConfiguration.From;

                List<string> toAddress = new List<string>();
                List<string> ccAddress = new List<string>();
                List<string> bccAddress = new List<string>();
                if (!string.IsNullOrEmpty(share.To))
                {
                    toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
                }
                if (!string.IsNullOrEmpty(share.Cc))
                {
                    ccAddress = JsonConvert.DeserializeObject<List<string>>(share.Cc);
                }
                if (!string.IsNullOrEmpty(share.Bcc))
                {
                    bccAddress = JsonConvert.DeserializeObject<List<string>>(share.Bcc);
                }

                MailSender.SendMailAsync(_smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, share.Subject, getBody, null);

                share.SentOn = DateTime.Now;
                share.SentBy = _authServices.GetUserId();

                var newObj = await _mailSentHistoryRepo.Add(share);
                return newObj.Id;
            }
            catch
            {
                return 0;
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<MailSentHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailSentHistory>> Get(int id,
            [FromServices] IDBRepository<MailSentHistory> _mailSentHistoryRepo)
        {
            var obj = await _mailSentHistoryRepo.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return null;
            }
        }
    }
}
