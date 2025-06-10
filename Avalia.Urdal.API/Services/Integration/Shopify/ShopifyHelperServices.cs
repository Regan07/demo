using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ShopifySharp;
using ShopifySharp.Filters;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
namespace Avalia.Urdal.API.Services.Integration.Shopify
{
    public class ShopifyHelperServices : IShopifyHelperServices
    {
        private readonly IDBRepository<ShopifyConfiguration> _shopifyConfigRepository;
        private readonly IConfiguration _configuration;
        public ShopifyHelperServices(
            IDBRepository<ShopifyConfiguration> shopifyConfigRepository,
            IConfiguration configuration)
        {
            _shopifyConfigRepository = shopifyConfigRepository;
            _configuration = configuration;
        }

        public ShopifyHelperServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider,
                                            IDBBackgroundActionsManager backgroundActionsManager,
                                            Tenant tenant)
        {
            _shopifyConfigRepository = new DBRepository<ShopifyConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _configuration = configuration;
        }

        //https://shopify.dev/docs/api/admin-graphql/2024-07/mutations/fulfillmentOrderSplit

        // shopify oauth-url
        // https://avalia-digital-dev.myshopify.com/admin/oauth/authorize?client_id=f153080c4267927b7bca4a97f641fff5&scope=read_orders,write_orders,read_products,write_products,write_inventory,write_customers&redirect_uri=https://localhost:44315/api/auth&state=jklsjdfs232

        // code to access_to
        // POST
        // https://avalia-digital-dev.myshopify.com/admin/oauth/access_token?client_id=f153080c4267927b7bca4a97f641fff5&client_secret=02e5fc93e3d4f6401a5f09b241ae3e46&code=bea63c6d4117e0c7486135338bbeb77d 

        public async Task<ShopifyConfiguration> GetConfiguration()
        {
            var config = await _shopifyConfigRepository.GetSingle(x => x.Id != 0);
            return config;
        }

        public async Task<dynamic> SendGraphQLRequestAsync(string jsonPayload)
        {
            var config = await GetConfiguration();
            using (var client = new HttpClient())
            {
                var requestContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                // The GraphQL API endpoint for Shopify
                string apiUrl = $"https://{config.ShopUrl}/admin/api/2024-07/graphql.json";

                // Set the authorization header
                client.DefaultRequestHeaders.Add("X-Shopify-Access-Token", config.AccessToken);

                var response = client.PostAsync(apiUrl, requestContent).Result;

                var responseContent = response.Content.ReadAsStringAsync().Result;

                return JsonConvert.DeserializeObject<dynamic>(responseContent);
            }
        }

        public Dictionary<string, List<string>> UpdateErrors(List<string> errors, string existingErrors)
        {
            string integrationName = "shopify";

            var integrationErrors = new Dictionary<string, List<string>>();

            if (!string.IsNullOrEmpty(existingErrors))
            {
                try
                {
                    integrationErrors = JsonConvert.DeserializeObject<Dictionary<string, List<string>>>(existingErrors);
                }
                catch
                {
                    integrationErrors = new Dictionary<string, List<string>>();
                }
            }

            if (!integrationErrors.ContainsKey(integrationName))
            {
                integrationErrors.Add(integrationName, new List<string>());
            }

            integrationErrors[integrationName] = errors;

            if (!errors.Any())
            {
                integrationErrors.Remove(integrationName);
            }

            return integrationErrors;
        }

        public async Task<List<Webhook>> CreateSubscription(string accessToken)
        {
            var config = await GetConfiguration();
            WebhookService webhookServices = new WebhookService(config.ShopUrl, config.AccessToken);

            var webhooksList = new List<Webhook>();

            var webhookTopics = new List<string> { "orders/create",
                                                    "orders/updated",
                                                    "orders/edited",
                                                    "orders/delete"
                                                };

            var apiUrl = _configuration["WebUrl"];

            apiUrl = "https://bf99-49-47-219-75.ngrok-free.app";

            foreach (var topic in webhookTopics)
            {
                var topicForQueryParam = topic.Replace('/', '_');


                var webhook = new Webhook
                {
                    Address = $"{apiUrl}/api/shopifywebhooks/event_handle?topic={topicForQueryParam}&Digitool-X-Access-Token={accessToken}",
                    Topic = topic,
                    Format = "json",
                };

                webhook = await webhookServices.CreateAsync(webhook);

                webhooksList.Add(webhook);
            }

            return webhooksList;
        }

        public async Task<List<Webhook>> GetSubscriptionInfo()
        {
            var config = await GetConfiguration();
            WebhookService webhookServices = new WebhookService(config.ShopUrl, config.AccessToken);

            var webhooksList = new List<Webhook>();
            var webhooks = await webhookServices.ListAsync();

            if (webhooks != null && webhooks.Items != null && webhooks.Items.Any())
            {
                webhooksList = webhooks.Items.ToList();
            }

            return webhooksList;
        }

        public long? ExtractShopifyId(string gid)
        {
            // Remove any query parameters from the string
            var cleanGid = gid.Split('?')[0];

            // Split the cleaned string by '/'
            var parts = cleanGid.Split('/');

            // The last part is the numeric ID, so we parse it to a long
            if (parts.Length > 0 && long.TryParse(parts[^1], out long id))
            {
                return id;
            }

            return null;
        }
    }
}
