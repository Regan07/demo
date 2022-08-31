using Avalia.Urdal.API.Models.CoBuilder;
using Avalia.Urdal.API.Services.CoBuilder;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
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
