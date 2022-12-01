using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OfferHistoriesController : ControllerBase
    {
        private readonly IDBRepository<OfferHistory> _offerHistoriesRepository;
        public OfferHistoriesController(IDBRepository<OfferHistory> offerHistoriesRepository)
        {
            _offerHistoriesRepository = offerHistoriesRepository;
        }


        [HttpGet("{offer_id}")]
        public async Task<IEnumerable<OfferHistory>> Get(int offer_id)
        {
            var result = await _offerHistoriesRepository.GetMultiple(x => x.OfferId == offer_id);
            return result.OrderByDescending(x => x.UpdatedOn);
        }
    }
}
