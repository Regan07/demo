using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class RentalModel
    {
        public OrderRentalEquipment RentalEquipment { get; set; }
        public List<OrderRentalEquipmentProduct> RentalEquipmentProducts { get; set; }

    }
}
