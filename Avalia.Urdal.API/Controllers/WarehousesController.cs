using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesController : ControllerBase
    {
        private readonly IDBRepository<Warehouse> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<User> _userManipulations;
        public WarehousesController(IDBRepository<Warehouse> commonManipulations,
            IAuthServices authServices,
            IDBRepository<User> userManipulations)
        {
            _commonManipulations = commonManipulations;
            _userManipulations = userManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<ActionResult<List<Warehouse>>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.Where(x => x.IsActive).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Warehouse>> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Warehouse> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpGet]
        [Route("get_my_warehouses")]
        public async Task<ActionResult<List<Warehouse>>> GetWarehouses()
        {
            return await GetMyWarehouses();
        }

        [HttpPost]
        public async Task<ActionResult<Warehouse>> Post(Warehouse obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Warehouse>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
        [Route("get_warehouse_for_ccsheet_creation")]
        public async Task<IEnumerable<Warehouse>> GetWarehouseForCCSheetCreation(
            [FromServices] IDBRepository<CCSheet> ccSheetRepo
            )
        {
            var ongoingSheets = await ccSheetRepo.GetMultiple(x => (x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING)
                    || x.Status.Equals(Constants.CCSHEET_STATE_COUNTED)
                    || x.Status.Equals(Constants.CCSHEET_STATE_RECOUNT)) && x.ProductGroupIds == null && x.LocationIds == null
                    );
            List<int> ongoingWarehouseIds = new List<int>();
            if (ongoingSheets != null)
            {
                ongoingWarehouseIds = ongoingSheets.Select(x => x.WarehouseId).ToList();
            }
            var warehouses = await GetMyWarehouses();
            warehouses = warehouses.Where(x => !ongoingWarehouseIds.Contains(x.Id)).ToList();
            return warehouses;
        }

        private async Task UpdateDefaultListItem(Warehouse obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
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
        private async Task<List<Warehouse>> GetMyWarehouses ()
        {
            var result = await _commonManipulations.GetMultiple(x => x.IsActive);
            var currentUserId = _authServices.GetUserId();
            var userObj = await _userManipulations.GetSingle(x => x.Id == currentUserId);
            if (userObj != null && userObj.DepartmentId != null)
            {
                result = result.Where(x => string.IsNullOrEmpty(x.DepartmentIds) || JsonConvert.DeserializeObject<List<int>>(x.DepartmentIds).Contains((int)userObj.DepartmentId));
                return result.OrderBy(x => x.Name).ToList();
            }

            return new List<Warehouse>();
        }
    }
}