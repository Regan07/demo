using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class BudgetViewModel : Budget
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter1_TotalInvoiceExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter2_TotalInvoiceExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter3_TotalInvoiceExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter4_TotalInvoiceExVat { get; set; }
        public string UpdatedBy_Username { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter1_TotalCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter2_TotalCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter3_TotalCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter4_TotalCost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter1_TotalSaleBalance { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter2_TotalSaleBalance { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter3_TotalSaleBalance { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quarter4_TotalSaleBalance { get; set; }

        public List<int> ProjectIds { get; set; }
    }
    public class BudgetViewModelWithAndProjectName : BudgetViewModel
    {
        public string ProjectNumberWithName { get; set; }
        public string ProjectLeaderName { get; set; }
    }
    public class BudgetReportFilter
    {
        // public DateTime? DateFrom { get; set; }
        // public DateTime? DateTill { get; set; }
        public int Year { get; set; }
        public int? ProjectLead_Id { get; set; }
    }

}
