using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces
{
    public interface ITicketHangfireServices
    {
        Task TicketStatusChangeAutoReply(string dbName, Ticket ticket, int oldTicketStatus, List<string> toAddresses, string mailSubject);
        Task NotifyOnTicketStatusChange(string dbName, Ticket ticket, int oldTicketStatus, TicketsNotifyTo toAddresses, string mailSubject, int currentUserId);
        Task NotifyOnTicketAssigneeChange(string dbName, Ticket ticket, int oldAssignedTo, TicketsNotifyTo toAddresses, string mailSubject);
        Task NotifyOnTicketCommentsMentioned(string dbName, Ticket ticket, List<string> toAddresses, string mailSubject, int currentuserid);
        Task CreateGraphWebhookOutlookMail();
    }
}
