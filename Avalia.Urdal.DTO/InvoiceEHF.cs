using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class InvoiceEHF
    {
        public int Id { get; set; }
        public int? Customer_Id { get; set; }
        public string Number { get; set; }
        public DateTime? Invoice_Date { get; set; }
        public DateTime? Due_Date { get; set; }
        public DateTime? Completed_Date { get; set; }
        public int? Payment_Term { get; set; }
        public float? Total_Sum { get; set; }
        public float? Rounding_Value { get; set; }
        public string CompanyName { get; set; }
        public string Your_Reference { get; set; }
        public string Your_Contact { get; set; }
        public string Address { get; set; }
        public string City { get; set; }
        public string Post { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Country { get; set; }
        public int? Custom_Number { get; set; }
        public string Customer_Number { get; set; }
        public string CustomerVAT { get; set; }
        public string Order_Number { get; set; }
        public string Ref_Invoice_Number { get; set; }
    }

    public class InvoiceItemEHF
    {
        public int InvoiceItem_Id { get; set; }
        public int Product_Id { get; set; }
        public float? Qty { get; set; }
        public decimal? Price { get; set; }
        public decimal? Vat { get; set; }
        public decimal? Sum_Ex_Vat { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }
       // public string Sku_Code { get; set; }
        public string UnitName { get; set; }
        public string Comments { get; set; }
        public string Number { get; set; }
    }

    public class GeneralSetting {
        public string Visma_Client_Number { get; set; }
        public string OrganizationNumber { get; set; }
        public string PartyName { get; set; }
        public string StreetName { get; set; }
        public string CityName { get; set; }
        public string PostalZone { get; set; }
        public string ContactName { get; set; }
        public string ContactTelephone { get; set; }
        public string ContactEmail { get; set; }
        public string Financial_Payment_Identifier { get; set; }

        public string Financial_Payment_Identifier_International { get; set; }

        public string Financial_Institution_Branch { get; set; }
    }
    
    public class InvoiceResultEHF
    {
        public InvoiceEHF InvoiceEHF { get; set; }
        public List<InvoiceItemEHF> ListOfInvoiceItemEHF { get; set; }
        public decimal? GetInvoiceSumExVat { get; set; }
        public decimal? GetInvoiceMVA { get; set; }
        public GeneralSetting Settings { get; set; }
    }

    public class InvoiceParams
    {
        public int Id { get; set; }
        public int Type { get; set; }
        public string Attachment_FileName { get; set; }
        public string AttachmentContent { get; set; }
    }
}
