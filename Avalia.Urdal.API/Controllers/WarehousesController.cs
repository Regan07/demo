using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;

using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehousesController : ControllerBase
    {
        private readonly IDBRepository<Warehouse> _commonManipulations;
        public WarehousesController(IDBRepository<Warehouse> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<Warehouse>> Get()
        {
            return _commonManipulations.GetAll().Where(x=>x.IsActive).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<Warehouse> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query([FromServices] ITenantProvider tenantProvider, [FromServices] IPDOData<Warehouse> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<Warehouse> Post(Warehouse obj)
        {
            var newObj = _commonManipulations.Add(obj);
            UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Warehouse> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                UpdateDefaultListItem(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_warehouse_for_ccsheet_creation")]
        public ActionResult<List<Warehouse>> GetWarehouseForCCSheetCreation(
            [FromServices] IDBRepository<CCSheet> ccSheetRepo
            )
        {
            var ongoingSheets = ccSheetRepo.GetMultiple(x => x.Status.Equals(Constants.CCSHEET_STATE_ON_GOING)
                    || x.Status.Equals(Constants.CCSHEET_STATE_COUNTED)
                    || x.Status.Equals(Constants.CCSHEET_STATE_RECOUNT)
                    );
            List<int> ongoingWarehouseIds = new List<int>();
            if (ongoingSheets != null)
            {
                ongoingWarehouseIds = ongoingSheets.Select(x => x.WarehouseId).ToList();
            }
            var warehouses = _commonManipulations.GetMultiple(x => !ongoingWarehouseIds.Contains(x.Id));
            return warehouses;
        }

        private void UpdateDefaultListItem(Warehouse obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        _commonManipulations.Update(item, param);
                    }
                }
            }
        }
    }
}