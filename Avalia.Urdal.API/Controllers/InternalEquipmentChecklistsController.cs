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
    public class InternalEquipmentChecklistsController : ControllerBase
    {
        private readonly IDBRepository<InternalEquipmentChecklist> _dBRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        public InternalEquipmentChecklistsController(IDBRepository<InternalEquipmentChecklist> dBRepository,
            IConfiguration configuration,
            IDBRepository<DrainFill> drainFillRepository)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _drainFillRepository = drainFillRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<InternalEquipmentChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InternalEquipmentChecklist>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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
            var count = await _dBRepository.GetTotalCount(x => x.InternalEquipment_Id == equipment_id);
            return count;
        }

        [HttpGet]
        [Route("get_checklists/{equipment_id}")]
        public async Task<ActionResult<List<EquipmentChecklistViewModel>>> GetOrderAndEquipmentChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<Equipment> equipmentsRepo,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IMapper mapper,
            int equipment_id, int order_id)
        {
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            List<EquipmentChecklistViewModel> checklists = new List<EquipmentChecklistViewModel>();
            var orderChecklists = await _dBRepository.GetMultiple(x => x.InternalEquipment_Id == equipment_id);

            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var orders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();


            foreach (var item in orderChecklists)
            {
                EquipmentChecklistViewModel checklist = new EquipmentChecklistViewModel();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Equipment_Id = item.InternalEquipment_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                checklist.Checklist_Template_Id = item.Checklist_Template_Id;
                var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.InternalEquipment_Id);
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
                var createdUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdUserobj != null)
                {
                    checklist.Created_By_Name = createdUserobj.Name;
                    checklist.Created_By_Initial = createdUserobj.Initial;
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
        public async Task<ActionResult<List<EquipmentChecklistViewModel>>> GetLastCreatedEquipmentChecklists(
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
            var orderChecklistsResult = await _dBRepository.GetMultiple(x => x.InternalEquipment_Id == equipment_id);
            var orderChecklists = orderChecklistsResult.ToList().OrderByDescending(x => x.Updated_On).ToList();
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var orders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();

            foreach (var item in orderChecklists)
            {
                EquipmentChecklistViewModel checklist = new EquipmentChecklistViewModel();
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Equipment_Id = item.InternalEquipment_Id;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.InternalEquipment_Id);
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
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By ?? 0;
                checklist.Status = item.Status ?? 0;
                checklist.SharePoint_Id = item.SharePoint_Id;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By ?? 0;
                var createdUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdUserobj != null)
                {
                    checklist.Created_By_Name = createdUserobj.Name;
                    checklist.Created_By_Initial = createdUserobj.Initial;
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
            [FromServices] IPDOData<InternalEquipmentChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<InternalEquipmentChecklist>> Post(
            [FromServices] IAuthServices authServices,
            InternalEquipmentChecklist obj)
        {
            obj.Created_On = DateTime.Now;
            obj.Created_By = authServices.GetUserId();
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<InternalEquipmentChecklist>> Post(
            [FromServices] IAuthServices authServices,
            OrderEquipmentChecklistRenameModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                var checklistObj = await _dBRepository.GetSingle(x => x.Id == model.Id);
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

        [HttpPut("{id}")]
        public async Task<ActionResult<InternalEquipmentChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<InternalEquipment> internalEquipmentRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            [FromServices] IDBRepository<CheckList> checklistRepository,
            int id, ChecklistSaveModel<InternalEquipmentChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    if (!string.IsNullOrEmpty(checklistObj.Name)) obj.Name = checklistObj.Name;
                    obj.HasOpenDeviation = checklistObj.HasOpenDeviation;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var equipmentObj = await internalEquipmentRepository.GetSingle(x => x.Id == obj.InternalEquipment_Id);

                    if (equipmentObj != null)
                    {
                        string filename = $"{equipmentObj.Number}-{DateTime.Now.ToString("dd.MM.yyyy HH:mm")}";
                        var userObj = await userRepository.GetSingle(x => x.Id == obj.Updated_By);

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
                                equipmentObj = await sharePointFolderServices.SyncInternalEquipmentFolder(equipmentObj);
                                string subFolderName = "Checklists";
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
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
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