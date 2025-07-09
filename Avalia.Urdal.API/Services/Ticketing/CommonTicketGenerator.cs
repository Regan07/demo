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
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Message = Microsoft.Graph.Message;
using Microsoft.Graph;
using MimeKit;
using System.IO;
using System.Linq;
using System.Text;
using Avalia.Urdal.DAL;
using Avalia.Urdal.Cache;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Constants = Avalia.Urdal.BLL.Models.Constants;
using Newtonsoft.Json;


namespace Avalia.Urdal.API.Services.Ticketing
{
    public class CommonTicketGenerator
    {
        private readonly IDBRepository<Mail> _mailsRepository;
        private readonly IDBRepository<Ticket> _ticketsRepository;
        private readonly IDBRepository<RestrictedMail> _restrictedMailRepository;
        private readonly IDBRepository<MailAttachment> _mailAttachmentRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        // private readonly IDBRepository<NotificationMail> _notificationMailRepository;
        private readonly IDBRepository<MergedMail> _mergedMailRepository;
        private readonly IDBRepository<TicketStatus> _statusRepository;
        private readonly IDBRepository<TicketPriority> _priorityRepository;
        private readonly IDBRepository<TicketCategory> _categoryRepository;
        private readonly ITicketHistoryService _ticketHistoryRepository;
        private readonly IDBRepository<MailConfiguration> _mailConfigRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<TicketAutoAssignStatusSetting> _autoAssignStatusSettingsRepository;
        private readonly IDBRepository<TicketAutoAssignUserSetting> _autoAssignUserSettingsRepository;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly ICacheServices<IsNewTicket> _cacheServices;
        private readonly IEmailAccountServices _emailAccountServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        private int _errorCount = 0;
        private string _webRootPath;
        private string _domain;
        private bool _isNewTicket = false;

        
        public CommonTicketGenerator(ILoggerManager logger,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IRedisConnectionManager redisConnectionManager,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            Tenant tenant,
            string webRootPath
            )
        {
            _logger = logger;
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _webRootPath = webRootPath;
            _domain = tenant.Domain;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mailsRepository = new DBRepository<Mail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _ticketsRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _restrictedMailRepository = new DBRepository<RestrictedMail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mailAttachmentRepository = new DBRepository<MailAttachment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            // _notificationMailRepository = new DBRepository<NotificationMail>(connString, dbName);
            _mergedMailRepository = new DBRepository<MergedMail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _statusRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _priorityRepository = new DBRepository<TicketPriority>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _categoryRepository = new DBRepository<TicketCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _mailConfigRepository = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _autoAssignStatusSettingsRepository = new DBRepository<TicketAutoAssignStatusSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _autoAssignUserSettingsRepository = new DBRepository<TicketAutoAssignUserSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _cacheServices = new CacheServices<IsNewTicket>(tenant.Domain, _configuration, redisConnectionManager);
            _ticketHistoryRepository = new TicketHistoryService(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _emailAccountServices = new EmailAccountServices(tenant, _configuration, _backgroundActionsManager, _connectionStringProvider);
        }

        public async Task<Ticket> SyncInbox(Message message, MailConfiguration ticketConfiguration, string ticketTerm)
        {
            var ticketInfo = await _ticketsRepository.GetSingle(x => x.OutlookConversationId == message.ConversationId);
            bool newReply = false;
            if (ticketInfo != null)
            {
                List<string> lastReceivedMails = new List<string>();
                if (ticketInfo.LastReceviedMailId != null)
                {
                    lastReceivedMails = JsonConvert.DeserializeObject<List<string>>(ticketInfo.LastReceviedMailId);
                }

                if (!lastReceivedMails.Contains(message.Id))
                {
                    newReply = true;
                    ticketInfo.LastRepliedOn = message.ReceivedDateTime.Value.LocalDateTime;
                    
                    lastReceivedMails.Add(message.Id);

                    ticketInfo.LastReceviedMailId = JsonConvert.SerializeObject(lastReceivedMails);
                    await _ticketsRepository.Update(ticketInfo);
                }
            }
            Ticket ticketObject = new Ticket();
            var mailIds = new List<string>();
            int mailboxId = ticketConfiguration.Id;
            TicketInboxItems syncResult = new TicketInboxItems();
            int ticketStautus = 0;
            var statusObj = await GetDefaultTicketStatus();
            if (statusObj != null)
            {
                ticketStautus = statusObj.Id;
            }

            int ticketPriority = await GetDefaultTicketPriority();
            int ticketType = await GetDefaultTicketType();
            var restrictedMails = await _restrictedMailRepository.GetAll();
            List<string> mailsListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain == null ||
                                                !(bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();
            List<string> domainListTobeExcluded = restrictedMails.Where(x => x.Check_For_Domain != null &&
                                        (bool)x.Check_For_Domain).Select(x => x.Mail_Address).ToList();
            var autoSetUserList = await _autoAssignUserSettingsRepository.GetAll();
            var autoSetStatusList = await _autoAssignStatusSettingsRepository.GetAll();
            try
            {
                bool excludeThisMail = false;
                var fromAddress = ConstructFromAddress(message.From);

                if (fromAddress != null)
                {
                    Console.WriteLine("#######  " + fromAddress.Address);
                }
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

                if (!excludeThisMail)
                {
                    var ticketObj = await _ticketsRepository.GetSingle(x => x.OutlookConversationId == message.ConversationId);
                    try
                    {
                        if (ticketObj == null)
                        {
                            //it is a new mail so create new ticket and add the mail as the first mail
                            int ticketNumber = 0;
                            string ticketNumberStr = GetTicketNumber(message, ticketTerm);
                            if (!string.IsNullOrEmpty(ticketNumberStr))
                            {
                                if (Int32.TryParse(ticketNumberStr, out ticketNumber))
                                {
                                }
                            }
                            ticketObj = await GetTicketByNumber(ticketNumber);
                            if (ticketObj == null && !mailIds.Contains(message.Id))
                            {
                                //this is the first mail, so create ticket
                                Ticket ticket = new Ticket();
                                ticket.Number = await GetTicketUniqueNumber();
                                ticket.MailId = message.Id;
                                ticket.OutlookConversationId = message.ConversationId;
                                ticket.UniqueOutlookConversationId = message.ConversationId;
                                ticket.MailboxId = mailboxId;
                                if (message.ToRecipients.Count() > 0)
                                {
                                    var toAddress = message.ToRecipients.FirstOrDefault();
                                    ticket.ToEmail = toAddress.EmailAddress?.Address;
                                }
                                if (message.Sender != null)
                                {
                                    var fromAddressValue = message.Sender;
                                    ticket.FromEmail = fromAddressValue.EmailAddress?.Address;

                                }
                                ticket.Subject = message.Subject;
                                ticket.BodyPreview = message.BodyPreview;
                                var recivedDateTime = message.ReceivedDateTime.Value.LocalDateTime;
                                ticket.LastRepliedOn = recivedDateTime;
                                ticket.MailBoxEmail = ticketConfiguration != null ? ticketConfiguration.UserName : "No mailbox found";
                                ticket.HasAttachments = (bool)message.HasAttachments;

                                if (ticketStautus != 0)
                                {
                                    ticket.Status = ticketStautus;//default value
                                    ticket.StatusLastChangedAt = DateTime.Now;
                                }

                                if (ticketPriority != 0)
                                {
                                    ticket.Priority = ticketPriority;//default value
                                }

                                if (ticketType != 0)
                                {
                                    ticket.Category_Id = ticketType;//default value
                                }

                                if (message.CreatedDateTime != null)
                                {
                                    ticket.Created_At = message.CreatedDateTime.Value.DateTime;
                                }
                                else
                                {
                                    ticket.Created_At = DateTime.Now;
                                }

                                var lastReceivedMailIds = new List<string>
                                {
                                    message.Id
                                };

                                ticket.LastReceviedMailId = JsonConvert.SerializeObject(lastReceivedMailIds);
                                var customerId = await getRelatedCustomerId(message.From);

                                var newTicket = await AddTicket(ticket, customerId, statusObj, message, ticketTerm, ticketConfiguration, autoSetUserList.ToList(), autoSetStatusList.ToList());
                                if (newTicket != null)
                                {
                                    ticketObject = newTicket;
                                }



                                // Add the flag if the new ticket will come 
                                var flag = new IsNewTicket();
                                flag.isNewTicket = true;
                                await _cacheServices.SetSingleAsync(flag);

                                if (newTicket != null)
                                {
                                    mailIds.Add(ticket.MailId);
                                    syncResult.TotalCreated++;
                                    await UpdateUnread(message.ConversationId, true);
                                }
                                else
                                {
                                    syncResult.TotalFailed++;
                                }
                            }
                            else
                            {
                                await UpdateUnread(message.ConversationId, true);

                                //check if the ticket is closed, and re-open it
                                await CheckTicketStatusAndReopen(message, ticketStautus);
                            }
                        }
                        else
                        {
                            if (newReply)
                            {
                                await UpdateUnread(message.ConversationId, true);
                                await CheckTicketStatusAndReopen(message, ticketStautus);
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        await UpdateUnread(message.ConversationId, true);

                        //check if the ticket is closed, and re-open it
                        await CheckTicketStatusAndReopen(message, ticketStautus);

                        _logger.LogInfo("Mail duplicate sync error " + ex.ToString());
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
            await _ticketHistoryRepository.SaveTimelinesForTickets(null, ticketObject);

            return ticketObject;
            //return syncResult;
        }



        private string GetTicketNumber(Message message, string ticketTerm)
        {
            var match = extractTicketNumber(message.Subject, ticketTerm);
            if (string.IsNullOrEmpty(match) && !string.IsNullOrEmpty(message.BodyPreview))
            {
                match = extractTicketNumber(message.BodyPreview, ticketTerm);
            }
            if (string.IsNullOrEmpty(match) && message.Body != null && !string.IsNullOrEmpty(message.Body.Content))
            {
                match = extractTicketNumber(message.Body.Content, ticketTerm);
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

        private async Task<int> getRelatedCustomerId(Recipient from)
        {
            var mailAddress = ConstructFromAddress(from);
            if (mailAddress != null && !string.IsNullOrEmpty(mailAddress.Address))
            {
                var getCustomer = await _customerRepository.GetSingle(x => x.Email != null && x.Email.Equals(mailAddress.Address));
                if (getCustomer != null)
                {
                    return getCustomer.Id;
                }
            }

            return 0;
        }

        private List<MailAddress> ConstructMailAddresses(IEnumerable<Recipient> internetAddresses)
        {
            List<MailAddress> mailAddresses = new List<MailAddress>();
            foreach (var item in internetAddresses)
            {
                if (item.EmailAddress != null)
                {
                    MailAddress mailAddress = new MailAddress();
                    mailAddress.Address = item.EmailAddress.Address;
                    mailAddress.Name = item.EmailAddress.Name;
                    mailAddresses.Add(mailAddress);
                }
            }
            return mailAddresses;
        }

        private MailAddress ConstructFromAddress(Recipient internetAddresses)
        {

            MailAddress mailAddress = new MailAddress();
            if (internetAddresses.EmailAddress != null)
            {
                mailAddress.Address = internetAddresses.EmailAddress.Address;
                mailAddress.Name = internetAddresses.EmailAddress.Name;
            }
            return mailAddress;
        }


        public async Task AddAttachment(MailAttachment attachment)
        {
            await _mailAttachmentRepository.Add(attachment);
        }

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

        public async Task<int> GetDefaultTicketType()
        {
            var obj = await _categoryRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (obj != null)
            {
                return obj.Id;
            }
            else
            {
                return 0;
            }
        }

        public async Task<int> GetDefaultTicketPriority()
        {
            var obj = await _priorityRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            if (obj != null)
            {
                return obj.Id;
            }
            else
            {
                return 0;
            }
        }

        public async Task<Ticket> GetTicketByNumber(int number)
        {
            return await _ticketsRepository.GetSingle(x => x.Number != null && x.Number == number);
        }

        public async Task<Ticket> GetTicketByMailId(Message message)
        {
            return await _ticketsRepository.GetSingle(x => x.OutlookConversationId != null && x.OutlookConversationId == message.ConversationId);
        }

        public async Task<Ticket> AddTicket(Ticket ticket, int? customerId, TicketStatus statusObj, Message mailObj,
            string ticketTerm, MailConfiguration ticketConfiguration,
            List<TicketAutoAssignUserSetting> autoAssignUserSettings,
            List<TicketAutoAssignStatusSetting> autoAssignStatusSettings)
        {
            try
            {
                if (ticket.MailId != null && ticket.FromEmail != null && ticket.ToEmail != null)
                {
                    var ticketObj = await _ticketsRepository.GetSingle(x => x.MailId.Equals(ticket.MailId));
                    if (ticketObj == null)
                    {
                        ticket.Customer_Id = customerId;
                        ticket.Modified_At = DateTime.Now;
                        ticket.LastMailFromCustomer = true;

                        var mailFrom = ConstructFromAddress(mailObj.From);
                        var toAddresses = ConstructMailAddresses(mailObj.ToRecipients);

                        //auto set user/group & status
                        if (autoAssignUserSettings != null && autoAssignUserSettings.Count > 0)
                        {
                            foreach (var item in autoAssignUserSettings)
                            {
                                if (item.MustBeFromOrTo == Constants.EMAIL_MUST_BE_FROM
                                    && mailFrom != null)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, new List<MailAddress> { mailFrom });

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
                                    && mailFrom != null)
                                {
                                    var mailAddressFound = isMailFoundInAutoAssignSetting(item.EmailAddress, item.IsDomain, new List<MailAddress> { mailFrom });
                                    if (mailAddressFound)
                                    {
                                        ticket.Status = item.StatusId ?? 0;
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

                        // Save the Email Addresses in the EmailAccount table for email suggestion
                        ConstructAndSaveMailAddress(mailObj);
                        ////check for autoreply
                        if (statusObj != null && statusObj.Send_Auto_Reply)
                        {
                            if (mailObj != null && mailFrom != null && !string.IsNullOrEmpty(mailFrom.Address))
                            {
                                var emailAddresses = new List<string> { mailFrom.Address };
                                if (emailAddresses != null && emailAddresses.Count > 0)
                                {
                                    await sendAutoReplyByStatus(newTicket, emailAddresses, statusObj, ticketTerm, ticketConfiguration, mailObj.Subject);
                                }
                            }
                        }

                        return newTicket;
                    }
                }
            }
            catch (Exception ex)
            {
                //_logger.Error("AddTicket()- Error occured for following record: " + JsonConvert.SerializeObject(ticket));
                throw;
            }
            return null;
        }
        private async void ConstructAndSaveMailAddress(Message mailObj)
        {
            List<MailAddress> mailAddresses = new List<MailAddress>();
            var addresses = ConstructMailAddresses(mailObj.ToRecipients);
            var ccAddresses = ConstructMailAddresses(mailObj.CcRecipients);
            var bccAddresses = ConstructMailAddresses(mailObj.BccRecipients);
            var mailFrom = ConstructFromAddress(mailObj.From);
            if (addresses != null && addresses.Count() > 0) mailAddresses.AddRange(addresses);
            if (ccAddresses != null && ccAddresses.Count() > 0) mailAddresses.AddRange(ccAddresses);
            if (bccAddresses != null && bccAddresses.Count() > 0) mailAddresses.AddRange(bccAddresses);
            if (mailFrom != null && !string.IsNullOrEmpty(mailFrom.Address))
            {
                mailAddresses.Add(mailFrom);
            }

            if (mailAddresses.Count() > 0)
            {
                await _emailAccountServices.ConstructAndSaveMailAddress(mailAddresses);
            }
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
            TicketStatus statusObj, string ticketTerm, MailConfiguration ticketConfiguration, string mailSubject)
        {
            if (!ticketConfiguration.DontSendAutoReply)
            {
                string ticketNumber = ticket.Number != null ? ticket.Number.ToString() : string.Empty;

                string subject = $"Auto reply from : {ticketTerm}#{ticketNumber} {mailSubject}";
                string fromAddress = ticketConfiguration.UserName;
                if (fromAddress != "rubanjoshva@gmail.com")
                {
                    var smtpMailbox = await _smtpMailboxServices.GetSmtpConfiguration();
                    MailSender.SendMailAsync(smtpMailbox, fromAddress, toAddresses, null, null, subject, statusObj.Auto_Reply, null);
                }
            }
        }

        public async Task<int> GetTicketUniqueNumber()
        {
            var entryValue = await _ticketsRepository.GetAll();
            var entry = entryValue.OrderByDescending(x => x.Number).FirstOrDefault();
            int number = 100099;//default starting number
            if (entry != null && entry.Number != null)
            {
                number = (Int32)entry.Number;
            }
            int nextNumber = number + 1;
            nextNumber = await MakeSureNumber(nextNumber);
            return nextNumber;
        }

        public async Task UpdateUnread(string conversationId, bool IsCustomerReplied)
        {
            if (!string.IsNullOrEmpty(conversationId))
            {
                var record = await _ticketsRepository.GetSingle(x => x.OutlookConversationId == conversationId);
                if (record != null)
                {
                    record.HasUnread = true;
                    record.LastMailFromCustomer = IsCustomerReplied;
                    record.Modified_At = DateTime.Now;
                    await _ticketsRepository.Update(record);
                }
            }
        }

        public async Task CheckTicketStatusAndReopen(Message message, int defaultStatusId)
        {
            var ticket = await GetTicketByMailId(message);
            var ticketOldObj = await GetTicketByMailId(message);

            if (ticket != null && ticket.Status != null)
            {
                int statusId = ticket.Status ?? 0;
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
                // handling done for avoiding duplicates in creating unique numbers
                // number = number + 1;
                number = await MakeSureNumber(number + 1);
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

        public async Task<Mail> GetMailByUniqueId(string uniqueid)
        {
            return await _mailsRepository.GetSingle(x => x.UniqueId == uniqueid);
        }
    }
}
