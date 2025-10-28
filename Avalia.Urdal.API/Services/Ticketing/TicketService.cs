using Avalia.Urdal.API.Services.HangfireJobs.Ticketing.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.API.Services.Ticketing.Interfaces;
using Avalia.Urdal.BLL.Models.Ticketing;
using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Services.Ticketing
{
    public class TicketService : ITicketService
    {
        private readonly IAuthServices _authServices;
        private readonly ITicketHangfireServices _ticketHangfireServices;

        // For Send Auto Reply
        private static readonly Dictionary<int, HangfireIdWithTimestamp> listOfTicketsStoredJobsForStatus = new Dictionary<int, HangfireIdWithTimestamp>();

        // For Notify on ticket status change
        private static readonly Dictionary<int, HangfireIdWithTimestamp> listForStatusChangeNotificationJob = new Dictionary<int, HangfireIdWithTimestamp>();

        // For Notify on ticket assigned to change
        private static readonly Dictionary<int, HangfireIdWithTimestamp> listForAssigneeChangeNotificationJob = new Dictionary<int, HangfireIdWithTimestamp>();

        private static readonly Dictionary<int, HangfireIdWithTimestamp> listForTicketMentionNotificationJob = new Dictionary<int, HangfireIdWithTimestamp>();

        private readonly string _dbName;

        public TicketService(
            IAuthServices authServices,
            ITicketHangfireServices ticketHangfireServices)
        {
            _authServices = authServices;
            _dbName = _authServices.GetDbName();

            _ticketHangfireServices = ticketHangfireServices;
        }

        public void TicketStatusChangeAutoReply(Ticket ticket, int oldTicketStatus, List<string> toAddresses, string mailSubject)
        {
            if (listOfTicketsStoredJobsForStatus != null && listOfTicketsStoredJobsForStatus.Count > 0 && listOfTicketsStoredJobsForStatus.ContainsKey(ticket.Id) && !string.IsNullOrEmpty(listOfTicketsStoredJobsForStatus[ticket.Id].HangfireJobId))
            {
                Hangfire.BackgroundJob.Delete(listOfTicketsStoredJobsForStatus[ticket.Id].HangfireJobId);
                listOfTicketsStoredJobsForStatus.Remove(ticket.Id);
            }
            listOfTicketsStoredJobsForStatus[ticket.Id] = new HangfireIdWithTimestamp();
            listOfTicketsStoredJobsForStatus[ticket.Id].ScheduledAt = DateTime.Now;
            listOfTicketsStoredJobsForStatus[ticket.Id].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _ticketHangfireServices.TicketStatusChangeAutoReply(_dbName, ticket, oldTicketStatus, toAddresses, mailSubject), TimeSpan.FromMinutes(3));
        }

        public void NotifyOnTicketStatusChange(Ticket ticket, int oldTicketStatus, TicketsNotifyTo toAddresses, string mailSubject)
        {
            if (listForStatusChangeNotificationJob != null && listForStatusChangeNotificationJob.Count > 0 && listForStatusChangeNotificationJob.ContainsKey(ticket.Id) && !string.IsNullOrEmpty(listForStatusChangeNotificationJob[ticket.Id].HangfireJobId))
            {
                Hangfire.BackgroundJob.Delete(listForStatusChangeNotificationJob[ticket.Id].HangfireJobId);
                listForStatusChangeNotificationJob.Remove(ticket.Id);
            }
            listForStatusChangeNotificationJob[ticket.Id] = new HangfireIdWithTimestamp();
            listForStatusChangeNotificationJob[ticket.Id].ScheduledAt = DateTime.Now;
            var currentUserId = _authServices.GetUserId();
            listForStatusChangeNotificationJob[ticket.Id].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _ticketHangfireServices.NotifyOnTicketStatusChange(_dbName, ticket, oldTicketStatus, toAddresses, mailSubject, currentUserId), TimeSpan.FromMinutes(3));
        }

        public void NotifyOnTicketAssigneeChange(Ticket ticket, int oldAssignedTo, TicketsNotifyTo toAddresses, string mailSubject)
        {
            if (listForAssigneeChangeNotificationJob != null && listForAssigneeChangeNotificationJob.Count > 0 && listForAssigneeChangeNotificationJob.ContainsKey(ticket.Id) && !string.IsNullOrEmpty(listForAssigneeChangeNotificationJob[ticket.Id].HangfireJobId))
            {
                Hangfire.BackgroundJob.Delete(listForAssigneeChangeNotificationJob[ticket.Id].HangfireJobId);
                listForAssigneeChangeNotificationJob.Remove(ticket.Id);
            }
            listForAssigneeChangeNotificationJob[ticket.Id] = new HangfireIdWithTimestamp();
            listForAssigneeChangeNotificationJob[ticket.Id].ScheduledAt = DateTime.Now;
            listForAssigneeChangeNotificationJob[ticket.Id].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _ticketHangfireServices.NotifyOnTicketAssigneeChange(_dbName, ticket, oldAssignedTo, toAddresses, mailSubject), TimeSpan.FromMinutes(3));
        }

        public void NotifyOnTicketCommentsMentioned(Ticket ticket, List<string> toAddresses, string mailSubject, int currentuserid)
        {
            if (listForTicketMentionNotificationJob != null && listForTicketMentionNotificationJob.Count > 0 && listForTicketMentionNotificationJob.ContainsKey(ticket.Id))
            {
                Hangfire.BackgroundJob.Delete(listForTicketMentionNotificationJob[ticket.Id].HangfireJobId);
                listForTicketMentionNotificationJob.Remove(ticket.Id);
            }
            listForTicketMentionNotificationJob[ticket.Id] = new HangfireIdWithTimestamp();
            listForTicketMentionNotificationJob[ticket.Id].ScheduledAt = DateTime.Now;
            listForTicketMentionNotificationJob[ticket.Id].HangfireJobId = Hangfire.BackgroundJob.Schedule(() => _ticketHangfireServices.NotifyOnTicketCommentsMentioned(_dbName, ticket, toAddresses, mailSubject, currentuserid), TimeSpan.FromMinutes(1));
        }
    }
}
