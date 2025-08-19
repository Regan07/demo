using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IWarehouseOrderSegmentServices
    {
        Task<IEnumerable<WarehouseOrderSegment>> GetAll();
        Task<WarehouseOrderSegment> GetById(int id);
        Task<IEnumerable<WarehouseOrderSegment>> GetActive();
        Task<WarehouseOrderSegment> Add(WarehouseOrderSegment obj);
        Task<WarehouseOrderSegment> Update(WarehouseOrderSegment obj, Dictionary<string, object> parameters);
        Task<bool> Delete(WarehouseOrderSegment obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
