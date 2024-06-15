using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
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
    public class TaskModuleSettingController : ControllerBase
    {
        private readonly IDBRepository<TaskModuleSetting> _dBRepository;
        public TaskModuleSettingController(IDBRepository<TaskModuleSetting> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<ActionResult<TaskModuleSetting>> Get()
        {
            return await _dBRepository.GetSingle(x => x.Id != 0);
        }

        [HttpPost]
        public async Task<ActionResult<TaskModuleSetting>> Post(
            TaskModuleSetting model)
        {
            var record = await _dBRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                record = await _dBRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                record = await _dBRepository.Update(model);
            }

            return record;
        }
    }
}
