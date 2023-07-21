using Avalia.Urdal.DAL.Models;

namespace Avalia.Urdal.API.Models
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
}
