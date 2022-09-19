using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ErrorTrackerService : IErrorTrackerService
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        public ErrorTrackerService(ISmtpConfiguration smtpConfiguration, IConfiguration configuration,
            IAuthServices authServices)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
            _authServices = authServices;
        }

        public void LogError(string mesage, string errorTitle, ErrorPriority LogType)
        {
            try
            {
                //if log type is  High and Severe then send an email to dev team, otherwise save log in the db
                var domain = $"{_configuration["SystemName"]} ";//- {_authServices.GetDomain()}
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { _smtpConfiguration.Dev_Team_Emails }, null, null, domain+": "+errorTitle, mesage, null);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void LogError(Exception ex,string errorTitle, ErrorPriority LogType)
        {
            try
            {
                //if log type is  High and Severe then send an email to dev team, otherwise save log in the db
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { _smtpConfiguration.Dev_Team_Emails }, null, null,"Error On "+ errorTitle, ex.ToString(), null);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
