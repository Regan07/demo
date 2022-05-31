using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusController : ControllerBase
    {
        private readonly IDBRepository<OrderStatus> _commonManipulations;
        public OrderStatusController(IDBRepository<OrderStatus> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<OrderStatus>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{defaultid}")]
        public ActionResult<OrderStatus> Get(int defaultid)
        {
            var obj = _commonManipulations.GetSingle(x => x.DefaultId == defaultid);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPut("{defaultid}")]
        public ActionResult<OrderStatus> Put(int defaultid, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _commonManipulations.GetSingle(x => x.DefaultId == defaultid);
            if (obj != null)
            {
                var newObj = _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

    }
}