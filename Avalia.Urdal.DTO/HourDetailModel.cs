using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class HourDetailModel
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int? Order_Id { get; set; }
        // public int? Activity_Id { get; set; }
        public int? User_Id { get; set; }
        public int? Work_Id { get; set; }
        public string State { get; set; }
        public string Comments { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Amount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Break_Hr { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public string Not_Approved_Comment { get; set; }
        public int? Parent_Id { get; set; }
        public int? ExternalSystem_Id { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public string OrderAddress { get; set; }
        public int Order_CustomerId { get; set; }
        public int? Order_Status { get; set; }
        public int? OrderStatus { get; set; }
        public bool? OrderStatus_IsLocked { get; set; }
        public int? ProjectLead_Id { get; set; }
        public string OrderDescription { get; set; }
        public string WorkTypeName { get; set; }
        public string WorkTypeNumber { get; set; }
        public bool? IsOvertime { get; set; }
        //  public string ActivityName { get; set; }
        public string EmployeeName { get; set; }
        public string Emp_Role { get; set; }
        public int? AbsenceType_Id { get; set; }
        public string AbsenceTypeName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? To_Invoice { get; set; }
        public int? Invoice_Id { get; set; }
        public string CustomerName { get; set; }
        public int? CustomerId { get; set; }
        public int? InvoiceSetBy { get; set; }
        public DateTime? InvoiceSetAt { get; set; }
        public string InvoiceSetByName { get; set; }
        public string InvoiceSetByInitial { get; set; }
        public string CreatedByInitial { get; set; }
        public string UpdatedByInitial { get; set; }
        public int? CreatedBy { get; set; }
        public int? Updated_By { get; set; }
        public string UpdatedByName { get; set; }
        public string ApprovedByName { get; set; }
        public DateTime? Approved_At { get; set; }
        public string Salary_Hours_State { get; set; }
        public bool? IsAddedToOverview { get; set; }
        public string HourAdditions { get; set; }
        public bool? AddToFixedPriceRow { get; set; }

        // Order Project
        public string OrderProjectNumber { get; set; }
        public string OrderProjectName { get; set; }
        public int? OrderProjectId { get; set; }
        public bool OrderHasIncompleteChecklists { get; set; }
        public bool? StoppedBySystem { get; set; }

    }
}
