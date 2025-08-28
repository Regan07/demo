using AutoMapper;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketMailServices : ITicketMailServices
    {
        private readonly IDBRepository<Mail> _mailRepository;
        private readonly IDBRepository<MailAttachment> _attachmentsRepository;
        private readonly IDBRepository<MergedMail> _mergeMailRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly ILoggerManager _logger;
        [Obsolete]
        private readonly IWebHostEnvironment _hostingEnvironment;

        private readonly IMapper _mapper;
        private readonly ISmtpConfiguration _smtpConfiguration; 

        [Obsolete]
        public TicketMailServices(IDBRepository<Mail> mailRepository,
            IDBRepository<MailAttachment> attachmentsRepository,
            IDBRepository<MergedMail> mergeMailRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IAuthServices authServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            ILoggerManager logger,
            IMapper mapper,
            ISmtpConfiguration smtpConfiguration)
        {
            _mailRepository = mailRepository;
            _attachmentsRepository = attachmentsRepository;
            _mergeMailRepository = mergeMailRepository;
            _authServices = authServices;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _tenantsRepository = tenantsRepository;
            _logger = logger;

            _mapper = mapper;
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task<List<MailModel>> GetMailWithReferencesMail(string id)
        {
            List<MailModel> mails = new List<MailModel>();
            var firstMail = await _mailRepository.GetSingle(x => x.MailId == id);
            if (firstMail != null)
            {
                var firstMailModel = _mapper.Map<MailModel>(firstMail);
                firstMailModel.Attachments = await GetAttachments(firstMail.MailId);
                var mergedMails = await GetMergedMails(firstMail.MailId);
                if (mergedMails != null)
                {
                    firstMailModel.MergedMails = new List<MergedMailDTO>();
                    firstMailModel.MergedMails.AddRange(mergedMails);
                }
                mails.Add(firstMailModel);
                var historyMails = await _mailRepository.GetMultiple(x => x.FirstReferenceMailId != null && x.FirstReferenceMailId == firstMail.MailId);
                foreach (var item in historyMails)
                {
                    var mailModel = _mapper.Map<MailModel>(item);
                    mailModel.Attachments = await GetAttachments(item.MailId);
                    var mergedMailsOfHistories = await GetMergedMails(item.MailId);
                    if (mergedMailsOfHistories != null)
                    {
                        mailModel.MergedMails = new List<MergedMailDTO>();
                        mailModel.MergedMails.AddRange(mergedMailsOfHistories);
                    }
                    mails.Add(mailModel);
                }
            }
            mails = mails.OrderByDescending(x => x.DateTime).ToList();
            return mails;
        }

        public async Task<List<Mail>> GetAllMails(string mailId)
        {
            List<Mail> mails = new List<Mail>();
            var firstMail = await _mailRepository.GetSingle(x => x.MailId == mailId);
            if (firstMail != null)
            {
                mails.Add(firstMail);
                var mergedMails = await GetMergedMailsOfMail(firstMail.MailId);
                if (mergedMails != null && mergedMails.Count > 0)
                {
                    mails.AddRange(mergedMails);
                }

                var historyMails = await _mailRepository.GetMultiple(x => x.FirstReferenceMailId != null && x.FirstReferenceMailId == firstMail.MailId);
                foreach (var item in historyMails)
                {
                    mails.Add(item);
                    var mergedMailsOfHistories = await GetMergedMailsOfMail(item.MailId);
                    if (mergedMailsOfHistories != null && mergedMailsOfHistories.Count > 0)
                    {
                        mails.AddRange(mergedMailsOfHistories);
                    }
                }
            }
            mails = mails.OrderByDescending(x => x.DateTime).ToList();
            return mails;
        }

        public async Task<List<MailAttachmentModel>> GetAllAttachments(string mailId)
        {
            List<MailAttachmentModel> attachments = new List<MailAttachmentModel>();
            var firstMail = await _mailRepository.GetSingle(x => x.MailId == mailId);
            if (firstMail != null)
            {
                var cur_attachments = await GetAttachments(firstMail.MailId);
                if (cur_attachments != null && cur_attachments.Count() > 0)
                {
                    attachments.AddRange(cur_attachments);
                }
                var historyMails = await _mailRepository.GetMultiple(x => x.FirstReferenceMailId != null && x.FirstReferenceMailId == firstMail.MailId);
                foreach (var item in historyMails)
                {
                    var cur_attachments1 = await GetAttachments(item.MailId);
                    if (cur_attachments1 != null && cur_attachments1.Count() > 0)
                    {
                        attachments.AddRange(cur_attachments1);
                    }
                }
            }
            return attachments;
        }

        public async Task<List<MailAttachmentModel>> GetMailAttachmentsWithPhysicalPath(List<int> attachmentIds)
        {
            List<MailAttachmentModel> attachments = new List<MailAttachmentModel>();
            if (attachmentIds != null && attachmentIds.Count > 0)
            {
                string targetPath = _configuration["FilesStorageLocation"] + "TicketAttachments";
                var domain = _authServices.GetDomain();
                targetPath = Path.Combine(_hostingEnvironment.WebRootPath, targetPath, domain);

                var attachmentRecords = await _attachmentsRepository.GetMultiple(x => attachmentIds.Contains(x.Id));
                foreach (var item in attachmentRecords)
                {
                    var attachment = _mapper.Map<MailAttachmentModel>(item);
                    var path = Path.Combine(targetPath, attachment.FilePath);
                    attachment.FilePath = path;

                    attachments.Add(attachment);
                }
            }

            return attachments;
        }

        public async Task<ModuleImageProperties> UploadInlineTicketImageToBlob(string filePath)
        {
            var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _smtpConfiguration);
            var domain = _authServices.GetDomain();
            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            return await imageHangeFireServices.ProcessImage(filePath, domain, tenant);
        }

        public async Task MergeTicket(string parentMailId, List<string> childMailIds)
        {
            if (childMailIds != null && childMailIds.Count > 0)
            {
                var obj = await _mergeMailRepository.GetSingle(x => x.MailId == parentMailId);
                if (obj == null)
                {
                    List<string> mergeMails = new List<string>();
                    mergeMails.AddRange(childMailIds);
                    MergedMail mergedMail = new MergedMail();
                    mergedMail.MailId = parentMailId;
                    mergeMails.Distinct();
                    mergedMail.MergedMails = JsonConvert.SerializeObject(mergeMails);
                    await _mergeMailRepository.Add(mergedMail);
                }
                else
                {
                    List<string> mergeMails = new List<string>();
                    if (!string.IsNullOrEmpty(obj.MergedMails))
                    {
                        var existingMails = JsonConvert.DeserializeObject<List<string>>(obj.MergedMails);
                        mergeMails.AddRange(existingMails);
                    }
                    if (childMailIds != null && childMailIds.Count > 0)
                    {
                        mergeMails.AddRange(childMailIds);
                    }
                    mergeMails.Distinct();
                    obj.MergedMails = JsonConvert.SerializeObject(mergeMails);
                    await _mergeMailRepository.Update(obj);
                }
            }
        }

        public async Task<MailAttachment> GetAttachment(int id)
        {
            return await _attachmentsRepository.GetSingle(x => x.Id == id);
        }

        public async Task<MergedMail> GetMergedMail(string mailId)
        {
            return await _mergeMailRepository.GetSingle(x => x.MailId == mailId);
        }

        private async Task<List<MailAttachmentModel>> GetAttachments(string mailId)
        {
            List<MailAttachmentModel> attachments = null;
            var attchmentRecords = await _attachmentsRepository.GetMultiple(x => x.MailId == mailId);
            if (attchmentRecords != null && attchmentRecords.Count() > 0)
            {
                attachments = _mapper.Map<List<MailAttachmentModel>>(attchmentRecords);
            }
            return attachments;
        }

        private async Task<List<MergedMailDTO>> GetMergedMails(string mailId)
        {
            List<MergedMailDTO> mails = null;
            var obj = await _mergeMailRepository.GetSingle(x => x.MailId.Equals(mailId));
            if (obj != null && !string.IsNullOrEmpty(obj.MergedMails))
            {
                mails = new List<MergedMailDTO>();
                var mailIds = JsonConvert.DeserializeObject<List<string>>(obj.MergedMails);
                foreach (var id in mailIds)
                {
                    var firstMail = await _mailRepository.GetSingle(x => x.MailId == id);
                    if (firstMail != null)
                    {
                        var fistMailModel = _mapper.Map<MergedMailDTO>(firstMail);
                        fistMailModel.Attachments = await GetAttachments(firstMail.MailId);
                        mails.Add(fistMailModel);
                        var historyMails = await _mailRepository.GetMultiple(x => x.FirstReferenceMailId != null && x.FirstReferenceMailId.Equals(firstMail.MailId));
                        foreach (var item in historyMails)
                        {
                            var mailModel = _mapper.Map<MergedMailDTO>(item);
                            mailModel.Attachments = await GetAttachments(item.MailId);
                            mails.Add(mailModel);
                        }
                        var mergedMails = await GetMergedMails(id);//recursive function to get all merged tickets
                        if (mergedMails != null && mergedMails.Count() > 0)
                        {
                            mails.AddRange(mergedMails);
                        }
                    }
                }

                mails = mails.GroupBy(x => x.MailId).Select(x => x.First()).OrderByDescending(x => x.DateTime).ToList();
            }
            return mails;
        }

        private async Task<List<Mail>> GetMergedMailsOfMail(string mailId)
        {
            List<Mail> mails = null;
            var obj = await _mergeMailRepository.GetSingle(x => x.MailId == mailId);
            if (obj != null && !string.IsNullOrEmpty(obj.MergedMails))
            {
                mails = new List<Mail>();
                var mailIds = JsonConvert.DeserializeObject<List<string>>(obj.MergedMails);
                foreach (var id in mailIds)
                {
                    var firstMail = await _mailRepository.GetSingle(x => x.MailId.Equals(id));
                    if (firstMail != null)
                    {
                        mails.Add(firstMail);
                        var historyMails = await _mailRepository.GetMultiple(x => x.FirstReferenceMailId != null && x.FirstReferenceMailId.Equals(firstMail.MailId));
                        foreach (var item in historyMails)
                        {
                            mails.Add(item);
                        }
                    }
                    var mergedMails = await GetMergedMailsOfMail(id);//recursive function to get all merged tickets
                    if (mergedMails != null && mergedMails.Count() > 0)
                    {
                        mails.AddRange(mergedMails);
                    }
                }

                mails = mails.GroupBy(x => x.MailId).Select(x => x.First()).OrderByDescending(x => x.DateTime).ToList();
            }
            return mails;
        }
    }
}
