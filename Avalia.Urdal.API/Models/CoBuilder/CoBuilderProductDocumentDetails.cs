using Avalia.Urdal.Extensions;
using Newtonsoft.Json;
using System;

namespace Avalia.Urdal.API.Models.CoBuilder
{
    public class CoBuilderProductDocumentDetails
    {
        public string DokType { get; set; }
        public string Extension { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double KortId { get; set; }
        public string Name { get; set; }
        public string Path { get; set; }
        public string TypeName { get; set; }
    }
    public class CoBuilderProductDetail
    {
        public string DOP { get; set; }
        public string DeliveredBy { get; set; }
        public string Gtin { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double Id { get; set; }
        public string Identifier { get; set; }
        public Boolean IsCreatedFromScan { get; set; }
        public Boolean IsRiskAssessed { get; set; }
        public string Link { get; set; }
        public string Name { get; set; }
        public string Spn { get; set; }
        public string SupplierName { get; set; }

    }
    public class ProductbyGTINResponse
    {
        public int ErrorCode { get; set; }
        public int Status { get; set; }
        public CoBuilderProductDetail Product { get; set; }
    }
}
