using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ISendMailHangfireServices
    {
        Task SendMail(SmtpConfiguration smtpConfiguration, int ModuleId, int RecordId, string fromAddress, List<string> toAddress, List<string> ccAddress, List<string> bccAddress, string subject, string body, string dbName = "", int mailSentHistoryId = 0);
    }
}
