using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BookingOpenController : ControllerBase
    {
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        public BookingOpenController(IDBBackgroundActionsManager backgroundActionsManager)
        {
            _backgroundActionsManager = backgroundActionsManager;
        }

        [HttpPost]
        [Route("get_by_uuid")]
        public async Task<ActionResult<Booking>> GetByUUID(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            BookingOpenModel model
        )
        {
            var booking = new Booking();
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, tenant.DBName);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            if (!string.IsNullOrEmpty(model.UUID))
            {
                IDBRepository<Booking> bookingRepository = new DBRepository<Booking>(configuration, _backgroundActionsManager, tenant.DBName);
                booking = await bookingRepository.GetSingle(y => y.Id == 1);
            }

            return booking;
        }
    }
}
