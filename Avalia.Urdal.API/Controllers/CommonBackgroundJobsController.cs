using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
    public class CommonBackgroundJobsController : ControllerBase
    {

        private readonly IDBRepository<CommonBackgroundJob> _commonBackgroundJobsRepository;
        private readonly IAuthServices _authServices;
        public CommonBackgroundJobsController(IDBRepository<CommonBackgroundJob> commonBackgroundJobsRepository,
            IAuthServices authServices)
        {
            _commonBackgroundJobsRepository = commonBackgroundJobsRepository;
            _authServices = authServices;
        }

        [HttpGet]
        [Route("get_available_job/{module_id}")]
        public async Task<ActionResult<CommonBackgroundJob>> GetAvailableJob(int module_id)
        {
            var userId = _authServices.GetUserId();
            var backGroundJob = await _commonBackgroundJobsRepository.GetSingle(x => x.ModuleId == module_id && x.CreatedBy == userId && x.IsSeen == false);
            return backGroundJob;
        }

        [HttpGet]
        [Route("set_job_as_seen/{id}")]
        public async Task<ActionResult<CommonBackgroundJob>> SetJobAsSeen(int id)
        {
            var obj = await _commonBackgroundJobsRepository.GetById(id);
            if(obj != null)
            {
                obj.IsSeen = true;
                return await _commonBackgroundJobsRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
