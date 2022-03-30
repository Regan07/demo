using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderPlansController : ControllerBase
    {
        private readonly IDBRepository<OrderPlan> _dBRepository;
        public OrderPlansController(IDBRepository<OrderPlan> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet("{order_id}")]
        public ActionResult<List<OrderPlan>> GetPlans(int order_id)
        {
            return _dBRepository.GetMultiple(x =>x.OrderId == order_id);
        }

        [HttpPost]
        public ActionResult<OrderPlan> Post(OrderPlan model)
        {
            var existingObj = _dBRepository.GetSingle(x => x.OrderId == model.OrderId && x.DateOn.Date == model.DateOn.Date);
            if(existingObj == null)
            {
                return _dBRepository.Add(model);
            }
            else
            {
                model.Id = existingObj.Id;
                return _dBRepository.Update(model);
            }
        }

    }
}
