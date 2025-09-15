using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class EmailAccountServices : IEmailAccountServices
    {
        private readonly IDBRepository<EmailAccount> _dBRepository;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IConfiguration _configuration;

        public EmailAccountServices(IDBRepository<EmailAccount> dBRepository,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;
        }

        public EmailAccountServices(Tenant tenant, IConfiguration configuration,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider)
        {
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _dBRepository = new DBRepository<EmailAccount>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }
        public async Task<List<EmailAccount>> BulkSave(List<EmailAccount> mailAddresses)
        {
            List<EmailAccount> result = new List<EmailAccount>();
            if (mailAddresses != null && mailAddresses.Count > 0)
            {
                var existingEmailAddresses = await _dBRepository.GetAll();
                foreach (EmailAccount mailAddress in mailAddresses)
                {
                    if (mailAddress != null && !string.IsNullOrEmpty(mailAddress.EmailAddress))
                    {
                        mailAddress.EmailAddress = mailAddress.EmailAddress.ToLower();
                        var existingEmail = existingEmailAddresses.FirstOrDefault(x => x.EmailAddress.ToLower().Equals(mailAddress.EmailAddress));
                        if (existingEmail == null) // Mail not exists in the list already we can store it
                        {
                            var newObj = await _dBRepository.Add(mailAddress);
                            result.Add(newObj);
                        }
                    }
                }
            }
            return result;
        }

        public async Task<List<EmailAccount>> GetEmailSuggestion(string searchTerm)
        {
            var existingEmailAddresses = await _dBRepository.GetAll();
            if (!string.IsNullOrEmpty(searchTerm))
            {
                existingEmailAddresses = existingEmailAddresses.Where(x => (x.Name != null && x.Name.ToLower().Contains(searchTerm.ToLower())) || (x.EmailAddress != null && x.EmailAddress.ToLower().Contains(searchTerm.ToLower()))).ToList();
            }
            return existingEmailAddresses.Take(50).ToList();
        }

        public async Task<bool> ConstructAndSaveMailAddress(List<MailAddress> mailAddresses)
        {
            List<EmailAccount> emailAccounts = new List<EmailAccount>();
            foreach (var address in mailAddresses)
            {
                EmailAccount emailAccount = new EmailAccount();
                emailAccount.Name = address.Name;
                emailAccount.EmailAddress = address.Address;
                emailAccounts.Add(emailAccount);
            }
            if (emailAccounts != null && emailAccounts.Count > 0)
            {
                await BulkSave(emailAccounts);
            }
            return true;
        }

        public async Task<bool> ConstructAndSaveMailAddress(MailRequestModel mailRequestModel)
        {
            List<OutLookRecipients> outlookRecipients = new List<OutLookRecipients>();
            if (mailRequestModel.ToRecipients != null && mailRequestModel.ToRecipients.Count > 0) outlookRecipients.AddRange(mailRequestModel.ToRecipients);
            if (mailRequestModel.ccRecipients != null && mailRequestModel.ccRecipients.Count > 0) outlookRecipients.AddRange(mailRequestModel.ccRecipients);
            if (mailRequestModel.bccRecipients != null && mailRequestModel.bccRecipients.Count > 0) outlookRecipients.AddRange(mailRequestModel.bccRecipients);
            await ConstructAndSaveMailAddress(outlookRecipients);
            return true;
        }
        public async Task<bool> ConstructAndSaveMailAddress(ReplyMail forwardMailModel)
        {
            List<OutLookRecipients> outlookRecipients = new List<OutLookRecipients>();
            if (forwardMailModel.ToRecipients != null && forwardMailModel.ToRecipients.Count > 0) outlookRecipients.AddRange(forwardMailModel.ToRecipients);
            if (forwardMailModel.ccRecipients != null && forwardMailModel.ccRecipients.Count > 0) outlookRecipients.AddRange(forwardMailModel.ccRecipients);
            if (forwardMailModel.BccRecipients != null && forwardMailModel.BccRecipients.Count > 0) outlookRecipients.AddRange(forwardMailModel.BccRecipients);
            await ConstructAndSaveMailAddress(outlookRecipients);
            return true;
        }

        public async Task<bool> ConstructAndSaveMailAddress(List<OutLookRecipients> outlookRecipients)
        {
            if (outlookRecipients != null && outlookRecipients.Count > 0)
            {
                List<EmailAccount> mailAddresses = new List<EmailAccount>();
                foreach (OutLookRecipients recipient in outlookRecipients)
                {
                    if (recipient.emailAddress != null && !string.IsNullOrEmpty(recipient.emailAddress.address))
                    {
                        EmailAccount emailAccount = new EmailAccount();
                        emailAccount.Name = recipient.emailAddress.name;
                        emailAccount.EmailAddress = recipient.emailAddress.address;
                        mailAddresses.Add(emailAccount);
                    }
                }
                if (mailAddresses != null && mailAddresses.Count() > 0)
                {
                    await BulkSave(mailAddresses);
                }
            }
            return true;
        }
    }
}
