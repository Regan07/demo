using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemConfiguration_V2Controller : ControllerBase
    {
        private readonly IDBRepository<SystemConfiguration_V2> _dbRepository;
        public SystemConfiguration_V2Controller (IDBRepository<SystemConfiguration_V2> dbRepository)
        {
            _dbRepository = dbRepository;
        }
        [HttpGet]
        public async Task<IEnumerable<SystemConfiguration_V2>> Get()
        {
            var result = await _dbRepository.GetAll();
            return result;
        }
    }
}
