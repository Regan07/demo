//using Avalia.Urdal.API.Filters;
//using Avalia.Urdal.DAL.Interfaces;
//using Avalia.Urdal.DAL.Models;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using System.Collections.Generic;
//using System.Threading.Tasks;

//namespace Avalia.Urdal.API.Controllers
//{
//    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
//    [ServiceFilter(typeof(WebVersionCheckingFilter))]
//    [Route("api/[controller]")]
//    [ApiController]
//    public class OrderStatusNotificationController : ControllerBase
//    {
//        private readonly IDBRepository<OrderStatusNotification> _commonManipulations;
//        public OrderStatusNotificationController(IDBRepository<OrderStatusNotification> commonManipulations)
//        {
//            _commonManipulations = commonManipulations;
//        }

//        [HttpGet]
//        public async Task<IEnumerable<OrderStatusNotification>> Get()
//        {
//            return await _commonManipulations.GetAll();
//        }

//        [HttpGet("{defaultid}")]
//        public async Task<ActionResult<OrderStatusNotification>> Get(int defaultid)
//        {
//            var obj = await _commonManipulations.GetSingle(x => x.DefaultId == defaultid);
//            if (obj != null)
//            {
//                return obj;
//            }
//            else
//            {
//                return NotFound();
//            }
//        }


//        [HttpPut("{defaultid}")]
//        public async Task<ActionResult<OrderStatusNotification>> Put(int defaultid, [FromBody] Dictionary<string, object> parameters)
//        {
//            var obj = await _commonManipulations.GetSingle(x => x.DefaultId == defaultid);
//            if (obj != null)
//            {
//                var newObj = await _commonManipulations.Update(obj, parameters);
//                return newObj;
//            }
//            else
//            {
//                return NotFound();
//            }
//        }

//    }
//}