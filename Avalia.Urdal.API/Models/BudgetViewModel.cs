using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class BudgetViewModel : Budget
    {
        public decimal Quarter1_TotalInvoiceExVat { get; set; }
        public decimal Quarter2_TotalInvoiceExVat { get; set; }
        public decimal Quarter3_TotalInvoiceExVat { get; set; }
        public decimal Quarter4_TotalInvoiceExVat { get; set; }
        public string UpdatedBy_Username { get; set; }
        public decimal Quarter1_TotalCost { get; set; }
        public decimal Quarter2_TotalCost { get; set; }
        public decimal Quarter3_TotalCost { get; set; }
        public decimal Quarter4_TotalCost { get; set; }
        public decimal Quarter1_TotalSaleBalance { get; set; }
        public decimal Quarter2_TotalSaleBalance { get; set; }
        public decimal Quarter3_TotalSaleBalance { get; set; }
        public decimal Quarter4_TotalSaleBalance { get; set; }
        public List<int> ProjectIds { get; set; }
    }
    public class BudgetViewModelWithAndProjectName : BudgetViewModel
    {
        public string ProjectNumberWithName { get; set; }
    }
    public class BudgetReportFilter
    {
        // public DateTime? DateFrom { get; set; }
        // public DateTime? DateTill { get; set; }
        public int Year { get; set; }
        public int? ProjectLead_Id { get; set; }
    }

}
