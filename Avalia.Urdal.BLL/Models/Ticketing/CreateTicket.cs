using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models.Ticketing
{
    public class CreateTicket : ComposeMail
    {
        public string OutlookConversationId { get; set; }
        public string MailBoxEmail { get; set; }
        public int? AssignedTo { get; set; }
        public int? AssignedTo_Group { get; set; }
        public int? Customer_Id { get; set; }
        public int? Status { get; set; }
        public int? Priority { get; set; }
        public int? Category_Id { get; set; }
        public string Tags { get; set; }
        public int? MailboxId { get; set; }
        public bool? Is_Task { get; set; }

        public int? ParentTaskId { get; set; }
        public bool DeleteParentTask { get; set; }

        public int? ParentTicketId { get; set; }
        public bool DeleteParentTicket { get; set; }
        public string Model { get; set; }
        public Dictionary<string, object> CustomFields { get; set; }
    }
}
