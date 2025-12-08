using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReginnController : ControllerBase
    {
        private readonly IReginnServices _reginnService;

        public ReginnController(
            IReginnServices ReginnService
        )
        {
            _reginnService = ReginnService;
        }

        //Get method 
        //To find assets by serial number
        [HttpGet("find_machine")]
        public async Task<ReginnMachine_Machine_Result> FindMachine(
            [FromQuery] string registration_tag, string serial_number)
        {
            // Validate inputs
            if (!string.IsNullOrEmpty(serial_number) && !string.IsNullOrEmpty(registration_tag))
            {
                return await _reginnService.FindMachine(registration_tag, serial_number);
            }
            return new ReginnMachine_Machine_Result();
        }
    }
}
