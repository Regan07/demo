using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface IServiceContractServices
    {
        Task<List<Equipment>> GetExistingEquipments(int? customerId, int? buildingId);
        Task<bool> relateExistingEquipmentToServiceContract(int id);
        Task<bool> relateSelectedEquipmentToServiceContract(ServiceContractRelateEquipmentRequest request);
    }
}
