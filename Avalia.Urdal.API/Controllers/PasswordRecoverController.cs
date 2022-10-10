using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class PasswordRecoverController : ControllerBase
    {
        private readonly IAdminDBRepository<SystemUser> _dBRepository;
        private readonly IConfiguration _configuration;
        public PasswordRecoverController(IAdminDBRepository<SystemUser> dBRepository,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
        }


        [HttpGet]
        [Route("get_by_token/{token}")]
        public async Task<ActionResult<SystemUser>> GetByToken(string token)
        {
            var userObj = await _dBRepository.GetSingle(x => x.Password == token);
            if(userObj == null)
            {
                throw new Exception("Link Expired!");
            }

            return userObj;
        }

        [HttpPost]
        [Route("reset_password")]
        public async Task<ActionResult<bool>> ResetPassword(ResetPassword resetPassword)
        {
            var obj = await _dBRepository.GetSingle(x => x.Password != null && x.Password.Equals(resetPassword.Token) && x.UserName != null && x.UserName.Equals(resetPassword.Username));
            if (obj != null)
            {
                obj.Password = EncryptDecryptHelper.Encrypt(resetPassword.Password);
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("forgot_password")]
        public async Task<ActionResult<bool>> ForgotPassword(
            [FromServices] IPasswordResetServices passwordResetServices,
            string email, bool fromPwa)//user id
        {
            var userObj = await _dBRepository.GetSingle(x => x.Email != null && x.Email.Equals(email));
            if (userObj != null)
            {
                if(userObj.IsSharePointUser != null && (bool)userObj.IsSharePointUser)
                {
                    throw new System.Exception("No password option is enabled for your user!");
                }

                var otp = CommonHelper.GenerateCode();
                userObj.Password = otp;

                await _dBRepository.Update(userObj);

                passwordResetServices.SendPasswordSetLink(userObj, fromPwa);

                return true;
            }
            else
            {
                return NotFound();
            }
        }
    }
}
