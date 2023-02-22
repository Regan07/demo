using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class OrderWrapper
    {
    }

    public class OrdersTotal
    {
        public int CustomerOrderTotal { get; set; }
        public int SupplierOrderTotal { get; set; }
        public int TransferOrderTotal { get; set; }
        public int AdjustmentOrderTotal { get; set; }
        public int CCSheetTotal { get; set; }
        public int StoreSaleTotal { get; set; }
    }
    public class OrdersOnBulkSave
    {
        public Customer Customer { get; set; }
        public Order Order { get; set; }
        public List<OrderLines> OrderLines { get; set; }
        public User Supplier { get; set; }
    }
    public class OrderLines
    {
        public OrderProduct OrderProduct { get; set; }
        public Product Product { get; set; }
    }
}
