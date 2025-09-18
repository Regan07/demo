using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface ILeadStatusServices
    {
        Task<LeadStatus> GetById(int id);
        Task<IEnumerable<LeadStatus>> GetAll();
        Task<IEnumerable<LeadStatus>> GetActive(MultipleIntIds ids);
        Task<LeadStatus> Add(LeadStatus obj);
        Task<LeadStatus> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<LeadStatus> Update(LeadStatus obj);
        Task<LeadStatus> Update(LeadStatus obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(LeadStatus obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
