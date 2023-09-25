using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class PasswordResetServices : IPasswordResetServices
    {
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        //NO DB Reference should be called here
        public PasswordResetServices(
            ISmtpMailboxServices smtpMailboxServices,
            IWebHostEnvironment hostingEnvironment,
            IConfiguration configuration)
        {
            _smtpMailboxServices = smtpMailboxServices;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
        }

        public async Task SendPasswordSetLink(SystemUser user, bool fromPwa)
        {
            string link = _configuration["PasswordSetLink"];
            if (fromPwa)
            {
                link = _configuration["PWA_PasswordSetLink"];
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
                var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();

                MailSender.SendMailAsync(_smtpConfiguration, _smtpConfiguration.From, to, null, null, $"{systemName} set password", body, null);

            }

        }
    }
}
