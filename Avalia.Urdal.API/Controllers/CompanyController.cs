using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models.Company;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class CompanyController : ControllerBase
    {
        List<CompanyAddress> companyAddresses = new List<CompanyAddress>();
        public CompanyController()
        {
            companyAddresses.Add(new CompanyAddress
            {
                company_code = "urdal",
               company_name = "Foretaksregisteret",
               company_address= "Hallheimslien 10",
               company_address_1="",
               company_No= "NO 986 464 352 MVA",
               Email= "post@urdal.as",
               Phone= "5633 3340",
               Postal= "OLsvik",
               WebSite= "https://www.blik-blom.no",
               Zip= "1361",
               logo_url = "https://urdalapi.apphouse.no/images/logo.jpg"
            });

            companyAddresses.Add(new CompanyAddress
            {
                company_code = "blikra",
                company_address = "Grini Næringspark 12",
                company_address_1 = "",
                company_name = "Blikra & Søderblom AS",
                company_No = "974630214 MVA",
                Email = "firmapost@blik-blom.no",
                Phone = "67162020",
                Postal = "Østerås",
                WebSite = "https://www.blik-blom.no",
                Zip = "1361",
                logo_url = "https://blikraapi.digitool.no/images/digitool/blikra/logo.jpg"
            });

            companyAddresses.Add(new CompanyAddress
            {
                company_code = "romerike",
                company_address = "Grini Næringspark 12",
                company_address_1 = "",
                company_name = "Blikra & Søderblom AS",
                company_No = "974630214 MVA",
                Email = "firmapost@blik-blom.no",
                Phone = "67162020",
                Postal = "Østerås",
                WebSite = "https://www.blik-blom.no",
                Zip = "1361",
                logo_url = "https://romerikeapi.digitool.no/images/digitool/romerike/logo.jpg"
            });

            companyAddresses.Add(new CompanyAddress
            {
                company_code = "varmepumpe",
                company_address = "Roalinna 30 A",
                company_address_1 = "",
                company_name = "Varmepumpe & Service AS",
                company_No = "974630214 MVA",
                Email = "post@vogs.no",
                Phone = "97499000",
                Postal = "Roa",
                WebSite = "https://www.varmepumpeogservice.no",
                Zip = "2740",
                logo_url = "https://varmepumpeapi.digitool.no/images/digitool/varmepumpe/logo.jpg"
            });

            companyAddresses.Add(new CompanyAddress
            {
                company_code = "villa",
                company_address = "Grini Næringspark 12",
                company_address_1 = "",
                company_name = "Blikra & Søderblom AS",
                company_No = "974630214 MVA",
                Email = "firmapost@blik-blom.no",
                Phone = "67162020",
                Postal = "Østerås",
                WebSite = "https://www.blik-blom.no",
                Zip = "1361",
                logo_url = "https://villaapi.digitool.no/images/digitool/villa/logo.jpg"
            });

            
        }


        [HttpGet]
        [Route("get_company_info/{company_code}")]
        public ActionResult<CompanyAddress> GetCompanyAddress(string company_code)
        {
             

            return Ok(companyAddresses.Where(x=>x.company_code.ToLower()==company_code.ToLower()).FirstOrDefault());
        }


    }
    
}
