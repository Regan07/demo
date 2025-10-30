using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class TicketModelForPagination
    {
        public int Id { get; set; }
        public int? Number { get; set; }
        public string MailId { get; set; }
        public int? MailboxId { get; set; }
        public string MailboxName { get; set; }
        public string MailboxAddress { get; set; }
        public string Subject { get; set; }
        public string MailFrom { get; set; }
        public int? AssignedTo { get; set; }
        public string AssignedToName { get; set; }
        public int? CustomerId { get; set; }
        public string CustomerName { get; set; }
        public int? AssignedTo_Group { get; set; }
        public string AssignedTo_Group_Name { get; set; }
        // public string Account_Id { get; set; }
        // public string Account_Name { get; set; }

        public string Account_Type { get; set; }
        public string Project_Number { get; set; }
        public string Project_Name { get; set; }
        public int? Status { get; set; }
        public int? Category_Id { get; set; }
        public string StatusName { get; set; }
        public string CategoryName { get; set; }
        public string StatusColor { get; set; }
        public int? Priority { get; set; }
        public string PriorityName { get; set; }
        public string PriorityColor { get; set; }
        public string Tags { get; set; }
        public string BodyPreview { get; set; }
        public string From { get; set; }

        public string MailBody { get; set; }
        public string MailBoxEmail { get; set; }
        public bool HasAttachments { get; set; }

        public string OutlookConversationId { get; set; }
        public string To { get; set; }

        public DateTime Created_At { get; set; }

        public DateTime? LastRepliedOn { get; set; }

        public DateTime? Modified_At { get; set; }

        public string ModifiedBy { get; set; }
        public string ModifiedByName { get; set; }
        public bool? HasUnread { get; set; }
        public bool? LastMailFromCustomer { get; set; }
        public int? TotalMailCount { get; set; }

        public bool? Is_Task { get; set; }
        public int? TotalCommentsCount { get; set; }
        public int? AttachmentsCount { get; set; }
        public int? TotalTicketsCount { get; set; }
    }
}
