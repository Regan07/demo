using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;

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
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public SystemUsersController(IAdminDBRepository<SystemUser> dBRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IPasswordResetServices passwordResetServices,
            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _tenantsRepository = tenantsRepository;
            _passwordResetServices = passwordResetServices;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _authServices = authServices;
        }


        [HttpPost]
        [Route("create_new")]
        public async Task<ActionResult<SystemUser>> CreateNew(
            [FromServices] IConfiguration configuration,
            [FromServices] IMapper mapper,
            [FromServices] IRedisConnectionManager redisConnectionManager,
            SystemUser obj, string domain, bool willUseMob = false)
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
                throw new Exception("User already exists with same username!");
            }

            if (obj.AuthenticationMethod == Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                obj.IsSharePointUser = true;
            }
            var otp = CommonHelper.GenerateCode();
            obj.Password = otp;
            var tenants = new List<string>();
            tenants.Add(tenant.CustomerSubDomain);
            obj.Tenants = JsonConvert.SerializeObject(tenants);

            obj.UserName = obj.UserName.Trim();
            obj.Email = obj.Email.Trim();

            obj = await _dBRepository.Add(obj);

            if (obj.AuthenticationMethod != Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                //send link to reset the password
                await _passwordResetServices.SendPasswordSetLink(obj, willUseMob);
            }
            obj.Password = "*******";

            //check for employee

            DBRepository<User> usersRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var allUsersCount = await usersRepository.GetTotalCount();
            if (allUsersCount == 0)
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

                if (Constants.SuperAdmins.Contains(user.UserName))
                {
                    user.IsSystemUser = true;//if the user is a superadmin, then set him as system user by default to reduce we having go inside each tenant and set it always
                }

                IUserServices userServices = new UserServices(configuration, _backgroundActionsManager, mapper, redisConnectionManager, _connectionStringProvider, tenant);
                await userServices.Add(user);
            }

            return obj;
        }

        [HttpPost]
        [Route("add_employee")]
        public async Task<ActionResult<bool>> AddEmployee(
            [FromServices] IConfiguration configuration,
            [FromServices] IMapper mapper,
            [FromServices] IRedisConnectionManager redisConnectionManager,
            SystemUser obj, string domain)
        {

            var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
            if (tenant == null)
            {
                throw new Exception("No such domain found!");
            }

            var existingObj = await _dBRepository.GetSingle(x => x.UserName == obj.UserName);
            if (existingObj != null)
            {
                DBRepository<User> usersRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var allUsers = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModelWithUserName>();
                if (!allUsers.Any(x => x.UserName == obj.UserName))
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

                    if (Constants.SuperAdmins.Contains(user.UserName))
                    {
                        user.IsSystemUser = true;//if the user is a superadmin, then set him as system user by default to reduce we having go inside each tenant and set it always
                    }

                    IUserServices userServices = new UserServices(configuration, _backgroundActionsManager, mapper, redisConnectionManager, _connectionStringProvider, tenant);
                    await usersRepository.Add(user);
                }

                List<string> availableTenants = new List<string>();
                if (!string.IsNullOrEmpty(existingObj.Tenants))
                {
                    availableTenants = JsonConvert.DeserializeObject<List<string>>(existingObj.Tenants);
                }

                if (!availableTenants.Contains(tenant.CustomerSubDomain))
                {
                    availableTenants.Add(tenant.CustomerSubDomain);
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

                await _passwordResetServices.SendPasswordSetLink(userObj, false);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
        [HttpPost]
        [Route("update_sendmailwitho365")]
        public async Task<ActionResult<bool>> UpdateProperty(string username, bool sendmailwitho365)//user id
        {
            var userObj = await _dBRepository.GetSingle(x => x.UserName != null && x.UserName.ToLower() == username.ToLower());
            if (userObj != null)
            {
                userObj.SendMailWithO365 = sendmailwitho365;

                await _dBRepository.Update(userObj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}
