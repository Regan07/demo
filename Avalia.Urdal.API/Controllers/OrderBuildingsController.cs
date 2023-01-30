using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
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
        public async Task<IEnumerable<OrderBuilding>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderBuilding>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
            [FromServices] IPDOData<OrderBuilding> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderBuilding>> Post(
            [FromServices]IDBRepository<Order> orderRepository,
            [FromServices]IDBRepository<CustomerBuilding> customerBuildingRepository,
            [FromServices]IOrderOverviewServices orderOverviewServices,
            [FromServices]IDBRepository<Building> buildingsRepository,
            OrderBuilding obj)
        {
            var existingObj = await _dBRepository.GetSingle(x => x.Order_Id == obj.Order_Id && x.Building_Id == obj.Building_Id);
            if(existingObj == null)
            {
                var newObj = await _dBRepository.Add(obj);

                //check for building existence in customer
                var orderObj = await orderRepository.GetById(obj.Order_Id);
                if(orderObj != null)
                {
                    var customerBuilding = await customerBuildingRepository.GetSingle(x => x.Customer_Id == orderObj.CustomerId 
                                && x.Building_Id == obj.Building_Id);
                    if(customerBuilding == null)
                    {
                        customerBuilding = new CustomerBuilding();
                        customerBuilding.Building_Id = obj.Building_Id;
                        customerBuilding.Customer_Id = orderObj.CustomerId;
                        await customerBuildingRepository.Add(customerBuilding);
                    }

                    var buildingObj = await buildingsRepository.GetById(existingObj.Building_Id);
                    if(buildingObj != null && !string.IsNullOrEmpty(buildingObj.ProductGroupIds))
                    {
                        //need to add auto add products
                        await orderOverviewServices.AutoAddProductsToOrderOnCreation(orderObj, buildingObj);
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
        public async Task<ActionResult<OrderBuilding>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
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
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}