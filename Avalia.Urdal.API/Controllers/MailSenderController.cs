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
        public MailSenderController(IDBRepository<MailTemplate> dBRepository,
            IDBRepository<Lead> leadRepo,
            IDBRepository<Customer> customerRepository)
        {
            _dBRepository = dBRepository;
            _leadRepo = leadRepo;
            _customerRepository = customerRepository;
        }

        [HttpPost]
        [Route("share")]
        public async Task<ActionResult<int>> Share([FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    [FromServices] IDBRepository<MailSentHistory> _mailSentHistoryRepo,
                                                    [FromServices] IAuthServices _authServices,
                                                    [FromServices] IDefaultMailContentServices defaultMailContentServices,
                                                    MailSentHistoryWrapper share, [FromServices] ILeadService leadService)
        {
            try
            {
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                int userId = _authServices.GetUserId();
                var mailTemplateObj = await _dBRepository.GetSingle(x => x.Id == share.MailTemplateId);

                if (share.ModuleId > 0 && share.RecordId > 0)
                {
                    share.Body = await defaultMailContentServices.ReplacePlaceHoldersValues(share.Body, share.ModuleId, share.RecordId);
                    share.Subject = await defaultMailContentServices.ReplacePlaceHoldersValues(share.Subject, share.ModuleId, share.RecordId);
                }

                if (mailTemplateObj != null)
                {
                    if (share.ModuleId == (int) ModuleIdConstants.LEAD && mailTemplateObj.Lead_Status_Change_Automatically == true)
                    {
                        var obj = await _leadRepo.GetSingle(x => x.Id == share.RecordId);
                        if (obj != null)
                        {
                            var updateDataModel = CommonHelper.Clone(obj);
                            updateDataModel.Status = mailTemplateObj.LeadStatusId;
                            await leadService.AddHistoryAsync(updateDataModel, obj);
                            await _leadRepo.Update(updateDataModel);
                        }
                    }
                }
                var actualToArray = share.To;
                if (share.SendSeparateMailEachRecipient)
                {
                    List<string> toAddress = new List<string>();
                    if (!string.IsNullOrEmpty(share.To))
                    {
                        toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
                    }
                    foreach (string address in toAddress)
                    {
                        share.To = JsonConvert.SerializeObject(new[] { address }); // Serialize the single email address into a JSON array string
                                                                                   // Do something with each email address, for example:
                        SendMail(_smtpConfiguration, share, userId);
                    }
                    share.To = actualToArray;
                }
                else
                {
                    SendMail(_smtpConfiguration, share, userId);
                }
                share.TemplateId = share.MailTemplateId;
                share.SentOn = DateTime.Now;
                share.SentBy = userId;
                var newObj = await _mailSentHistoryRepo.Add(share);

                if (share.ModuleId == (int)ModuleIdConstants.CUSTOMER && share.RecordId > 0)
                {
                    var obj = await _customerRepository.GetSingle(x => x.Id == share.RecordId);
                    if (obj != null)
                    {
                        obj.LastMailSentAt = DateTime.Now;
                        await _customerRepository.Update(obj);
                    }
                } else if (share.ModuleId == (int)ModuleIdConstants.LEAD && share.RecordId > 0)
                {
                    var obj = await _leadRepo.GetSingle(x => x.Id == share.RecordId);
                    if (obj != null)
                    {
                        obj.LastMailSentAt = DateTime.Now;
                        await _leadRepo.Update(obj);
                    }
                }
                return newObj.Id;
            }
            catch
            {
                return 0;
            }
        }

        private void SendMail(SmtpConfiguration smtpConfiguration, MailSentHistory share, int userId)
        {
            string body = string.Empty;
            string getBody = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
                getBody = Regex.Replace(body, @"\r\n?|\n", "<br />");
            }

             string fromAddress = share.FromAddress;
              if (string.IsNullOrEmpty(fromAddress)) fromAddress = smtpConfiguration.From;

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

            MailSender.SendMailAsync(smtpConfiguration, fromAddress, toAddress, ccAddress, bccAddress, share.Subject, getBody, null);
        }

        [HttpPost]
        [Route("bulk_share")]
        public async Task<ActionResult<Dictionary<int, int>>> BulkShare([FromServices] ISmtpMailboxServices smtpMailboxServices,
                                                    [FromServices] IDBRepository<MailSentHistory> _mailSentHistoryRepo,
                                                    [FromServices] IAuthServices _authServices,
                                                    MailSentHistoryWrapper share, [FromServices] ILeadService leadService)
        {
            try
            {
                var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
                int userId = _authServices.GetUserId();

                var mailSentHistoryValue = JsonConvert.SerializeObject(share);

                var mapToMailSendObj = JsonConvert.DeserializeObject<MailSentHistory>(mailSentHistoryValue);
                var actualToArray = share.To;
                if (share.SendSeparateMailEachRecipient)
                {
                    List<string> toAddress = new List<string>();
                    if (!string.IsNullOrEmpty(share.To))
                    {
                        toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
                    }
                    foreach (string address in toAddress)
                    {
                        share.To = JsonConvert.SerializeObject(new[] { address }); // Serialize the single email address into a JSON array string
                                                                                   // Do something with each email address, for example:
                        SendMail(_smtpConfiguration, share, userId);
                    }
                    share.To = actualToArray;
                }
                else
                {
                    SendMail(_smtpConfiguration, share, userId);
                }
                share.SentOn = DateTime.Now;
                share.SentBy = userId;

                var mailTemplateObj = await _dBRepository.GetSingle(x => x.Id == share.MailTemplateId);
                var leads = await _leadRepo.GetMultiple(x => share.RecordIds.Contains(x.Id));

                Dictionary<int, int> historyPairs = new Dictionary<int, int>();
                if (share.RecordIds != null && share.RecordIds.Count > 0)
                {
                    foreach (var recordId in share.RecordIds)
                    {
                        share.RecordId = recordId;
                        if (share.SendSeparateMailEachRecipient)
                        { 
                            List<string> toAddress = new List<string>();
                            if (!string.IsNullOrEmpty(share.To))
                            {
                                toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
                            }
                            foreach (string address in toAddress)
                            {
                                share.To = JsonConvert.SerializeObject(new[] { address });
                                var newObj = await _mailSentHistoryRepo.Add(share);
                                historyPairs.Add(newObj.Id, recordId);
                            }
                            share.To = actualToArray;
                        } 
                        else
                        {
                            var newObj = await _mailSentHistoryRepo.Add(share);
                            historyPairs.Add(newObj.Id, recordId);
                        }
                        if (mailTemplateObj != null)
                        {
                            if (share.ModuleId == (int)ModuleIdConstants.LEAD && mailTemplateObj.Lead_Status_Change_Automatically == true)
                            {
                                var obj = leads.FirstOrDefault(x => x.Id == recordId);
                                if (obj != null)
                                {
                                    var updateDataModel = CommonHelper.Clone(obj);
                                    if (updateDataModel != null && mailTemplateObj != null)
                                    {
                                        updateDataModel.Status = mailTemplateObj.LeadStatusId;
                                        await leadService.AddHistoryAsync(updateDataModel, obj);
                                        await _leadRepo.Update(updateDataModel);
                                    }
                                }
                            }

                            if (share.ModuleId == (int)ModuleIdConstants.CUSTOMER && share.RecordId > 0)
                            {
                                var obj = await _customerRepository.GetSingle(x => x.Id == share.RecordId);
                                if (obj != null)
                                {
                                    obj.LastMailSentAt = DateTime.Now;
                                    await _customerRepository.Update(obj);
                                }
                            }
                            else if (share.ModuleId == (int)ModuleIdConstants.LEAD && share.RecordId > 0)
                            {
                                var obj = await _leadRepo.GetSingle(x => x.Id == share.RecordId);
                                if (obj != null)
                                {
                                    obj.LastMailSentAt = DateTime.Now;
                                    await _leadRepo.Update(obj);
                                }
                            }
                        }
                    }
                }
                return historyPairs;
            }
            catch
            {
                return null;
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
