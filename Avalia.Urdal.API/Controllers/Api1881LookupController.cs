using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
        public async Task<ActionResult<List<Api1881Contact>>> GetContacts(
            // [FromServices] IDBRepository<Compan> contactsRepository,
            string phonenumber)
        {
            // var existingContacts = contactsRepository.GetAll();
            string ipAddress = Request.HttpContext.Connection.RemoteIpAddress.ToString();
            var contacts = await _api1881Services.GetContacts(phonenumber, ipAddress);
            /*foreach (var contact in contacts)
            {
                var existingObj = existingContacts.FirstOrDefault(x => x.Name == contact.name);
                if (existingObj != null)
                {
                    contact.namealreadyexists = true;
                }
            }*/
            return contacts;
        }
    }
}