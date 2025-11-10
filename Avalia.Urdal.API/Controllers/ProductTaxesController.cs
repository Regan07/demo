using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductTaxesController : ControllerBase
    {
        private readonly IProductTaxServices _productTaxServices;
        public ProductTaxesController(IProductTaxServices productTaxServices)
        {
            _productTaxServices = productTaxServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductTax>> Get()
        {
            return await _productTaxServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductTax>> Get(int id)
        {
            var obj = await _productTaxServices.GetById(id);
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
            [FromServices] IPDOData<ProductTax> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductTax>> Post(ProductTax obj)
        {
            var newObj = await _productTaxServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductTax>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _productTaxServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _productTaxServices.Update(obj, parameters);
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
            var obj = await _productTaxServices.GetById(id);
            if (obj != null)
            {
                return await _productTaxServices.Delete(obj);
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
                return await _productTaxServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}