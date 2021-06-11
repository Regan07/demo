using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IUniMicroReportServices
    {
        List<UniMicroReportResult> GetUniMicroReport(UniMicroReportFilter filter, int? reportId);
        List<UniMicroReportResult> GetUniMicroReport(int reportId);
        UniMicroReport CreateReport(UniMicroReportFilter filter);
        UniMicroReport EditReport(int id, UniMicroReportFilter filter);
        string CreateXlsx(List<UniMicroReportResult> records);
        string CreateCSV(List<UniMicroReportResult> records);
        bool UploadViaFTP(string filePath);
        bool DeleteReport(int reportId);
    }
}
