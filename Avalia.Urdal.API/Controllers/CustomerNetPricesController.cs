using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerNetPricesController : ControllerBase
    {
        private readonly IDBRepository<CustomerNetPrice> _dBRepository;
        public CustomerNetPricesController(IDBRepository<CustomerNetPrice> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<CustomerNetPrice>> Get()
        {
            return await _dBRepository.GetAll();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerNetPrice>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
            [FromServices] IPDOData<CustomerNetPrice> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerNetPrice>> Post(CustomerNetPrice obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<IEnumerable<CustomerNetPrice>> BulkSave(
            int id, CustomerNetPriceBulkSave items)
        {
            List<CustomerNetPrice> result = new List<CustomerNetPrice>();
            if (items != null && items.Items != null)
            {
                foreach (var item in items.Items)
                {
                    item.CustomerId = id;
                    if (item.Id == 0)
                    {
                        var newObj = await _dBRepository.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var newObj = await _dBRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_for_sale_order/{orderid}/{productid}")]
        public async Task<ActionResult<CustomerNetPrice>> GetCustomerNetPriceForSaleOrder(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IOrderServices orderServices,
            int orderid, int productid)
        {
            var orderObj = await ordersRepository.GetById(orderid);
            if(orderObj != null)
            {
                return await orderServices.GetCustomerNetPriceForSaleOrder(orderObj, productid);
            }
            return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerNetPrice>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                await _dBRepository.Delete(obj);
                
                return true;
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