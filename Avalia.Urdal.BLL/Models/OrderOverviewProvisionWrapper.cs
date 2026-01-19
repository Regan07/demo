using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Avalia.Urdal.BLL.Models
{
    public class OrderOverviewProvisionWrapper
    {
    }

    public class OrderOverviewProvisionReportModel
    {
        public int OrderOVerviewId { get; set; }
        public int OrderId { get; set; }
        public string OrderName { get; set; }
        public string OrderNumber { get; set; }
        public string OrderDepartment { get; set; }
        public DateTime DateCreated { get; set; }
        public string EmployeeName { get; set; }
        public string EmployeeDepartment { get; set; }
        public int? InvoiceId { get; set; }
        public string InvoiceNumber { get; set; }
        public int ProductId{ get; set; }
        public string ProductName { get; set; }
        public string ProductNumber { get; set; }
        public int Quantity { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal SalePriceExVat { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal KickbackValue { get; set; }
    }

    public class OrderOverviewProvisionRequestModel
    {
        public string OrderIds { get; set; }
        public string DepartmentIds { get; set; }
        public string EmployeeIds { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTill { get; set; }
        public bool? KickbackOnly { get; set; }
    }

    public class OrderOverviewProvisionReportShareModel : OrderOverviewProvisionRequestModel
    {
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }
        public bool IsLandscape { get; set; }
    }
}
