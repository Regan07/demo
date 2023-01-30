using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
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
    public class OrderHistoriesController : ControllerBase
    {
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        public OrderHistoriesController(IDBRepository<OrderHistory> orderHistoriesRepository)
        {
            _orderHistoriesRepository = orderHistoriesRepository;
        }


        [HttpGet("{order_id}")]
        public async Task<IEnumerable<OrderHistory>> Get(int order_id)
        {
            var result = await _orderHistoriesRepository.GetMultiple(x => x.OrderId == order_id);
            return result.OrderByDescending(x => x.UpdatedOn);
        }
    }
}
