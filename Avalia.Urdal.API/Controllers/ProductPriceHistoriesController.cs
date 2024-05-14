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
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductPriceHistoriesController : ControllerBase
    {
        private readonly IDBRepository<ProductPriceHistory> _productPriceHistoriesRepository;
        public ProductPriceHistoriesController(IDBRepository<ProductPriceHistory> productPriceHistoriesRepository)
        {
            _productPriceHistoriesRepository = productPriceHistoriesRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductPriceHistory>> Get()
        {
            return await _productPriceHistoriesRepository.GetAll();
        }

        [HttpGet]
        [Route("get_by_product/{id}")]
        public async Task<IEnumerable<ProductPriceHistory>> GetByProduct(int id)
        {
            return await _productPriceHistoriesRepository.GetMultiple(x => x.ProductId == id);
        }

        [HttpGet]
        [Route("get_by_supplier/{id}")]
        public async Task<IEnumerable<ProductPriceHistory>> GetBySupplier(int id)
        {
            return await _productPriceHistoriesRepository.GetMultiple(x => x.SupplierId == id);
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