using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO.Project
{
    public class ProjectsBudgetDashboardOverviewModel
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? NewSales { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RestFromLastYear { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ExpectedCoveragePercent { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? ExpectedCoverage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter1 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter2 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter3 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter4 { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Turnover { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalCoverage { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? RestSales { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter1_Difference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter2_Difference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter3_Difference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Quarter4_Difference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalDifference { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalTurnover { get; set; }
        public List<QuarterObject> InvoiceResultByQuarter { get; set; }
        public List<QuarterObject> CostResultByQuarter { get; set; }
        public List<QuarterObject> HourCostResultByQuarter { get; set; }
    }
    public class QuarterObject
    {
        public int Quarter { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? QuarterTotalValue { get; set; }
    }
}
