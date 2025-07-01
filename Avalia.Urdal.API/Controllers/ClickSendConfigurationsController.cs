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
        private readonly IAuthServices _authServices;
        public ClickSendConfigurationsController(IDBRepository<ClickSendConfiguration> dBRepository,
            IDBRepository<User> userRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _userRepository = userRepository;
            _authServices = authServices;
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
        [Route("request_otp")]
        public async Task<ActionResult<ApiClickSendResponse>> RequestOTP(ClickSendOTPRequest otpRequest,
            [FromServices] IClickSendServices clickSendServices)
        {
            var employeeObj = await _userRepository.GetById(otpRequest.EmployeeId);
            if (employeeObj == null) return NotFound();

            return await clickSendServices.RequestPhoneVerificationAsync(otpRequest.DisplayName, otpRequest.CountryCode, employeeObj);
        }

        [HttpPost]
        [Route("verify_own_number")]
        public async Task<ActionResult<ApiClickSendResponse>> VerifyOwnNumber(ClickSendOwnNumberVerify ownNumberVerify,
            [FromServices] IClickSendServices clickSendServices)
        {
            return await clickSendServices.VerifyPhoneOtpAsync(ownNumberVerify.PhoneNumber, ownNumberVerify.Verification_Id, ownNumberVerify.Code);
        }

        [HttpPost]
        [Route("check_if_verification_expired")]
        public async Task<ActionResult<VerificationExpiryStatusResult>> CheckIfVerificationExpired(int empId, [FromServices] IClickSendServices clickSendServices)
        {
            return await clickSendServices.CheckVerificationExpiryStatus(empId);
        }
    }
}
