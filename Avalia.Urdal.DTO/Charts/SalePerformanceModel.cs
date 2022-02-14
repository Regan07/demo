namespace Avalia.Urdal.DTO.Charts
{
    public class SalePerformanceModel
    {
        public int Product_Id { get; set; }
        public decimal Sale { get; set; }
        public string Name { get; set; }
        public int InvoiceMonth { get; set; }
    }
}
