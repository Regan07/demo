using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class VismaLakksWrapper
    {

    }

    public class Meta
    {
        public int Count { get; set; }
        public int Total { get; set; }
        public int Offset { get; set; }
    }

    public class VismaLakksPaginationResponse<T>
    {
        public Meta Meta { get; set; }
        public List<T> Item { get; set; }
    }

    public class VismaLakksOrder
    {
        public int CustomerNo { get; set; }
        public string CustomerName { get; set; }
        public int? InvoiceCustomerNo { get; set; }
        public int? DeliveryAssociateNo { get; set; }
        public string InvoiceNo { get; set; }
        public DateTime InvoiceDate { get; set; }
        public string Currency { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? GrandTotal { get; set; }
        
        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal? TotalVat { get; set; }
        public string DeliveryAddress1 { get; set; }
        public string DeliveryAddress2 { get; set; }
        public string DeliveryAddress3 { get; set; }
        public string DeliveryAddress4 { get; set; }
        public string DeliveryName { get; set; }
        public string DeliveryPostCode { get; set; }
        public string DeliveryPostalArea { get; set; }
        public string DeliveryVisitPostCode { get; set; }
        public string DeliveryVisitPostalArea { get; set; }
        public int? DeliveryCountryNo { get; set; }
        public int OrderNo { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
        public string PostCode { get; set; }
        public string PostArea { get; set; }
        public int? CountryNo { get; set; }
        public DateTime OrderDate { get; set; }
        public int? EmployeeNo { get; set; }
        public int? SellerOrBuyer { get; set; }
        public string OurReference { get; set; }
        public string YourReference { get; set; }
        public int? Group1 { get; set; }
        public string Information1 { get; set; }
        public string Information2 { get; set; }
        public string Information3 { get; set; }
        public string Information4 { get; set; }
        public string Information5 { get; set; }
        public string Information6 { get; set; }
    }
}
