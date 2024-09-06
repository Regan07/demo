using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InspectionChecklistsController : ControllerBase
    {
        private readonly IDBRepository<InspectionChecklist> _dBRepository;
        private readonly ILoggerManager _logger;
        public InspectionChecklistsController(IDBRepository<InspectionChecklist> dBRepository,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IEnumerable<InspectionChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InspectionChecklist>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
        [Route("get_inspection_checklists/{inspection_id}")]
        public async Task<ActionResult<List<InspectionChecklistViewModel>>> GetInspectionChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            int inspection_id)
        {
            List<InspectionChecklistViewModel> checklists = new List<InspectionChecklistViewModel>();
            /*Take all checklist template items*/
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var inspectionChecklists = await _dBRepository.GetMultiple(x => x.Inspection_Id == inspection_id);
            var users = await usersRepository.GetAll();

            foreach (var item in inspectionChecklists)
            {
                InspectionChecklistViewModel checklist = new InspectionChecklistViewModel();
                checklist.ChecklistModule = (int)ModuleIdConstants.INSPECTION;
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Inspection_Id = item.Inspection_Id;
                checklist.NameEdited = item.NameEdited;
                checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By;
                var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdByUserobj != null)
                {
                    checklist.Created_By_Name = createdByUserobj.Name;
                    checklist.Created_By_Initial = createdByUserobj.Initial;
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                    checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    checklist.Checklist_Template_Id = checklistTemplate.Id;
                    checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
                }

                checklists.Add(checklist);
            }

            return checklists;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InspectionChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<InspectionChecklist>> Post(
            [FromServices] IAuthServices authServices,
            OrderEquipmentChecklistRenameModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                var checklistObj = await _dBRepository.GetById(model.Id);
                if (checklistObj != null)
                {
                    checklistObj.Updated_On = DateTime.Now;
                    checklistObj.NameEdited = model.NameEdited;
                    checklistObj.Name = model.Name;
                    checklistObj.Updated_By = authServices.GetUserId();
                    return await _dBRepository.Update(checklistObj);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                throw new Exception("Name Required");
            }
        }

        [HttpPost]
        public async Task<ActionResult<InspectionChecklist>> Post(
            [FromServices] IAuthServices authServices,
            InspectionChecklist obj)
        {
            obj.Created_On = DateTime.Now;
            obj.Created_By = authServices.GetUserId();
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpGet]
        [Route("move_to_inspection/{id}/{inspection_id}")]
        public async Task<ActionResult<bool>> MoveToOrder(int id, int inspection_id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Inspection_Id = inspection_id;
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_checklists_ids_for_archive/{inspection_id}")]
        public async Task<IEnumerable<DTO_InspectionChecklistSimplifiedModel>> GetChecklistsIdsForArchive(int inspection_id,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository)
        {
            var inspectionChecklists = await _dBRepository.GetMultipleWithProjection<DTO_InspectionChecklistSimplifiedModel>(x => x.Inspection_Id == inspection_id);
            foreach (var checklist in inspectionChecklists)
            {
                var checklistTemplate = await checklistTemplatesRepository.GetById(checklist.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                }
            }
            return inspectionChecklists;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InspectionChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<Inspection> inspectionRepository,
            [FromServices] IDBRepository<DrainFill> drainFillRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderHourPricing> orderHourPricingRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            int id, ChecklistSaveModel<InspectionChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                    obj.Defect1TotalCount = checklistObj.Defect1TotalCount;
                    obj.Defect2TotalCount = checklistObj.Defect2TotalCount;
                    obj.DefectCounts = checklistObj.DefectCounts;
                    obj.DefectsApproved = checklistObj.DefectsApproved;
                    obj.Is_Approved = checklistObj.Is_Approved;
                    if (checklistObj.MachineServiceRadioStatus != null) obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    var inspectionObj = await inspectionRepository.GetById(obj.Inspection_Id);
                    var userObj = await userRepository.GetById(obj.Updated_By);
                    if (userObj == null)
                    {
                        userObj = new User();
                    }

                    // add to orderoverview
                    if (inspectionObj != null && inspectionObj.OrderId != null && inspectionObj.OrderId > 0 && inspectionObj.EquipmentId != null && inspectionObj.EquipmentId > 0)
                    {
                        var orderObj = await orderRepository.GetById(inspectionObj.OrderId ?? 0);
                        if (orderObj != null)
                        {
                            var equipmentObj = await equipmentRepository.GetById(inspectionObj.EquipmentId ?? 0);
                            if (equipmentObj != null)
                            {
                                var drainFillObjs = await drainFillRepository.GetMultiple(x => x.ChecklistId == newObj.Id);
                                foreach (var drainFillObj in drainFillObjs)
                                {
                                    if (drainFillObj != null && orderObj.Id != 0)
                                    {
                                        // Drain and fill!
                                        var drainFillObjForQty = orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                        decimal drainFillQty = drainFillObjForQty != null ? drainFillObjForQty.Qty : 0;

                                        var fixedSalePriceItems = await orderHourPricingRepository.GetMultiple(x => x.OrderId == orderObj.Id);
                                        await orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, orderObj, fixedSalePriceItems);
                                    }
                                }
                            }
                        }
                    }

                    //upload to sharepoint
                    if (inspectionObj != null && !string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{inspectionObj.ControlNumber}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

                        if (userObj != null)
                        {
                            filename = filename + "-" + userObj.Initial ?? string.Empty;
                        }
                        filename = filename + "-" + obj.Name;

                        filename = CommonHelper.getSafeNameForSharepoint(filename);
                        filename = filename + ".pdf";
                        string pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), filename);

                        if (await checklistApiServices.IsChecklistCreatedOnDigitool(newObj.Checklist_Template_Id))
                        {
                            pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), checklistSaveModel.ReportFileName);
                        }
                        else
                        {
                            pdfFile = await checklistApiServices.DownloadFile(checklistSaveModel.ReportFileName, pdfFile);
                        }

                        if (System.IO.File.Exists(pdfFile))
                        {
                            inspectionObj = await sharePointFolderServices.SyncInspectionFolder(inspectionObj);
                            await inspectionRepository.Update(inspectionObj);

                            string subFolderName = "Checklists";
                            var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(inspectionObj.SharePoint_Id, inspectionObj.AzureSharePath, subFolderName);
                            var uploadedFile = await documentManagementServices.UploadFile(checklistFolderPath, pdfFile, new Dictionary<string, object>());
                            if (uploadedFile != null)
                            {
                                newObj.SharePoint_Id = uploadedFile.SharePointId;
                                newObj.AzureSharePath = uploadedFile.AzurePath;
                                await _dBRepository.Update(newObj);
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
        public async Task<ActionResult<InspectionChecklist>> UpdateUpdatedOn(int id, InspectionChecklist record)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Updated_On = record.Updated_On;
                return await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {obj.Id}, name: {obj.Name}");
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IAuthServices authServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var checklists = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var checklist in checklists)
                {
                    _logger.LogInfo($"{authServices.GetUserId()} is deleted checklist id: {checklist.Id}, name: {checklist.Name}");
                    await _dBRepository.Delete(checklist);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}