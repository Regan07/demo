using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IEquipmentReportServices
    {
        Task RemoveRentalOrNormalProductsWhenFlagChanges(Equipment oldObj, Equipment newObj);
        Task<List<EquipmentOverAllReportResult>> GetEquipmentOverAllReports(EquipmentOverAllReportFilter filter);
        Task<string> GenerateOverallReportExcel(List<EquipmentOverAllReportResult> records);
        Task<string> GenerateEquipmentWithBarcodeExcel(MultipleIntIds ids);
        Task<List<EquipmentSerialReportResult>> GetSerialNumberReportData(EquipmentSerialReportFilter filter);
        Task<List<EquipmentStatusReportResult>> GetStatusReport(EquipmentStatusReportFilter filter);
        Task<string> CreateSerialNumberReport(EquipmentSerialReportFilter filter);
        Task<string> CreateStatusExcelReport(EquipmentStatusReportFilter filter);
        Task<IEnumerable<EquipmentWithLastInspectionReportResult>> GetEquipmentWithLastInspectionReports(EquipmentWithLastInspectionReportFilter filter);
        Task<string> GetEquipmentWithLastInspectionReportsAsXlsx(IEnumerable<EquipmentWithLastInspectionReportResult> records);
        // Task<string> ExportEquipmentsAsExcel(IEnumerable<EquipmentPaginationModel> list, string lang);
        // Task ImportEquipments(string filePath);
    }
}
