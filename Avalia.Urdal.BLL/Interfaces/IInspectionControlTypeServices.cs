using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IInspectionControlTypeServices
    {
        Task<InspectionControlType> GetById(int id);
        Task<IEnumerable<InspectionControlType>> GetAll();
        Task<IEnumerable<InspectionControlType>> GetActive(MultipleIntIds ids);
        Task<InspectionControlType> Add(InspectionControlType obj);
        Task<InspectionControlType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<InspectionControlType> Update(InspectionControlType obj);
        Task<InspectionControlType> Update(InspectionControlType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(InspectionControlType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
        Task<int> GetTotalCount();
    }
}
