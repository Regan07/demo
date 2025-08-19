using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IMeasureStatusListServices
    {
        Task<MeasureStatusList> GetById(int id);
        Task<IEnumerable<MeasureStatusList>> GetAll();
        Task<IEnumerable<MeasureStatusList>> GetActive(MultipleIntIds ids);
        Task<MeasureStatusList> Add(MeasureStatusList obj);
        Task<MeasureStatusList> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<MeasureStatusList> Update(MeasureStatusList obj);
        Task<MeasureStatusList> Update(MeasureStatusList obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(MeasureStatusList obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
