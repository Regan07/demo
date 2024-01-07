using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Avalia.Urdal.Extensions;

namespace Avalia.Urdal.API.Models
{
    public static class CordelWrapper
    {

    }

    public class CordelCustoerSimplified
    {
        public int CustomerNumber { get; set; }
        public string Name { get; set; }
        public string Href { get; set; }
    }

    public class CordelOrderSimplified
    {
        public int OrderNumber { get; set; }
        public string Tag { get; set; }
        public CordelCustoerSimplified Customer { get; set; }
        public string Href { get; set; }
    }

    public class CordelOrder
    {
        public int OrderNumber { get; set; }
        public string OrderType { get; set; }
        public bool Active { get; set; }
        public bool InternalOrder { get; set; }
        public CordelCustomer Customer { get; set; }
        public CordelContact CustomerContact { get; set; }
        public CordelCustomer InvoiceCustomer { get; set; }
        public CordelPostalAddress SiteAddress { get; set; }
        public string CustomerReference { get; set; }
        public string OurReference { get; set; }
        public string OrderDate { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Note { get; set; }
        public string InternalNote { get; set; }
        public List<CordelWorkingHourWithId> WorkingHours { get; set; }
        public List<CordelMaterialWithId> Materials { get; set; }
        // public List<Participant> Participants { get; set; }
        public CordelLastUpdated LastUpdated { get; set; }
        public bool IsInvoiced { get; set; }
        public bool HasDocuments { get; set; }

    }

    public class CordelOrderCreate
    {
        public int OrderNumber { get; set; }
        public string OrderType { get; set; }
        public bool Active { get; set; }
        public bool InternalOrder { get; set; }
        public CordelCustomer Customer { get; set; }
        public CordelContact CustomerContact { get; set; }
        public CordelCustomer InvoiceCustomer { get; set; }
        public CordelPostalAddress SiteAddress { get; set; }
        public string CustomerReference { get; set; }
        public string OurReference { get; set; }
        public string OrderDate { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public string Note { get; set; }
        public string InternalNote { get; set; }
        public List<CordelWorkingHour> WorkingHours { get; set; }
        public List<CordelMaterial> Materials { get; set; }
        // public List<Participant> Participants { get; set; }
        public CordelLastUpdated LastUpdated { get; set; }
        public bool IsInvoiced { get; set; }
        public bool HasDocuments { get; set; }

    }

    public class CordelCustomer
    {
        public int CustomerNumber { get; set; }
        public string ExternalId { get; set; }
        public string FirstName { get; set; }
        public string SurName { get; set; }
        public string OrganisationNumber { get; set; }
        public string Telephone { get; set; }
        public string Mobile { get; set; }
        public string Telefax { get; set; }
        public string Email { get; set; }
        public CordelPostalAddress PostalAddress { get; set; }
        public List<CordelContact> Contacts { get; set; }
        public bool Terminated { get; set; }
        public CordelLastUpdated LastUpdated { get; set; }
        public List<CordelConfigurableField> ConfigurableFields { get; set; }
        public int CreditStatus { get; set; }
    }

    public class CordelContact
    {
        public int Id { get; set; }
        public string ExternalId { get; set; }
        public string Name { get; set; }
        public string Position { get; set; }
        public string Email { get; set; }
        public string Telephone { get; set; }
        public string Mobile { get; set; }
    }

    public class CordelMaterial
    {
        public string ExternalId { get; set; }
        public string Date { get; set; }
        public string MaterialSheetDate { get; set; }

        [JsonConverter(typeof(NumericConverter<double>))]
        public double Quantity { get; set; }
        public string Description { get; set; }
        public CordelProduct Product { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Price { get; set; }
        public int WarehouseId { get; set; }
        public string TaskNumber { get; set; }
        public CordelEmployee Employee { get; set; }
        public bool Temporary { get; set; }
    }

    public class CordelMaterialWithId : CordelMaterial
    {
        public string Id { get; set; }
    }

    public class CordelLastUpdated
    {
        public DateTime Time { get; set; }
        public string User { get; set; }
    }

    public class CordelPostalAddress
    {
        public string Street { get; set; }
        public string Street2 { get; set; }
        public string Street3 { get; set; }
        public string PostalCode { get; set; }
        public string PostalPlace { get; set; }
    }

    public class CordelCampaign
    {
        public string CampaignName { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float GrossUnitPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float NetUnitPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float SalesPrice { get; set; }
    }

    public class CordelConfigurableField
    {
        public int FieldType { get; set; }
        public string Caption { get; set; }
    }

    public class CordelEmployee
    {
        public int EmployeeNumber { get; set; }
        public string ExternalId { get; set; }
        public string Name { get; set; }
        public CordelHomeAddress HomeAddress { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public bool ExternalEmployee { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float HourBankBalance { get; set; }
        public bool ResignedEmployee { get; set; }
        public DateTime LastUpdated { get; set; }
    }

    public class CordelHomeAddress
    {
        public string Street { get; set; }
        public string PostalCode { get; set; }
        public string PostalPlace { get; set; }
    }

    public class CordelPrice
    {
        public int Id { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float GrossUnitPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float NetUnitPrice { get; set; }

        [JsonConverter(typeof(NumericConverter<float>))]
        public float SalesPrice { get; set; }
    }

    public class CordelProduct
    {
        public string ProductNumber { get; set; }
        public string ProductNumber2 { get; set; }
        public string ProductNumber3 { get; set; }
        public int ProductCatalogId { get; set; }
        public string ProductGroupNr { get; set; }
        public string Description { get; set; }
        // public string Gtin { get; set; }
        //public List<CordelPrice> Prices { get; set; }
        //public List<CordelCampaign> Campaigns { get; set; }
        //public List<CordelWarehouseRegistration> WarehouseRegistrations { get; set; }
        //public List<CordelConfigurableField> ConfigurableFields { get; set; }
    }

    public class CordelWarehouseRegistration
    {
        public string WarehouseId { get; set; }
        public int Stock { get; set; }
        public int Available { get; set; }
    }
    public class CordelWorkingHour
    {
        public string ExternalId { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Quantity { get; set; }
        public CordelWorkingHourCategory WorkingHourCategory { get; set; }
        public CordelEmployee Employee { get; set; }
        public string Task { get; set; }
        public string Date { get; set; }
        public string Note { get; set; }
        public string InternalNote { get; set; }
        public bool Temporary { get; set; }
    }

    public class CordelWorkingHourWithId : CordelWorkingHour
    {
        public string Id { get; set; }
    }

    public class CordelWorkingHourCategorySimplified
    {
        public string Id { get; set; }
    }

    public class CordelWorkingHourCategory
    {
        public string Id { get; set; }
        public string Description { get; set; }
        public string Unit { get; set; }

        [JsonConverter(typeof(NumericConverter<decimal>))]
        public decimal Price { get; set; }
        //public bool AdditionalCost { get; set; }

        // [JsonConverter(typeof(NumericConverter<decimal>))]
        //public decimal HourBankInteraction { get; set; }
    }

}
