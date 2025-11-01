using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Hangfire;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]/{domain}/")]
    [ApiController]
    public class DuettController : Controller
    {
        private readonly ILoggerManager _loggerManager;

        public DuettController(ILoggerManager loggerManager)
        {
            _loggerManager = loggerManager;
        }

        [HttpPost]
        [Route("customer")]
        public ActionResult<bool> CustomerEvent(
            [FromServices] IDuettHangfireServices duettHangfireServices,
            string domain,
            [FromBody] DuettWebhookNotification notification)
        {
            _loggerManager.LogInfo($"Duett customer webhook received for domain: {domain}");
            _loggerManager.LogInfo($"Notification: {JsonConvert.SerializeObject(notification)}");

            if (notification != null && !string.IsNullOrEmpty(notification.data))
            {
                try
                {
                    // Deserialize the data JSON string to get the actual customer data
                    var customerData = JsonConvert.DeserializeObject<DuettWebhookCustomer>(notification.data);
                    
                    if (customerData != null && customerData.id > 0)
                    {
                        _loggerManager.LogInfo($"Processing Duett customer event: {notification.@event} for customer ID: {customerData.id}");
                        
                        // Schedule background job based on event type
                        if (notification.@event.ToLower() == "delete")
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.DeleteCustomerFromDuett(domain, customerData.id), TimeSpan.FromSeconds(10));
                        }
                        else
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.SyncCustomerFromDuett(domain, customerData.id), TimeSpan.FromSeconds(10));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"Error processing Duett customer webhook: {ex.ToString()}");
                }
            }

            return true;
        }

        [HttpPost]
        [Route("supplier")]
        public ActionResult<bool> SupplierEvent(
            [FromServices] IDuettHangfireServices duettHangfireServices,
            string domain,
            [FromBody] DuettWebhookNotification notification)
        {
            _loggerManager.LogInfo($"Duett supplier webhook received for domain: {domain}");
            _loggerManager.LogInfo($"Notification: {JsonConvert.SerializeObject(notification)}");

            if (notification != null && !string.IsNullOrEmpty(notification.data))
            {
                try
                {
                    // Deserialize the data JSON string to get the actual supplier data
                    var supplierData = JsonConvert.DeserializeObject<DuettWebhookSupplier>(notification.data);
                    
                    if (supplierData != null && supplierData.id > 0)
                    {
                        _loggerManager.LogInfo($"Processing Duett supplier event: {notification.@event} for supplier ID: {supplierData.id}");
                        
                        // Schedule background job based on event type
                        if (notification.@event.ToLower() == "delete")
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.DeleteSupplierFromDuett(domain, supplierData.id), TimeSpan.FromSeconds(10));
                        }
                        else
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.SyncSupplierFromDuett(domain, supplierData.id), TimeSpan.FromSeconds(10));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"Error processing Duett supplier webhook: {ex.ToString()}");
                }
            }

            return true;
        }

        [HttpPost]
        [Route("article")]
        public ActionResult<bool> ArticleEvent(
            [FromServices] IDuettHangfireServices duettHangfireServices,
            string domain,
            [FromBody] DuettWebhookNotification notification)
        {
            _loggerManager.LogInfo($"Duett article webhook received for domain: {domain}");
            _loggerManager.LogInfo($"Notification: {JsonConvert.SerializeObject(notification)}");

            if (notification != null && !string.IsNullOrEmpty(notification.data))
            {
                try
                {
                    // Deserialize the data JSON string to get the actual article data
                    var articleData = JsonConvert.DeserializeObject<DuettWebhookArticle>(notification.data);
                    
                    if (articleData != null && articleData.id > 0)
                    {
                        _loggerManager.LogInfo($"Processing Duett article event: {notification.@event} for article ID: {articleData.id}");
                        
                        // Schedule background job based on event type
                        if (notification.@event.ToLower() == "delete")
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.DeleteArticleFromDuett(domain, articleData.id), TimeSpan.FromSeconds(10));
                        }
                        else
                        {
                            BackgroundJob.Schedule(() => duettHangfireServices.SyncArticleFromDuett(domain, articleData.id), TimeSpan.FromSeconds(10));
                        }
                    }
                }
                catch (Exception ex)
                {
                    _loggerManager.LogError($"Error processing Duett article webhook: {ex.ToString()}");
                }
            }

            return true;
        }
    }
}
