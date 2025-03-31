using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using Avalia.Urdal.API.Filters;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentMethodController : ControllerBase
    {
        private readonly IDBRepository<PaymentMethod> _commonManipulations;
        public PaymentMethodController(IDBRepository<PaymentMethod> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<PaymentMethod>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.Name);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PaymentMethod>> Get(int id)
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
            [FromServices] IPDOData<PaymentMethod> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<PaymentMethod>> Post(PaymentMethod obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<PaymentMethod>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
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

        private async Task UpdateDefaultListItem(PaymentMethod obj)
        {

            if (obj.IsDefault == true)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.Id != obj.Id && x.IsDefault == true);
                foreach (var item in allRecords)
                {
                    var param = new Dictionary<string, object>();
                    if (obj.IsDefault == true)
                    {
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                    }
                    await _commonManipulations.Update(item, param);
                }
            }
        }
    }
}
