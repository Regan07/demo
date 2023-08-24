using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;

namespace Avalia.Urdal.API.Services
{
    public class PasswordResetServices : IPasswordResetServices
    {
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        //NO DB Reference should be called here
        public PasswordResetServices(
            ISmtpConfiguration smtpConfiguration,
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration)
        {
            _smtpConfiguration = smtpConfiguration;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }

        public void SendPasswordSetLink(SystemUser user, bool fromPwa, bool forCustomerPortal = false)
        {
            string link = _configuration["PasswordSetLink"];
            if (fromPwa)
            {
                link = _configuration["PWA_PasswordSetLink"];
            }
            if (forCustomerPortal)
            {
                link = _configuration["CustomerPortal_PasswordSetLink"];
            }
            if (!string.IsNullOrEmpty(user.Email) && !string.IsNullOrEmpty(user.UserName))
            {
                
                string systemName = _configuration["SystemName"];
                string templateFile = _hostingEnvironment.WebRootPath + "/MailTemplates/PasswordSet.txt";
                string body;
                //Read License template file 
                using (var sr = new StreamReader(templateFile))
                {
                    body = sr.ReadToEnd();
                }
                body = body.Replace("{{name}}", $"{user.Name}");
                body = body.Replace("{{username}}", user.UserName);
                link = $"{link}?token={user.Password}";
                body = body.Replace("{{link}}", link);

                List<string> to = new List<string> { user.Email };
                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, null, null, $"{systemName} set password", body, null);

            }

        }
    }
}
