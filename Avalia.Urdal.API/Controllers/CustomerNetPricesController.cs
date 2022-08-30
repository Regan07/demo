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
        public ActionResult<List<CustomerNetPrice>> Get()
        {
            return _dBRepository.GetAll();
        }


        [HttpGet("{id}")]
        public ActionResult<CustomerNetPrice> Get(int id)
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
            [FromServices] IPDOData<CustomerNetPrice> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPost]
        public ActionResult<CustomerNetPrice> Post(CustomerNetPrice obj)
        {
            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public ActionResult<List<CustomerNetPrice>> BulkSave(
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
                        var newObj = _dBRepository.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var newObj = _dBRepository.Update(item);
                        result.Add(newObj);
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_for_sale_order/{orderid}/{productid}")]
        public ActionResult<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IOrderServices orderServices,
            int orderid, int productid)
        {
            var orderObj = ordersRepository.GetById(orderid);
            if(orderObj != null)
            {
                return orderServices.GetCustomerNetPriceForSaleOrder(orderObj, productid);
            }
            return null;
        }

        [HttpPut("{id}")]
        public ActionResult<CustomerNetPrice> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
                _dBRepository.Delete(obj);
                
                return true;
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