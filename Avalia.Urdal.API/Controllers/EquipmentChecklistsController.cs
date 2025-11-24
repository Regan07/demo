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
using Microsoft.Extensions.Configuration;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentChecklistsController : ControllerBase
    {
        private readonly IDBRepository<EquipmentChecklist> _dBRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerantRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly ILoggerManager _logger;
        private readonly IChecklistServices _checklistServices;
        private readonly IDBProcedureRepository _dbRepositoryProcedure;
        public EquipmentChecklistsController(IDBRepository<EquipmentChecklist> dBRepository,
            IConfiguration configuration,
            IDBRepository<DrainFill> drainFillRepository,
            IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerantRepository,
            ILoggerManager logger,
            IChecklistServices checklistServices,
            IDBProcedureRepository dbRepositoryProcedure)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _drainFillRepository = drainFillRepository;
            _logger = logger;
            _equipmentRefrigerantRepository = equipmentRefrigerantRepository;
            _checklistServices = checklistServices;
            _dbRepositoryProcedure = dbRepositoryProcedure;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentChecklist>> Get(int id)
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
        [Route("get_count/{equipment_Id}")]
        public async Task<ActionResult<int>> GetCount(int equipment_id)
        {
            var count = await _dBRepository.GetTotalCount(x => x.Equipment_Id == equipment_id);
            return count;
        }

        [HttpGet]
        [Route("get_equipment_inspection_checklists/{equipment_id}")]
        public async Task<IEnumerable<EquipmentInspectionChecklistViewModel>> GetEquipmentAndInspectionChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Equipment> equipmentsRepo,
            [FromServices] IDBRepository<Inspection> inspectionRepo,
            [FromServices] IDBRepository<InspectionChecklist> inspectionChecklistRepo,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            int equipment_id)
        {
            //var models = await equipmentModelRepo.GetAll();
            //var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            //var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            var checklistTemplates = await checklistTemplatesRepository.GetAll();

            List<EquipmentInspectionChecklistViewModel> checklists = new List<EquipmentInspectionChecklistViewModel>();
            var equipmentChecklists = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

            foreach (var item in equipmentChecklists)
            {
                EquipmentInspectionChecklistViewModel checklist = JsonConvert.DeserializeObject<EquipmentInspectionChecklistViewModel>(JsonConvert.SerializeObject(item));
                checklists.Add(checklist);
            }

            var inspections = await inspectionRepo.GetMultiple(x => x.EquipmentId == equipment_id);
            if (inspections != null && inspections.Any())
            {
                var inspectionIds = inspections.Select(x => x.Id).ToList();
                var inspectionChecklists = await inspectionChecklistRepo.GetMultiple(x => inspectionIds.Contains(x.Inspection_Id));
                if (inspectionChecklists != null && inspectionChecklists.Any())
                {
                    foreach (var item in inspectionChecklists)
                    {
                        EquipmentInspectionChecklistViewModel checklist = JsonConvert.DeserializeObject<EquipmentInspectionChecklistViewModel>(JsonConvert.SerializeObject(item));
                        var inspectionObj = inspections.FirstOrDefault(x => x.Id == item.Inspection_Id);

                        if (inspectionObj != null)
                        {
                            checklist.Inspection_ControlNumber = inspectionObj.ControlNumber;
                        }

                        checklists.Add(checklist);
                    }
                }
            }

            if (checklists != null && checklists.Any())
            {
                foreach (var checklist in checklists)
                {
                    /* Set template obj */
                    var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == checklist.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                        checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                        checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                        checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                        checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                        checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                        checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                        checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
                        checklist.Checklist_Template_Id = checklistTemplate.Id;
                    }

                    var userobj = users.FirstOrDefault(x => x.Id == checklist.Updated_By);
                    if (userobj != null)
                    {
                        checklist.Updated_By_Name = userobj.Name;
                        checklist.Updated_By_Initial = userobj.Initial;
                    }
                    checklist.Created_On = checklist.Created_On;
                    checklist.Created_By = checklist.Created_By ?? 0;
                    var createdByUserobj = users.FirstOrDefault(x => x.Id == checklist.Created_By);
                    if (createdByUserobj != null)
                    {
                        checklist.Created_By_Name = createdByUserobj.Name;
                        checklist.Created_By_Initial = createdByUserobj.Initial;
                    }
                }


            }

            return checklists;
        }

        [HttpGet]
        [Route("get_checklists/{equipment_id}")]
        public async Task<IEnumerable<EquipmentChecklistViewModel>> GetOrderAndEquipmentChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<Equipment> equipmentsRepo,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IDBRepository<SystemCertificate> systemCertificateRepository,
            [FromServices] IMapper mapper,
            int equipment_id, int order_id)
        {
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var systemCertificates = await systemCertificateRepository.GetAll();

            List<EquipmentChecklistViewModel> checklists = new List<EquipmentChecklistViewModel>();
            var equipmentChecklists = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            if (order_id != 0)
            {
                equipmentChecklists = equipmentChecklists.Where(x => x.Order_Id == order_id).ToList();
            }
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var orders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();


            foreach (var item in equipmentChecklists)
            {
                EquipmentChecklistViewModel checklist = new EquipmentChecklistViewModel();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.ChecklistModule = (int)ModuleIdConstants.EQUIPMENT;
                checklist.Equipment_Id = item.Equipment_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.Checklist_Template_Id = item.Checklist_Template_Id;
                checklist.MachineServiceRadioStatus = item.MachineServiceRadioStatus;
                checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;

                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                    checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
                    checklist.IsManualSave = checklistTemplate.IsManualSave ?? false;
                    checklist.AllowCustomizedChecklistDownloadName = checklistTemplate.AllowCustomizedChecklistDownloadName;
                    checklist.CustomizedChecklistDownloadName = checklistTemplate.CustomizedChecklistDownloadName;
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

                var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Equipment_Id);
                if (equipmentObj != null)
                {
                    checklist.Equipment_Name = equipmentObj.Number;
                    checklist.Equipment_Serial_Number = equipmentObj.Serial_Number;
                    checklist.Equipment_Barcode = equipmentObj.Barcode;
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
                checklist.Status = item.Status ?? 0;
                checklist.SharePoint_Id = item.SharePoint_Id;
                checklist.Order_Id = item.Order_Id ?? 0;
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
                var orderObj = orders.FirstOrDefault(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    checklist.Order_Number = orderObj.Number;
                }

                var drainAndFill = await _drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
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

                checklists.Add(checklist);
            }
            return checklists;
        }

        [HttpGet]
        [Route("get_last_created_checklists/{equipment_id}")]
        public async Task<IEnumerable<EquipmentChecklistViewModel>> GetLastCreatedEquipmentChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<Equipment> equipmentsRepo,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IMapper mapper,
            int equipment_id, int order_id)
        {
            List<EquipmentChecklistViewModel> checklists = new List<EquipmentChecklistViewModel>();
            var orderChecklistsEnumList = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id && x.Order_Id != order_id);
            var orderChecklists = orderChecklistsEnumList.OrderByDescending(x => x.Updated_On).ToList();
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var orders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();

            var lastOrder = orderChecklists.FirstOrDefault(x => x.Order_Id != null);
            if (lastOrder != null)
            {
                orderChecklists = orderChecklists.Where(x => x.Order_Id == lastOrder.Order_Id).ToList();
            }
            foreach (var item in orderChecklists)
            {
                EquipmentChecklistViewModel checklist = new EquipmentChecklistViewModel();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Equipment_Id = item.Equipment_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Equipment_Id);
                if (equipmentObj != null)
                {
                    checklist.Equipment_Name = equipmentObj.Number;
                    checklist.Equipment_Serial_Number = equipmentObj.Serial_Number;
                    checklist.Equipment_Barcode = equipmentObj.Barcode;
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
                checklist.Status = item.Status ?? 0;
                checklist.SharePoint_Id = item.SharePoint_Id;
                checklist.Order_Id = item.Order_Id ?? 0;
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
                var orderObj = orders.FirstOrDefault(x => x.Id == item.Order_Id);
                if (orderObj != null)
                {
                    checklist.Order_Number = orderObj.Number;
                }

                var drainAndFill = await _drainFillRepository.GetSingle(x => x.ChecklistId == checklist.Id);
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

                checklists.Add(checklist);
            }
            return checklists;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<EquipmentChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentChecklist>> Post(
            [FromServices] IUserAccessService userAccessServices,
            [FromServices] IAuthServices authServices,
            EquipmentChecklist obj)
        {
            var equipmentRefrigerants = await _equipmentRefrigerantRepository.GetMultiple(x => x.EquipmentId == obj.Equipment_Id);
            int circleNo = 0;
            if (equipmentRefrigerants != null && equipmentRefrigerants.Any())
            {
                circleNo = equipmentRefrigerants.Max(x => x.CircleNo);
            }
            var userId = authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = userId;
            obj.Created_By_CertificateNumber = await userAccessServices.GetUserCertificateNumber(userId);
            obj.CircleCount = circleNo == 0 ? 1 : circleNo;
            var newObj = await _dBRepository.Add(obj);

            await _checklistServices.SyncChecklistName((int)ModuleIdConstants.EQUIPMENT, newObj.Id);
            
            newObj = await _dBRepository.GetById(newObj.Id);

            return newObj;
        }


        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<EquipmentChecklist>> Post(
            [FromServices] IAuthServices authServices,
            [FromBody] OrderEquipmentChecklistRenameModel model)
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

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            // [FromServices] ISharePointGraphServices sharePointServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IOrderOverviewServices orderOverviewServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            [FromServices] IDBRepository<OrderHourPricing> _orderHourPricingRepository,
            int id, ChecklistSaveModel<EquipmentChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    obj.Is_Approved = checklistObj.Is_Approved;
                    obj.HasOpenDeviation = checklistObj.HasOpenDeviation;
                    if (checklistObj.DeviationId != null) obj.DeviationId = checklistObj.DeviationId;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                    obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                await _checklistServices.SyncChecklistName((int)ModuleIdConstants.EQUIPMENT, newObj.Id);

                newObj = await _dBRepository.GetById(newObj.Id);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var equipmentObj = await equipmentRepository.GetById(obj.Equipment_Id);
                    var orderObj = await orderRepository.GetById(obj.Order_Id ?? 0);

                    if (equipmentObj != null)
                    {
                        string filename = string.Empty;
                        var userObj = await userRepository.GetById(obj.Updated_By ?? 0);
                        if (orderObj != null)
                        {
                            filename = $"{orderObj.Number}-{DateTime.Now.ToString("dd.MM.yyyy HH:mm")}";

                            //add to orderoverview
                            if (newObj.IncludeFillAndDrain == true)
                            {
                                var drainFillObjs = await _drainFillRepository.GetMultiple(x => x.ChecklistId == newObj.Id && x.ModuleId != null && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);
                                foreach (var drainFillObj in drainFillObjs)
                                {
                                    if (drainFillObj != null && newObj.Order_Id != null)
                                    {
                                        if (userObj == null)
                                        {
                                            userObj = new User();
                                        }
                                        // Drain and fill!
                                        var drainFillObjForQty = orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                        decimal drainFillQty = drainFillObjForQty != null ? drainFillObjForQty.Qty : 0;

                                        var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == newObj.Order_Id);
                                        await orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, orderObj, fixedSalePriceItems);
                                    }
                                }
                            }
                        }
                        else
                        {
                            filename = $"{equipmentObj.Number ?? string.Empty}-{DateTime.Now.ToString("dd.MM.yyyy HH:mm")}";
                        }

                        if (!string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                        {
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
                                equipmentObj = await sharePointFolderServices.SyncEquipmentFolder(equipmentObj);
                                string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(equipmentObj.SharePoint_Id, equipmentObj.AzureSharePath, subFolderName);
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
                }
                return newObj;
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

        [HttpPost]
        [Route("precreateupdateequipment")]
        public async Task<ActionResult<PostCreateEquipmentModel>> PreCreateUpdateEquipment(PreCreateUpdateEquipmentModel model)//, Query query
        {
            return await _checklistServices.PreCreateUpdateEquipmentValues(model);
        }
    }
}