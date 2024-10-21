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

        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id);
        Task<IEnumerable<EquipmentInspectionDetailViewModel>> ReadEquipmentInspectionDetails(int equipmentId);
        Task<DateTime> CalculateNextInspectionDate(Equipment equipment, InspectionControlType inspectionControlType, DateTime inspectionDate);
        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders);
        Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist);
    }
}
