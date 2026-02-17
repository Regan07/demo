using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.Cache;
using Avalia.Urdal.Cache.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using Spire.Pdf;
using Spire.Pdf.Conversion;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Widget;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ChecklistServices : IChecklistServices
    {
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;
        string[] SurveyComponentValueKeys = new string[] { "question", "answer", "date", "signature", "comments" };

        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<CustomerChecklist> _customerChecklistRepository;
        private readonly IDBRepository<OfferChecklist> _offerChecklistRepository;
        private readonly IDBRepository<HseChecklist> _hseChecklistRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _refrigerantRepository;
        private readonly IDBRepository<InternalEquipmentChecklist> _internalEquipmentChecklistRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<ProductionOrderChecklist> _productionOrderChecklistRepository;
        private readonly IDBRepository<CheckList> _checklistFormsRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<ListConfiguration> _listConfigurationRepository;
        private readonly IDBRepository<DrainFill> _drainFillRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly IDBRepository<EquipmentCategory> _equipmentCategoryRepository;
        private readonly IDBRepository<EquipmentType> _equipmentTypeRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<Offer> _offerRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<InternalEquipment> _internalEquipmentRepository;
        private readonly ICacheServices<EquipmentCategory> _equipmentCategoryCacheServices;
        private readonly ICacheServices<EquipmentType> _equipmentTypeCacheServices;
        private readonly ICacheServices<EquipmentFabricate> _equipmentFabricateCacheServices;
        private readonly ICacheServices<EquipmentModel> _equipmentModelCacheServices;

        private readonly IInspectionServices _inspectionServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IOfferOrderOverviewService _offerOrderOverviewServices;
        private readonly IModuleServices _modulePlaceholderServices;
        private readonly IDBProcedureRepository _dbRepositoryProcedure;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDocumentManagementServices _documentManagementServices;

        private readonly List<string> _excelColumns = new List<string>() { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L", "M", "N", "O", "P", "Q", "R", "S", "T", "U", "V", "W", "X", "Y", "Z" };

        //NO DB REFERENCE SHOULD BE ADDED HERE
        public ChecklistServices(
                                        IWebHostEnvironment hostingEnvironment,
                                        ILoggerManager logger,
                                        IMapper mapper,
                                        IDBRepository<OrderChecklist> orderChecklistRepository,
                                        IDBRepository<OfferChecklist> offerChecklistRepository,
                                        IDBRepository<CustomerChecklist> customerChecklistRepository,
                                        IDBRepository<HseChecklist> hseChecklistRepository,
                                        IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
                                        IDBRepository<InternalEquipmentChecklist> internalEquipmentChecklistRepository,
                                        IDBRepository<ProductionOrderChecklist> productionOrderChecklistRepository,
                                        IDBRepository<User> userRepository,
                                        IDBRepository<DrainFill> drainFillRepository,
                                        IDBRepository<OrderHourPricing> orderHourPricingRepository,
                                        IChecklistApiServices checklistApiServices,
                                        IAuthServices authServices,
                                        IDBRepository<CheckList> checklistFormsRepository,
                                        IConfiguration configuration,
                                        IDBRepository<InspectionChecklist> inspectionChecklistRepository,
                                        IDBRepository<ListConfiguration> listConfigurationRepository,
                                        IDBRepository<Translation> translationRepository,
                                        IDBRepository<SystemConfiguration> systemConfigRepository,
                                        IChecklistApiConfiguration checklistApiConfiguration,
                                        IDBRepository<EquipmentCategory> equipmentCategoryRepository,
                                        IDBRepository<EquipmentType> equipmentTypeRepository,
                                        IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
                                        IDBRepository<EquipmentModel> equipmentModelRepository,
                                        IDBRepository<Building> buildingRepository,
                                        IDBRepository<Inspection> inspectionRepository,
                                        IDBRepository<Order> orderRepository,
                                        IDBRepository<Offer> offerRepository,
                                        IDBRepository<Customer> customerRepository,
                                        IDBRepository<Equipment> equipmentRepository,
                                        IDBRepository<InternalEquipment> internalEquipmentRepository,
                                        ICacheServices<EquipmentCategory> equipmentCategoryCacheServices,
                                        ICacheServices<EquipmentType> equipmentTypeCacheServices,
                                        ICacheServices<EquipmentFabricate> equipmentFabricateCacheServices,
                                        ICacheServices<EquipmentModel> equipmentModelCacheServices,
                                        IDBRepository<EquipmentRefrigerantDetail> refrigerantRepository,
                                        IOrderOverviewServices orderOverviewServices,
                                        IOfferOrderOverviewService offerOrderOverviewServices,
                                        IInspectionServices inspectionServices,
                                        IModuleServices modulePlaceholderServices,
                                        IDBProcedureRepository dbRepositoryProcedure,
                                        IModuleFolderServices sharePointFolderServices,
                                        IDocumentManagementServices documentManagementServices)
        {
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;
            _mapper = mapper;
            _orderChecklistRepository = orderChecklistRepository;
            _offerChecklistRepository = offerChecklistRepository;
            _hseChecklistRepository = hseChecklistRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _customerChecklistRepository = customerChecklistRepository;
            _internalEquipmentChecklistRepository = internalEquipmentChecklistRepository;
            _productionOrderChecklistRepository = productionOrderChecklistRepository;
            _userRepository = userRepository;
            _checklistApiServices = checklistApiServices;
            _authServices = authServices;
            _checklistFormsRepository = checklistFormsRepository;
            _drainFillRepository = drainFillRepository;
            _orderHourPricingRepository = orderHourPricingRepository;
            _listConfigurationRepository = listConfigurationRepository;
            _configuration = configuration;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _translationRepository = translationRepository;
            _systemConfigRepository = systemConfigRepository;
            _checklistApiConfiguration = checklistApiConfiguration;
            _equipmentCategoryRepository = equipmentCategoryRepository;
            _equipmentTypeRepository = equipmentTypeRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _buildingRepository = buildingRepository;
            _orderRepository = orderRepository;
            _customerRepository = customerRepository;
            _offerRepository = offerRepository;
            _equipmentRepository = equipmentRepository;
            _inspectionRepository = inspectionRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _equipmentCategoryCacheServices = equipmentCategoryCacheServices;
            _equipmentTypeCacheServices = equipmentTypeCacheServices;
            _equipmentFabricateCacheServices = equipmentFabricateCacheServices;
            _equipmentModelCacheServices = equipmentModelCacheServices;
            _refrigerantRepository = refrigerantRepository;

            _inspectionServices = inspectionServices;
            _orderOverviewServices = orderOverviewServices;
            _offerOrderOverviewServices = offerOrderOverviewServices;
            _modulePlaceholderServices = modulePlaceholderServices;
            _dbRepositoryProcedure = dbRepositoryProcedure;
            _sharePointFolderServices = sharePointFolderServices;
            _documentManagementServices = documentManagementServices;
        }

        public async Task UpdateChecklistName(int moduleId, int moduleChecklistId, string checklistName)
        {
            var userId = _authServices.GetUserId();
            if (moduleId > 0 && moduleChecklistId > 0)
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        {
                            var checklistObj = await _customerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _customerChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.ORDER:
                        {
                            var checklistObj = await _orderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _orderChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            var checklistObj = await _offerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _offerChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            var checklistObj = await _equipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _equipmentChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                        {
                            var checklistObj = await _internalEquipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _internalEquipmentChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.HSE:
                        {
                            var checklistObj = await _hseChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _hseChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                        {
                            var checklistObj = await _productionOrderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _productionOrderChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INSPECTION:
                        {
                            var checklistObj = await _inspectionChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Name = checklistName;
                                checklistObj.NameEdited = true;
                                await _inspectionChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                }
            }
        }

        public async Task UpdateChecklistStatus(int moduleId, int moduleChecklistId, int status, bool updateOrderOverview = false)
        {
            if (moduleId > 0 && moduleChecklistId > 0)
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        {
                            var checklistObj = await _customerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _customerChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.ORDER:
                        {
                            var checklistObj = await _orderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _orderChecklistRepository.Update(checklistObj);

                                if (updateOrderOverview && checklistObj.Status == 2 && !string.IsNullOrEmpty(checklistObj.OrderOverviewProducts))
                                {
                                    List<ChecklistOrderOverviewModel> models = new List<ChecklistOrderOverviewModel>();
                                    try
                                    {
                                        models = JsonConvert.DeserializeObject<List<ChecklistOrderOverviewModel>>(checklistObj.OrderOverviewProducts);
                                    } 
                                    catch
                                    {
                                        models = new List<ChecklistOrderOverviewModel>();
                                    }
                                    if (models != null && models.Any())
                                    {
                                        await _orderOverviewServices.ModifyOrderOverviewRowsFromChecklist(checklistObj.Order_Id, checklistObj.Id, models);
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            var checklistObj = await _offerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _offerChecklistRepository.Update(checklistObj);

                                if (updateOrderOverview && checklistObj.Status == 2 && !string.IsNullOrEmpty(checklistObj.OrderOverviewProducts))
                                {
                                    List<ChecklistOrderOverviewModel> models = new List<ChecklistOrderOverviewModel>();
                                    try
                                    {
                                        models = JsonConvert.DeserializeObject<List<ChecklistOrderOverviewModel>>(checklistObj.OrderOverviewProducts);
                                    }
                                    catch
                                    {
                                        models = new List<ChecklistOrderOverviewModel>();
                                    }

                                    if (models != null && models.Any())
                                    {
                                        await _offerOrderOverviewServices.ModifyOrderOverviewRowsFromChecklist(checklistObj.Offer_Id, checklistObj.Id, models);
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            var checklistObj = await _equipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                var newObj = await _equipmentChecklistRepository.Update(checklistObj);

                                // Update drain and fill
                                // Logics copied from Equipment checklists controller
                                if (checklistObj.Status == Constants.CHECKLIST_STATUS_COMPLETED && newObj.IncludeFillAndDrain == true)
                                {
                                    var orderObj = await _orderRepository.GetById(newObj.Order_Id ?? 0);
                                    var equipmentObj = await _equipmentRepository.GetById(newObj.Equipment_Id);

                                    if (equipmentObj != null && orderObj != null)
                                    {
                                        var userObj = await _userRepository.GetById(newObj.Updated_By ?? 0);
                                        if (userObj == null) userObj = new User();

                                        var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderObj.Id);
                                        var drainFillObjs = await _drainFillRepository.GetMultiple(x => x.ChecklistId == newObj.Id && x.ModuleId != null && x.ModuleId == (int)ModuleIdConstants.EQUIPMENT);
                                    
                                        foreach (var drainFillObj in drainFillObjs)
                                        {
                                            // Drain and fill!
                                            var drainFillObjForQty = _orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                            decimal drainFillQty = drainFillObjForQty != null ? drainFillObjForQty.Qty : 0;
                                            //
                                            await _orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, orderObj, fixedSalePriceItems);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                        {
                            var checklistObj = await _internalEquipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _internalEquipmentChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.HSE:
                        {
                            var checklistObj = await _hseChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _hseChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                        {
                            var checklistObj = await _productionOrderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                await _productionOrderChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INSPECTION:
                        {
                            var checklistObj = await _inspectionChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                checklistObj.Status = status;
                                var newObj = await _inspectionChecklistRepository.Update(checklistObj);

                                // Update drain and fill
                                // Logics copied from Equipment checklists controller
                                if (checklistObj.Status == Constants.CHECKLIST_STATUS_COMPLETED && newObj.IncludeFillAndDrain == true)
                                {
                                    var inspectionObj = await _inspectionRepository.GetById(checklistObj.Inspection_Id);
                                    if (inspectionObj != null)
                                    {
                                        var orderObj = await _orderRepository.GetById(inspectionObj.OrderId ?? 0);
                                        var equipmentObj = await _equipmentRepository.GetById(inspectionObj.EquipmentId ?? 0);

                                        if (equipmentObj != null && orderObj != null)
                                        {
                                            var userObj = await _userRepository.GetById(newObj.Updated_By);
                                            if (userObj == null) userObj = new User();

                                            var fixedSalePriceItems = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == orderObj.Id);
                                            var drainFillObjs = await _drainFillRepository.GetMultiple(x => x.ChecklistId == newObj.Id && x.ModuleId != null && x.ModuleId == (int)ModuleIdConstants.INSPECTION);

                                            foreach (var drainFillObj in drainFillObjs)
                                            {
                                                // Drain and fill!
                                                var drainFillObjForQty = _orderOverviewServices.ConstructProductsForDrainAndFill(drainFillObj, 0, false, false);
                                                decimal drainFillQty = drainFillObjForQty != null ? drainFillObjForQty.Qty : 0;
                                                //
                                                await _orderOverviewServices.AddOrUpdateFromDrainFill(drainFillObj, drainFillQty, userObj.Initial, equipmentObj.Id, equipmentObj.Number, orderObj, fixedSalePriceItems);
                                            }
                                        }
                                    }

                                }
                            }
                        }
                        break;
                }
            }
        }

        public async Task SyncChecklistName(int moduleId, int moduleChecklistId)
        {
            var userId = _authServices.GetUserId();
            if (moduleId > 0 && moduleChecklistId > 0)
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        {
                            var checklistObj = await _customerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, (checklistObj.Customer_Id ?? 0));
                                
                                checklistObj.Name = checklistName;
                                await _customerChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.ORDER:
                        {
                            var checklistObj = await _orderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, checklistObj.Order_Id);

                                checklistObj.Name = checklistName;
                                await _orderChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            var checklistObj = await _offerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, checklistObj.Offer_Id);

                                checklistObj.Name = checklistName;
                                await _offerChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            var checklistObj = await _equipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, checklistObj.Equipment_Id);

                                checklistObj.Name = checklistName;
                                await _equipmentChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                        {
                            var checklistObj = await _internalEquipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, checklistObj.InternalEquipment_Id);

                                checklistObj.Name = checklistName;
                                await _internalEquipmentChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.HSE:
                        {
                            var checklistObj = await _hseChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id ?? 0, moduleId, 0);

                                checklistObj.Name = checklistName;
                                await _hseChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                        {
                            var checklistObj = await _productionOrderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id, moduleId, checklistObj.ProductionOrder_Id);

                                checklistObj.Name = checklistName;
                                await _productionOrderChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INSPECTION:
                        {
                            var checklistObj = await _inspectionChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null && (checklistObj.NameEdited == null || checklistObj.NameEdited == false))
                            {
                                var checklistName = await getChecklistName(checklistObj.Checklist_Template_Id, moduleId, checklistObj.Inspection_Id);

                                checklistObj.Name = checklistName;
                                await _inspectionChecklistRepository.Update(checklistObj);
                            }
                        }
                        break;
                }
            }
        }


        public async Task UploadChecklistPdfToDMS(int moduleId, int moduleChecklistId, string filePath)
        {
            if (moduleId > 0 && moduleChecklistId > 0)
            {
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.CUSTOMER:
                        {
                            var checklistObj = await _customerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var customerObj = await _customerRepository.GetById(checklistObj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerObj = await _sharePointFolderServices.SyncCustomerFolder(customerObj);
                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(customerObj.SharePoint_Id, customerObj.AzureSharePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _customerChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.ORDER:
                        {
                            var checklistObj = await _orderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var orderObj = await _orderRepository.GetById(checklistObj.Order_Id);
                                if (orderObj != null)
                                {
                                    orderObj = await _sharePointFolderServices.SyncOrderFolder(orderObj);
                                    await _orderRepository.Update(orderObj);

                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(orderObj.SharePoint_Id, orderObj.AzureSharePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _orderChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        {
                            var checklistObj = await _offerChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var offerObj = await _offerRepository.GetById(checklistObj.Offer_Id);
                                if (offerObj != null)
                                {
                                    offerObj = await _sharePointFolderServices.SyncOfferFolder(offerObj);
                                    await _offerRepository.Update(offerObj);

                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(offerObj.SharePoint_Id, offerObj.AzureSharePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _offerChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        {
                            var checklistObj = await _equipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var equipmentObj = await _equipmentRepository.GetById(checklistObj.Equipment_Id);
                                if (equipmentObj != null)
                                {
                                    equipmentObj = await _sharePointFolderServices.SyncEquipmentFolder(equipmentObj);
                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(equipmentObj.SharePoint_Id, equipmentObj.AzureSharePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _equipmentChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                        {
                            var checklistObj = await _internalEquipmentChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var equipmentObj = await _internalEquipmentRepository.GetById(checklistObj.InternalEquipment_Id);
                                if (equipmentObj != null)
                                {
                                    equipmentObj = await _sharePointFolderServices.SyncInternalEquipmentFolder(equipmentObj);
                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(equipmentObj.SharePoint_Id, equipmentObj.AzureSharePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _internalEquipmentChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }

                            }
                        }
                        break;
                    case (int)ModuleIdConstants.HSE:
                        {
                            var checklistObj = await _hseChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var sharepointIdOrAzurePath = await _sharePointFolderServices.FindHseBaseFolderId();

                                if (!string.IsNullOrEmpty(sharepointIdOrAzurePath))
                                {
                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(sharepointIdOrAzurePath, sharepointIdOrAzurePath, subFolderName);
                                    if (!string.IsNullOrEmpty(checklistFolderPath))
                                    {
                                        var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                        if (uploadedFile != null)
                                        {
                                            checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                            checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                            await _hseChecklistRepository.Update(checklistObj);
                                        }
                                    }
                                }
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                        {
                            var checklistObj = await _productionOrderChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                //
                            }
                        }
                        break;
                    case (int)ModuleIdConstants.INSPECTION:
                        {
                            var checklistObj = await _inspectionChecklistRepository.GetById(moduleChecklistId);
                            if (checklistObj != null)
                            {
                                var inspectionObj = await _inspectionRepository.GetById(checklistObj.Inspection_Id);
                                if (inspectionObj != null)
                                {
                                    inspectionObj = await _sharePointFolderServices.SyncInspectionFolder(inspectionObj);
                                    await _inspectionRepository.Update(inspectionObj);

                                    string subFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHECKLIST) ?? "Checklists";
                                    var checklistFolderPath = await _documentManagementServices.FindOrCreateFolder(inspectionObj.SharePoint_Id, inspectionObj.AzureSharePath, subFolderName);
                                    var uploadedFile = await _documentManagementServices.UploadFile(checklistFolderPath, filePath, new Dictionary<string, object>());
                                    if (uploadedFile != null)
                                    {
                                        checklistObj.SharePoint_Id = uploadedFile.SharePointId;
                                        checklistObj.AzureSharePath = uploadedFile.AzurePath;
                                        await _inspectionChecklistRepository.Update(checklistObj);
                                    }
                                }
                            }
                        }
                        break;
                }
            }
        }

        private async Task<string> getChecklistName(int formId, int moduleId, int recordId, int parentModuleId = 0, int parentRecordId = 0)
        {

            var userId = _authServices.GetUserId();
            var userObj = await _userRepository.GetById(userId);
            var updatedByInitial = string.Empty;

            var udpatedDateTime = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            if (userObj != null)
            {
                if (!string.IsNullOrEmpty(userObj.Initial))
                {
                    updatedByInitial = userObj.Initial;
                } 
                else
                {
                    updatedByInitial = CommonHelper.GetInitialFromName(userObj.Name ?? string.Empty);
                }
            }

            var newChecklistName = string.Empty;

            var checklistForm = await _checklistFormsRepository.GetById(formId);
            if (checklistForm != null)
            {
                string formName = checklistForm.Name ?? string.Empty;

                if (checklistForm.AllowCustomizedChecklistDownloadName == true && !string.IsNullOrEmpty(checklistForm.CustomizedChecklistDownloadName))
                {
                    newChecklistName = checklistForm.CustomizedChecklistDownloadName;
                    if (moduleId == (int)ModuleIdConstants.INSPECTION)
                    {
                        var inspectionObj = await _inspectionRepository.GetById(recordId);
                        if (inspectionObj != null)
                        {
                            moduleId = (int)ModuleIdConstants.EQUIPMENT;
                            parentModuleId = (int)ModuleIdConstants.INSPECTION;

                            recordId = inspectionObj.EquipmentId ?? 0;
                            parentRecordId = inspectionObj.Id;
                        }
                    }

                    var moduleFieldValues = await _modulePlaceholderServices.GetModuleRecordPlaceholderValues(moduleId, recordId, userId, new Dictionary<string, string>(), parentModuleId, parentRecordId);

                    moduleFieldValues.Add("checklist_name", formName);
                    moduleFieldValues.Add("checklist_updatedon", udpatedDateTime);
                    moduleFieldValues.Add("checklist_updatedby", updatedByInitial);

                    foreach (var item in moduleFieldValues)
                    {
                        newChecklistName = newChecklistName.Replace("{" + item.Key + "}", item.Value != null ? item.Value.ToString() : string.Empty);
                    }
                }
                else
                {
                    if (moduleId == (int)ModuleIdConstants.INSPECTION)
                    {
                        var inspectionObj = await _inspectionRepository.GetById(recordId);
                        var controllNumber = inspectionObj != null ? inspectionObj.ControlNumber ?? string.Empty : string.Empty;

                        var nameProps = new List<string>() { controllNumber, updatedByInitial, formName }.Where(x => !string.IsNullOrEmpty(x));
                        newChecklistName = string.Join(" - ", nameProps);
                    }
                    else
                    {

                        var nameProps = new List<string>() { udpatedDateTime, updatedByInitial, formName }.Where(x => !string.IsNullOrEmpty(x));
                        newChecklistName = string.Join(" - ", nameProps);
                    }
                }
            }

            return newChecklistName;
        }

        public async Task<string> MapChecklistToPdf(string pdfTemplatePath,
            string destMappedPdfPath,
            List<ChecklistPdfTemplateFieldDataSet> fields
            )
        {
            return await Task.Run(() => mapChecklistToPdf(pdfTemplatePath, destMappedPdfPath, fields));
        }

        public async Task<bool> CopyChecklists(List<int> checklistIds, int module)
        {
            var UserId = _authServices.GetUserId();
            return await Task.Run(async () =>
            {
                bool copied = false;
                switch (module)
                {
                    case (int)ModuleIdConstants.ORDER:
                        var orderChecklistsForCopy = await _orderChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var orderChecklist in orderChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(orderChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                orderChecklist.Id = 0;
                                orderChecklist.Checklist_Id = newChecklistObj._id;
                                orderChecklist.Status = null;
                                orderChecklist.Created_On = DateTime.Now;
                                orderChecklist.Created_By = UserId;
                                orderChecklist.Updated_On = DateTime.Now;
                                orderChecklist.Updated_By = UserId;
                                await _orderChecklistRepository.Add(orderChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case (int)ModuleIdConstants.CUSTOMER:
                        var customerChecklistsForCopy = await _customerChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var customerChecklist in customerChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(customerChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                customerChecklist.Id = 0;
                                customerChecklist.Checklist_Id = newChecklistObj._id;
                                customerChecklist.Status = null;
                                customerChecklist.Created_On = DateTime.Now;
                                customerChecklist.Created_By = UserId;
                                customerChecklist.Updated_On = DateTime.Now;
                                customerChecklist.Updated_By = UserId;
                                await _customerChecklistRepository.Add(customerChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case (int)ModuleIdConstants.EQUIPMENT:
                        var equipmentChecklistsForCopy = await _equipmentChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var equipmentChecklist in equipmentChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(equipmentChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                equipmentChecklist.Id = 0;
                                equipmentChecklist.Checklist_Id = newChecklistObj._id;
                                equipmentChecklist.Status = null;
                                equipmentChecklist.Created_On = DateTime.Now;
                                equipmentChecklist.Created_By = UserId;
                                equipmentChecklist.Updated_On = DateTime.Now;
                                equipmentChecklist.Updated_By = UserId;

                                // check if the equipment has circles registered!
                                var refrigerants = await _refrigerantRepository.GetMultiple(x => x.EquipmentId == equipmentChecklist.Equipment_Id);
                                int circleCount = refrigerants.Count();
                                equipmentChecklist.CircleCount = circleCount == 0 ? 1 : circleCount;

                                await _equipmentChecklistRepository.Add(equipmentChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        var offerChecklistsForCopy = await _offerChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var offerChecklist in offerChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(offerChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                offerChecklist.Id = 0;
                                offerChecklist.Checklist_Id = newChecklistObj._id;
                                offerChecklist.Status = null;
                                offerChecklist.Created_On = DateTime.Now;
                                offerChecklist.Created_By = UserId;
                                offerChecklist.Updated_On = DateTime.Now;
                                offerChecklist.Updated_By = UserId;
                                await _offerChecklistRepository.Add(offerChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case (int)ModuleIdConstants.HSE:
                        var hseChecklistsForCopy = await _hseChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var hseChecklist in hseChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(hseChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                hseChecklist.Id = 0;
                                hseChecklist.Checklist_Id = newChecklistObj._id;
                                hseChecklist.Status = null;
                                hseChecklist.Created_On = DateTime.Now;
                                hseChecklist.Created_By = UserId;
                                hseChecklist.Updated_On = DateTime.Now;
                                hseChecklist.Updated_By = UserId;
                                await _hseChecklistRepository.Add(hseChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                        var internalEquipmentChecklistsForCopy = await _internalEquipmentChecklistRepository.GetMultiple(x => checklistIds.Contains(x.Id));
                        foreach (var internalEquipmentChecklist in internalEquipmentChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(internalEquipmentChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                internalEquipmentChecklist.Id = 0;
                                internalEquipmentChecklist.Checklist_Id = newChecklistObj._id;
                                internalEquipmentChecklist.Status = null;
                                internalEquipmentChecklist.Created_On = DateTime.Now;
                                internalEquipmentChecklist.Created_By = UserId;
                                internalEquipmentChecklist.Updated_On = DateTime.Now;
                                internalEquipmentChecklist.Updated_By = UserId;
                                await _internalEquipmentChecklistRepository.Add(internalEquipmentChecklist);
                            }
                        }
                        copied = true;
                        break;
                    case 20:
                        var allInspectionChecklists = await _inspectionChecklistRepository.GetAll();
                        var inspectionChecklistsForCopy = allInspectionChecklists.Where(x => checklistIds.Contains(x.Id)).ToList();
                        foreach (var inspectionChecklist in inspectionChecklistsForCopy)
                        {
                            var newChecklistObj = await _checklistApiServices.CopyChecklist(inspectionChecklist.Checklist_Id);
                            if (newChecklistObj != null)
                            {
                                inspectionChecklist.Id = 0;
                                inspectionChecklist.Checklist_Id = newChecklistObj._id;
                                inspectionChecklist.Status = null;
                                inspectionChecklist.Created_On = DateTime.Now;
                                inspectionChecklist.Created_By = UserId;
                                inspectionChecklist.Updated_On = DateTime.Now;
                                inspectionChecklist.Updated_By = UserId;
                                await _inspectionChecklistRepository.Add(inspectionChecklist);
                            }
                        }
                        copied = true;
                        break;
                }
                return copied;
            });
        }

        public async Task<bool> CopyChecklistsToAnotherModule(int fromModule, int fromRecordId, int toModule, int toRecordId)
        {
            var UserId = _authServices.GetUserId();
            return await Task.Run(async () =>
            {
                bool copied = false;

                // First Take checklist from from module
                List<AllModuleChecklistCommonModule> checklitsToCopy = new List<AllModuleChecklistCommonModule>();
                switch (fromModule)
                {
                    case (int)ModuleIdConstants.ORDER:
                        var orderChecklists = await _orderChecklistRepository.GetMultiple(x => x.Order_Id == fromRecordId);
                        checklitsToCopy = _mapper.Map<List<AllModuleChecklistCommonModule>>(orderChecklists);
                        break;

                    case (int)ModuleIdConstants.OFFER:
                        var offerChecklists = await _offerChecklistRepository.GetMultiple(x => x.Offer_Id == fromRecordId);
                        checklitsToCopy = _mapper.Map<List<AllModuleChecklistCommonModule>>(offerChecklists);
                        break;
                }

                // Second copy to to module
                if (checklitsToCopy != null && checklitsToCopy.Count > 0)
                {
                    List<AllModuleChecklistCommonModule> copiedChecklists = new List<AllModuleChecklistCommonModule>();
                    foreach (var checklist in checklitsToCopy)
                    {
                        var newChecklistObj = await _checklistApiServices.CopyChecklist(checklist.Checklist_Id);
                        if (newChecklistObj != null)
                        {
                            checklist.Id = 0;
                            switch (toModule)
                            {
                                case (int)ModuleIdConstants.ORDER:
                                    checklist.Order_Id = toRecordId;
                                    checklist.Offer_Id = 0;
                                    break;
                                case (int)ModuleIdConstants.OFFER:
                                    checklist.Order_Id = 0;
                                    checklist.Offer_Id = toRecordId;
                                    break;
                            }
                            checklist.Checklist_Id = newChecklistObj._id;
                            checklist.Status = null;
                            checklist.Created_On = DateTime.Now;
                            checklist.Created_By = UserId;
                            checklist.Updated_On = DateTime.Now;
                            checklist.Updated_By = UserId;
                            copiedChecklists.Add(checklist);
                        }
                    }
                    if (copiedChecklists != null && copiedChecklists.Count > 0)
                    {
                        switch (toModule)
                        {
                            case (int)ModuleIdConstants.ORDER:
                                var orderChecklists = _mapper.Map<List<OrderChecklist>>(copiedChecklists);
                                await _orderChecklistRepository.AddMultiple(orderChecklists);
                                copied = true;
                                break;
                            case (int)ModuleIdConstants.OFFER:
                                var offerChecklists = _mapper.Map<List<OfferChecklist>>(copiedChecklists);
                                await _offerChecklistRepository.AddMultiple(offerChecklists);
                                copied = true;
                                break;
                        }
                    }
                }
                return copied;
            });
        }
        public async Task<List<CheckList>> CopyChecklistsForms(List<int> checklistFormIds)
        {
            var UserId = _authServices.GetUserId();
            List<CheckList> newChecklistFormsList = new List<CheckList>();

            return await Task.Run(async () =>
            {
                var allChecklistForms = await _checklistFormsRepository.GetAll();
                var checklistFormsForCopy = allChecklistForms.Where(x => checklistFormIds.Contains(x.Id)).ToList();
                foreach (var checklistForm in checklistFormsForCopy)
                {
                    var newChecklistForm = await _checklistApiServices.CopyChecklistsForms(checklistForm.Form_Id);
                    if (checklistForm.PdfTemplatePath != null)
                    {
                        var newTemplatePath = CopyChecklistPdfTemplate(checklistForm.PdfTemplatePath);
                        if (!string.IsNullOrEmpty(newTemplatePath))
                        {
                            checklistForm.PdfTemplatePath = newTemplatePath;
                        }
                    }
                    if (newChecklistForm != null)
                    {
                        checklistForm.Id = 0;
                        checklistForm.Form_Id = newChecklistForm._id;
                        checklistForm.Created_On = DateTime.Now;
                        checklistForm.Created_By = UserId;
                        checklistForm.Updated_On = DateTime.Now;
                        checklistForm.Updated_By = UserId;
                        await _checklistFormsRepository.Add(checklistForm);
                        newChecklistFormsList.Add(checklistForm); // Add to the list
                    }

                }
                return newChecklistFormsList;
            });
        }

        public async Task<DynamicParameters> ConstructPaginateParameters(ChecklistPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            string sortOrder = "ASC";//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = "DESC";
            }

            int rowsPerPage = paginationRequest.rowsPerPage;
            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            start = paginationRequest.page;
            length = rowsPerPage;
            DynamicParameters parameters = new DynamicParameters();
            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            parameters.Add("@search", searchTerm);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            parameters.Add("@user_id", _authServices.GetUserId());

            // Category filter
            var categoryIds = string.Empty;
            if (paginationRequest.CategoryIds != null && paginationRequest.CategoryIds.Any())
            {
                categoryIds = JsonConvert.SerializeObject(paginationRequest.CategoryIds);
            }
            parameters.Add("@categoryIds", categoryIds);

            // Period filter
            var periodIds = string.Empty;
            if (paginationRequest.PeriodIds != null && paginationRequest.PeriodIds.Any())
            {
                periodIds = JsonConvert.SerializeObject(paginationRequest.PeriodIds);
            }
            parameters.Add("@periodIds", periodIds);

            // Created by filter
            var createdByIds = string.Empty;
            if (paginationRequest.Created_By != null && paginationRequest.Created_By.Any())
            {
                createdByIds = JsonConvert.SerializeObject(paginationRequest.Created_By);
            }
            parameters.Add("@createdByIds", createdByIds);

            // Updated by filter
            var updatedByIds = string.Empty;
            if (paginationRequest.Updated_By != null && paginationRequest.Updated_By.Any())
            {
                updatedByIds = JsonConvert.SerializeObject(paginationRequest.Updated_By);
            }
            parameters.Add("@updatedByIds", updatedByIds);

            // Asigned tofilter
            var assignedToIds = string.Empty;
            if (paginationRequest.Assigned_To != null && paginationRequest.Assigned_To.Any())
            {
                assignedToIds = JsonConvert.SerializeObject(paginationRequest.Assigned_To);
            }
            parameters.Add("@assignedToIds", assignedToIds);

            // Date filter: Created on
            parameters.Add("@created_from", paginationRequest.Created_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Created_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@created_till", paginationRequest.Created_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Created_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            // Date filter: Created on
            parameters.Add("@updated_from", paginationRequest.Updated_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Updated_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@updated_till", paginationRequest.Updated_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Updated_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            // Date filter: Created on
            parameters.Add("@deadline_from", paginationRequest.Deadline_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Deadline_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@deadline_till", paginationRequest.Deadline_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Deadline_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            var checklistStatus = -1;
            if (paginationRequest.Status > 0)
            {
                checklistStatus = paginationRequest.Status;
            }
            parameters.Add("@status", checklistStatus);

            var inspectionType = -1;
            if (paginationRequest.InspectionType != null && paginationRequest.InspectionType > 0)
            {
                inspectionType = paginationRequest.InspectionType ?? -1;
            }
            parameters.Add("@inspectionType", inspectionType);

            parameters.Add("@customerId", paginationRequest.CustomerId ?? 0);

            parameters.Add("@module", paginationRequest.Module);

            // Module Record Id 
            parameters.Add("@module_record_id", paginationRequest.Module_Record_Id);
            parameters.Add("@module_checklist_id", paginationRequest.Module_Checklist_Id ?? 0);

            parameters.Add("@fromCustomerPortal", paginationRequest.From_CustomerPortal == true ? 1 : 0);

            paginationRequest.ActiveUserId = _authServices.GetUserId();
            parameters.Add("@userId", paginationRequest.ActiveUserId);

            // Checklist template based checklist filter
            var checklistTemplateIds = string.Empty;
            if (paginationRequest.ChecklistTemplateIds != null && paginationRequest.ChecklistTemplateIds.Any())
            {
                checklistTemplateIds = JsonConvert.SerializeObject(paginationRequest.ChecklistTemplateIds);
            }
            parameters.Add("@checklistTemplateIds", checklistTemplateIds);

            // Checklist template based checklist filter
            var controlTypeIds = string.Empty;
            if (paginationRequest.ControlTypeIds != null && paginationRequest.ControlTypeIds.Any())
            {
                controlTypeIds = JsonConvert.SerializeObject(paginationRequest.ControlTypeIds);
            }
            parameters.Add("@controlTypeIds", controlTypeIds);

            var inspectionIds = new List<int>();
            var inspectionFilterApplied = false;
            if (paginationRequest.Module == (int)ModuleIdConstants.EQUIPMENT && _inspectionServices.IsInspectionFilterApplied(paginationRequest.InspectionFilters))
            {
                inspectionFilterApplied = true;
                var filterInspections = await _inspectionServices.FilterInspecitons(paginationRequest.InspectionFilters);
                if (paginationRequest.ControlTypeIds != null && paginationRequest.ControlTypeIds.Any())
                {
                    filterInspections = filterInspections.Where(x => paginationRequest.ControlTypeIds.Contains(x.TypeId ?? 0)).ToList();
                }

                inspectionIds = filterInspections.Select(x => x.Id).Where(x => x > 0).ToList();
            }

            var inspectionIdsString = inspectionFilterApplied ? (inspectionIds != null && inspectionIds.Any() ? JsonConvert.SerializeObject(inspectionIds) : "[]") : string.Empty;
            parameters.Add("@inspectionFilterApplied", inspectionFilterApplied ? 1 : 0);
            parameters.Add("@inspectionIds", inspectionIdsString);

            return parameters;
        }

        public async Task<string> ExportChecklistsAsXlsx(List<RecordIdAndModuleId> checklistsSelected, IEnumerable<AllModuleChecklistPagiantionModel> checklists)
        {
            var lang = _authServices.GetSystemLang();

            // Get system configuration to determine if project module is enabled
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            bool hasProjectModule = false;
            if (systemConfig != null && systemConfig.HasProjectModule == true) hasProjectModule = true;

            Dictionary<string, string> CommonChecklistAllColumns = new Dictionary<string, string>() { 
                    { "modifiedname", "message.customer.name" },
                    { "customer_name", "message.order.customer" },
                    { "order_data", hasProjectModule ? "message.common.orderName" : "message.reports.projectName" },
                    { "equipment_data", "message.equipment.machine" },
                    { "equipment_pnr", "message.equipment.pnr" },
                    { "offer_data", "message.common.OfferName" },
                    { "machineserviceradiostatus", "message.checklist.BrukAnbefalt" },
                    { "created_by_initial", "message.unimicro.createdBy" },
                    { "created_on", "message.unimicro.createdOn" },
                    { "updated_by_initial", "message.unimicro.updatedBy" },
                    { "updated_on", "message.common.updatedOn" },
                    { "hasopendeviation", "message.hse.deviation" },
                    { "checklistprogresspercentage", "message.reports.progress" },
                    { "status_actions", "message.common.status" },
                    { "drainfill_certificatenumber", "message.checklist.drainfill.certificatenumber" }
            };
            
            List<string> visibleColumns = new List<string>();
            var checklistColumnPreference = await _listConfigurationRepository.GetSingle(x => x.Module == "commonchecklists");
            if (checklistColumnPreference != null && !string.IsNullOrEmpty(checklistColumnPreference.VisibleColumns))
            {
                visibleColumns = JsonConvert.DeserializeObject<List<string>>(checklistColumnPreference.VisibleColumns);
            }
            var columns = visibleColumns.Where(x => CommonChecklistAllColumns.ContainsKey(x)).ToList();

            List<AllModuleChecklistPagiantionModel> checklistsToExport = new List<AllModuleChecklistPagiantionModel>();
            if (checklistsSelected != null && checklistsSelected.Any())
            {
                foreach (var checklist in checklistsSelected)
                {
                    checklistsToExport.AddRange(checklists.Where(x => x.Id == checklist.Id && x.ChecklistModule == checklist.ModuleId).ToList());
                }
            } else checklistsToExport = checklists.ToList();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Checklists_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
            
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var translations = await _translationRepository.GetAll();
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Checklists");

                int row = 1;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = columns[i];
                        if (CommonChecklistAllColumns.ContainsKey(columns[i]))
                        {
                            var translationKey = CommonChecklistAllColumns[columns[i]];
                            title = TranslationHelper.GetTextByTranslationKey(translationKey, lang, translations);
                        }

                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Style.Font.Bold = true;
                        excelColumnIndex++;
                    }
                }

                if (checklistsToExport != null && checklistsToExport.Any()) {
                    foreach (var item in checklistsToExport)
                    {
                        row++;
                        excelColumnIndex = 0;
                        for (int i = 0; i < columns.Count; i++)
                        {
                            if (columns.Contains(columns[i]))
                            {
                                object value = string.Empty;
                                switch (columns[i])
                                {
                                    case "modifiedname":
                                        if (item.NameEdited == true || item.AllowCustomizedChecklistDownloadName == true) value = item.Name;
                                        else value = string.Join(" - ", new[] { item.Updated_On != null ? item.Updated_On.Value.ToString("dd.MM.yyyy  HH:mm") : string.Empty , item.Updated_By_Initial, item.Name }.Where(s => !string.IsNullOrEmpty(s)));
                                        break;
                                    case "order_data":
                                        value = string.Join(" - ", new[] { item.Order_Number.ToString(), item.Order_Name }.Where(s => !string.IsNullOrEmpty(s)));
                                        break;
                                    case "equipment_data":
                                        value = string.Join(" - ", new[] { item.Equipment_Id != 0 ? item.Equipment_Id.ToString() : string.Empty, item.Equipment_Name, item.Equipment_Serial_Number, item.Equipment_Model_Name }.Where(s => !string.IsNullOrEmpty(s)));
                                        break;
                                    case "offer_data":
                                        {
                                            value = string.Join(" - ", new[] { item.Offer_Id != 0 ? item.Offer_Id.ToString() : string.Empty, item.Offer_Number.ToString(), item.Offer_Name }.Where(s => !string.IsNullOrEmpty(s)));
                                        }
                                        break;
                                    case "customer_name":
                                        {
                                            value = item.Customer_Name;
                                        }
                                        break;
                                    case "equipment_pnr":
                                        {
                                            value = item.Equipment_Pnr ?? string.Empty;
                                        }
                                        break;
                                    case "machineserviceradiostatus":
                                        {
                                            value = item.MachineServiceRadioStatus;
                                        }
                                        break;
                                    case "created_by_initial":
                                        {
                                            value = item.Created_By_Initial;
                                        }
                                        break;
                                    case "created_on":
                                        {
                                            value = item.Created_On != null ? item.Created_On.Value.ToString("dd.MM.yyyy HH:mm") : string.Empty;
                                        }
                                        break;
                                    case "updated_by_initial":
                                        {
                                            value = item.Updated_By_Initial;
                                        }
                                        break;
                                    case "updated_on":
                                        {
                                            value = item.Updated_On != null ? item.Updated_On.Value.ToString("dd.MM.yyyy HH:mm") : string.Empty;
                                        }
                                        break;
                                    case "hasopendeviation":
                                        {
                                            value = item.HasOpenDeviation == true ? TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, translations) : "";
                                        }
                                        break;
                                    case "checklistprogresspercentage":
                                        {
                                            value = CommonHelper.FormatNumberToNorwegianFormat(item.ChecklistProgressPercentage ?? 0);
                                        }
                                        break;
                                    case "status_actions":
                                        {
                                            value = TranslationHelper.GetTextByTranslationKey(item.Status == 2 ? "message.common.completed" : "message.common.notComplete", lang, translations);
                                        }
                                        break;
                                }

                                worksheet.Cells[$"{_excelColumns[excelColumnIndex]}{row}"].Value = value;
                                excelColumnIndex++;
                            }
                        }
                    }
                }
                worksheet.Cells.AutoFitColumns();
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<PostCreateEquipmentModel> PreCreateUpdateEquipmentValues (PreCreateUpdateEquipmentModel model)
        {
            PostCreateEquipmentModel obj = new PostCreateEquipmentModel();
            string[] stringFields = new string[] { "machine", "serial_number", "barcode", "agreement_number", "info", "comment", "model_details", "swl", "location", "number" };
            string[] selectFields = new string[] { "categoryid", "fabricate_id", "model_id", "type_id", "building_id" };
            string[] dateFields = new string[] { "warranty_due", "install_date", "lastservice", "nextservice", "followup" };
            string[] checkboxFields = new string[] { "isactive", "isserviceagreement", "deactivatenotification" };

            var equipmentCategories = (List<EquipmentCategory>) await _equipmentCategoryRepository.GetAll();
            var equipmentFabricates = (List<EquipmentFabricate>)await _equipmentFabricateRepository.GetAll();
            var equipmentTypes = (List<EquipmentType>)await _equipmentTypeRepository.GetAll();
            var equipmentModels = (List<EquipmentModel>)await _equipmentModelRepository.GetAll();

            var eqTypeObj = model.Values.Find(x => x.Field == "type_id");
            string eqTypeText =  string.Empty;
            if (eqTypeObj != null) eqTypeText = eqTypeObj.Value;

            var eqModelObj = model.Values.Find(x => x.Field == "model_id");
            string eqModelText = string.Empty;
            if (eqModelObj != null) eqModelText = eqModelObj.Value ?? string.Empty;    

            var bldgAddressObj = model.Values.Find(x => x.Field == "building_address");
            var bldgCityObj = model.Values.Find(x => x.Field == "building_city");
            var bldgZipObj = model.Values.Find(x => x.Field == "building_zip");

            foreach (var item in model.Values)
            {
                if (!string.IsNullOrEmpty(item.Value))
                {
                    var value = item.Value;

                    switch (item.Field)
                    {
                        case "machine":
                            obj.Machine = item.Value;
                            break;
                        case "serial_number":
                            obj.Serial_Number = item.Value;
                            break;
                        case "number":
                            obj.Number = item.Value;
                            break;
                        case "barcode":
                            obj.Barcode = item.Value;
                            break;
                        case "agreement_number":
                            obj.Agreement_Number = item.Value;
                            break;
                        case "info":
                            obj.Info = item.Value;
                            break;
                        case "comment":
                            obj.Comment = item.Value;
                            break;
                        case "model_details":
                            obj.Model_Details = item.Value;
                            break;
                        case "swl":
                            obj.Swl = item.Value;
                            break;
                        case "location":
                            obj.Location = item.Value;
                            break;
                        case "categoryid":
                            EquipmentCategory eqcObj = equipmentCategories.Where(x => x.Name.ToLower() == value.ToLower()).FirstOrDefault();
                            if (eqcObj == null)
                            {
                                eqcObj = new EquipmentCategory();
                                eqcObj.Name = value;
                                eqcObj.IsActive = true;
                                eqcObj = await _equipmentCategoryRepository.Add(eqcObj);
                                await _equipmentCategoryCacheServices.DeleteKey();
                            }
                            obj.CategoryId = eqcObj.Id;
                            break;
                        case "fabricate_id":
                            EquipmentFabricate eqfObj = equipmentFabricates.Where(x => x.Name.ToLower() == value.ToLower()).FirstOrDefault();
                            if (eqfObj == null)
                            {
                                eqfObj = new EquipmentFabricate();
                                eqfObj.Name = value;
                                eqfObj.IsActive = true;
                                eqfObj = await _equipmentFabricateRepository.Add(eqfObj);
                                await _equipmentFabricateCacheServices.DeleteKey();
                            }
                            obj.Fabricate_Id = eqfObj.Id;
                            break;
                        case "warranty_due":
                            obj.Warrenty_Due = DateTime.Parse(item.Value);
                            break;
                        case "install_date":
                            obj.Install_Date = DateTime.Parse(item.Value);
                            break;
                        case "lastservice":
                            obj.LastService = DateTime.Parse(item.Value);
                            break;
                        case "nextservice":
                            obj.NextService = DateTime.Parse(item.Value);
                            break;
                        case "followup":
                            obj.FollowUp = DateTime.Parse(item.Value);
                            break;
                        case "isactive":
                            obj.IsActive = Convert.ToBoolean(Convert.ToInt16(item.Value));
                            break;
                        case "isserviceagreement":
                            obj.IsServiceAgreement = Convert.ToBoolean(Convert.ToInt16(item.Value));
                            break;
                        case "deactivatenotification":
                            obj.DeactivateNotification = Convert.ToBoolean(Convert.ToInt16(item.Value));
                            break;
                        case "year":
                            obj.Year = Convert.ToInt32(item.Value);
                            break;
                        case "hours_per_visit":
                            obj.Hours_Per_Visit = Convert.ToInt32(item.Value);
                            break;
                        case "serviceinterval":
                            obj.ServiceInterval = Convert.ToInt32(item.Value);
                            break;
                        case "leakinterval":
                            obj.LeakInterval = Convert.ToInt32(item.Value);
                            break;
                        case "hourmeter":
                            obj.HourMeter = Convert.ToInt32(item.Value);
                            break;
                        case "pnr":
                            obj.Pnr = Convert.ToInt32(item.Value);
                            break;
                        case "responsible_id":
                            obj.Responsible_Id = Convert.ToInt32(item.Value);
                            break;
                    }
                }
            }

            if (bldgAddressObj != null || bldgCityObj != null || bldgZipObj != null)
            {
                List<Building> buildings = (List<Building>) await _buildingRepository.GetAll();
                if (bldgAddressObj != null) buildings = buildings.Where(x => x.Address.ToLower() == bldgAddressObj.Value.ToLower()).ToList();
                if (bldgCityObj != null) buildings = buildings.Where(x => x.City.ToLower() == bldgCityObj.Value.ToLower()).ToList();
                if (bldgZipObj != null) buildings = buildings.Where(x => x.Zip.ToLower() == bldgZipObj.Value.ToLower()).ToList();

                Building bldgObj = buildings.FirstOrDefault();
                if (buildings.Count == 0)
                {
                    bldgObj = new Building();
                    bldgObj.Address = bldgAddressObj.Value ?? string.Empty;
                    bldgObj.City = bldgCityObj.Value ?? string.Empty;
                    bldgObj.Zip = bldgZipObj.Value ?? string.Empty;
                    bldgObj = await _buildingRepository.Add(bldgObj);
                }
                obj.Building_Id = bldgObj.Id;
            }

            // Create equipment type and check if equipment category is set
            if (!string.IsNullOrEmpty(eqTypeText))
            {
                EquipmentType eqtObj = new EquipmentType();
                if (obj.CategoryId > 0)
                {
                    eqtObj = equipmentTypes.Where(x => x.Name.ToLower() == eqTypeText.ToLower() && x.CategoryId == obj.CategoryId).FirstOrDefault();
                }
                else
                {
                    eqtObj = equipmentTypes.Where(x => x.Name.ToLower() == eqTypeText.ToLower()).FirstOrDefault();
                }
                if (eqtObj == null)
                {
                    eqtObj = new EquipmentType();
                    eqtObj.Name = eqTypeText;
                    eqtObj.IsActive = true;
                    eqtObj.CategoryId = obj.CategoryId ?? 0;
                    eqtObj = await _equipmentTypeRepository.Add(eqtObj);
                    await _equipmentTypeCacheServices.DeleteKey();
                }
                obj.Type_Id = eqtObj.Id;
            }

            // Create equipment model and check if equipment fabricate is set
            if (!string.IsNullOrEmpty(eqModelText))
            {
                EquipmentModel eqmObj = new EquipmentModel();
                if (obj.Fabricate_Id > 0)
                {
                    eqmObj = equipmentModels.Where(x => x.Name.ToLower() == eqModelText.ToLower() && x.FabricateId == obj.Fabricate_Id).FirstOrDefault();
                }
                else
                {
                    eqmObj = equipmentModels.Where(x => x.Name.ToLower() == eqModelText.ToLower()).FirstOrDefault();
                }
                if (eqmObj == null)
                {
                    eqmObj = new EquipmentModel();
                    eqmObj.Name = eqModelText;
                    eqmObj.IsActive = true;
                    eqmObj.FabricateId = obj.Fabricate_Id ?? 0;
                    eqmObj = await _equipmentModelRepository.Add(eqmObj);
                    await _equipmentModelCacheServices.DeleteKey();
                }
                obj.Model_Id = eqmObj.Id;
            }

            // get checklist record and related module
            if (model.ModuleId == (int)ModuleIdConstants.ORDER)
            {
                OrderChecklist orderChecklist = await _orderChecklistRepository.GetSingle(x => x.Checklist_Id == model.ChecklistId);
                if (orderChecklist != null)
                {
                    obj.Order_Id = orderChecklist.Order_Id;
                }

            }

            return obj;
        }
        private string CopyChecklistPdfTemplate(string pdfTemplatePath)
        {
            var newPdftemplatePath = string.Empty;
            var domain = _authServices.GetDomain();
            string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
            var filePath = Path.Combine(templatePath, pdfTemplatePath);
            if (File.Exists(filePath))
            {
                newPdftemplatePath = Guid.NewGuid() + Path.GetExtension(pdfTemplatePath);
                var newPdfTemplate = Path.Combine(templatePath, newPdftemplatePath);
                File.Copy(filePath, newPdfTemplate);
            }
            return newPdftemplatePath;
        }
        private string mapChecklistToPdf(string pdfTemplatePath,
            string destMappedPdfPath,
            List<ChecklistPdfTemplateFieldDataSet> fields
            )
        {
            string pdfPath = destMappedPdfPath; // Path.Combine(CommonHelper.GetTempFolderPath(), checklistname + ".pdf");
            if (File.Exists(pdfPath))
            {
                File.Delete(pdfPath);
            }
            File.Copy(pdfTemplatePath, pdfPath, true);

            string rootPath = Directory.GetParent(_hostingEnvironment.WebRootPath).FullName;
            //Spire.License.LicenseProvider.SetLicenseFileFullPath(rootPath + "/license.elic.xml");
            //Create a pdf document
            PdfDocument doc = new PdfDocument();
            //Load from file
            doc.LoadFromFile(pdfPath);

            PdfFormWidget formWidget = doc.Form as PdfFormWidget;


            if (formWidget != null && formWidget.FieldsWidget != null && formWidget.FieldsWidget.List != null)
            {
                List<PdfField> fieldsToBeRemoved = new List<PdfField>();
                List<PdfField> listOfPdfFields = new List<PdfField>();
                for (int i = 0; i < formWidget.FieldsWidget.List.Count; i++)
                {
                    PdfField field = formWidget.FieldsWidget.List[i] as PdfField;
                    if (field != null)
                    {
                        listOfPdfFields.Add(field);
                    }
                }
                foreach (PdfField field in listOfPdfFields)
                {
                    try
                    {
                        var checklistField = fields.Find(x => (x.Name == field.Name || x.Name =="{"+field.Name+"}") && x.Type != 19);
                        if (checklistField != null && checklistField.Value != null)
                        {
                            if (checklistField.Type == FieldTypes.TEXT
                                || checklistField.Type == FieldTypes.TEXTAREA
                                // || (checklistField.Type == FieldTypes.SELECT && checklistField.ismultiselect == false)
                                || checklistField.Type == FieldTypes.TIME
                                || checklistField.Type == FieldTypes.DATETIME
                                || checklistField.Type == FieldTypes.ATTACHMENT_WITH_COMMENT
                                || (checklistField.Type == FieldTypes.USER && field is PdfTextBoxFieldWidget)
                                )
                            {
                                if (field is PdfTextBoxFieldWidget)
                                {
                                    PdfTextBoxFieldWidget textBoxField = field as PdfTextBoxFieldWidget;
                                    textBoxField.Text = checklistField.Value.ToString();
                                }
                            }
                            else if (checklistField.Type == FieldTypes.CHECKBOX)
                            {
                                if (field is PdfCheckBoxWidgetFieldWidget)
                                {
                                    PdfCheckBoxWidgetFieldWidget checkBoxField = field as PdfCheckBoxWidgetFieldWidget;
                                    if (checklistField.selecttype == 1)
                                    {
                                        bool isChecked = false;
                                        if (Boolean.TryParse(checklistField.Value.ToString(), out isChecked))
                                        {
                                        }
                                        checkBoxField.Checked = isChecked;
                                    }
                                    else
                                    {
                                        /*Implement Multiple checkbox value set*/
                                        var selectedOptionsType = checklistField.Value.GetType();
                                        if (selectedOptionsType.Name == "JArray")
                                        {
                                            var selectedOptions = JsonConvert.DeserializeObject<List<string>>(JsonConvert.SerializeObject(checklistField.Value));
                                            var index = 0;
                                            checklistField.options.ForEach(item =>
                                            {
                                                if (selectedOptions.Contains(item.value))
                                                {
                                                    PdfCheckBoxWidgetWidgetItem option = checkBoxField.WidgetItems.List[index] as PdfCheckBoxWidgetWidgetItem;
                                                    option.Checked = true;
                                                }
                                                index++;
                                            });
                                        }
                                    }
                                }
                            }
                            else if (checklistField.Type == FieldTypes.RADIO)
                            {
                                if (field is PdfRadioButtonListFieldWidget)
                                {
                                    var selectedValue = checklistField.Value.ToString();

                                    PdfRadioButtonListFieldWidget radioField = field as PdfRadioButtonListFieldWidget;
                                    // new appproach 20-6-2024
                                    // radio group
                                    List<PdfRadioButtonWidgetItem> radioOptions = new List<PdfRadioButtonWidgetItem>();
                                    var widgetItemsCount = radioField.WidgetWidgetItems?.List?.Count ?? 0;
                                    for (int i = 0; i < widgetItemsCount; i++)
                                    {
                                        PdfRadioButtonWidgetItem radioOptionWidget = radioField.WidgetWidgetItems.List[i] as PdfRadioButtonWidgetItem;
                                        if (radioOptionWidget != null)
                                        {
                                            radioOptions.Add(radioOptionWidget);
                                        }
                                    }
                                    if (radioOptions != null && radioOptions.Any() && radioOptions.Any(x => x.Value.Equals(selectedValue)))
                                    {
                                        foreach (PdfRadioButtonWidgetItem radioOptionWidget in radioOptions)
                                        {
                                            radioOptionWidget.Selected = radioOptionWidget.Value.Equals(selectedValue);
                                        }
                                    } 
                                    else
                                    {
                                        // old approach 
                                        if (checklistField.options != null && checklistField.options.Any(x => x.value.Equals(selectedValue)))
                                        {
                                            var index = checklistField.options.FindIndex(x => x.value.Equals(selectedValue));
                                            radioField.SelectedIndex = index;
                                        }
                                    } 
                                }
                                else if (field is PdfTextBoxFieldWidget)
                                {
                                    PdfTextBoxFieldWidget textBoxField = field as PdfTextBoxFieldWidget;
                                    string selectedRadioText = string.Empty;
                                    var selectedValue = checklistField.Value.ToString();
                                    if (checklistField.options != null && checklistField.options.Count > 0)
                                    {
                                        var radioOption = checklistField.options.FirstOrDefault(x => x.value.Equals(selectedValue));
                                        if (radioOption != null && !string.IsNullOrEmpty(radioOption.label)) selectedRadioText = radioOption.label;
                                    }
                                    textBoxField.Text = selectedRadioText;
                                }
                            }
                            else if (checklistField.Type == FieldTypes.SELECT || (checklistField.Type == FieldTypes.USER && !(field is PdfTextBoxFieldWidget)))
                            {
                                if (field is PdfRadioButtonListFieldWidget)
                                {
                                    PdfRadioButtonListFieldWidget radioField = field as PdfRadioButtonListFieldWidget;
                                    var selectedValue = checklistField.Value.ToString();
                                    var parsedValue = JsonConvert.DeserializeObject<SelectBoxFieldValue>(selectedValue);
                                    if (parsedValue.ja)
                                    {
                                        radioField.SelectedValue = "ja";
                                    }
                                    else if (parsedValue.nei)
                                    {
                                        radioField.SelectedValue = "nei";
                                    }
                                }
                                else if (field is PdfListBoxWidgetFieldWidget)
                                {
                                    if (checklistField.ismultiselect)
                                    {
                                        var listWidget = field as PdfListBoxWidgetFieldWidget;
                                        List<int> selectedIndexes = new List<int>();
                                        var selectedValueString = checklistField.Value.ToString();
                                        List<string> selectedValues = JsonConvert.DeserializeObject<List<string>>(selectedValueString);
                                        List<string> selectedValueLabels = new List<string>();
                                        if (checklistField.options != null && checklistField.options.Count > 0)
                                        {
                                            foreach (ChecklistFieldOptions option in checklistField.options)
                                            {
                                                if (selectedValues.Contains(option.value))
                                                {
                                                    string label = option.label.Trim();
                                                    label = Regex.Replace(label, @"\s+", " ");
                                                    selectedValueLabels.Add(label);
                                                }
                                            }
                                        }
                                        for (var x = 0; x < listWidget.Values.List.Count; x++)
                                        {
                                            var widgetItem = listWidget.Values.List[x] as PdfListWidgetItem;

                                            if (selectedValueLabels.Contains(widgetItem.Value))
                                            {
                                                selectedIndexes.Add(x);
                                            }
                                        }
                                        listWidget.SelectedIndex = selectedIndexes.ToArray();
                                    }
                                    else if (checklistField.ismultiselect == false)
                                    {
                                        var listWidget = field as PdfListBoxWidgetFieldWidget;
                                        var selectedIndex = 0;
                                        var selectedValue = checklistField.Value.ToString();
                                        for (var x = 0; x < listWidget.Values.List.Count; x++)
                                        {
                                            var widgetItem = listWidget.Values.List[x] as PdfListWidgetItem;

                                            if (widgetItem.Value == selectedValue)
                                            {
                                                selectedIndex = x;
                                            }
                                        }
                                        listWidget.SelectedIndex = new[] { selectedIndex };
                                        listWidget.SelectedValue = selectedValue;
                                        listWidget.SetName(selectedValue);
                                    }
                                }
                                else if (field is PdfTextBoxFieldWidget)
                                {
                                    PdfTextBoxFieldWidget textBoxField = field as PdfTextBoxFieldWidget;
                                    if (checklistField.ismultiselect)
                                    {
                                        var selectedValueString = checklistField.Value.ToString();
                                        List<string> selectedValues = JsonConvert.DeserializeObject<List<string>>(selectedValueString);

                                        List<string> selectedValueLabels = new List<string>();
                                        if (checklistField.options != null && checklistField.options.Count > 0)
                                        {
                                            foreach (ChecklistFieldOptions option in checklistField.options)
                                            {
                                                if (selectedValues.Contains(option.value))
                                                {
                                                    string label = option.label.Trim();
                                                    label = Regex.Replace(label, @"\s+", " ");
                                                    selectedValueLabels.Add(label);
                                                }
                                            }
                                        }

                                        if (selectedValueLabels != null && selectedValueLabels.Count > 0)
                                        {
                                            textBoxField.Text = String.Join(", ", selectedValueLabels.ToArray());
                                        }
                                    }
                                    else
                                    {
                                        string selectValueText = string.Empty;
                                        if (checklistField.options != null && checklistField.options.Count > 0)
                                        {
                                            var selectOption = checklistField.options.FirstOrDefault(x => x.value == checklistField.Value.ToString());
                                            if (selectOption != null)
                                            {
                                                selectValueText = selectOption.label;
                                            }
                                        }
                                        textBoxField.Text = selectValueText; // checklistField.Value.ToString();
                                    }
                                }
                            }
                            else if (checklistField.Type == FieldTypes.SIGNATURE)
                            {
                                if (field is PdfButtonWidgetFieldWidget)
                                {
                                    PdfButtonWidgetFieldWidget fieldWidget = field as PdfButtonWidgetFieldWidget;
                                    var signatureVal = checklistField.Value.ToString();
                                    if (!string.IsNullOrEmpty(signatureVal))
                                    {
                                        if (signatureVal.StartsWith("https://"))
                                        {
                                            signatureVal = CommonHelper.ConvertFileToBase64FromUrl(signatureVal).Result;
                                        }

                                        if (signatureVal.Contains("data:image/png;base64,"))
                                        {
                                            signatureVal = signatureVal.Replace("data:image/png;base64,", string.Empty);
                                        }
                                        var bytes = Convert.FromBase64String(signatureVal);
                                        var contents = new StreamContent(new MemoryStream(bytes));
                                        var signatureFilePath = SaveImage(signatureVal);
                                        var image = PdfImage.FromFile(signatureFilePath);

                                        float width = fieldWidget.Size.Width;// image.Width * 0.75f;
                                        float height = fieldWidget.Size.Height;// image.Height * 0.75f;
                                        var page = fieldWidget.Page;
                                        page.Canvas.DrawImage(image, fieldWidget.Location.X, fieldWidget.Location.Y, width, height);
                                    }

                                    fieldsToBeRemoved.Add(field);
                                }
                            }
                        }

                    }
                    catch (Exception ex)
                    {
                        _logger.LogError($"Error with field {field.Name} -" + ex.ToString());
                    }
                }

                // Components not using name in field directly will be handled here // add condition above section to not enter there
                // Type: 19, 
                var surveyComponents = fields.FindAll(x => x.Type == 19);
                if (surveyComponents != null && surveyComponents.Any())
                {
                    foreach (var surveyComponent in surveyComponents)
                    {
                        var surveyComponentValues = _mapper.Map<SurveyComponentValues>(surveyComponent.Value);
                        foreach (var property in SurveyComponentValueKeys)
                        {
                            string surveyProperty = $"{surveyComponent.Name}[{property}]";
                            if (property == "answer")
                            {
                                switch (surveyComponent.selecttype)
                                {
                                    case 0: // Radio
                                    case 2: // Text
                                    case 3: // Select
                                        var surveyAnswerField = listOfPdfFields.FirstOrDefault(x => x.Name == surveyProperty);
                                        if (surveyAnswerField != null)
                                        {
                                            if (surveyAnswerField is PdfRadioButtonListFieldWidget) // Radio
                                            {
                                                var selectedValue = surveyComponentValues.answer;

                                                PdfRadioButtonListFieldWidget radioField = surveyAnswerField as PdfRadioButtonListFieldWidget;
                                                // new appproach 20-6-2024
                                                // radio group
                                                List<PdfRadioButtonWidgetItem> radioOptions = new List<PdfRadioButtonWidgetItem>();
                                                var widgetItemsCount = radioField.WidgetWidgetItems?.List?.Count ?? 0;
                                                for (int i = 0; i < widgetItemsCount; i++)
                                                {
                                                    PdfRadioButtonWidgetItem radioOptionWidget = radioField.WidgetWidgetItems.List[i] as PdfRadioButtonWidgetItem;
                                                    if (radioOptionWidget != null)
                                                    {
                                                        radioOptions.Add(radioOptionWidget);
                                                    }
                                                }
                                                if (radioOptions != null && radioOptions.Any() && radioOptions.Any(x => x.Value.Equals(selectedValue)))
                                                {
                                                    foreach (PdfRadioButtonWidgetItem radioOptionWidget in radioOptions)
                                                    {
                                                        radioOptionWidget.Selected = radioOptionWidget.Value.Equals(selectedValue);
                                                    }
                                                } else
                                                {
                                                    if (surveyComponent.options != null && surveyComponent.options.Any(x => x.value.Equals(selectedValue)))
                                                    {
                                                        var index = surveyComponent.options.FindIndex(x => x.value.Equals(selectedValue));
                                                        radioField.SelectedIndex = index;
                                                    }
                                                }
                                            }
                                            else if (surveyAnswerField is PdfTextBoxFieldWidget) // Text
                                            {
                                                PdfTextBoxFieldWidget textBoxField = surveyAnswerField as PdfTextBoxFieldWidget;
                                                textBoxField.Text = surveyComponentValues.answer ?? "";
                                            }
                                            else if (surveyAnswerField is PdfListBoxWidgetFieldWidget) // Select by List
                                            {
                                                var listWidget = surveyAnswerField as PdfListBoxWidgetFieldWidget;
                                                var selectedIndex = 0;
                                                var selectedValue = surveyComponentValues.answer ?? "";
                                                for (var x = 0; x < listWidget.Values.List.Count; x++)
                                                {
                                                    var widgetItem = listWidget.Values.List[x] as PdfListWidgetItem;

                                                    if (widgetItem.Value == selectedValue)
                                                    {
                                                        selectedIndex = x;
                                                        listWidget.SelectedIndex = new[] { selectedIndex };
                                                        listWidget.SelectedValue = selectedValue;
                                                        listWidget.SetName(selectedValue);
                                                    }
                                                }
                                            }
                                            else if (surveyAnswerField is PdfComboBoxWidgetFieldWidget) // Select by combobox
                                            {
                                                var dropdownWidget = surveyAnswerField as PdfComboBoxWidgetFieldWidget;
                                                var selectedIndex = 0;
                                                var selectedValue = surveyComponentValues.answer ?? "";
                                                for (var x = 0; x < dropdownWidget.Values.List.Count; x++)
                                                {
                                                    var widgetItem = dropdownWidget.Values.List[x] as PdfListWidgetItem;

                                                    if (widgetItem.Value == selectedValue)
                                                    {
                                                        selectedIndex = x;
                                                        dropdownWidget.SelectedIndex = new[] { selectedIndex };
                                                        dropdownWidget.SelectedValue = selectedValue;
                                                        dropdownWidget.SetName(selectedValue);
                                                    }
                                                }
                                            }
                                        }
                                        var pdffields1 = listOfPdfFields.Select(x => x.Name);
                                        break;
                                    case 1: // Checkbox
                                        List<string> selectedOptions = JsonConvert.DeserializeObject<List<string>>(surveyComponentValues.answer);
                                        foreach (var option in surveyComponent.options)
                                        {
                                            var checkboxFieldProperty = $"{surveyProperty}_{option.value}";
                                            var surveyAnswerCheckboxField = listOfPdfFields.FirstOrDefault(x => x.Name == checkboxFieldProperty);
                                            if (surveyAnswerCheckboxField != null && surveyAnswerCheckboxField is PdfCheckBoxWidgetFieldWidget)
                                            {
                                                PdfCheckBoxWidgetFieldWidget checkBoxField = surveyAnswerCheckboxField as PdfCheckBoxWidgetFieldWidget;
                                                if (selectedOptions.Contains(option.value)) checkBoxField.Checked = true;
                                            }
                                        }
                                        break;
                                }
                            }
                            else
                            {
                                var surveyOtherValueField = listOfPdfFields.FirstOrDefault(x => x.Name == surveyProperty);
                                if (surveyOtherValueField != null && surveyOtherValueField is PdfTextBoxFieldWidget)
                                {
                                    PdfTextBoxFieldWidget textBoxField = surveyOtherValueField as PdfTextBoxFieldWidget;
                                    var propertyInfo = surveyComponentValues.GetType().GetProperty(property);
                                    if (propertyInfo != null)
                                    {
                                        var propValue = propertyInfo.GetValue(surveyComponentValues, null);
                                        if (propValue != null) textBoxField.Text = propValue.ToString();
                                    }
                                }
                            }
                        }
                    }
                }
                if (fieldsToBeRemoved != null && fieldsToBeRemoved.Count > 0)
                {
                    foreach (var item in fieldsToBeRemoved)
                    {
                        formWidget.FieldsWidget.Remove(item);
                    }
                }
               //set all fields as readonly
                for (int i = 0; i < formWidget.FieldsWidget.List.Count; i++)
                {
                    PdfField field = formWidget.FieldsWidget.List[i] as PdfField;
                    if (field != null)
                    {
                        field.ReadOnly = true;
                    }
                }
                doc.SaveToFile(pdfPath);
                RemoveBlankPage(pdfPath); // in template mapping empty page adds, added handler to remove blank pages
            }
            return pdfPath;
        }
        private static void RemoveBlankPage(string pdfPath)
        {
            using (PdfDocument originalDoc = new PdfDocument(pdfPath))
            {
                for (int i = originalDoc.Pages.Count - 1; i >= 0; i--)
                {
                    PdfPageBase originalPage = originalDoc.Pages[i];
                   // string text = originalPage.ExtractText();
                  //  Image[] imgs = originalPage.ExtractImages();
                    if (originalPage.IsBlank())
                    {
                        originalDoc.Pages.Remove(originalPage);
                    }
                }
                originalDoc.SaveToFile(pdfPath);
            }
        }

        private string SaveImage(string base64)
        {
            if (base64.Contains("data:image/png;base64,"))
            {
                base64 = base64.Replace("data:image/png;base64,", string.Empty);
            }
            string filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), Guid.NewGuid() + ".png");
            File.WriteAllBytes(filePath, Convert.FromBase64String(base64));
            return filePath;
        }

    }

    public static class FieldTypes
    {
        public const int TEXT = 1;
        public const int TEXTAREA = 2;
        public const int CHECKBOX = 3;
        public const int RADIO = 4;
        public const int SELECT = 5;
        public const int DATETIME = 6; // it is actually data - in pdfmapper there is only datetime
        public const int TIME = 7;
        public const int DIVIDER = 11; // need to implement
        public const int SIGNATURE = 13;
        public const int PANEL = 14; // need to implement
        public const int HTML = 16; // need to implement
        public const int LABEL = 17; // need to implement
        public const int SURVEY_COMPONENT = 19; //Advanced survey component
        public const int USER = 23; // User
        public const int ATTACHMENT_WITH_COMMENT = 25; // Attachment with Comment
    }
    class SelectBoxFieldValue
    {
        public bool ja { get; set; }
        public bool nei { get; set; }
    }

    class SurveyComponentValues
    {
        public string date { get; set; }
        public string signature { get; set; }
        public string comments { get; set; }
        public string answer { get; set; }
        public string question { get; set; }
    }

}
