using System.Collections.Generic;
using System.Linq;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerShipmentsController : ControllerBase
    {
        private readonly IDBRepository<CustomerShipment> _commonManipulations;
        public CustomerShipmentsController(IDBRepository<CustomerShipment> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<CustomerShipment>> Get()
        {
            return _commonManipulations.GetAll().OrderBy(x => x.Position).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<CustomerShipment> Get(int id)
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
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<CustomerShipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public ActionResult<CustomerShipment> Post(CustomerShipment obj)
        {
            var newObj = _commonManipulations.Add(obj);
            UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<CustomerShipment> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        private void UpdateDefaultListItem(CustomerShipment obj)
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