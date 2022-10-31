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
        public async Task<ActionResult<OrderEquipmentChecklist>> GetChecklistFormForm(int id, int module_id)
        {
            var wikiInfo = getWikiInfo();
            var dbName = await getDbName(wikiInfo);
            var checklist = new OrderEquipmentChecklist();

            if (module_id == (int)ModuleIdConstants.ORDER)
            {
                IDBRepository<OrderChecklist> dbRepository = new DBRepository<OrderChecklist>(_configuration, dbName);
                var obj = await dbRepository.GetById(id);
                if(obj == null)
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

                    /*IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, dbName);

                    var orderObj = await orderRepository.GetSingle(x => x.Id == obj.Order_Id);
                    if (orderObj != null)
                    {
                        checklist.Order_Number = orderObj.Number;
                        checklist.Order_Name = orderObj.Name;
                        checklist.Is_User_Included_In_Order = false; // checkUserIncludedInOrder(orderObj, userId);
                    }*/

                    checklist.Updated_On = obj.Updated_On;
                    checklist.Updated_By = obj.Updated_By ?? 0;
                    checklist.IncludeFillAndDrain = obj.IncludeFillAndDrain;
                    checklist.NameEdited = obj.NameEdited;
                    /*IDBRepository<User> userRepository = new DBRepository<User>(_configuration, dbName);

                    var userobj = await userRepository.GetSingle(x => x.Id == obj.Updated_By);
                    if (userobj != null)
                    {
                        checklist.Updated_By_Name = userobj.Name;
                        checklist.Updated_By_Initial = userobj.Initial;
                    }*/
                    /* Set template obj */
                    IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(_configuration, dbName);

                    var checklistTemplate = await checklistRepository.GetSingle(x => x.Id == obj.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    }
                    checklist.ChecklistModule = (int)ModuleIdConstants.ORDER;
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
                    checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;//equipment
                    checklist.Checklist_Id = obj.Checklist_Id;
                    checklist.Form_Id = obj.Form_Id;
                    checklist.Status = obj.Status ?? 0;
                    checklist.Id = obj.Id;
                    checklist.Name = obj.Name;
                    checklist.Equipment_Id = obj.Equipment_Id;
                    checklist.IncludeFillAndDrain = obj.IncludeFillAndDrain;

                    /*IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(_configuration, dbName);
                    var equipmentObj = await equipmentRepository.GetSingle(x => x.Id == obj.Equipment_Id);
                    if (equipmentObj != null)
                    {
                        checklist.Equipment_Name = equipmentObj.Machine;
                        checklist.Equipment_Number = equipmentObj.Number;
                        checklist.Equipment_Serial_Number = equipmentObj.Serial_Number;
                        checklist.Equipment_Barcode = equipmentObj.Barcode;
                        checklist.Equipment_SharePoint_Id = equipmentObj.SharePoint_Id;

                        *//*IDBRepository<Order> orderRepository = new DBRepository<Order>(_configuration, dbName);
                        var orderObj = await orderRepository.GetSingle(x => x.Id == obj.Order_Id);
                        // dont set order id, equipment id both value, because in web, they using the difference
                        if (orderObj != null)
                        {
                            checklist.Is_User_Included_In_Order = false; // checkUserIncludedInOrder(orderObj, userId);
                        }*/


                        /*var modelObj = models.FirstOrDefault(x => x.Id == equipmentObj.Model_Id);
                        if (modelObj != null)
                        {
                            checklist.Equipment_Model_Name = modelObj.Name;
                        }
                        var fabObj = fabricates.FirstOrDefault(x => x.Id == equipmentObj.Fabricate_Id);
                        if (fabObj != null)
                        {
                            checklist.Equipment_Fabricate_Name = fabObj.Name;
                        }*//*
                    }*/

                    checklist.Updated_On = obj.Updated_On;
                    checklist.Updated_By = obj.Updated_By ?? 0;
                    checklist.Order_Id = obj.Order_Id ?? 0;
                    /*IDBRepository<User> userRepository = new DBRepository<User>(_configuration, dbName);

                    var userobj = await userRepository.GetSingle(x => x.Id == obj.Updated_By);
                    if (userobj != null)
                    {
                        checklist.Updated_By_Name = userobj.Name;
                        checklist.Updated_By_Initial = userobj.Initial;
                    }*/
                    /*var drainAndFill = await drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
                    if (drainAndFill != null)
                    {
                        var drainAndFillView = mapper.Map<DrainFillViewModel>(drainAndFill);
                        var drainProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.DrainProductId);
                        if (drainProduct != null)
                        {
                            drainAndFillView.DrainProductNumber = drainProduct.Number;
                        }
                        var fillProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.FillProductId);
                        if (fillProduct != null)
                        {
                            drainAndFillView.FillProductNumber = fillProduct.Number;
                        }
                        checklist.DrainFill = drainAndFillView;
                    }*/
                    /* Set template obj */
                    IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(_configuration, dbName);
                    var checklistTemplate = await checklistRepository.GetSingle(x => x.Id == obj.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    }
                }
            }
            return checklist;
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
