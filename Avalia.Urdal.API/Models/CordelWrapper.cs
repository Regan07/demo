using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models
{
    public class CordelWrapper
    {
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
        public List<ConfigurableField> ConfigurableFields { get; set; }
        public int CreditStatus { get; set; }
    }

    public class CordelProductCatalog
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<CordelPriceColumn> PriceColumns { get; set; }
        public List<CordelProductGroup> ProductGroups { get; set; }
    }

    public class ConfigurableField
    {
        public int FieldType { get; set; }
        public string Caption { get; set; }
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

    public class CordelPriceColumn
    {
        public int PriceId { get; set; }
        public string Name { get; set; }
        public CordelProvider Provider { get; set; }
    }

    public class CordelProductGroup
    {
        public string ProductGroupNr { get; set; }
        public string Description1 { get; set; }
        public string Description2 { get; set; }
        public string Description3 { get; set; }
    }

    public class CordelProvider
    {
        public int ProviderNumber { get; set; }
        public string ExternalId { get; set; }
        public string Name { get; set; }
        public CordelSiteAddress SiteAddress { get; set; }
        public string Telephone { get; set; }
        public string Email { get; set; }
        public string OrganisationNumber { get; set; }
        public string BankAccount { get; set; }
        public List<CordelContact> Contacts { get; set; }
        public DateTime LastUpdated { get; set; }
    }

   

    public class CordelSiteAddress
    {
        public string Street { get; set; }
        public string Street2 { get; set; }
        public string PostalCode { get; set; }
        public string PostalPlace { get; set; }
    }

}
