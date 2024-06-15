using Avalia.Urdal.API.Filters;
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

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPriceHistoryController : ControllerBase
    {
        private readonly IDBRepository<ProductPriceHistory> _commonManipulations;
        public ProductPriceHistoryController(IDBRepository<ProductPriceHistory> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductPriceHistory>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet]
        [Route("get_by_product/{product_id}")]
        public async Task<IEnumerable<ProductPriceHistory>> GetByProduct(int product_id)
        {
            return await _commonManipulations.GetMultiple(x => x.ProductId == product_id);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ProductPriceHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }
    }
}