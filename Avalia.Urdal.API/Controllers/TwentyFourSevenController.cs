using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    // [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TwentyFourSevenController : ControllerBase
    {
        //private readonly IDBRepository<VismaConfiguration> _commonManipulations;
        private readonly ITwentyFourSevenServices _twentyFourSevenServices;
        public TwentyFourSevenController(ITwentyFourSevenServices twentyFourSevenServices)
        {
            _twentyFourSevenServices = twentyFourSevenServices;
        }

        [HttpGet]
        [Route("test")]
        public ActionResult Test()
        {
            return Ok("it is working!!!");
        }

        [HttpPost]
        [Route("authenticate")]
        public async Task<TwentyFourSevenAuthResult> Auth(TwentyFourSevenAuthModel authModel)
        {
            var identities = await _twentyFourSevenServices.GetIndentities(authModel);
            var authresult =  await _twentyFourSevenServices.Authenticate(authModel);
            await _twentyFourSevenServices.GetCompanies(authresult.SessionId);

            return authresult;
        }
    }
}
