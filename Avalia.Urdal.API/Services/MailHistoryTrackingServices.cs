using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class MailHistoryTrackingServices : IMailHistoryTrackingServices
    {

        private readonly IAuthServices _authServices;
        private readonly IDBRepository<MailSentHistory> _mailSentHistoryRepository;

        public MailHistoryTrackingServices(IAuthServices authServices,
            IDBRepository<MailSentHistory> mailSentHistoryRepository)
        {
            _authServices = authServices;
            _mailSentHistoryRepository = mailSentHistoryRepository;

        }

        public async Task LogTracking(int moduleId, int recordId, string fromAddress, List<string> to, List<string> cc, List<string> bcc, string subject, string body, string mailId)
        {

        }
    }
}
