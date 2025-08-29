using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Interfaces
{
    public interface IRentalTypeServices
    {
        Task<RentalType> GetById(int id);
        Task<IEnumerable<RentalType>> GetAll();
        Task<IEnumerable<RentalType>> GetActive(MultipleIntIds ids);
        Task<RentalType> Add(RentalType obj);
        Task<RentalType> Update(int id, [FromBody] Dictionary<string, object> parameters);
        Task<RentalType> Update(RentalType obj);
        Task<RentalType> Update(RentalType obj, [FromBody] Dictionary<string, object> parameters);
        Task<ActionResult<bool>> Delete(int id);
        Task<ActionResult<bool>> Delete(RentalType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
