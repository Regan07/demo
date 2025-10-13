using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Models.Production;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Interfaces
{
    public interface IMailShareHangfireServices
    {
        Task<ProductExportResultModel> ConstructSendOrderConfirmationInMail(string dbName, int userId, string lang, int orderId, HtmlContentModel model, string webRootPath, bool include_checklists, bool includeDataSheet, ShareAttachment share = null);
        Task DoBulkInspectionChecklistsShare(ShareInspectionChecklistAttachment model, string dbName, int userId);
        Task<List<AttachmentModel>> GetModuleRecordAttachments(Tenant tenant, int moduleId, int recordId);

        Task CreateExpenseReportPdfAndSend(string dbName, int userId, string lang, BackgroundJobExpensesReportShareModel model, MsgFileInfo message);
        Task SendMail(SmtpConfiguration smtpConfiguration, int ModuleId, int RecordId, string fromAddress, List<string> toAddress, List<string> ccAddress, List<string> bccAddress, string subject, string body, Tenant tenant, int mailSentHistoryId = 0, int mailTemplateId = 0);


        Task SendMonthlyExpenseReportPerEmployeeForAllTenants();
    }
}
