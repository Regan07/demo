using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class ProductionOrderProductReportResultView
    {
        public List<ProductionOrderProductReportResult> OrderProducts { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_UsedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Db { get; set; }
    }

    public class ProductsToBeSoldReportModelPerSalesOrder
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public Dictionary<int, decimal> CountInProducts { get; set; }
    }

    public class ProductToBeSoldReportModel
    {
        public string ProductName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sum { get; set; }
        public Dictionary<string, decimal> CountInOrders { get; set; }
    }
}
