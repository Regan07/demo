using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class DuettIntegrationWrapper
    {
    }

    public class DuettArtical //* Need to be confirmed!!,  Might be product
    {
        public string Name { get; set; }
        public double SalesPrice { get; set; }
        public bool ShowInApi { get; set; }
        public string Unit { get; set; }
        public string ArticalNumber { get; set; }
        public string Description { get; set; }
        public string Ean { get; set; }
        public string InvoiceStatus { get; set; }
        public DuettArticalMetaData MetaData { get; set; }
        public bool showInApi { get; set; }

    }

    public class DuettArticalMetaData
    {
        public string Description { get; set; }
        public string Ean { get; set; }
        public double GrossVolume { get; set; }
        public double GrossWeight { get; set; }
        public double NetVolume { get; set; }
        public double NetWeight { get; set; }

    }

    public class DuettCarrierType
    {
        public int Id { get; set; }
        // public string CarrierTypeKind { get; set; }
        public string Name { get; set; }
        public bool UsedInAccounting { get; set; }
        public bool UsedInHour { get; set; }
        public bool UsedInInvoice { get; set; }
        public bool UsedInLedger { get; set; }
        public bool UsedInSalary { get; set; }
        public DuettCarrierTypeKind CarrierTypeKind { get; set; }
        public List<DuettCarrierModel> carriers { get; set; }

    }

    public class DuettCarrierModel
    {
        public string Id { get; set; }
        public string name { get; set; }
        public int CarrierTypeId { get; set; }
        public DuettCarrierType CarrierType { get; set; }
        public string Key { get; set; }
        public DuettCarrierTypeKind DuettCarrierTypeKind { get; set; } // 

    }

    // For sample
    public class DuetCarrierCreate
    {
        public string Key { get; set; }
        public string Name { get; set; }
        public int CarrierTypeId { get; set; }
    }
    public enum DuettCarrierTypeKind
    {
        [System.Runtime.Serialization.EnumMember(Value = @"Hours")]
        DuettCarrierTypeProduct = 1
    }

    // Customer
    public class DuettCustomerModel
    {
        public int Id { get; set; }
        public string ExternalId { get; set; } // used for duplicate check
        public string BankAccountNumber { get; set; } // Need to confirm
        public string HourAttestationMobile { get; set; }
        public string InvoiceEmail { get; set; }
        public string VatNumber { get; set; }
        public int? CustomerNumber { get; set; }
        public DuettContactInfoModel ContactInfo { get; set; }
        public DuettAddressModel Address { get; set; }
        public DuettContactModel ContactPerson { get; set; }

        // Need to get clarify on hourRegistartion
    }

    public class DuettAddressModel
    {
        public int Id { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string Address3 { get; set; }
        public string Country { get; set; }
        public string ZipCodeKey { get; set; }
    }

    public class DuettContactInfoModel
    {
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Name { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
    }
    public class DuettContactModel
    {
        public string Name { get; set; }
        public string Phone1 { get; set; }
        public string Phone2 { get; set; }
        public string Mobile { get; set; }
        public string Email { get; set; }
    }

    // Hour Registration
    public class DuettHourRegistration
    {
        public int ArticalId { get; set; }
        public int CustomerId { get; set; }
        public string Description { get; set; }
        public int ExternalId { get; set; }
        public int HourCount { get; set; }
        public string HourDate { get; set; }
        public float? HourPrice { get; set; }
        public int? HoursInvoiced { get; set; }
        public string InvoiceStatus { get; set; }
        public string SalaryStatus { get; set; }
        public float? TotalPrice { get; set; }
        public List<DuettCarrierModel> Carriers { get; set; }
   
        //public int MasterRefId { get; set; }
    }

    // Order
    public class DuettOrderModel
    {
        public int CustomerId { get; set; }
        public string OurRefernce { get; set; }
        public string InternalReference { get; set; }
        public string OrderReference { get; set; }
        public string InvoiceNote { get; set; }
        public string OrderDate { get; set; }
        public string DeliveryDate { get; set; }
        public string OrderType { get; set; }
        public string OrderCategory { get; set; }
        public string PayType { get; set; }
        public string Status { get; set; }
        public List<DuettOrderLine> OrderLines { get; set; }

    }

    public class DuettOrderHeader
    {
        public int customerId { get; set; }
        public string DeliveryDate { get; set; }
        public string DeliveryAddress { get; set; }
        public string DiscountType { get; set; }
        public string DueDate { get; set; }
        public string internalReference { get; set; }
        public string InvoiceAddress { get; set; }
        public string CurrencyCodeReference { get; set; }
        public string CurrencyConversionRate { get; set; }
        public string ContractReference { get; set; }
        public string InvoiceNote { get; set; }
        public int InvoiceYear { get; set; }
        public string Ordercategory { get; set; }
        public string OrderDate { get; set; }
        public string OrderReference { get; set; }
        public string OrderType { get; set; } // check Later
        public string OurReference  { get; set; }
        public string PayDays { get; set; }
        public string PayType { get; set; }
        public string Status { get; set; }
        public string YourReference { get; set; }
        public List<DuettCarrierModel> Carriers { get; set; }
        public DuettAttachemnts Attachments { get; set; }
        public List<DuettOrderLine> OrderLines { get; set; }

    }
    public class DuettOrderLine
    {
        public string Name { get; set; }
        public string LineType { get; set; }
        public int? ArticleId { get; set; }
        public int? CountAgreed { get; set; }
        public string DeliveryDate { get; set; } 
        public double? CalcAmount { get; set; }
        public double? NetAmount { get; set; }
        public int? GrossAmount { get; set; }
        public double? SalesPrice { get; set; }
        public double? VatAmount { get; set; }
        public string TaxSaleId { get; set; } // Ned to be accurate value
        public int CountDimension { get; set; }
        public string masterLineId { get; set; }
    }
    public class DuettLineType // * need to check
    {
        public string Name { get; set; }
        public string LineType { get; set; }
    }

    public class DuettAttachemnts
    {
        public int id { get; set; }
        public DateTime date { get; set; }
        public string description { get; set; }
        public string filename { get; set; }
        public string type { get; set; }
        public string value { get; set; }
    
    }

}
