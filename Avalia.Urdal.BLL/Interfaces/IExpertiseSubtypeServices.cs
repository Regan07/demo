using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IExpertiseSubtypeServices
    {
        Task<ExpertiseSubtype> GetById(int id);
        Task<IEnumerable<ExpertiseSubtype>> GetAll();
        Task<IEnumerable<ExpertiseSubtype>> GetActive(MultipleIntIds ids);
        Task<ExpertiseSubtype> Add(ExpertiseSubtype obj);
        Task<ExpertiseSubtype> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<ExpertiseSubtype> Update(ExpertiseSubtype obj);
        Task<ExpertiseSubtype> Update(ExpertiseSubtype obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(ExpertiseSubtype obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
