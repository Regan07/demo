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
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Hosting;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.BLL.Models;
using Microsoft.Graph;
using System.Net.Http.Headers;
using Constants = Avalia.Urdal.BLL.Models.Constants;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.API.Helpers;
using Newtonsoft.Json;
using Avalia.Urdal.DAL;
using System.Security.Cryptography;
using System.IO;
using System.Text;
using Spire.Doc.Fields.OMath;

namespace Avalia.Urdal.API.Controllers.Ticketing
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TicketConfigurationController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<MailConfiguration> _ticketConfigRepository;
        private readonly IDBRepository<Ticket> _tickeRepository;

        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;
        private readonly IMicrosoftIMAPConfig _microsoftIMAPConfig;
        public TicketConfigurationController(IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<MailConfiguration> ticketConfigRepository,
            ISecondarySharePointGraphServices secondarySharePointGraphServices,
            IMicrosoftIMAPConfig microsoftIMAPConfig,
            IDBRepository<Ticket> tickeRepository)
        {
            _configuration = configuration;
            _ticketConfigRepository = ticketConfigRepository;
            _hostingEnvironment = hostingEnvironment;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
            _microsoftIMAPConfig = microsoftIMAPConfig;
            _tickeRepository = tickeRepository;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MailConfiguration>> Get(int id)
        {
            var mailConfigure = await _ticketConfigRepository.GetSingle(x => x.Id == id);

            if (mailConfigure != null)
            {
                mailConfigure.AccessToken = "";
                mailConfigure.RefreshToken = "";
                mailConfigure.AccessTokenExpiresAt = DateTime.Now;
                return mailConfigure;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_mail_configurations")]
        public async Task<ActionResult<List<MailConfiguration>>> GetMailConfigurations()
        {
            var mailConfigurations = (await _ticketConfigRepository.GetAll()).ToList();
            mailConfigurations.ForEach(x =>
            {
                x.AccessToken = "";
                x.RefreshToken = "";
                x.AccessTokenExpiresAt = DateTime.Now;
            });
            return mailConfigurations;
        }

        [HttpPut]
        [Route("update_from_inline/{id}")]
        public async Task<ActionResult<MailConfiguration>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IAdminDBRepository<Tenant> _adminRepository,
            int id,
            [FromBody] Dictionary<string, object> parameters)
        {
            string domain = authServices.GetDomain();
            var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj == null)
            {
                throw new Exception("Tenant not found");
            }
            var obj = await _ticketConfigRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _ticketConfigRepository.Update(obj, parameters);
                if (newObj != null)
                {
                    if (newObj.DoSync)
                    {
                        if (newObj.TypeOfAuth == Constants.MICROSOFT_AUTH)
                        {
                            await createGraphWebhookOutlookMail(tenantObj, newObj);
                        }
                    }
                    else
                    {
                        newObj.GraphWebHookRenewAt = null;
                        newObj.Modified_At = DateTime.Now;
                        if (newObj.TypeOfAuth == Constants.MICROSOFT_AUTH)
                        {
                            var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                            {
                                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", newObj.AccessToken);
                                return Task.FromResult(0);
                            });
                            GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                            await deleteOutlookMailSubscription(_graphClient, newObj.SubscriptionId);
                            newObj = await _ticketConfigRepository.Update(newObj);
                        }
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MailConfiguration>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IAdminDBRepository<Tenant> _adminRepository,
            int id,
            MailConfiguration obj)
        {
            string domain = authServices.GetDomain();
            var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
            var mailObject = new MailConfiguration();
            if (tenantObj == null)
            {
                throw new Exception("Tenant not found");
            }
            var mailConfigure = await _ticketConfigRepository.GetSingle(x => x.Id == id);
            var mailConfigureObjects = await _ticketConfigRepository.GetAll();

            if (mailConfigure != null)
            {
                if (obj != null)
                {
                    if (obj.DoSync)
                    {
                        if (mailConfigure.TypeOfAuth == Constants.MICROSOFT_AUTH)
                        {
                            await createGraphWebhookOutlookMail(tenantObj, mailConfigure);
                        }
                    }
                    else
                    {
                        if (mailConfigure.TypeOfAuth == Constants.MICROSOFT_AUTH)
                        {
                            var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                            {
                                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", mailConfigure.AccessToken);
                                return Task.FromResult(0);
                            });
                            GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                            await deleteOutlookMailSubscription(_graphClient, mailConfigure.SubscriptionId);
                            mailConfigure.GraphWebHookRenewAt = null;
                        }
                    }
                }
                mailConfigure.DontSendAutoReply = obj.DontSendAutoReply;
                mailConfigure.DontSendNotification = obj.DontSendNotification;
                mailConfigure.DoSync = obj.DoSync;
                mailConfigure.Accessible_To_Groups = obj.Accessible_To_Groups;
                mailConfigure.Name = obj.Name;
                mailConfigure.IsDefault = obj.IsDefault;
                obj.Modified_At = DateTime.Now;
                var result = await _ticketConfigRepository.Update(mailConfigure);

                // Get the othermails from db and set the isdefault values as false
                if (result.IsDefault == true)
                {
                    var listOfObjects = mailConfigureObjects.Where(x => x.Id != id);
                    foreach (var item in listOfObjects)
                    {
                        mailObject = mailConfigureObjects.FirstOrDefault(x => x.Id == item.Id);
                        mailObject.IsDefault = false;
                    }

                    mailObject.Modified_At = DateTime.Now;
                    await _ticketConfigRepository.Update(mailObject);
                }
                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _ticketConfigRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (obj.TypeOfAuth == Constants.MICROSOFT_AUTH)
                {
                    var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                    {
                        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", obj.AccessToken);
                        return Task.FromResult(0);
                    });
                    GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                    await deleteOutlookMailSubscription(_graphClient, obj.SubscriptionId);
                }
                return await _ticketConfigRepository.Delete(obj);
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
                var ticketObjects = await _ticketConfigRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var ticketObject in ticketObjects)
                {
                    if (ticketObject != null)
                    {
                        if (ticketObject.TypeOfAuth == Constants.MICROSOFT_AUTH)
                        {
                            var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                            {
                                requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", ticketObject.AccessToken);
                                return Task.FromResult(0);
                            });
                            GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                            await deleteOutlookMailSubscription(_graphClient, ticketObject.SubscriptionId);
                        }
                    }
                }
                return await _ticketConfigRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_microsoft_auth_url")]
        public ActionResult<SharePointAuthUrlResponse> GetSpAuthUrl(string initfrom)
        {

            SharePointAuthUrlResponse response = new SharePointAuthUrlResponse();

            string clientId = _microsoftIMAPConfig.ClientId;
            string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
            string scopes = _microsoftIMAPConfig.Scopes;
            string url = _microsoftIMAPConfig.MSLoginUrl;
            string state = (initfrom == null) ? "000-000-000-000" : initfrom + "-000-000-000";
            var authUrl = $"{url}?client_id={clientId}&response_type=code&redirect_uri={callBackUrl}" +
                $"&response_mode=query&scope={scopes}&state={state}&prompt=login";
            response.Url = authUrl;
            return response;
        }

        [HttpPost]
        [Route("validate_microsoft_user")]
        public async Task<ActionResult<MailConfiguration>> GetAccessTokenFromCode(
            [FromServices] ILoggerManager logger,
            [FromServices] IAuthServices authServices,
            [FromServices] IAdminDBRepository<Tenant> _adminRepository,
            TicketConfigModel model)
        {
            string domain = authServices.GetDomain();

            var tenantObj = await _adminRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj == null)
            {
                throw new Exception("Tenant not found");
            }

            string clientId = _microsoftIMAPConfig.ClientId;
            string secretKey = _microsoftIMAPConfig.SecretKey;
            string callBackUrl = _microsoftIMAPConfig.CallbackUrl;
            string scopes = _microsoftIMAPConfig.Scopes;
            string url = _microsoftIMAPConfig.MSTokenCreationUrl;
            var authResult = await GraphTokenHelper.GetAccessTokenWithAuthorizationCode(url, clientId, secretKey, model.Code, callBackUrl, scopes);
            if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
            {
                bool isValidScope = ValidateMicrosoftScopes(authResult.Scope);
                var user = await _secondarySharePointGraphServices.GetCurrentUser(authResult.AccessToken);
                MailConfiguration ticketConfigurationObj = new MailConfiguration();
                ticketConfigurationObj.Modified_At = DateTime.Now;
                ticketConfigurationObj.Created_At = DateTime.Now;
                ticketConfigurationObj.UserName = user.UserPrincipalName;
                ticketConfigurationObj.Name = model.Name;
                ticketConfigurationObj.UserId = user.Id;
                // ticketConfigurationObj.Accessible_To_Groups = JsonConvert.SerializeObject(model.Accessible_To_Groups);
                ticketConfigurationObj.DoSync = model.DoSync;
                ticketConfigurationObj.DontSendNotification = model.DontSendNotification;
                ticketConfigurationObj.DontSendAutoReply = model.DontSendAutoReply;
                ticketConfigurationObj.IsDefault = model.IsDefault;
                ticketConfigurationObj.AccessToken = authResult.AccessToken;
                ticketConfigurationObj.RefreshToken = authResult.RefreshToken;
                ticketConfigurationObj.TypeOfAuth = Constants.MICROSOFT_AUTH;
                ticketConfigurationObj.AccessTokenExpiresAt = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety;

                var ticketConfig = await _ticketConfigRepository.GetSingle(x => x.UserName == user.UserPrincipalName);
                if (ticketConfig == null)
                {
                    if (string.IsNullOrEmpty(ticketConfigurationObj.Name))
                    {
                        ticketConfigurationObj.Name = user.DisplayName;
                    }
                    ticketConfigurationObj.RefreshTokenValidFrom = null;

                    ticketConfigurationObj.GraphWebHookRenewAt = null;
                    ticketConfigurationObj = await _ticketConfigRepository.Add(ticketConfigurationObj);
                    if (ticketConfigurationObj != null)
                    {
                        List<Ticket> updateTickets = (await _tickeRepository.GetMultiple(x => x.MailBoxEmail.Contains(ticketConfigurationObj.UserName))).ToList();
                        var updateTicketsMailboxEmail = await _tickeRepository.UpdateMultiple(updateTickets, new Dictionary<string, object>() { { "MailboxId", ticketConfigurationObj.Id } });
                    }
                    await createGraphWebhookOutlookMail(tenantObj, ticketConfigurationObj);
                }
                else
                {
                    ticketConfigurationObj.Id = ticketConfig.Id;
                    ticketConfigurationObj.Name = ticketConfig.Name;
                    ticketConfigurationObj.Accessible_To_Groups = ticketConfig.Accessible_To_Groups;
                    ticketConfigurationObj.DoSync = ticketConfig.DoSync;
                    ticketConfigurationObj.DontSendNotification = ticketConfig.DontSendNotification;
                    ticketConfigurationObj.DontSendAutoReply = ticketConfig.DontSendAutoReply;
                    ticketConfigurationObj.IsDefault = ticketConfig.IsDefault;
                    ticketConfigurationObj.Modified_At = DateTime.Now;
                    ticketConfigurationObj = await _ticketConfigRepository.Update(ticketConfigurationObj);
                    await createGraphWebhookOutlookMail(tenantObj, ticketConfigurationObj);
                }

                return ticketConfigurationObj;
            }
            else
            {
                return Unauthorized();
            }
        }

        private bool ValidateMicrosoftScopes(string scope)
        {
            var validScopes = _microsoftIMAPConfig.Scopes?.Split(" ").ToList();
            if (!string.IsNullOrEmpty(scope))
            {
                var scopes = scope.Split(" ").ToList();
                if (validScopes.Count > scopes.Count)
                {
                    return false;
                }

                foreach (var item in validScopes)
                {
                    if (scopes.Contains(item))
                    {

                    }
                    else return false;
                }

                return true;
            }
            return false;
        }

        private async Task deleteOutlookMailSubscription(GraphServiceClient _graphClient, string subscriptionId)
        {
            try
            {
                await _graphClient.Subscriptions[subscriptionId]
                    .Request()
                    .DeleteAsync();
            }
            catch (Exception err)
            {
            }
        }

        private async Task createGraphWebhookOutlookMail(Tenant tenant, MailConfiguration ticketConfig)
        {
            if (ticketConfig.GraphWebHookRenewAt == null || (ticketConfig.GraphWebHookRenewAt != null && (ticketConfig.GraphWebHookRenewAt?.Date) < DateTime.Now.Date))
            {
                if (tenant != null)
                {
                    var stillCanAbleCreateUserSubscription = true;
                    var index = 0;
                    while (stillCanAbleCreateUserSubscription)
                    {
                        if (ticketConfig != null)
                        {
                            try
                            {
                                var accessToken = ticketConfig.AccessToken;
                                if (accessToken != null)
                                {
                                    var subscriptionReqObj = ConstructOutlookMailSubscriptions(tenant, ticketConfig);
                                    var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                                    {
                                        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
                                        return Task.FromResult(0);
                                    });
                                    GraphServiceClient _graphClient = new GraphServiceClient(authProvider);
                                    if (subscriptionReqObj != null)
                                    {
                                        // create new subscription
                                        var subscription = await _graphClient.Subscriptions.Request().AddAsync(subscriptionReqObj);
                                        ticketConfig.SubscriptionId = subscription.Id;
                                        //_logger.LogError($"Subscription Data {subscription.ToString()}");
                                        stillCanAbleCreateUserSubscription = false;
                                        ticketConfig.GraphWebHookRenewAt = DateTime.Now;
                                        await _ticketConfigRepository.Update(ticketConfig);
                                    }
                                }
                            }
                            catch (Exception)
                            {
                                stillCanAbleCreateUserSubscription = false;
                            }
                        }
                        index++;
                    }
                }
            }
        }

        private Microsoft.Graph.Subscription ConstructOutlookMailSubscriptions(Tenant tenant, MailConfiguration ticketConfig)
        {
            string apiBaseUrl = _configuration["WebAPIUrl"];
            //string apiBaseUrl = "https://2a8b-49-43-251-164.ngrok-free.app/";
            int tenantId = 0;
            if (tenant != null)
            {
                tenantId = tenant.Id;
            }

            OutlookTenantIdAndMailBox tenantIdAndUserId = new OutlookTenantIdAndMailBox();
            tenantIdAndUserId.TenantId = tenantId;
            tenantIdAndUserId.MailBox = ticketConfig.UserName;

            // Define a password and a salt
            string encryptionKey = _configuration["encryptionKey"];
            string encryptionPass = _configuration["encryptionPass"];

            // Generate a fixed 32-byte key using the password and salt
            var deriveKeyBytes = new Rfc2898DeriveBytes(encryptionKey, Encoding.UTF8.GetBytes(encryptionPass), 1000);
            byte[] key = deriveKeyBytes.GetBytes(32);

            // Generate a fixed 16-byte IV using the password and salt
            var deriveBytes = new Rfc2898DeriveBytes(encryptionKey, Encoding.UTF8.GetBytes(encryptionPass), 1000);
            byte[] iv = deriveBytes.GetBytes(16);

            string original = JsonConvert.SerializeObject(tenantIdAndUserId);// $"{tenantId}-{ticketConfig._id}";

            // Encrypt the data
            string encrypted = Encrypt(original, key, iv);

            //var length = encrypted.Length;
            //event create
            return new Microsoft.Graph.Subscription()
            {
                ChangeType = "created,updated,deleted",
                NotificationUrl = $"{apiBaseUrl}api/graphwebhooksclient/outlookmail/",
                Resource = $"users/{ticketConfig.UserId}/mailFolders('Inbox')/messages",
                ExpirationDateTime = DateTime.Now.AddDays(2),
                ClientState = encrypted
            };
        }

        private string Encrypt(string plainText, byte[] key, byte[] iv)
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
    }
}
