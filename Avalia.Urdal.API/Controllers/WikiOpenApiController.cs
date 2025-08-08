using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WikiOpenApiController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public WikiOpenApiController(IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;  
            _backgroundActionsManager = backgroundActionsManager;
        }

        [HttpGet]
        [Route("get_wiki")]
        public async Task<Wiki> GetWiki()
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }
            IDBRepository<Wiki> wikiRepository = new DBRepository<Wiki>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            return await wikiRepository.GetById(wikiInfo.WikiId);
        }

        [HttpGet]
        [Route("get_users")]
        public async Task<IEnumerable<User>> GetUsers()
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var users = await usersRepository.GetMultiple(x => x.Is_Active == true 
                                                                && x.Is_Employee == true
                                                                && x.IsSystemUser != true);
            return users.OrderBy(x => x.Name);
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        [HttpGet]
        [Route("get_checklist_form_id/{id}/{module_id}")]
        public async Task<ActionResult<OrderEquipmentChecklist>> GetChecklistFormForm(int id, int module_id)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            var checklist = new OrderEquipmentChecklist();

            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<SystemCertificate> systemCertificatesRepository = new DBRepository<SystemCertificate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemCertificates = await systemCertificatesRepository.GetAll();
            if (module_id == (int)ModuleIdConstants.ORDER)
            {
                IDBRepository<OrderChecklist> dbRepository = new DBRepository<OrderChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var obj = await dbRepository.GetById(id);
                if (obj == null)
                {
                    return NotFound();
                }
                else
                {
                    checklist.ChecklistModule = (int)ModuleIdConstants.ORDER;
                    checklist.Checklist_Id = obj.Checklist_Id;
                    checklist.Form_Id = obj.Form_Id;
                    checklist.Status = obj.Status ?? 0;
                    checklist.Id = obj.Id;
                    checklist.Name = obj.Name;
                    checklist.Order_Id = obj.Order_Id;

                    checklist.Updated_On = obj.Updated_On;
                    checklist.Updated_By = obj.Updated_By ?? 0;
                    checklist.IncludeFillAndDrain = obj.IncludeFillAndDrain;
                    checklist.NameEdited = obj.NameEdited;

                    /* Set template obj */
                    IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    var checklistTemplate = await checklistRepository.GetSingle(x => x.Id == obj.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                        checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                        checklist.Checklist_Template_Id = checklistTemplate.Id;
                        checklist.AllowFlexibleHeaderAndFooter = checklistTemplate.AllowFlexibleHeaderAndFooter;
                        checklist.HeaderId = checklistTemplate.HeaderId;
                        checklist.FooterId = checklistTemplate.FooterId;
                        checklist.CertificateId = checklistTemplate.CertificateId;
                        checklist.CheckPointLabels = checklistTemplate.CheckPointLabels;

                        var systemCertificateObj = systemCertificates.FirstOrDefault(x => x.Id == checklistTemplate.CertificateId);
                        if (systemCertificateObj != null)
                        {
                            checklist.CertificateLogo = systemCertificateObj.CertificateLogo;
                        }
                    }
                    checklist.ChecklistModule = (int)ModuleIdConstants.ORDER;
                }
            }
            else if (module_id == (int)ModuleIdConstants.EQUIPMENT)
            {
                IDBRepository<EquipmentChecklist> dbRepository = new DBRepository<EquipmentChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var obj = await dbRepository.GetById(id);
                if (obj == null)
                {
                    return NotFound();
                }
                else
                {
                    checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;//equipment
                    checklist.Checklist_Id = obj.Checklist_Id;
                    checklist.Form_Id = obj.Form_Id;
                    checklist.Status = obj.Status ?? 0;
                    checklist.Id = obj.Id;
                    checklist.Name = obj.Name;
                    checklist.Equipment_Id = obj.Equipment_Id;
                    checklist.IncludeFillAndDrain = obj.IncludeFillAndDrain;

                    checklist.Updated_On = obj.Updated_On;
                    checklist.Updated_By = obj.Updated_By ?? 0;
                    checklist.Order_Id = obj.Order_Id ?? 0;

                    /* Set template obj */
                    IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var checklistTemplate = await checklistRepository.GetSingle(x => x.Id == obj.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                        checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                        checklist.Checklist_Template_Id = checklistTemplate.Id;
                        checklist.AllowFlexibleHeaderAndFooter = checklistTemplate.AllowFlexibleHeaderAndFooter;
                        checklist.HeaderId = checklistTemplate.HeaderId;
                        checklist.FooterId = checklistTemplate.FooterId;
                        checklist.CertificateId = checklistTemplate.CertificateId;
                        checklist.CheckPointLabels = checklistTemplate.CheckPointLabels;

                        var systemCertificateObj = systemCertificates.FirstOrDefault(x => x.Id == checklistTemplate.CertificateId);
                        if (systemCertificateObj != null)
                        {
                            checklist.CertificateLogo = systemCertificateObj.CertificateLogo;
                        }
                    }
                }
            }
            return checklist;
        }

        [HttpPut]
        [Route("update_checklist/{module}/{id}")]
        public async Task<ActionResult<bool>> UpdateChecklist(int id, int module, ChecklistSaveModel<OrderChecklist> checklistSaveModel)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            if ((int)ModuleIdConstants.ORDER == module)
            {
                IDBRepository<OrderChecklist> _dBRepository = new DBRepository<OrderChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var obj = await _dBRepository.GetById(id);
                if (obj != null)
                {

                    /*var checklistObj = checklistSaveModel.Checklist;
                    if (checklistObj != null && checklistObj.Status != null)
                    {
                        obj.Status = checklistObj.Status;
                        obj.Name = checklistObj.Name;
                    }*/
                    obj.Updated_On = DateTime.Now;
                    obj.Updated_By = -1;
                    var newObj = await _dBRepository.Update(obj);
                    return true;
                }
            }
            else if ((int)ModuleIdConstants.EQUIPMENT == module)
            {
                IDBRepository<EquipmentChecklist> _dBRepository = new DBRepository<EquipmentChecklist>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var obj = await _dBRepository.GetById(id);
                if (obj != null)
                {
                    obj.Updated_On = DateTime.Now;
                    obj.Updated_By = -1;
                    var newObj = await _dBRepository.Update(obj);
                    return true;
                }
            }

            return NotFound();
        }

        private WikiShareLinkEncodeModel getWikiInfo()
        {
            WikiShareLinkEncodeModel model = null;
            try
            {
                if (Request.Headers != null && Request.Headers.ContainsKey(Constants.OPEN_API_HEADER))
                {
                    var headerStr = Request.Headers[Constants.OPEN_API_HEADER];
                    var decryptedStr = HttpUtility.HtmlDecode(headerStr);
                    decryptedStr = EncryptDecryptHelper.Decrypt(decryptedStr);

                    model = JsonConvert.DeserializeObject<WikiShareLinkEncodeModel>(decryptedStr);
                }
            }
            catch
            {

            }
            if (model == null)
            {
                throw new Exception("Not a valid link!");
            }
            return model;
        }

        private async Task<string> getDbName(WikiShareLinkEncodeModel model)
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == model.Domain);
            if (tenantObj == null)
            {
                throw new Exception("Not a valid link, no tenant found!");
            }
            return tenantObj.DBName;
        }
    }
}
