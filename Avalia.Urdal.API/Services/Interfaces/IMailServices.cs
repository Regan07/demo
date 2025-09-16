using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IMailServices
    {
        Task<string> SendMail(ISmtpConfiguration smtpConfig, string From, List<string> To, List<string> Cc, List<string> Bcc, string subject, string body,
                List<AttachmentModel> attachments, bool sendWithSmtpApi = false, bool sendWithSmtp = false, int moduleId = 0, int recordId = 0, int sentBy = 0);
    }
}
