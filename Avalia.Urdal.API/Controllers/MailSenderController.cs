using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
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
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services;
using Microsoft.SharePoint.Client.RecordsRepository;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class MailSenderController : Controller
    {
        private readonly IDBRepository<MailTemplate> _dBRepository;
        private readonly IDBRepository<Lead> _leadRepo;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepo;
        private readonly ISendMailHangfireServices _sendMailHangfireServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IAuthServices _authServices;
        private readonly ILeadService _leadService;
        public MailSenderController(IDBRepository<MailTemplate> dBRepository,
            IDBRepository<Lead> leadRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<MailSentHistory> mailSentHistoryRepo,
            ISendMailHangfireServices sendMailHangfireServices,
            IDefaultMailContentServices defaultMailContentServices,
            IAuthServices authServices,
            ILeadService leadService)
        {
            _dBRepository = dBRepository;
            _leadRepo = leadRepo;
            _customerRepository = customerRepository;
            _mailSentHistoryRepo = mailSentHistoryRepo;
            _sendMailHangfireServices = sendMailHangfireServices;
            _defaultMailContentServices = defaultMailContentServices;
            _authServices = authServices;
            _leadService = leadService;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<int>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    MailSentHistoryWrapper share)
        {
            try
            {
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                var mailTemplateObj = await _dBRepository.GetSingle(x => x.Id == share.MailTemplateId);

                var mailSentHistory = await sendMail(mailTemplateObj, share, _smtpConfiguration);

                return mailSentHistory.Id;
            }
            catch
            {
                return 0;
            }
        }

        [HttpPost]
        [Route("bulk_share")]
        public async Task<ActionResult<Dictionary<int, int>>> BulkShare(
                                                    [FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    MailSentHistoryWrapper share)
        {
            try
            {
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                var mailTemplateObj = await _dBRepository.GetSingle(x => x.Id == share.MailTemplateId);

                Dictionary<int, int> historyPairs = new Dictionary<int, int>();
                if (share.RecordIds != null && share.RecordIds.Any())
                {
                    foreach (var recordId in share.RecordIds)
                    {
                        share.RecordId = recordId;

                        var mailSentHistory = await sendMail(mailTemplateObj, share, _smtpConfiguration);

                        historyPairs.Add(mailSentHistory.Id, recordId);
                    }
                }
                return historyPairs;
            }
            catch
            {
                return null;
            }
        }

        private async Task<MailSentHistory> sendMail(MailTemplate mailTemplateObj, MailSentHistoryWrapper share, SmtpConfiguration _smtpConfiguration)
        {
            int userId = _authServices.GetUserId();
            var dbName = _authServices.GetDbName();

            // schedule logic implementation
            if (!string.IsNullOrEmpty(share.ScheduleType))
            {
                DateTime? scheduleTime = null;
                if (share.ScheduleType == Constants.SCHEDULED_NOTIFICATION_BY_SPECiFIC_TIME)
                {
                    if (share.SendAtSpecificTime != null)
                    {
                        scheduleTime = share.SendAtSpecificTime;
                    }
                }
                else if (share.ScheduleType == Constants.SCHEDULED_NOTIFICATION_BY_AFTER_HOURS)
                {
                    if (share.SendAfterHours != null && share.SendAfterHours >= 0)
                    {
                        scheduleTime = DateTime.Now.AddHours((double)share.SendAfterHours);
                    }
                }
                share.ScheduledAt = scheduleTime;
            }

            if (share.ModuleId > 0 && share.RecordId > 0)
            {
                share.Body = await _defaultMailContentServices.ReplacePlaceHoldersValues(share.Body, share.ModuleId, share.RecordId);
                share.Subject = await _defaultMailContentServices.ReplacePlaceHoldersValues(share.Subject, share.ModuleId, share.RecordId);
            }

            share.SentOn = DateTime.Now;
            share.SentBy = userId;
            share.TemplateId = share.MailTemplateId;
            MailSentHistory mailSentHistory = null;

            if (share.ScheduledAt != null && share.ScheduledAt > DateTime.Now)
            {
                mailSentHistory = await _mailSentHistoryRepo.Add(share);
                Hangfire.BackgroundJob.Schedule(() => _sendMailHangfireServices.SendMail(_smtpConfiguration, share, dbName, mailSentHistory.Id), share.ScheduledAt.Value);
            }
            else
            {
                await _sendMailHangfireServices.SendMail(_smtpConfiguration, share);
                mailSentHistory = await _mailSentHistoryRepo.Add(share);
            }


            if (share.RecordId > 0)
            {
                if (share.ModuleId == (int)ModuleIdConstants.CUSTOMER)
                {
                    var obj = await _customerRepository.GetById(share.RecordId);
                    if (obj != null)
                    {
                        obj.LastMailSentAt = DateTime.Now;
                        await _customerRepository.Update(obj);
                    }
                }
                else if (share.ModuleId == (int)ModuleIdConstants.LEAD)
                {
                    var obj = await _leadRepo.GetById(share.RecordId);
                    if (obj != null)
                    {
                        var updateDataModel = CommonHelper.Clone(obj);

                        if (mailTemplateObj != null && mailTemplateObj.Lead_Status_Change_Automatically == true)
                        {
                            updateDataModel.Status = mailTemplateObj.LeadStatusId;
                            await _leadService.AddHistoryAsync(updateDataModel, obj);
                        }

                        updateDataModel.LastMailSentAt = DateTime.Now;
                        await _leadRepo.Update(obj);
                    }
                }
            }

            return mailSentHistory;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<MailSentHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailSentHistory>> Get(int id)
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

        [HttpPost]
        [Route("read_history")]
        public async Task<IEnumerable<MailSentHistory>> ReadHistory(SmsRequestModel obj)
        {
            // Return all messages
            var result = new List<MailSentHistory>();
            IEnumerable<MailSentHistory> smsSentTracks = null;
            if (obj != null)
            {
                if (obj.ModuleId != null && obj.RecordId != null && obj.ModuleId > 0 && obj.RecordId > 0)
                {
                    // read history by module and record
                    smsSentTracks = await _mailSentHistoryRepo.GetMultiple(x => x.ModuleId == obj.ModuleId && x.RecordId == obj.RecordId);
                }
                else
                {
                    // read history by phone number
                    smsSentTracks = await _mailSentHistoryRepo.GetMultiple(x => !string.IsNullOrEmpty(x.To) && x.To == obj.Phone);
                }

            }
            return smsSentTracks;
        }
    }
}