using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IShiftSettingServices
    {
        Task<IEnumerable<ShiftSetting>> GetAll();
        Task<ShiftSetting> GetById(int id);
        Task<IEnumerable<ShiftSetting>> GetActive();
        Task<ShiftSetting> Add(ShiftSetting obj);
        Task<ShiftSetting> Update(ShiftSetting obj, Dictionary<string, object> parameters);
        Task<bool> Delete(ShiftSetting obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
