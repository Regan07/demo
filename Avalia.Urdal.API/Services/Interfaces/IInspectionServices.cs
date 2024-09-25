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

        Task<List<Inspection>> CreateInspectionsFromEquipment(List<int> equipment_ids, int controltype_id, int orderId = 0);

        Task CreateDefaultChecklists(Inspection inspection, int checklistTemplateId);

        Task<List<Inspection>> CreateInspectionsFromOrder(List<Order> orders, int controltype_id);
    }
}
