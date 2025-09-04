using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Net.Http.Headers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ShipmentsController : ControllerBase
    {
        private readonly IShipmentServices _shipmentServices;
        public ShipmentsController(IShipmentServices shipmentServices)
        {
            _shipmentServices = shipmentServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Shipment>> Get()
        {
            return await _shipmentServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Shipment>> Get(int id)
        {
            var obj = await _shipmentServices.GetById(id);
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
            [FromServices] IPDOData<Shipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<Shipment>> Post(Shipment obj)
        {
            var newObj = await _shipmentServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Shipment>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _shipmentServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _shipmentServices.Update(obj, parameters);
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
            var obj = await _shipmentServices.GetById(id);
            if (obj != null)
            {
                return await _shipmentServices.Delete(obj);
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
                return await _shipmentServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
