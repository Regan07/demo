using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderEquipmentsController : ControllerBase
    {
        private readonly IDBRepository<OrderEquipment> _dBRepository;
        public OrderEquipmentsController(IDBRepository<OrderEquipment> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderEquipment>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderEquipment>> Get(int id)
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
            [FromServices] IPDOData<OrderEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderEquipment>> Post(
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IDBRepository<Equipment> equipmentsRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
            OrderEquipment obj, bool dont_add_orderlines = false)
        {
            //add equipment building to order building if not already exists
            var newObj = await _dBRepository.Add(obj);
            var equipment = await equipmentsRepository.GetById(obj.Equipment_Id);
            if (equipment != null)
            {
                if (equipment.Building_Id != null)
                {
                    var orderBuildingObj = await orderBuildingRepository.GetSingle(x => x.Order_Id == newObj.Order_Id && x.Building_Id == equipment.Building_Id);
                    if (orderBuildingObj == null)
                    {
                        orderBuildingObj = new OrderBuilding();
                        orderBuildingObj.Building_Id = (int)equipment.Building_Id;
                        orderBuildingObj.Order_Id = newObj.Order_Id;
                        await orderBuildingRepository.Add(orderBuildingObj);
                    }
                }

                if (!dont_add_orderlines && !equipment.AvailableForRental)
                {
                    //include the equipment products to orderoverview
                    var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                    var userId = authServices.GetUserId();
                    await orderOverviewServices.AddProductsToOrderFromEquipment(newObj.Equipment_Id, newObj.Order_Id, allProducts.ToList(), userId);
                }
            }

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderEquipment>> Put(
            [FromServices] IDBRepository<Equipment> equipmentsRepository,
            [FromServices] IDBRepository<OrderBuilding> orderBuildingRepository,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                //add equipment building to order building if not already exists
                var equipment = await equipmentsRepository.GetById(newObj.Equipment_Id);
                if (equipment.Building_Id != null)
                {
                    var orderBuildingObj = await orderBuildingRepository.GetSingle(x => x.Order_Id == newObj.Order_Id && x.Building_Id == equipment.Building_Id);
                    if (orderBuildingObj == null)
                    {
                        orderBuildingObj = new OrderBuilding();
                        orderBuildingObj.Building_Id = (int)equipment.Building_Id;
                        orderBuildingObj.Order_Id = newObj.Order_Id;
                        await orderBuildingRepository.Add(orderBuildingObj);
                    }
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Route("update_status")]
        public async Task<ActionResult<bool>> UpdateStatus(OrderEquipment model)
        {
            var obj = await _dBRepository.GetSingle(x => x.Order_Id == model.Order_Id && x.Equipment_Id == model.Equipment_Id);
            if (obj != null)
            {
                obj.StatusId = model.StatusId;
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id, int order_id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Equipment_Id == id && x.Order_Id == order_id);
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
        [Route("delete_multiple/{order_id}")]
        public async Task<ActionResult<bool>> DeleteMultiple(int order_id, MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => x.Order_Id == order_id && ids.ids.Contains(x.Equipment_Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}