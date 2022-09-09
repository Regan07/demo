using System;
using System.Collections.Generic;
using System.Text;

namespace Avalia.Urdal.DTO
{
    public class CustomerPaginationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Website { get; set; }
        public string OrganizationNumber { get; set; }
        public string Industry { get; set; }
        public string SharePoint_Link { get; set; }
        public string SharePoint_Id { get; set; }
        public int? PaymentTerm { get; set; }
        public int? PaymentMethod { get; set; }
        public string Vat { get; set; }
        public int? Company_Id { get; set; }
        public float? Hours_Discount_Rate { get; set; }
        public float? Supply_Discount_Rate { get; set; }
        public string Description { get; set; }
        public bool? IsSupplier { get; set; }
        public bool? IsCustomer { get; set; }
        public bool? IsActive { get; set; }
        public int? Custom_Number { get; set; }
        public string Agreement_Number { get; set; }
        public int? Contact_Id { get; set; }
        public string Invoice_Email { get; set; }
        public float? BeltsDiscount { get; set; }
        public string External_Id { get; set; }
        public string Customer_Type { get; set; }
        public string Tripletex_Id { get; set; }
        public string Tripletex_Url { get; set; }
        public bool? IsPrivateCustomer { get; set; }
        public string Address { get; set; }
        public string PostCode { get; set; }
        public string City { get; set; }
        public string Language { get; set; }
        public int? InvoiceCurrencyId { get; set; }
        public int? Priority { get; set; }
        public decimal? Products_Earning_Percentage { get; set; }
        public decimal? Hours_Earning_Percentage { get; set; }
        public decimal? Hours_Discount { get; set; }
        public decimal? Products_Discount { get; set; }
        public int Total { get; set; }
    }
}
