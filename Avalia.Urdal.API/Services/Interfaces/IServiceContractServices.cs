using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public interface IServiceContractServices
    {
        Task<List<Equipment>> GetExistingEquipments(int? customerId, int? buildingId);
        Task<bool> relateExistingEquipmentToServiceContract(int id);
        Task<bool> relateSelectedEquipmentToServiceContract(ServiceContractRelateEquipmentRequest request);
        Task<bool> deleteRelatedEquipment(ServiceContractDeleteEquipmentRequest request);
        Task<bool> recalculatePriceIndexAndPercentage(ServiceContractRecalculateRequest request);
        Task<bool> addHistoryForEarningOrDiscount(ServiceContractEarningAndDiscount obj, ServiceContractEarningAndDiscount beforeObj, string action);
        Task<bool> addHistoryForFixedPriceAgreement(ServiceContractFixedPriceAgreement obj, ServiceContractFixedPriceAgreement beforeObj, string action);
        Task<bool> addHistoryForHourPricing(ServiceContractHourPricing obj, ServiceContractHourPricing beforeObj, string action);
        Task<ServiceContract> cloneServiceContract(int id);
        Task<bool> UpdateFacilityRelatedModule(int id);

        Task<int> GetNextServiceContractNumber();
        Task<DynamicParameters> ConstructPaginationParams(ServiceContractPaginationRequest paginationRequest);

        Task<string> ExportAsXlsx(IEnumerable<ServiceContractPaginationModel> serviceContracts);

        Task<List<ServiceContractHistory>> GetServiceContractHisory(int id);

        Task<bool> CreateOrderFromServiceContracts(ServiceContractCreateOrderRequest request);
    }
}
