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
        string _domain = string.Empty;
        public ErrorTrackerService(ISmtpConfiguration smtpConfiguration, IConfiguration configuration)
        {
            _configuration = configuration;
            _smtpConfiguration = smtpConfiguration;
              _domain = Convert.ToString(_configuration["SystemName"]);
        }
        public void LogError(string mesage, string errorTitle, ErrorPriority LogType)
        {
            try
            {
                //if log type is  High and Severe then send an email to dev team, otherwise save log in the db
                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { _smtpConfiguration.Dev_Team_Emails }, null, null, _domain+": "+errorTitle, mesage, null);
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
                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { _smtpConfiguration.Dev_Team_Emails }, null, null,"Error On "+ errorTitle, ex.ToString(), null);
            }
            catch (Exception)
            {

                throw;
            }
        }
    }
}
