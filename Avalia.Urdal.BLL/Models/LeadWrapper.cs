using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class LeadWrapper
    {
    }

    public class LeadHistoryWrapper : LeadHistory
    {
        public string CreatedByName { get; set; }
        public string OldStatusName { get; set; }
        public string NewStatusName { get; set; }
    }

    public class AddHistoryForLead
    {
        public int LeadId { get; set; }
        public string Type { get; set; }
        public string Comments { get; set; }
        public string Content { get; set; }
        public int? MailSentId { get; set; }
    }

    public class LeadImport : Lead
    {
        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactEmail { get; set; }
        public string ContactPhone { get; set; }

        public string ResponsibleName { get; set; }
        public string SecondaryResponsibleName { get; set; }
        public string Secondary_Status_Name { get; set; }
    }
}
