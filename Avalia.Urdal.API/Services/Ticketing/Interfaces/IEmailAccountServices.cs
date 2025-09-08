using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface IEmailAccountServices
    {
        Task<List<EmailAccount>> GetEmailSuggestion(string searchTerm);
        Task<List<EmailAccount>> BulkSave(List<EmailAccount> mailAddresses);
        Task<bool> ConstructAndSaveMailAddress(List<MailAddress> mailAddresses);
        Task<bool> ConstructAndSaveMailAddress(MailRequestModel mailRequestModel);
        Task<bool> ConstructAndSaveMailAddress(ReplyMail forwardMailModel);
        Task<bool> ConstructAndSaveMailAddress(List<OutLookRecipients> outlookRecipients);
    }
}
