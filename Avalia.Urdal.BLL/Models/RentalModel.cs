using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class RentalModel
    {
        public OrderRentalEquipment RentalEquipment { get; set; }
        public List<OrderRentalEquipmentProduct> RentalEquipmentProducts { get; set; }

    }

    public class RentalInvoiceIssueViewModel : RentalInvoiceIssue
    {
        public int OrderNumber { get; set; }
    }
}
