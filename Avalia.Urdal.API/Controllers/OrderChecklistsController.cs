using Microsoft.AspNetCore.Authentication.JwtBearer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderChecklistsController : ControllerBase
    {
        private readonly IDBRepository<OrderChecklist> _dBRepository;
        private readonly IConfiguration _configuration;
        public OrderChecklistsController(IDBRepository<OrderChecklist> dBRepository,
            IConfiguration configuration)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
        }

        [HttpGet]
        public ActionResult<List<OrderChecklist>> Get()
        {
            return _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public ActionResult<OrderChecklist> Get(int id)
        {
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


        [HttpGet]
        [Route("get_all_order_equipment_checklists")]
        public ActionResult<List<OrderEquipmentChecklist>> GetAllOrderAndEquipmentChecklists(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<DrainFill> drainFillRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IAuthServices authServices,
            [FromServices] IMapper mapper)
        {
            List<OrderEquipmentChecklist> checklists = new List<OrderEquipmentChecklist>();
            var userId = authServices.GetUserId();
            /*Take all checklist template items*/
            var checklistTemplates = checklistTemplatesRepository.GetAll();
            var orderChecklists = _dBRepository.GetAll();
            var users = usersRepository.GetAll();
            var models = equipmentModelRepo.GetAll();
            var fabricates = equipmentFabricateRepo.GetAll();
            var allProducts = productsRepository.GetAll();
            var allOrders = orderRepository.GetAll();

            foreach (var item in orderChecklists)
            {
                OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Order_Id = item.Order_Id;

                var orderObj = allOrders.Find(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    checklist.Order_Number = orderObj.Number;
                    checklist.Order_Name = orderObj.Name;
                    checklist.Is_User_Included_In_Order = checkUserIncludedInOrder(orderObj, userId);
                }

                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.NameEdited = item.NameEdited;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                }
                checklists.Add(checklist);
            }

            var equipmentChecklists = equipmentChecklistRepository.GetAll();
            var equipments = equipmentRepository.GetAll(); 
            foreach (var item in equipmentChecklists)
            {
                OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Equipment_Id = item.Equipment_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;

                var equipmentObj = equipments.Find(x => x.Id == item.Equipment_Id);
                if (equipmentObj != null)
                {
                    checklist.Equipment_Name = equipmentObj.Machine;
                    checklist.Equipment_Number = equipmentObj.Number;
                    checklist.Equipment_Serial_Number = equipmentObj.Serial_Number;
                    checklist.Equipment_Barcode = equipmentObj.Barcode;
                    checklist.Equipment_SharePoint_Id = equipmentObj.SharePoint_Id;

                    var orderObj = allOrders.Find(x => x.Id == item.Order_Id);
                    // dont set order id, equipment id both value, because in web, they using the difference
                    if (orderObj != null)
                    {
                        checklist.Is_User_Included_In_Order = checkUserIncludedInOrder(orderObj, userId);
                    }


                    var modelObj = models.FirstOrDefault(x => x.Id == equipmentObj.Model_Id);
                    if (modelObj != null)
                    {
                        checklist.Equipment_Model_Name = modelObj.Name;
                    }
                    var fabObj = fabricates.FirstOrDefault(x => x.Id == equipmentObj.Fabricate_Id);
                    if (fabObj != null)
                    {
                        checklist.Equipment_Fabricate_Name = fabObj.Name;
                    }
                }

                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                checklist.Order_Id = item.Order_Id ?? 0;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                var drainAndFill = drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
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
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                }

                checklists.Add(checklist);
            }

            return checklists;
        }

        private bool checkUserIncludedInOrder(Order order, int userId)
        {
            if (order.Responsible_Id == userId)
            {
                return true;
            } 
            if (order.ProjectLead_Id == userId)
            {
                return true;
            }
            if (!string.IsNullOrEmpty(order.Participant))
            {
                var orderParticipants = new List<int>();
                try
                {
                    orderParticipants = JsonConvert.DeserializeObject<List<int>>(order.Participant);
                } catch
                {
                    orderParticipants = new List<int>();
                } 
                if (orderParticipants.Contains(userId))
                {
                    return true;
                }
            }
            return false;
        }


        [HttpGet]
        [Route("get_order_equipment_checklists/{order_id}")]
        public ActionResult<List<OrderEquipmentChecklist>> GetOrderAndEquipmentChecklists(
            [FromServices]IDBRepository<Equipment> equipmentRepository,
            [FromServices]IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices]IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            [FromServices]IDBRepository<User> usersRepository,
            [FromServices]IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices]IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<DrainFill> drainFillRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IMapper mapper,
            int order_id)
        {
            List<OrderEquipmentChecklist> checklists = new List<OrderEquipmentChecklist>();
            /*Take all checklist template items*/
            var checklistTemplates = checklistTemplatesRepository.GetAll();
            var orderChecklists = _dBRepository.GetMultiple(x => x.Order_Id == order_id);
            var users = usersRepository.GetAll();
            var models = equipmentModelRepo.GetAll();
            var fabricates = equipmentFabricateRepo.GetAll();
            var allProducts = productsRepository.GetAll();

            foreach (var item in orderChecklists)
            {
                OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Order_Id = item.Order_Id;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.NameEdited = item.NameEdited;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if(userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                }
                checklists.Add(checklist);
            }
            
            var orderEquipments = orderEquipmentRepository.GetMultiple(x => x.Order_Id == order_id);
            if(orderEquipments != null && orderEquipments.Count > 0)
            {
                var equipmentChecklists = equipmentChecklistRepository.GetMultiple(x =>x.Order_Id == order_id);
                var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = equipmentRepository.GetMultiple(x => orderEquipmentIds.Contains(x.Id));
                foreach (var equipment in equipments)
                {
                    var currentEquipmentChecklists = equipmentChecklists.Where(x => x.Equipment_Id == equipment.Id);
                    foreach (var item in currentEquipmentChecklists)
                    {
                        OrderEquipmentChecklist checklist = new OrderEquipmentChecklist();
                        checklist.Checklist_Id = item.Checklist_Id;
                        checklist.Form_Id = item.Form_Id;
                        checklist.Status = item.Status ?? 0;
                        checklist.Id = item.Id;
                        checklist.Name = item.Name;
                        checklist.Equipment_Id = item.Equipment_Id;
                        checklist.Equipment_Name = equipment.Machine;
                        checklist.Equipment_Number = equipment.Number;
                        checklist.Equipment_Serial_Number = equipment.Serial_Number;
                        checklist.Equipment_Barcode = equipment.Barcode;
                        checklist.Equipment_SharePoint_Id = equipment.SharePoint_Id;
                        checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                        var modelObj = models.FirstOrDefault(x => x.Id == equipment.Model_Id);
                        if (modelObj != null)
                        {
                            checklist.Equipment_Model_Name = modelObj.Name;
                        }
                        var fabObj = fabricates.FirstOrDefault(x => x.Id == equipment.Fabricate_Id);
                        if (fabObj != null)
                        {
                            checklist.Equipment_Fabricate_Name = fabObj.Name;
                        }

                        checklist.Updated_On = item.Updated_On;
                        checklist.Updated_By = item.Updated_By ?? 0;
                        checklist.Order_Id = item.Order_Id ?? 0;
                        var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                        if (userobj != null)
                        {
                            checklist.Updated_By_Name = userobj.Name;
                            checklist.Updated_By_Initial = userobj.Initial;
                        }
                        var drainAndFill = drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
                        if(drainAndFill != null)
                        {
                            var drainAndFillView = mapper.Map<DrainFillViewModel>(drainAndFill);
                            var drainProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.DrainProductId);
                            if(drainProduct != null)
                            {
                                drainAndFillView.DrainProductNumber = drainProduct.Number;
                            }
                            var fillProduct = allProducts.FirstOrDefault(x => x.Id == drainAndFill.FillProductId);
                            if(fillProduct != null)
                            {
                                drainAndFillView.FillProductNumber = fillProduct.Number;
                            }
                            checklist.DrainFill = drainAndFillView;
                        }

                        /* Set template obj */
                        var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                        if (checklistTemplate != null)
                        {
                            checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                            checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                            checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                            checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        }

                        checklists.Add(checklist);
                    }
                }
            }

            return checklists;
        }

        [HttpPost]
        [Route("query")]
        public ActionResult<dynamic> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = pDOData.Run(tenantProvider.GetDBName(), query);
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public ActionResult<OrderChecklist> Post(
            [FromServices] IAuthServices authServices,
            OrderEquipmentChecklistRenameModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                var checklistObj = _dBRepository.GetSingle(x => x.Id == model.Id);
                if (checklistObj != null)
                {
                    checklistObj.Updated_On = DateTime.Now;
                    checklistObj.NameEdited = model.NameEdited;
                    checklistObj.Name = model.Name;
                    checklistObj.Updated_By = authServices.GetUserId();
                    return _dBRepository.Update(checklistObj);
                } else
                {
                    return NotFound();
                }
            } else
            {
                throw new Exception("Name Required");
            }
        }

        [HttpPost]
        public ActionResult<OrderChecklist> Post(
            [FromServices] IAuthServices authServices,
            OrderChecklist obj)
        {
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public ActionResult<OrderChecklist> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            [FromServices] ISharePointGraphServices sharePointServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            int id, ChecklistSaveModel<OrderChecklist> checklistSaveModel)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {

                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null && checklistObj.Status != null)
                {
                    obj.Status = checklistObj.Status;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var orderObj = orderRepository.GetSingle(x => x.Id == obj.Order_Id);

                    if (orderObj != null && !string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{orderObj.Number}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

                        var userObj = userRepository.GetSingle(x => x.Id == obj.Updated_By);
                        if (userObj != null)
                        {
                            filename = filename + "-" + userObj.Initial ?? string.Empty;
                        }
                        filename = filename + "-" + obj.Name;
                        if (!string.IsNullOrEmpty(newObj.SharePoint_Id))
                        {
                            string filePath = sharePointServices.GetFilePath(newObj.SharePoint_Id);
                            if (!string.IsNullOrEmpty(filePath))
                            {
                                filename = System.IO.Path.GetFileNameWithoutExtension(filePath);
                            } else
                            {
                                // Following condition added because that the file deleted from sharepoint, so that existing sharepoint id is invalid
                                newObj.SharePoint_Id = null;
                            }
                        }
                        filename = CommonHelper.getSafeNameForSharepoint(filename);
                        filename = filename + ".pdf";
                        string pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), filename);

                        pdfFile = checklistApiServices.DownloadFile(checklistSaveModel.ReportFileName, pdfFile);

                        if (System.IO.File.Exists(pdfFile))
                        {
                            if (string.IsNullOrEmpty(orderObj.SharePoint_Id))
                            {
                                orderObj = sharePointFolderServices.SyncOrderFolder(orderObj);
                                orderRepository.Update(orderObj);
                            } else
                            {
                                // If folder deleted by customer in sharepoint to avoid issues -- added by akash -- 29.10.2021
                                var orderFolderObj = sharePointServices.GetFolder(orderObj.SharePoint_Id);
                                if (orderFolderObj == null)
                                {
                                    orderObj.SharePoint_Id = null;
                                    orderObj = sharePointFolderServices.SyncOrderFolder(orderObj);
                                    orderRepository.Update(orderObj);
                                }
                            }

                            string subFolderName = "Checklists";
                            var checklistFolder = sharePointServices.FindOrCreateFolder(orderObj.SharePoint_Id, subFolderName);
                            if (!string.IsNullOrEmpty(newObj.SharePoint_Id))
                            {
                                string filePath = sharePointServices.GetFilePath(newObj.SharePoint_Id);
                                sharePointServices.UploadFile(checklistFolder.Id, new List<string> { pdfFile }, new Dictionary<string, object>());
                            }
                            else
                            {
                                var uploadedFile = sharePointServices.UploadFile(checklistFolder.Id, new List<string> { pdfFile }, new Dictionary<string, object>());
                                if (uploadedFile != null && uploadedFile.Count > 0)
                                {
                                    newObj.SharePoint_Id = uploadedFile[0].Id;
                                    _dBRepository.Update(newObj);
                                }
                            }
                        }
                        else
                        {
                            throw new Exception("No report file is found!");
                        }
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_updatedon/{id}")]
        public ActionResult<OrderChecklist> UpdateUpdatedOn(int id, OrderChecklist record)
        {
            var obj = _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                obj.Updated_On = record.Updated_On;
                return _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public ActionResult<bool> Delete(int id)
        {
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
            if (ids != null && ids.ids != null)
            {
                return _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private string GeneratePdfReport(HtmlContentModel contentModel)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string fileNameWrapper = string.IsNullOrEmpty(contentModel.VisibleFileName) ? "Rapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm") : contentModel.VisibleFileName;
            string filePath = tempDir + fileNameWrapper + ".pdf";

            string htmlContent = CommonHelper.Base64Decode(contentModel.Content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }
    }
}