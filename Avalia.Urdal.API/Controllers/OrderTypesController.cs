using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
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
    public class OrderTypesController : ControllerBase
    {
        private readonly IOrderTypeServices _orderTypeServices;
        public OrderTypesController(
            IOrderTypeServices orderTypeServices)
        {
            _orderTypeServices = orderTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderType>> Get()
        {
            var result = await _orderTypeServices.GetAll();
            return result.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderType>> Get(int id)
        {
            var obj = await _orderTypeServices.GetById(id);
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
            [FromServices] IPDOData<OrderType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<OrderType>> GetActive(MultipleIntIds ids)
        {
            return await _orderTypeServices.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<OrderType>> Post(OrderType obj)
        {
            var newObj = await _orderTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _orderTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _orderTypeServices.Update(obj, parameters);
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
            var obj = await _orderTypeServices.GetById(id);
            if (obj != null)
            {
                return await _orderTypeServices.Delete(obj);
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
                return await _orderTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }

    }
}