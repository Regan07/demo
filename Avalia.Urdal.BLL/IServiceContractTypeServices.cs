using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface IServiceContractTypeServices
    {
        Task<List<ServiceContractType>> GetAll();
        Task<ServiceContractType> GetById(int id);
        Task<List<ServiceContractType>> GetActive();
        Task<ServiceContractType> Add(ServiceContractType obj);
        Task<ServiceContractType> Update(ServiceContractType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(ServiceContractType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
