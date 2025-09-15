using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IMaterialSettingServices
    {
        Task<MaterialSetting> GetById(int id);
        Task<IEnumerable<MaterialSetting>> GetAll();
        Task<IEnumerable<MaterialSetting>> GetActive(MultipleIntIds ids);
        Task<MaterialSetting> Add(MaterialSetting obj);
        Task<MaterialSetting> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<MaterialSetting> Update(MaterialSetting obj);
        Task<MaterialSetting> Update(MaterialSetting obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(MaterialSetting obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
