using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class StockPaginationWrapper
    {
    }

    public class StockPaginationResult { 
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string Description { get; set; }
        //public float OnStock { get; set; }
        //public float OnOrder { get; set; }
        public float? SalePrice { get; set; }
        public float? CostPrice { get; set; }
        public float? BasePrice { get; set; }
        //public float? OnCustomerOrder { get; set; }
        //public float? Available { get; set; }
        //public List<int> ListOfWarehouseOrders { get; set; }
        //public List<int> ListOfCustomerOrders { get; set; }
        //public int WarehouseId { get; set; }
        //public int LocationId { get; set; }
        public int Total { get; set; }
        public int Id { get; set; }
        public string WarehouseIds { get; set; }
        public string LocationIds { get; set; }
        public int WarehouseId { get; set; }
        public float OnOrder { get; set; }
        public float OnStock { get; set; }
        public float Reserved { get; set; }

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
