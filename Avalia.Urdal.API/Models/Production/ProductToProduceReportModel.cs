using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ProductToProduceReportModel
    {
        public string ProductName { get; set; }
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
