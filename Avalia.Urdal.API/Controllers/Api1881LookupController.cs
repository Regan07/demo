using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class Api1881LookupController : ControllerBase
    {
        private readonly IApi1881Services _api1881Services;
        public Api1881LookupController(IApi1881Services api1881Services)
        {
            _api1881Services = api1881Services;
        }

        [HttpGet]
        [Route("get_contacts/{phonenumber}")]
        public async Task<ActionResult<List<Api1881Contact>>> GetContacts(string phonenumber)
        {
            string ipAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            var contacts = await _api1881Services.GetContacts(phonenumber, ipAddress);
            return contacts;
        }

        [HttpGet]
        [Route("search")]
        public async Task<ActionResult<List<Api1881Contact>>> SearchContacts([FromQuery] string name)
        {
            string ipAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            var contacts = await _api1881Services.SearchContactsByName(name, ipAddress);
            return contacts;
        }

        [HttpGet]
        [Route("get_contact/{id}")]
        public async Task<ActionResult<Api1881Contact>> GetContactById(string id)
        {
            string ipAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            var contact = await _api1881Services.GetContactById(id, ipAddress);
            return contact;
        }
    }
}