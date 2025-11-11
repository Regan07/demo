using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IWarehouseOrderTypeServices
    {
        Task<IEnumerable<WarehouseOrderType>> GetAll();
        Task<WarehouseOrderType> GetById(int id);
        Task<IEnumerable<WarehouseOrderType>> GetActive();
        Task<WarehouseOrderType> Add(WarehouseOrderType obj);
        Task<WarehouseOrderType> Update(WarehouseOrderType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(WarehouseOrderType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
