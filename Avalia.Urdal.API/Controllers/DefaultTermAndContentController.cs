using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
    public class DefaultTermAndContentController : ControllerBase
    {

        private readonly IDBRepository<DefaultTermAndContent> _commonManipulations;
        public DefaultTermAndContentController(IDBRepository<DefaultTermAndContent> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<DefaultTermAndContent>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DefaultTermAndContent>> Get(int id)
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
        [Route("get_multiple_by_location")]
        public async Task<IEnumerable<DefaultTermAndContent>> GetMultiple([FromBody] List<int> location_ids)
        {
            var objs = await _commonManipulations.GetMultiple(x => location_ids.Contains(x.LocationId));
            return objs;
        }

        [HttpPost]
        [Route("get_default_by_location")]
        public async Task<IEnumerable<DefaultTermAndContent>> GetDefault([FromBody] List<int> location_ids)
        {
            var objs = await _commonManipulations.GetMultiple(x => location_ids.Contains(x.LocationId) && x.IsDefault == true && x.IsActive == true);
            return objs;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DefaultTermAndContent> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DefaultTermAndContent>> Post(DefaultTermAndContent obj)
        {
            var newObj = await _commonManipulations.GetSingle(x => x.Id == obj.Id);
            if (newObj != null)
            {
                newObj = await _commonManipulations.Update(obj);
            }
            else
            {
                newObj = await _commonManipulations.Add(obj);
            }

            await UpdateDefaultListItem(newObj, newObj.ModuleId ?? 0);
            return newObj;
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

        private async Task UpdateDefaultListItem(DefaultTermAndContent obj, int moduleid)
        {

            if (obj.IsDefault == true)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.Id != obj.Id 
                                                                            && x.IsDefault == true 
                                                                            && x.ModuleId == moduleid 
                                                                            && x.LocationId != 1 
                                                                            && x.LocationId != 3);
                foreach (var item in allRecords)
                {
                    var param = new Dictionary<string, object>();
                    if (obj.IsDefault == true)
                    {
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                    }
                    
                    await _commonManipulations.Update(item, param);
                }
            }
        }

    }
}
