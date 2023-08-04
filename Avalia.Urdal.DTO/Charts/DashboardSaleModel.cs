namespace Avalia.Urdal.DTO.Charts
{
    public class DashboardSaleModel
    {
        public decimal TotalValue { get; set; }
        public string RecordType { get; set; }
    }
    public class DashboardSaleData
    {
        public decimal ThisMonthSale { get; set; }
        public decimal ThisYearSale { get; set; }
        public decimal TotalOfferValue { get; set; }
    }
}
