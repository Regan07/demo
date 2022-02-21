namespace Avalia.Urdal.API.Models.Company
{
    public interface ICompanyAddress
    {
          string company_name { get; set; }
          string company_address { get; set; }
        string company_address_1 { get; set; }
        string Zip { get; set; }
        string Postal { get; set; }
        string Phone { get; set; }
        string WebSite { get; set; }
        string Email { get; set; }
        string company_No { get; set; }
    }
}
