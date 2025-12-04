using Avalia.Urdal.API.Models;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInspectionServices
    {
        Task<SharePointIdAndAzurePath> UploadInspectionHistoryPdfToDMS(Inspection inspection, string fileName);

        Task<List<Inspection>> CreateInspectionsFromEquipment(CreateOrderFromEquipmentsModel model);

        Task CreateDefaultChecklists(Inspection inspection, int checklistTemplateId);

        Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist);

        Task UpdateOrderEquipmentRelation(Inspection newObj, bool isDelete = false);
        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id, DateTime? inspectionDate, int? inspectionBy, int? workTypeId);
        Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId);
        // Task<List<EquipmentInspectionDetailViewModel>> FilterInspecitonDetails(List<InspectionSettingFilter> filters, int equipmentId);
        // Task<List<int>> FilterInspecitonDetailsOptimized(List<InspectionSettingFilter> filters);
        bool IsInspectionFilterApplied(List<InspectionSettingFilter> inspectionSettingFilters);

        Task<DateTime> CalculateNextInspectionDate(Equipment equipment, InspectionControlType inspectionControlType, DateTime inspectionDate);

        Task<bool> InspectionHasMachineServiceChecklists(int id);
        Task<UserSignature> SyncUserSignature(int userId, string signature);

        DynamicParameters GetPaginationParams(InspectionSearchRequest paginationRequest);
        Task<bool> IsSameControlNumberExists(int inspectionId, string inspectionNumber);
        Task<List<InspectionPaginationModel>> FilterInspecitons(List<InspectionSettingFilter> filters);
        Task UpdateInspectionToFlexibleChecklist(Inspection inspectionObj);
        Task<IEnumerable<InspectionReportResult>> GetInspectionReport(InspectionReportFilter filter);
        Task<string> GetInspectionReportsAsXlsx(IEnumerable<InspectionReportResult> records);
        Task<int> CreateInspectionHistory(InspectionHistoryStatusModel inspectionHistoryStatusModel, string pdfPath);
    }
}
