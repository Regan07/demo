using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ExpensesReportRequest
    {
        public List<int> Employees { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> Projects { get; set; }
        public int? Order_Id { get; set; }
        public int? ExpensePaymentTypeId { get; set; }
        public int? SaleAccountId { get; set; }
    }

    public class ExpensesReportResult
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public int Project_Id { get; set; }
        public string Project_Name { get; set; }
        public int Order_Id { get; set; }
        public string Order_Name { get; set; }
        public decimal TotalPrice { get; set; }
        public int CreatedBy { get; set; }
        public string CreatedBy_Name { get; set; }
        public string PaidWith { get; set; }
        public int ExpensePaymentTypeId { get; set; }
        public string ExpensePaymentType_Name { get; set; }
        public string ReceiptLink { get; set; }
        public string Sharepoint_ReceiptName { get; set; }
        public DateTime? Date { get; set; }
    }
}
