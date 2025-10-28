using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DTO;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IExpenseHangfireServices
    {
        Task SendMonthlyExpenseReportPerEmployeeForAllTenants();
        Task CreateExpenseReportPdfAndSend(string dbName, int userId, string lang, BackgroundJobExpensesReportShareModel model, MsgFileInfo message);
    }
}
