using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Newtonsoft.Json;
using System.Net;
using System.Net.Http.Headers;

namespace DigitoolService.Lib.Services
{
    public class GraphSubscriptionServices
    {
        private readonly IConfiguration _configuration;
        private readonly GraphAPIConfiguration _graphAPIConfiguration;

        private IAdminDBRepository<SharePointCredential> _sharePointCredentialRepository;

        public GraphSubscriptionServices(IConfiguration configuration)
        {
            _configuration = configuration;

            _graphAPIConfiguration = new GraphAPIConfiguration()
            {
                ClientId = _configuration["GraphAPI_ClientId"],
                SecretKey = _configuration["GraphAPI_SecretKey"],
                SharePointPrincipal = _configuration["GraphAPI_SharePointPrincipal"],
                Scopes = _configuration["GraphAPI_Scopes"],
                MSLoginUrl = _configuration["GraphAPI_MSLoginUrl"],
                MSTokenCreationUrl = _configuration["GraphAPI_MSTokenCreationUrl"],
                GraphUrlToGetSite = _configuration["GraphAPI_GraphUrlToGetSite"],
                CallbackUrl = _configuration["GraphAPI_CallbackUrl"],
                CallbackUrlPWA = _configuration["GraphAPI_CallbackUrlPWA"],
                CallbackSharePointConfig = _configuration["GraphAPI_CallbackSharePointConfig"],
            };

            _sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
        }

        public void CreateOrRenewEventSubscriptions()
        {
            try
            {
                IAdminDBRepository<Tenant> _tenantRepository = new AdminDBRepository<Tenant>(_configuration);
                IAdminDBRepository<SystemUser> _systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);

                IAdminDBRepository<GraphSubscription> graphSubscriptionRepo = new AdminDBRepository<GraphSubscription>(_configuration);


                var allTenants = _tenantRepository.GetMultiple(x => x.HaveOutlookEventSync != null && (bool)x.HaveOutlookEventSync);
                var allSystemUsers = _systemUserRepository.GetAll();

                List<SystemUser> usersToRenewSubscriptions = new List<SystemUser>();

                foreach (var tenantObj in allTenants)
                {
                    string dbName = tenantObj.DBName;

                    var currentTenantUsers = allSystemUsers.Where(x => !string.IsNullOrEmpty(x.Tenants) && JsonConvert.DeserializeObject<List<string>>(x.Tenants).Contains(tenantObj.CustomerSubDomain)).ToList();
                    foreach (var systemUser in currentTenantUsers)
                    {
                        if (!usersToRenewSubscriptions.Any(x => !string.IsNullOrEmpty(x.UserName) && x.UserName.ToLower() == systemUser.UserName.ToLower()))
                        {
                            usersToRenewSubscriptions.Add(systemUser);
                        }
                    }
                }

                foreach (var user in usersToRenewSubscriptions)
                {
                    Log.Info("Creating or renewing subscription for user: " + user.UserName);
                    try
                    {
                        var sharePointCredRecord = _sharePointCredentialRepository.GetSingle(x => !string.IsNullOrEmpty(x.Username) && x.Username.ToLower() == user.UserName.ToLower());
                        if (sharePointCredRecord != null)
                        {
                            var sharePointCred = makeSureTokens(sharePointCredRecord, false);
                            if (sharePointCred != null)
                            {
                                var graphSubscriptionPayload = constructSubscriptions(user.UserName);
                                if (graphSubscriptionPayload != null)
                                {

                                    var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                                    {
                                        requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", sharePointCred.AccessToken);
                                        return Task.FromResult(0);
                                    });
                                    GraphServiceClient _graphClient = new GraphServiceClient(authProvider);

                                    var existingItem = graphSubscriptionRepo.GetSingle(x => x.UserName == user.UserName && x.ChangeType == graphSubscriptionPayload.ChangeType && x.Resource == graphSubscriptionPayload.Resource);
                                    if (existingItem == null)
                                    {
                                        graphSubscriptionPayload = _graphClient.Subscriptions.Request().AddAsync(graphSubscriptionPayload).Result;
                                        if (graphSubscriptionPayload != null)
                                        {
                                            existingItem = new GraphSubscription();
                                            existingItem.ChangeType = graphSubscriptionPayload.ChangeType;
                                            existingItem.Created_At = DateTime.Now;
                                            existingItem.ExpiresAt = graphSubscriptionPayload.ExpirationDateTime.Value.DateTime;
                                            existingItem.SubscriptionId = graphSubscriptionPayload.Id;
                                            existingItem.UserName = user.UserName;
                                            existingItem.Resource = graphSubscriptionPayload.Resource;
                                            existingItem = graphSubscriptionRepo.Add(existingItem);
                                        }
                                    }
                                    else if (existingItem.ExpiresAt == null || (existingItem.ExpiresAt.Value - DateTime.Now).Days < 2)//this condition will renew the subscription everyday, because if the subscription is expired, then we will get resource not found issue, so better to renew it everyday
                                    {
                                        graphSubscriptionPayload = new Subscription
                                        {
                                            ExpirationDateTime = DateTime.Now.AddDays(2),
                                            ClientState = CommonHelper.Base64Encode(user.UserName)
                                        };

                                        try
                                        {
                                            graphSubscriptionPayload = _graphClient.Subscriptions[existingItem.SubscriptionId].Request().UpdateAsync(graphSubscriptionPayload).Result;
                                            if (graphSubscriptionPayload != null)
                                            {
                                                existingItem.ExpiresAt = graphSubscriptionPayload.ExpirationDateTime.Value.DateTime;

                                                graphSubscriptionRepo.Update(existingItem);
                                            }
                                        }
                                        catch (System.AggregateException aggEx)
                                        {
                                            bool issueFound = false;
                                            foreach (var innerEx in aggEx.InnerExceptions)
                                            {
                                                if (innerEx is Microsoft.Graph.ServiceException serviceException)
                                                {
                                                    int statusCode = (int)serviceException.StatusCode;
                                                    if(statusCode == (int)HttpStatusCode.NotFound)
                                                    {
                                                        issueFound = true;
                                                        Log.Warn("The resource got removed from graph!! so adding it again");
                                                        //so add it newly now
                                                        graphSubscriptionPayload = constructSubscriptions(user.UserName);
                                                        graphSubscriptionPayload = _graphClient.Subscriptions.Request().AddAsync(graphSubscriptionPayload).Result;
                                                        if (graphSubscriptionPayload != null)
                                                        {
                                                            existingItem.ChangeType = graphSubscriptionPayload.ChangeType;
                                                            existingItem.Created_At = DateTime.Now;
                                                            existingItem.ExpiresAt = graphSubscriptionPayload.ExpirationDateTime.Value.DateTime;
                                                            existingItem.SubscriptionId = graphSubscriptionPayload.Id;
                                                            existingItem.UserName = user.UserName;
                                                            existingItem.Resource = graphSubscriptionPayload.Resource;
                                                            existingItem = graphSubscriptionRepo.Update(existingItem);
                                                        }
                                                    }
                                                }
                                            }

                                            if(!issueFound)
                                            {
                                                throw aggEx;
                                            }
                                        }

                                    }

                                    Thread.Sleep(2000); // sleep for 2 secs
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        //log exception
                        Log.Error($"CreateOrRenewEventSubscriptions() - User: {user.UserName} , Error: {ex.ToString()}");
                    }
                }
            }
            catch (Exception ex)
            {
                //log exception
                Log.Error($"CreateOrRenewEventSubscriptions(): {ex.ToString()}");
            }
        }

        private Subscription constructSubscriptions(string userName)
        {
            string apiBaseUrl = _configuration["APIUrl"]; //"https://5b8f-49-43-250-28.ngrok-free.app/";//

            var subscription = new Subscription
            {
                ChangeType = "created,updated,deleted",
                NotificationUrl = $"{apiBaseUrl}api/graphwebhooksclient/event/",
                Resource = "/me/events",
                ExpirationDateTime = DateTime.Now.AddDays(2),
                ClientState = CommonHelper.Base64Encode(userName)
            };

            return subscription;
        }

        private SharePointCredential makeSureTokens(SharePointCredential currentUserTokenObj, bool fromPwa)
        {
            bool needToCreateNewToken = false;
            if (fromPwa)
            {
                if (currentUserTokenObj.PWAAccessTokenExpiresAt <= DateTime.Now)
                {
                    needToCreateNewToken = true;
                }
            }
            else if (currentUserTokenObj.AccessTokenExpiresAt <= DateTime.Now)
            {
                needToCreateNewToken = true;
            }
            if (needToCreateNewToken)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string refreshToken = currentUserTokenObj.RefreshToken;
                if (fromPwa)
                {
                    callBackUrl = _graphAPIConfiguration.CallbackUrlPWA;
                    refreshToken = currentUserTokenObj.PWARefreshToken;
                }
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, refreshToken, callBackUrl, scopes).Result;
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    if (fromPwa)
                    {
                        currentUserTokenObj.PWAAccessToken = authResult.AccessToken;
                        currentUserTokenObj.PWARefreshToken = authResult.RefreshToken;
                        currentUserTokenObj.PWAAccessTokenExpiresAt = expiresIn;
                    }
                    else
                    {
                        currentUserTokenObj.AccessToken = authResult.AccessToken;
                        currentUserTokenObj.RefreshToken = authResult.RefreshToken;
                        currentUserTokenObj.AccessTokenExpiresAt = expiresIn;
                    }

                    _sharePointCredentialRepository.Update(currentUserTokenObj);
                }
            }

            return currentUserTokenObj;
        }
    }
}
