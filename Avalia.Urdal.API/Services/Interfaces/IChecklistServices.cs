using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistServices
    {
        Task SyncChecklistName(int moduleId, int moduleChecklistId);
        Task UpdateChecklistName(int moduleId, int moduleChecklistId, string checklistName);
        Task UpdateChecklistStatus(int moduleId, int moduleChecklistId, int status, bool updateOrderOverview = false);

        Task UploadChecklistPdfToDMS(int moduleId, int moduleChecklistId, string filePath);

        Task<string> MapChecklistToPdf(string pdfTemplatePath, string destMappedPdfPath, List<ChecklistPdfTemplateFieldDataSet> fields);
        Task<bool> CopyChecklists(List<int> checklistIds, int module);
        Task<List<CheckList>> CopyChecklistsForms(List<int> checklistFormIds);
        Task<bool> CopyChecklistsToAnotherModule(int fromModule, int fromRecordId, int toModule, int toRecordId);
        Task<DynamicParameters> ConstructPaginateParameters(ChecklistPaginationRequest paginationRequest);
        Task<string> ExportChecklistsAsXlsx(List<RecordIdAndModuleId> checklistsSelected, IEnumerable<AllModuleChecklistPagiantionModel> checklists);
        Task<PostCreateEquipmentModel> PreCreateUpdateEquipmentValues(PreCreateUpdateEquipmentModel model);
    }
}
