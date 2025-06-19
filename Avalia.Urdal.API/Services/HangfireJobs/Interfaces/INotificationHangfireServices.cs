using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface INotificationHangfireServices
    {
        Task CreateJobToExpertiseExpiredReminder(string dbName, int id);
        Task CreateJobForTodoReminder(string dbName, int id);
        Task CreateJobForBankGuaranteeReminder(string dbName, int id);

        Task SendOrderNotification(string dbName, int orderId, int smsSettingId, bool isOrderCreationSms = false);
    }
}