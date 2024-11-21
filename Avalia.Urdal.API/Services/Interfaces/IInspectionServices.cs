using Avalia.Urdal.API.Models;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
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

        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id, DateTime? inspectionDate = null);
        Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId, int controlTypeId = 0);
        Task<List<EquipmentInspectionDetailViewModel>> FilterInspecitonDetails(List<InspectionSettingFilter> filters, int equipmentId, int controlTypeId);
        bool IsInspectionFilterApplied(List<InspectionSettingFilter> inspectionSettingFilters);

        Task<DateTime> CalculateNextInspectionDate(Equipment equipment, InspectionControlType inspectionControlType, DateTime inspectionDate);
        Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist);
        Task UpdateOrderEquipmentRelation(Inspection newObj, bool isDelete = false);
        Task<UserSignature> SyncUserSignature(int userId, string signature);
    }
}
