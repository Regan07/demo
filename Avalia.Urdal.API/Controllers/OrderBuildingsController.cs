using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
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
    public class OrderBuildingsController : ControllerBase
    {
        private readonly IDBRepository<OrderBuilding> _dBRepository;
        public OrderBuildingsController(IDBRepository<OrderBuilding> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public ActionResult<List<OrderBuilding>> Get()
        {
            return _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<OrderBuilding> Get(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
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
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderBuilding> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<OrderBuilding> Post(
            [FromServices]IDBRepository<Order> orderRepository,
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepository,
            OrderBuilding obj)
        {
            var existingObj = _dBRepository.GetSingle(x => x.Order_Id == obj.Order_Id && x.Building_Id == obj.Building_Id);
            if(existingObj == null)
            {
                var newObj = _dBRepository.Add(obj);

                //check for building existence in customer
                var orderObj = orderRepository.GetSingle(x => x.Id == obj.Order_Id);
                if(orderObj != null)
                {
                    var customerBuilding = customerBuildingRepository.GetSingle(x => x.Customer_Id == orderObj.CustomerId 
                                && x.Building_Id == obj.Building_Id);
                    if(customerBuilding == null)
                    {
                        customerBuilding = new CustomerBuilding();
                        customerBuilding.Building_Id = obj.Building_Id;
                        customerBuilding.Customer_Id = orderObj.CustomerId;
                        customerBuildingRepository.Add(customerBuilding);
                    }
                }
                return newObj;
            }
            else
            {
                return existingObj;
            }
            
        }

        [HttpPut("{id}")]
        public ActionResult<OrderBuilding> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}