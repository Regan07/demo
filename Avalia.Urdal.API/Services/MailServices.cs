using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class MailServices : IMailServices
    {
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IMailGraphServices _mailGraphServices;
        public MailServices(IAdminDBRepository<SystemUser> systemUsersRepository,
            IMailGraphServices mailGraphServices) 
        {
            _systemUsersRepository = systemUsersRepository;
            _mailGraphServices = mailGraphServices;
        }

        public async Task<string> SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, 
                List<AttachmentModel> attachments, bool sendWithSmtpApi = false, bool sendWithSmtp = false)
        {
            if (string.IsNullOrEmpty(From))
            {
                throw new System.Exception("From address is empty");
            }

            string userName = From.Trim();

            // Regex for name and email format: "Name <email@example.com>"
            string nameAndEmailPattern = @"^(?<Name>.+?)\s*<(?<Email>.+?)>$";

            // Check if input matches "Name <email@example.com>" format
            var nameAndEmailMatch = Regex.Match(From, nameAndEmailPattern);
            if (nameAndEmailMatch.Success)
            {
                userName = nameAndEmailMatch.Groups["Email"].Value.Trim();
            }

            if (sendWithSmtp)
            {
                //If this flag was exclusively passed, then just do normal mail sending with smtp
                if(sendWithSmtpApi)
                {
                    return await MailSender.SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                }
                MailSender.SendMailAsync(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                return null;
            }

            bool sendMailWitho365 = false;
            var systemUserObj = await _systemUsersRepository.GetSingle(x => x.UserName == userName);
            if(systemUserObj != null && systemUserObj.SendMailWithO365 != null && (bool)systemUserObj.SendMailWithO365)
            {
                sendMailWitho365 = true;
            }

            if (sendMailWitho365)
            {
                //SEND mail with O365
                await _mailGraphServices.SendOutlookMail(systemUserObj.UserName, From, systemUserObj.Name, To, Cc, Bcc, subject, body, attachments);
                return null;
            }
            else
            {
                //SEND mail with SMTP provider
                //If this flag was exclusively passed, then just do normal mail sending with smtp
                if (sendWithSmtpApi)
                {
                    return await MailSender.SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                }
                MailSender.SendMailAsync(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                return null;
            }
        }
    }
}
