using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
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
    public class CustomerEearningAndDiscountsController : ControllerBase
    {
        private readonly IDBRepository<CustomerEearningAndDiscount> _dBRepository;
        public CustomerEearningAndDiscountsController(IDBRepository<CustomerEearningAndDiscount> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<CustomerEearningAndDiscount>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_customer/{customer_id}")]
        public async Task<IEnumerable<CustomerEearningAndDiscount>> GetByCustomer(int customer_id, bool isglobal,
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<DiscountGroup> discountGroupRepository)
        {
            var allValues = await _dBRepository.GetMultiple(x => x.CustomerId == customer_id);
            //if (isglobal)
            //{
            //    List<CustomerEearningAndDiscount> earningAndDiscounts = new List<CustomerEearningAndDiscount>();
            //    var customerObj = await customerRepository.GetById(customer_id);
            //    if (customerObj != null)
            //    {
            //        var allGlobalSettings = await discountGroupRepository.GetMultiple(x => x.CustomerPriority_Id == customerObj.Priority);
            //        if (allGlobalSettings != null)
            //        {
            //            foreach (var item in allGlobalSettings)
            //            {
            //                if (item.Group_Id > 0)
            //                {
            //                    string groups = $"[{item.Group_Id}]";
            //                    if (item.Margin != null && item.Margin > 0)
            //                    {
            //                        earningAndDiscounts.Add(new CustomerEearningAndDiscount() { CustomerId = customer_id, EarningOrDiscountType = Constants.PRICING_MARGIN, GroupIds = groups, ModuleType = Constants.PRODUCT, PercentageValue = item.Margin });
            //                    }
            //                    else if (item.Discount != null && item.Discount > 0)
            //                    {
            //                        earningAndDiscounts.Add(new CustomerEearningAndDiscount() { CustomerId = customer_id, EarningOrDiscountType = Constants.DISCOUNT, GroupIds = groups, ModuleType = Constants.PRODUCT, PercentageValue = item.Discount });
            //                    }
            //                }
            //            }
            //        }
            //    }
            //    var excludeProductsItems = allValues.Where(x => x.ModuleType != Constants.PRODUCT);
            //    earningAndDiscounts.AddRange(excludeProductsItems.ToList());
            //    return earningAndDiscounts;
            //}
            return allValues;
        }

        [HttpPost]
        public async Task<ActionResult<CustomerEearningAndDiscount>> Post(CustomerEearningAndDiscount obj)
        {
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("bulk_save/{customer_id}")]
        public async Task<ActionResult<bool>> BulkUpdate(int customer_id, [FromBody] List<CustomerEearningAndDiscount> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    list[i].CustomerId = customer_id;
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CustomerEearningAndDiscount>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
