using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalEquipmentProductController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalEquipmentProduct> _commonManipulations;
        public OrderRentalEquipmentProductController(IDBRepository<OrderRentalEquipmentProduct> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipmentProduct>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderRentalEquipmentProduct> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Post(OrderRentalEquipmentProduct obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipmentProduct>> Put(
            [FromServices] IDBRepository<OrderOverview> _orderOverviewRepository,
            [FromServices] IDBRepository<OrderProduct> _orderProductRepository,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                //if this has orderoverview and update it
                var orderProducts = await _orderProductRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderProducts != null)
                {
                    foreach (var item in orderProducts)
                    {
                        item.Qty = newObj.Qty ?? 0;
                        item.Cost = newObj.PriceExVat;
                        item.Price = newObj.PriceExVat;
                        item.Comments = newObj.Comments;
                        await _orderProductRepository.Update(item);
                    }
                }

                var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.EquipmentRentalProductId != null
                                                    && x.EquipmentRentalProductId == newObj.Id && x.EquipmentRentalId == newObj.RentalId && (x.Invoice_Id == null || x.Invoice_Id == 0));
                if (orderOverviews != null)
                {
                    foreach (var item in orderOverviews)
                    {
                        item.Qty = newObj.Qty != null ? (decimal)newObj.Qty : 0;
                        item.To_Invoice = item.Qty;
                        item.Base_Price = newObj.PriceExVat ?? 0;
                        item.Net_Price = newObj.PriceExVat ?? 0;
                        item.Comments = newObj.Comments;
                        var orderOverviewObj = orderOverviewServices.DoAllSummingForOrderOverview(item);
                        await _orderOverviewRepository.Update(orderOverviewObj);
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
         [FromServices] IOrderRentalEquipmentServices orderRentalEquipmentServices,
         int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var rentalId = obj.RentalId;
                await _commonManipulations.Delete(obj);
                await orderRentalEquipmentServices.ReCalculateOrderRentalEquipmentPrice(rentalId);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
