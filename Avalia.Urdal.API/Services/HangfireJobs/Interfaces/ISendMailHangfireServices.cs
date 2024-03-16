using Avalia.Urdal.BLL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface ISendMailHangfireServices
    {
        Task SendMail(SmtpConfiguration smtpConfiguration, MailSentHistoryWrapper share, string dbName = "", int mailSentHistoryId = 0);
    }
}
