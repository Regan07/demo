using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IMailShareHangfireServices
    {
        Task<ProductExportResultModel> ConstructSendOrderConfirmationInMail(string dbName, int userId, string lang, int orderId, HtmlContentModel model, string webRootPath, bool include_checklists, bool includeDataSheet, ShareAttachment share = null);
        Task DoBulkInspectionChecklistsShare(ShareInspectionChecklistAttachment model, string dbName, int userId);
    }
}
