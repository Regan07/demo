using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WarehouseOrderHistoriesController : ControllerBase
    {
        private readonly IDBRepository<WarehouseOrderHistory> _orderHistoriesRepository;
        public WarehouseOrderHistoriesController(IDBRepository<WarehouseOrderHistory> orderHistoriesRepository)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
        }


        [HttpGet("{order_id}")]
        public async Task<IEnumerable<WarehouseOrderHistory>> Get(int order_id)
        {
            var result = await _orderHistoriesRepository.GetMultiple(x => x.OrderId == order_id);
            return result.OrderByDescending(x => x.UpdatedOn);
        }
    }
}
