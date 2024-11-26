using Avalia.Urdal.DAL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.BLL.Models
{
    public class NordeaWrapper
    {
    }

    public class NordeaCustomerModel
    {
        public string ClientNumber { get; set; }
        public string Version { get; set; }
        public string InvoiceToCustomerName { get; set; }
        public string InvoiceToAddress1 { get; set; }
        public string InvoiceToAddress2 { get; set; }
        public string InvoiceToAddress3 { get; set; }
        public string InvoiceToZipAndCity { get; set; }
        public string InvoiceToTelephone { get; set; }
        public string InvoiceToTelefaks { get; set; }
        public string OrganisationNumber { get; set; }
        public string InvoiceToCustomerType { get; set; }
        public string BankAccountNumber { get; set; }
        public string ISOCountryCode { get; set; }
        public string Language { get; set; }
        public string CurrencyInISO { get; set; }
        public string InvoiceToEmail { get; set; }
    }

    public class NordeaInvoiceModel
    {
        public string InvoiceChar { get; set; }
        public string ClientNumber { get; set; }
        public string CustomerNumber { get; set; }
        public string InvoiceNumber { get; set; }
        public string InvoiceDate { get; set; }
        public string TransactionCode { get; set; }
        public string DueDate { get; set; }
        public string InvoiceTotal { get; set; }
        public string KIDNumber { get; set; }
        public string OriginalInvoiceNumberForCreditNote { get; set; }
        public string CountryCode { get; set; }
        public string CurrencyISO { get; set; }
        public string VatValue { get; set; }
    }

    public class NordeaCustomerAndInvoiceFilesResult
    {
        public string CustomerFile { get; set; }
        public string InvoiceFile { get; set; }
    }

    public class InvoicesResultForNordea
    {
        public List<InvoiceForNordea> Invoices { get; set; }
        public CommonSetting CommonSetting { get; set; }
        public string Factoring_Financial_Payment_Identifier_International { get; set; }
        public string Factoring_Financial_Institution_Branch { get; set; }
        public string Factoring_Financial_Payment_Identifier { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime TillDate { get; set; }
    }

    public class InvoiceForNordea
    {
        public Order Order { get; set; }
        public CurrencyList Currency { get; set; }
        public Customer OrderCustomer { get; set; }
        public Invoice Invoice { get; set; }
        public Customer Customer { get; set; }
        public User OurReference { get; set; }
        public CustomerAddress InvoiceAddress { get; set; }
        public CustomerAddress DeliveryAddress { get; set; }
        public List<InvoiceItemForNordea> InvoiceItems { get; set; }
        public string KidNumber { get; set; }
    }

    public class InvoiceDetails : Invoice
    {
        public string DeliveryTerms { get; set; }
    }

    public class InvoiceItemForNordea : InvoiceItem
    {
        public string UnitName { get; set; }
    }

    public class NordeaShareModel
    {
        public List<int> InvoiceIds { get; set; }
        public List<FactoringInvoiceModel> FactoringInvoices { get; set; }
        public string InvoiceLoggHtml { get; set; }
        public List<string> To { get; set; }
        public int Type { get; set; }
    }
    public class FactoringInvoiceModel
    {
        public int InvoiceId { get; set; }
        public string InvoiceHtml { get; set; }
    }

    public class InvoiceFactoringModel
    {
        public string FileType { get; set; }
        public string FileContent { get; set; }
        public string FileName { get; set; }
    }
}
