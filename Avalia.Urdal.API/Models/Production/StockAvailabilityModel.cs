namespace Avalia.Urdal.API.Models.Production
{
    public class StockAvailabilityModel
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public string Unit { get; set; }
        public float RequiredQty { get; set; }
        public float AvailableQty { get; set; }
    }
}
