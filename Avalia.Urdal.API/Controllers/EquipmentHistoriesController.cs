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
    public class EquipmentHistoriesController : ControllerBase
    {
        private readonly IDBRepository<EquipmentHistory> _equipmentHistoriesRepository;
        public EquipmentHistoriesController(IDBRepository<EquipmentHistory> equipmentHistoriesRepository)
        {
            _equipmentHistoriesRepository = equipmentHistoriesRepository;
        }


        [HttpGet("{equipment_id}")]
        public async Task<IEnumerable<EquipmentHistory>> Get(int equipment_id)
        {
            var result = await _equipmentHistoriesRepository.GetMultiple(x => x.EquipmentId == equipment_id);
            return result.OrderByDescending(x => x.UpdatedOn);
        }
    }
}
