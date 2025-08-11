using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketStatusService
    {
        Task<TicketStatus> GetSingle(int id);
        Task<List<TicketStatus>> GetMultiple();
        Task<TicketStatus> Add(TicketStatus obj);
        Task<TicketStatus> Update(int id, Dictionary<string, object> parameters);
        Task<bool> Delete(int id);
        Task<bool> DeleteMultipleObjects(MultipleIds ids);
        Task<List<TicketStatus>> GetActive();
    }
}
