using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusListsController : ControllerBase
    {

        private readonly IDBRepository<OrderStatusList> _commonManipulations;
        private readonly IOrderStatusListRepository _orderStatusListRepository;
        public OrderStatusListsController(IDBRepository<OrderStatusList> commonManipulations, IOrderStatusListRepository orderStatusListRepository)
        {
            _commonManipulations = commonManipulations;
            _orderStatusListRepository = orderStatusListRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderStatusList>> Get()
        {
            var result = await _orderStatusListRepository.GetAll();

            result = result.OrderBy(x => x.Position);

            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderStatusList>> Get(int id)
        {
            var obj = await _orderStatusListRepository.GetById(id);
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
            [FromServices] IPDOData<OrderStatusList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderStatusList>> Post(OrderStatusList obj)
        {
            var newObj = await _orderStatusListRepository.Add(obj);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderStatusList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _orderStatusListRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _orderStatusListRepository.Update(obj, parameters);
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
            var obj = await _orderStatusListRepository.GetById(id);
            if (obj != null)
            {
                return await _orderStatusListRepository.Delete(obj);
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
            return await _orderStatusListRepository.DeleteMultiple(ids);
        }

       
    }
}
