using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class ExpensesReportFilter
    {
        public List<int> Employees { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public List<int> Projects { get; set; }
        public int? Order_Id { get; set; }
        public int? ExpensePaymentTypeId { get; set; }
        public int? SaleAccountId { get; set; }
    }

    public class ExpensesReportShareModel
    {
        public HtmlContentModel HtmlContentModel { get; set; }
        public ExpensesReportFilter ReportFilter { get; set; }
    }

    public class ExpensesReportResult : Expense
    {
        public string Project_Name { get; set; }
        public string Order_Name { get; set; }
        public string CreatedBy_Name { get; set; }
        public string ExpensePaymentType_Name { get; set; }
        public string SaleAccount_Name { get; set; }
        public int? SaleAccount_Id { get; set; }
        public string ReceiptLink { get; set; }
    }


}
