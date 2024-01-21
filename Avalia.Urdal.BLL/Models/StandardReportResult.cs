using Avalia.Urdal.DTO;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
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

        [JsonConverter(typeof(NumericConverter<double>))]
        public double EstimationHrs { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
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
