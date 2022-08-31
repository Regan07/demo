using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]

    public class ListConfigurationController : ControllerBase
    {
        private readonly IDBRepository<ListConfiguration> _dbRepository;
        public ListConfigurationController(IDBRepository<ListConfiguration> dBRepository)
        {
            _dbRepository = dBRepository;
        }

        [HttpGet]
        [Route("get_by_module/{module}")]
        public async Task<ActionResult<ListConfiguration>> Get(string module)
        {
            var obj = await _dbRepository.GetSingle(x => x.Module == module);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        public async Task<ActionResult<ListConfiguration>> Put(ListConfiguration obj)
        {
            var listObj = await _dbRepository.GetSingle(x => x.Id == obj.Id);
            if (listObj != null)
            {
                var newObj = await _dbRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
