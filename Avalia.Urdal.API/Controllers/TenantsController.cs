using Microsoft.AspNetCore.Authentication.JwtBearer;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TenantsController : ControllerBase
    {

        private readonly IAdminDBRepository<Tenant> _dBRepository;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IMapper _mapper;
        public TenantsController(IAdminDBRepository<Tenant> dBRepository,
            IConfiguration configuration,
            IAuthServices authServices,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _authServices = authServices;
            _mapper = mapper;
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
        public ActionResult<TenantViewModel> Get(int id)
        {
            makeSureSuperAdmin();
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, obj.DBName);
                List<string> integrations = new List<string>();
                var record = enabledIntegrationRepo.GetSingle(x => x.Id != 0);
                if (record != null && !string.IsNullOrEmpty(record.Integrations))
                {
                    integrations = JsonConvert.DeserializeObject<List<string>>(record.Integrations);
                }
                var result = _mapper.Map<TenantViewModel>(obj);
                result.EnabledIntegrations = integrations;

                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, obj.DBName);
                var systemConfig = systemConfigRepo.GetSingle(x => x.Id != 0);
                if(systemConfig == null)
                {
                    systemConfig = new SystemConfiguration();
                }
                result.SystemConfiguration = systemConfig;

                return result;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public ActionResult<Tenant> Post(
            [FromServices]ITenantServices tenantServices,
            TenantViewModel obj)
        {
            makeSureSuperAdmin();
            var newObj = tenantServices.CreateNew(obj);
            updateSystemConfigurationAndIntegrations(obj, newObj.DBName);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<Tenant> Put(int id, TenantViewModel model)
        {
            makeSureSuperAdmin();
            var tenant = _mapper.Map<Tenant>(model);
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.Name = tenant.Name;
                obj.CustomerDomain = tenant.CustomerDomain;
                obj.IsActive = tenant.IsActive;
                var newObj = _dBRepository.Update(obj);

                updateSystemConfigurationAndIntegrations(model, newObj.DBName);

                //enable integrations
                /*if (model.EnabledIntegrations == null) model.EnabledIntegrations = new List<string>();
                IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, newObj.DBName);
                var record = enabledIntegrationRepo.GetSingle(x => x.Id != 0);
                if (record == null)
                {
                    record = new EnabledIntegration();
                    record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                    enabledIntegrationRepo.Add(record);
                }
                else
                {
                    record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                    enabledIntegrationRepo.Update(record);
                }

                if(model.SystemConfiguration != null)
                {
                    IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, obj.DBName);
                    var existingObj = systemConfigRepo.GetSingle(x => x.Id != 0);
                    if(existingObj == null)
                    {
                        systemConfigRepo.Add(model.SystemConfiguration);
                    }
                    else
                    {
                        model.SystemConfiguration.Id = existingObj.Id;
                        systemConfigRepo.Update(model.SystemConfiguration);
                    }
                }*/

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private void updateSystemConfigurationAndIntegrations(TenantViewModel model, string dbName)
        {
            //enable integrations
            if (model.EnabledIntegrations == null) model.EnabledIntegrations = new List<string>();
            IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, dbName);
            var record = enabledIntegrationRepo.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new EnabledIntegration();
                record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                enabledIntegrationRepo.Add(record);
            }
            else
            {
                record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                enabledIntegrationRepo.Update(record);
            }

            if (model.SystemConfiguration != null)
            {
                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, dbName);
                var existingObj = systemConfigRepo.GetSingle(x => x.Id != 0);
                if (existingObj == null)
                {
                    systemConfigRepo.Add(model.SystemConfiguration);
                }
                else
                {
                    model.SystemConfiguration.Id = existingObj.Id;
                    systemConfigRepo.Update(model.SystemConfiguration);
                }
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
