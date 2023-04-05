using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class OrderReportWrapper
    {
    }

    public class OrderConfirmationReportInfo
    {
        public Order Order { get; set; }
        public Customer Customer { get; set; }
        public Contact Contact { get; set; }
        public CustomerAddress Customer_Address { get; set; }
        public CustomerAddress Delivery_Address { get; set; }
        public User ProjectLeader { get; set; }
        public List<Building> Order_Buildings { get; set; }
        public OrderType Order_Type { get; set; }

        public User UserWhoChangedToControlled { get; set; }

        public Customer InvoiceTo { get; set; }
        public CustomerAddress InvoiceToAddress { get; set; }

        public List<Equipment> Equipments { get; set; }
        public List<OrderOverviewViewModel> OrderOverviews { get; set; }
        public List<OrderRentalEquipmentView> OrderRentalEquipments { get; set; }
    }

    public class OrderRentalEquipmentView : OrderRentalEquipment
    {
        public string EquipmentName { get; set; }
    }
}
