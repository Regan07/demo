using Avalia.Urdal.API.Models;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Interfaces
{
    public interface IInspectionServices
    {
        Task<SharePointIdAndAzurePath> UploadInspectionHistoryPdfToDMS(Inspection inspection, string fileName);

        Task<List<Inspection>> CreateInspectionsFromEquipment(List<int> equipment_ids, int order_id);

        Task CreateDefaultChecklists(Inspection inspection);

        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders);
        Task AddProductsToOverviewWhenChecklistCompleted(Inspection inspectionObj, InspectionChecklist inspectionChecklist);

        Task UpdateOrderEquipmentRelation(Inspection newObj, bool isDelete = false);
    }
}
