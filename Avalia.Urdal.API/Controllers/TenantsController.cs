using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.API.Services;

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
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IAuthServices _authServices;
        private readonly IMapper _mapper;
        public TenantsController(IAdminDBRepository<Tenant> dBRepository,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IAuthServices authServices,
            IMapper mapper)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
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
        public async Task<List<TenantWithMigrationCount>> Get()
        {
            List<TenantWithMigrationCount> tenants = new List<TenantWithMigrationCount>();
            makeSureSuperAdmin();
            var result = await _dBRepository.GetAll();
            result = result.OrderBy(x => x.Name);
            foreach (var item in result)
            {
                TenantWithMigrationCount tenant = _mapper.Map<TenantWithMigrationCount>(item);
               // DBRepository<DAL.Models.SchemaVersion> migrationRepository = new DBRepository<DAL.Models.SchemaVersion>(_configuration, _backgroundActionsManager, item.DBName);
               // tenant.MigrationCount = await migrationRepository.GetTotalCount();
                tenants.Add(tenant);
            }
            return tenants;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TenantViewModel>> Get(int id)
        {
            makeSureSuperAdmin();
            var tenant = await _dBRepository.GetById(id);
            if (tenant != null)
            {
                IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                List<string> integrations = new List<string>();
                var record = await enabledIntegrationRepo.GetSingle(x => x.Id != 0);
                if (record != null && !string.IsNullOrEmpty(record.Integrations))
                {
                    integrations = JsonConvert.DeserializeObject<List<string>>(record.Integrations);
                }
                var result = _mapper.Map<TenantViewModel>(tenant);
                result.EnabledIntegrations = integrations;

                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);
                if (systemConfig == null)
                {
                    systemConfig = new SystemConfiguration();
                }
                result.SystemConfiguration = systemConfig;
                IDBRepository<SystemConfiguration_V2> systemConfig_V2repo = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var systemConfig_V2 = await systemConfig_V2repo.GetAll();

                result.SystemConfiguration_V2 = new Dictionary<string, string>();
                if (systemConfig_V2 != null && systemConfig_V2.Any())
                {
                    foreach(var item in systemConfig_V2)
                    {
                        if (result.SystemConfiguration_V2.ContainsKey(item.KeyName))
                        {
                            //
                        } else
                        {
                            result.SystemConfiguration_V2.Add(item.KeyName, item.Value);
                        }
                    }
                }

                return result;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        public async Task<Tenant> Post(
            [FromServices] ITenantServices tenantServices,
            TenantViewModel obj)
        {
            makeSureSuperAdmin();
            var newObj = await tenantServices.CreateNew(obj);
            await updateSystemConfigurationAndIntegrations(obj, newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Tenant>> Put(int id, TenantViewModel model)
        {
            makeSureSuperAdmin();
            var tenant = _mapper.Map<Tenant>(model);
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Name = tenant.Name;
                obj.Comments = tenant.Comments;
                obj.IsActive = tenant.IsActive;
                obj.AllowAllUserUnderOrganizationToLogin = tenant.AllowAllUserUnderOrganizationToLogin;
                obj.NotUsingSharePoint = tenant.NotUsingSharePoint;
                obj.HaveOutlookEventSync = tenant.HaveOutlookEventSync;
                var newObj = await _dBRepository.Update(obj);
                if (model.SystemConfiguration_V2 != null)
                {
                    IDBRepository<SystemConfiguration_V2> systemConfigRepo = new DBRepository<SystemConfiguration_V2>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var existingObjs = await systemConfigRepo.GetAll();
                    foreach (var item in existingObjs)
                    {
                        if (model.SystemConfiguration_V2.ContainsKey(item.KeyName.ToLower()))
                        {
                            var newValue = model.SystemConfiguration_V2[item.KeyName.ToLower()];
                            item.Value = newValue;
                            await systemConfigRepo.Update(item);
                        }
                    }
                    var considerOrderAsOffer = existingObjs.FirstOrDefault(x => x.KeyName == "Consider_Order_As_Offer");
                    if (considerOrderAsOffer != null && considerOrderAsOffer.Value == "true")
                    {
                        IDBRepository<OrderStatusList> orderStatusList = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IEnumerable<OrderStatusList> existingStatuses = await orderStatusList.GetAll();
                        var additionalStatuses = new List<OrderStatusList>
                        {
                            new OrderStatusList { Status = 5000, Name = "Draft", Position = 5000, Color = "#ffeb3b"},
                            new OrderStatusList { Status = 5001, Name = "New", Position = 5001, Color = "#2196F3"},
                            new OrderStatusList { Status = 5002, Name = "Sent", Position = 5002, Color = "#3b38e9"},
                            new OrderStatusList { Status = 5003, Name = "Accepted", Position = 5003, Color = "#4CAF50"},
                            new OrderStatusList { Status = 5004, Name = "Declined", Position = 5004, Color = "#F44336"},
                            new OrderStatusList { Status = 5004, Name = "Contact me", Position = 5005, Color = "#FFA600"},
                        };
                        var statusesToAdd = additionalStatuses
                            .Where(newStatus => !existingStatuses.Any(existingStatus => existingStatus.Status == newStatus.Status))
                            .ToList();

                        if (statusesToAdd.Any())
                        {
                            await orderStatusList.AddMultiple(statusesToAdd);
                        }
                        IDBRepository<OrderType> orderTypeList = new DBRepository<OrderType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IEnumerable<OrderType> existingTypes = await orderTypeList.GetAll();
                        
                        var defaultTabs = new List<string>() { "details", "overview", "invoice" };
                        var defaultPanels = new List<string>() { "advanced_resource_calendar", "budget_and_notifications", "pricing_options", "balances", "terms", "history" };

                        var newOrderType = new OrderType {
                            Name = "Offer", 
                            IsActive = true, 
                            AvailableOrderTabs = JsonConvert.SerializeObject(defaultTabs),
                            AvailableOrderPanels = JsonConvert.SerializeObject(defaultPanels)
                        };
                        
                        var additionalTypes = new List<OrderType> { newOrderType };
                        var typesToAdd = additionalTypes
                            .Where(newType => !existingTypes.Any(existingType => existingType.Name == newType.Name))
                            .ToList();

                        if (typesToAdd.Any())
                        {
                            await orderTypeList.AddMultiple(typesToAdd);
                        }
                    }

                }

                await updateSystemConfigurationAndIntegrations(model, newObj);

                //enable integrations
                /*if (model.EnabledIntegrations == null) model.EnabledIntegrations = new List<string>();
                IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, newObj.DBName);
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
                    IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, obj.DBName);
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

        [HttpPost]
        [AllowAnonymous]
        [Route("execute_migrations")]
        public async Task<ActionResult<bool>> ExecuteAllMigrations([FromServices] ITenantServices tenantServices)
        {
            // makeSureSuperAdmin();
            tenantServices.ExecuteMigrationsOnAdminDB();

            var tenants = await _dBRepository.GetAll();

            foreach (var tenant in tenants)
            {
                await Task.Run(() => tenantServices.ExecuteMigrations(tenant));
            }

            return true;
        }

        [HttpPost]
        [Route("clone_tenant")]
        public async Task<ActionResult<bool>> CopyAllChecklistsToAnotherTenant(
            [FromServices] ITenantServices tenantServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            CloneNewTenantModel model)
        {
            makeSureSuperAdmin();
            var newTenant = await tenantServices.CloneNewTenant(model);

            //copy all checklists
            CopyModelFromTenantToTenant copyModelFromTenantToTenant = new CopyModelFromTenantToTenant();
            copyModelFromTenantToTenant.FromTenantDomain = model.SourceTenantDomain;
            copyModelFromTenantToTenant.ToTenantDomain = newTenant.Domain;

            if (model.CloneChecklistAsWell)
            {
                await checklistApiServices.CopyChecklistsToAnotherTenant(copyModelFromTenantToTenant);
            }
            return true;
        }

        [HttpPost]
        [Route("create_checklistapi_manually")]
        public async Task<ActionResult<bool>> CopyAllChecklistsToAnotherTenant(
            [FromServices] ITenantServices tenantServices)
        {
            makeSureSuperAdmin();
            var domain = _authServices.GetDomain();
            var tenant = await _dBRepository.GetSingle(x => x.Domain == domain);
            await tenantServices.CreateChecklistTenant(tenant);
            return true;
        }

        [HttpPost]
        [Route("copy_all_checklists_to_another_tenant")]
        public async Task<ActionResult<bool>> CopyAllChecklistsToAnotherTenant(
            [FromServices] IChecklistApiServices checklistApiServices,
            CopyModelFromTenantToTenant model)
        {
            await checklistApiServices.CopyChecklistsToAnotherTenant(model);
            return true;
        }

        //[HttpPost]
        //[Route("copy_all_chemicallist_to_another_tenant")]
        //public async Task<ActionResult<bool>> CopyAllChemicalListToAnotherTenant(
        //    [FromServices] IChemicalListServices chemicalListServices,
        //    CopyModelFromTenantToTenant model)
        //{
        //    await chemicalListServices.CopyChecklistsToAnotherTenant(model);
        //    return true;
        //}

        private async Task updateSystemConfigurationAndIntegrations(TenantViewModel model, Tenant tenant)
        {
            //enable integrations
            if (model.EnabledIntegrations == null) model.EnabledIntegrations = new List<string>();
            IDBRepository<EnabledIntegration> enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var record = await enabledIntegrationRepo.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new EnabledIntegration();
                record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                await enabledIntegrationRepo.Add(record);
            }
            else
            {
                record.Integrations = JsonConvert.SerializeObject(model.EnabledIntegrations);
                await enabledIntegrationRepo.Update(record);
            }

            if (model.SystemConfiguration != null)
            {
                IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var existingObj = await systemConfigRepo.GetSingle(x => x.Id != 0);
                if (existingObj == null)
                {
                    await systemConfigRepo.Add(model.SystemConfiguration);
                }
                else
                {
                    model.SystemConfiguration.Id = existingObj.Id;
                    await systemConfigRepo.Update(model.SystemConfiguration);
                }
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            makeSureSuperAdmin();
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            makeSureSuperAdmin();
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }


    }
}
