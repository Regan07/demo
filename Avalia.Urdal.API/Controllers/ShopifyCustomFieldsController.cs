using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Integration.Shopify.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]

    public class ShopifyCustomFieldsController : Controller
    {
        private readonly IDBRepository<ShopifyCustomField> _dbRepository;
        private readonly IShopifyProductServices _shopifyServices;
        public ShopifyCustomFieldsController(
            IDBRepository<ShopifyCustomField> dbRepository,
            IShopifyProductServices shopifyServices)
        {
            _dbRepository = dbRepository;
            _shopifyServices = shopifyServices;
        }

        [HttpGet("get_by_module/{module}")]
        public async Task<ActionResult<List<ShopifyCustomField>>> GetByModule(string module)
        {
            var list = await _dbRepository.GetMultiple(x => x.Module == module);
            return list.OrderBy(x => x.SortOrder).ToList();
        }

        [HttpPost]
        [Route("import_all_from_shopify")]
        public async Task<ActionResult<bool>> ImportAll()
        {
            await _shopifyServices.ImportAllShopifyProductMetaFieldsIntoNoso();
            return true;
        }
    }
}
