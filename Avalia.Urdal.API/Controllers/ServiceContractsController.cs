using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Net.Http.Headers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using System.Data;
using Avalia.Urdal.DAL;
using GoApi.Party;
using Newtonsoft.Json;
using GoApi.Client;
using System.Security.Cryptography;
using Avalia.Urdal.DTO.Projections;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceContractsController : ControllerBase
    {
        private readonly IServiceContractServices _serviceContractService;
        private readonly IDBRepository<ServiceContract> _dbRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBRepository<ProductEarningGroup> _productEarningGroupRepository;
        private readonly IDBRepository<WorkType> _workTypeRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        private readonly IDBRepository<ServiceContractEarningAndDiscountHistory> _serviceContractEarningAndDiscountHistoryManipulations;
        private readonly IDBRepository<ServiceContractHourPricingHistory> _serviceContractHourPricingHistoryManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreementHistory> _serviceContractFixedPriceAgreementHistoryManipulations;

        public ServiceContractsController(
            IServiceContractServices serviceContractService,
            IDBRepository<ServiceContract> dbRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository,
            IDBRepository<ProductEarningGroup> productEarningGroupRepository,
            IDBRepository<WorkType> workTypeRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IAuthServices authServices,
            IDBRepository<Translation> translationRepository,
            IDBRepository<ServiceContractEarningAndDiscountHistory> serviceContractEarningAndDiscountHistoryManipulations,
            IDBRepository<ServiceContractHourPricingHistory> serviceContractHourPricingHistoryManipulations,
            IDBRepository<ServiceContractFixedPriceAgreementHistory> serviceContractFixedPriceAgreementHistoryManipulations
        )
        {
            _serviceContractService = serviceContractService;
            _dbRepository = dbRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _productEarningGroupRepository = productEarningGroupRepository;
            _workTypeRepository = workTypeRepository;
            _productRepository = productRepository;
            _orderTypeRepository = orderTypeRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
            _authServices = authServices;
            _translationRepository = translationRepository;
            _serviceContractEarningAndDiscountHistoryManipulations = serviceContractEarningAndDiscountHistoryManipulations;
            _serviceContractHourPricingHistoryManipulations = serviceContractHourPricingHistoryManipulations;
            _serviceContractFixedPriceAgreementHistoryManipulations = serviceContractFixedPriceAgreementHistoryManipulations;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContract>> Get()
        {
            return await _dbRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceContract>> Get([FromServices] IModuleFolderServices sharePointFolderServices, int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                obj = await sharePointFolderServices.SyncServiceContractFolder(obj);
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ServiceContractPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ServiceContractPaginationRequest paginationRequest
        )
        {
            PaginationResponse<ServiceContractPaginationModel> paginationResult = new PaginationResponse<ServiceContractPaginationModel>();
            var parameters = await constructPaginationParams(paginationRequest);
            paginationResult.items = await dBProcedureRepository.PaginateServiceContracts(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Count() > 0 ? (int)paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpPost]
        [Route("get_paginate_filter_count")]
        public async Task<ActionResult<int>> GetPaginateAndFilterCount(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ServiceContractPaginationRequest paginationRequest)
        {
            var parameters = await constructPaginationParams(paginationRequest);
            return await dBProcedureRepository.GetPaginateServiceContractCount(parameters);
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ServiceContract> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContract>> Post([FromServices] IModuleFolderServices sharePointFolderServices, ServiceContract obj)
        {
            var userId = _authServices.GetUserId();
            obj.Number = await GetNextServiceContractNumber();
            obj.CreatedOn = DateTime.Now;
            obj.CreatedBy = userId;
            obj = await sharePointFolderServices.SyncServiceContractFolder(obj);
            var newObj = await _dbRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContract>> Put([FromServices] IModuleFolderServices sharePointFolderServices, bool? updateFacilityRelatedModule,
            [FromBody] Dictionary<string, object> parameters,
            int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dbRepository.Update(obj, parameters);
                if (updateFacilityRelatedModule == true)
                {
                    await _serviceContractService.UpdateFacilityRelatedModule(id);
                }
                newObj = await sharePointFolderServices.SyncServiceContractFolder(newObj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            int id)
        {
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                await _dbRepository.Delete(obj);

                var equipments = await equipmentRepository.GetMultiple(x => x.ServiceContractId != null && x.ServiceContractId > 0 && x.ServiceContractId == obj.Id);
                if (equipments != null && equipments.Any()) 
                {
                    foreach (var equipment in equipments)
                    {
                        equipment.ServiceContractId = null;
                        await equipmentRepository.Update(equipment);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                await _dbRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));


                var equipments = await equipmentRepository.GetMultiple(x => x.ServiceContractId != null && x.ServiceContractId > 0 && ids.ids.Contains(x.ServiceContractId ?? 0));
                if (equipments != null && equipments.Any())
                {
                    foreach (var equipment in equipments)
                    {
                        equipment.ServiceContractId = null;
                        await equipmentRepository.Update(equipment);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("check_equipment_exist/{id}")]
        public async Task<ActionResult<bool>> CheckEquipmentExist(int id)
        {
            ServiceContract obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                List<Equipment> equipments = await _serviceContractService.GetExistingEquipments(obj.CustomerId, obj.FacilityId);
                return equipments.Count > 0 ? true : false;
            }
            return false;
        }

        [HttpPost]
        [Route("relate_existing_equipments/{id}")]
        public async Task<ActionResult<bool>> RelateExistingEquipments(int id)
        {
            return await _serviceContractService.relateExistingEquipmentToServiceContract(id);
        }

        [HttpPost]
        [Route("relate_selected_equipments")]
        public async Task<ActionResult<bool>> RelateSelectedEquipments(ServiceContractRelateEquipmentRequest request)
        {
            return await _serviceContractService.relateSelectedEquipmentToServiceContract(request);
        }

        [HttpPost]
        [Route("delete_equipment")]
        public async Task<ActionResult<bool>> DeleteRelatedEquipment(ServiceContractDeleteEquipmentRequest request)
        {
            return await _serviceContractService.deleteRelatedEquipment(request);
        }

        [HttpPost]
        [Route("recalculate")]
        public async Task<ActionResult<bool>> RecalculatePriceIndexAndPercentage(ServiceContractRecalculateRequest request)
        {
            return await _serviceContractService.recalculatePriceIndexAndPercentage(request);
        }

        [HttpPost]
        [Route("copy/{id}")]
        public async Task<ActionResult<ServiceContract>> Copy(int id)
        {
            return await _serviceContractService.cloneServiceContract(id);
        }

        [HttpGet("get_history/{id}")]
        public async Task<ActionResult<List<ServiceContractHistory>>> GetHistoryForLead(int id,
            [FromServices] IDBRepository<User> _usersRepo)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            var alUsers = await _usersRepo.GetAll();
            var allProductEarningGroups = await _productEarningGroupRepository.GetAll();
            var allWorkType = await _workTypeRepository.GetAll();
            var allProducts = await _productRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithName>();
            var allOrderType = await _orderTypeRepository.GetAll();

            string langStatusInactive = TranslationHelper.GetTextByTranslationKey("message.customer.Inactive", lang, translations);
            string langStatusActive = TranslationHelper.GetTextByTranslationKey("message.customer.active", lang, translations);
            string langStatusEnded = TranslationHelper.GetTextByTranslationKey("message.servicecontract.ended", lang, translations);
            string langHourDiscount = TranslationHelper.GetTextByTranslationKey("message.order.hourDiscounts", lang, translations);
            string langProductDiscount = TranslationHelper.GetTextByTranslationKey("message.order.productDiscounts", lang, translations);
            string langProductMargin = TranslationHelper.GetTextByTranslationKey("message.products.margin", lang, translations);
            string langPercentage = TranslationHelper.GetTextByTranslationKey("message.products.percentage", lang, translations);
            string langGroup = TranslationHelper.GetTextByTranslationKey("message.products.percentage", lang, translations);
            string langFixedProductPrices = TranslationHelper.GetTextByTranslationKey("message.pricesInfo.fixedProductsRate", lang, translations);
            string langFixedHourRates = TranslationHelper.GetTextByTranslationKey("message.pricesInfo.fixedHoursRate", lang, translations);
            string langCurrentPrice = TranslationHelper.GetTextByTranslationKey("message.servicecontract.currentprice", lang, translations);
            string langOriginalPrice = TranslationHelper.GetTextByTranslationKey("message.servicecontract.originalprice", lang, translations);
            string langFixedPriceAgreement = TranslationHelper.GetTextByTranslationKey("message.servicecontract.fixedpriceagreement", lang, translations);
            string langOrderType = TranslationHelper.GetTextByTranslationKey("message.order.orderType", lang, translations);
            string langAddon = TranslationHelper.GetTextByTranslationKey("message.orderOverview.addon", lang, translations);
            string langYes = TranslationHelper.GetTextByTranslationKey("message.common.yes", lang, translations);
            string langNo = TranslationHelper.GetTextByTranslationKey("message.common.no", lang, translations);

            List<ServiceContractHistory> histories = new List<ServiceContractHistory>();
            if (id > 0)
            {
                var dbAuditLog = await _dbAuditLogRepo.GetMultiple(x => x.TableName == "ServiceContract" && x.RecordId == id);
                if (dbAuditLog != null && dbAuditLog.Any())
                {
                    // From Earning and Discount History
                    var earningAndDiscountHistories = await _serviceContractEarningAndDiscountHistoryManipulations.GetMultiple(x => x.ServiceContractId == id);

                    foreach (var earningAndDiscountHistory in earningAndDiscountHistories)
                    {
                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == earningAndDiscountHistory.UserId);

                        string oldValues = string.Empty;
                        string newValues = string.Empty;

                        List<string> listOldNames = new List<string>();
                        if (!string.IsNullOrEmpty(earningAndDiscountHistory.BeforeGroupIds))
                        {
                            var oldGroups = JsonConvert.DeserializeObject<List<string>>(earningAndDiscountHistory.BeforeGroupIds);
                            foreach (string oldGroup in oldGroups)
                            {
                                if (earningAndDiscountHistory.ModuleType == "product")
                                {
                                    var productObj = allProductEarningGroups.FirstOrDefault(x => x.Id == Convert.ToInt32(oldGroup));
                                    if (productObj != null) listOldNames.Add(productObj.Name);
                                }
                                else // Hour
                                {
                                    var hourObj= allWorkType.FirstOrDefault(x => x.Id == Convert.ToInt32(oldGroup));
                                    if (hourObj != null) listOldNames.Add(hourObj.Name);
                                }
                                
                            }
                            oldValues = $"{string.Join(", ", listOldNames.ToArray())} ({earningAndDiscountHistory.BeforePercentageValue})";
                        }

                        
                        List<string> listNewNames = new List<string>();
                        if (!string.IsNullOrEmpty(earningAndDiscountHistory.GroupIds))
                        {
                            var newGroups = JsonConvert.DeserializeObject<List<string>>(earningAndDiscountHistory.GroupIds);
                            foreach (string newGroup in newGroups)
                            {
                                if (earningAndDiscountHistory.ModuleType == "product")
                                {
                                    var productObj = allProductEarningGroups.FirstOrDefault(x => x.Id == Convert.ToInt32(newGroup));
                                    if (productObj != null) listNewNames.Add(productObj.Name);
                                }
                                else // Hour
                                {
                                    var hourObj = allWorkType.FirstOrDefault(x => x.Id == Convert.ToInt32(newGroup));
                                    if (hourObj != null) listNewNames.Add(hourObj.Name);
                                }
                            }
                            newValues = $"{string.Join(", ", listNewNames.ToArray())} ({earningAndDiscountHistory.PercentageValue})";
                        }

                        ServiceContractHistory recordHistory = new ServiceContractHistory();
                        recordHistory.RecordId = earningAndDiscountHistory.ServiceContractEarningAndDiscountHistoryId;
                        recordHistory.UpdatedOn = earningAndDiscountHistory.DateTime;
                        recordHistory.UpdatedBy = earningAndDiscountHistory.UserId;
                        recordHistory.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;
                        recordHistory.PropertyOldValue = !string.IsNullOrEmpty(oldValues) ? oldValues : "--";
                        recordHistory.PropertyNewValue = !string.IsNullOrEmpty(newValues) ? newValues : "--";

                        string eadType = "--";
                        if (earningAndDiscountHistory.ModuleType == "product" && earningAndDiscountHistory.EarningOrDiscountType == "discount") eadType = langProductDiscount;
                        else if (earningAndDiscountHistory.ModuleType == "product" && earningAndDiscountHistory.EarningOrDiscountType == "margin") eadType = langProductMargin;
                        else if (earningAndDiscountHistory.ModuleType == "hour" && earningAndDiscountHistory.EarningOrDiscountType == "discount") eadType = langHourDiscount;

                        if (earningAndDiscountHistory.Action == "create")
                        {
                            recordHistory.Comments = $"<b>{eadType}</b>   added   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else if (earningAndDiscountHistory.Action == "update")
                        {
                            recordHistory.Comments = $"<b>{eadType}</b>   updated   from   <b>{recordHistory.PropertyOldValue}</b>   to   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else
                        {
                            recordHistory.Comments = $"<b>{eadType}</b>   removed   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        histories.Add(recordHistory);
                    }

                    // From Hour Pricing
                    var hourPricingHistories = await _serviceContractHourPricingHistoryManipulations.GetMultiple(x => x.ServiceContractId == id);

                    foreach (var hourPricingHistory in hourPricingHistories)
                    {
                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == hourPricingHistory.UserId);

                        string hpType = "--";
                        string oldValues = string.Empty;
                        string newValues = string.Empty;

                        if (hourPricingHistory.ProductId != null) // Product
                        {
                            var product = allProducts.FirstOrDefault(x => x.Id == hourPricingHistory.ProductId);
                            if (product != null)
                            {
                                oldValues = $"{product.Number}-{product.Name} | {langCurrentPrice}: {hourPricingHistory.BeforeSalePrice} | {langOriginalPrice}: {hourPricingHistory.BeforeOriginalPrice}";
                                newValues = $"{product.Number}-{product.Name} | {langCurrentPrice}: {hourPricingHistory.SalePrice} | {langOriginalPrice}: {hourPricingHistory.OriginalPrice}";
                            }
                            hpType = langFixedProductPrices;
                        }
                        else if (hourPricingHistory.WorkTypeId != null) //Worktype
                        {
                            var worktype = allWorkType.FirstOrDefault(x => x.Id == (int)hourPricingHistory.WorkTypeId);
                            if (worktype != null)
                            {
                                oldValues = $"{worktype.Name} | {langCurrentPrice}: {hourPricingHistory.BeforeSalePrice} | {langOriginalPrice}: {hourPricingHistory.BeforeOriginalPrice}";
                                newValues = $"{worktype.Name} | {langCurrentPrice}: {hourPricingHistory.SalePrice} | {langOriginalPrice}: {hourPricingHistory.OriginalPrice}";
                            }
                            hpType = langFixedHourRates;
                        }

                        ServiceContractHistory recordHistory = new ServiceContractHistory();
                        recordHistory.RecordId = hourPricingHistory.ServiceContractHourPricingHistoryId;
                        recordHistory.UpdatedOn = hourPricingHistory.DateTime;
                        recordHistory.UpdatedBy = hourPricingHistory.UserId;
                        recordHistory.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;
                        recordHistory.PropertyOldValue = !string.IsNullOrEmpty(oldValues) ? oldValues : "--";
                        recordHistory.PropertyNewValue = !string.IsNullOrEmpty(newValues) ? newValues : "--";

                        if (hourPricingHistory.Action == "create")
                        {
                            recordHistory.Comments = $"<b>{hpType}</b>   added   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else if (hourPricingHistory.Action == "update")
                        {
                            recordHistory.Comments = $"<b>{hpType}</b>   updated   <br/>from   <b>{recordHistory.PropertyOldValue}</b>   <br/>to   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else
                        {
                            recordHistory.Comments = $"<b>{hpType}</b>   removed   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        histories.Add(recordHistory);
                    }

                    // From Fixed Price Agreement
                    var fixedPriceAgreementHistories = await _serviceContractFixedPriceAgreementHistoryManipulations.GetMultiple(x => x.ServiceContractId == id);

                    foreach (var fixedPriceAgreementHistory in fixedPriceAgreementHistories)
                    {
                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == fixedPriceAgreementHistory.UserId);
                        var product = allProducts.FirstOrDefault(x => x.Id == fixedPriceAgreementHistory.ProductId);
                        var ordertype = allOrderType.FirstOrDefault(x => x.Id == fixedPriceAgreementHistory.OrderType);
                        var beforeOrdertype = allOrderType.FirstOrDefault(x => x.Id == fixedPriceAgreementHistory.BeforeOrderType);

                        string oldValues = string.Empty;
                        string newValues = string.Empty;

                        oldValues = $"{product.Number}-{product.Name} | {langOrderType}: {beforeOrdertype?.Name} | {langCurrentPrice}: {fixedPriceAgreementHistory.BeforeCurrentPrice} | {langOriginalPrice}: {fixedPriceAgreementHistory.BeforeOriginalPrice} | {langAddon}: {(fixedPriceAgreementHistory.BeforeAddon == true ? langYes : langNo)}";
                        newValues = $"{product.Number}-{product.Name} | {langOrderType}: {ordertype?.Name} | {langCurrentPrice}: {fixedPriceAgreementHistory.CurrentPrice} | {langOriginalPrice}: {fixedPriceAgreementHistory.OriginalPrice} | {langAddon}: {(fixedPriceAgreementHistory.Addon == true ? langYes : langNo)}";

                        ServiceContractHistory recordHistory = new ServiceContractHistory();
                        recordHistory.RecordId = fixedPriceAgreementHistory.ServiceContractFixedPriceAgreementId;
                        recordHistory.UpdatedOn = fixedPriceAgreementHistory.DateTime;
                        recordHistory.UpdatedBy = fixedPriceAgreementHistory.UserId;
                        recordHistory.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;
                        recordHistory.PropertyOldValue = !string.IsNullOrEmpty(oldValues) ? oldValues : "--";
                        recordHistory.PropertyNewValue = !string.IsNullOrEmpty(newValues) ? newValues : "--";

                        if (fixedPriceAgreementHistory.Action == "create")
                        {
                            recordHistory.Comments = $"<b>{langFixedPriceAgreement}</b>   added   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else if (fixedPriceAgreementHistory.Action == "update")
                        {
                            recordHistory.Comments = $"<b>{langFixedPriceAgreement}</b>   updated   <br/>from   <b>{recordHistory.PropertyOldValue}</b>   <br/>to   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        else
                        {
                            recordHistory.Comments = $"<b>{langFixedPriceAgreement}</b>   removed   <b>{recordHistory.PropertyNewValue}</b>";
                        }
                        histories.Add(recordHistory);
                    }

                    // From DBAuditLog
                    foreach (var auditLog in dbAuditLog)
                    {
                        User updatedBy = alUsers.FirstOrDefault(x => x.Id == auditLog.UserId);

                        ServiceContractHistory recordHistory = new ServiceContractHistory();
                        recordHistory.Id = auditLog.Id;
                        recordHistory.RecordId = auditLog.RecordId;
                        recordHistory.UpdatedOn = auditLog.DateOn;
                        recordHistory.UpdatedBy = auditLog.UserId;
                        recordHistory.UpdatedByName = updatedBy != null ? updatedBy.Name : string.Empty;
                        recordHistory.PropertyName = auditLog.PropertyName;
                        recordHistory.PropertyOldValue = !string.IsNullOrEmpty(auditLog.OldValueName) ? auditLog.OldValueName : "--";
                        recordHistory.PropertyNewValue = !string.IsNullOrEmpty(auditLog.NewValueName) ? auditLog.NewValueName : "--";

                        switch (auditLog.PropertyName)
                        {
                            case "Status":
                                if (!string.IsNullOrEmpty(auditLog.OldValueName))
                                {
                                    if (auditLog.OldValueName == "1") recordHistory.PropertyOldValue = langStatusActive;
                                    else if (auditLog.OldValueName == "2") recordHistory.PropertyOldValue = langStatusEnded;
                                    else recordHistory.PropertyOldValue = langStatusInactive;
                                }
                                if (!string.IsNullOrEmpty(auditLog.NewValueName))
                                {
                                    if (auditLog.NewValueName == "1") recordHistory.PropertyNewValue = langStatusActive;
                                    else if (auditLog.NewValueName == "2") recordHistory.PropertyNewValue = langStatusEnded;
                                    else recordHistory.PropertyNewValue = langStatusInactive;
                                }
                                break;

                            case "Months":
                                if (!string.IsNullOrEmpty(auditLog.OldValueName))
                                {
                                    List<string> oldMonthsValue = new List<string>();
                                    var oldMonths = JsonConvert.DeserializeObject<List<string>>(auditLog.OldValueName);
                                    foreach(string month in oldMonths)
                                    {
                                        oldMonthsValue.Add(LanguageTranslatorService.GetMonthName(Convert.ToInt32(month), lang));
                                    }
                                    recordHistory.PropertyOldValue = string.Join(", ", oldMonthsValue.ToArray());
                                }
                                if (!string.IsNullOrEmpty(auditLog.NewValueName))
                                {
                                    List<string> newMonthsValue = new List<string>();
                                    var newMonths = JsonConvert.DeserializeObject<List<string>>(auditLog.NewValueName);
                                    foreach (string month in newMonths)
                                    {
                                        newMonthsValue.Add(LanguageTranslatorService.GetMonthName(Convert.ToInt32(month), lang));
                                    }
                                    recordHistory.PropertyNewValue = string.Join(", ", newMonthsValue.ToArray());
                                }
                                break;
                        }

                        recordHistory.Comments = $"<b>{auditLog.PropertyName}</b>   updated from   <b>{recordHistory.PropertyOldValue}</b>   to   <b>{recordHistory.PropertyNewValue}</b>";
                        histories.Add(recordHistory);
                    }
                }
            }
            histories = histories.OrderByDescending(x => x.UpdatedOn).ToList();
            return histories;
        }

        private async Task<int> GetNextServiceContractNumber()
        {
            ServiceContractSetting settingObj = await _serviceContractSettingRepository.GetById(1);
            string query = @"SELECT ISNULL(MAX(Number), 0) AS Count FROM ServiceContract";

            DynamicParameters parameters = new DynamicParameters();
            List<ServiceContractMaxCount> records = (List<ServiceContractMaxCount>) await _dBProcedureRepository.ExecuteCustomScript<ServiceContractMaxCount>(query, parameters);
            ServiceContractMaxCount record = records.Count > 0 ? records.First() : null;

            return (int)(record != null && record.Count > 0 ? record.Count + 1 : (settingObj != null ? settingObj.StartingNumber : 1));
        }

        private async Task<DynamicParameters> constructPaginationParams(ServiceContractPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@customerid", paginationRequest.CustomerId ?? 0);
            parameters.Add("@facilityid", paginationRequest.FacilityId ?? 0);
            parameters.Add("@id", paginationRequest.Id ?? 0);
            parameters.Add("@typeid", paginationRequest.TypeId ?? 0);
            parameters.Add("@statusid", paginationRequest.StatusId ?? 0);
            parameters.Add("@responsibleid", paginationRequest.ResponsibleId ?? 0);
            parameters.Add("@interval", paginationRequest.Interval ?? 0);

            parameters.Add("@datefrom", paginationRequest.DateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@dateto", paginationRequest.DateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.DateTo) : "9999-01-01 00:00:00");

            parameters.Add("@createdonfrom", paginationRequest.CreatedOnFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.CreatedOnFrom) : "1950-01-01 00:00:00");
            parameters.Add("@createdonto", paginationRequest.CreatedOnTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.CreatedOnTo) : "9999-01-01 00:00:00");

            parameters.Add("@lastorderstartdatefrom", paginationRequest.LastOrderStartDateFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastOrderStartDateFrom) : "1950-01-01 00:00:00");
            parameters.Add("@lastorderstartdateto", paginationRequest.LastOrderStartDateTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastOrderStartDateTo) : "9999-01-01 00:00:00");

            int lastorderdatecolumn = 2;
            var settingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            if (settingObj != null && settingObj.OrderDateToShow > 0)
            {
                lastorderdatecolumn = (int)settingObj.OrderDateToShow;
            }
            parameters.Add("@@lastorderdatecolumn", lastorderdatecolumn);

            bool filterFixedPriceAgreement = (paginationRequest.FixedPriceAgreement != null && paginationRequest.FixedPriceAgreement == true);
            parameters.Add("@fixedpriceagreement", filterFixedPriceAgreement);

            // Ids
            string ids = string.Empty;
            if (paginationRequest.Ids != null && paginationRequest.Ids.Any())
            {
                ids = JsonConvert.SerializeObject(paginationRequest.Ids);
            }
            parameters.Add("@ids", ids);

            // Responsible Ids
            string responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Any())
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleids", responsibleIds);

            // Types
            string typeIds = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Any())
            {
                typeIds = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeids", typeIds);

            // Statuses
            string statusIds = string.Empty;
            if (paginationRequest.StatusIds != null && paginationRequest.StatusIds.Any())
            {
                statusIds = JsonConvert.SerializeObject(paginationRequest.StatusIds);
            }
            parameters.Add("@statusids", statusIds);

            // Months
            string monthIds = string.Empty;
            if (paginationRequest.MonthIds != null && paginationRequest.MonthIds.Any())
            {
                monthIds = JsonConvert.SerializeObject(paginationRequest.MonthIds);
            }
            parameters.Add("@monthids", monthIds);

            return parameters;
        }
    }
}
