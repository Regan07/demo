using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Models;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class DeliveryTermsController : ControllerBase
    {
        private readonly IDeliveryTermServices _deliveryTermServices;
        public DeliveryTermsController(IDeliveryTermServices deliveryTermServices)
        {
            _deliveryTermServices = deliveryTermServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DeliveryTerm>> Get()
        {
            return await _deliveryTermServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DeliveryTerm>> Get(int id)
        {
            var obj = await _deliveryTermServices.GetById(id);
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
            [FromServices] IPDOData<DeliveryTerm> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DeliveryTerm>> Post(DeliveryTerm obj)
        {
            var newObj = await _deliveryTermServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DeliveryTerm>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _deliveryTermServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _deliveryTermServices.Update(obj, parameters);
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
            var obj = await _deliveryTermServices.GetById(id);
            if (obj != null)
            {
                return await _deliveryTermServices.Delete(obj);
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
                return await _deliveryTermServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
