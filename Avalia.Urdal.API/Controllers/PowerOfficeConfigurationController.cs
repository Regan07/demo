using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PowerOfficeConfigurationController : ControllerBase
    {

        private readonly IDBRepository<PowerOfficeConfiguration> _dbRepository;

        public PowerOfficeConfigurationController(IDBRepository<PowerOfficeConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public ActionResult<PowerOfficeConfiguration> Get()
        {
            var record = _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new PowerOfficeConfiguration();
            }
            return record;
        }

        [HttpPost]
        public ActionResult<PowerOfficeConfiguration> Post(PowerOfficeConfiguration model)
        {
            var record = _dbRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                return _dbRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                return _dbRepository.Update(model);
            }
        }
    }
}
