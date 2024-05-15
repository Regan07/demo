using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.CommonSettings;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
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
    public class ChecklistApiSettingsController : ControllerBase
    {
        private readonly IDBRepository<ChecklistApiSetting> _commonManipulations;
        public ChecklistApiSettingsController(IDBRepository<ChecklistApiSetting> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<ChecklistApiSetting>> Get()
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id != 0);
            return obj;
        }
    }
}