using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EhfConfigurationController : ControllerBase
    {
        private readonly IDBRepository<EhfConfiguration> _dbRepository;

        public EhfConfigurationController(IDBRepository<EhfConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<ActionResult<EhfConfiguration>> Get()
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new EhfConfiguration();
            }
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<EhfConfiguration>> Post(EhfConfiguration model)
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                return await _dbRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                return await _dbRepository.Update(model);
            }
        }
    }
}
