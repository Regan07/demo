using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models.Production
{
    public class ProductToProduceReportModel
    {
        public string ProductName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sum { get; set; }
        public Dictionary<string, decimal> CountInOrders { get; set; }
    }

    public class ProductToProduceReportModelPerOrder
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public Dictionary<int, decimal> CountInProducts { get; set; }
    }
}
