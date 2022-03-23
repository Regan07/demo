namespace Avalia.Urdal.API.Models
{
    public class ImportCustomer
    {
        //public  int Id { get; set; }
        public int Custom_Number { get; set; }
        public  string Name { get; set; }
        public  string Email { get; set; }
        public  string Phone { get; set; }
        public string Mobile { get; set; }
        public  string OrganizationNumber { get; set; }
        public string Address1 { get; set; }
        public string Address2 { get; set; }
        public string PostCode { get; set; }
        public string City { get; set; }
        public string Country { get; set; }
        public string InvoiceEmail { get; set; }

        public string ContactFirstName { get; set; }
        public string ContactLastName { get; set; }
        public string ContactMobile { get; set; }
        public string ContactPhone { get; set; }
        public string ContactEmail { get; set; }
        public bool IsSupplier { get; set; }
        public bool IsCustomer { get; set; }
    }
}
