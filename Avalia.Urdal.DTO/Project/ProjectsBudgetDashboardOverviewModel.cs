using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Project
{
    public class ProjectsBudgetDashboardOverviewModel
    {
        public decimal? NewSales { get; set; }
        public decimal? RestFromLastYear { get; set; }
        public decimal? ExpectedCoveragePercent { get; set; }
        public decimal? ExpectedCoverage { get; set; }
        public decimal? Quarter1 { get; set; }
        public decimal? Quarter2 { get; set; }
        public decimal? Quarter3 { get; set; }
        public decimal? Quarter4 { get; set; }
        public decimal? Turnover { get; set; }
        public decimal? TotalCoverage { get; set; }
        public decimal? RestSales { get; set; }
        public decimal? Quarter1_Difference { get; set; }
        public decimal? Quarter2_Difference { get; set; }
        public decimal? Quarter3_Difference { get; set; }
        public decimal? Quarter4_Difference { get; set; }
        public decimal? TotalDifference { get; set; }
        public decimal? TotalExVat { get; set; }
        public decimal? TotalTurnover { get; set; }
        public List<QuarterObject> InvoiceResultByQuarter { get; set; }
        public List<QuarterObject> CostResultByQuarter { get; set; }
        public List<QuarterObject> HourCostResultByQuarter { get; set; }
    }
    public class QuarterObject
    {
        public int Quarter { get; set; }
        public decimal? QuarterTotalValue { get; set; }
    }
}
