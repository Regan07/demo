using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.BLL.Models
{
    public class VismaLakksWrapper
    {

    }

    public class VismaContactSyncStatus
    {
        public string Status { get; set; }
        public int SuccessCount { get; set; }
        public int FailureCount { get; set; }
        public List<string> StatusMessages { get; set; }
    }

    public class Meta
    {
        public int Count { get; set; }
        public int Total { get; set; }
        public int Offset { get; set; }
        public string StatusCode { get; set; }
        public List<string> Message { get; set; }
    }

    public class VismaLakksPaginationResponse<T>
    {
        // public Meta Meta { get; set; }
        public List<T> Item { get; set; }
    }

    public class VismaLakksPaginationResponseWithMetaValue<T>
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
        public string FactoringNo { get; set; }
        public int? Group1 { get; set; }
        public string RequisitionNo { get; set; }
        public string Information1 { get; set; }
        public string Information2 { get; set; }
        public string Information3 { get; set; }
        public string Information4 { get; set; }
        public string Information5 { get; set; }
        public string Information6 { get; set; }
    }

    public class VismaLakksOrderWithOrderLines : VismaLakksOrder
    {
        public List<VismaLakksOrderLine> Orderlines { get; set; }
    }

    public class VismaLakksOrderLine
    {
        public int OrderNo { get; set; }
        public int LineNo { get; set; }
        
        public string ProductNo { get; set; }
        public string Description { get; set; }

        public decimal? Quantity { get; set; }
        public decimal? VatRate { get; set; }
        public decimal? PriceInCurrency { get; set; }

        public decimal? DiscountPercent1 { get; set; }
     //   public decimal? DiscountPercent2 { get; set; }

     //   public DateTime RequiredDeliveryDate { get; set; }
     //   public string TransactionInformation1 { get; set; }
     //   public string TransactionInformation2 { get; set; }
       // public int? Finished { get; set; }
       // public int? WarehouseNo { get; set; }
      //  public int? ProcessingMethod1 { get; set; }
      //  public int? UnitNo { get; set; }
      //  public int? OrgUnit2No { get; set; }
    }

    public class VismaLakksContact
    {
        public int AssociateNo { get; set; }
        public int? ContactFor { get; set; }
        public string Title { get; set; }
        public int? CreditDenied { get; set; }
        public DateTime ChangedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? OrgUnit1No { get; set; }
        public string Information1 { get; set; }
        public string Name { get; set; }
        public string MobilePhone { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }
        public string PostCode { get; set; }
        public string PostalArea { get; set; }
        public int? CountryNo { get; set; }
        public string Information2 { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
    }

    public class VismaLakksCustomer
    {
        public int CustomerNo { get; set; }
        public int? EmployeeNo { get; set; }
        public int? SellerNo { get; set; }
        public string CompanyNo { get; set; }
        public int? CustomerPriceGroup1 { get; set; }
        public int? CustomerPriceGroup2 { get; set; }
        public int? CustomerPriceGroup3 { get; set; }
        public int? AssociateNo { get; set; }
        public int? CreditDenied { get; set; }
        public DateTime ChangedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? OrgUnit1No { get; set; }
        public string Information1 { get; set; }
        public string Name { get; set; }
        public string MobilePhone { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }
        public string PostCode { get; set; }
        public string PostalArea { get; set; }
        public int? CountryNo { get; set; }
        public string Information2 { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
    }

    public class VismaLakksEmployee
    {
        public int EmployeeNo { get; set; }
        public string UserName { get; set; }
        public int? AssociateNo { get; set; }
        public int? CreditDenied { get; set; }
        public DateTime ChangedDate { get; set; }
        public DateTime CreatedDate { get; set; }
        public int? OrgUnit1No { get; set; }
        public string Information1 { get; set; }
        public string Name { get; set; }
        public string MobilePhone { get; set; }
        public string EmailAddress { get; set; }
        public string Phone { get; set; }
        public string PostCode { get; set; }
        public string PostalArea { get; set; }
        public int? CountryNo { get; set; }
        public string Information2 { get; set; }
        public string AddressLine1 { get; set; }
        public string AddressLine2 { get; set; }
    }

    public class VismaLakksProduct
    {
        public string ProductNo { get; set; }
        public string Description { get; set; }
        public int? DefaultSalesUnitsNo { get; set; }
        public string EanItemNo { get; set; }
        public int? Group12 { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime ChangedDate { get; set; }
    }

    public class VismaLakksOrderline
    {
        public DateTime CreatedDate { get; set; }
        public DateTime ChangedDate { get; set; }
        public int OrderNo { get; set; }
        public int LineNo { get; set; }
        public string ProductNo { get; set; }
        public string Description { get; set; }
        public decimal? Quantity { get; set; }
        public int? VatRate { get; set; }
        public DateTime RequiredDeliveryDate { get; set; }
        public string TransactionInformation1 { get; set; }
        public string TransactionInformation2 { get; set; }
        public string Unit { get; set; }
        public decimal? Finished { get; set; }
        public decimal? GrossAmountInCurrency { get; set; }
        public decimal? NetAmountInCurrency { get; set; }
        public decimal? UnitGrossAmountInCurrency { get; set; }
        public decimal? UnitNetAmountInCurrency { get; set; }
        public decimal? TotalVat { get; set; }
        public decimal? TotalGrossAmountInCurrency { get; set; }
        public decimal? TotalNetAmountInCurrency { get; set; }
        public decimal? TotalQuantity { get; set; }
        public int? OrgUnit2No { get; set; }
    }
}
