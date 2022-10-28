using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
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
        public WikiOpenApiController(IAdminDBRepository<Tenant> tenantsRepository,
            IConfiguration configuration)
        {
            _tenantsRepository = tenantsRepository;
            _configuration = configuration;
        }

        [HttpGet]
        [Route("get_wiki")]
        public async Task<Wiki> GetWiki()
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            IDBRepository<Wiki> wikiRepository = new DBRepository<Wiki>(_configuration, dbName);

            return await wikiRepository.GetById(wikiInfo.WikiId);
        }

        [HttpGet]
        [Route("get_users")]
        public async Task<IEnumerable<User>> GetUsers()
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            IDBRepository<User> usersRepository = new DBRepository<User>(_configuration, dbName);
            var users = await usersRepository.GetMultiple(x => x.Is_Active != null && (bool)x.Is_Active && x.Is_Employee != null && (bool)x.Is_Employee);
            return users.OrderBy(x => x.Name);
        }

        [HttpGet]
        [Route("get_checklist_form_id/{id}/{module_id}")]
        public async Task<ActionResult<string>> GetChecklistFormForm(int id, int module_id)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);

            if(module_id == (int)ModuleIdConstants.ORDER)
            {
                IDBRepository<OrderChecklist> dbRepository = new DBRepository<OrderChecklist>(_configuration, dbName);
                var obj = await dbRepository.GetById(id);
                if(obj == null)
                {
                    return NotFound();
                }
                else
                {
                    return obj.Form_Id;
                }
            }
            else if(module_id == (int)ModuleIdConstants.EQUIPMENT)
            {
                IDBRepository<EquipmentChecklist> dbRepository = new DBRepository<EquipmentChecklist>(_configuration, dbName);
                var obj = await dbRepository.GetById(id);
                if (obj == null)
                {
                    return NotFound();
                }
                else
                {
                    return obj.Form_Id;
                }
            }
            return null;
        }

        [HttpPut]
        [Route("update_order_checklist/{id}")]
        public async Task<ActionResult<OrderChecklist>> UpdateOrderChecklist(int id, ChecklistSaveModel<OrderChecklist> checklistSaveModel)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            IDBRepository<OrderChecklist> _dBRepository = new DBRepository<OrderChecklist>(_configuration, dbName);
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {

                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null && checklistObj.Status != null)
                {
                    obj.Status = checklistObj.Status;
                    obj.Name = checklistObj.Name;
                }
                obj.Updated_On = DateTime.Now;
                var userId = -1;
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_equipment_checklist/{id}")]
        public async Task<ActionResult<EquipmentChecklist>> UpdateEquipmentChecklist(int id, ChecklistSaveModel<EquipmentChecklist> checklistSaveModel)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            IDBRepository<EquipmentChecklist> _dBRepository = new DBRepository<EquipmentChecklist>(_configuration, dbName);
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {

                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null && checklistObj.Status != null)
                {
                    obj.Status = checklistObj.Status;
                    obj.Name = checklistObj.Name;
                }
                obj.Updated_On = DateTime.Now;
                var userId = -1;
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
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
            if(model == null)
            {
                throw new Exception("Not a valid link!");
            }
            return model;
        }

        private async Task<string> getDbName(WikiShareLinkEncodeModel model)
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == model.Domain);
            if(tenantObj == null)
            {
                throw new Exception("Not a valid link, no tenant found!");
            }
            return tenantObj.DBName;
        }
    }
}
