using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CCSheetCountHistoriesController : ControllerBase
    {
        private readonly IDBRepository<CCSheetCountHistory> _historyRepository;
        public CCSheetCountHistoriesController(IDBRepository<CCSheetCountHistory> historyRepository) 
        {
            _historyRepository = historyRepository;
        }

        [HttpGet]
        [Route("get_by_product/{product_id}")]
        public async Task<> GetByProduct(int product_id)
        {

        }

    }
}
