using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TenantsController : ControllerBase
    {

        private readonly IAdminDBRepository<Tenant> _dBRepository;
        private readonly IAuthServices _authServices;
        public TenantsController(IAdminDBRepository<Tenant> dBRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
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

        [HttpGet]
        public ActionResult<List<Tenant>> Get()
        {
            makeSureSuperAdmin();
            return _dBRepository.GetAll().OrderBy(x => x.Name).ToList(); 
        }

        [HttpGet("{id}")]
        public ActionResult<Tenant> Get(int id)
        {
            makeSureSuperAdmin();
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public ActionResult<Tenant> Post(
            [FromServices]ITenantServices tenantServices,
            Tenant obj)
        {
            makeSureSuperAdmin();
            return tenantServices.CreateNew(obj);
        }

        [HttpPut("{id}")]
        public ActionResult<Tenant> Put(int id, Tenant tenant)
        {
            makeSureSuperAdmin();
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.Name = tenant.Name;
                obj.CustomerDomain = tenant.CustomerDomain;
                obj.IsActive = tenant.IsActive;
                var newObj = _dBRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
            makeSureSuperAdmin();
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public ActionResult<bool> DeleteMultiple(MultipleIntIds ids)
        {
            makeSureSuperAdmin();
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }


    }
}
