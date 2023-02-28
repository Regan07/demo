using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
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
        public OrderWrapper Order { get; set; }
        public List<OrderLineWrapper> OrderProduct { get; set; }
    }

    public class OrderWrapper
    {
        public Order Order { get; set; }
        public virtual string EmployeeEmail { get; set; }
    }

    public class OrderLineWrapper
    {
        public OrderProduct OrderProduct { get; set; }
        public virtual string EmployeeEmail { get; set; }
        public virtual decimal VatPercentage { get; set; }
    }
}
