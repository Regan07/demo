using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectEarningAndDiscountsController : ControllerBase
    {
        private readonly IDBRepository<ProjectEarningAndDiscount> _dBRepository;
        public ProjectEarningAndDiscountsController(IDBRepository<ProjectEarningAndDiscount> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<ProjectEarningAndDiscount>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_project/{project_id}")]
        public async Task<IEnumerable<ProjectEarningAndDiscount>> GetByOffer(int project_id)
        {
            return await _dBRepository.GetMultiple(x => x.ProjectId == project_id);
        }

        [HttpPost]
        public async Task<ActionResult<ProjectEarningAndDiscount>> Post(ProjectEarningAndDiscount obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{project_id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int project_id, [FromBody] List<ProjectEarningAndDiscount> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].ProjectId = project_id;
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProjectEarningAndDiscount>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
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
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
