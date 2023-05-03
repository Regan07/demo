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
    public class CitiesController : ControllerBase
    {
        private readonly IDBRepository<City> _dBRepository;

        public CitiesController(IDBRepository<City> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        [Route("get_by_post/{id}")]
        public async Task<ActionResult<City>> Get(string id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Post_Number == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return null;
            }
        }
    }
}
