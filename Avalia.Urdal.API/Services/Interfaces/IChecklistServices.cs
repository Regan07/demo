using Avalia.Urdal.API.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistServices
    {
        Task<string> MapChecklistToPdf(string pdfTemplatePath, string destMappedPdfPath, List<ChecklistPdfTemplateFieldDataSet> fields);
        Task<bool> CopyChecklists(List<int> checklistIds, int module);
        Task<bool> CopyChecklistsForms(List<int> checklistFormIds);
        Task<bool> CopyChecklistsToAnotherModule(int fromModule, int fromRecordId, int toModule, int toRecordId);
    }
}
