using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface ITimeRangeServices
    {
        Task<IEnumerable<TimeRange>> GetAll();
        Task<TimeRange> GetById(int id);
        Task<IEnumerable<TimeRange>> GetActive();
        Task<TimeRange> Add(TimeRange obj);
        Task<TimeRange> Update(TimeRange obj, Dictionary<string, object> parameters);
        Task<bool> Delete(TimeRange obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
