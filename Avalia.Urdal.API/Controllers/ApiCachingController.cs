using Avalia.Urdal.BLL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ApiCachingController : ControllerBase
    {
        private readonly ICachingServices _cachingServices;
        public ApiCachingController(ICachingServices cachingServices)
        {
            _cachingServices = cachingServices;
        }

        [HttpPost]
        [Route("clear_all_caching")]
        public async Task<ActionResult<bool>> DeleteAllCaching()
        {
            await _cachingServices.ClearAllCacheKeys();
            return true;
        }

    }
}
