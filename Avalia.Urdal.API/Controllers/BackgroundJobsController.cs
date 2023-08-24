using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class BackgroundJobsController : ControllerBase
    {
        private readonly IDBRepository<BackgroundJob> _commonManipulations;
        public BackgroundJobsController(IDBRepository<BackgroundJob> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IEnumerable<BackgroundJobViewModel>> Get([FromServices] IDBRepository<User> userRepository, BackgroundJobFilterModel filterModel)
        {
            var result = new List<BackgroundJobViewModel>();
            var backgroundJobs = await _commonManipulations.GetAll();

            if (filterModel != null)
            {
                if (filterModel.CreatedBy != null && filterModel.CreatedBy.Count > 0)
                {
                    backgroundJobs = backgroundJobs.Where(x => filterModel.CreatedBy.Contains(x.CreatedBy ?? 0));
                }

                if (filterModel.Status != null && filterModel.Status.Count > 0)
                {
                    backgroundJobs = backgroundJobs.Where(x => filterModel.Status.Contains(x.Status));
                }

                if (filterModel.Action != null && filterModel.Action.Count > 0)
                {
                    backgroundJobs = backgroundJobs.Where(x => filterModel.Action.Contains(x.Action));
                }
            }

            if (backgroundJobs != null && backgroundJobs.Count() > 0)
            {
                result = JsonConvert.DeserializeObject<List<BackgroundJobViewModel>>(JsonConvert.SerializeObject(backgroundJobs));
                var allUsers = await userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

                foreach (var job in result)
                {
                    var createdByUser = allUsers.FirstOrDefault(x => x.Id == job.CreatedBy);
                    if (createdByUser != null)
                    {
                        job.CreatedBy_Name = createdByUser.Name;
                    }
                }
            }

            result = result.OrderByDescending(x => x.CreatedAt).ToList();

            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<BackgroundJob>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<BackgroundJob> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<BackgroundJob>> Post(
            [FromServices] IBackgroundJobServices backgroundJobServices,
            BackgroundJobDetailModel obj)
        {
            var newObj = await backgroundJobServices.AddNewJob(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<BackgroundJob>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}