using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistServices
    {
        Task<string> MapChecklistToPdf(string pdfTemplatePath, string destMappedPdfPath, List<ChecklistPdfTemplateFieldDataSet> fields);
        Task<bool> CopyChecklists(List<int> checklistIds, int module);
        Task<bool> CopyChecklistsForms(List<int> checklistFormIds);
    }
}
