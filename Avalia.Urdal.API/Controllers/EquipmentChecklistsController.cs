using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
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

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentChecklistsController : ControllerBase
    {
        private readonly IDBRepository<EquipmentChecklist> _dBRepository;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly ILoggerManager _logger;
        public EquipmentChecklistsController(IDBRepository<EquipmentChecklist> dBRepository,
            IConfiguration configuration,
            IDBRepository<DrainFill> drainFillRepository,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _drainFillRepository = drainFillRepository;
            _logger = logger;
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
            var records = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            return records.Count();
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
            [FromServices] IMapper mapper,
            int equipment_id, int order_id)
        {
            var models = await equipmentModelRepo.GetAll();
            var fabricates = await equipmentFabricateRepo.GetAll();
            var equipments = await equipmentsRepo.GetAllWithProjection<DTO_EquipmentSimplifiedModelWithBarcodeAndModelAndFabricateId>();
            var allProducts = await productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModel>();
            List<EquipmentChecklistViewModel> checklists = new List<EquipmentChecklistViewModel>();
            var orderChecklists = await _dBRepository.GetMultiple(x => x.Equipment_Id == equipment_id);
            if (order_id != 0)
            {
                orderChecklists = orderChecklists.Where(x => x.Order_Id == order_id).ToList();
            }
            var users = await usersRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var orders = await orderRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();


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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentChecklist>> Post(
            [FromServices] IAuthServices authServices,
            EquipmentChecklist obj)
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
        public async Task<ActionResult<EquipmentChecklist>> Post(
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
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    //upload to sharepoint
                    var equipmentObj = await equipmentRepository.GetById(obj.Equipment_Id);
                    var orderObj = await orderRepository.GetById(obj.Order_Id ?? 0);

                    if (equipmentObj != null && orderObj != null)
                    {
                        string filename = $"{orderObj.Number}-{DateTime.Now.ToString("dd.MM.yyyy HH:mm")}";
                        var userObj = await userRepository.GetById(obj.Updated_By ?? 0);

                        //add to orderoverview
                        var drainFillObj = await _drainFillRepository.GetSingle(x => x.ChecklistId == newObj.Id);
                        if (drainFillObj != null && newObj.Order_Id != null)
                        {
                            if (userObj == null)
                            {
                                userObj = new User();
                            }


                            //decimal filledQty = 0;
                            if (drainFillObj.DrainFillType == null || drainFillObj.DrainFillType == 0)
                            {
                                drainFillObj.DrainFillType = Constants.DRAINFILL_TYPE_RETURN;
                            }

                            // Adjust the stock for drain and fill products when checklist completes!
                            bool isSameProduct = isSameProductForDrainAndFill(drainFillObj);
                            bool isReturnType = drainFillObj.DrainFillType == Constants.DRAINFILL_TYPE_RETURN;
                            bool isReuseType = drainFillObj.DrainFillType == Constants.DRAINFILL_TYPE_REUSE;
                            decimal drainFillQty = 0;
                            var listOfProducts = new List<DrainAndFillStockWrapper>();

                            if (isSameProduct && isReturnType || !isSameProduct && isReturnType)
                            {
                                // if it is same/different product & type is return then consider only the fill product!
                                drainFillQty = drainFillObj.FillQty;

                                listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = true, ProductId = drainFillObj.FillProductId, Qty = drainFillObj.FillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                            }
                            else if (isSameProduct && isReuseType)
                            {
                                // if it is same product  & type is reuse then consider drain(increase stock) & fill(reduce stock) product!
                                drainFillQty = drainFillObj.FillQty - drainFillObj.DrainQty;

                                listOfProducts.Add(new DrainAndFillStockWrapper() { ProductId = drainFillObj.DrainProductId, Qty = drainFillObj.DrainQty, WarehouseId = drainFillObj.DrainWarehouseId ?? 0, LocationId = drainFillObj.DrainLocationId ?? 0 });
                                listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = true, ProductId = drainFillObj.FillProductId, Qty = drainFillObj.FillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                            }
                            else if (!isSameProduct && isReuseType)
                            {
                                // if it is different product & type is reuse then consider drain(increase stock) & fill(reduce stock) product!
                                drainFillQty = drainFillObj.FillQty;

                                listOfProducts.Add(new DrainAndFillStockWrapper() { ProductId = drainFillObj.DrainProductId, Qty = drainFillObj.DrainQty, WarehouseId = drainFillObj.DrainWarehouseId ?? 0, LocationId = drainFillObj.DrainLocationId ?? 0 });
                                listOfProducts.Add(new DrainAndFillStockWrapper() { IsTakeOut = true, ProductId = drainFillObj.FillProductId, Qty = drainFillObj.FillQty, WarehouseId = drainFillObj.FillWarehouseId ?? 0, LocationId = drainFillObj.FillLocationId ?? 0 });
                            }

                            await orderOverviewServices.DrainAndFillStockAdjustment(orderObj.Id, listOfProducts);

                            await orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, newObj.Order_Id ?? 0);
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
                                string subFolderName = "Checklists";
                                var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(equipmentObj.SharePoint_Id, equipmentObj.AzureSharePath, subFolderName);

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
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        private bool isSameProductForDrainAndFill(DrainFill drainFill)
        {
            return drainFill.DrainProductId == drainFill.FillProductId;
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