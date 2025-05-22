using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class RentalApprovalAndRentalEquipmentWithOrderId
    {
        public int OrderId { get; set; }
        public OrderRentalApproval OrderRentalApproval { get; set; }
        public OrderRentalEquipment OrderRentalEquipment { get; set; }
    }

    public class RentalDetailsView
    {
        public bool CanAdd { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TotalDays { get; set; }
    }
}
