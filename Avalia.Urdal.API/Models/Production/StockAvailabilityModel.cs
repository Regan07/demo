namespace Avalia.Urdal.API.Models.Production
{
    public class StockAvailabilityModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public string Unit { get; set; }
        public decimal RequiredQty { get; set; }
        public decimal AvailableQty { get; set; }
    }
}
