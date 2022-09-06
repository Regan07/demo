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
        Task<List<UniMicroReportResult>> GetUniMicroReport(UniMicroReportFilter filter, int? reportId);
        Task<List<UniMicroReportResult>> GetUniMicroReport(int reportId);
        Task<UniMicroReport> CreateReport(UniMicroReportFilter filter);
        Task<UniMicroReport> EditReport(int id, UniMicroReportFilter filter);
        string CreateXlsx(List<UniMicroReportResult> records);
        Task<string> CreateCSV(List<UniMicroReportResult> records);
        Task<bool> UploadViaFTP(string filePath);
        Task<bool> DeleteReport(int reportId);
    }
}
