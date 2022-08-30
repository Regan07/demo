using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderTypesController : ControllerBase
    {
        private readonly IDBRepository<OrderType> _commonManipulations;
        public OrderTypesController(IDBRepository<OrderType> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<OrderType>> Get()
        {
            return _commonManipulations.GetAll().OrderBy(x => x.Name).ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<OrderType> Get(int id)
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderType> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<OrderType> Post(OrderType obj)
        {
            var newObj = _commonManipulations.Add(obj);
            UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<OrderType> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

        private void UpdateDefaultListItem(OrderType obj)
        {

            if ((obj.IsDefault != null && (bool)obj.IsDefault) || (obj.IsServiceType != null && (bool)obj.IsServiceType))
            {
                var allRecords = _commonManipulations.GetMultiple(x => x.Id != obj.Id && ((x.IsDefault != null && (bool)x.IsDefault) || (obj.IsServiceType != null && (bool)obj.IsServiceType)));
                foreach (var item in allRecords)
                {
                    var param = new Dictionary<string, object>();
                    if (obj.IsDefault != null && (bool)obj.IsDefault)
                    {
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                    }
                    if (obj.IsServiceType != null && (bool)obj.IsServiceType)
                    {
                        param.Add(nameof(item.IsServiceType).ToLower(), false);
                    }
                    _commonManipulations.Update(item, param);
                }
            }
            /*if (obj.IsDefault != null && (bool)obj.IsDefault)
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
            }*/
        }
    }
}