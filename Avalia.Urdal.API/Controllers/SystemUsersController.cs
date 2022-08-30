using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Controllers
{

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemUsersController : ControllerBase
    {
        private readonly IAdminDBRepository<SystemUser> _dBRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IPasswordResetServices _passwordResetServices;
        private readonly IAuthServices _authServices;
        public SystemUsersController(IAdminDBRepository<SystemUser> dBRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IPasswordResetServices passwordResetServices,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _tenantsRepository = tenantsRepository;
            _passwordResetServices = passwordResetServices;
            _authServices = authServices;
        }

        private void makeSureSuperAdmin()
        {
            var userName = _authServices.GetUserName();
            if (!Constants.SuperAdmins.Contains(userName))
            {
                throw new Exception("Unauthorized access!");
            }
        }

        [HttpPost]
        [Route("create_new")]
        public ActionResult<SystemUser> CreateNew(SystemUser obj, string domain)
        {
            makeSureSuperAdmin();

            if (string.IsNullOrEmpty(domain))
            {
                domain = _authServices.GetDomain();
            }

            var tenant = _tenantsRepository.GetSingle(x => x.Domain == domain);
            if (tenant == null)
            {
                throw new Exception("No such domain found!");
            }

            var existingObj = _dBRepository.GetSingle(x =>x.UserName == obj.UserName);
            if(existingObj != null)
            {
                throw new Exception("User already exists with same username!");
            }

            if (obj.AuthenticationMethod == Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                obj.IsSharePointUser = true;
            }
            var otp = CommonHelper.GenerateCode();
            obj.Password = otp;
            var tenants = new List<string>();
            tenants.Add(tenant.CustomerDomain);
            obj.Tenants = JsonConvert.SerializeObject(tenants);

            obj.UserName = obj.UserName.Trim();
            obj.Email = obj.Email.Trim();

            obj = _dBRepository.Add(obj);

            if(obj.AuthenticationMethod != Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                //send link to reset the password
                _passwordResetServices.SendPasswordSetLink(obj, false);
            }
            obj.Password = "*******";
            return obj;
        }

        [HttpGet]
        [Route("get_by_username/{username}")]
        public ActionResult<SystemUser> GetByUsername(string username)
        {
            var userObj = _dBRepository.GetSingle(x => x.UserName == username.Trim());
            if (userObj == null)
            {
                return NotFound();
            }

            return userObj;
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("send_reset_password_link/{id}")]
        public ActionResult<bool> SendResetPasswordLink(int id)//user id
        {
            var userObj = _dBRepository.GetSingle(x => x.Id == id);
            if (userObj != null)
            {
                var otp = CommonHelper.GenerateCode();
                userObj.Password = otp;

                _dBRepository.Update(userObj);

                _passwordResetServices.SendPasswordSetLink(userObj, false);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}
