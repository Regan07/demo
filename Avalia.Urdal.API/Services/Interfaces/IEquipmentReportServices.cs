using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEquipmentReportServices
    {
        Task<List<EquipmentOverAllReportResult>> GetEquipmentOverAllReports(EquipmentOverAllReportFilter filter);
        Task<string> GenerateOverallReportExcel(List<EquipmentOverAllReportResult> records);
        Task<string> GenerateEquipmentWithBarcodeExcel(IEnumerable<EquipmentDetailViewModel> records);
        Task<List<EquipmentSerialReportResult>> GetSerialNumberReportData(EquipmentSerialReportFilter filter);
        Task<List<EquipmentStatusReportResult>> GetStatusReport(EquipmentStatusReportFilter filter);
        Task<string> CreateSerialNumberReport(EquipmentSerialReportFilter filter);
        Task<string> CreateStatusExcelReport(EquipmentStatusReportFilter filter);
    }
}
