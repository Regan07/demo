using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketPriorityService
    {
        Task<TicketPriority> GetSingle(int id);
        Task<List<TicketPriority>> GetMultiple();
        Task<TicketPriority> Add(TicketPriority obj);
        Task<TicketPriority> Update(int id, Dictionary<string, object> parameters);
        Task<bool> Delete(int id);
        Task<bool> DeleteMultipleObjects(MultipleIds ids);
        Task<List<TicketPriority>> GetActive();

    }
}
