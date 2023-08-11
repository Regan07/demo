using Avalia.Urdal.API.Controllers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class GraphSubscriptionServices : IGraphSubscriptionServices
    {
        private readonly IConfiguration _configuration;
        private readonly ISharePointTokenServices _sharePointTokenServices;

        public GraphSubscriptionServices(IConfiguration configuration, ISharePointTokenServices sharePointTokenServices)
        {
            _configuration = configuration;
            _sharePointTokenServices = sharePointTokenServices;
        }

        public async Task CreateOrRenewEventSubscriptions()
        {
            IAdminDBRepository<SharePointCredential> _sharePointCredentialRepository = new AdminDBRepository<SharePointCredential>(_configuration);
            IAdminDBRepository<Tenant> _tenantRepository = new AdminDBRepository<Tenant>(_configuration);
            IAdminDBRepository<SystemUser> _systemUserRepository = new AdminDBRepository<SystemUser>(_configuration);

            var allSharepointCredentials = await _sharePointCredentialRepository.GetAll();
            var allTenants = await _tenantRepository.GetAll();
            var allSystemUsers = await _systemUserRepository.GetAll();

            foreach (var userCredential in allSharepointCredentials)
            {
                var systemUser = allSystemUsers.FirstOrDefault(x => x.UserName == userCredential.Username);
                if (systemUser != null)
                {
                    var listOfDomains = new List<string>();
                    if (systemUser != null && !string.IsNullOrEmpty(systemUser.Tenants))
                    {
                        listOfDomains = JsonConvert.DeserializeObject<List<string>>(systemUser.Tenants);
                    }

                    if (listOfDomains.Any())
                    {
                        var userTenants = allTenants.Where(x => listOfDomains.Contains(x.CustomerSubDomain));

                        if (userTenants != null && userTenants.Any())
                        {
                            var sharePointCredential = await _sharePointTokenServices.MakeSureUserTokens(userCredential.Username);
                            if (sharePointCredential != null)
                            {
                                foreach (var userTenant in userTenants)
                                {
                                    IDBRepository<SystemConfiguration> systemConfigRep = new DBRepository<SystemConfiguration>(_configuration, userTenant.DBName);
                                    var systemConfig = await systemConfigRep.GetSingle(x => x.Id != 0);

                                    if (systemConfig != null && systemConfig.HaveOutlookEventSync == true)
                                    {
                                        var graphSubscriptionPayload =  constructSubscriptions(userTenant, systemUser.UserName);
                                        if (graphSubscriptionPayload != null)
                                        {
                                            IDBRepository<GraphSubscription> graphSubscriptionRepo = new DBRepository<GraphSubscription>(_configuration, userTenant.DBName);

                                            var authProvider = new DelegateAuthenticationProvider((requestMessage) =>
                                                        {
                                                            requestMessage.Headers.Authorization = new AuthenticationHeaderValue("bearer", sharePointCredential.AccessToken);
                                                            return Task.FromResult(0);
                                                        });
                                            GraphServiceClient _graphClient = new GraphServiceClient(authProvider);

                                            var existingItem = await graphSubscriptionRepo.GetSingle(x => x.UserName == systemUser.UserName && x.ChangeType == graphSubscriptionPayload.ChangeType && x.Resource == graphSubscriptionPayload.Resource);
                                            if (existingItem == null)
                                            {
                                                graphSubscriptionPayload = await _graphClient.Subscriptions.Request().AddAsync(graphSubscriptionPayload);
                                                if (graphSubscriptionPayload != null)
                                                {
                                                    existingItem = new GraphSubscription();
                                                    existingItem.ChangeType = graphSubscriptionPayload.ChangeType;
                                                    existingItem.Created_At = DateTime.UtcNow;
                                                    existingItem.ExpiresAt = graphSubscriptionPayload.ExpirationDateTime.Value.DateTime;
                                                    existingItem.SubscriptionId = graphSubscriptionPayload.Id;
                                                    existingItem.UserName = systemUser.UserName;
                                                    existingItem.Resource = graphSubscriptionPayload.Resource;
                                                    existingItem = await graphSubscriptionRepo.Add(existingItem);
                                                }
                                            }
                                            else if (existingItem.ExpiresAt == null || existingItem.ExpiresAt.Value <= DateTime.UtcNow)//need to improve this condition
                                            {
                                                graphSubscriptionPayload = new Subscription
                                                {
                                                    ExpirationDateTime = DateTime.UtcNow.AddDays(2)
                                                };

                                                graphSubscriptionPayload = await _graphClient.Subscriptions[existingItem.SubscriptionId].Request().UpdateAsync(graphSubscriptionPayload);
                                                if (graphSubscriptionPayload != null)
                                                {
                                                    existingItem.ExpiresAt = graphSubscriptionPayload.ExpirationDateTime.Value.DateTime;

                                                    await graphSubscriptionRepo.Update(existingItem);
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                    Thread.Sleep(2000); // sleep for 2 secs
                }
            }
        }

        private Subscription constructSubscriptions(Tenant tenant, string userName)
        {
            string apiBaseUrl = _configuration["API_URL"];

            TenantIdAndUserName tenantIdAndUserId = new TenantIdAndUserName();
            tenantIdAndUserId.TenantId = tenant.Id;
            tenantIdAndUserId.UserName = userName;

            var subscription = new Subscription
            {
                ChangeType = "created,updated,deleted",
                NotificationUrl = $"{apiBaseUrl}api/graphwebhooksclient/event/",
                Resource = "/me/events",
                ExpirationDateTime = DateTime.UtcNow.AddDays(2),
                ClientState = JsonConvert.SerializeObject(tenantIdAndUserId) //tenantId
            };

            return subscription;
        }
    }
}
