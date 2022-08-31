using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountGroupsController : ControllerBase
    {
        private readonly IDBRepository<DiscountGroup> _commonManipulations;
        public DiscountGroupsController(IDBRepository<DiscountGroup> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public ActionResult<List<DiscountGroup>> Get()
        {
            return _commonManipulations.GetAll().ToList();
        }

        [HttpGet("{id}")]
        public ActionResult<DiscountGroup> Get(int id)
        {
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_by_product/{product_id}")]
        public ActionResult<DiscountGroup> GetByProduct(
            [FromServices]IDBRepository<Product> productsRepository,
            [FromServices]IDBRepository<ProductSupplier> productSupplierRepository,
            [FromServices]IDBRepository<Customer> customersRepository,
            int product_id)
        {
            DiscountGroup discountGroup = new DiscountGroup();
            var productObj = productsRepository.GetSingle(x => x.Id == product_id);
            if (productObj != null)
            {
                var mainSupplierObj = productSupplierRepository.GetSingle(x => x.ProductId == productObj.Id && x.IsMain);
                if(mainSupplierObj != null)
                {
                    var supplier = customersRepository.GetSingle(x => x.Id == mainSupplierObj.SupplierId);
                    if(supplier != null)
                    {
                        discountGroup = _commonManipulations.GetSingle(x => x.Group_Id == productObj.Group_Id
                            && x.CustomerPriority_Id == supplier.Priority);
                    }
                    
                }
            }
            if(discountGroup == null)
            {
                discountGroup = new DiscountGroup();
            }
            return discountGroup;
        }

        [HttpGet]
        [Route("get_by_product_for_order/{product_id}")]
        public ActionResult<DiscountGroup> GetByProductForOrder(
            [FromServices]IDBRepository<Product> productsRepository,
            [FromServices]IDBRepository<Order> ordersRepository,
            [FromServices]IDBRepository<Customer> customersRepository,
            int product_id, int order_id)
        {
            DiscountGroup discountGroup = new DiscountGroup();
            var productObj = productsRepository.GetSingle(x => x.Id == product_id);
            if (productObj != null)
            {
                var orderObj = ordersRepository.GetSingle(x => x.Id == order_id);
                if (orderObj != null)
                {
                    var supplier = customersRepository.GetSingle(x => x.Id == orderObj.CustomerId);
                    if (supplier != null)
                    {
                        discountGroup = _commonManipulations.GetSingle(x => x.Group_Id == productObj.Group_Id
                            && x.CustomerPriority_Id == supplier.Priority);
                    }

                }
            }
            if (discountGroup == null)
            {
                discountGroup = new DiscountGroup();
            }
            return discountGroup;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DiscountGroup> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public ActionResult<DiscountGroup> Post(DiscountGroup obj)
        {
            var existingObjs = _commonManipulations.GetAll();
            if(obj.Id == 0)
            {
                if (existingObjs.Any(x => x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                {
                    throw new Exception("This combination of group and customer already exists!");
                }
                var newObj = _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                if (existingObjs.Any(x => x.Id != obj.Id && x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                {
                    throw new Exception("This combination of group and customer already exists!");
                }
                var existingObj = _commonManipulations.GetSingle(x => x.Id == obj.Id);
                if (existingObj != null)
                {
                    var newObj = _commonManipulations.Update(obj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
        }

        [HttpPut("{id}")]
        public ActionResult<DiscountGroup> Put(int id, DiscountGroup obj)
        {
            var existingObjs = _commonManipulations.GetAll();
            if (existingObjs.Any(x => x.Id != id && x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
            {
                throw new Exception("This combination of group and customer already exists!");
            }
            var existingObj = _commonManipulations.GetSingle(x => x.Id == id);
            if (existingObj != null)
            {
                obj.Id = id;
                var newObj = _commonManipulations.Update(existingObj);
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
            var obj = _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _commonManipulations.Delete(obj);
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
                return _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}