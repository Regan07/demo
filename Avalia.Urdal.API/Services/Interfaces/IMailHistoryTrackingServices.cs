using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Interfaces
{
    public interface IMailHistoryTrackingServices
    {
        Task<MailSentHistory> LogTracking(int moduleId, int recordId, string fromAddress, List<string> to, List<string> cc, List<string> bcc, string subject, string body, string mailId, int templateId, DateTime? scheduledAt = null, int mailSentHistoryId = 0);
    }
}
