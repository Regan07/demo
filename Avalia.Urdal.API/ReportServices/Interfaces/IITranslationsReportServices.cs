using Avalia.Urdal.API.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.ReportServices.Interfaces
{
    public interface ITranslationsReportServices
    {
       Task<string> GenerateExcel();
       Task<bool> ImportTranslations(string filePath);
    }
}
