using DigitoolService.Lib.DAL;
using DigitoolService.Lib.DAL.AdminModels;
using DigitoolService.Lib.DAL.Interfaces;
using DigitoolService.Lib.DAL.Models;
using DigitoolService.Lib.Helper;
using DigitoolService.Lib.Model;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Services
{
    public class SmtpMailboxServices
    {
        private readonly IConfiguration _configuration;
        public SmtpMailboxServices(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public SmtpConfiguration GetSmtpConfiguration(Tenant tenant = null)
        {
            var smtpConfig = new SmtpConfiguration();
            smtpConfig.Server = _configuration["SmtpServer"];
            smtpConfig.Port = CommonHelper.ParseStringToInt(_configuration["SmtpPort"]);
            smtpConfig.UseSsl = _configuration["SmtpUseSsl"] == "true";
            smtpConfig.UseDefaultCredentials = _configuration["SmtpUseDefaultCredentials"] == "true";
            smtpConfig.UserName = _configuration["SmtpUserName"];
            smtpConfig.Password = _configuration["SmtpPassword"];
            smtpConfig.From = _configuration["SmtpFrom"];


            if (tenant != null)
            {
                var _systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, tenant);

                var systemConfig = _systemConfigurationRepository.GetSingle(x => x.Id != 0);
                if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.FromEmailAddress))
                {
                    smtpConfig.From = systemConfig.FromEmailAddress;
                }
            }

            return smtpConfig;
        }
    }
}
