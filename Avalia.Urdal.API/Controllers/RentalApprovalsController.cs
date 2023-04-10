using Avalia.Urdal.API.Filters;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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
    public class RentalApprovalsController : ControllerBase
    {
        private readonly IDBRepository<OrderRentalApproval> _dBRepository;
        public RentalApprovalsController(IDBRepository<OrderRentalApproval> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpPost]
        [Route("set_as_approved")]
        public async Task<ActionResult<bool>> GetCustomerInvoice([FromBody] List<int> ids)
        {
            if (ids == null) return false;
            var allOrderRentalApprovals = await _dBRepository.GetMultiple(x => ids.Contains(x.Id));
            foreach (var rentalApproval in allOrderRentalApprovals)
            {
                rentalApproval.IsApproved = true;
                await _dBRepository.Update(rentalApproval);
            }
            return true;
        }
    }
}
