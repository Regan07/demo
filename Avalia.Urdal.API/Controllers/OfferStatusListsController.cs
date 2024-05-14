using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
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
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferStatusListsController : ControllerBase
    {

        private readonly IOfferStatusListServices _offerStatusListServices;
        public OfferStatusListsController(IOfferStatusListServices offerStatusListServices)
        {
            _offerStatusListServices = offerStatusListServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OfferStatusList>> Get()
        {
            return await _offerStatusListServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfferStatusList>> Get(int id)
        {
            var obj = await _offerStatusListServices.GetById(id);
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
            [FromServices] IPDOData<OfferStatusList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<OfferStatusList>> GetActive(MultipleIntIds ids)
        {
            return await _offerStatusListServices.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<OfferStatusList>> Post(OfferStatusList obj)
        {
            var newObj = await _offerStatusListServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OfferStatusList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _offerStatusListServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _offerStatusListServices.Update(obj, parameters);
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
            var obj = await _offerStatusListServices.GetById(id);
            if (obj != null)
            {
                return await _offerStatusListServices.Delete(obj);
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
            return await _offerStatusListServices.DeleteMultiple(ids);
        }

    }
}
