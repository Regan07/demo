using System;
using System.Collections.Generic;
using System.Text;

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
        public float? Amount { get; set; }
        public float? Break_Hr { get; set; }
        public DateTime? Created_At { get; set; }
        public  DateTime? Updated_At { get; set; }
        public string Not_Approved_Comment { get; set; }
        public int? Parent_Id { get; set; }
        public int? ExternalSystem_Id { get; set; }
        public string OrderNumber { get; set; }
        public string OrderDescription { get; set; }
        public string WorkTypeName { get; set; }
        public string WorkTypeNumber { get; set; }
        public bool? IsOvertime { get; set; }
        //  public string ActivityName { get; set; }
        public string EmployeeName { get; set; }
        public int? AbsenceType_Id { get; set; }
        public string AbsenceTypeName { get; set; }
        public float? To_Invoice { get; set; }
        public int? Invoice_Id { get; set; }
        public string CustomerName { get; set; }
        public int? CustomerId { get; set; }
    }
}
