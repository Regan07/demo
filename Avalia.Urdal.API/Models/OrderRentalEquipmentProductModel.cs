using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class RentalEquipmentAndProducts
    {
        public OrderRentalEquipment OrderRentalEquipment { get; set; }
        public List<OrderRentalEquipmentProductModel> OrderRentalEquipmentProducts { get; set; }

    }

    public class OrderRentalEquipmentProductModel : OrderRentalEquipmentProduct
    {
        public decimal InvoiceQty { get; set; }
    }

    public class OrderRentalApprovalList
    {
        public DateTime Date { get; set; }
        public List<RentalApprovalEquipment> EquipmentsList { get; set; }
    }

    public class RentalApprovalEquipment
    {
        public int OrderOverviewId { get; set; }
        public string EquipmentNumber { get; set; }
        public int EquipmentId { get; set; }
        public string EquipmentName { get; set; }
        public int FabricateId { get; set; }
        public string FabricateName { get; set; }
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public int Days { get; set; }
        public decimal PerDay { get; set; }
        public List<RentalTypeForOneTime> RentalTypesForOneTime { get; set; }
        public decimal Total { get; set; }
        public DateTime? InvoiceDate { get; set; }
    }

    public class RentalTypeForOneTime
    {
        public string Type { get; set; }
        public string TypeName { get; set; }
        public decimal Amount { get; set; }
    }
}
