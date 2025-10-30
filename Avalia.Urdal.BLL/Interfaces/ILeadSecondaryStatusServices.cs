using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface ILeadSecondaryStatusServices
    {
        Task<LeadSecondaryStatus> GetById(int id);
        Task<IEnumerable<LeadSecondaryStatus>> GetAll();
        Task<IEnumerable<LeadSecondaryStatus>> GetActive(MultipleIntIds ids);
        Task<LeadSecondaryStatus> Add(LeadSecondaryStatus obj);
        Task<LeadSecondaryStatus> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<LeadSecondaryStatus> Update(LeadSecondaryStatus obj);
        Task<LeadSecondaryStatus> Update(LeadSecondaryStatus obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(LeadSecondaryStatus obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
