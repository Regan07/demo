using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Linq;
using Newtonsoft.Json;
using System;
using System.Threading.Tasks;
using System.Web;
using TimeZoneConverter;
using System.Collections.Generic;
using Avalia.Urdal.API.Services;
using Microsoft.Graph;
using Avalia.Urdal.DTO.Projections;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using System.Security.Cryptography;
using System.IO;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Services.Ticketing;
using Avalia.Urdal.BLL.Models.Ticketing;
using Message = Microsoft.Graph.Message;
using Avalia.Urdal.DAL.DBBackgroundActions;
using ProcessDrive.Libs.PDOData;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.Cache.Interfaces;
using Microsoft.AspNetCore.Hosting;
using System.Text;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class GraphWebhooksClientController : ControllerBase
    {
        private readonly ILoggerManager _logger;
        private readonly IOutlookHangfireServices _outlookHangfireServices;

        private static readonly Dictionary<string, WebhookNotificationHangfireIdWithTimestamp> _notificationTimestamps = new Dictionary<string, WebhookNotificationHangfireIdWithTimestamp>();
        private static readonly object _lockObj = new object();

        public GraphWebhooksClientController(
            ILoggerManager logger,
            IOutlookHangfireServices outlookHangfireServices)
        {
            _logger = logger;
            _outlookHangfireServices = outlookHangfireServices;
        }

        [HttpPost]
        [Route("event")]
        public async Task<ActionResult<string>> EventActions(
           string validationToken)
         {
            _logger.LogInfo("event action from webhook is called!");
            if (!string.IsNullOrEmpty(validationToken))
            {
                return HttpUtility.UrlDecode(validationToken);
            }
            else
            {
                try
                {
                    using var inputStream = new System.IO.StreamReader(Request.Body);
                    var body = await inputStream.ReadToEndAsync();
                    if (!string.IsNullOrEmpty(body))
                    {
                        MSGraphWebhookNotificationResponse notificationResponse = JsonConvert.DeserializeObject<MSGraphWebhookNotificationResponse>(body);

                        if (notificationResponse.value != null && notificationResponse.value.Any())
                        {
                            var notification = notificationResponse.value.First();
                            string notificationId = notification.resourceData.id;
                            _logger.LogInfo($"NotificationId: {notificationId}");
                            lock (_lockObj)
                            {

                                if (!_notificationTimestamps.ContainsKey(notificationId))
                                {
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = string.Empty,
                                    };
                                }

                                if ((DateTime.Now - _notificationTimestamps[notificationId].NotificationTimestamp).TotalSeconds > 10)
                                {
                                    // time exceeds more than 10 secs
                                    // create a new job
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = string.Empty
                                    };

                                }
                                else
                                {
                                    // time not exceeds more than 10 secs
                                    // update a existing job
                                    _notificationTimestamps[notificationId] = new WebhookNotificationHangfireIdWithTimestamp()
                                    {
                                        NotificationTimestamp = DateTime.Now,
                                        HangfireJobId = _notificationTimestamps[notificationId].HangfireJobId
                                    };
                                }

                                var oldJobId = _notificationTimestamps[notificationId].HangfireJobId;

                                _notificationTimestamps[notificationId].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _outlookHangfireServices.HandleGraphOutlookWebhookCall(notification), TimeSpan.FromSeconds(10));

                                // In Hangfire, there isn't a direct method to update a scheduled job by its ID
                                if (!string.IsNullOrEmpty(oldJobId))
                                {
                                    Hangfire.BackgroundJob.Delete(oldJobId);
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex.ToString());
                }
            }

            return StatusCode(200); // HTTP 200 OK status code with an empty response body
        }

        [HttpPost]
        [Route("outlookmail")]
        public async Task<ActionResult<string>> OutlookMailAction(
            [FromServices] ISecondarySharePointGraphServices secondarySharepointGraphServices,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IDBBackgroundActionsManager _backgroundActionsManager,
            [FromServices] IConnectionStringProvider _connectionStringProvider,
            [FromServices] IAuthServices authServices,
            [FromServices] IConfiguration _configuration,
            [FromServices] IMicrosoftIMAPConfig _microsoftIMAPConfig,
            [FromServices] ISmtpConfiguration _smtpConfiguration,
            [FromServices] IRedisConnectionManager redisConnectionManager,
            [FromServices] IWebHostEnvironment _hostingEnvironment,
            string validationToken)
        {
            _logger.LogInfo($"Outlook action from webhook is called!!!");
            if (!string.IsNullOrEmpty(validationToken))
            {
                return HttpUtility.UrlDecode(validationToken);
            }
            else
            {
                try
                {
                    using (var inputStream = new System.IO.StreamReader(Request.Body))
                    {
                        var body = await inputStream.ReadToEndAsync();
                        if (!string.IsNullOrEmpty(body))
                        {
                            MSGraphWebhookNotificationResponse notificationResponse = JsonConvert.DeserializeObject<MSGraphWebhookNotificationResponse>(body);
                            _logger.LogInfo($"Outlook webhook is called! content: " + JsonConvert.SerializeObject(notificationResponse));
                            foreach (var notification in notificationResponse.value)
                            {
                                // Define a password and a salt
                                string encryptionKey = _configuration["encryptionKey"];
                                string encryptionPass = _configuration["encryptionPass"];

                                // Generate a fixed 32-byte key using the password and salt
                                var deriveKeyBytes = new Rfc2898DeriveBytes(encryptionKey, Encoding.UTF8.GetBytes(encryptionPass), 1000);
                                byte[] key = deriveKeyBytes.GetBytes(32);

                                // Generate a fixed 16-byte IV using the password and salt
                                var deriveBytes = new Rfc2898DeriveBytes(encryptionKey, Encoding.UTF8.GetBytes(encryptionPass), 1000);
                                byte[] iv = deriveBytes.GetBytes(16);

                                // Decrypt the data
                                string decrypted = Decrypt(notification.clientState, key, iv);

                                // var tenantAndUserIdObj = JsonConvert.DeserializeObject<OutlookTenantIdAndUserId>(decrypted);
                                var tenantAndUserIdObj = new OutlookTenantIdAndMailBox();
                                try
                                {
                                    tenantAndUserIdObj = JsonConvert.DeserializeObject<OutlookTenantIdAndMailBox>(decrypted);
                                }
                                catch
                                {
                                    _logger.LogError("Issue while deserializing outlook webhook data. decrypted:" + decrypted);
                                }

                                var tenantObj = await adminRepository.GetSingle(x => x.Id == tenantAndUserIdObj.TenantId && x.IsActive == true);
                                if (tenantObj == null)
                                {
                                    _logger.LogInfo($"Tenant not found! Outlook webhook Encrypted data is :{decrypted}");
                                    return StatusCode(202);
                                }

                                IDBRepository<MailConfiguration> ticketConfigRepository = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
                                var ticketConfigurationObj = await ticketConfigRepository.GetSingle(x => x.DoSync && x.UserName == tenantAndUserIdObj.MailBox);
                                if (ticketConfigurationObj != null)
                                {
                                    try
                                    {
                                        _logger.LogInfo($"tenant details DBName:{tenantObj.DBName} domainName:{tenantObj.Domain} ticketConfigurationObj: {ticketConfigurationObj.Id}");
                                        if (ticketConfigurationObj.AccessTokenExpiresAt < DateTime.Now)
                                        {
                                            string clientId = _microsoftIMAPConfig.ClientId;
                                            string secretKey = _microsoftIMAPConfig.SecretKey;
                                            string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
                                            string scopes = _microsoftIMAPConfig.Scopes;
                                            string url = _microsoftIMAPConfig.MSTokenCreationUrl;

                                            var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, ticketConfigurationObj.RefreshToken, callBackUrl, scopes);
                                            if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                                            {
                                                var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                                                ticketConfigurationObj.AccessToken = authResult.AccessToken;
                                                if (!string.IsNullOrEmpty(authResult.RefreshToken))
                                                {
                                                    ticketConfigurationObj.RefreshToken = authResult.RefreshToken;
                                                }
                                                ticketConfigurationObj.AccessTokenExpiresAt = expiresIn;
                                                ticketConfigurationObj.RefreshTokenValidFrom = DateTime.Now;
                                                await ticketConfigRepository.Update(ticketConfigurationObj);
                                            }
                                        }
                                        var tenantId = tenantObj.Id;
                                        if (tenantObj != null)
                                        {
                                            if (notification.changeType == "deleted")
                                            {
                                                //deleteEvent(tenantObj, notification);
                                            }
                                            else
                                            {
                                                var mail = await secondarySharepointGraphServices.GetOutlookMail(ticketConfigurationObj.AccessToken, notification.resourceData.id);

                                                CommonTicketGenerator ticketGenerator = new CommonTicketGenerator(_logger, _configuration, _smtpConfiguration, redisConnectionManager, _connectionStringProvider, _backgroundActionsManager, tenantObj, _hostingEnvironment.WebRootPath);

                                                var obj = await ticketGenerator.SyncInbox(mail, ticketConfigurationObj, "");
                                                string URL = string.Empty;
                                                string notifyBody = string.Empty;
                                                int ticketId = 0;
                                                int? mailboxId = 0;
                                                string conversationId = string.Empty;

                                                if (obj != null && obj.Id != 0 && obj.MailboxId != 0 && !string.IsNullOrEmpty(obj.OutlookConversationId))
                                                {
                                                    mailboxId = obj.MailboxId;
                                                    conversationId = obj.OutlookConversationId;
                                                    ticketId = obj.Id;
                                                    URL = $"{_configuration["WEB_URL"]}tickets/actions/{obj.Id}?mailboxid={obj.MailboxId}&conversationid={obj.OutlookConversationId}";
                                                }

                                                //// Retrieve SignalR objects where the Domain collection contains the specified domain
                                                //var signalRList = _signalrRepository.GetMultiple(x => x.Domain.Contains(tenantObj.Domain)).Result;

                                                //// Extract userIds from the retrieved SignalR objects
                                                //List<string> userIdList = signalRList.Select(signalR => signalR.ConnectionId).ToList();
                                                //string notifyContext = string.Empty;
                                                //if (!string.IsNullOrEmpty(mail.Sender.EmailAddress.Name) && !string.IsNullOrEmpty(mail.Subject))
                                                //{
                                                //    notifyBody = $"{mail.Sender.EmailAddress.Name}: {mail.Subject}";
                                                //}
                                                //await _crmHub.Clients.Clients(userIdList).SendMailNotification(notifyBody, ticketId, mailboxId, conversationId); //Group(tenantObj.Domain)
                                            }
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        _logger.LogError($"Error at outlook webhook - mailConfig : {ticketConfigurationObj.UserName} accesstoken expire: {ticketConfigurationObj.AccessTokenExpiresAt},  {ex.ToString()}");
                                    }
                                }
                            }
                        }

                    }
                }
                catch (Exception ex)
                {
                    _logger.LogError("Error at outlook webhook " + ex.ToString());
                }
            }
            return StatusCode(202);
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("outlookmail_manual_sync")]
        public async Task<ActionResult> OutlookMailManualSync(
            [FromServices] ISecondarySharePointGraphServices secondarySharepointGraphServices,
            [FromServices] IAdminDBRepository<Tenant> adminRepository,
            [FromServices] IDBBackgroundActionsManager _backgroundActionsManager,
            [FromServices] IConnectionStringProvider _connectionStringProvider,
            [FromServices] IAuthServices authServices,
            [FromServices] IConfiguration _configuration,
            [FromServices] IMicrosoftIMAPConfig _microsoftIMAPConfig,
            [FromServices] ISmtpConfiguration _smtpConfiguration,
            [FromServices] IRedisConnectionManager redisConnectionManager,
            [FromServices] IWebHostEnvironment _hostingEnvironment,
            ManualSyncModel manualSyncModel
            )
        {
            var dbName = authServices.GetDbName();
            var tenantObj = await adminRepository.GetSingle(x => x.DBName == dbName && x.IsActive == true);
            if (tenantObj == null)
            {
                throw new Exception("No workspace found!");
            }
            IDBRepository<MailConfiguration> ticketConfigRepository = new DBRepository<MailConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            if (manualSyncModel.mailBoxIds != null && manualSyncModel.mailBoxIds.Count > 0)
            {
                foreach (var mailBoxId in manualSyncModel.mailBoxIds)
                {
                    var ticketConfigurationObj = await ticketConfigRepository.GetSingle(x => x.Id == mailBoxId);
                    if (ticketConfigurationObj != null)
                    {
                        if (ticketConfigurationObj.AccessTokenExpiresAt < DateTime.Now)
                        {
                            string clientId = _microsoftIMAPConfig.ClientId;
                            string secretKey = _microsoftIMAPConfig.SecretKey;
                            string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
                            string scopes = _microsoftIMAPConfig.Scopes;
                            string url = _microsoftIMAPConfig.MSTokenCreationUrl;

                            var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, ticketConfigurationObj.RefreshToken, callBackUrl, scopes);
                            if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                            {
                                var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                                ticketConfigurationObj.AccessToken = authResult.AccessToken;
                                if (!string.IsNullOrEmpty(authResult.RefreshToken))
                                {
                                    ticketConfigurationObj.RefreshToken = authResult.RefreshToken;
                                }
                                ticketConfigurationObj.AccessTokenExpiresAt = expiresIn;
                                ticketConfigurationObj.RefreshTokenValidFrom = DateTime.Now;
                                await ticketConfigRepository.Update(ticketConfigurationObj);
                            }
                        }

                        var client = new GraphServiceClient(new DelegateAuthenticationProvider((requestMessage) =>
                        {
                            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ticketConfigurationObj.AccessToken);
                            return Task.CompletedTask;
                        }));

                        //     var messages = client.Users[ticketConfigurationObj.UserName].MailFolders.Inbox.Messages.Request().Filter("receivedDateTime gt " + fromDate.ToString("yyyy-MM-ddTHH:mm:ssZ")).GetAsync().Result;
                        List<Message> allMessages = new List<Message>();
                        int pageSize = 50; // Adjust the page size as needed
                        var skipCount = 0;

                        // Define the start date for filtering
                        //DateTime fromDateMail = new DateTime(2024, 2, 14); // Adjust this to your desired from date
                        var hasNextPage = true;

                        while (hasNextPage)
                        {
                            var messagesPage = client.Users[ticketConfigurationObj.UserName]
                                                        .MailFolders.Inbox.Messages
                                                        .Request()
                                                        .Filter($"receivedDateTime ge {manualSyncModel.fromDate.ToString("yyyy-MM-ddTHH\\:mm\\:ssZ")} and isDraft eq false")
                                                        .Top(pageSize)
                                                        .Skip(skipCount)
                                                        .GetAsync().Result;

                            allMessages.AddRange(messagesPage.CurrentPage);

                            hasNextPage = false;

                            if (messagesPage.NextPageRequest != null)
                            {
                                skipCount += pageSize;
                                hasNextPage = true;
                            }
                        }

                        // Now allMessages contains all messages from the specified dates

                        if (allMessages != null)
                        {
                            foreach (var item in allMessages)
                            {
                                var mailMessage = await secondarySharepointGraphServices.GetOutlookMail(ticketConfigurationObj.AccessToken, item.Id);

                                // MimeMessage message = MimeMessage.Load(mailData);
                                if (mailMessage != null && mailMessage.From.EmailAddress.Address == null)
                                {

                                }

                                CommonTicketGenerator ticketGenerator = new CommonTicketGenerator(_logger, _configuration, _smtpConfiguration, redisConnectionManager, _connectionStringProvider, _backgroundActionsManager, tenantObj, _hostingEnvironment.WebRootPath);

                                await ticketGenerator.SyncInbox(mailMessage, ticketConfigurationObj, "");
                            }
                        }

                    }

                }
            }
            else
            {
                throw (new Exception("Mailbox not found!"));
                //return BadRequest();
            }
            return Ok();
        }

        private string Decrypt(string encryptedText, byte[] key, byte[] iv)
        {
            // Convert the encrypted text from a base64-encoded string to a byte array
            byte[] encrypted = Convert.FromBase64String(encryptedText);

            // Create a new Aes object
            using (Aes aes = Aes.Create())
            {
                // Set the key and initialization vector
                aes.Key = key;
                aes.IV = iv;

                // Create a new decryptor
                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    // Create a new memory stream
                    using (MemoryStream ms = new MemoryStream(encrypted))
                    {
                        // Create a new crypto stream
                        using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                        {
                            // Read the decrypted data from the crypto stream
                            using (StreamReader sr = new StreamReader(cs))
                            {
                                return sr.ReadToEnd();

                            }


                        }

                    }
                }
            }
        }
    }
}