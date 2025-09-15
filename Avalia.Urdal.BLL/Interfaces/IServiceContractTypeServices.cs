using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IServiceContractTypeServices
    {
        Task<ServiceContractType> GetById(int id);
        Task<IEnumerable<ServiceContractType>> GetAll();
        Task<IEnumerable<ServiceContractType>> GetActive();
        Task<ServiceContractType> Add(ServiceContractType obj);
        Task<ServiceContractType> Update(ServiceContractType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(ServiceContractType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
