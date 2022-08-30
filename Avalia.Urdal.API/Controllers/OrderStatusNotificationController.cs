using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderStatusNotificationController : ControllerBase
    {
        private readonly IDBRepository<OrderStatusNotification> _commonManipulations;
        public OrderStatusNotificationController(IDBRepository<OrderStatusNotification> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<OrderStatusNotification>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{defaultid}")]
        public ActionResult<OrderStatusNotification> Get(int defaultid)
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
        public ActionResult<OrderStatusNotification> Put(int defaultid, [FromBody] Dictionary<string, object> parameters)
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