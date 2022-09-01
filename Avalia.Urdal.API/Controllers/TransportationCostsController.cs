using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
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
    public class TransportationCostsController : ControllerBase
    {
        private readonly IDBRepository<TransportationCost> _commonManipulations;
        public TransportationCostsController(IDBRepository<TransportationCost> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<ActionResult<List<TransportationCost>>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TransportationCost>> Get(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<TransportationCost> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<TransportationCost>> Post(TransportationCost obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TransportationCost>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<TransportationCost> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Shipment == null) list[i].Shipment = 0;
                    if (list[i].Other == null) list[i].Other = 0;
                    if (list[i].Id != 0)
                    {
                        await _commonManipulations.Update(list[i]);
                    } else
                    {
                        await _commonManipulations.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpGet]
        [Route("get_price_values/{customerId}/{productGroupId}")]
        public async Task<ActionResult<TransportationCost>> GetShipmentAndOtherPrices(int customerId, int productGroupId)
        {
            var resultObj = await _commonManipulations.GetSingle(x => x.SupplierId == customerId && x.ProductGroupId == productGroupId);
            return resultObj;
        }
    }
}