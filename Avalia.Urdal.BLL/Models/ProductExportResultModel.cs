namespace Avalia.Urdal.BLL.Models
{
    public class ProductExportResultModel
    {
        public int Action { get; set; } //1-download, 2-mail
        public string FileName { get; set; }
        public string Domain { get; set; }
    }

    public class ProductExportRequestModel
    {
        public bool? IsPackage { get; set; } //1-download, 2-mail
        public int? GroupId { get; set; }
        public int? MainSupplier { get; set; }
        public List<int> ProductIds { get; set; }
    }

    public class ProductDefaultWarehouseLocationExportRequestModel
    {
        public List<int> WarehouseIds { get; set; }
        public List<int> ProductIds { get; set; }
        public bool? ActiveOnly { get; set; }
        public bool? HavingNoWarehouseLocation_ProductsOnly { get; set; }
    }

    public class ProductCustomerExportFilterModel
    {
        public List<int> ProductGroupIds { get; set; }
        public bool? ExcludeZeroSalePrice { get; set; }
    }
}
