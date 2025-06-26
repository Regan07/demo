using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models;
using Microsoft.Extensions.Configuration;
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
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Graph;
using Newtonsoft.Json;
using System.IO;
using System.Security.Cryptography;
using User = Avalia.Urdal.DAL.Models.User;
using Constants = Avalia.Urdal.BLL.Models.Constants;
using System.Net.Http.Headers;
using Hangfire;

namespace Avalia.Urdal.API.Services.HangfireJobs.Ticketing
{
    public class TicketHangfireServices : ITicketHangfireServices
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _logger;
        private readonly IMicrosoftIMAPConfig _microsoftIMAPConfig;

        // private readonly IHubContext<CrmHub, ICrmHub> _crmHub;
        public TicketHangfireServices(IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            IMicrosoftIMAPConfig microsoftIMAPConfig)
            // IMicrosoftSMTPConfig microsoftSMTPConfig,
            //IHubContext<CrmHub, ICrmHub> crmHub)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;
            _microsoftIMAPConfig = microsoftIMAPConfig;
            // _microsoftSMTPConfig = microsoftSMTPConfig;
            // _crmHub = crmHub;
        }

        public async Task<Tenant> GetTenant(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }


        public async Task TicketStatusChangeAutoReply(string dbName, Ticket ticket, int oldTicketStatus, List<string> toAddresses, string mailSubject)
        {
            var tenant = await GetTenant(dbName);

            if (tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString) && !string.IsNullOrEmpty(tenant.DBName))
            {
                IDBRepository<SystemConfiguration> systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Ticket> ticketRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<TicketStatus> ticketStatusListRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<MailConfiguration> mailboxConfig = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var currTicketObj = await ticketRepository.GetSingle(x => x.Id == ticket.Id);
                var statusObj = await ticketStatusListRepository.GetSingle(x => x.Id == currTicketObj.Status);
                var oldTicketStatusName = string.Empty;
                if (oldTicketStatus != 0)
                {
                    var oldTicketStatusObj = await ticketStatusListRepository.GetSingle(x => x.Id == oldTicketStatus);
                    if (oldTicketStatusObj != null)
                    {
                        oldTicketStatusName = oldTicketStatusObj.Name;
                    }
                }
                //if the category is same even after 3 mins, then send the mail

                string ticketNumber = ticket.Number != null ? ticket.Number.ToString() : string.Empty;
                string ticketTerm = string.Empty;
                var systemSettingObj = await systemConfigRepository.GetSingle(x => x.Id > 0);
                //if (systemSettingObj != null && !string.IsNullOrEmpty(systemSettingObj.TicketTerm))
                //{
                //    ticketTerm = systemSettingObj.TicketTerm;
                //}
                //string subject = $"Auto reply from : {ticketTerm}#{ticketNumber} {mailSubject}";
                string subject = statusObj.AutoReplySubject != null ? statusObj.AutoReplySubject : $"Auto reply from : {ticketTerm}#{ticketNumber} {mailSubject}";
                if (statusObj.AutoReplySubject != null)
                {
                    subject = replacePlaceHoldersForAutoReply(statusObj.AutoReplySubject, ticketNumber, oldTicketStatusName, statusObj.Name, ticket.Subject);
                }
                if (statusObj.Auto_Reply != null)
                {
                    statusObj.Auto_Reply = replacePlaceHoldersForAutoReply(statusObj.Auto_Reply, ticketNumber, oldTicketStatusName, statusObj.Name, ticket.Subject);
                }

                var mailboxObj = await mailboxConfig.GetSingle(x => x.Id == ticket.MailboxId);
                MailSendObject mailSendObject = new MailSendObject();
                mailSendObject.Subject = subject;
                mailSendObject.Content = statusObj.Auto_Reply;
                mailSendObject.From = mailboxObj.UserName;
                if (toAddresses != null && toAddresses.Count > 0)
                {
                    mailSendObject.ToAddresses = toAddresses;
                }
                await SendMail(tenant, mailSendObject);
            }
        }

        public async Task NotifyOnTicketStatusChange(string dbName, Ticket ticket, int oldTicketStatus, TicketsNotifyTo toAddresses, string mailSubject, int currentUserId)
        {
            var tenant = await GetTenant(dbName);
            if (tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString) && !string.IsNullOrEmpty(tenant.DBName))
            {
                IDBRepository<SystemConfiguration> systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Ticket> ticketRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<TicketStatus> ticketStatusListRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<MailConfiguration> mailboxConfig = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                // IDBRepository<AppNotification> notificationRepository = new DBRepository<AppNotification>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var currTicketObj = await ticketRepository.GetSingle(x => x.Id == ticket.Id);
                var newTicketStatus = ticket.Status;
                var currentAssignedTo = ticket.AssignedTo;
                if (currTicketObj.Status == ticket.Status && currentUserId != currentAssignedTo) // if status is not changed but the assigned to is changed to logged in user, then don't send the email
                {
                    var listItems = await ticketStatusListRepository.GetAll();
                    var oldStatusObj = listItems.FirstOrDefault(x => x.Id == oldTicketStatus);
                    string oldStatus = string.Empty;
                    if (oldStatusObj != null)
                    {
                        oldStatus = oldStatusObj.Name;
                    }

                    var newStatusObj = listItems.FirstOrDefault(x => x.Id == newTicketStatus);
                    string newStatus = string.Empty;
                    if (newStatusObj != null)
                    {
                        newStatus = newStatusObj.Name;
                    }
                    string ticketTerm = string.Empty;
                    var systemconfig = await systemConfigRepository.GetAll();
                    var systemConfig = systemconfig.FirstOrDefault();
                    //if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.TicketTerm))
                    //{
                    //    ticketTerm = systemConfig.TicketTerm;
                    //}

                    string ticketNumber = $"{ticketTerm}#{ticket.Number}";
                    string subject = $"SyFol notification - {ticketNumber} {mailSubject}";
                    string body = $"Status of [{getTicketLink(ticketNumber, currTicketObj)}] is changed to '{newStatus}'";
                    if (!string.IsNullOrEmpty(oldStatus))
                    {
                        body = $"Status of [{getTicketLink(ticketNumber, currTicketObj)}] is changed from '{oldStatus}' to '{newStatus}'";
                    }
                    if (toAddresses != null && toAddresses.UserIds != null && toAddresses.UserIds.Count > 0)
                    {
                        //AppNotification appNotification = new AppNotification();
                        //appNotification.IsRead = false;
                        //appNotification.RecordId = currTicketObj._id;
                        //appNotification.Message = body;
                        //appNotification.TypeOfNotification = "ticket"; // Exactly we know that the ticket notification will be taking place here;
                        //appNotification.Title = subject;
                        //appNotification.UserIds = toAddresses.UserIds;
                        //await notificationRepository.Add(appNotification);
                        //// Update Front-end
                        //await _crmHub.Clients.All.LoadNotification(appNotification);
                    }
                    var mailboxObj = await mailboxConfig.GetSingle(x => x.Id == ticket.MailboxId);
                    MailSendObject mailSendObject = new MailSendObject();
                    mailSendObject.Subject = subject;
                    mailSendObject.Content = body;
                    mailSendObject.From = mailboxObj.UserName;
                    if (toAddresses != null && toAddresses.Emails != null && toAddresses.Emails.Count > 0)
                    {
                        mailSendObject.ToAddresses = toAddresses.Emails;
                    }
                    await SendMail(tenant, mailSendObject);
                }
            }
        }

        public async Task NotifyOnTicketAssigneeChange(string dbName, Ticket ticket, int oldAssignedTo, TicketsNotifyTo toAddresses, string mailSubject)
        {
            var tenant = await GetTenant(dbName);
            if (tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString) && !string.IsNullOrEmpty(tenant.DBName))
            {
                IDBRepository<SystemConfiguration> systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Ticket> ticketRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<TicketStatus> ticketStatusListRepository = new DBRepository<TicketStatus>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<MailConfiguration> mailboxConfig = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                // IDBRepository<AppNotification> notificationRepository = new DBRepository<AppNotification>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var currTicketObj = await ticketRepository.GetSingle(x => x.Id == ticket.Id);
                var currentAssignedTo = currTicketObj.AssignedTo;
                var newAssignedTo = ticket.AssignedTo;
                if (currentAssignedTo == null || currentAssignedTo == 0)
                {
                    currentAssignedTo = currTicketObj.AssignedTo_Group;
                }
                if (currentAssignedTo == newAssignedTo)
                {
                    string ticketTerm = string.Empty;
                    var systemconfig = await systemConfigRepository.GetAll();
                    var systemConfig = systemconfig.FirstOrDefault();
                    if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.TicketTerm))
                    {
                        ticketTerm = systemConfig.TicketTerm;
                    }
                    string ticketNumber = $"{ticketTerm}#{ticket.Number}";
                    string subject = $"SyFol notification - {ticketNumber} {mailSubject}";
                    var assignedBy = string.Empty;
                    var userObj = await userRepository.GetSingle(x => x.Id == ticket.ModifiedBy);
                    if (userObj != null)
                    {
                        assignedBy = userObj.Name;
                    }
                    string body = $"You are assigned to [{getTicketLink(ticketNumber, currTicketObj)}] by {assignedBy}";
                    //AppNotification appNotification = new AppNotification();
                    //appNotification.IsRead = false;
                    //appNotification.RecordId = currTicketObj._id;
                    //appNotification.Message = body;
                    //appNotification.TypeOfNotification = "ticket"; // Exactly we know that the ticket notification will be taking place here;
                    //appNotification.Title = subject;
                    //appNotification.UserIds = toAddresses.UserIds;
                    //await notificationRepository.Add(appNotification);

                    // Update Front-end
                    // await _crmHub.Clients.All.LoadNotification(appNotification);

                    var mailboxObj = await mailboxConfig.GetSingle(x => x.Id == ticket.MailboxId);
                    MailSendObject mailSendObject = new MailSendObject();
                    mailSendObject.Subject = subject;
                    mailSendObject.Content = body;
                    mailSendObject.From = mailboxObj.UserName;
                    if (toAddresses != null && toAddresses.Emails != null && toAddresses.Emails.Count > 0)
                    {
                        mailSendObject.ToAddresses = toAddresses.Emails;
                    }
                    await SendMail(tenant, mailSendObject);
                }
            }
        }


        public async Task NotifyOnTicketCommentsMentioned(string dbName, Ticket ticket, List<string> toAddresses, string mailSubject, int currentuserid)
        {
            var tenant = await GetTenant(dbName);

            if (tenant != null && !string.IsNullOrEmpty(tenant.ConnectionString) && !string.IsNullOrEmpty(tenant.DBName))
            {
                IDBRepository<SystemConfiguration> systemConfigRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Ticket> ticketRepository = new DBRepository<Ticket>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<MailConfiguration> mailboxConfig = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                // IDBRepository<AppNotification> notificationRepository = new DBRepository<AppNotification>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<User> userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var ticketTerm = string.Empty;
                var systemConfig = await systemConfigRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null)
                {
                    ticketTerm = systemConfig.TicketTerm;
                }
                string ticketNumber = $"[{ticketTerm}#{ticket.Number}]";
                var redirectionLink = getTicketLink(ticketNumber, ticket);
                var linkElement = $"Go to ticket => {redirectionLink} ";
                if (toAddresses != null && toAddresses.Count > 0)
                {
                    var userObj = await userRepository.GetSingle(x => x.Id == currentuserid);
                    foreach (var mailAddress in toAddresses)
                    {
                        var mentionedUserObject = await userRepository.GetSingle(x => x.Email == mailAddress);
                        string subject = $"{mentionedUserObject.Name} is mentioned in ticket comments by {userObj.Name} : {ticketNumber}";
                        var mailboxObj = await mailboxConfig.GetSingle(x => x.Id == ticket.MailboxId);
                        MailSendObject mailSendObject = new MailSendObject();
                        mailSendObject.Subject = subject;
                        mailSendObject.Content = $"{mailSubject}\n{linkElement}";
                        mailSendObject.From = mailboxObj.UserName;
                        mailSendObject.ToAddresses = new List<string> { mailAddress };
                        await SendMail(tenant, mailSendObject);
                        //AppNotification appNotification = new AppNotification();
                        //appNotification.IsRead = false;
                        //appNotification.RecordId = ticket._id;
                        //appNotification.Message = mailSubject;
                        //appNotification.TypeOfNotification = "ticket"; // Exactly we know that the ticket notification will be taking place here;
                        //appNotification.Title = subject;
                        //appNotification.UserIds = new List<string> { mentionedUserObject._id };
                        //await notificationRepository.Add(appNotification);
                        //// Update Front-end
                        //await _crmHub.Clients.All.LoadNotification(appNotification);
                    }

                }
            }
        }

        #region Ticketing Access_Token_Renewal
        [AutomaticRetry(Attempts = 0)]
        public async Task CreateGraphWebhookOutlookMail()
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var allTenants = await adminDBRepository.GetAll();

            if (allTenants.Any())
            {
                foreach (var tenant in allTenants)
                {
                    IDBRepository<MailConfiguration> ticketConfiguraionsObj = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var mailBoxes = await ticketConfiguraionsObj.GetMultiple(x => x.DoSync && x.TypeOfAuth == Constants.MICROSOFT_AUTH);
                    if (mailBoxes != null && mailBoxes.Count() > 0)
                    {
                        foreach (var ticketConfig in mailBoxes)
                        {
                            _logger.LogInfo($"Outlook Webhook(): User:{ticketConfig.UserName}  Renew : {ticketConfig.GraphWebHookRenewAt}");
                            DateTime todaysDate = DateTime.Now;
                            // if (ticketConfig.GraphWebHookRenewAt == null || (ticketConfig.GraphWebHookRenewAt != null && (ticketConfig.GraphWebHookRenewAt?.Date) < DateTime.Now.Date))
                            if (!ticketConfig.ForceRenewWebHook_2 || ticketConfig.GraphWebHookRenewAt == null || (ticketConfig.GraphWebHookRenewAt != null && (ticketConfig.GraphWebHookRenewAt.Value.Date < todaysDate.Date)))
                            {
                                var stillCanAbleCreateUserSubscription = true;
                                var index = 0;
                                while (stillCanAbleCreateUserSubscription)
                                {
                                    if (ticketConfig != null)
                                    {
                                        try
                                        {
                                            //var accessToken = ticketConfig.AccessToken;
                                            if (ticketConfig.AccessTokenExpiresAt < DateTime.Now)
                                            {
                                                _logger.LogInfo($"Outlook Webhook() WhenAccessTokenExpired: {ticketConfig.AccessTokenExpiresAt}");
                                                string clientId = _microsoftIMAPConfig.ClientId;
                                                string secretKey = _microsoftIMAPConfig.SecretKey;
                                                string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
                                                string scopes = _microsoftIMAPConfig.Scopes;
                                                string url = _microsoftIMAPConfig.MSTokenCreationUrl;

                                                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, ticketConfig.RefreshToken, callBackUrl, scopes);
                                                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                                                {
                                                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                                                    ticketConfig.AccessToken = authResult.AccessToken;
                                                    if (!string.IsNullOrEmpty(authResult.RefreshToken))
                                                    {
                                                        ticketConfig.RefreshToken = authResult.RefreshToken;
                                                    }

                                                    ticketConfig.AccessTokenExpiresAt = expiresIn;
                                                    ticketConfig.RefreshTokenValidFrom = DateTime.Now;
                                                    var updatedTicketObj = await ticketConfiguraionsObj.Update(ticketConfig);
                                                    _logger.LogInfo($"Outlook Webhook() WhenAccessTokenUpdated: {updatedTicketObj.AccessTokenExpiresAt}");
                                                }
                                            }
                                            if (ticketConfig.AccessToken != null)
                                            {
                                                try
                                                {
                                                    var subscriptionReqObj = ConstructOutlookMailSubscriptions(tenant, ticketConfig);
                                                    var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                                                    {
                                                        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ticketConfig.AccessToken);
                                                        return Task.FromResult(0);
                                                    });
                                                    GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                                                    _logger.LogInfo($"Outlook Webhook() after constructedMailSubscription Expiredate: {subscriptionReqObj.ExpirationDateTime} Object: {subscriptionReqObj}");
                                                    var userExistingSubscriptions = await GetTicketOutlookMailSubscriptions(_graphClient);
                                                    if (ticketConfig.ForceRenewWebHook_2 && userExistingSubscriptions != null && userExistingSubscriptions.Count > 0 && userExistingSubscriptions.Any(x => x.NotificationUrl == subscriptionReqObj.NotificationUrl))
                                                    {
                                                        // subscription already exists
                                                        var oldSubscriptionFromGraph = userExistingSubscriptions.Find(x => x.NotificationUrl == subscriptionReqObj.NotificationUrl);
                                                        _logger.LogInfo($"Outlook Webhook() if subscription already exists SubscriptionId: {oldSubscriptionFromGraph.SubscriptionId} Object: {oldSubscriptionFromGraph}");
                                                        var subscription = new Microsoft.Graph.Subscription
                                                        {
                                                            ExpirationDateTime = DateTime.Now.AddDays(2)
                                                        };
                                                        _logger.LogInfo($"Outlook Webhook() after GetTicketOutlookMailSubscriptions before subscription: {subscription}");
                                                        subscription = _graphClient.Subscriptions[oldSubscriptionFromGraph?.SubscriptionId].Request().UpdateAsync(subscription).Result;
                                                        ticketConfig.SubscriptionId = subscription.Id;
                                                        _logger.LogInfo($"Outlook Webhook() after subscription created: {subscription}");
                                                    }
                                                    else
                                                    {
                                                        if (!ticketConfig.ForceRenewWebHook_2 && userExistingSubscriptions != null && userExistingSubscriptions.Count > 0)
                                                        {
                                                            //delete all the existing subscriptions once
                                                            foreach (var oldSubscriptionFromGraph in userExistingSubscriptions)
                                                            {
                                                                _logger.LogInfo($"Deleting subscription: {oldSubscriptionFromGraph.SubscriptionId}");
                                                                await _graphClient.Subscriptions[oldSubscriptionFromGraph?.SubscriptionId].Request().DeleteAsync();
                                                                _logger.LogInfo("Deleted subscription successfully");
                                                            }
                                                        }

                                                        // create new subscription
                                                        _logger.LogInfo($"Outlook Webhook() create new subscription: {subscriptionReqObj.ToString()}");
                                                        var subscription = _graphClient.Subscriptions.Request().AddAsync(subscriptionReqObj).Result;
                                                        ticketConfig.SubscriptionId = subscription.Id;
                                                        //_logger.LogError($"Subscription Data {subscription.ToString()}");
                                                    }

                                                    stillCanAbleCreateUserSubscription = false;
                                                    ticketConfig.GraphWebHookRenewAt = DateTime.Now;
                                                    ticketConfig.Modified_At = DateTime.Now;
                                                    ticketConfig.ForceRenewWebHook_2 = true;
                                                    await ticketConfiguraionsObj.Update(ticketConfig);
                                                }
                                                catch (Exception ex)
                                                {
                                                    _logger.LogError($"Outlook Webhook(): User:{ticketConfig.UserName}  error : {ex.ToString()}");
                                                    stillCanAbleCreateUserSubscription = false;
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            _logger.LogError($"Outlook Webhook(): User:{ticketConfig.UserName}  error : {ex.ToString()}");
                                            stillCanAbleCreateUserSubscription = false;
                                        }
                                    }
                                    index++;
                                }
                            }
                        }
                    }
                }
            }
        }

        private async Task<List<GraphSubscription>> GetTicketOutlookMailSubscriptions(GraphServiceClient _graphClient)
        {
            _logger.LogInfo($"Outlook Webhook() : GetTicketOutlookMailSubscriptions called");
            var my_subscriptions = new List<GraphSubscription>();
            var subscriptions = await _graphClient.Subscriptions.Request().GetAsync();
            if (subscriptions != null)
            {
                foreach (var subscription in subscriptions)
                {
                    var graphSubscriptionObj = new GraphSubscription();
                    graphSubscriptionObj.NotificationUrl = subscription.NotificationUrl;
                    graphSubscriptionObj.SubscriptionId = subscription.Id;
                    graphSubscriptionObj.Resource = subscription.Resource;
                    graphSubscriptionObj.ChangeType = subscription.ChangeType;
                    graphSubscriptionObj.ExpiresAt = subscription.ExpirationDateTime;
                    my_subscriptions.Add(graphSubscriptionObj);
                }
            }
            _logger.LogInfo($"Outlook Webhook() GetTicketOutlookMailSubscriptions End with the count of :{my_subscriptions.Count}");
            return my_subscriptions;
        }

        public Microsoft.Graph.Subscription ConstructOutlookMailSubscriptions(Tenant tenant, MailConfiguration ticketConfig)
        {
            //Ngrok mapping for local testing
            string apiBaseUrl = _configuration["WebAPIUrl"];
            //string apiBaseUrl = "https://4141-49-43-250-28.ngrok-free.app/";
            int tenantId = 0;
            if (tenant != null)
            {
                tenantId = tenant.Id;
            }

            /*OutlookTenantIdAndUserId tenantIdAndUserId = new OutlookTenantIdAndUserId();
            tenantIdAndUserId.TenantId = tenantId;
            tenantIdAndUserId.MailBoxId = ticketConfig._id;*/
            OutlookTenantIdAndMailBox tenantIdAndUserId = new OutlookTenantIdAndMailBox();
            tenantIdAndUserId.TenantId = tenantId;
            tenantIdAndUserId.MailBox = ticketConfig.UserName;

            _logger.LogInfo($"Outlook Webhook() WhenConstructingOutlookSubscription: {tenantIdAndUserId.TenantId} {tenantIdAndUserId.MailBox}");

            // Define a password and a salt
            string encryptionKey = _configuration["encryptionKey"];
            string encryptionPass = _configuration["encryptionPass"];

            // Generate a fixed 32-byte key using the password and salt
            var deriveKeyBytes = new Rfc2898DeriveBytes(encryptionKey, System.Text.Encoding.UTF8.GetBytes(encryptionPass), 1000);
            byte[] key = deriveKeyBytes.GetBytes(32);

            // Generate a fixed 16-byte IV using the password and salt
            var deriveBytes = new Rfc2898DeriveBytes(encryptionKey, System.Text.Encoding.UTF8.GetBytes(encryptionPass), 1000);
            byte[] iv = deriveBytes.GetBytes(16);

            string original = JsonConvert.SerializeObject(tenantIdAndUserId);// $"{tenantId}-{ticketConfig._id}";

            // Encrypt the data
            string encrypted = Encrypt(original, key, iv);

            var legth = encrypted.Length;
            //event create
            return new Microsoft.Graph.Subscription()
            {
                ChangeType = "created,updated,deleted",
                NotificationUrl = $"{apiBaseUrl}api/graphwebhooksclient/outlookmail/",
                Resource = $"users/{ticketConfig.UserId}/mailFolders('Inbox')/messages",
                ExpirationDateTime = DateTime.Now.AddDays(2),
                ClientState = encrypted //JsonConvert.SerializeObject(tenantIdAndUserId),

            };
        }

        public string Encrypt(string plainText, byte[] key, byte[] iv)
        {
            // Create a new Aes object
            using (Aes aes = Aes.Create())
            {
                // Set the key and initialization vector
                aes.Key = key;
                aes.IV = iv;

                // Create a new encryptor
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    // Create a new memory stream
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Create a new crypto stream
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        {
                            // Write the plain text to the crypto stream
                            using (StreamWriter sw = new StreamWriter(cs))
                            {
                                sw.Write(plainText);
                            }

                            // Get the encrypted data from the memory stream
                            byte[] encrypted = ms.ToArray();

                            // Return the encrypted data as a base64-encoded string
                            return Convert.ToBase64String(encrypted);
                        }
                    }
                }
            }
        }
        #endregion

        #region Methods needed for TicketStatusChangeAutoReply
        private async Task SendMail(Tenant tenant, MailSendObject mailSendObject)
        {
            var smtpMailboxServices = new SmtpMailboxServices(_smtpConfiguration, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var smtpMailbox = await smtpMailboxServices.GetSmtpConfiguration();
            if (smtpMailbox != null)
            {
                try
                {
                    var result = MailSender.SendMail(smtpMailbox, mailSendObject.From, mailSendObject.ToAddresses, new List<string>(), new List<string>(), mailSendObject.Subject, mailSendObject.Content, null);
                }
                catch (Exception ex)
                {
                    var exception = ex.ToString();
                }
            }
        }

        private string replacePlaceHoldersForAutoReply(string content, string ticketNumber, string oldStatusName, string currentStatusName, string ticketSubject)
        {
            var extractedPalceHoldersForBody = CommonHelper.ExtractAllTextsWithTwoBraces(content);
            if (extractedPalceHoldersForBody != null && extractedPalceHoldersForBody.Count > 0)
            {
                foreach (var placeholder in extractedPalceHoldersForBody)
                {
                    string replaceValue = string.Empty;
                    string placeholdername = placeholder.Replace("{{", string.Empty);
                    placeholdername = placeholdername.Replace("}}", string.Empty);
                    placeholdername = placeholdername.Trim();
                    switch (placeholdername)
                    {
                        case "ticketno":
                            replaceValue = ticketNumber;
                            break;
                        case "oldstatus":
                            replaceValue = oldStatusName;
                            break;
                        case "currentstatus":
                            replaceValue = currentStatusName;
                            break;
                        case "subject":
                            replaceValue = ticketSubject;
                            break;
                    }
                    content = content.Replace(placeholder, replaceValue);
                }
            }
            return content;
        }
        #endregion

        #region Methods needed for NotifyOnTicketStatusChange & NotifyOnTicketAssigneeChange
        private string getTicketLink(string ticketNumber, Ticket ticketObj)
        {
            string webUrl = _configuration["WebUrl"];
            webUrl = webUrl + "tickets/actions/" + ticketObj.Id + $"?mailboxid={ticketObj.MailboxId}&conversationid={ticketObj.OutlookConversationId}";
            string link = $"<a href='{webUrl}'>{ticketNumber}</a>";
            return link;
        }
        #endregion

    }
}
