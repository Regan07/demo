using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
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
        public virtual int? Building_Id { get; set; }
        public virtual string Number { get; set; }
        public virtual string Machine { get; set; }
        public virtual int? CategoryId { get; set; }
        public virtual int? Type_Id { get; set; }
        public virtual int? Fabricate_Id { get; set; }
        public virtual int? Model_Id { get; set; }
        public virtual int? Year { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public virtual decimal? HourMeter { get; set; }
        public virtual string Location { get; set; }
        public virtual int? Daily_Checklist_Id { get; set; }
        public virtual string Swl { get; set; }
        public virtual bool? DeactivateNotification { get; set; }
        public virtual string Unit_Placement { get; set; }
        public virtual string Info { get; set; }
        public virtual string Comment { get; set; }
        public virtual int? ChecklistId { get; set; }
        public virtual int? ControlTypeId { get; set; }
        public virtual int? ServiceInterval { get; set; }
    }

    public class BulkUpdateOnProperty
    {
        public List<int> RecordIds { get; set; }
        public string PropertyKey { get; set; }
        public int PropertyIntValue { get; set; }
    }
}
