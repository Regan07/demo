using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class WarehouseTransaction
    {
    }

    public class WarehouseTransactionRequest
    {
        public DateTime From { get; set; }
        public DateTime Till { get; set; }
        public List<int> ProductGroupIds { get; set; }
    }

    public class WarehouseTransactionResponse
    {
        public DateTime? Date { get; set; }
        public int ProductGroupId { get; set; }
        public string ProductGroupName { get; set; }
        public int ProductId { get; set; }
        public string ProductNumber { get; set; }
        public string ProductDescription { get; set; }
        public int WarehouseId { get; set; }
        public string WarehouseName { get; set; }
        public decimal? Qty { get; set; }
        public decimal? CostPrice { get; set; }
        public int OrderId { get; set; }
        public string Type { get; set; }
        public string WarehouseOrder_Type { get; set; }
        public string OrderNumber { get; set; }
    }
}
