using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WebhooksController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _logger;

        public WebhooksController(IConfiguration configuration,
            ILoggerManager logger)
        {
            _configuration = configuration;
            _logger = logger;
        }


        [HttpPost]
        [Route("{domainName}/smptp2go_webhook_response")]
        public async void Smtp2GoWebhookResponse(
           [FromForm] WebhookMailResponse mailResult, string domainName)
        {
            try
            {
                if (mailResult != null && !string.IsNullOrEmpty(mailResult.email_id) && !string.IsNullOrEmpty(mailResult.Event))
                // read messageItem for status and update invoice activity
                {
                    IAdminDBRepository<Tenant> tenantsRepository = new AdminDBRepository<Tenant>(_configuration);
                    var tenant = await tenantsRepository.GetSingle(x => x.Domain == domainName);
                    if (tenant != null && !string.IsNullOrEmpty(tenant.DBName)) 
                    {
                        IDBRepository<InvoiceActivity> invoiceActivity = new DBRepository<InvoiceActivity>(_configuration, tenant.DBName);
                        var invoiceActivityObj = new InvoiceActivity();
                        string mailStatus = string.Empty;
                        switch (mailResult.Event)
                        {
                            case Constants.WEBHOOK_MAIL_EVENT_DELIVERED:
                                invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id && string.IsNullOrEmpty(x.MailStatus));
                                break;
                            case Constants.WEBHOOK_MAIL_EVENT_OPEN:
                                invoiceActivityObj = await invoiceActivity.GetSingle(x => x.MailId == mailResult.email_id && x.MailStatus != Constants.WEBHOOK_MAIL_EVENT_OPEN);
                                break;
                        }
                        if (invoiceActivityObj != null && invoiceActivityObj.Id > 0)
                        {
                            invoiceActivityObj.MailStatus = mailResult.Event;
                            await invoiceActivity.Update(invoiceActivityObj);
                        }
                    }
                }
            } catch(Exception ex)
            {
                _logger.LogError($"Tenant : {domainName}, error : { ex.ToString() }");
            }
        }
    }
}
