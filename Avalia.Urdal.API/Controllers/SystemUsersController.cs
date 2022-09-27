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
using System.Threading.Tasks;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Models;
using System.Linq;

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


        [HttpPost]
        [Route("create_new")]
        public async Task<ActionResult<SystemUser>> CreateNew(
            [FromServices] IConfiguration configuration,
            SystemUser obj, string domain)
        {

            if (string.IsNullOrEmpty(domain))
            {
                domain = _authServices.GetDomain();
            }

            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            if (tenant == null)
            {
                throw new Exception("No such domain found!");
            }

            var existingObj = await _dBRepository.GetSingle(x =>x.UserName == obj.UserName);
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

            obj = await _dBRepository.Add(obj);

            if(obj.AuthenticationMethod != Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                //send link to reset the password
                _passwordResetServices.SendPasswordSetLink(obj, false);
            }
            obj.Password = "*******";

            //check for employee

            DBRepository<User> usersRepository = new DBRepository<User>(configuration, tenant.DBName);
            var allUsers = await usersRepository.GetAll();
            if(allUsers == null || allUsers.Count() == 0)
            {
                //then add this user as first employee, so he can login
                User user = new User();
                user.UserName = obj.UserName;
                user.Email = obj.Email;
                user.Is_Employee = true;
                user.IsAdmin = true;
                user.Role_Id = 1;
                user.Is_Active = true;
                user.Mobile = obj.Phone;
                user.Name = obj.Name;
                await usersRepository.Add(user);
            }

            return obj;
        }

        [HttpPost]
        [Route("add_employee")]
        public async Task<ActionResult<bool>> AddEmployee(
            [FromServices] IConfiguration configuration,
            SystemUser obj, string domain)
        {

            if (string.IsNullOrEmpty(domain))
            {
                domain = _authServices.GetDomain();
            }

            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            if (tenant == null)
            {
                throw new Exception("No such domain found!");
            }

            var existingObj = await _dBRepository.GetSingle(x => x.UserName == obj.UserName);
            if (existingObj != null)
            {
                DBRepository<User> usersRepository = new DBRepository<User>(configuration, tenant.DBName);
                var allUsers = await usersRepository.GetAll();
                if (!allUsers.Any(x =>x.UserName == obj.UserName))
                {
                    //then add this user as first employee, so he can login
                    User user = new User();
                    user.UserName = existingObj.UserName;
                    user.Email = existingObj.Email;
                    user.Is_Employee = true;
                    user.IsAdmin = true;
                    user.Role_Id = 1;
                    user.Is_Active = true;
                    user.Mobile = existingObj.Phone;
                    user.Name = existingObj.Name;
                    await usersRepository.Add(user);
                }

                List<string> availableTenants = new List<string>();
                if (!string.IsNullOrEmpty(existingObj.Tenants))
                {
                    availableTenants = JsonConvert.DeserializeObject<List<string>>(existingObj.Tenants);
                }

                if(!availableTenants.Contains(tenant.CustomerDomain))
                {
                    availableTenants.Add(tenant.CustomerDomain);
                }

                existingObj.Tenants = JsonConvert.SerializeObject(availableTenants);
                await _dBRepository.Update(existingObj);

            }
            else
            {
                throw new Exception("No such user found!");
            }
            

            return true;
        }

        [HttpGet]
        [Route("get_by_username/{username}")]
        public async Task<ActionResult<SystemUser>> GetByUsername(string username)
        {
            var userObj = await _dBRepository.GetSingle(x => x.UserName == username.Trim());

            return userObj;
        }


        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("send_reset_password_link/{id}")]
        public async Task<ActionResult<bool>> SendResetPasswordLink(int id)//user id
        {
            var userObj = await _dBRepository.GetById(id);
            if (userObj != null)
            {
                var otp = CommonHelper.GenerateCode();
                userObj.Password = otp;

                await _dBRepository.Update(userObj);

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
