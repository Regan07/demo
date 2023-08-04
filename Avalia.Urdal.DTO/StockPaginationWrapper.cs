namespace Avalia.Urdal.DTO
{
    public class StockPaginationWrapper
    {
    }

    public class StockPaginationResult
    {
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        //public float OnStock { get; set; }
        //public float OnOrder { get; set; }
        public decimal? SalePrice { get; set; }
        public decimal? CostPrice { get; set; }
        public decimal? BasePrice { get; set; }
        //public float? OnCustomerOrder { get; set; }
        //public float? Available { get; set; }
        //public List<int> ListOfWarehouseOrders { get; set; }
        //public List<int> ListOfCustomerOrders { get; set; }
        //public int WarehouseId { get; set; }
        //public int LocationId { get; set; }
        public int Total { get; set; }
        public int Id { get; set; } // check this, it is not on SP
        public string WarehouseIds { get; set; }
        public string LocationIds { get; set; }
        public int WarehouseId { get; set; }
        public decimal OnOrder { get; set; }
        public decimal OnStock { get; set; }
        public decimal Reserved { get; set; }

        public string SupplierName { get; set; }
        public string SupplierArticleNumber { get; set; }

    }

    public class StockPaginationWarehouse
    {
        public int WarehouseId { get; set; }
    }

    public class StockPaginationWarehouseLocation
    {
        public int LocationId { get; set; }
    }

}
