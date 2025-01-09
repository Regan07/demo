using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class TurnOverReportWrapper
    {
    }


    public class TurnoverRequestModel
    {
        public int? CustomerId { get; set; }
        public int? CustomerGroupId { get; set; }
        public int? Industry { get; set; }
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public bool GroupByYear { get; set; }
        public bool GroupByMonth { get; set; }
        public bool GroupByCustomer { get; set; }
    }


    public class TurnoverResultModel
    {
        public DateTime Start { get; set; }
        public DateTime End { get; set; }
        public decimal BasicTurnover { get; set; }
        public decimal BasicTurnoverWithoutVat { get; set; }
        public decimal TotalTurnover { get; set; }
        public decimal TotalVat { get; set; }
        public decimal TotalCost { get; set; }
        public decimal AverageDG { get; set; }
        public List<InvoiceTurnoverModel> InvoiceRecords { get; set; }
    }

    public class InvoiceTurnoverModel
    {
        public int? Number { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string CustomerGroupName { get; set; }
        public string Industry { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public string Currency { get; set; }
        public decimal SumExVat { get; set; }
        public decimal SumExVatNOK { get; set; }
        public decimal Vat { get; set; }
        public decimal VatRef { get; set; }
        public decimal Total { get; set; }
        public decimal RoundDown { get; set; }
        public int InvoiceType { get; set; }
        public decimal DG { get; set; }
        public decimal TotalDBNOK { get; set; }
        public decimal TotalCostNOK { get; set; }
        public decimal TotalDB { get; set; }
    }

    public class TurnOverReportPerYearForDashboard
    {
        public int Year { get; set; }
        public decimal TurnOver { get; set; }
        public decimal TotalCost { get; set; }
        public decimal AverageDG { get; set; }
        public List<decimal> ResultsPerMonth { get; set; }//list of valuse per month, should always be 12 in the array - 0-Jan, 1-Feb, 2-March, ......
    }

    public class TurnOverReportPerCustomer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public decimal Total { get; set; }
        public List<decimal> ResultsPerMonth { get; set; }//list of valuse per month, should always be 12 in the array - 0-Jan, 1-Feb, 2-March, ......
    }

    public class TurnOverReportPerYearForCustomerGrouping
    {
        public int Year { get; set; }
        public decimal TurnOver { get; set; }
        public decimal TotalCost { get; set; }
        public decimal AverageDG { get; set; }

        public List<TurnOverReportPerCustomer> ResultsPerCustomer { get; set; }
    }

    public class TurnOverReportModelForReports : TurnoverResultModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
    }

    public class InvoiceConvertModel
    {
        public string Currency { get; set; }
        public decimal Total_Sum { get; set; }
        public decimal Grand_Total { get; set; }
        public decimal TotalCostNOK { get; set; }
        public decimal TotalDBNOK { get; set; }
        public decimal TotalDB { get; set; }
    }
}
