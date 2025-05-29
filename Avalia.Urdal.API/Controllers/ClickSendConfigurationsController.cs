using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ClickSendConfigurationsController : ControllerBase
    {
        private readonly IDBRepository<ClickSendConfiguration> _dBRepository;
        private readonly IDBRepository<User> _userRepository;
        public ClickSendConfigurationsController(IDBRepository<ClickSendConfiguration> dBRepository,
            IDBRepository<User> userRepository)
        {
            _dBRepository = dBRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<ActionResult<ClickSendConfiguration>> Get()
        {
            var obj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (obj == null)
            {
                obj = new ClickSendConfiguration();
            }
            return obj;
        }

        [HttpPost]
        public async Task<ActionResult<ClickSendConfiguration>> Post(ClickSendConfiguration obj)
        {
            var existingObj = await _dBRepository.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                return await _dBRepository.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                return await _dBRepository.Update(obj);
            }
        }

        [HttpPost]
        [Route("request-otp/{emp_id}")]
        public async Task<ActionResult<ApiClickSendResponse>> RequestOTP(int emp_id,
            [FromServices] IClickSendServices clickSendServices)
        {
            var employeeObj = await _userRepository.GetById(emp_id);
            if (employeeObj == null) return NotFound();

            return await clickSendServices.RequestPhoneVerificationAsync(employeeObj);
        }

        [HttpPost]
        [Route("verify-own-number/{phoneNumber}/{verificationId}/{code}")]
        public async Task<ActionResult<ApiClickSendResponse>> VerifyOwnNumber(string phoneNumber, string verification_id, string code,
            [FromServices] IClickSendServices clickSendServices)
        {
            return await clickSendServices.VerifyPhoneOtpAsync(phoneNumber, verification_id, code);
        }
    }
}
