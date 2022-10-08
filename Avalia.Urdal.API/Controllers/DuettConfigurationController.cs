using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Server.HttpSys;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DuettConfigurationController : ControllerBase
    {
        public DuettConfigurationController()
        {

        }

        /*[HttpGet]
        [Route("get_Key")]
        public async Task<ActionResult<string>> GetKey()
        {
        }*/
    }
}
