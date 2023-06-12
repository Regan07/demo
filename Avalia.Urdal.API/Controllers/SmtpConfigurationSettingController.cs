using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SmtpConfigurationSettingController : ControllerBase
    {
        private readonly IDBRepository<SmtpConfigurationSetting> _dbRepository;
        private readonly IWebhookServices _webhookServices;

        public SmtpConfigurationSettingController(IDBRepository<SmtpConfigurationSetting> dbRepository,
            IWebhookServices webhookServices)
        {
            _dbRepository = dbRepository;
            _webhookServices = webhookServices;
        }

        [HttpGet]
        public async Task<ActionResult<SmtpConfigurationSetting>> Get()
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new SmtpConfigurationSetting();
            }
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<SmtpConfigurationSetting>> Post(SmtpConfigurationSetting model)
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);

            var newObj = new SmtpConfigurationSetting();
            if (record == null)
            {
                record = model;
                newObj = await _dbRepository.Add(record);
                if (newObj != null && newObj.UseDefaultConfiguration != true && !string.IsNullOrEmpty(newObj.ApiKey))
                {
                    int webHookId = await _webhookServices.CreateWebhook(newObj.ApiKey);
                    if (webHookId > 0)
                    {
                        newObj.WebhookId = webHookId;
                        newObj = await _dbRepository.Update(newObj);
                    }
                }
            }
            else
            {
                model.Id = record.Id;
                newObj = await _dbRepository.Update(model);
                if (newObj != null) 
                {
                    if (newObj.UseDefaultConfiguration == true && newObj.WebhookId > 0 && !string.IsNullOrEmpty(newObj.ApiKey))
                    {
                        // if using default config and exists webhook, then delete it.
                        var isDeleted = await _webhookServices.DeleteWebhook(newObj.ApiKey, newObj.WebhookId ?? 0); // Delete webhook of old api key and add new webhook with new api key
                        newObj.WebhookId = null;
                        newObj = await _dbRepository.Update(newObj);
                        /*if (isDeleted) // Webhook is deleted but response is failure, so even on failure removing webhook id from the setting, so that next time new webhook can be created.
                        {
                            newObj.WebhookId = null;
                            newObj = await _dbRepository.Update(newObj);
                        }*/
                    }
                    else if (newObj.UseDefaultConfiguration != true && !string.IsNullOrEmpty(newObj.ApiKey) && (newObj.ApiKey != record.ApiKey || newObj.WebhookId == null || newObj.WebhookId == 0))
                    {
                        int webHookId = await _webhookServices.UpdateWebhook(newObj, record); // Delete webhook of old api key and add new webhook with new api key
                        if (webHookId > 0)
                        {
                            newObj.WebhookId = webHookId;
                            newObj = await _dbRepository.Update(newObj);
                        }
                    }
                }
            }
            return newObj;
        }

    }
}
