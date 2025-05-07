using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferEquipmentsController : ControllerBase
    {
        private readonly IDBRepository<OfferEquipment> _dBRepository;
        public OfferEquipmentsController(IDBRepository<OfferEquipment> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<OfferEquipment>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfferEquipment>> Get(int id)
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
            [FromServices] IPDOData<OfferEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OfferEquipment>> Post(
            [FromServices] IOfferOrderOverviewService offerOverviewServices,
            [FromServices] IAuthServices authServices,
            OfferEquipment obj, bool dont_add_orderlines = false)
        {
            var newObj = await _dBRepository.Add(obj);
            //include the equipment products to orderoverview

            if (!dont_add_orderlines)
            {
                //include the equipment products to orderoverview
                var userId = authServices.GetUserId();
                await offerOverviewServices.AddProductsToOfferFromEquipment(newObj.Equipment_Id, newObj.Offer_Id, userId);
            }

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OfferEquipment>> Put(
            int id, [FromBody] Dictionary<string, object> parameters)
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
        public async Task<ActionResult<bool>> Delete(int id, int offer_id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Equipment_Id == id && x.Offer_Id == offer_id);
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
        [Route("delete_multiple/{offer_id}")]
        public async Task<ActionResult<bool>> DeleteMultiple(int offer_id, MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => x.Offer_Id == offer_id && ids.ids.Contains(x.Equipment_Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}