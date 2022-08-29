using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Controllers
{

    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemUsersController : ControllerBase
    {
        private readonly IAdminDBRepository<SystemUser> _dBRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        public SystemUsersController(IAdminDBRepository<SystemUser> dBRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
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
        [Route("create_new/{domain}")]
        public ActionResult<SystemUser> CreateNew(string domain, SystemUser obj)
        {
            makeSureSuperAdmin();

            var existingObj = _dBRepository.GetSingle(x =>x.UserName == obj.UserName);
            if(existingObj != null)
            {
                throw new Exception("User already exists with same username!");
            }

            var tenant = _tenantsRepository.GetSingle(x =>x.Domain == domain);
            if(tenant == null)
            {
                throw new Exception("No such domain found!");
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

            obj = _dBRepository.Add(obj);


            if(obj.AuthenticationMethod != Constants.AUTH_METHOD_SHAREPOINT_LOGIN)
            {
                //send link to reset the password
            }
            obj.Password = "*******";
            return obj;
        }

    }
}
