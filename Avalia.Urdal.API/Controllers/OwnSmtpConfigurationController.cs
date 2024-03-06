using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OwnSmtpConfigurationController : ControllerBase
    {
        private readonly IDBRepository<OwnSmtpConfiguration> _dbRepository;

        public OwnSmtpConfigurationController(IDBRepository<OwnSmtpConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<ActionResult<OwnSmtpConfiguration>> Get()
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new OwnSmtpConfiguration();
            }
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<OwnSmtpConfiguration>> Post(OwnSmtpConfiguration model)
        {
            if (model != null)
            {
                if (model.Id == 0)
                {
                    model = await _dbRepository.Add(model);
                }
                else
                {
                    model = await _dbRepository.Update(model);
                }
            }
            return model;
        }

        [HttpPost]
        [Route("test_own_smtp")]
        public async Task<ResultBase> SendATestMail(List<string> toAddress,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IConfiguration _configuration)
        {
            var smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            var subject = $"Test mail from {_configuration["SystemName"]}";
            var body = "Test mail from own SMTP settings!";

            var result = MailSender.SendMailWithReults(smtpConfiguration, smtpConfiguration.From, toAddress, null, null, subject, body, null);
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (result != null && record != null)
            {
                if (result.status)
                {
                    record.ConnectionStatusMessage = "Test connection success!"; // To set the connection message!
                }
                else
                {
                    record.ConnectionStatusMessage = result.errorMessage; // To set the connection message!
                }
                await _dbRepository.Update(record);
            }
            return result;
        }
    }
}
