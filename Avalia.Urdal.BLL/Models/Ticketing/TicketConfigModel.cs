using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class TicketConfigModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public bool DoSync { get; set; }
        public bool IsDefault { get; set; }
        public bool DontSendAutoReply { get; set; }
        public bool DontSendNotification { get; set; }
        public List<string> Accessible_To_Groups { get; set; }
    }

    public class TicketsNotifyTo
    {
        public List<string> Emails { get; set; }
        public List<int> UserIds { get; set; }
    }
    public class HangfireIdWithTimestamp
    {
        public string HangfireJobId { get; set; }
        public DateTime ScheduledAt { get; set; }
    }

    public class TicketHistoryInfo
    {
        public DateTime Date { get; set; }
        public int? OldCustomerId { get; set; }
        public int? CustomerId { get; set; }
        public int? OldStatusId { get; set; }
        public int? StatusId { get; set; }
        public int OldPriorityId { get; set; }
        public int PriorityId { get; set; }
        public int OldAssignedTo { get; set; }
        public int AssignedTo { get; set; }
        public int OldAssignedToGroup { get; set; }
        public int AssignedToGroup { get; set; }
        public int OldCategory { get; set; }
        public int Category { get; set; }
        public string Content { get; set; }
        public int UserId { get; set; }
        public string UserName { get; set; }
    }

    public class TicketHistoryResponce
    {
        public int TicketId { get; set; }
        public List<TicketHistoryResponseObject> Histories { get; set; }
    }


    public class TicketHistoryResponseObject
    {
        public DateTime Date { get; set; }
        public string OldStatusname { get; set; }
        public string OldStatusColor { get; set; }
        public string NewStatusName { get; set; }
        public string NewStatusColor { get; set; }
        public string OldPriorityName { get; set; }
        public string OldPriorityColor { get; set; }
        public string NewPriorityName { get; set; }
        public string NewPriorityColor { get; set; }
        public string OldCategoryName { get; set; }
        public string NewCategoryName { get; set; }
        public string OldCustomerName { get; set; }
        public string NewCustomerName { get; set; }
        public string OldAssignedTo { get; set; }
        public string NewAssignedTo { get; set; }
        public string OldAssignedToGroup { get; set; }
        public string NewAssignedToGroup { get; set; }
        public string Content { get; set; }
        public string UserName { get; set; }
    }

    public class IsNewTicket
    {
        public bool isNewTicket { get; set; }
    }

    public class TenantIdAndUserId
    {
        public int TenantId { get; set; }
        public int UserId { get; set; }
        public string UserEmail { get; set; }
    }

    public class OutlookTenantIdAndMailBox
    {
        public int TenantId { get; set; }
        public string MailBox { get; set; }
    }

    public class ManualSyncModel
    {
        public List<int> mailBoxIds;
        public DateTime fromDate;
    }
}
