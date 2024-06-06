using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services
{
    public class PasswordResetServices : IPasswordResetServices
    {
        private readonly IConfiguration _configuration;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        //NO DB Reference should be called here
        public PasswordResetServices(
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration,
            ISmtpConfiguration smtpConfiguration)
        {
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _smtpConfiguration = smtpConfiguration;
        }

        public async Task SendPasswordSetLink(SystemUser user, bool fromPwa, bool forCustomerPortal = false)
        {
            string link = _configuration["PasswordSetLink"];
            string systemName = _configuration["SystemName"];
            if (fromPwa)
            {
                link = _configuration["PWA_PasswordSetLink"];
            }
            if (forCustomerPortal)
            {
                link = _configuration["CustomerPortal_PasswordSetLink"];
                systemName = "Kundeportal";
            }
            if (!string.IsNullOrEmpty(user.Email) && !string.IsNullOrEmpty(user.UserName))
            {
                
                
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
