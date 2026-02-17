using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.Text;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using static MsgReader.Outlook.Storage;

namespace Avalia.Urdal.API.Services
{
    public class ServiceContractServices : IServiceContractServices
    {
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentServiceContract> _equipmentServiceContractRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IDBRepository<User> _usersRepo;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;
        private readonly IDBRepository<ServiceContractSetting> _serviceContractSettingRepository;
        private readonly IDBRepository<ServiceContractEarningAndDiscount> _serviceContractEarningAndDiscountManipulations;
        private readonly IDBRepository<ServiceContractEarningAndDiscountHistory> _serviceContractEarningAndDiscountHistoryManipulations;
        private readonly IDBRepository<ServiceContractHourPricing> _serviceContractHourPricingManipulations;
        private readonly IDBRepository<ServiceContractHourPricingHistory> _serviceContractHourPricingHistoryManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementManipulations;
        private readonly IDBRepository<ServiceContractFixedPriceAgreementHistory> _serviceContractFixedPriceAgreementHistoryManipulations;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<OrderType> _orderTypeListRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IOrderServices _orderServices;

        //

        private readonly IDBRepository<ProductEarningGroup> _productEarningGroupRepository;
        private readonly IDBRepository<WorkType> _workTypeRepository;
        private readonly IDBRepository<Product> _productRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<DBAuditLog> _dbAuditLogRepo;
        private readonly IDBRepository<DBAuditLogArchive> _dbAuditLogArchiveRepository;
        private readonly IAzureBlobServices _azureBlobServices;

        private readonly IAuthServices _authServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        public ServiceContractServices(
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<Order> orderRepository,
            IDBRepository<User> usersRepo,
            IDBRepository<Translation> translationRepository,
            IDBRepository<OrderBuilding> orderBuildingRepository,
            IDBRepository<ProductEarningGroup> productEarningGroupRepository,
            IDBRepository<WorkType> workTypeRepository,
            IDBRepository<Product> productRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<DBAuditLog> dbAuditLogRepo,
            IDBRepository<DBAuditLogArchive> dbAuditLogArchiveRepository,
            IDBRepository<ServiceContractSetting> serviceContractSettingRepository,
            IDBRepository<ServiceContractEarningAndDiscount> serviceContractEarningAndDiscountManipulations,
            IDBRepository<ServiceContractEarningAndDiscountHistory> serviceContractEarningAndDiscountHistoryManipulations,
            IDBRepository<ServiceContractHourPricing> serviceContractHourPricingManipulations,
            IDBRepository<ServiceContractHourPricingHistory> serviceContractHourPricingHistoryManipulations,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementManipulations,
            IDBRepository<ServiceContractFixedPriceAgreementHistory> serviceContractFixedPriceAgreementHistoryManipulations,
            IDBRepository<Customer> customersRepository,
            IDBRepository<OrderType> orderTypeListRepository,
            IDBRepository<Building> buildingRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IAuthServices authServices,
            IDBProcedureRepository dBProcedureRepository,
            IAzureBlobServices azureBlobServices,
            IDBRepository<EquipmentServiceContract> equipmentServiceContractRepository,
            IOrderServices orderServices)
        {
            _serviceContractRepository = serviceContractRepository;
            _equipmentRepository = equipmentRepository;
            _orderRepository = orderRepository;
            _usersRepo = usersRepo;
            _translationRepository = translationRepository;
            _orderBuildingRepository = orderBuildingRepository;
            _serviceContractSettingRepository = serviceContractSettingRepository;
            _serviceContractEarningAndDiscountManipulations = serviceContractEarningAndDiscountManipulations;
            _serviceContractEarningAndDiscountHistoryManipulations = serviceContractEarningAndDiscountHistoryManipulations;
            _serviceContractHourPricingManipulations = serviceContractHourPricingManipulations;
            _serviceContractHourPricingHistoryManipulations = serviceContractHourPricingHistoryManipulations;
            _serviceContractFixedPriceAgreementManipulations = serviceContractFixedPriceAgreementManipulations;
            _serviceContractFixedPriceAgreementHistoryManipulations = serviceContractFixedPriceAgreementHistoryManipulations;


            _serviceContractSettingRepository = serviceContractSettingRepository;
            _productEarningGroupRepository = productEarningGroupRepository;
            _workTypeRepository = workTypeRepository;
            _productRepository = productRepository;
            _orderTypeRepository = orderTypeRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _dbAuditLogRepo = dbAuditLogRepo;
            _dbAuditLogArchiveRepository = dbAuditLogArchiveRepository;

            _authServices = authServices;
            _dBProcedureRepository = dBProcedureRepository;
            _azureBlobServices = azureBlobServices;
            _customersRepository = customersRepository;
            _orderServices = orderServices;
            _orderTypeListRepository = orderTypeListRepository;
            _buildingRepository = buildingRepository;
            _customerAddressRepository = customerAddressRepository;
            _equipmentServiceContractRepository = equipmentServiceContractRepository;
        }

        public async Task<List<ServiceContractHistory>> GetServiceContractHisory(int id)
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
                var dbAuditLog = await _dbAuditLogRepo.GetMultiple(x => x.TableName == nameof(ServiceContract) && x.RecordId == id);
                //read the archived dbauditlogs as well
                var archivedLogs = await _dbAuditLogArchiveRepository.GetSingle(x => x.TableName == nameof(ServiceContract) && x.RecordId == id);
                if (archivedLogs != null)
                {
                    var archivedAuditLogs = await _azureBlobServices.GetDBAuditLogArchiveAsync(nameof(ServiceContract), id);
                    if (archivedAuditLogs != null && archivedAuditLogs.Any())
                    {
                        //make sure the dbAuditLog is not null and concat the archived logs
                        if (dbAuditLog == null || !dbAuditLog.Any())
                        {
                            dbAuditLog = new List<DBAuditLog>();
                        }
                        dbAuditLog = dbAuditLog.Concat(archivedAuditLogs).ToList();
                    }
                }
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
                                    var hourObj = allWorkType.FirstOrDefault(x => x.Id == Convert.ToInt32(oldGroup));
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
                                    foreach (string month in oldMonths)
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
        
        public async Task<int> GetNextServiceContractNumber()
        {
            ServiceContractSetting settingObj = await _serviceContractSettingRepository.GetById(1);
            string query = @"SELECT ISNULL(MAX(Number), 0) AS Count FROM ServiceContract";

            DynamicParameters parameters = new DynamicParameters();
            List<ServiceContractMaxCount> records = (List<ServiceContractMaxCount>)await _dBProcedureRepository.ExecuteCustomScript<ServiceContractMaxCount>(query, parameters);
            ServiceContractMaxCount record = records.Count > 0 ? records.First() : null;

            return (int)(record != null && record.Count > 0 ? record.Count + 1 : (settingObj != null ? settingObj.StartingNumber : 1));
        }



        public async Task<DynamicParameters> ConstructPaginationParams(ServiceContractPaginationRequest paginationRequest)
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

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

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


        public async Task<string> ExportAsXlsx(IEnumerable<ServiceContractPaginationModel> serviceContracts)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            // var internalApprovalList = await _approvalHistoryRepository.GetAll();
            // var usersList = await _userDBRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "ServiceContracts_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Service contracts");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = "Id";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.inputType.number", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.name", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customer", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.servicecontract.facilityaddress", lang, translations);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.servicecontract.lastorderstartdate", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.servicecontract.createdon", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.startDate", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"J{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.endDate", lang, translations);
                worksheet.Cells[$"J{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"K{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"K{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"L{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.servicecontract.interval", lang, translations);
                worksheet.Cells[$"L{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"M{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.months", lang, translations);
                worksheet.Cells[$"M{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"N{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.deviations.responsible", lang, translations);
                worksheet.Cells[$"N{row}"].Style.Font.Bold = true;


                worksheet.Cells[$"O{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations);
                worksheet.Cells[$"O{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"P{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.internalComments", lang, translations);
                worksheet.Cells[$"P{row}"].Style.Font.Bold = true;

                worksheet.Cells[$"Q{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.price", lang, translations);
                worksheet.Cells[$"Q{row}"].Style.Font.Bold = true;


                if (serviceContracts != null && serviceContracts.Any())
                {
                    foreach (var serviceContract in serviceContracts)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = serviceContract.Id;
                        worksheet.Cells[$"B{row}"].Value = serviceContract.Number; // customer number
                        worksheet.Cells[$"C{row}"].Value = serviceContract.Name;

                        var statusText = string.Empty;
                        if (serviceContract.Status != null)
                        {
                            switch (serviceContract.Status)
                            {
                                case 0:
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.customer.Inactive", lang, translations);
                                    break;
                                case 1:
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.customer.active", lang, translations);
                                    break;
                                case 2:
                                    statusText = TranslationHelper.GetTextByTranslationKey("message.servicecontract.ended", lang, translations);
                                    break;
                                default:
                                    break;
                            }
                        }

                        worksheet.Cells[$"D{row}"].Value = statusText;
                        worksheet.Cells[$"E{row}"].Value = serviceContract.CustomerName;

                        worksheet.Cells[$"F{row}"].Value = serviceContract.BuildingName;

                        worksheet.Cells[$"G{row}"].Value = serviceContract.LastOrderStartDate != null ? serviceContract.LastOrderStartDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                        worksheet.Cells[$"H{row}"].Value = serviceContract.CreatedOn != null ? serviceContract.CreatedOn.Value.ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"I{row}"].Value = serviceContract.StartDate != null ? serviceContract.StartDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                        worksheet.Cells[$"J{row}"].Value = serviceContract.EndDate != null ? serviceContract.EndDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                        worksheet.Cells[$"K{row}"].Value = serviceContract.TypeName;
                        worksheet.Cells[$"L{row}"].Value = serviceContract.Interval;

                        var monthNames = string.Empty;
                        if (!string.IsNullOrEmpty(serviceContract.Months))
                        {
                            var selectedMonths = new List<int>();
                            try
                            {
                                selectedMonths = JsonConvert.DeserializeObject<List<int>>(serviceContract.Months);
                            }
                            catch
                            {
                                selectedMonths = new List<int>();
                            }

                            if (selectedMonths != null && selectedMonths.Any())
                            {
                                var monthNamesList = new List<string>();
                                foreach (int monthId in selectedMonths)
                                {
                                    string monthKey = string.Empty;
                                    switch (monthId)
                                    {
                                        case 1: monthKey = "january"; break;
                                        case 2: monthKey = "february"; break;
                                        case 3: monthKey = "march"; break;
                                        case 4: monthKey = "april"; break;
                                        case 5: monthKey = "may"; break;
                                        case 6: monthKey = "june"; break;
                                        case 7: monthKey = "july"; break;
                                        case 8: monthKey = "august"; break;
                                        case 9: monthKey = "september"; break;
                                        case 10: monthKey = "october"; break;
                                        case 11: monthKey = "november"; break;
                                        case 12: monthKey = "december"; break;
                                    }
                                    
                                    if (!string.IsNullOrEmpty(monthKey))
                                    {
                                        string monthName = TranslationHelper.GetTextByTranslationKey($"message.months.{monthKey}", lang, translations);
                                        monthNamesList.Add(monthName);
                                    }
                                }
                                monthNames = string.Join(", ", monthNamesList);
                            }
                        }
                        worksheet.Cells[$"M{row}"].Value = monthNames;

                        worksheet.Cells[$"N{row}"].Value = serviceContract.Responsible;
                        worksheet.Cells[$"O{row}"].Value = serviceContract.Comment;
                        worksheet.Cells[$"P{row}"].Value = serviceContract.InternalComment;

                        worksheet.Cells[$"Q{row}"].Value = serviceContract.FixedPriceAgreementCurrentPriceTotal;
                    }
                }

                for (int i = 1; i <= 9; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task<List<Equipment>> GetExistingEquipments(int? customerId, int? buildingId)
        {
            List<Equipment> equipments = new List<Equipment>();
            if (customerId != null && customerId > 0 && buildingId != null && buildingId > 0)
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Customer_Id == customerId && x.Building_Id == buildingId);
            }
            else if (customerId > 0 && (buildingId == null || buildingId == 0))
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Customer_Id == customerId);
            }
            else if ((customerId == null || customerId == 0) && buildingId > 0)
            {
                equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => x.Building_Id == buildingId);
            }
            return equipments;
        }

        public async Task<bool> relateExistingEquipmentToServiceContract(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null)
            {
                int customerId = obj.CustomerId ?? 0;
                int buildingId = obj.FacilityId ?? 0;
                List<Equipment> equipments = await GetExistingEquipments(customerId, buildingId);
                foreach(Equipment equipment in equipments)
                {
                    var existObj = await _equipmentServiceContractRepository.GetSingle(x => x.EquipmentId == equipment.Id && x.ServiceContractId == obj.Id);
                    if (existObj == null)
                    {
                        var equipmentServiceContract = new EquipmentServiceContract
                        {
                            EquipmentId = equipment.Id,
                            ServiceContractId = obj.Id
                        };
                        await _equipmentServiceContractRepository.Add(equipmentServiceContract);
                    }
                }
            }
            return true;
        }
        
        public async Task<bool> relateSelectedEquipmentToServiceContract(ServiceContractRelateEquipmentRequest request)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(request.ServiceContractId);
            if (obj != null)
            {
                int customerId = obj.CustomerId ?? 0;
                int buildingId = obj.FacilityId ?? 0;

                var existObj = await _equipmentServiceContractRepository.GetSingle(x => x.EquipmentId == request.EquipmentId && x.ServiceContractId == obj.Id);
                if (existObj == null)
                {
                    var equipmentServiceContract = new EquipmentServiceContract
                    {
                        EquipmentId = request.EquipmentId,
                        ServiceContractId = obj.Id
                    };
                    await _equipmentServiceContractRepository.Add(equipmentServiceContract);
                }
            }
            return true;
        }

        public async Task<bool> deleteRelatedEquipment(ServiceContractDeleteEquipmentRequest request)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(request.ServiceContractId);
            if (obj != null)
            {
                await _equipmentServiceContractRepository.DeleteMultiple(x => x.EquipmentId == request.EquipmentId && x.ServiceContractId == obj.Id);
            }
            return true;
        }

        public async Task<bool> recalculatePriceIndexAndPercentage (ServiceContractRecalculateRequest request)
        {
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);

            int intFromSmallInt = Convert.ToInt16(1);
            List<ServiceContract> serviceContracts = (List<ServiceContract>) await _serviceContractRepository.GetMultiple(x => x.Status == Constants.SERVICECONTRACT_STATUS_ACTIVE);
            if (request.AdjustmentBy == 1)
            {
                serviceContracts = (List<ServiceContract>) serviceContracts.Where(x => x.StartIndex > 0).ToList();
            }

            foreach (ServiceContract serviceContract in serviceContracts)
            {
                if (request.AdjustmentBy == 1) serviceContract.CurrentIndex = request.CurrentIndex;
                if (request.AdjustmentBy == 2) serviceContract.ContractPercentage = request.Percentage;
                var newObj = await _serviceContractRepository.Update(serviceContract);

                List<ServiceContractFixedPriceAgreement> listAgreements = (List<ServiceContractFixedPriceAgreement>) await _serviceContractFixedPriceAgreementManipulations.GetMultiple(x => x.ServiceContractId == newObj.Id);
                List<ServiceContractHourPricing> listHoursAndProducts = (List<ServiceContractHourPricing>) await _serviceContractHourPricingManipulations.GetMultiple(x => x.ServiceContractId == newObj.Id);

                decimal startIndex = (decimal) (serviceContract.StartIndex == null ? 0 : serviceContract.StartIndex);
                decimal currentIndex = (decimal) (serviceContract.CurrentIndex == null ? 0 : serviceContract.CurrentIndex);
                int contractPercentage = serviceContract.ContractPercentage ?? 0;

                foreach (ServiceContractFixedPriceAgreement obj in listAgreements)
                {
                    var beforeObj = CommonHelper.Clone(obj);
                    decimal currentPrice = (decimal) (obj.CurrentPrice == null ? 0 : obj.CurrentPrice);
                    decimal originalPrice = (decimal) (obj.OriginalPrice == null ? 0 : obj.OriginalPrice);

                    decimal newPrice = 0;
                    if (request.AdjustmentBy == 1) newPrice = (currentIndex / startIndex) * originalPrice;
                    if (request.AdjustmentBy == 2) newPrice = (currentPrice * (100 + contractPercentage)) / 100;

                    obj.CurrentPrice = RoundToNearestMultiple(newPrice, (double)request.RoundBy);
                    await _serviceContractFixedPriceAgreementManipulations.Update(obj);
                    await addHistoryForFixedPriceAgreement(obj, beforeObj, "update");
                }

                foreach (ServiceContractHourPricing obj in listHoursAndProducts)
                {
                    var beforeObj = CommonHelper.Clone(obj);
                    decimal currentPrice = (decimal) (obj.SalePrice == null ? 0 : obj.SalePrice);
                    decimal originalPrice = (decimal) (obj.OriginalPrice == null ? 0 : obj.OriginalPrice);

                    decimal newPrice = 0;
                    if (request.AdjustmentBy == 1) newPrice = (currentIndex / startIndex) * originalPrice;
                    if (request.AdjustmentBy == 2) newPrice = (currentPrice * (100 + contractPercentage)) / 100;

                    obj.SalePrice = RoundToNearestMultiple(newPrice, (double)request.RoundBy);
                    await _serviceContractHourPricingManipulations.Update(obj);
                    await addHistoryForHourPricing(obj, beforeObj, "update");
                }
            }

            return true;
        }

        public async Task<bool> addHistoryForFixedPriceAgreement(ServiceContractFixedPriceAgreement obj, ServiceContractFixedPriceAgreement beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractFixedPriceAgreementHistory history = new ServiceContractFixedPriceAgreementHistory();

            if (action == "update" && beforeObj != null && obj.OrderType == beforeObj.OrderType && obj.CurrentPrice == beforeObj.CurrentPrice && obj.OriginalPrice == beforeObj.OriginalPrice && obj.Addon == beforeObj.Addon)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractFixedPriceAgreementId = obj.Id;
            history.ProductId = obj.ProductId;
            history.BeforeOrderType = beforeObj?.OrderType;
            history.OrderType = obj.OrderType;
            history.BeforeCurrentPrice = beforeObj?.CurrentPrice;
            history.CurrentPrice = obj.CurrentPrice;
            history.BeforeOriginalPrice = beforeObj?.OriginalPrice;
            history.OriginalPrice = obj.OriginalPrice;
            history.BeforeAddon = beforeObj?.Addon;
            history.Addon = obj.Addon;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            history.IndexStartDate = serviceContractObj?.IndexStartDate;
            history.StartIndex = serviceContractObj?.StartIndex;
            history.CurrentIndex = serviceContractObj?.CurrentIndex;
            history.ContractPercentage = serviceContractObj?.ContractPercentage;
            history.AdjustmentBy = serviceContractSettingObj?.AdjustmentBy;
            await _serviceContractFixedPriceAgreementHistoryManipulations.Add(history);

            return true;
        }

        public async Task<bool> addHistoryForHourPricing(ServiceContractHourPricing obj, ServiceContractHourPricing beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractHourPricingHistory history = new ServiceContractHourPricingHistory();

            if (action == "update" && beforeObj != null && obj.SalePrice == beforeObj.SalePrice && obj.OriginalPrice == beforeObj.OriginalPrice)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractHourPricingHistoryId = obj.Id;
            history.Type = obj.Type;
            history.ProductId = obj.ProductId;
            history.WorkTypeId = obj.WorkTypeId;
            history.BeforeSalePrice = beforeObj?.SalePrice;
            history.SalePrice = obj.SalePrice;
            history.BeforeOriginalPrice = beforeObj?.OriginalPrice;
            history.OriginalPrice = obj.OriginalPrice;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            history.IndexStartDate = serviceContractObj?.IndexStartDate;
            history.StartIndex = serviceContractObj?.StartIndex;
            history.CurrentIndex = serviceContractObj?.CurrentIndex;
            history.ContractPercentage = serviceContractObj?.ContractPercentage;
            history.AdjustmentBy = serviceContractSettingObj?.AdjustmentBy;
            await _serviceContractHourPricingHistoryManipulations.Add(history);

            return true;
        }

        public async Task<bool> addHistoryForEarningOrDiscount(ServiceContractEarningAndDiscount obj, ServiceContractEarningAndDiscount beforeObj, string action)
        {
            ServiceContract serviceContractObj = await _serviceContractRepository.GetById(obj.ServiceContractId);
            ServiceContractSetting serviceContractSettingObj = await _serviceContractSettingRepository.GetSingle(x => x.Id != 0);
            ServiceContractEarningAndDiscountHistory history = new ServiceContractEarningAndDiscountHistory();

            if (action == "update" && beforeObj != null && obj.GroupIds == beforeObj.GroupIds && obj.PercentageValue == beforeObj.PercentageValue)
            {
                // No changes
                return true;
            }

            history.ServiceContractId = obj.ServiceContractId;
            history.ServiceContractEarningAndDiscountHistoryId = obj.Id;
            history.ModuleType = obj.ModuleType;
            history.EarningOrDiscountType = obj.EarningOrDiscountType;
            history.BeforeGroupIds = beforeObj?.GroupIds;
            history.GroupIds = obj.GroupIds;
            history.BeforePercentageValue = beforeObj?.PercentageValue;
            history.PercentageValue = obj.PercentageValue;
            history.Action = action;
            history.UserId = _authServices.GetUserId();
            history.DateTime = DateTime.Now;
            await _serviceContractEarningAndDiscountHistoryManipulations.Add(history);

            return true;
        }

        public static decimal RoundToNearestMultiple(decimal value, double multiple)
        {
            if (multiple == 0) return 0;
            return Math.Round(value / (decimal)multiple) * (decimal)multiple;
        }

        public async Task<ServiceContract> cloneServiceContract(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null)
            {
                ServiceContract cloneObj = CommonHelper.Clone(obj);
                cloneObj.Name = "Copy of " + cloneObj.Name;
                cloneObj.Number = await GetNextServiceContractNumber();
                cloneObj.CustomerId = null;
                cloneObj.FacilityId = null;
                cloneObj.StartDate = DateTime.Now;
                cloneObj.EndDate = cloneObj.EndDate != null ? DateTime.Now : null;

                ServiceContract newObj = await _serviceContractRepository.Add(cloneObj);

                List<ServiceContractEarningAndDiscount> eads = (List<ServiceContractEarningAndDiscount>) await _serviceContractEarningAndDiscountManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach(ServiceContractEarningAndDiscount ead in eads)
                {
                    ServiceContractEarningAndDiscount cloneEad = CommonHelper.Clone(ead);
                    cloneEad.ServiceContractId = newObj.Id;
                    await _serviceContractEarningAndDiscountManipulations.Add(cloneEad);
                }

                List<ServiceContractFixedPriceAgreement> fpas = (List<ServiceContractFixedPriceAgreement>) await _serviceContractFixedPriceAgreementManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach (ServiceContractFixedPriceAgreement fpa in fpas)
                {
                    ServiceContractFixedPriceAgreement cloneFpa = CommonHelper.Clone(fpa);
                    cloneFpa.ServiceContractId = newObj.Id;
                    await _serviceContractFixedPriceAgreementManipulations.Add(cloneFpa);
                    await addHistoryForFixedPriceAgreement(cloneFpa, null, "create");
                }

                List<ServiceContractHourPricing> hps = (List<ServiceContractHourPricing>) await _serviceContractHourPricingManipulations.GetMultiple(x => x.ServiceContractId == obj.Id);
                foreach (ServiceContractHourPricing hp in hps)
                {
                    ServiceContractHourPricing cloneHp = CommonHelper.Clone(hp);
                    cloneHp.ServiceContractId = newObj.Id;
                    await _serviceContractHourPricingManipulations.Add(cloneHp);
                    await addHistoryForHourPricing(cloneHp, null, "create");
                }

                return newObj;
            }

            return null;
        }

        //private async Task<int> GetNextServiceContractNumber()
        //{
        //    ServiceContractSetting settingObj = await _serviceContractSettingRepository.GetById(1);
        //    string query = @"SELECT ISNULL(MAX(Number), 0) AS Count FROM ServiceContract";

        //    DynamicParameters parameters = new DynamicParameters();
        //    List<ServiceContractMaxCount> records = (List<ServiceContractMaxCount>)await _dBProcedureRepository.ExecuteCustomScript<ServiceContractMaxCount>(query, parameters);
        //    ServiceContractMaxCount record = records.Count > 0 ? records.First() : null;

        //    return (int)(record != null && record.Count > 0 ? record.Count + 1 : (settingObj != null ? settingObj.StartingNumber : 1));
        //}

        public async Task<bool> UpdateFacilityRelatedModule(int id)
        {
            ServiceContract obj = await _serviceContractRepository.GetById(id);
            if (obj != null && obj.FacilityId > 0)
            {
                List<EquipmentServiceContract> equipmentServiceContracts = (List<EquipmentServiceContract>)await _equipmentServiceContractRepository.GetMultiple(x => x.ServiceContractId == obj.Id);
                List<int> equipmentServiceContractIds = equipmentServiceContracts.Select(x => x.EquipmentId).ToList();

                List<Equipment> equipments = (List<Equipment>)await _equipmentRepository.GetMultiple(x => equipmentServiceContractIds.Contains(x.Id));
                if (equipments.Any())
                {
                    var equipmentParameters = new Dictionary<string, object>();
                    equipmentParameters.Add("building_id", obj.FacilityId);
                    await _equipmentRepository.UpdateMultiple(equipments.ToList(), equipmentParameters);
                }

                List<Order> orders = (List<Order>)await _orderRepository.GetMultiple(x => x.ServiceContractId == obj.Id);
                if (orders.Any())
                {
                    foreach (Order order in orders)
                    {
                        OrderBuilding orderBuilding = await _orderBuildingRepository.GetSingle(x => x.Order_Id == order.Id && x.Building_Id == (int)obj.FacilityId);
                        if (orderBuilding == null)
                        {
                            orderBuilding = new OrderBuilding();
                            orderBuilding.Order_Id = order.Id;
                            orderBuilding.Building_Id = (int)obj.FacilityId;
                            await _orderBuildingRepository.Add(orderBuilding);
                        }
                    }
                }
            }

            return true;
        }

        public async Task<bool> CreateOrderFromServiceContracts(ServiceContractCreateOrderRequest request)
        {
            if (request.ids != null)
            {
                foreach (int id in request.ids)
                {
                    var obj = await _serviceContractRepository.GetById(id);
                    if (obj != null)
                    {
                        await _orderServices.CreateOrderFromServiceContract(obj, request.OrderTypeId);
                    }
                }

                return true;
            }

            return false;
        }
    }
}
