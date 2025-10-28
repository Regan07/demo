using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketCategoriesService
    {
        Task<TicketCategory> GetSingle(int id);
        Task<List<TicketCategory>> GetMultiple();
        Task<TicketCategory> Add(TicketCategory obj);
        Task<TicketCategory> Update(int id, Dictionary<string, object> parameters);
        Task<bool> Delete(int id);
        Task<bool> DeleteMultipleObjects(MultipleIds ids);
        Task<List<TicketCategory>> GetActive();
    }
}
