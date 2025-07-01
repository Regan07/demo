using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ProductFavoritesController : ControllerBase
    {
        private readonly IDBRepository<ProductFavorite> _dbRepository;

        public ProductFavoritesController(IDBRepository<ProductFavorite> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        [Route("user")]
        public async Task<IEnumerable<ProductFavorite>> GetByUser(int id)
        {
            var records = await _dbRepository.GetMultiple(x => x.UserId == id);
            return records;
        }

        [HttpPost]
        public async Task<ActionResult<ProductFavorite>> Post(ProductFavorite model)
        {
            var record = await _dbRepository.GetSingle(x => x.UserId == model.UserId && x.ProductId == model.ProductId);

            if (record == null)
            {
                record = model;
                return await _dbRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                await _dbRepository.Delete(model);
                model.Id = 0;
                return model;
            }
        }
    }
}
