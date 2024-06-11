using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class RentalEquipmentAndProducts
    {
        public OrderRentalEquipment OrderRentalEquipment { get; set; }
        public List<OrderRentalEquipmentProductModel> OrderRentalEquipmentProducts { get; set; }

    }

    public class OrderRentalEquipmentProductModel : OrderRentalEquipmentProduct
    {
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal InvoiceQty { get; set; }
    }

    public class OrderRentalApprovalListFilterModel
    {
        public string SearchTerm { get; set; }
        public int? OrderResponsibleId { get; set; }
    }

    public class OrderRentalApprovalList
    {
        public DateTime Date { get; set; }
        public List<RentalApprovalOrder> OrderList { get; set; }
    }

    public class RentalApprovalOrder
    {
      //  public int Id { get; set; }
        //public string EquipmentNumber { get; set; }
       // public int EquipmentId { get; set; }
      //  public string EquipmentName { get; set; }
      //  public int FabricateId { get; set; }
     //   public string FabricateName { get; set; }
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public int? OrderNumber { get; set; }
        public string OrderSharepointId { get; set; }
        public int? OrderResponsibleId { get; set; }
        public int? OrderRentalEquipmentId { get; set; }
        public string OrderParticipants { get; set; }
        public int? OrderProjectLeadId { get; set; }
        public int? OrderStatus { get; set; }
        public string OrderCustomerEmail { get; set; }
        public int? OrderPaymentMethod { get; set; }
        public int? OrderPaymentTerm { get; set; }
        public string InvoiceReference { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Days { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal PerDay { get; set; }
        public List<RentalTypeForOneTime> RentalTypesForOneTime { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }
        public decimal Total_Sum_Incl_Vat { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string PricePeriod { get; set; }
        public int AttachmentCount { get; set; }
        public bool? IsQtyVaries { get; set; }
        public bool? CanDoApprove { get; set; }
    }

    public class RentalTypeForOneTime
    {
        public string Type { get; set; }
        public string TypeName { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Amount { get; set; }
    }
}
