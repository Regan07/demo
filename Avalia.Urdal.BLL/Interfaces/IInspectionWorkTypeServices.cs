using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IInspectionWorkTypeServices
    {
        Task<InspectionWorkType> GetById(int id);
        Task<IEnumerable<InspectionWorkType>> GetAll();
        Task<IEnumerable<InspectionWorkType>> GetActive(MultipleIntIds ids);
        Task<InspectionWorkType> Add(InspectionWorkType obj);
        Task<InspectionWorkType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InspectionWorkType> Update(InspectionWorkType obj);
        Task<InspectionWorkType> Update(InspectionWorkType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InspectionWorkType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
        Task<int> GetTotalCount();
    }
}
