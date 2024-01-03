using Avalia.Urdal.DAL.Models;
using System;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public class ProductViewModel
    {
        public bool Is_Hour { get; set; }
        public bool Is_Product { get; set; }
        public bool Is_Akonto { get; set; }

        public int Id { get; set; }
        public int? Product_Id { get; set; }
        public string Number { get; set; }
        public string Name { get; set; }
        public string Comments { get; set; }
        public DateTime? Date { get; set; }
        public string User { get; set; }
        public string Unit { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Amount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal To_Invoice { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Cost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total_Cost { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Sale_Price { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Discount { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Total { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal DG { get; set; }
        public string Invoiced { get; set; }
        public int Invoice_Id { get; set; }
        public int? Order_Index { get; set; }
        public bool? Is_Excluded { get; set; }
    }

    public class ProductsOnBulkSave
    {
        public Product Product { get; set; }
        public ProductGroup ProductGroup { get; set; }
        public Customer Supplier { get; set; }
    }

    public class ProductWithWorkFlow : Product
    {
        public string ProductWorkflow_States { get; set; }
    }

    public class ProductWithDefaultWarehouseAndLocationId : Product
    {
        public int DefaultWarehouseId { get; set; }
        public int DefaultLocationId { get; set; }
    }
}
