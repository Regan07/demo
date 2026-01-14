using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IFieldOfExpertiseServices
    {
        Task<FieldOfExpertise> GetById(int id);
        Task<IEnumerable<FieldOfExpertise>> GetAll();
        Task<IEnumerable<FieldOfExpertise>> GetActive(MultipleIntIds ids);
        Task<FieldOfExpertise> Add(FieldOfExpertise obj);
        Task<FieldOfExpertise> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<FieldOfExpertise> Update(FieldOfExpertise obj);
        Task<FieldOfExpertise> Update(FieldOfExpertise obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(FieldOfExpertise obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
