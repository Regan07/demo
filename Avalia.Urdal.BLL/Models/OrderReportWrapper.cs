using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderReportWrapper
    {
    }

    public class OrderConfirmationReportInfo
    {
        public OrderWithExtraProps Order { get; set; }
        public Customer Customer { get; set; }
        public Contact Contact { get; set; }
        public CustomerAddress Customer_Address { get; set; }
        public CustomerAddress Delivery_Address { get; set; }
        public User ProjectLeader { get; set; }
        public User OurReference { get; set; }
        public string OurReferenceName { get; set; }
        public Project OrderProject { get; set; }
        public List<Building> Order_Buildings { get; set; }
        public OrderType Order_Type { get; set; }

        public User UserWhoChangedToControlled { get; set; }

        public Customer InvoiceTo { get; set; }
        public CustomerAddress InvoiceToAddress { get; set; }

        public List<Equipment> Equipments { get; set; }
        public List<OrderOverviewViewModel> OrderOverviews { get; set; }
        public List<OrderRentalEquipmentView> OrderRentalEquipments { get; set; }
        public CommonSetting CommonSetting { get; set; }
        public string CurrencyName { get; set; }
        public string ParentOfferName { get; set; }
        public string ParentOfferNumber { get; set; }
        public string ShipmentMethodName { get; set; }
        public string DeliveryTermName { get; set; }
        public string ResponsibleName { get; set; }
    }


    public class SupplierOrderReportInfo
    {
        public Order Order { get; set; }
        public Customer Customer { get; set; }
        public Contact Contact { get; set; }
        public Contact CustomerContact { get; set; }
        public Customer Supplier { get; set; }
        public CustomerAddress Customer_Address { get; set; }
        public CustomerAddress Supplier_Address { get; set; }
        public CustomerAddress Delivery_Address { get; set; }
        public CommonSetting CommonSetting { get; set; }
        public string OurContactInitial { get; set; }
        public string OurContactName { get; set; }
    }

    public class OrderRentalEquipmentView : OrderRentalEquipment
    {
        public string EquipmentName { get; set; }
        public List<OrderRentalEquipmentProduct> OrderRentalEquipmentProducts { get; set; }
    }
    public class OrderWithExtraProps : Order
    {
        public string Category_Name { get; set; }
        public string Type_Name { get; set; }
        public int? ParentOfferNumber { get; set; }
    }
}
