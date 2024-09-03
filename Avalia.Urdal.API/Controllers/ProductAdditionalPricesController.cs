using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.Interfaces;
using System.Linq;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductAdditionalPricesController : ControllerBase
    {
        private readonly IDBRepository<ProductAdditionalPrice> _commonManipulations;
        private readonly IAuthServices _authServices;
        public ProductAdditionalPricesController(IDBRepository<ProductAdditionalPrice> commonManipulations, IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductAdditionalPrice>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.ProductId);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductAdditionalPrice>> Get(int id)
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
            [FromServices] IPDOData<ProductAdditionalPrice> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductAdditionalPrice>> Post(ProductAdditionalPrice obj)
        {
            obj.UpdatedOn = System.DateTime.Now;
            obj.UpdatedBy = _authServices.GetUserId();
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductAdditionalPrice>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                newObj.UpdatedOn = System.DateTime.Now;
                newObj.UpdatedBy = _authServices.GetUserId();

                var updatedObj = await _commonManipulations.Update(newObj);

                return updatedObj;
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
