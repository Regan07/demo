using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CoBuilderConfigurationController : ControllerBase
    {
        private readonly IDBRepository<CoBuilderConfiguration> _dbRepository;

        public CoBuilderConfigurationController(IDBRepository<CoBuilderConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<ActionResult<CoBuilderConfiguration>> Get()
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new CoBuilderConfiguration();
            }
            return record;
        }

        [HttpPost]
        public async Task<ActionResult<CoBuilderConfiguration>> Post(CoBuilderConfiguration model)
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
