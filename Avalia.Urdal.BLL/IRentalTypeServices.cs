using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL
{
    public interface IRentalTypeServices
    {
        Task<List<RentalType>> GetAll();
        Task<RentalType> GetById(int id);
        Task<List<RentalType>> GetActive();
        Task<RentalType> Add(RentalType obj);
        Task<RentalType> Update(RentalType obj, Dictionary<string, object> parameters);
        Task<bool> Delete(RentalType obj);
        Task<bool> DeleteMultiple(MultipleIntIds ids);
    }
}
