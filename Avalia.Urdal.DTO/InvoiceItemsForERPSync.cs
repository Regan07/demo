using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.DTO
{
    public class InvoiceItemsForERPSync
    {
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Qty { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Base_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Net_Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Price { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Cost { get; set; }

        public int? SaleAccountId { get; set; }
        public string Description { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Discount { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? Vat { get; set; }
        public int? VatCode { get; set; }
        public int? Product_Id { get; set; }
        public int? SaleAccountNumber { get; set; }

        public int? CostAccountId { get; set; }
        public int? CostAccountNumber { get; set; }

        public int? CostAccount2Id { get; set; }
        public int? WarehouseCostAccountNumber { get; set; }
        public int? EquipmentIdFromOrderLine { get; set; }
        public int? DepartmentIdFromOrderLine { get; set; }
    }
}
