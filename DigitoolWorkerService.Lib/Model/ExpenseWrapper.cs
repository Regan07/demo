using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitoolService.Lib.Model
{
    public class ExpenseWrapper
    {

    }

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

    public class ExpensesAttachementSection
    {
        public string HtmlContent { get; set; }
        public List<string> PdfAttachments { get; set; }
    }

    public class ExpensesReportShareModel
    {
        public HtmlContentModel HtmlContentModel { get; set; }
        public ExpensesReportFilter ReportFilter { get; set; }
        public List<int> Ids { get; set; }
    }

    [NotMapped]
    public class ExpensesReportResult : Expense
    {
        public string Project_Name { get; set; }
        public string Order_Name { get; set; }
        public string CreatedBy_Name { get; set; }
        public string ExpensePaymentType_Name { get; set; }
        public string ReceiptLink { get; set; }

        public int SaleAccount_Number { get; set; }
        public string SaleAccount_Name { get; set; }
        public int? SaleAccount_Id { get; set; }
    }



    public class BackgroundJobExpensesAttachementSectionWorkerModel
    {
        public string HtmlContent { get; set; }
        public List<string> PdfAttachments { get; set; }
    }

}
