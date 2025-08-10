using Avalia.Urdal.DAL.Models;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketHistoryService
    {
        Task<TicketHistory> SaveTimelinesForTickets(Ticket oldTicket, Ticket newTicket);
        Task<bool> DeleteAllTicketHistories(int ticketId);
    }
}
