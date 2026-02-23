using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DAL.DBBackgroundActions
{
    public class WebhookTriggerServices : IWebhookTriggerServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;

        public WebhookTriggerServices(IConfiguration configuration, IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
        }

        [AutomaticRetry(Attempts = 0)] // No automatic retries - we handle retries in webhook execution
        public async Task TriggerWebhooksForEntity(string dbName, string connectionStringId, string moduleName, string eventType, int entityId, string entityTypeName)
        {
            try
            {
                // Get active webhooks for this module and event
                var webhookConfigs = await GetActiveWebhooks(dbName, connectionStringId, moduleName, eventType);

                if (!webhookConfigs.Any())
                {
                    return; // No webhooks configured
                }

                // Retrieve the entity data
                var entityData = await GetEntityData(dbName, connectionStringId, entityTypeName, entityId);

                if (entityData == null)
                {
                    return; // Entity not found (might be deleted)
                }

                // Create the webhook payload
                var payload = new WebhookEventPayload
                {
                    EventId = Guid.NewGuid().ToString(),
                    Module = moduleName,
                    Event = eventType,
                    Timestamp = DateTime.Now,
                    TenantId = dbName,
                    EntityId = entityId,
                    Data = entityData
                };

                // Execute webhooks
                foreach (var webhookConfig in webhookConfigs)
                {
                    Hangfire.BackgroundJob.Enqueue(() => ExecuteWebhookAsync(webhookConfig, payload, 1, dbName, connectionStringId));
                }
            }
            catch (Exception ex)
            {
                // Log error but don't throw
                Console.WriteLine($"Error in TriggerWebhooksForEntity: {ex.Message}");
            }
        }

        private async Task<List<WebhookConfiguration>> GetActiveWebhooks(string dbName, string connectionStringId, string moduleName, string eventType)
        {
            try
            {
                string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
                connString = string.Format(connString, dbName);

                using (var _con = new SqlConnection(connString))
                {
                    await _con.OpenAsync();

                    string query = @"SELECT * FROM WebhookConfiguration 
                                    WHERE Module = @Module 
                                    AND IsActive = 1";

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Module", moduleName);

                    var allWebhooks = await _con.QueryAsync<WebhookConfiguration>(query, parameters, commandType: CommandType.Text);

                    // Filter by event type
                    return allWebhooks.Where(w =>
                        !string.IsNullOrEmpty(w.Events) &&
                        w.Events.Contains(eventType)).ToList();
                }
            }
            catch
            {
                return new List<WebhookConfiguration>();
            }
        }

        private async Task<object> GetEntityData(string dbName, string connectionStringId, string entityTypeName, int entityId)
        {
            try
            {
                string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
                connString = string.Format(connString, dbName);

                using (var _con = new SqlConnection(connString))
                {
                    await _con.OpenAsync();

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@Id", entityId);

                    // Dynamically get the entity based on type name
                    switch (entityTypeName)
                    {
                        case nameof(Customer):
                            {
                                var result = await _con.QueryAsync<Customer>("SELECT * FROM Customer WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Contact):
                            {
                                var result = await _con.QueryAsync<Contact>("SELECT * FROM Contact WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Order):
                            {
                                var result = await _con.QueryAsync<Order>("SELECT * FROM [Order] WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Offer):
                            {
                                var result = await _con.QueryAsync<Offer>("SELECT * FROM Offer WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Equipment):
                            {
                                var result = await _con.QueryAsync<Equipment>("SELECT * FROM Equipment WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(ServiceContract):
                            {
                                var result = await _con.QueryAsync<ServiceContract>("SELECT * FROM ServiceContract WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(ToDo):
                            {
                                var result = await _con.QueryAsync<ToDo>("SELECT * FROM ToDo WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Event):
                            {
                                var result = await _con.QueryAsync<Event>("SELECT * FROM Event WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(Product):
                            {
                                var result = await _con.QueryAsync<Product>("SELECT * FROM Product WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(TripletexSupplierInvoice):
                            {
                                var result = await _con.QueryAsync<TripletexSupplierInvoice>("SELECT * FROM TripletexSupplierInvoice WHERE Id = @Id", parameters, commandType: CommandType.Text);
                                return result.FirstOrDefault();
                            }
                        case nameof(User):
                        {
                            var result = await _con.QueryAsync<User>("SELECT * FROM [User] WHERE Id = @Id", parameters, commandType: CommandType.Text);
                            return result.FirstOrDefault();
                        }
                        default:
                            return null;
                    }
                }
            }
            catch
            {
                return null;
            }
        }

        [AutomaticRetry(Attempts = 0)] // We handle retries manually
        public async Task ExecuteWebhookAsync(WebhookConfiguration webhookConfig, WebhookEventPayload payload, int attemptNumber, string dbName, string connectionStringId)
        {
            var log = new WebhookLog
            {
                WebhookConfigurationId = webhookConfig.Id,
                Module = payload.Module,
                Event = payload.Event,
                EntityId = payload.EntityId,
                RequestPayload = JsonConvert.SerializeObject(payload),
                TriggeredAt = DateTime.Now,
                AttemptNumber = attemptNumber,
                IsSuccess = false
            };

            try
            {
                using var httpClient = new HttpClient();
                httpClient.Timeout = TimeSpan.FromSeconds(webhookConfig.TimeoutSeconds ?? 30);

                var request = new HttpRequestMessage(HttpMethod.Post, webhookConfig.ApiUrl);
                request.Content = new StringContent(
                    JsonConvert.SerializeObject(payload),
                    Encoding.UTF8,
                    "application/json");

                // Add authentication header if configured
                if (!string.IsNullOrWhiteSpace(webhookConfig.AuthHeaderKey) &&
                    !string.IsNullOrWhiteSpace(webhookConfig.AuthHeaderValue))
                {
                    request.Headers.Add(webhookConfig.AuthHeaderKey, webhookConfig.AuthHeaderValue);
                }

                var response = await httpClient.SendAsync(request);

                log.ResponseStatus = (int)response.StatusCode;
                log.ResponseBody = await response.Content.ReadAsStringAsync();
                log.CompletedAt = DateTime.Now;
                log.IsSuccess = response.IsSuccessStatusCode;

                if (!response.IsSuccessStatusCode)
                {
                    log.ErrorMessage = $"HTTP {response.StatusCode}: {response.ReasonPhrase}";

                    // Schedule retry if attempts are remaining
                    var maxRetries = webhookConfig.RetryCount ?? 3;
                    if (attemptNumber < maxRetries)
                    {
                        var delayMinutes = attemptNumber switch
                        {
                            1 => 1,
                            2 => 5,
                            _ => 15
                        };

                        Hangfire.BackgroundJob.Schedule(
                            () => ExecuteWebhookAsync(webhookConfig, payload, attemptNumber + 1, dbName, connectionStringId),
                            TimeSpan.FromMinutes(delayMinutes));
                    }
                }

                // Save log
                await InsertWebhookLogDirectly(log, dbName, connectionStringId);
            }
            catch (Exception ex)
            {
                log.ErrorMessage = ex.Message;
                log.CompletedAt = DateTime.Now;
                log.IsSuccess = false;

                await InsertWebhookLogDirectly(log, dbName, connectionStringId);

                // Schedule retry if attempts are remaining
                var maxRetries = webhookConfig.RetryCount ?? 3;
                if (attemptNumber < maxRetries)
                {
                    var delayMinutes = attemptNumber switch
                    {
                        1 => 1,
                        2 => 5,
                        _ => 15
                    };

                    Hangfire.BackgroundJob.Schedule(
                        () => ExecuteWebhookAsync(webhookConfig, payload, attemptNumber + 1, dbName, connectionStringId),
                        TimeSpan.FromMinutes(delayMinutes));
                }
            }
        }

        private async Task InsertWebhookLogDirectly(WebhookLog log, string dbName, string connectionStringId)
        {
            try
            {
                string connString = _connectionStringProvider.GetConnectionString(connectionStringId);
                connString = string.Format(connString, dbName);

                using (var _con = new SqlConnection(connString))
                {
                    await _con.OpenAsync();

                    string insertQuery = @"
                        INSERT INTO WebhookLog 
                        (WebhookConfigurationId, Module, Event, EntityId, RequestPayload, ResponseStatus, 
                         ResponseBody, ErrorMessage, TriggeredAt, CompletedAt, IsSuccess, AttemptNumber)
                        VALUES 
                        (@WebhookConfigurationId, @Module, @Event, @EntityId, @RequestPayload, @ResponseStatus, 
                         @ResponseBody, @ErrorMessage, @TriggeredAt, @CompletedAt, @IsSuccess, @AttemptNumber);";

                    await _con.ExecuteAsync(insertQuery, log, commandType: CommandType.Text);
                }
            }
            catch
            {
                // Silently fail log saving - don't want to break webhook execution
            }
        }
    }
}
