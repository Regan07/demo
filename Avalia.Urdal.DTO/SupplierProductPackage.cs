namespace Avalia.Urdal.DTO
{
    public class SupplierProductPackage
    {
        public int ProductId { get; set; }
        public int SupplierId { get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public bool IsPackage { get; set; }
        public decimal MinStock { get; set; }
        public decimal? Available { get; set; }
        public decimal? CostPriceNOK { get; set; }
        public bool BatchRequired { get; set; }
        public string CurrencyName { get; set; }
        public decimal? Discounted { get; set; }
        public string SupplierArticleNumber { get; set; }
        public bool ProductWorkflow_Is_Generate_Win { get; set; }
    }
}
