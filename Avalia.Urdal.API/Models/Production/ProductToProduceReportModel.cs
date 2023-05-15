using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ProductToProduceReportModel
    {
        public string ProductName { get; set; }
        public float Sum { get; set; }
        public Dictionary<string, float> CountInOrders { get; set; }
    }

    public class ProductToProduceReportModelPerOrder
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public Dictionary<int, float> CountInProducts { get; set; }
    }
}
