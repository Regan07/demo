using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
    public class OfferChecklistsController : ControllerBase
    {
        private readonly IDBRepository<OfferChecklist> _dBRepository;
        private readonly ILoggerManager _logger;
        public OfferChecklistsController(IDBRepository<OfferChecklist> dBRepository,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IEnumerable<OfferChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OfferChecklist>> Get(int id)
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
        [Route("get_count/{offer_id}")]
        public async Task<ActionResult<int>> GetCount(int offer_id)
        {
            var count = await _dBRepository.GetTotalCount(x => x.Offer_Id == offer_id);
            return count;
        }

        [HttpGet]
        [Route("get_offer_equipment_checklists/{offer_id}")]
        public async Task<ActionResult<List<OfferChecklistViewModel>>> GetOfferAndEquipmentChecklists(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<DrainFill> drainFillRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IDBRepository<Event> eventsRepository,
            [FromServices] IMapper mapper,
            int offer_id)
        {
            List<OfferChecklistViewModel> checklists = new List<OfferChecklistViewModel>();
            /*Take all checklist template items*/
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var orderChecklists = await _dBRepository.GetMultiple(x => x.Offer_Id == offer_id);
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            var allDeviations = await eventsRepository.GetAll();

            foreach (var item in orderChecklists)
            {
                OfferChecklistViewModel checklist = new OfferChecklistViewModel();
                checklist.ChecklistModule = (int)ModuleIdConstants.OFFER;
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Offer_Id = item.Offer_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.NameEdited = item.NameEdited;
                checklist.HasOpenDeviation = item.HasOpenDeviation;
                checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                checklist.MachineServiceRadioStatus = item.MachineServiceRadioStatus;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By ?? 0;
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
                    checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                    // checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false; - confirm this
                    checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                    checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
                    checklist.Checklist_Template_Id = checklistTemplate.Id;
                }

                if (item.DeviationId != null && item.DeviationId != 0)
                {
                    checklist.DeviationId = item.DeviationId;
                    var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
                    if (deviationObj != null)
                    {
                        checklist.DeviationNumber = deviationObj.AutoNumber;
                        checklist.DeviationTitle = deviationObj.Title;
                    }
                }

                checklists.Add(checklist);
            }

            var offerEquipments = await offerEquipmentRepository.GetMultiple(x => x.Offer_Id == offer_id);
            if (offerEquipments != null && offerEquipments.Any())
            {
                var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Offer_Id == offer_id);
                var offerEquipmentIds = offerEquipments.Select(x => x.Equipment_Id).ToList();
                var equipments = await equipmentRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModelWithMachineAndHourMeter>(x => offerEquipmentIds.Contains(x.Id));
                foreach (var equipment in equipments)
                {
                    var currentEquipmentChecklists = equipmentChecklists.Where(x => x.Equipment_Id == equipment.Id);
                    foreach (var item in currentEquipmentChecklists)
                    {
                        OfferChecklistViewModel checklist = new OfferChecklistViewModel();
                        checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;
                        checklist.Checklist_Id = item.Checklist_Id;
                        checklist.Form_Id = item.Form_Id;
                        checklist.Status = item.Status ?? 0;
                        checklist.Id = item.Id;
                        checklist.Name = item.Name;
                        checklist.NameEdited = item.NameEdited;
                        checklist.Equipment_Id = item.Equipment_Id;
                        checklist.Equipment_Name = equipment.Machine;
                        checklist.Equipment_Number = equipment.Number;
                        checklist.Equipment_Serial_Number = equipment.Serial_Number;
                        checklist.Equipment_Barcode = equipment.Barcode;
                        checklist.Equipment_SharePoint_Id = equipment.SharePoint_Id;
                        checklist.Equipment_HourMeter = equipment.HourMeter;
                        checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                        checklist.HasOpenDeviation = item.HasOpenDeviation;
                        checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                        checklist.MachineServiceRadioStatus = item.MachineServiceRadioStatus;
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

                        // checklist.Order_Id = item.Order_Id ?? 0;
                        checklist.Updated_On = item.Updated_On;
                        checklist.Updated_By = item.Updated_By ?? 0;
                        var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                        if (userobj != null)
                        {
                            checklist.Updated_By_Name = userobj.Name;
                            checklist.Updated_By_Initial = userobj.Initial;
                        }
                        checklist.Created_On = item.Created_On;
                        checklist.Created_By = item.Created_By ?? 0;
                        var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                        if (createdByUserobj != null)
                        {
                            checklist.Created_By_Name = createdByUserobj.Name;
                            checklist.Created_By_Initial = createdByUserobj.Initial;
                        }
                        var drainAndFill = await drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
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

                        if (item.DeviationId != null && item.DeviationId != 0)
                        {
                            checklist.DeviationId = item.DeviationId;
                            var deviationObj = allDeviations.FirstOrDefault(x => x.Id == item.DeviationId);
                            if (deviationObj != null)
                            {
                                checklist.DeviationNumber = deviationObj.AutoNumber;
                                checklist.DeviationTitle = deviationObj.Title;
                            }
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
                            checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                            checklist.Checklist_Template_Id = checklistTemplate.Id;
                            // checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false; --
                            checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                            checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
                        }

                        checklists.Add(checklist);
                    }
                }
            }

            return checklists;
        }

        [HttpGet]
        [Route("get_checklists/{offer_id}")]
        public async Task<IEnumerable<OfferChecklistViewModel>> GetOfferChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<Product> productsRepository,
            int offer_id)
        {
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            List<OfferChecklistViewModel> checklists = new List<OfferChecklistViewModel>();
            var offerChecklists = await _dBRepository.GetMultiple(x => x.Offer_Id == offer_id);
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var offers = await offerRepository.GetAllWithProjection<DTO_OfferSimplifiedModelWithNameAndSharepointId>();


            foreach (var item in offerChecklists)
            {
                OfferChecklistViewModel checklist = new OfferChecklistViewModel();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.Checklist_Template_Id = item.Checklist_Template_Id;
                var offerObj = offers.FirstOrDefault(x => x.Id == item.Offer_Id);
                if (offerObj != null)
                {
                    checklist.Offer_Name = offerObj.Name;
                    checklist.Offer_Number = offerObj.Number;
                    checklist.Offer_SharePoint_Id = offerObj.SharePoint_Id;
                }
                checklist.Status = item.Status ?? 0;
                checklist.SharePoint_Id = item.SharePoint_Id;
                checklist.Offer_Id = item.Offer_Id;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By ?? 0;
                var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdByUserobj != null)
                {
                    checklist.Created_By_Name = createdByUserobj.Name;
                    checklist.Created_By_Initial = createdByUserobj.Initial;
                }

                checklists.Add(checklist);
            }
            return checklists;
        }


        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OfferChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<OfferChecklist>> Post(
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
        public async Task<ActionResult<OfferChecklist>> Post(
            [FromServices] IAuthServices authServices,
            OfferChecklist obj)
        {
            obj.Created_On = DateTime.Now;
            obj.Created_By = authServices.GetUserId();
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpGet]
        [Route("move_to_offer/{id}/{offer_id}")]
        public async Task<ActionResult<bool>> MoveToOffer(int id, int offer_id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Offer_Id = offer_id;
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OfferChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            int id, ChecklistSaveModel<OfferChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    obj.HasOpenDeviation = checklistObj.HasOpenDeviation;
                    if (checklistObj.DeviationId != null) obj.DeviationId = checklistObj.DeviationId;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                    obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                    obj.ShowWarningForOverview = checklistObj.ShowWarningForOverview;
                    obj.OrderOverviewProducts = checklistObj.OrderOverviewProducts;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var offerObj = await offerRepository.GetById(obj.Offer_Id);

                    if (offerObj != null && !string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{offerObj.Number}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

                        var userObj = await userRepository.GetById(obj.Updated_By ?? 0);
                        if (userObj != null)
                        {
                            filename = filename + "-" + userObj.Initial ?? string.Empty;
                        }
                        filename = filename + "-" + obj.Name;

                        filename = CommonHelper.getSafeNameForSharepoint(filename);
                        filename = filename + ".pdf";
                        string pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), filename);

                        if (await checklistApiServices.IsChecklistCreatedOnDigitool(newObj.Checklist_Template_Id ?? 0))
                        {
                            pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), checklistSaveModel.ReportFileName);
                        }
                        else
                        {
                            pdfFile = await checklistApiServices.DownloadFile(checklistSaveModel.ReportFileName, pdfFile);
                        }

                        if (System.IO.File.Exists(pdfFile))
                        {
                            offerObj = await sharePointFolderServices.SyncOfferFolder(offerObj);
                            await offerRepository.Update(offerObj);

                            string subFolderName = "Checklists";
                            var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(offerObj.SharePoint_Id, offerObj.AzureSharePath, subFolderName);
                            if (!string.IsNullOrEmpty(checklistFolderPath))
                            {
                                var uploadedFile = await documentManagementServices.UploadFile(checklistFolderPath, pdfFile, new Dictionary<string, object>());
                                if (uploadedFile != null)
                                {
                                    newObj.SharePoint_Id = uploadedFile.SharePointId;
                                    newObj.AzureSharePath = uploadedFile.AzurePath;
                                    await _dBRepository.Update(newObj);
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
        public async Task<ActionResult<OfferChecklist>> UpdateUpdatedOn(int id, OfferChecklist record)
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
                    _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {checklist.Id}, name: {checklist.Name}");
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