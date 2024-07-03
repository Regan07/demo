using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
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
    public class WarehouseLocationGroupsController : ControllerBase
    {
        private readonly IDBRepository<WarehouseLocationGroup> _commonManipulations;
        public WarehouseLocationGroupsController(IDBRepository<WarehouseLocationGroup> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<WarehouseLocationGroup>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WarehouseLocationGroup>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<WarehouseLocationGroup> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<WarehouseLocationGroup>> Post(WarehouseLocationGroup obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<WarehouseLocationGroup>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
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

        [HttpGet]
        [Route("get_location_groups_for_ccsheet")] // To Get only Locations that are not existing in on going ccsheet
        public async Task<IEnumerable<WarehouseLocationGroup>> GetWarehouseLocationGroupsForCcsheet(
            [FromServices] IDBRepository<CCSheet> ccsheetRepository)
        {
            var locationGroups = await _commonManipulations.GetAll();
            var ongoingCCsheets = await ccsheetRepository.GetMultiple(x => x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING));
            List<int> ccsheetOngoingLocationGroups = new List<int>();
            if (ongoingCCsheets != null && ongoingCCsheets.Count() > 0)
            {
                foreach (CCSheet ccsheet in ongoingCCsheets)
                {
                    if (!string.IsNullOrEmpty(ccsheet.GroupIds))
                    {
                        var ccsheetLocationGroupIds = JsonConvert.DeserializeObject<List<int>>(ccsheet.GroupIds);
                        if (ccsheetLocationGroupIds != null && ccsheetLocationGroupIds.Count() > 0)
                        {
                            ccsheetOngoingLocationGroups.AddRange(ccsheetLocationGroupIds);
                        }
                    }
                }
            }
            return locationGroups.Where(x => !ccsheetOngoingLocationGroups.Contains(x.Id)).ToList().OrderBy(x => x.Name);
        }
        private async Task UpdateDefaultListItem(WarehouseLocationGroup obj)
        {

            if ((bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}
