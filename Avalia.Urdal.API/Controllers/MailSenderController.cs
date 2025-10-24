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
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.API.Services;
using System.IO;
using Avalia.Urdal.API.Services.HangfireJobs;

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
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<LeadContact> _leadContactRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepo;
        private readonly IDBRepository<CustomerHistory> _customerHistoryRepo;
        private readonly IDBRepository<LeadHistory> _leadHistoryRepo;
        private readonly IDBRepository<Offer> _offerRepo;
        private readonly IDBRepository<Invoice> _invoiceRepo;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepo;
        private readonly IMailShareHangfireServices _mailShareHangfireServices;
        private readonly IMailHistoryTrackingServices _mailHistoryTrackingServices;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IAuthServices _authServices;
        private readonly ILeadService _leadService;
        private readonly IConfiguration _configuration;
        private readonly IOfferServices _offerService;
        private readonly IMailServices _mailServices;
        public MailSenderController(IDBRepository<MailTemplate> dBRepository,
            IDBRepository<Lead> leadRepo,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<LeadContact> leadContactRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<MailSentHistory> mailSentHistoryRepo,
            IDBRepository<CustomerHistory> customerHistoryRepo,
            IDBRepository<LeadHistory> leadHistoryRepo,
            IDBRepository<Offer> offerRepo,
            IDBRepository<Invoice> invoiceRepo,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepo,
            IMailHistoryTrackingServices mailHistoryTrackingServices,
            IDefaultMailContentServices defaultMailContentServices,
            IDocumentManagementServices documentManagementServices,
            IMailShareHangfireServices mailShareHangfireServices,
            IAuthServices authServices,
            ILeadService leadService,
            IConfiguration configuration,
            IOfferServices offerService,
            IMailServices mailServices)
        {
            _dBRepository = dBRepository;
            _leadRepo = leadRepo;
            _contactRepository = contactRepository;
            _leadContactRepository = leadContactRepository;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _leadHistoryRepo = leadHistoryRepo;
            _equipmentRepository = equipmentRepository;
            _customerHistoryRepo = customerHistoryRepo;
            _moduleAttachmentFileRepo = moduleAttachmentFileRepo;
            _mailSentHistoryRepo = mailSentHistoryRepo;
            _offerRepo = offerRepo;
            _mailShareHangfireServices = mailShareHangfireServices;
            _mailHistoryTrackingServices = mailHistoryTrackingServices;
            _defaultMailContentServices = defaultMailContentServices;
            _documentManagementServices = documentManagementServices;
            _authServices = authServices;
            _leadService = leadService;
            _configuration = configuration;
            _offerService = offerService;
            _invoiceRepo = invoiceRepo;
            _mailServices = mailServices;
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

                if (share.RecordId == 0 && share.RecordIds.Any())
                {
                    share.RecordId = share.RecordIds.FirstOrDefault();
                }

                var mailSentHistory = await sendMail(mailTemplateObj, share, _smtpConfiguration);

                return mailSentHistory?.Id;
            }
            catch
            {
                return 0;
            }
        }

        [HttpPost]
        [Route("get_mail_recepients")] 
        public async Task<ActionResult<List<ModuleReceordAndRecepients>>> GetMailRecepients (
            [FromBody] MailSentHistoryWrapper share)
        {
            var recepients = new List<ModuleReceordAndRecepients>();

            if (share.RecordIds != null && share.RecordIds.Any())
            {
                share.RecordIds = share.RecordIds.Distinct().ToList();

                recepients = await readRecepients(share.ModuleId, share.RecordIds);
            }
            return recepients;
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

                share.SendSeparateMailEachRecipient = true;
                share.To = null;//the value passed here should not be considered, the email should be taken from each record

                if (share.RecordIds != null && share.RecordIds.Any())
                {
                    share.RecordIds = share.RecordIds.Distinct().ToList();

                    var recepients = await readRecepients(share.ModuleId, share.RecordIds);

                    foreach (var recordId in share.RecordIds)
                    {
                        var shareCloneObj = CommonHelper.Clone(share);

                        shareCloneObj.RecordId = recordId;

                        var recepient = recepients.FirstOrDefault(x => x.RecordId == shareCloneObj.RecordId);
                        if (recepient != null && recepient.EmailsV2.Any())
                        {
                            var toEmail = recepient.EmailsV2.FirstOrDefault(x => x.IsMain == true);
                            if (toEmail != null && !string.IsNullOrEmpty(toEmail.Email))
                            {
                                shareCloneObj.To = JsonConvert.SerializeObject(new List<string>() { toEmail.Email });
                                var mailSentHistory = await sendMail(mailTemplateObj, shareCloneObj, _smtpConfiguration);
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

        private async Task<List<ModuleReceordAndRecepients>> readRecepients(int moduleId, List<int> recordIds)
        {
            bool isSingleRecordSelection = recordIds != null && recordIds.Count == 1;
            
            var recepients = new List<ModuleReceordAndRecepients>();
            if (moduleId == (int)ModuleIdConstants.CUSTOMER)
            {
                var records = await _customerRepository.GetMultiple(x => recordIds.Contains(x.Id));
                var allContacts = await _contactRepository.GetMultiple(x => recordIds.Contains(x.Customer_Id));
                foreach(var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        EmailsV2 = new List<GlobalNameAndEmailModel>()
                    };

                    if (!string.IsNullOrEmpty(record.Email))
                    {
                        recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                        {
                            Name = record.Name,
                            Email = record.Email,
                            IsMain = true
                        });
                    }

                    if (isSingleRecordSelection)
                    {
                        var contacts = allContacts.Where(x => x.Customer_Id == record.Id);
                        if (contacts != null && contacts.Any())
                        {
                            foreach (var contact in contacts)
                            {
                                if (!string.IsNullOrEmpty(contact.Email))
                                {
                                    var nameProps = new List<string>() { contact.FirstName, contact.LastName }
                                                                    .Where(x => !string.IsNullOrEmpty(x));
                                    recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                                    {
                                        Name = string.Join(" ", nameProps),
                                        Email = contact.Email,
                                        IsMain = false
                                    });
                                }
                            }
                        }
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.CONTACT)
            {
                var records = await _contactRepository.GetMultiple(x => recordIds.Contains(x.Id));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        EmailsV2 = new List<GlobalNameAndEmailModel>()
                    };
                    if (!string.IsNullOrEmpty(record.Email))
                    {
                        var nameProps = new List<string>() { record.FirstName, record.LastName }.Where(x => !string.IsNullOrEmpty(x));
                        
                        recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                        {
                            Name = string.Join(" ", nameProps),
                            Email = record.Email,
                            IsMain = true
                        });
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.ORDER)
            {
                var records = await _orderRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.CustomerId);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            EmailsV2 = new List<GlobalNameAndEmailModel>()
                        };
                        
                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.CustomerId);
                        var customerName = customerObj?.Name ?? string.Empty;
                        
                        if (!string.IsNullOrEmpty(record.CustomerEmail))
                        {
                            recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                            {
                                Name = customerName, // map to customer name
                                Email = record.CustomerEmail,
                                IsMain = true
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.EQUIPMENT)
            {
                var records = await _equipmentRepository.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            EmailsV2 = new List<GlobalNameAndEmailModel>()
                        };

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        {
                            recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                            {
                                Name = customerObj.Name,
                                Email = customerObj.Email,
                                IsMain = true
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.LEAD)
            {
                var records = await _leadRepo.GetMultiple(x => recordIds.Contains(x.Id));
                var allLeadContacts = await _leadContactRepository.GetMultiple(x => recordIds.Contains(x.LeadId));
                foreach (var record in records)
                {
                    var recpient = new ModuleReceordAndRecepients()
                    {
                        RecordId = record.Id,
                        EmailsV2 = new List<GlobalNameAndEmailModel>()
                    };
                    if (!string.IsNullOrEmpty(record.Email))
                    {
                        recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                        {
                            Name = record.Name,
                            Email = record.Email,
                            IsMain = true
                        });
                    }

                    if (isSingleRecordSelection)
                    {
                        var contacts = allLeadContacts.Where(x => x.LeadId == record.Id);
                        if (contacts != null && contacts.Any())
                        {
                            foreach (var contact in contacts)
                            {
                                if (!string.IsNullOrEmpty(contact.Email))
                                {
                                    var nameProps = new List<string>() { contact.FirstName, contact.LastName }
                                                                    .Where(x => !string.IsNullOrEmpty(x));
                                    recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                                    {
                                        Name = string.Join(" ", nameProps),
                                        Email = contact.Email,
                                        IsMain = false
                                    });
                                }
                            }
                        }
                    }

                    recepients.Add(recpient);
                }
            }
            else if (moduleId == (int)ModuleIdConstants.OFFER)
            {
                var records = await _offerRepo.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            EmailsV2 = new List<GlobalNameAndEmailModel>()
                        };

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        {
                            recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                            {
                                Name = customerObj.Name,
                                Email = customerObj.Email,
                                IsMain = true
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            else if (moduleId == (int)ModuleIdConstants.INVOICE)
            {
                var records = await _invoiceRepo.GetMultiple(x => recordIds.Contains(x.Id));
                if (records != null && records.Any())
                {
                    var customerIds = records.Select(x => x.Customer_Id);
                    var allCustomers = await _customerRepository.GetMultiple(x => customerIds.Contains(x.Id));
                    foreach (var record in records)
                    {
                        var recpient = new ModuleReceordAndRecepients()
                        {
                            RecordId = record.Id,
                            EmailsV2 = new List<GlobalNameAndEmailModel>()
                        };

                        var customerObj = allCustomers.FirstOrDefault(x => x.Id == record.Customer_Id);
                        if (customerObj != null && !string.IsNullOrEmpty(customerObj.Email))
                        {
                            recpient.EmailsV2.Add(new GlobalNameAndEmailModel()
                            {
                                Name = customerObj.Name,
                                Email = customerObj.Email,
                                IsMain = true
                            });
                        }
                        recepients.Add(recpient);
                    }
                }
            }
            return recepients;
        }

        private async Task<MailSentHistory> sendMail(MailTemplate mailTemplateObj, MailSentHistoryWrapper share, SmtpConfiguration _smtpConfiguration)
        {
            int userId = _authServices.GetUserId();
            var dbName = _authServices.GetDbName();

            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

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
            List<string> cc = new List<string>();
            List<string> bcc = new List<string>();
            if (!string.IsNullOrEmpty(share.To))
            {
                toAddress = JsonConvert.DeserializeObject<List<string>>(share.To);
            }
            if (!string.IsNullOrEmpty(share.Cc))
            {
                cc = JsonConvert.DeserializeObject<List<string>>(share.Cc);
            }
            if (!string.IsNullOrEmpty(share.Bcc))
            {
                bcc = JsonConvert.DeserializeObject<List<string>>(share.Bcc);
            }


            if (share.ScheduledAt != null && share.ScheduledAt > DateTime.Now)
            {
                if (share.SendSeparateMailEachRecipient)
                {
                    foreach (string address in toAddress)
                    {
                        MailSentHistory mailSentHistoryClone = CommonHelper.Clone(share);

                        var to = new List<string>() { address };

                        mailSentHistoryClone.To = JsonConvert.SerializeObject(to);

                        mailSentHistory = await _mailSentHistoryRepo.Add(mailSentHistoryClone);

                        Hangfire.BackgroundJob.Schedule(() => _mailShareHangfireServices.SendMail(_smtpConfiguration, share.ModuleId, share.RecordId, fromAddress, to, cc, bcc, share.Subject, getBody, tenant, mailSentHistory.Id, share.TemplateId ?? 0), share.ScheduledAt.Value);
                    }
                }
                else
                {
                    MailSentHistory mailSentHistoryClone = CommonHelper.Clone(share);

                    mailSentHistory = await _mailSentHistoryRepo.Add(mailSentHistoryClone);

                    Hangfire.BackgroundJob.Schedule(() => _mailShareHangfireServices.SendMail(_smtpConfiguration, share.ModuleId, share.RecordId, fromAddress, toAddress, cc, bcc, share.Subject, getBody, tenant, mailSentHistory.Id, share.TemplateId ?? 0), share.ScheduledAt.Value);
                }
            }
            else
            {
                var attachments = new List<AttachmentModel>();
                if (!string.IsNullOrEmpty(share.Document))
                {
                    attachments = await _documentManagementServices.GetDocumentAttachment(share.Document);
                } else
                {
                    attachments = await _documentManagementServices.GetModuleAttachmentFiles(share.ModuleId, share.RecordId);
                }

                if (share.SendSeparateMailEachRecipient)
                {
                    foreach (string address in toAddress)
                    {
                        var mailId = await _mailServices.SendMail(_smtpConfiguration, fromAddress, new List<string>() { address }, cc, bcc, share.Subject, getBody, attachments, true, share.ModuleId, share.RecordId);

                        if (share.ModuleId > 0 && share.RecordId > 0)
                        {
                            //log the mail sent history
                            mailSentHistory = await _mailHistoryTrackingServices.LogTracking(share.ModuleId, share.RecordId, fromAddress, new List<string>() { address }, cc, bcc, share.Subject, getBody, mailId, share.TemplateId ?? 0);
                        }
                    }
                }
                else
                {
                    var mailId = await _mailServices.SendMail(_smtpConfiguration, fromAddress, toAddress, cc, bcc, share.Subject, getBody, attachments, true, share.ModuleId, share.RecordId);

                    if (share.ModuleId > 0 && share.RecordId > 0)
                    {
                        //log the mail sent history
                        mailSentHistory = await _mailHistoryTrackingServices.LogTracking(share.ModuleId, share.RecordId, fromAddress, toAddress, cc, bcc, share.Subject, getBody, mailId, share.TemplateId ?? 0);
                    }
                }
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

                        //
                        await addCustomerHistoryWithCommnets(share.RecordId, mailSentHistory.Id, toAddress);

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

                        await addLeadHistoryWithCommnets(share.RecordId, mailSentHistory.Id, toAddress);

                        await _leadRepo.Update(obj);
                    }
                }
                else if (share.ModuleId == (int)ModuleIdConstants.OFFER)
                {
                    var offerObj = await _offerRepo.GetById(share.RecordId);
                    string receipents = toAddress != null ? JsonConvert.SerializeObject(toAddress) : null;
                    await _offerService.addHistory(offerObj, "Followup Mail Sent", receipents, null, true, share.TemplateId, Constants.OFFER_HISTORY_TYPE_MAIL);
                }
            }

            return mailSentHistory;
        }


        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        private async Task addLeadHistoryWithCommnets(int leadId, int mailSentHistoryId, List<string> to)
        {
            string toAddress = string.Join(",", to);
            LeadHistory leadHistory = new LeadHistory();
            leadHistory.LeadId = leadId;
            leadHistory.Comments = $"Epost sendt til {toAddress}";
            leadHistory.Content = string.Empty;
            leadHistory.Type = "MAIL";
            leadHistory.MailSentId = mailSentHistoryId;
            leadHistory.CreatedOn = DateTime.Now;
            leadHistory.CreatedBy = _authServices.GetUserId();
            await _leadHistoryRepo.Add(leadHistory);
        }

        private async Task addCustomerHistoryWithCommnets(int leadId, int mailSentHistoryId, List<string> to)
        {
            string toAddress = string.Join(",", to);
            CustomerHistory leadHistory = new CustomerHistory();
            leadHistory.CustomerId = leadId;
            leadHistory.Comments = $"Epost sendt til {toAddress}";
            leadHistory.Content = string.Empty;
            leadHistory.Type = "MAIL";
            leadHistory.MailSentId = mailSentHistoryId;
            leadHistory.CreatedOn = DateTime.Now;
            leadHistory.CreatedBy = _authServices.GetUserId();
            await _customerHistoryRepo.Add(leadHistory);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<MailSentHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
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