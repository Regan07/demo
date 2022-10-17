using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IChecklistPdfMappingServices
    {
        Task<string> MapChecklistToPdf(string pdfTemplatePath, string destMappedPdfPath, List<ChecklistPdfTemplateFieldDataSet> fields);
    }
}
