using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models.Offers
{
    public class OfferProductReportResultView
    {
        public List<OfferProductReportResult> OfferProducts { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_UsedQty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Db { get; set; }
    }

    public class OfferProductReportResult
    {
        public int Id { get; set; }
        public string CustomerName { get; set; }
        public int OrderId { get; set; }
        public string OrderNumber { get; set; }
        public string OrderName { get; set; }

        public string SharePoint_Id { get; set; }
        public int? Responsible_Id { get; set; }
        public string Participant { get; set; }
        public int? ProjectLead_Id { get; set; }
        public int? Status { get; set; }

        public string ProductNumber { get; set; }
        public string ProductName { get; set; }
        public string ProductType { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal UsedQty { get; set; }
        public DateTime? UsedDate { get; set; }
        public string UsedBy { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sale_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Db { get; set; }
    }
    public class OfferProductRequest
    {
        public List<int> Products { get; set; }
        public List<int> ProductTypes { get; set; }
        public int Customer { get; set; }
        public int Order { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
    }
    public class ShareOfferProductReportModel
    {
        public OfferProductRequest Request { get; set; }
        public List<string> To { get; set; }
        public int FileSendType { get; set; }//1=only pdf, 2=only xlsx , 3=both
        public string Content { get; set; }

    }

}
