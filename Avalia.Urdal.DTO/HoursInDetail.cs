using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class HoursInDetail
    {
        public int Id { get; set; }
        public string Type { get; set; }
        public int? StartDateWeekNr { get; set; }
        public int? ProjectId { get; set; }
        public string ProjectNumber { get; set; }
        public int? Order_Id { get; set; }
        public int? OrderTypeId { get; set; }
        public DateTime? OrderDate { get; set; }
        public int? AbsenceType_Id { get; set; }
        public int? Work_Id { get; set; }
        public int? User_Id { get; set; }
        public string State { get; set; }
        public string Comments { get; set; }
        public DateTime? Start_Date { get; set; }
        public DateTime? End_Date { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Amount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Break_Hr { get; set; }
        public string Location { get; set; }
        public DateTime? Created_At { get; set; }
        public DateTime? Updated_At { get; set; }
        public int? Report_Id { get; set; }
        public string Not_Approved_Comment { get; set; }
        public int? Parent_Id { get; set; }
        public int? ExternalSystem_Id { get; set; }
        public string OrderNumber { get; set; }
        public string OrderDescription { get; set; }
        public int? OrderStatus { get; set; }
        public bool? OrderStatus_IsLocked { get; set; }
        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public int? Status { get; set; }
        public string OrderName { get; set; }
        public string WorkTypeName { get; set; }
        public bool? WorkTypeExcludeFromTimeBank { get; set; }
        public string WorkType_Ext_Salary_Code { get; set; }
        public string WorkTypeNumber { get; set; }
        public bool? IsOvertime { get; set; }
        public string EmployeeName { get; set; }
        public string Employee_Number { get; set; }
        public string Employee_DepartmentId { get; set; }
        public string Employee_Department_Name { get; set; }
        public string Employee_Department_Number { get; set; }
        public string AbsenceTypeName { get; set; }
        public string AbsenceType_Ext_Salary_Code { get; set; }
        public string State_Name { get; set; }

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
        public string HourAdditions { get; set; }

        public string Order_Department_Name { get; set; }
        public string Order_Department_Number { get; set;}
        public string Employee_FieldOfExpertise_Name { get; set; }
    }
}
