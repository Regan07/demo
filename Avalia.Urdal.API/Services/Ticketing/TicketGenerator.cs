using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using System.Threading.Tasks;
using System.Linq;
using Newtonsoft.Json;
using Avalia.Urdal.BLL.Models;
using MailKit.Net.Imap;
using MailKit;
using MailKit.Search;
using ProcessDrive.Libs.PDOData;
using MimeKit;
using Avalia.Urdal.API.Helpers;
using System.IO;
using System.Text;
using Spire.Doc;
using Avalia.Urdal.API.Services.HangfireJobs;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketGenerator
    {
        private readonly IDBRepository<Mail> _mailsRepository;
        private readonly IDBRepository<Ticket> _ticketsRepository;
        private readonly IDBRepository<RestrictedMail> _restrictedMailRepository;
        private readonly IDBRepository<MailAttachment> _mailAttachmentRepository;
        private readonly IDBRepository<NotificationMail> _notificationMailRepository;
        private readonly IDBRepository<MergedMail> _mergedMailRepository;
        private readonly IDBRepository<TicketStatus> _statusRepository;
        private readonly IDBRepository<TicketPriority> _priorityRepository;
        private readonly IDBRepository<TicketCategory> _categoryRepository;
        private readonly IDBRepository<MailConfiguration> _mailConfigRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<TicketAutoAssignStatusSetting> _autoAssignStatusSettingsRepository;
        private readonly IDBRepository<TicketAutoAssignUserSetting> _autoAssignUserSettingsRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ITicketHistoryService _ticketHistoryRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private int _errorCount = 0;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private string _webRootPath;
        private string _domain;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ITicketMailServices _mailServices;
        private readonly Tenant _tenant;

        public TicketGenerator(ILoggerManager logger,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            ITicketMailServices mailServices,
            string webRootPath,
            Tenant tenant)
        {
            _logger = logger;
            _tenant = tenant;
            _configuration = configuration;
            _webRootPath = webRootPath;
            _domain = tenant.Domain;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _smtpConfiguration = smtpConfiguration;

            _notificationMailRepository = new DBRepository<NotificationMail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mailsRepository = new DBRepository<Mail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _ticketsRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _restrictedMailRepository = new DBRepository<RestrictedMail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mailAttachmentRepository = new DBRepository<MailAttachment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mergedMailRepository = new DBRepository<MergedMail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _statusRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _priorityRepository = new DBRepository<TicketPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _categoryRepository = new DBRepository<TicketCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mailConfigRepository = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _autoAssignStatusSettingsRepository = new DBRepository<TicketAutoAssignStatusSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _autoAssignUserSettingsRepository = new DBRepository<TicketAutoAssignUserSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
            _ticketHistoryRepository = new TicketHistoryService(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }

        public async Task<TicketSyncResult> SyncMailsAndCreateTickets(ImapClient client, MailConfiguration mailConfig, string ticketTerm,
            string ticketCreationResponse, string mailReceivedNotification)
        {
            _errorCount = 0;
            TicketSyncResult syncResult = new TicketSyncResult();
            try
            {
                syncResult.InboxItems = await SyncInbox(client, mailConfig, mailConfig.LastSynced ?? mailConfig.SyncFrom,
                    ticketTerm, ticketCreationResponse, mailReceivedNotification);
                syncResult.OutboxItems = await SyncOutbox(client, mailConfig.LastSynced ?? mailConfig.SyncFrom, mailConfig.Id);
                syncResult.SystemErrors = _errorCount;
            }
            catch (Exception ex)
            {
                _errorCount++;
                // _logger.LogError("SyncMailsAndCreateTickets()-" + ex.ToString());
            }

            if (syncResult.InboxItems == null)
            {
                syncResult.InboxItems = new TicketInboxItems();
            }
            if (syncResult.OutboxItems == null)
            {
                syncResult.OutboxItems = new TicketOutboxItems();
            }

            return syncResult;
        }

        private async Task<TicketInboxItems> SyncInbox(ImapClient client, MailConfiguration mailConfig, DateTime? from, string ticketTerm,
            string ticketCreationResponse, string mailReceivedNotification)
        {
            int mailboxId = mailConfig.Id;
            Ticket ticketObject = new Ticket();
            TicketInboxItems syncResult = new TicketInboxItems();

            var inbox = client.Inbox;
            inbox.Open(FolderAccess.ReadOnly);
            IList<UniqueId> mails = new List<UniqueId>();

            List<UniqueId> uniqueIds = new List<UniqueId>();
            var todaysUids = await GetTodaysUids();
            if (todaysUids != null && todaysUids.Count > 0)
            {

                foreach (var item in todaysUids)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        UniqueId uniqueId = new UniqueId();
                        if (UniqueId.TryParse(item, out uniqueId))
                        {
                            uniqueIds.Add(uniqueId);
                        }
                    }
                }
            }

            var fromDate = (DateTime)from;

            if (uniqueIds.Count > 0)
            {
                //_logger.LogInfo("Today's ids count =" + uniqueIds.Count);
                mails = inbox.Search(SearchQuery.DeliveredAfter(fromDate).And(SearchQuery.Not(SearchQuery.Uids(uniqueIds))));
            }
            else
            {
                mails = inbox.Search(SearchQuery.DeliveredAfter(fromDate));
            }

            syncResult.TotalFound = mails.Count;
            List<UniqueId> newMails = new List<UniqueId>();
            if (mails != null && mails.Count > 0)
            {
                List<string> mailIds = new List<string>();
                foreach (var item in mails)
                {
                    mailIds.Add(item.ToString());
                }

                var allExistingIds = await GetExisitingUniqueIds(mailIds);
                foreach (var id in mails)
                {
                    if (!allExistingIds.Contains(id.ToString()))
                    {
                        newMails.Add(id);
                    }
                }
            }

            if (newMails != null && newMails.Count > 0)
            {
                //sync

                int ticketStatus = 0;
                var statusObj = await GetDefaultTicketStatus();
                if (statusObj != null)
                {
                    ticketStatus = statusObj.Id;
                }
                int? ticketPriority = await GetDefaultTicketPriority();
                int? ticketType = await GetDefaultTicketType();

                var restrictedMails = await _restrictedMailRepository.GetAll();
                List<string> mailsListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain == null ||
                                                    !(bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();
                List<string> domainListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain != null &&
                                            (bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();

                var autoSetUserList = await _autoAssignUserSettingsRepository.GetAll();
                var autoSetStatusList = await _autoAssignStatusSettingsRepository.GetAll();

                foreach (var item in newMails)
                {
                    try
                    {
                        var message = inbox.GetMessage(item);
                        bool excludeThisMail = false;
                        var fromAddresses = ConstructFromOrToAddress(message.From);
                        foreach (var fromAddress in fromAddresses)
                        {
                            if (mailsListTobeExcluded.Contains(fromAddress.Address))
                            {
                                excludeThisMail = true;
                            }
                            else
                            {
                                string[] words = fromAddress.Address.Split('@');
                                if (words != null && words.Count() >= 2)
                                {
                                    var domain = words[1];
                                    if (domainListTobeExcluded.Contains(domain))
                                    {
                                        excludeThisMail = true;
                                    }
                                }
                            }
                        }
                        if (!excludeThisMail)
                        {
                            var existingMailObj = GetMailByMailId(message.MessageId);
                            var existingNotificationMailObj = GetNotificationMailByMailId(message.MessageId);
                            if (existingMailObj == null && existingNotificationMailObj == null)
                            {
                                if (message.References == null || message.References.Count == 0)
                                {//it is a new mail so create new ticket and add the mail as the first mail
                                    int ticketNumber = 0;
                                    string ticketNumberStr = GetTicketNumber(message, ticketTerm);
                                    if (!string.IsNullOrEmpty(ticketNumberStr))
                                    {
                                        if (Int32.TryParse(ticketNumberStr, out ticketNumber))
                                        {
                                        }
                                    }
                                    var ticketObj = await GetTicketByNumber(ticketNumber);
                                    if (ticketObj == null)
                                    {
                                        //this is the first mail, so create ticket
                                        Ticket ticket = new Ticket();
                                        ticket.Number = await GetTicketNumber();
                                        ticket.MailId = message.MessageId;
                                        ticket.MailboxId = mailboxId;

                                        if (ticketStatus != 0)
                                        {
                                            ticket.Status = ticketStatus;
                                            ticket.StatusLastChangedAt = DateTime.Now;
                                        }

                                        if (ticketPriority != null)
                                        {
                                            ticket.Priority = ticketPriority ?? 0;//default value
                                        }

                                        if (ticketType != null)
                                        {
                                            ticket.Category_Id = ticketType;//default value
                                        }

                                        ticket.Created_At = message.Date.DateTime;
                                        Mail mail = await ConstructMail(message, mailboxId, item);
                                        var newTicket = await AddTicket(ticket, 0, statusObj, mail, ticketTerm, mailConfig, autoSetUserList.ToList(), autoSetStatusList.ToList());
                                        if (newTicket != null)
                                        {
                                            ticketObject = newTicket;
                                            syncResult.TotalCreated++;
                                            //now add mail
                                            await AddMail(mail);
                                            await SaveAttachment(message);
                                            await UpdateUnread(mail.MailId, true);

                                            //send mail notification about ticket creation
                                            string caseNumber = $"[{ticketTerm}#{newTicket.Number}]";
                                            // SendTicketCreatedNotification(caseNumber, message, ticketCreationResponse);
                                        }
                                        else
                                        {
                                            syncResult.TotalFailed++;
                                        }
                                    }
                                    else
                                    {
                                        //this ticket already exists! so add the mail as merged mail
                                        Mail mail = await ConstructMail(message, mailboxId, item);
                                        mail.FirstReferenceMailId = ticketObj.MailId;
                                        await AddMail(mail);
                                        await SaveAttachment(message);
                                        string parentMailId = ticketObj.MailId;
                                        //  List<string> childMailIds = new List<string>() { message.MessageId };
                                        // SaveMergedMails(parentMailId, childMailIds);
                                        await UpdateUnread(parentMailId, true);

                                        //check if the ticket is closed, and re-open it
                                        await CheckTicketStatusAndReopen(ticketObj.MailId, ticketStatus);

                                        //send mail received notification
                                        string caseNumber = $"[{ticketTerm}#{ticketObj.Number}]";
                                        // sendNewMailReceivedNotification(caseNumber, message, mailReceivedNotification);

                                    }
                                }
                                else
                                {
                                    Mail mail = await ConstructMail(message, mailboxId, item);
                                    var currExistingMailObj = await GetMailByMailId(mail.FirstReferenceMailId);
                                    if (currExistingMailObj == null)
                                    {
                                        int ticketNumber = 0;
                                        string ticketNumberStr = GetTicketNumber(message, ticketTerm);
                                        if (!string.IsNullOrEmpty(ticketNumberStr))
                                        {
                                            if (Int32.TryParse(ticketNumberStr, out ticketNumber))
                                            {
                                            }
                                        }
                                        var ticketObj = await GetTicketByNumber(ticketNumber);
                                        if (ticketObj == null)
                                        {
                                            //since the this mail's first reference is not found, it means that this is a new mail, so create ticket
                                            mail.FirstReferenceMailId = null;
                                            mail.MailReferences = null;

                                            //this is the first mail, so create ticket
                                            Ticket ticket = new Ticket();
                                            ticket.Number = await GetTicketNumber();
                                            ticket.MailId = message.MessageId;
                                            ticket.MailboxId = mailboxId;

                                            if (ticketStatus != 0)
                                            {
                                                ticket.Status = ticketStatus;//default value
                                                ticket.StatusLastChangedAt = DateTime.Now;
                                            }

                                            if (ticketPriority != null)
                                            {
                                                ticket.Priority = ticketPriority ?? 0;//default value
                                            }

                                            if (ticketType != null)
                                            {
                                                ticket.Category_Id = ticketType;//default value
                                            }

                                            ticket.Created_At = message.Date.DateTime;
                                            var newTicket = await AddTicket(ticket, 0, statusObj, mail, ticketTerm, mailConfig, autoSetUserList.ToList(), autoSetStatusList.ToList());
                                            if (newTicket != null)
                                            {

                                                syncResult.TotalCreated++;
                                                //now add mail
                                                await AddMail(mail);
                                                await SaveAttachment(message);
                                                await UpdateUnread(mail.MailId, true);

                                                //send mail notification about ticket creation
                                                string caseNumber = $"[{ticketTerm}#{newTicket.Number}]";
                                                // SendTicketCreatedNotification(caseNumber, message, ticketCreationResponse);
                                            }
                                            else
                                            {
                                                syncResult.TotalFailed++;
                                            }
                                        }
                                        else
                                        {
                                            //this ticket already exists! so add the mail as merged mail
                                            mail.FirstReferenceMailId = ticketObj.MailId;
                                            await AddMail(mail);
                                            await SaveAttachment(message);
                                            string parentMailId = ticketObj.MailId;
                                            // List<string> childMailIds = new List<string>() { message.MessageId };
                                            //SaveMergedMails(parentMailId, childMailIds);
                                            await UpdateUnread(parentMailId, true);

                                            //check if the ticket is closed, and re-open it
                                            await CheckTicketStatusAndReopen(ticketObj.MailId, ticketStatus);

                                            //send mail received notification
                                            string caseNumber = $"[{ticketTerm}#{ticketObj.Number}]";
                                            // sendNewMailReceivedNotification(caseNumber, message, mailReceivedNotification);
                                        }
                                    }
                                    else
                                    {
                                        //this must be a consecutive mail, so add it without creating ticket
                                        await AddMail(mail);
                                        await SaveAttachment(message);
                                        await UpdateUnread(mail.FirstReferenceMailId, true);

                                        //check if the ticket is closed, and re-open it
                                        await CheckTicketStatusAndReopen(mail.FirstReferenceMailId, ticketStatus);

                                        //send mail received notification
                                        string caseNumber = string.Empty;
                                        var ticketObj = await GetTicketByMailId(mail.FirstReferenceMailId);
                                        if (ticketObj != null)
                                        {
                                            caseNumber = $"[{ticketTerm}#{ticketObj.Number}]";
                                        }
                                    }
                                }
                            }
                        }
                        else
                        {
                            // _logger.LogInfo("this mail is exluded: " + message.Subject);
                        }

                    }
                    catch (Exception)
                    {
                        _errorCount++;
                        // _logger.LogError("SyncInbox() Loop- " + exc.ToString());
                    }
                }
            }
            await _ticketHistoryRepository.SaveTimelinesForTickets(null, ticketObject);
            return syncResult;
        }

        private async Task<TicketOutboxItems> SyncOutbox(ImapClient client, DateTime? from, int mailboxId)//dont create ticket here
        {
            TicketOutboxItems outboxItems = new TicketOutboxItems();
            try
            {
                var outbox = client.GetFolder(SpecialFolder.Sent);
                outbox.Open(FolderAccess.ReadOnly);
                IList<UniqueId> sentMails = new List<UniqueId>();

                List<UniqueId> uniqueIds = new List<UniqueId>();
                var todaysUids = await GetTodaysUids();
                if (todaysUids != null && todaysUids.Count > 0)
                {

                    foreach (var item in todaysUids)
                    {
                        if (!string.IsNullOrEmpty(item))
                        {
                            UniqueId uniqueId = new UniqueId();
                            if (UniqueId.TryParse(item, out uniqueId))
                            {
                                uniqueIds.Add(uniqueId);
                            }
                        }
                    }
                }

                var fromDate = (DateTime)from;
                if (uniqueIds.Count > 0)
                {
                    //_logger.LogInfo("Today's ids count =" + uniqueIds.Count);
                    sentMails = outbox.Search(SearchQuery.DeliveredAfter(fromDate).And(SearchQuery.Not(SearchQuery.Uids(uniqueIds))));
                }
                else
                {
                    sentMails = outbox.Search(SearchQuery.DeliveredAfter(fromDate));
                }

                outboxItems.TotalFound = sentMails.Count;
                var restrictedMails = await _restrictedMailRepository.GetAll();
                List<string> mailsListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain == null ||
                                                    !(bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();
                List<string> domainListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain != null &&
                                            (bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();

                foreach (var item in sentMails)
                {
                    var mailObj = await GetMailByUniqueId(item.ToString());
                    if (mailObj == null)
                    {
                        try
                        {
                            var message = outbox.GetMessage(item);
                            bool excludeThisMail = false;
                            var fromAddresses = ConstructFromOrToAddress(message.To);
                            foreach (var fromAddress in fromAddresses)
                            {
                                if (mailsListTobeExcluded.Contains(fromAddress.Address))
                                {
                                    excludeThisMail = true;
                                }
                                else
                                {
                                    string[] words = fromAddress.Address.Split('@');
                                    if (words != null && words.Count() >= 2)
                                    {
                                        var domain = words[1];
                                        if (domainListTobeExcluded.Contains(domain))
                                        {
                                            excludeThisMail = true;
                                        }
                                    }
                                }
                            }
                            if (!excludeThisMail)
                            {
                                var existingMailObj = GetMailByMailId(message.MessageId);
                                var existingNotificationMailObj = GetNotificationMailByMailId(message.MessageId);

                                if (existingMailObj == null && existingNotificationMailObj == null)
                                {
                                    if (message.References != null && message.References.Count > 0)//if only sent mail is having refs, add it
                                    {
                                        Mail mail = await ConstructMail(message, mailboxId, item);
                                        await AddMail(mail);
                                        await SaveAttachment(message);
                                        await UpdateUnread(mail.FirstReferenceMailId, false);
                                        outboxItems.TotalCreated++;
                                    }
                                }
                            }

                        }
                        catch (Exception ex)
                        {
                            _errorCount++;
                            // _logger.LogError("SyncOutbox() Loop:" + ex.ToString());
                        }
                    }

                }
            }
            catch (Exception)
            {
                //_logger.LogError("SyncOutbox():" + ex.ToString());
            }
            return outboxItems;
        }

        private string GetTicketNumber(MimeMessage message, string ticketTerm)
        {
            var match = extractTicketNumber(message.Subject, ticketTerm);
            if (string.IsNullOrEmpty(match) && !string.IsNullOrEmpty(message.TextBody))
            {
                match = extractTicketNumber(message.TextBody, ticketTerm);
            }
            if (string.IsNullOrEmpty(match) && !string.IsNullOrEmpty(message.HtmlBody))
            {
                match = extractTicketNumber(message.HtmlBody, ticketTerm);
            }
            return match;
        }

        private string extractTicketNumber(string strVal, string ticketTerm)
        {
            string result = null;
            string ticketPrefix = $"[{ticketTerm}#";
            string ticketSuffix = "]";
            try
            {
                int pFrom = strVal.IndexOf(ticketPrefix);
                if (pFrom != -1)
                {
                    var subString = strVal.Substring(pFrom);
                    int pTo = subString.IndexOf(ticketSuffix);
                    if (pTo != -1)
                    {
                        pTo = pTo + pFrom;
                        pFrom = pFrom + ticketPrefix.Length;
                        result = strVal.Substring(pFrom, pTo - pFrom);
                    }
                }
                if (string.IsNullOrEmpty(result))
                {
                    ticketPrefix = $"{ticketTerm}#";
                    pFrom = strVal.IndexOf(ticketPrefix);
                    if (pFrom != -1)
                    {
                        pFrom = pFrom + ticketPrefix.Length;
                        var foundString = strVal.Substring(pFrom);
                        if (!string.IsNullOrEmpty(foundString))
                        {
                            for (int i = 0; i < foundString.Length; i++)
                            {
                                if (Char.IsDigit(foundString[i]))
                                {
                                    result += foundString[i];
                                }
                                else
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {

            }

            return result;
        }

        private async Task SaveAttachment(MimeMessage message)
        {
            foreach (MimeEntity attachment in message.Attachments)
            {
                try
                {
                    var fileName = attachment.ContentDisposition?.FileName ?? attachment.ContentType.Name;
                    string targetLocation = _configuration["FilesStorageLocation"] + "TicketAttachments";
                    targetLocation = Path.Combine(_webRootPath, targetLocation, _domain);
                    if (!Directory.Exists(targetLocation))
                    {
                        Directory.CreateDirectory(targetLocation);
                    }
                    string extension = Path.GetExtension(fileName);
                    string filePath = $"{Guid.NewGuid().ToString()}{extension}";
                    string savePath = Path.Combine(targetLocation, filePath);
                    using (var stream = File.Create(savePath))
                    {
                        if (attachment is MessagePart)
                        {
                            var rfc822 = (MessagePart)attachment;

                            rfc822.Message.WriteTo(stream);
                        }
                        else
                        {
                            var part = (MimePart)attachment;

                            part.Content.DecodeTo(stream);
                        }
                    }
                    MailAttachment attachmentObj = new MailAttachment();
                    attachmentObj.MailId = message.MessageId;
                    attachmentObj.OriginalFileName = fileName;
                    attachmentObj.Extension = extension;
                    attachmentObj.FilePath = filePath;
                    await AddAttachment(attachmentObj);
                }
                catch (Exception ex)
                {
                    _logger.LogError("SaveAttachment()- " + ex.ToString());
                }
            }
        }

        private async Task<Mail> ConstructMail(MimeMessage message, int mailboxId, UniqueId uniqueId)
        {
            Mail mail = new Mail();
            mail.UniqueId = uniqueId.ToString();
            mail.MailId = message.MessageId;
            mail.Subject = message.Subject;
            mail.MailFrom = JsonConvert.SerializeObject(ConstructFromOrToAddress(message.From));
            mail.MailTo = JsonConvert.SerializeObject(ConstructFromOrToAddress(message.To));
            mail.MailCc = JsonConvert.SerializeObject(ConstructFromOrToAddress(message.Cc));
            mail.MailBcc = JsonConvert.SerializeObject(ConstructFromOrToAddress(message.Bcc));
            mail.Body = await GetHTMLBody(message);//message.HtmlBody;//
            if (string.IsNullOrEmpty(mail.Body))
            {
                mail.Body = message.TextBody;
            }
            mail.DateTime = message.Date.UtcDateTime.ToLocalTime();
            if (message.References != null && message.References.Count > 0)
            {
                mail.MailReferences = JsonConvert.SerializeObject(message.References);
                mail.FirstReferenceMailId = message.References[0];
            }
            else
            {
                mail.MailReferences = null;
                mail.FirstReferenceMailId = null;
            }
            mail.MailboxId = mailboxId;
            return mail;
        }

        private async Task<string> GetHTMLBody(MimeMessage mimemessage)
        {
            StringBuilder rValue = new StringBuilder();
            rValue.Append(mimemessage.HtmlBody ?? string.Empty);
            foreach (object partObj in mimemessage.BodyParts)
            {
                if (partObj.GetType() == typeof(MimePart))
                {
                    MimePart part = (MimePart)partObj;
                    if (!part.IsAttachment && part.ContentId != null)
                    {
                        using (Stream stream = new MemoryStream())
                        {
                            part.Content.WriteTo(stream);
                            stream.Flush();
                            stream.Seek(0, SeekOrigin.Begin);
                            using (StreamReader sr = new StreamReader(stream))
                            {
                                string targetPath = CommonHelper.GetTempFolderPath(_domain);
                                //get image folder
                                var imageFolder = $"Ticket_Images/{_domain}";
                                var imageFolderPath = Path.Combine(targetPath, imageFolder);
                                if (!Directory.Exists(imageFolderPath))
                                {
                                    Directory.CreateDirectory(imageFolderPath);
                                }
                                var imageName = Guid.NewGuid().ToString() + Path.GetExtension(part.FileName);
                                var imagePath = Path.Combine(imageFolderPath, imageName);
                                File.WriteAllBytes(imagePath, Convert.FromBase64String(sr.ReadToEnd()));

                                var imageUploaded = await uploadInlineTicketImageToBlob(imagePath);

                                String cid = String.Format("src=\"cid:{0}", part.ContentId);
                                string imageUrl = imageUploaded.BlobUrl;
                                var replacement = " src=\"" + imageUrl + "\"";
                                rValue.Replace(cid, replacement);
                            }
                        }
                    }
                }

            }
            return rValue.ToString();
        }

        private async Task<ModuleImageProperties> uploadInlineTicketImageToBlob(string filePath)
        {
            var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _smtpConfiguration);
            return await imageHangeFireServices.ProcessImage(filePath, _domain, _tenant);
        }

        private List<MailAddress> ConstructFromOrToAddress(InternetAddressList internetAddresses)
        {
            List<MailAddress> mailAddresses = new List<MailAddress>();
            foreach (var item in internetAddresses)
            {
                if (item.GetType() == typeof(GroupAddress))
                {
                    var address = (GroupAddress)item;
                    MailAddress mailAddress = new MailAddress();
                    //mailAddress.Address = address.;
                    mailAddress.Name = address.Name;
                    mailAddresses.Add(mailAddress);
                }
                else
                {
                    var address = (MailboxAddress)item;
                    MailAddress mailAddress = new MailAddress();
                    mailAddress.Address = address.Address;
                    mailAddress.Name = address.Name;
                    mailAddresses.Add(mailAddress);
                }

            }
            return mailAddresses;
        }

        private async Task<bool> AddMail(Mail mail)
        {
            if (!string.IsNullOrEmpty(mail.MailId))
            {
                await _mailsRepository.Add(mail);
            }
            return true;
        }

        public async Task AddAttachment(MailAttachment attachment)
        {
            await _mailAttachmentRepository.Add(attachment);
        }

        public async Task AddNotificationMail(NotificationMail notificationMail)
        {
            await _notificationMailRepository.Add(notificationMail);
        }

        //public void SaveMergedMails(string parentMailId, List<string> childMailIds)
        //{
        //    if (childMailIds != null && childMailIds.Count > 0)
        //    {
        //        var obj = _mergedMailRepository.GetSingle(x => x.MailId.Equals(parentMailId));
        //        if (obj == null)
        //        {
        //            MergedMail mergedMail = new MergedMail();
        //            mergedMail.MailId = parentMailId;
        //            mergedMail.MergedMails = JsonConvert.SerializeObject(childMailIds);
        //            _mergedMailRepository.Add(mergedMail);
        //        }
        //        else
        //        {
        //            List<string> existingMails = new List<string>();
        //            if (!string.IsNullOrEmpty(obj.MergedMails))
        //            {
        //                existingMails = JsonConvert.DeserializeObject<List<string>>(obj.MergedMails);
        //            }
        //            existingMails.Distinct();
        //            existingMails.AddRange(childMailIds);
        //            obj.MergedMails = JsonConvert.SerializeObject(existingMails);
        //            _mergedMailRepository.Update(x =>x._id == obj._id, obj);
        //        }
        //    }
        //}

        public async Task<TicketStatus> GetDefaultTicketStatus()
        {
            var obj = await _statusRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return null;
            }
        }

        public async Task<int?> GetDefaultTicketType()
        {
            var obj = await _categoryRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (obj != null)
            {
                return obj.Id;
            }
            else
            {
                return null;
            }
        }

        public async Task<int?> GetDefaultTicketPriority()
        {
            var obj = await _priorityRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (obj != null)
            {
                return obj.Id;
            }
            else
            {
                return null;
            }
        }

        public async Task<Ticket> GetTicketByNumber(int number)
        {
            return await _ticketsRepository.GetSingle(x => x.Number != null && x.Number == number);
        }

        public async Task<Ticket> GetTicketByMailId(string mailid)
        {
            return await _ticketsRepository.GetSingle(x => x.MailId != null && x.MailId == mailid);
        }

        public async Task<Ticket> AddTicket(Ticket ticket, int? customerId, TicketStatus statusObj, Mail mailObj,
            string ticketTerm, MailConfiguration mailConfiguration,
            List<TicketAutoAssignUserSetting> autoAssignUserSettings,
            List<TicketAutoAssignStatusSetting> autoAssignStatusSettings)
        {
            try
            {
                if (ticket.MailId != null)
                {
                    var ticketObj = await _ticketsRepository.GetSingle(x => x.MailId.Equals(ticket.MailId));
                    if (ticketObj == null)
                    {
                        ticket.Customer_Id = customerId;
                        ticket.Modified_At = DateTime.Now;

                        var mailFrom = JsonConvert.DeserializeObject<List<MailAddress>>(mailObj.MailFrom);
                        var toAddresses = JsonConvert.DeserializeObject<List<MailAddress>>(mailObj.MailTo);

                        //auto set user/group & status
                        if (autoAssignUserSettings != null && autoAssignUserSettings.Count > 0)
                        {
                            foreach (var item in autoAssignUserSettings)
                            {
                                if (item.MustBeFromOrTo == Constants.EMAIL_MUST_BE_FROM
                                    && mailFrom != null && mailFrom.Count > 0)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, mailFrom);

                                    if (mailAddressFound)
                                    {
                                        if (item.UserId != 0)
                                        {
                                            ticket.AssignedTo = item.UserId;
                                        }
                                        else if (item.GroupId != 0)
                                        {
                                            ticket.AssignedTo_Group = item.GroupId;
                                        }
                                    }
                                }
                                else if (item.MustBeFromOrTo == Constants.EMAIL_MUST_BE_TO)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, toAddresses);

                                    if (mailAddressFound)
                                    {
                                        if (item.UserId != 0)
                                        {
                                            ticket.AssignedTo = item.UserId;
                                        }
                                        else if (item.GroupId != 0)
                                        {
                                            ticket.AssignedTo_Group = item.GroupId;
                                        }
                                    }
                                }
                            }
                        }
                        if (autoAssignStatusSettings != null && autoAssignStatusSettings.Count > 0)
                        {
                            foreach (var item in autoAssignStatusSettings)
                            {
                                if (item.MustBeFromOrTo == Constants.EMAIL_MUST_BE_FROM
                                    && mailFrom != null && mailFrom.Count > 0)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, mailFrom);
                                    if (mailAddressFound)
                                    {
                                        ticket.Status = item.StatusId;
                                        ticket.StatusLastChangedAt = DateTime.Now;
                                    }
                                }
                                else if (item.MustBeFromOrTo == Constants.EMAIL_MUST_BE_TO)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, toAddresses);

                                    if (mailAddressFound)
                                    {
                                        ticket.Status = item.StatusId;
                                        ticket.StatusLastChangedAt = DateTime.Now;
                                    }
                                }
                            }
                        }

                        var newTicket = await _ticketsRepository.Add(ticket);

                        ////check for autoreply
                        if (statusObj != null && statusObj.Send_Auto_Reply)
                        {
                            if (mailObj != null && !string.IsNullOrEmpty(mailObj.MailTo))
                            {
                                var toMailAddressesObjs = JsonConvert.DeserializeObject<List<MailAddress>>(mailObj.MailTo);
                                if (toMailAddressesObjs != null && toMailAddressesObjs.Count > 0)
                                {
                                    var toMailAddresses = toMailAddressesObjs.Select(x => x.Address).ToList();
                                    //send category based autoreply
                                    await sendAutoReplyByStatus(newTicket, toMailAddresses, statusObj, ticketTerm, mailConfiguration, mailObj.Subject);
                                }
                            }
                        }
                        return newTicket;
                    }
                }
            }
            catch (Exception)
            {
                //_logger.Error("AddTicket()- Error occured for following record: " + JsonConvert.SerializeObject(ticket));
                throw;
            }
            return null;
        }

        private bool isMailFoundInAutoAssignSetting(string mailAddressFromSetting, bool isDomain, List<MailAddress> mailAddresses)
        {
            if (mailAddresses != null && mailAddresses.Count > 0)
            {
                foreach (var item in mailAddresses)
                {
                    var address = item.Address;
                    var domain = CommonHelper.GetDomainFromEmail(address);
                    if (mailAddressFromSetting == address || (isDomain && mailAddressFromSetting == domain))
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        private async Task sendAutoReplyByStatus(Ticket ticket, List<string> toAddresses,
            TicketStatus statusObj, string ticketTerm, MailConfiguration mailboxObj, string mailSubject)
        {
            if (!mailboxObj.DontSendAutoReply)
            {
                string ticketNumber = ticket.Number != null ? ticket.Number.ToString() : string.Empty;

                string subject = $"Auto reply from : {ticketTerm}#{ticketNumber} {mailSubject}";
                string fromAddress = mailboxObj.UserName;
                if (fromAddress != "rubanjoshva@gmail.com")
                {
                    var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                    MailSender.SendMailAsync(_smtpConfiguration, fromAddress, toAddresses, null, null, subject, statusObj.Auto_Reply, null);
                }
            }
        }

        public async Task<int> GetTicketNumber()
        {
            var entryValues = await _ticketsRepository.GetAll();
            var entry = entryValues.FirstOrDefault();
            int number = 100099;//default starting number
            if (entry != null && entry.Number != null)
            {
                number = (Int32)entry.Number;
            }
            int nextNumber = number + 1;
            nextNumber = await MakeSureNumber(nextNumber);
            return nextNumber;
        }

        public async Task UpdateUnread(string mailId, bool IsCustomerReplied)
        {
            if (!string.IsNullOrEmpty(mailId))
            {
                var record = await _ticketsRepository.GetSingle(x => x.MailId.Equals(mailId));
                if (record != null)
                {
                    record.HasUnread = true;
                    record.LastMailFromCustomer = IsCustomerReplied;
                    record.Modified_At = DateTime.Now;
                    await _ticketsRepository.Update(record);
                }
            }
        }

        public async Task CheckTicketStatusAndReopen(string mailId, int? defaultStatusId)
        {
            var ticket = await GetTicketByMailId(mailId);
            var ticketOldObj = await GetTicketByMailId(mailId);

            if (ticket != null && ticket.Status != null)
            {
                int? statusId = ticket.Status;
                var statusObj = await _statusRepository.GetSingle(x => x.Id == statusId);

                if (statusObj != null)
                {
                    if (statusObj.CanClose != null && (bool)statusObj.CanClose)
                    {
                        var reOpenStatusId = await _statusRepository.GetSingle(x => x.CanReopen);
                        if (reOpenStatusId != null)
                        {
                            ticket.Status = reOpenStatusId.Id;
                        }
                    }
                    else
                    {
                        // If the current status of the ticket is not "CanClose", then check if there is any state with "CanReopenAllState" enabled
                        var changeTicketStatusOnAnyState = await _statusRepository.GetSingle(x => x.CanReopenAllState != null && (bool)x.CanReopenAllState);
                        if (changeTicketStatusOnAnyState != null)
                        {
                            var reOpenStatusId = await _statusRepository.GetSingle(x => x.CanReopen);
                            if (ticket.Status != defaultStatusId && (reOpenStatusId == null || (ticket.Status != reOpenStatusId.Id)))
                            {
                                ticket.Status = changeTicketStatusOnAnyState.Id;
                            }
                        }
                    }
                }

                ticket.StatusLastChangedAt = DateTime.Now;
                await _ticketsRepository.Update(ticket);
                await _ticketHistoryRepository.SaveTimelinesForTickets(ticketOldObj, ticket);
            }
        }


        private async Task<int> MakeSureNumber(int number)
        {
            var ticketObj = await _ticketsRepository.GetSingle(x => x.Number == number);
            if (ticketObj != null)
            {
                number = number + 1;
                await MakeSureNumber(number);
            }
            return number;
        }

        public async Task<SystemConfiguration> GetSystemConfiguration()
        {
            return await _systemConfigRepository.GetSingle(x => x.Id != 0);
        }

        public async Task<List<MailConfiguration>> GetAllConfiguredMailAddresses()
        {
            var result = await _mailConfigRepository.GetAll();
            return result.ToList();
        }

        public async Task<bool> UpdateLastSyncedDateTime(int id, DateTime lastSyncedAt)
        {
            var obj = await _mailConfigRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.LastSynced = lastSyncedAt;
                await _mailConfigRepository.Update(obj);
            }
            return true;
        }

        public async Task<List<string>> GetExisitingUniqueIds(List<string> ids)
        {
            var records = await _mailsRepository.GetMultiple(x => ids.Contains(x.UniqueId));
            return records.Select(x => x.UniqueId).ToList();
        }

        public async Task<List<string>> GetTodaysUids()
        {
            DateTime currentDayStart = DateTime.Now.Date;
            DateTime currentDayEnds = DateTime.Now.Date.AddDays(1);
            var records = await _mailsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.UniqueId) && x.DateTime >= currentDayStart && x.DateTime < currentDayEnds);
            return records.Select(x => x.UniqueId).ToList();
        }

        public async Task<Mail> GetMailByMailId(string mailId)
        {
            return await _mailsRepository.GetSingle(x => x.MailId == mailId);
        }

        public async Task<Mail> GetMailByUniqueId(string uniqueid)
        {
            return await _mailsRepository.GetSingle(x => x.UniqueId == uniqueid);
        }

        public async Task<NotificationMail> GetNotificationMailByMailId(string mailId)
        {
            return await _notificationMailRepository.GetSingle(x => x.MailId == mailId);
        }

    }

    public class TicketSyncResult
    {
        public TicketInboxItems InboxItems { get; set; }
        public TicketOutboxItems OutboxItems { get; set; }

        public int SystemErrors { get; set; }
    }

    public class TicketInboxItems
    {
        public int TotalFound { get; set; }
        public int TotalCreated { get; set; }
        public int TotalFailed { get; set; }
    }

    public class TicketOutboxItems
    {
        public int TotalFound { get; set; }
        public int TotalCreated { get; set; }
    }
}
