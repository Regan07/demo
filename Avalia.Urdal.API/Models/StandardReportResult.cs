using Avalia.Urdal.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class StandardReportResult
    {
    }

    public class StandardReportResultPerOrder
    {
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }
        public List<HourDetailModel> Hours { get; set; }
        public double EstimationHrs { get; set; }
        public double Progress { get; set; }
    }

    public class StandardReportResultPerCustomer
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public List<StandardReportResultPerOrder> Orders { get; set; }
    }

    public class StandardReportResultPerEmployee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; }
        public List<StandardReportResultPerOrder> Orders { get; set; }
    }
}
