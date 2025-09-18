using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Graph;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System;
using System.Linq;
using Microsoft.Extensions.Configuration;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Services
{
    public class MailServices : IMailServices
    {
        private readonly IAdminDBRepository<SystemUser> _systemUsersRepository;
        private readonly IMailGraphServices _mailGraphServices;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepository;
        
        public MailServices(IAdminDBRepository<SystemUser> systemUsersRepository,
            IMailGraphServices mailGraphServices,
            IDBRepository<MailSentHistory> mailSentHistoryRepository) 
        {
            _systemUsersRepository = systemUsersRepository;
            _mailGraphServices = mailGraphServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;
        }
        
        public MailServices(Tenant tenantObj, IConfiguration configuration, ILoggerManager loggerManager,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IGraphAPIConfiguration graphAPIConfiguration,
            IAdminDBRepository<SystemUser> systemUsersRepository,
            IAdminDBRepository<SharePointCredential> sharePointCredentialsRepository)
        {
            _systemUsersRepository = systemUsersRepository;
            _mailGraphServices = new MailGraphServices(tenantObj, configuration, loggerManager, connectionStringProvider, backgroundActionsManager, graphAPIConfiguration, sharePointCredentialsRepository);
            _mailSentHistoryRepository = new DBRepository<MailSentHistory>(configuration, backgroundActionsManager, connectionStringProvider, tenantObj);
        }

        public async Task<string> SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body,
                List<AttachmentModel> attachments, bool sendWithSmtpApi = false, bool sendWithSmtp = false, int moduleId = 0, int recordId = 0, int sentBy = 0)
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
                if (sendWithSmtpApi)
                {
                    return await MailSender.SendMailByApiKey(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                }
                MailSender.SendMailAsync(smtpConfig, From, To, Cc, Bcc, subject, body, attachments);
                return null;
            }

            bool sendMailWitho365 = false;
            var systemUserObj = await _systemUsersRepository.GetSingle(x => x.UserName == userName);
            if (systemUserObj != null && systemUserObj.SendMailWithO365 != null && (bool)systemUserObj.SendMailWithO365)
            {
                sendMailWitho365 = true;
            }

            if (sendMailWitho365)
            {
                //SEND mail with O365
                var sentMessage = await _mailGraphServices.SendOutlookMail(systemUserObj.UserName, From, systemUserObj.Name, To, Cc, Bcc, subject, body, attachments);

                // Store mail history record for Graph API sent emails (without body as requested)
                var mailHistoryRecord = new MailSentHistory
                {
                    ModuleId = moduleId,
                    RecordId = recordId,
                    FromAddress = From,
                    To = string.Join(";", To),
                    Cc = Cc != null && Cc.Any() ? string.Join(";", Cc) : null,
                    Bcc = Bcc != null && Bcc.Any() ? string.Join(";", Bcc) : null,
                    Subject = subject,
                    Body = null, // Not storing body as requested - will be read from Graph API later
                    SentOn = sentMessage.SentDateTime?.DateTime.ToLocalTime() ?? DateTime.Now,
                    SentBy = sentBy,
                    TemplateId = null,
                    MailId = sentMessage.Id, // Graph API message ID for future reference
                    MailStatus = "sent",
                    ScheduledAt = null,
                    MailSent = true,
                    Smtp2GoMessage = null,
                    MailStatusUpdatedAt = DateTime.Now,
                    IsSentWith365 = true, // Mark as sent via Office 365
                    OutlookConversationId = sentMessage.ConversationId // Store Outlook conversation ID for tracking
                };

                await _mailSentHistoryRepository.Add(mailHistoryRecord);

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
