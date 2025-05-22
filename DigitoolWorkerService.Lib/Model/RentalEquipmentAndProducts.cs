using DigitoolService.Lib.DAL.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitoolService.Lib.Model
{
    public class RentalEquipmentAndProducts
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public decimal? Days { get; set; }
        public int RecurringRentalPeriod { get; set; }
        public OrderRentalEquipment OrderRentalEquipment { get; set; }
        public List<OrderRentalEquipmentProductModel> OrderRentalEquipmentProducts { get; set; }

    }

    public class OpenApiEquipmentRequestModel
    {
        public string Secret { get; set; }
        public string Domain { get; set; }
    }

    public class RentalEquipmentModelView : OpenApiEquipmentRequestModel
    {
        public List<RentalEquipmentAndProducts> RentalAndProducts { get; set; }
    }

    [NotMapped]
    public class OrderRentalEquipmentProductModel : OrderRentalEquipmentProduct
    {
        public decimal InvoiceQty { get; set; }
    }

    public class RentalPeriodForGroupedDates
    {
        public int Month { get; set; }
        public int Year { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
