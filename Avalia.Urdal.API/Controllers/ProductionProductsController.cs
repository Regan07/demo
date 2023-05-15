using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models.Production;
using Avalia.Urdal.API.Services.Production;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductionProductsController : ControllerBase
    {
        private readonly IDBRepository<ProductionProduct> _commonManipulations;

        public ProductionProductsController(IDBRepository<ProductionProduct> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionProduct>> GetAsync()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_order/{id}")]
        public async Task<IEnumerable<ProductionProduct>> GetByOrderAsync(int id)//Order Id
        {
            var orderItems = await _commonManipulations.GetMultiple(x => x.Order_Id == id);
            return orderItems;
        }

        [HttpGet]
        [Route("get_defect_comments/{id}/{productId}")]
        public async Task<ActionResult<ProductionProduct>> GetDefectCommentsAsync(int id, int productId)
        {
            var orderItem = await _commonManipulations.GetSingle(x => x.Order_Id == id && x.Product_Id == productId);
            return orderItem;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionProduct>> GetAsync(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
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
        [Route("get_stock_availability/{order_id}")]
        public async Task<ActionResult<List<StockAvailabilityModel>>> GetStockAvailableAsync(
            [FromServices] IProductionOrderServices productionOrderServices,
            int order_id)
        {
            return await productionOrderServices.GetStockAvailabilities(order_id);
        }

        [HttpPost]
        public async Task<ActionResult<ProductionProduct>> Post(ProductionProduct obj)
        {
            if (obj.Id == 0)
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
            else
            {
                var newObj = await _commonManipulations.Update(obj, new Dictionary<string, object>());
                return newObj;
            }

        }

        [HttpPost]
        [Route("bulk_save/{id}")]
        public async Task<ActionResult<List<ProductionProduct>>> BulkSaveAsync(int id, ProductionProductBulkSave objs)
        {
            List<ProductionProduct> result = new List<ProductionProduct>();
            if (objs != null && objs.Items != null)
            {
                foreach (var item in objs.Items)
                {
                    if (item.Id == 0)
                    {
                        item.Order_Id = id;
                        var newObj = await _commonManipulations.Add(item);
                        result.Add(newObj);
                    }
                    else
                    {
                        var updatedObj = await _commonManipulations.Update(item, new Dictionary<string, object>());
                        result.Add(updatedObj);
                    }
                }
            }

            return result;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
