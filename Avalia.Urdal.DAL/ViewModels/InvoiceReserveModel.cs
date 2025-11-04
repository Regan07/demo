using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.DAL.ViewModels
{
    public class InvoiceReserveModel : Invoice
    {
        public int Number { get; set; }
        public string OrderDepartment { get; set; }
        public string ProjectLeader { get; set; }
        public string Customer { get; set; }
        public string Order_Name { get; set; }
        public string Order_Status { get; set; }

        public int? OrderStatus { get; set; }
        public string OrderStatusName { get; set; }

        public string Order_Type { get; set; }
        public string CurrentStatus { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost_Hours { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost_Materials { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost_Total { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Invoice_Reserve_W_Margin { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Sales_Total_Ex_VAT { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Invoiced_Ex_VAT { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Akonto_Ex_VAT { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Fixed_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Invoice_Reserve { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DB { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? DG { get; set; }
        public string PODepartment { get; set; }

    }
}