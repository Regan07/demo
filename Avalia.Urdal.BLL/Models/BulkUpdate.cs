using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class BulkUpdate
    {
        public List<int> ids { get; set; }
        public Dictionary<string, object> parameters { get; set; }
    }

    public class LeadBulkUpdate
    {
        public List<int> RecordIds { get; set; }
        public int ResponsibleId { get; set; }
        public int SecondaryResponsibleId { get; set; }
        public int StatusId { get; set; }
        public int SecondaryStatusId { get; set; }
    }

    public class LeadBulkUpdateOnAllMatched
    {
        public BulkUpdateOnProperty LeadBulkUpdate { get; set; }
        public LeadPaginationRequest PaginationRequest { get; set; }
    }

    public class EquipmentBulkUpdate
    {
        public List<int> RecordIds { get; set; }
        public string EditedProperty { get; set; }
        public virtual DateTime? CalculatedNextVisitDate { get; set; }
        public virtual int? Customer_Id { get; set; }
        public virtual bool? IsActive { get; set; }
    }

    public class BulkUpdateOnProperty
    {
        public List<int> RecordIds { get; set; }
        public string PropertyKey { get; set; }
        public int PropertyIntValue { get; set; }
    }
}
