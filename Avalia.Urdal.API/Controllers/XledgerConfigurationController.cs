using Avalia.Urdal.API.Filters;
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
    public class XledgerConfigurationController : Controller
    {
        private readonly IDBRepository<XledgerConfiguration> _commonManipulations;
        public XledgerConfigurationController(IDBRepository<XledgerConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<XledgerConfiguration> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new XledgerConfiguration();
            }
            return obj;
        }


        [HttpPost]
        public async Task<ActionResult<XledgerConfiguration>> Post(XledgerConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                existingObj.InvoiceXledgerMail_Subject = obj.InvoiceXledgerMail_Subject;
                existingObj.InvoiceXledgerMail_Email = obj.InvoiceXledgerMail_Email;
                existingObj.InvoiceXledgerMail_Body = obj.InvoiceXledgerMail_Body;
                existingObj = await _commonManipulations.Update(existingObj);
            }


            return existingObj;
        }
    }
}
