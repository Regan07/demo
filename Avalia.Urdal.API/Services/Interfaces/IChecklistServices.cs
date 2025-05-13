using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistServices
    {
        Task<string> MapChecklistToPdf(string pdfTemplatePath, string destMappedPdfPath, List<ChecklistPdfTemplateFieldDataSet> fields);
        Task<bool> CopyChecklists(List<int> checklistIds, int module);
        Task<List<CheckList>> CopyChecklistsForms(List<int> checklistFormIds);
        Task<bool> CopyChecklistsToAnotherModule(int fromModule, int fromRecordId, int toModule, int toRecordId);
        Task<string> ExportChecklistsAsXlsx(List<RecordIdAndModuleId> checklistsSelected, IEnumerable<AllModuleChecklistPagiantionModel> checklists, string lang);
        Task<PostCreateEquipmentModel> PreCreateUpdateEquipmentValues(PreCreateUpdateEquipmentModel model);
    }
}
