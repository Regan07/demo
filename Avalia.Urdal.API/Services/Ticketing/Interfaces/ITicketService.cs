using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Ticketing.Interfaces
{
    public interface ITicketService
    {
        void TicketStatusChangeAutoReply(Ticket ticket, int oldTicketStatus, List<string> toAddresses, string mailSubject);
        void NotifyOnTicketStatusChange(Ticket ticket, int oldTicketStatus, TicketsNotifyTo toAddresses, string mailSubject);
        void NotifyOnTicketAssigneeChange(Ticket ticket, int oldAssignedTo, TicketsNotifyTo toAddresses, string mailSubject);
        void NotifyOnTicketCommentsMentioned(Ticket ticket, List<string> toAddresses, string mailSubject, int currentuserid);
    }
}
