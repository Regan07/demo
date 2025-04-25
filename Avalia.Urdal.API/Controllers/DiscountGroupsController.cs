using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DiscountGroupsController : ControllerBase
    {
        private readonly IDBRepository<DiscountGroup> _commonManipulations;
        private readonly IDBRepository<CustomerPriority> _customerPriorityRepo;
        public DiscountGroupsController(IDBRepository<DiscountGroup> commonManipulations,
            IDBRepository<CustomerPriority> customerPriorityRepo)
        {
            _commonManipulations = commonManipulations;
            _customerPriorityRepo = customerPriorityRepo;
        }

        [HttpGet]
        public async Task<IEnumerable<DiscountGroup>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DiscountGroup>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
        public async Task<ActionResult<DiscountGroup>> GetByProduct(
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<ProductSupplier> productSupplierRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            int product_id)
        {
            DiscountGroup discountGroup = new DiscountGroup();
            var productObj = await productsRepository.GetById(product_id);
            if (productObj != null)
            {
                var mainSupplierObj = await productSupplierRepository.GetSingle(x => x.ProductId == productObj.Id && x.IsMain);
                if (mainSupplierObj != null)
                {
                    var supplier = await customersRepository.GetById(mainSupplierObj.SupplierId);
                    if (supplier != null)
                    {
                        discountGroup = await _commonManipulations.GetSingle(x => x.Group_Id == productObj.Group_Id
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

        [HttpGet]
        [Route("get_by_product_for_order/{product_id}")]
        public async Task<ActionResult<DiscountGroup>> GetByProductForOrder(
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDBRepository<Customer> customersRepository,
            int product_id, int order_id)
        {
            DiscountGroup discountGroup = new DiscountGroup();
            var productObj = await productsRepository.GetById(product_id);
            if (productObj != null)
            {
                var orderObj = await ordersRepository.GetById(order_id);
                if (orderObj != null)
                {
                    var supplier = await customersRepository.GetById(orderObj.CustomerId);
                    if (supplier != null)
                    {
                        discountGroup = await _commonManipulations.GetSingle(x => x.Group_Id == productObj.Group_Id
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DiscountGroup>> Post(DiscountGroup obj)
        {
            if (obj.Id == 0)
            {
                var existingObjs = await _commonManipulations.GetSingle(x => x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);
                if (existingObjs != null)
                {
                    throw new Exception("This combination of group and customer already exists!");
                }
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                var existingObjs = await _commonManipulations.GetSingle(x => x.Id != obj.Id && x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);
                if (existingObjs != null)
                {
                    throw new Exception("This combination of group and customer already exists!");
                }
                var existingObj = await _commonManipulations.GetById(obj.Id);
                if (existingObj != null)
                {
                    var newObj = await _commonManipulations.Update(obj);
                    return newObj;
                }
                else
                {
                    return NotFound();
                }
            }
        }

        [HttpPost]
        [Route("sync_catalogs_to_shopify")]
        public async Task SyncCustomerPriorityAsCatalogs([FromServices] ISyncForIntegrations syncForIntegrations)
        {
            await syncForIntegrations.SyncAllCustomerPriorityAsCatalogs();
        }

        [HttpGet("has_pending_catalogs_to_shopify")]
        public async Task<bool> HasAnyPendingCatalogs()
        {
            var allPriorities = await _customerPriorityRepo.GetMultiple(x => (x.ShopifyPriceListId == null || x.ShopifyPriceListId == 0) || (x.ShopifyCatalogId == null || x.ShopifyCatalogId == 0));
            if (allPriorities == null) return true;
            return allPriorities.Any();
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkSave([FromBody] DiscountGroupModel discountGroupModel,
            [FromServices] ICustomerService customerServices,
            [FromServices] ISyncForIntegrations syncForIntegrations,
            [FromServices] IMapper mapper)
        {
            var existingObjs = (await _commonManipulations.GetAll()).ToList();
            var isUpdated = false;
            var objs = discountGroupModel.DiscountGroups;
            List<int> modifiedRecords = discountGroupModel.ModifiedRecords;
            if (objs != null && objs.Count > 0)
            {
                foreach(var obj in objs)
                {
                    if (obj.Id == 0)
                    {
                        if (existingObjs.Any(x => x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                        {
                            // No update - throw new Exception("This combination of group and customer already exists!");
                        } else
                        {
                            var newObj = await _commonManipulations.Add(obj);
                            modifiedRecords.Add(newObj.Id);

                            existingObjs.Add(newObj);
                        }
                    }
                    else
                    {
                        if (existingObjs.Any(x => x.Id != obj.Id && x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id))
                        {
                            // No update - throw new Exception("This combination of group and customer already exists!");
                        } else
                        {
                            var existingObj = await _commonManipulations.GetById(obj.Id);
                            if (existingObj != null)
                            {
                                var newObj = await _commonManipulations.Update(obj);
                            }
                        }
                    }
                }
                isUpdated = true;

                // Update customer earning and discount of matching group
                customerServices.UpdateDiscountAndEarning(Constants.PRODUCT);

                //sync to integrations!
                if (modifiedRecords != null && modifiedRecords.Any())
                {
                    var allModified = existingObjs.Where(x => modifiedRecords.Contains(x.Id));
                    if (allModified != null && allModified.Any())
                    {
                        await syncForIntegrations.On_DiscountGroupsDiscountUpdate(allModified.ToList());
                    }
                }
            }
            return isUpdated;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DiscountGroup>> Put(int id, DiscountGroup obj)
        {
            var existingObjs = await _commonManipulations.GetSingle(x => x.Id != id && x.Group_Id == obj.Group_Id && x.CustomerPriority_Id == obj.CustomerPriority_Id);
            if (existingObjs != null)
            {
                throw new Exception("This combination of group and customer already exists!");
            }
            var existingObj = await _commonManipulations.GetById(id);
            if (existingObj != null)
            {
                obj.Id = id;
                var newObj = await _commonManipulations.Update(existingObj);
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
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}