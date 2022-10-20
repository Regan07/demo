using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Models
{
    public class TwentyFourSevenWrapper
    {
    }

    public class TwentyFourSevenAuthResult
    {
        public string SessionId { get; set; }
    }

    public class TwentyFourSevenAuthModel
    {
        public string Username { get; set; }
        public string Password { get; set; }
        public string ApplicationId { get; set; }
        public string IdentityId { get; set; }
    }

    public class TwentyFourSevenCustomerWithAddresses
    {
        public TwentyFourSevenCustomer Customer { get; set; }
        public List<TwentyFourSevenCustomerAddress> Addresses { get; set; }
    }

    public class TwentyFourSevenCustomerAddress
    {
        public int Id { get; set; }

        public int Customer_Id { get; set; }

        public string Type { get; set; }

        public string Address { get; set; }

        public string Address2 { get; set; }

        public string PostBox { get; set; }

        public string PostCode { get; set; }

        public string City { get; set; }

        public string CountryName { get; set; }

        public string Notes { get; set; }

        public int? Latitude { get; set; }

        public int? Longitude { get; set; }

        public bool? IsStandard { get; set; }
    }

    public class TwentyFourSevenCustomer
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string HeadOffice { get; set; }
        public string Country { get; set; }
        public string Post { get; set; }
        public string City { get; set; }
        public string Email { get; set; }
        public string Municipality { get; set; }
        public string Telephone1 { get; set; }
        public string Telephone2 { get; set; }
        public string MobilePhone1 { get; set; }
        public string MobilePhone2 { get; set; }
        public string WebAddress { get; set; }
        public string Description { get; set; }
        public string Telefax1 { get; set; }
        public string Telefax2 { get; set; }
        public bool? IsCustomer { get; set; }
        public bool? IsSupplier { get; set; }
        public bool? IsEmployee { get; set; }
        public bool? IsContactPerson { get; set; }
        public bool? IsActive { get; set; }
        public int? Iban { get; set; }
        public int? SwiftCode { get; set; }
        public int? BankAccountNumber { get; set; }
        public string Note { get; set; }
        public string OrganizationNumber { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool? ExportOrders { get; set; }
        public int? ProdSys_Id { get; set; }
        public string SharePoint_Link { get; set; }
        public string SharePoint_Id { get; set; }
        public string VAT { get; set; }
        public string Homepage { get; set; }
        public string Language { get; set; }
        public int? State { get; set; }
        public int? Priority { get; set; }
        public string PaymentMethod1 { get; set; }
        public string PaymentMethod2 { get; set; }
        public int? Shipment { get; set; }
        public int? Industry { get; set; }
        public string Location { get; set; }
        public int? PaymentTerm { get; set; }
        public string InvoiceEmail { get; set; }
        public int? VatId { get; set; }
        public int? Custom_Number { get; set; }
        public int? InvoiceCurrencyId { get; set; }
        public bool? UseBasePrice { get; set; }
        public int? DeliveryTerms_Id { get; set; }
        public virtual int? TwentyFour4Id { get; set; }
    }


    public class TwentyFourSevenInvoiceSubmitModel
    {
        public List<TwentyFourSevenInvoice> Invoices { get; set; }
    }

    public class TwentyFourSevenInvoice
    {
        public TwentyFourSevenInvoiceModel Invoice { get; set; }
        public bool IsForeignCustomer { get; set; }
    }

    public class TwentyFourSevenInvoiceModel
    {
        public int Id { get; set; }
        public int Order_Id { get; set; }
        public int? Number { get; set; }
        public int Type { get; set; }
        public int Customer_Id { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Completed_Date { get; set; }
        public decimal? Total_Sum { get; set; }
        public decimal? Rounding_Value { get; set; }
        public decimal? Grand_Total { get; set; }
        public string Comments { get; set; }
        public string External_Id { get; set; }
    }
}
