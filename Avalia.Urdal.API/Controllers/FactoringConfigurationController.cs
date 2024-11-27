using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class FactoringConfigurationController : Controller
    {
        private readonly IDBRepository<FactoringConfiguration> _commonManipulations;
        public FactoringConfigurationController(IDBRepository<FactoringConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<FactoringConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new FactoringConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<FactoringConfiguration>> Post(FactoringConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.InvoiceFactoringMail_Subject = obj.InvoiceFactoringMail_Subject;
                existingObj.InvoiceFactoringMail_Email = obj.InvoiceFactoringMail_Email;
                existingObj.InvoiceFactoringMail_Body = obj.InvoiceFactoringMail_Body;
                existingObj.InvoiceFactoringSOAPUrl = obj.InvoiceFactoringSOAPUrl;
                existingObj.InvoiceFactoringSOAPAction = obj.InvoiceFactoringSOAPAction;
                existingObj.InvoiceFactoringSOAPAuthCode = obj.InvoiceFactoringSOAPAuthCode;
                existingObj.InvoiceFactoringSOAPClientId = obj.InvoiceFactoringSOAPClientId;
                existingObj = await _commonManipulations.Update(existingObj);
            }


            return existingObj;
        }
    }
}
