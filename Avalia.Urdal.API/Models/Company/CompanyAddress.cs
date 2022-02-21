using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Models.Company
{
    public class CompanyAddress  
    {
        public string company_code { get; set; }
        public  string company_name { get; set; }
        public string company_address { get; set; }
        public string company_address_1 { get; set; }
        public string Zip { get; set; }
        public string Postal { get; set; }
        public string Phone { get; set; }
        public string WebSite { get; set; }
        public string Email { get; set; }
        public string company_No { get; set; }
        public string logo_url { get; set; }
    }
}
