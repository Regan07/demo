using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DTO
{
    public class Shopbox
    {
    }

    public class ShopboxBasketsPaginationModel
    {
        public int Id { get; set; }
        public int Uid { get; set; }
        public int? Type { get; set; }
        public string Type_Text { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_Amount { get; set; }
        public int? Client { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Discount { get; set; }
        public string Customer { get; set; }
        public int? Order_Id { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double? Creation_Time { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Total_No_Discount { get; set; }
        public bool? Is_Invoiced { get; set; }
        public int? Invoice_Id { get; set; }
        public DateTime? Order_Date { get; set; }
        public string Order_Hash { get; set; }
        public bool? Is_Cancelled { get; set; }
        public string CustomerName { get; set; }
        public int Total { get; set; }
    }

    public class PaginationRequestIntegration
    {
        public bool descending { get; set; }
        public int page { get; set; }
        public int rowsPerPage { get; set; }
        public string sortBy { get; set; }
        public string search { get; set; }
    }

    public class ShopboxBasketsPaginationRequest : PaginationRequestIntegration
    {
        public string CustomerId { get; set; }
        public int? Type { get; set; }
        public int? Status { get; set; }
        public string SearchTerm { get; set; }
    }
}
