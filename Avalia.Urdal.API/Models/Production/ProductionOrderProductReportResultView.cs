using System.Collections.Generic;

namespace Avalia.Urdal.API.Models.Production
{
    public class ProductionOrderProductReportResultView
    {
        public List<ProductionOrderProductReportResult> OrderProducts { get; set; }
        public float Total_UsedQty { get; set; }
        public float? Total_Cost { get; set; }
        public float? Total_Sale_Price { get; set; }
        public float? Total_Db { get; set; }
    }

    public class ProductsToBeSoldReportModelPerSalesOrder
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public Dictionary<int, float> CountInProducts { get; set; }
    }

    public class ProductToBeSoldReportModel
    {
        public string ProductName { get; set; }
        public float Sum { get; set; }
        public Dictionary<string, float> CountInOrders { get; set; }
    }
}
