using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IMailGraphServices
    {
        Task<Microsoft.Graph.Message> SendOutlookMail(string mailboxUserName, string FromEmailAddress, string FromEmailName, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body, List<AttachmentModel> attachments);
    }
}
