using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Interfaces;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Enum;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class OrderServices : IOrderServices
    {
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _logger;
        private readonly IAuthServices _authServices;

        private readonly IDBProcedureRepository _dBProcedureRepository;

        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderCategory> _orderCategoriesRepository;
        private readonly IDBRepository<OrderType> _orderTypesRepository;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Building> _buildingRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentCategory> _equipmentCategoryRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<OrderProduct> _orderProductRepository;
        private readonly IDBRepository<CustomerNetPrice> _customerNetpricessRepository;
        private readonly IDBRepository<Hour> _hoursRepository;
        private readonly IDBRepository<WorkType> _workTypesRepository;
        private readonly IDBRepository<Invoice> _invoicesRepository;
        private readonly IDBRepository<Customer> _customersRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<AutomatedSmsEntry> _automatedSmsEntryRepository;
        private readonly IDBRepository<UserRunningNumber> _userRunningNumberRepository;

        private readonly IDBRepository<OrderBalance> _orderBalanceRepository;
        private readonly IDBRepository<OrderStandard> _orderStandardRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingsRepository;
        private readonly IDBRepository<ResourcePlanning> _resourcePlanningRepository;
        private readonly IDBRepository<OrderPlan> _orderPlanRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;
        private readonly IDBRepository<Project> _projectsRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusRepo;
        private readonly IDBRepository<OrderImage> _orderImageRepo;
        // private readonly IDBRepository<OrderStatusNotification> _orderStatusNotificationRepository;
        private readonly IDBRepository<ProjectStatusList> _projectStatusRepo;
        private readonly IDBRepository<Translation> _translationRepo;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentsRepository;
        private readonly IDBRepository<TripletexSupplierInvoice> _tripletexSupplierInvoicesRepository;
        private readonly IDBRepository<CurrencyList> _currencyListRepository;
        private readonly IDBRepository<OrderHistory> _orderHistoriesRepository;
        private readonly IDBRepository<OrderParticipantStatu> _orderParticipantStatusRepository;
        private readonly IDBRepository<SmsSetting> _smsSettingRepository;

        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<FieldOfExpertise> _fieldOfExpertiseRepository;
        private readonly IDBRepository<CustomerEearningAndDiscount> _customerEarningAndDiscountRepository;
        private readonly IDBRepository<CustomerFixedPricing> _customerFixedPricingRepository;
        private readonly IDBRepository<ProjectFixedPricing> _projectFixedPricingRepository;
        private readonly IDBRepository<OrderEearningAndDiscount> _orderEarningAndDiscountRepository;
        private readonly IDBRepository<ProjectEarningAndDiscount> _projectEarningAndDiscountRepository;
        private readonly IDBRepository<BuildingEarningAndDiscount> _buildingEarningAndDiscountRepository;
        private readonly IDBRepository<ServiceContractEarningAndDiscount> _serviceContractEarningAndDiscountRepository;
        private readonly IDBRepository<ServiceContractFixedPriceAgreement> _serviceContractFixedPriceAgreementRepository;

        private readonly IDBRepository<BuildingHourPricing> _buildingHourPricingRepository;
        private readonly IDBRepository<ServiceContractHourPricing> _serviceContractHourPricingRepository;
        private readonly IDBRepository<OrderHourPricing> _orderHourPricingRepository;
        private readonly IDBRepository<HourCostMatrix> _hourCostMatrixRepository;
        private readonly IDBRepository<TextTemplate> _textTemplateRepository;
        private readonly IDBRepository<InspectionControlType> _inspectionControlTypeRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionRepository;
        private readonly IDBRepository<PackingListItem> _packingListItemRepository;
        private readonly IDBRepository<PackingList> _packingListRepository;
        private readonly IDBRepository<WarehouseReceivedOrder> _receivedOrderRepository;
        private readonly IDBRepository<WarehouseOrderItem> _warehouseOrderItemRepository;
        private readonly IDBRepository<WarehouseLocation> _locationsRepository;
        private readonly IDBRepository<ProductUnit> _productUnitRepository;
        private readonly IDBRepository<Stock> _stocksRepository;
        private readonly IDBRepository<OrderType> _orderTypeListRepository;
        private readonly IDBRepository<Currency> _currencyRepository;
        private readonly IDBRepository<ListConfiguration> _listConfigurationRepository;
        private readonly IDBRepository<ChangeLog> _changeLogRepository;
        private readonly IDBRepository<OrderNotificationScheduledJob> _orderNotificationBackgroundJobRepo;
        private readonly IChecklistApiServices _checklistApiServices;

        private readonly ISyncForIntegrations _syncForIntegrations;
        private readonly ICurrencyServices _currencyServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly ISmtpMailboxServices _smtpMailboxServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IModuleServices _moduleServices;
        private readonly IOrderOverviewServices _orderOverviewServices;
        private readonly IOrderProductServices _orderProductServices;
        private readonly IOutlookServices _outlookServices;
        private readonly IChecklistServices _checklistServices;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly INotificationHangfireServices _notificationHangfireServices;
        private readonly IInspectionServices _inspectionServices;
        private readonly ISmsServices _smsServices;
        private readonly IMailHistoryTrackingServices _mailHistoryTrackingServices;
        private readonly IMailServices _mailServices;

        private readonly IDBRepository<EquipmentServiceContract> _equipmentServiceContractRepository;
        private readonly IDBRepository<CustomerSaleType> _customerSaleTypesRepository;
        private readonly IDBRepository<NotificationTemplate> _notificationTemplateRepo;

        private readonly IMapper _mapper;
        private int userId = 0;


        public OrderServices(
            IChecklistApiConfiguration checklistApiConfiguration,
            IConfiguration configuration,
            ILoggerManager logger,
            IAuthServices authServices,

            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderCategory> orderCategoriesRepository,
            IDBRepository<OrderType> orderTypesRepository,
            IDBRepository<Building> buildingRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentCategory> equipmentCategoryRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<OrderProduct> orderProductRepository,
            IDBRepository<CustomerNetPrice> customerNetpricessRepository,
            IDBRepository<Hour> hoursRepository,
            IDBRepository<WorkType> workTypesRepository,
            IDBRepository<Invoice> invoicesRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<ListConfiguration> listConfigurationRepository,
            IDBRepository<AutomatedSmsEntry> automatedSmsEntryRepository,
            IDBRepository<UserRunningNumber> userRunningNumberRepository,

            IDBRepository<OrderStandard> orderStandardRepository,
            IDBRepository<OrderEquipment> orderEquipmentsRepository,
            IDBRepository<Customer> customersRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<OrderBalance> orderBalanceRepository,
            IDBRepository<OrderImage> orderImageRepo,
            IDBRepository<OrderBuilding> orderBuildingsRepository,
            IDBRepository<ResourcePlanning> resourcePlanningRepository,
            IDBRepository<OrderPlan> orderPlanRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<SystemConfiguration> systemConfigRepository,
            IDBRepository<Project> projectsRepository,
            IDBRepository<OrderParticipantStatu> orderParticipantStatusRepository,
            IDBRepository<OrderStatusList> orderStatusRepo,
            // IDBRepository<OrderStatusNotification> orderStatusNotificationRepository,
            IDBRepository<OrderHistory> orderHistoriesRepository,
            IDBRepository<Translation> translationRepo,
            IDBRepository<TripletexSupplierInvoice> tripletexSupplierInvoicesRepository,
            IDBRepository<CurrencyList> currencyListRepository,
            IDBRepository<ProjectStatusList> projectStatusRepo,
            IDBRepository<CustomerEearningAndDiscount> customerEarningAndDiscountRepository,
            IDBRepository<CustomerFixedPricing> customerFixedPricingRepository,
            IDBRepository<ProjectFixedPricing> projectFixedPricingRepository,
            IDBRepository<OrderEearningAndDiscount> orderEarningAndDiscountRepository,
            IDBRepository<ProjectEarningAndDiscount> projectEarningAndDiscountRepository,
            IDBRepository<BuildingEarningAndDiscount> buildingEarningAndDiscountRepository,
            IDBRepository<ServiceContractEarningAndDiscount> serviceContractEarningAndDiscountRepository,
            IDBRepository<BuildingHourPricing> buildingHourPricingRepository,
            IDBRepository<ServiceContractHourPricing> serviceContractHourPricingRepository,
            IDBRepository<ServiceContractFixedPriceAgreement> serviceContractFixedPriceAgreementRepository,
            IDBRepository<OrderHourPricing> orderHourPricingRepository,
            IDBRepository<HourCostMatrix> hourCostMatrixRepository,
            IDBRepository<FieldOfExpertise> fieldOfExpertiseRepository,
            IChecklistApiServices checklistApiServices,
            IDBRepository<SmsSetting> smsSettingRepository,
            IDBRepository<TextTemplate> textTemplateRepository,
            IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            IDBRepository<WarehouseReceivedOrder> receivedOrderRepository,
            IDBRepository<WarehouseOrderItem> warehouseOrderItemRepository,
            IDBRepository<ProductUnit> productUnitRepository,
            IDBRepository<Stock> stocksRepository,
            IDBRepository<OrderType> orderTypeListRepository,
            IDBRepository<Currency> currencyRepository,
            IDBRepository<ChangeLog> changeLogRepository,
            IDBRepository<OrderNotificationScheduledJob> orderNotificationBackgroundJobRepo,
            ISyncForIntegrations syncForIntegrations,
            IModuleFolderServices sharePointFolderServices,
            IOrderOverviewServices orderOverviewServices,
            IOrderProductServices orderProductServices,
            ICurrencyServices currencyServices,
            IDocumentManagementServices documentManagementServices,
            ISmtpMailboxServices smtpMailboxServices,
            IChecklistServices checklistServices,
            IOutlookServices outlookServices,
            IAzureBlobServices azureBlobServices,
            IInspectionServices inspectionServices,
            IModuleServices moduleServices,
            INotificationHangfireServices notificationHangfireServices,
            ISmsServices smsServices,
            IMailHistoryTrackingServices mailHistoryTrackingServices,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionRepository,
            IDBRepository<PackingListItem> packingListItemRepository,
            IDBRepository<PackingList> packingListRepository,
            IDBRepository<WarehouseLocation> locationsRepository,
            IMapper mapper,
            IDBRepository<EquipmentServiceContract> equipmentServiceContractRepository,
            IMailServices mailServices,
            IDBRepository<CustomerSaleType> customerSaleTypesRepository,
            IDBRepository<NotificationTemplate> notificationTemplateRepo)
        {
            _checklistApiConfiguration = checklistApiConfiguration;
            _configuration = configuration;
            _logger = logger;
            _authServices = authServices;

            _dBProcedureRepository = dBProcedureRepository;
            _orderCategoriesRepository = orderCategoriesRepository;
            _orderTypesRepository = orderTypesRepository;
            _buildingRepository = buildingRepository;
            _serviceContractRepository = serviceContractRepository;
            _productsRepository = productsRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentCategoryRepository = equipmentCategoryRepository;
            _usersRepository = usersRepository;
            _contactRepository = contactRepository;
            _customerNetpricessRepository = customerNetpricessRepository;
            _hoursRepository = hoursRepository;
            _orderEquipmentsRepository = orderEquipmentsRepository;
            _ordersRepository = ordersRepository;
            _orderProductRepository = orderProductRepository;
            _checklistRepository = checklistRepository;
            _workTypesRepository = workTypesRepository;
            _invoicesRepository = invoicesRepository;
            _listConfigurationRepository = listConfigurationRepository;
            _orderStatusRepo = orderStatusRepo;
            // _orderStatusNotificationRepository = orderStatusNotificationRepository;
            _customersRepository = customersRepository;
            _departmentRepository = departmentRepository;
            _automatedSmsEntryRepository = automatedSmsEntryRepository;
            _userRunningNumberRepository = userRunningNumberRepository;

            _orderStandardRepository = orderStandardRepository;
            _customerAddressRepository = customerAddressRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _orderBuildingsRepository = orderBuildingsRepository;
            _resourcePlanningRepository = resourcePlanningRepository;
            _orderPlanRepository = orderPlanRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _orderBalanceRepository = orderBalanceRepository;
            _orderImageRepo = orderImageRepo;
            _systemConfigRepository = systemConfigRepository;
            _projectsRepository = projectsRepository;
            _moduleServices = moduleServices;
            _translationRepo = translationRepo;
            _orderHistoriesRepository = orderHistoriesRepository;
            _orderParticipantStatusRepository = orderParticipantStatusRepository;
            _tripletexSupplierInvoicesRepository = tripletexSupplierInvoicesRepository;
            _currencyListRepository = currencyListRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _projectStatusRepo = projectStatusRepo;
            _customerEarningAndDiscountRepository = customerEarningAndDiscountRepository;
            _customerFixedPricingRepository = customerFixedPricingRepository;
            _projectFixedPricingRepository = projectFixedPricingRepository;
            _orderEarningAndDiscountRepository = orderEarningAndDiscountRepository;
            _projectEarningAndDiscountRepository = projectEarningAndDiscountRepository;
            _buildingEarningAndDiscountRepository = buildingEarningAndDiscountRepository;
            _serviceContractEarningAndDiscountRepository = serviceContractEarningAndDiscountRepository;
            _serviceContractFixedPriceAgreementRepository = serviceContractFixedPriceAgreementRepository;

            _buildingHourPricingRepository = buildingHourPricingRepository;
            _serviceContractHourPricingRepository = serviceContractHourPricingRepository;
            _orderHourPricingRepository = orderHourPricingRepository;
            _smsSettingRepository = smsSettingRepository;
            _fieldOfExpertiseRepository = fieldOfExpertiseRepository;

            _hourCostMatrixRepository = hourCostMatrixRepository;
            _textTemplateRepository = textTemplateRepository;
            _inspectionControlTypeRepository = inspectionControlTypeRepository;

            _receivedOrderRepository = receivedOrderRepository;
            _warehouseOrderItemRepository = warehouseOrderItemRepository;
            _locationsRepository = locationsRepository;
            _productUnitRepository = productUnitRepository;
            _stocksRepository = stocksRepository;
            _orderTypeListRepository = orderTypeListRepository;
            _changeLogRepository = changeLogRepository;

            _syncForIntegrations = syncForIntegrations;
            _currencyServices = currencyServices;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _smtpMailboxServices = smtpMailboxServices;
            _orderOverviewServices = orderOverviewServices;
            _orderProductServices = orderProductServices;
            _outlookServices = outlookServices;
            _checklistServices = checklistServices;
            _azureBlobServices = azureBlobServices;
            _notificationHangfireServices = notificationHangfireServices;
            _smsServices = smsServices;
            _inspectionServices = inspectionServices;
            _mailHistoryTrackingServices = mailHistoryTrackingServices;
            _equipmentInspectionRepository = equipmentInspectionRepository;
            _checklistApiServices = checklistApiServices;
            _packingListItemRepository = packingListItemRepository;
            _packingListRepository = packingListRepository;
            _currencyRepository = currencyRepository;

            _orderNotificationBackgroundJobRepo = orderNotificationBackgroundJobRepo;
            _mailServices = mailServices;

            _mapper = mapper;
            userId = _authServices.GetUserId();
            _equipmentServiceContractRepository = equipmentServiceContractRepository;
            _customerSaleTypesRepository = customerSaleTypesRepository;
            _notificationTemplateRepo = notificationTemplateRepo;
        }

        public async Task<List<OrderReportResult>> GetProjectReportResult(OrderReportRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            var allProjects = await _projectsRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithAllRequiredMinimumFields>();

            if (request != null)
            {
                if (request.Project_Id != null && request.Project_Id != 0)
                {
                    allProjects = allProjects.Where(x => x.Id == request.Project_Id);
                }
                if (request.Customers != null && request.Customers.Count > 0)
                {
                    allProjects = allProjects.Where(x => x.Customer_Id != null && request.Customers.Contains((int)x.Customer_Id)).ToList();
                }
                if (request.Status != null && request.Status.Count > 0)
                {
                    allProjects = allProjects.Where(x => x.Status != null && request.Status.Contains((int)x.Status)).ToList();
                }
                if (request.StartDate != null)
                {
                    allProjects = allProjects.Where(x => x.Created_On >= request.StartDate).ToList();
                }
                if (request.EndDate != null)
                {
                    allProjects = allProjects.Where(x => x.Created_On <= request.EndDate).ToList();
                }
                if (request.Category_Id != null && request.Category_Id != 0)
                {
                    allProjects = allProjects.Where(x => x.Category_Id == request.Category_Id).ToList();
                }
                if (request.CreatedBy != null && request.CreatedBy != 0)
                {
                    allProjects = allProjects.Where(x => x.Created_By == request.CreatedBy).ToList();
                }

                if (request.ProjectLeadId != null && request.ProjectLeadId != 0)
                {
                    allProjects = allProjects.Where(x => x.ProjectLead_Id == request.ProjectLeadId).ToList();
                }
            }
            if (allProjects != null && allProjects.Count() > 0)
            {
                var getAllHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
                var workTypes = await _workTypesRepository.GetAll();
                var allInvoices = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus>();
                var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModel>();
                var orderOverviewItems = await _orderOverviewRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelForOrderReport>();
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool getHourCostFromEmployee = systemConfig != null ? systemConfig.Get_Hour_Cost_From_Employee : false;
                var allSupplierInvoices = await _tripletexSupplierInvoicesRepository.GetAllWithProjection<DTO_TripletexSupplierInvoiceSimplifiedModel>();
                var allOrderBalances = await _orderBalanceRepository.GetAll();
                var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
                var packingListItem = await _packingListItemRepository.GetAll();


                var projectIds = allProjects.Select(x => x.Id).ToList();
                var allOrders = await _ordersRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelForOrderReport>(x => x.Project_Id != null && projectIds.Contains((int)x.Project_Id));

                foreach (var project in allProjects)
                {
                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = project.Id;

                    reportItem.CreatedBy = project.Created_By;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    reportItem.Name = project.Name;
                    reportItem.Number = project.Number.ToString();
                    reportItem.StartDate = project.StartDate;
                    reportItem.EndDate = project.EndDate;

                    reportItem.Status = project.Status ?? 0;
                    reportItem.Responsible_Id = project.Responsible_Id;
                    reportItem.SharePoint_Id = project.SharePoint_Id;
                    reportItem.ProjectLead_Id = project.ProjectLead_Id;
                    if (reportItem.ProjectLead_Id != null)
                    {
                        var leadUserObj = allUsers.FirstOrDefault(x => x.Id == reportItem.ProjectLead_Id);
                        if (leadUserObj != null)
                        {
                            reportItem.ProjectLeadName = leadUserObj.Name;
                        }
                    }

                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == project.Customer_Id);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                    }

                    var currentOrders = allOrders.Where(x => x.Project_Id != null && x.Project_Id == project.Id);

                    var exchangeRate = 1;

                    foreach (var order in currentOrders)
                    {
                        var orderCalculation = calculateReportForOrder(new OrderReportResult(), order, exchangeRate, orderOverviewItems, getAllHours, allSupplierInvoices, allInvoices, packingListItem, allOrderBalances, hourCostMatrices, true, request);
                        reportItem.TotalHours = reportItem.TotalHours + orderCalculation.TotalHours;
                        reportItem.HoursCost = reportItem.HoursCost + orderCalculation.HoursCost;
                        reportItem.MaterialCost = reportItem.MaterialCost + orderCalculation.MaterialCost;
                        reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + orderCalculation.Invoiced_Excl_Vat;
                        reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + orderCalculation.Invoiced_Incl_Vat;
                        reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + orderCalculation.Total_Uninvoiced_Cost;
                        reportItem.Total_Cost = reportItem.Total_Cost + orderCalculation.Total_Cost;
                        reportItem.TotalCostOnlySupplierInvoiceAndHours = reportItem.TotalCostOnlySupplierInvoiceAndHours + orderCalculation.TotalCostOnlySupplierInvoiceAndHours;
                        reportItem.Total_Db = reportItem.Total_Db + orderCalculation.Total_Db;
                        reportItem.UnInvoiced_Excl_Vat = reportItem.UnInvoiced_Excl_Vat + orderCalculation.UnInvoiced_Excl_Vat;
                    }

                    var supplierInvoices = allSupplierInvoices.Where(x => x.ProjectId != null && x.ProjectId == project.Id);
                    if (supplierInvoices != null && supplierInvoices.Count() > 0)
                    {
                        var supplierInvoicesERPCalculatedSum = supplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (double)x.AmountExVatFromERP * -1);
                        reportItem.TotalCostOnlySupplierInvoiceAndHours = reportItem.TotalCostOnlySupplierInvoiceAndHours + (decimal)supplierInvoicesERPCalculatedSum;
                    }

                    results.Add(reportItem);
                }
            }

            return results;
        }

        public decimal GetExchangeRate(int invoiceCurrencyId, IEnumerable<Currency> allCurrencies)
        {
            // Get currency exchange rate & apply the calculation!
            decimal exchangeRate = 1;
            if (invoiceCurrencyId > 0)
            {
                var currencyList = allCurrencies.Where(x => x.CurrencyId == invoiceCurrencyId).OrderByDescending(x => x.ValidFrom).ToList();
                var currencyExchangeRateObj = currencyList.Find(x => x.ValidFrom <= DateTime.Today);
                if (currencyExchangeRateObj != null)
                {
                    exchangeRate = currencyExchangeRateObj.ExchangeRate;
                }
            }
            return exchangeRate;
        }

        public async Task<List<OrderReportResult>> GetReportResult(OrderReportRequestModel request)
        {
            List<OrderReportResult> results = new List<OrderReportResult>();

            var getAllOrders = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModelForOrderReport>();
            var currencyList = await _currencyListRepository.GetAll();

            if (request != null)
            {

                if (request.Projects != null && request.Projects.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Project_Id != null && x.Project_Id > 0 && request.Projects.Contains((int)x.Project_Id)).ToList();
                }

                if (request.Order_Id != null && request.Order_Id > 0)
                {
                    if (request.Include_Sub_Project == true)
                    {
                        List<int> _ids = new List<int>();
                        _ids.Add((int)request.Order_Id);

                        var _subProjects = getAllOrders.Where(x => x.Main_Order_Id != null && hasSubOrders(x.Main_Order_Id, request.Order_Id ?? 0));
                        foreach (var item in _subProjects)
                        {
                            _ids.Add(item.Id);
                        }
                        getAllOrders = getAllOrders.Where(x => _ids.Contains(x.Id));
                    }
                    else
                    {
                        getAllOrders = getAllOrders.Where(x => x.Id == request.Order_Id);
                    }
                }
                if (request.Customers != null && request.Customers.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => request.Customers.Contains(x.CustomerId));
                }

                if (request.ProjectLeadId != null && request.ProjectLeadId != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.ProjectLead_Id != null && x.ProjectLead_Id == request.ProjectLeadId);
                }

                if (request.Responsible_Id != null && request.Responsible_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Responsible_Id != null && x.Responsible_Id == request.Responsible_Id);
                }

                if (request.Status != null && request.Status.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Status != null && request.Status.Contains((int)x.Status));
                }

                if (request.StartDateFrom != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.StartDate != null && x.StartDate >= request.StartDateFrom);
                }
                if (request.StartDateTo != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.StartDate != null && x.StartDate <= request.StartDateTo);
                }

                //
                if (request.CreatedDateFrom != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On >= request.CreatedDateFrom);
                }
                if (request.CreatedDateTo != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On <= request.CreatedDateTo);
                }

                //if orderitem date filters are applied, apply the same filters on the orders as well, only then they wont be shown without any orderlines, refer comments#4 on #22910
                if (request.OrderItemCreatedFrom != null && request.OrderItemCreatedTo != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
                }
                else if (request.OrderItemCreatedFrom != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom);
                }
                else if (request.OrderItemCreatedTo != null)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_On != null && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
                }

                if (request.Category_Id != null && request.Category_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Category_Id != null && x.Category_Id == request.Category_Id);
                }
                if (request.Type_Id != null && request.Type_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Type_Id != null && x.Type_Id == request.Type_Id);
                }
                if (request.CreatedBy != null && request.CreatedBy != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Created_By != null && x.Created_By == request.CreatedBy);
                }

                if (request.Standard_Id != null && request.Standard_Id != 0)
                {
                    getAllOrders = getAllOrders.Where(x => x.Standard_Id != null && x.Standard_Id == request.Standard_Id).ToList();
                }

                if (request.DepartmentIds != null && request.DepartmentIds.Count > 0)
                {
                    getAllOrders = getAllOrders.Where(x => request.DepartmentIds.Contains(x.DepartmentId ?? 0));
                }
            }

            if (getAllOrders != null && getAllOrders.Any())
            {

                var currencies = await _currencyRepository.GetAll();

                var getAllHours = await _hoursRepository.GetAllWithProjection<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId>();
                var workTypes = await _workTypesRepository.GetAll();
                var allInvoices = await _invoicesRepository.GetAllWithProjection<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus>();
                var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithPhone>();
                var orderOverviewItems = await _orderOverviewRepository.GetAllWithProjection<DTO_OrderOverviewSimplifiedModelForOrderReport>();
                var allUsers = await _usersRepository.GetAllWithProjection<DTO_UserSimplefiedModelWithCostPerHour>();
                var allOrderBalances = await _orderBalanceRepository.GetAll();
                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id > 0);
                bool getHourCostFromEmployee = systemConfig != null && systemConfig.Get_Hour_Cost_From_Employee;
                var allSupplierInvoices = await _tripletexSupplierInvoicesRepository.GetAllWithProjection<DTO_TripletexSupplierInvoiceSimplifiedModel>();
                var hourCostMatrices = await _hourCostMatrixRepository.GetAll();
                var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
                var allEquipmentModels = await _equipmentModelRepository.GetAll();
                var allEquipmentCategories = await _equipmentCategoryRepository.GetAll();
                var allDepartments = await _departmentRepository.GetAll();

                var packingListItem = await _packingListItemRepository.GetAll();
                var allProjects = await _projectsRepository.GetAllWithProjection<DTO_ProjectSimplifiedModelWithName>();

                var orderTypes = await _orderTypesRepository.GetAll();
                var fieldOfExpertises = await _fieldOfExpertiseRepository.GetAll();


                var orderIds = getAllOrders.Select(x => x.Id).ToList();
                var allOrderEquipments = await _orderEquipmentRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));
                var allOrderBuildings = await _orderBuildingsRepository.GetMultiple(x => orderIds.Contains(x.Order_Id));

                var equipmentIds = allOrderEquipments.Select(x => x.Equipment_Id).ToList();
                var allEquipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));

                var buildingIds = allOrderBuildings.Select(x => x.Building_Id).ToList();
                var allBuildings = await _buildingRepository.GetMultiple(x => buildingIds.Contains(x.Id));

                foreach (var order in getAllOrders)
                {
                    OrderReportResult reportItem = new OrderReportResult();
                    reportItem.Id = order.Id;

                    var currency = currencyList.FirstOrDefault(x => x.Id == order.InvoiceCurrencyId);
                   
                    if (currency != null)
                    {
                        reportItem.Currency = currency.Name;
                    }

                    decimal exchangeRate = GetExchangeRate(order.InvoiceCurrencyId ?? 0, currencies);

                    reportItem.CreatedBy = order.Created_By ?? 0;
                    var createdByObj = allUsers.FirstOrDefault(x => x.Id == reportItem.CreatedBy);
                    if (createdByObj != null)
                    {
                        reportItem.CreatedByName = createdByObj.Name;
                        reportItem.CreatedByInitial = createdByObj.Initial;
                    }

                    if (order.Project_Id != null && order.Project_Id > 0)
                    {
                        reportItem.Project_Id = order.Project_Id;
                        var projectObj = allProjects.FirstOrDefault(x => x.Id == order.Project_Id);
                        if (projectObj != null)
                        {
                            reportItem.ProjectName = projectObj.Name;
                            reportItem.ProjectNumber = projectObj.Number;
                        }
                    }

                    reportItem.Responsible_Id = order.Responsible_Id ?? 0;
                    var responsibleObj = allUsers.FirstOrDefault(x => x.Id == reportItem.Responsible_Id);
                    if (responsibleObj != null)
                    {
                        reportItem.ResponsibleName = responsibleObj.Name;
                    }

                    reportItem.Name = order.Name;
                    reportItem.Number = order.Number.ToString();
                    reportItem.StartDate = order.StartDate;
                    reportItem.EndDate = order.EndDate;

                    reportItem.Status = order.Status ?? 0;
                    reportItem.SharePoint_Id = order.SharePoint_Id;
                    reportItem.ProjectLead_Id = order.ProjectLead_Id;
                    reportItem.Participant = order.Participant;

                    var departmentObj = allDepartments.FirstOrDefault(x => x.Id == order.DepartmentId);
                    if (departmentObj != null)
                    {
                        reportItem.Department_Name = departmentObj.Name;
                    }

                    var fieldOfExpertiseObj = fieldOfExpertises.FirstOrDefault(x => x.Id == order.FieldOfExpertiseId);
                    if (fieldOfExpertiseObj != null)
                    {
                        reportItem.FieldofExpertise_Name = fieldOfExpertiseObj.Name;
                    }

                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.CustomerId);
                    if (customerObj != null)
                    {
                        reportItem.Customer_Name = customerObj.Name;
                        reportItem.Customer_Email = customerObj.Email;
                        if (!string.IsNullOrEmpty(customerObj.Phone))
                        {
                            reportItem.Customer_Phone = $"{(string.IsNullOrEmpty(customerObj.Phone_Dialcode) ? Constants.DEFAULT_PHONE_DIAL_CODE : customerObj.Phone_Dialcode)} {customerObj.Phone}";
                        }
                    }

                    reportItem = calculateReportForOrder(reportItem, order, exchangeRate, orderOverviewItems, getAllHours,
                                                            allSupplierInvoices, allInvoices, packingListItem,
                                                            allOrderBalances, hourCostMatrices, false, request);

                    if (order.Type_Id != null && order.Type_Id > 0)
                    {
                        var orderTypeObj = orderTypes.FirstOrDefault(x => x.Id == order.Type_Id);
                        if (orderTypeObj != null)
                        {
                            reportItem.OrderTypeName = orderTypeObj.Name;
                        }
                    }

                    if (order.DepartmentId != null && order.DepartmentId > 0)
                    {
                        var deparmentObj = allDepartments.FirstOrDefault(x => x.Id == order.DepartmentId);
                        if (deparmentObj != null)
                        {
                            reportItem.DepartmentName = deparmentObj.Name;
                        }
                    }

                    var orderBuildings = allOrderBuildings.Where(x => x.Order_Id == order.Id);
                    if (orderBuildings.Any())
                    {
                        var orderBuildingIds = orderBuildings.Select(x => x.Building_Id).ToList();
                        var buildings = allBuildings.Where(x => orderBuildingIds.Contains(x.Id));

                        if (buildings != null && buildings.Any())
                        {
                            List<string> buildingText = new List<string> { string.Empty };

                            foreach (Building building in buildings)
                            {
                                string[] text =
                                {
                                    building.Short_Name,
                                    building.Address
                                };
                                text = text.Except(new List<string> { string.Empty }).ToArray();
                                buildingText.Add(string.Join(" ", text));
                            }

                            reportItem.BuildingName = string.Join(", ", buildingText.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }

                    bool equipmentFilterApplied = request.EquipmentIds != null && request.EquipmentIds.Any();

                    bool orderHasFilteredEquipment = false;

                    var orderEquipments = allOrderEquipments.Where(x => x.Order_Id == order.Id);
                    if (orderEquipments.Any())
                    {
                        var orderEquipmentIds = orderEquipments.Select(x => x.Equipment_Id).ToList();
                        var equipments = allEquipments.Where(x => orderEquipmentIds.Contains(x.Id));

                        if (equipments != null && equipments.Any())
                        {
                            List<string> equipmentText = new List<string> { string.Empty };

                            foreach (Equipment equipment in equipments)
                            {
                                EquipmentFabricate eqFab = allEquipmentFabricates.FirstOrDefault(x => x.Id == equipment.Fabricate_Id);
                                EquipmentModel eqModel= allEquipmentModels.FirstOrDefault(x => x.Id == equipment.Model_Id);
                                EquipmentCategory eqCategory = allEquipmentCategories.FirstOrDefault(x => x.Id == equipment.CategoryId);

                                string[] text =
                                {
                                    equipment.Number,
                                    eqFab != null ? eqFab.Name : "",
                                    eqModel != null ? eqModel.Name : "",
                                    eqCategory != null ? eqCategory.Name : ""
                                };
                                text = text.Except(new List<string> { string.Empty }).ToArray();
                                equipmentText.Add(string.Join(" ", text));

                                if (equipmentFilterApplied && request.EquipmentIds.Contains(equipment.Id))
                                {
                                    orderHasFilteredEquipment = true;
                                }
                            }

                            reportItem.OrderEquipmentsNumber = string.Join(", ", equipmentText.Where(x => !string.IsNullOrEmpty(x)));
                        }
                    }

                    if (equipmentFilterApplied)
                    {
                        if (orderHasFilteredEquipment)
                        {
                            results.Add(reportItem);
                        }

                    } else
                    {
                        results.Add(reportItem);
                    }

                }
            }
            return results;
        }

        public async Task<OrderComparisonResult> CheckOrderCustomerAndRelatedChanges(OrderComparisonRequestModel requestModel)
        {
            int oldCustomerId = requestModel.OldCustomerId;
            int newCustomerId = requestModel.NewCustomerId;
            int orderId = requestModel.OrderId;

            var result = new OrderComparisonResult
            {
                IsCustomerSame = oldCustomerId == newCustomerId,
                IsCurrencySame = true,
                IsSaleTypeSame = true,
                IsSaleTypeVATSame = true
            };

            // If customers are different, we need to check currency and sale type changes
            if (!result.IsCustomerSame)
            {
                var orderObj = await _ordersRepository.GetById(orderId);
                int[] customerIds = { oldCustomerId, newCustomerId };
                var customersList = await _customersRepository.GetMultiple(x => customerIds.Contains(x.Id));

                var oldCustomer = customersList.FirstOrDefault(x => x.Id == oldCustomerId);
                var newCustomer = customersList.FirstOrDefault(x => x.Id == newCustomerId);

                // Check currency comparison
                var oldCurrencyId = orderObj.InvoiceCurrencyId ?? (oldCustomer?.CurrencyId ?? 0);
                var newCurrencyId = newCustomer?.CurrencyId ?? 0;
                result.IsCurrencySame = oldCurrencyId == newCurrencyId;

                if (!result.IsCurrencySame)
                {
                    var currencies = await _currencyListRepository.GetMultiple(x => x.Id == oldCurrencyId || x.Id == newCurrencyId);
                    result.OldCurrencyName = currencies.FirstOrDefault(x => x.Id == oldCurrencyId)?.Name ?? "";
                    result.NewCurrencyName = currencies.FirstOrDefault(x => x.Id == newCurrencyId)?.Name ?? "";
                }

                // Check sale type comparison
                if (oldCustomer != null && newCustomer != null)
                {
                    result.IsSaleTypeSame = oldCustomer.SaleTypeId == newCustomer.SaleTypeId;

                    if (!result.IsSaleTypeSame)
                    {
                        var customerSaleTypes = await _customerSaleTypesRepository.GetMultiple(x => x.Id == oldCustomer.SaleTypeId || x.Id == newCustomer.SaleTypeId);
                        result.OldSaleTypeName = customerSaleTypes.FirstOrDefault(x => x.Id == oldCustomer.SaleTypeId)?.Name ?? "";
                        result.NewSaleTypeName = customerSaleTypes.FirstOrDefault(x => x.Id == newCustomer.SaleTypeId)?.Name ?? "";
                    }

                    // Check sale type VAT comparison only if sale types are the same
                    if (result.IsSaleTypeSame && oldCustomer.SaleTypeId != null && newCustomer.SaleTypeId != null)
                    {
                        var customerSaleTypes = await _customerSaleTypesRepository.GetMultiple(x => x.Id == oldCustomer.SaleTypeId || x.Id == newCustomer.SaleTypeId);
                        var oldCustomerSaleType = customerSaleTypes.FirstOrDefault(x => x.Id == oldCustomer.SaleTypeId);
                        var newCustomerSaleType = customerSaleTypes.FirstOrDefault(x => x.Id == newCustomer.SaleTypeId);

                        if (oldCustomerSaleType != null && newCustomerSaleType != null)
                        {
                            result.IsSaleTypeVATSame = oldCustomerSaleType.DefaultVatValue == newCustomerSaleType.DefaultVatValue;

                            if (!result.IsSaleTypeVATSame)
                            {
                                result.OldSaleTypeVAT = oldCustomerSaleType.DefaultVatValue;
                                result.NewSaleTypeVAT = newCustomerSaleType.DefaultVatValue;
                            }
                        }
                        else
                        {
                            result.IsSaleTypeVATSame = false;
                        }
                    }
                    else if (!result.IsSaleTypeSame)
                    {
                        var customerSaleTypes = await _customerSaleTypesRepository.GetMultiple(x => x.Id == oldCustomer.SaleTypeId || x.Id == newCustomer.SaleTypeId);
                        var oldCustomerSaleType = customerSaleTypes.FirstOrDefault(x => x.Id == oldCustomer.SaleTypeId);
                        var newCustomerSaleType = customerSaleTypes.FirstOrDefault(x => x.Id == newCustomer.SaleTypeId);

                        result.OldSaleTypeName = oldCustomerSaleType?.Name ?? "";
                        result.NewSaleTypeName = newCustomerSaleType?.Name ?? "";

                        if (oldCustomerSaleType != null && newCustomerSaleType != null)
                        {
                            result.IsSaleTypeVATSame = oldCustomerSaleType.DefaultVatValue == newCustomerSaleType.DefaultVatValue;

                            if (!result.IsSaleTypeVATSame)
                            {
                                result.OldSaleTypeVAT = oldCustomerSaleType.DefaultVatValue;
                                result.NewSaleTypeVAT = newCustomerSaleType.DefaultVatValue;
                            }
                        }
                        else
                        {
                            // If we can't find one or both sale types, consider VAT as different
                            result.IsSaleTypeVATSame = false;
                            result.OldSaleTypeVAT = oldCustomerSaleType?.DefaultVatValue;
                            result.NewSaleTypeVAT = newCustomerSaleType?.DefaultVatValue;
                        }
                    }
                }
                else
                {
                    result.IsSaleTypeSame = false;
                    result.IsSaleTypeVATSame = false;
                }
            }

            return result;
        }

        private bool hasSubOrders(string mainOrders, int orderId)
        {
            var orderList = JsonConvert.DeserializeObject<List<int>>(mainOrders);
            return orderList.Contains(orderId);
        }

        private OrderReportResult calculateReportForOrder(OrderReportResult reportItem, DTO_OrderSimplifiedModelForOrderReport order, decimal exchangeRate,                                                                                                IEnumerable<DTO_OrderOverviewSimplifiedModelForOrderReport> orderOverviewItems,
                                                    IEnumerable<DTO_HourSimplifiedModelWithOrderAndWorkIdAndUserId> getAllHours,
                                                    IEnumerable<DTO_TripletexSupplierInvoiceSimplifiedModel> allSupplierInvoices, IEnumerable<DTO_InvoiceSimplifiedModelWithOrderAndGrandTotalAndTotalSumAndStatus> allInvoices,
                                                     IEnumerable<PackingListItem> allPackingListItems,
                                                     IEnumerable<OrderBalance> allOrderBalances,
                                                     IEnumerable<HourCostMatrix> hourCostMatrices, 
                                                     bool isFromProjectAndDontCalculateSupplierInvCost, 
                                                     OrderReportRequestModel request)
        {
            decimal materialCost = 0;
            decimal pickedmaterialCost = 0;
            decimal unInvoicedExcludingVat = 0;
            var getOrderOverviews = orderOverviewItems.Where(x => x.Order_Id == order.Id
                                                                    && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR
                                                                    && x.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_INVOICE);

            if (request.ShowOnlyRowsWithVat0)
            {
                //filter rows with vat == null || vat == 0
                getOrderOverviews = getOrderOverviews.Where(x => x.Vat == null || x.Vat == 0);
            }

            if (request.OrderItemCreatedFrom != null && request.OrderItemCreatedTo != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
            }
            else if (request.OrderItemCreatedFrom != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom);
            }
            else if (request.OrderItemCreatedTo != null)
            {
                getOrderOverviews = getOrderOverviews.Where(x => x.Created_On != null && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
            }

            //total invoiced
            var invoices = allInvoices.Where(x => x.Order_Id == order.Id && x.Status == Constants.INVOICE_STATUS_COMPLETED);

            if (request.OrderItemInvoicedFrom != null || request.OrderItemInvoicedTo != null)
            {
                if (request.OrderItemInvoicedFrom != null && request.OrderItemInvoicedTo != null)
                {
                    invoices = invoices.Where(x => x.CreatedOn != null && x.CreatedOn >= request.OrderItemInvoicedFrom && x.CreatedOn <= request.OrderItemInvoicedTo);
                }
                else if (request.OrderItemInvoicedFrom != null)
                {
                    invoices = invoices.Where(x => x.CreatedOn != null && x.CreatedOn >= request.OrderItemInvoicedFrom);
                }
                else if (request.OrderItemInvoicedTo != null)
                {
                    invoices = invoices.Where(x => x.CreatedOn != null && x.CreatedOn <= request.OrderItemInvoicedTo);
                }

                var inovicedDateFilterRecordIds = invoices.Select(x => x.Id).ToList();

               // getOrderOverviews = getOrderOverviews.Where(x => x.Invoice_Id != null && x.Invoice_Id > 0 && inovicedDateFilterRecordIds.Contains(x.Invoice_Id ?? 0));
            }

            if (getOrderOverviews != null)
            {
                foreach (var orderProduct in getOrderOverviews)
                {
                    if ((orderProduct.Parent_Row == null || orderProduct.Parent_Row == 0)
                        && (orderProduct.IsPackage == null || orderProduct.IsPackage == false)
                        && (orderProduct.Is_Parent_Row == null || orderProduct.Is_Parent_Row == false)
                        && (orderProduct.IsFixedPriceRow == null || orderProduct.IsFixedPriceRow == false)
                        )
                    {
                        materialCost = materialCost + (orderProduct.Cost ?? 0);
                    }

                    var totalPackedOrderQty = allPackingListItems
                        .Where(x => x.OrderOverviewId == orderProduct.Id)
                        .Sum(x => x.PackedQty);

                    if ((orderProduct.Parent_Row == null || orderProduct.Parent_Row == 0)
                        && (orderProduct.IsPackage == null || orderProduct.IsPackage == false)
                        && (orderProduct.Is_Parent_Row == null || orderProduct.Is_Parent_Row == false)
                        && (orderProduct.IsFixedPriceRow == null || orderProduct.IsFixedPriceRow == false)
                        && (totalPackedOrderQty >= 1))
                    {
                        var totalPackedOrder = allPackingListItems.Where(x => x.OrderOverviewId == orderProduct.Id).ToList();
                        foreach (var packedOrder in totalPackedOrder)
                        {
                            pickedmaterialCost = pickedmaterialCost + ((orderProduct.Net_Price * packedOrder.PackedQty) ?? 0);
                        }
                    }

                    decimal uninvoicedCost = 0;
                    if ((orderProduct.Invoice_Id == null && orderProduct.Invoice_Item_Id == null)
                        && (orderProduct.Parent_Row == null || orderProduct.Parent_Row == 0)
                        && (orderProduct.IsPackage == null || orderProduct.IsPackage == false)
                        && (orderProduct.Is_Parent_Row == null || orderProduct.Is_Parent_Row == false)
                        && (orderProduct.IsFixedPriceRow == null || orderProduct.IsFixedPriceRow == false)
                        )
                    {
                        uninvoicedCost = orderProduct.Cost ?? 0;

                        //do more condition for calculating invoice sum
                        if((orderProduct.Invoice_Id == null || orderProduct.Invoice_Id == 0)
                                                    && orderProduct.Is_Excluded != true
                                                    && orderProduct.Is_Excluded_From_Invoice != true
                                                    && (orderProduct.PackageId == null || orderProduct.PackageId == 0)
                                                    && (orderProduct.MainPackageId == null || orderProduct.MainPackageId == 0)
                                                    && (orderProduct.Parent_Row == null || orderProduct.Parent_Row == 0))
                        {
                            unInvoicedExcludingVat = unInvoicedExcludingVat + orderProduct.Sum_Ex_Vat ?? 0;
                        }
                    }
                    reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }


            reportItem.MaterialCost = materialCost;
            reportItem.PickedMaterialCost = pickedmaterialCost;
            // Get Total Hours Involved On An Order
            reportItem.TotalHours = 0;

            List<int> overviewHoursIds = new List<int>();
            var getOverviewOrderHours = orderOverviewItems.Where(x => x.Order_Id == order.Id && x.Entry_Type == Constants.ORDER_OVERVIEW_ENTRY_TYPE_HOUR);



            if (request.OrderItemCreatedFrom != null && request.OrderItemCreatedTo != null)
            {
                getOverviewOrderHours = getOverviewOrderHours.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
            }
            else if (request.OrderItemCreatedFrom != null)
            {
                getOverviewOrderHours = getOverviewOrderHours.Where(x => x.Created_On != null && x.Created_On.Value.Date >= request.OrderItemCreatedFrom);
            }
            else if (request.OrderItemCreatedTo != null)
            {
                getOverviewOrderHours = getOverviewOrderHours.Where(x => x.Created_On != null && x.Created_On.Value.Date <= request.OrderItemCreatedTo);
            }

            if (getOverviewOrderHours != null)
            {
                foreach (var hour in getOverviewOrderHours)
                {
                    overviewHoursIds.Add(hour.Entry_Id);
                    reportItem.TotalHours += hour.Qty ?? 0;
                    reportItem.HoursCost += hour.Cost ?? 0;
                    decimal uninvoicedCost = 0;
                    if (hour.Invoice_Id == null && hour.Invoice_Item_Id == null)
                    {
                        uninvoicedCost = hour.Cost ?? 0;

                        if ((hour.Invoice_Id == null || hour.Invoice_Id == 0)
                                                   && hour.Is_Excluded != true
                                                   && hour.Is_Excluded_From_Invoice != true
                                                   && (hour.PackageId == null || hour.PackageId == 0)
                                                   && (hour.MainPackageId == null || hour.MainPackageId == 0)
                                                   && (hour.Parent_Row == null || hour.Parent_Row == 0))
                        {
                            unInvoicedExcludingVat = unInvoicedExcludingVat + hour.Sum_Ex_Vat ?? 0;
                        }
                    }
                    reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }


            var getOrderHours = getAllHours.Where(x => x.Order_Id != null && x.Order_Id == order.Id && !overviewHoursIds.Contains(x.Id));

            if (request.OrderItemCreatedFrom != null && request.OrderItemCreatedTo != null)
            {
                getOrderHours = getOrderHours.Where(x => x.Start_Date != null && x.Start_Date.Value.Date >= request.OrderItemCreatedFrom && x.Start_Date.Value.Date <= request.OrderItemCreatedTo);
            }
            else if (request.OrderItemCreatedFrom != null)
            {
                getOrderHours = getOrderHours.Where(x => x.Start_Date != null && x.Start_Date.Value.Date >= request.OrderItemCreatedFrom);
            }
            else if (request.OrderItemCreatedTo != null)
            {
                getOrderHours = getOrderHours.Where(x => x.Start_Date != null && x.Start_Date.Value.Date <= request.OrderItemCreatedTo);
            }

            if (getOrderHours != null)
            {
                foreach (var hour in getOrderHours)
                {
                    var getHours = hour.To_Invoice ?? 0;
                    reportItem.TotalHours += getHours;

                    decimal workTypeCost = 0;
                    var hourCostMartix = hourCostMatrices.FirstOrDefault(x => x.UserId == hour.User_Id && x.WorktypeId == hour.Work_Id);
                    if (hourCostMartix != null)
                    {
                        workTypeCost = hourCostMartix.CostPrice ?? 0;
                    }

                    reportItem.HoursCost += getHours * workTypeCost;

                    //decimal uninvoicedCost = getHours * workTypeCost;
                    //reportItem.Total_Uninvoiced_Cost = reportItem.Total_Uninvoiced_Cost + uninvoicedCost;
                }
            }

            //calcualte from supplier invoice
            decimal sumOfSupplierInvoices = 0;
            decimal sumOfUnImportedSupplierInvoices = 0;
            if (!isFromProjectAndDontCalculateSupplierInvCost)
            {
                var supplierInvoices = allSupplierInvoices.Where(x => x.OrderId != null && x.OrderId == order.Id);
                if (supplierInvoices != null && supplierInvoices.Any())
                {

                    if (request.StartDate != null || request.EndDate != null)
                    {
                        IEnumerable<DTO_TripletexSupplierInvoiceSimplifiedModel> filteredSupplierInvoices = Enumerable.Empty<DTO_TripletexSupplierInvoiceSimplifiedModel>();
                        foreach (var supplier in supplierInvoices)
                        {
                            if (!string.IsNullOrEmpty(supplier.InvoiceDate))
                            {
                                var supplierInvoiceDate = CommonHelper.ParseStringToDate(supplier.InvoiceDate, "yyyy-MM-dd");
                                if (supplierInvoiceDate != null)
                                {
                                    bool dateFilterSatisfied = false;
                                    if ((request.StartDate != null && request.EndDate != null && supplierInvoiceDate >= request.StartDate && supplierInvoiceDate <= request.EndDate)
                                           || (request.StartDate != null && supplierInvoiceDate >= request.StartDate)
                                           || (request.EndDate != null && supplierInvoiceDate <= request.EndDate))
                                    {
                                        dateFilterSatisfied = true;
                                    }
                                    if (dateFilterSatisfied)
                                    {
                                        filteredSupplierInvoices = filteredSupplierInvoices.Append(supplier);
                                    }
                                }
                            }
                        }

                        supplierInvoices = filteredSupplierInvoices;
                    }

                    // var supplierInvoiceIds = supplierInvoices.Select(x => x.SupplierInvoiceId).ToList();
                    var importedSupplierInvoices = supplierInvoices.Where(x => x.IsImported);

                    sumOfSupplierInvoices = importedSupplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (decimal)x.AmountExVatFromERP * -1);

                    var unImportedSupplierInvoices = supplierInvoices.Where(x => x.IsImported == false);
                    sumOfUnImportedSupplierInvoices = unImportedSupplierInvoices.Where(x => x.AmountExVatFromERP != null).Sum(x => (decimal)x.AmountExVatFromERP * -1);
                    // orderOverviewItems.Where(x => x.Supplier_InvoiceId != null && x.Supplier_InvoiceId != 0 && supplierInvoiceIds.Contains((int)x.Supplier_InvoiceId) && x.Cost != null).Sum(x => (decimal)x.Cost);
                }
            }


            decimal orderBalanceCost = 0;
            decimal orderBalanceSale = 0;

            var orderBalances = allOrderBalances.Where(x => x.OrderId == order.Id);
            if (request.StartDate != null && request.EndDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= request.StartDate && x.Date <= request.EndDate);
            }
            else if (request.StartDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date >= request.StartDate);
            }
            else if (request.EndDate != null)
            {
                orderBalances = orderBalances.Where(x => x.Date != null && x.Date <= request.EndDate);
            }

            if (orderBalances != null && orderBalances.Any())
            {
                orderBalanceCost = orderBalances.Sum(x => x.Cost ?? 0);
                orderBalanceSale = orderBalances.Sum(x => x.Sale ?? 0);
            }

            reportItem.Total_Cost = materialCost + reportItem.HoursCost + orderBalanceCost;

            var actualCostFromSupplierInvoiceAndHours = sumOfSupplierInvoices + (decimal)reportItem.HoursCost;
            actualCostFromSupplierInvoiceAndHours = actualCostFromSupplierInvoiceAndHours + orderBalanceCost;
            reportItem.TotalCostOnlySupplierInvoiceAndHours = actualCostFromSupplierInvoiceAndHours;

            reportItem.CostOfUnImportedSupplierInvoices = sumOfUnImportedSupplierInvoices;

            foreach (var invoice in invoices)
            {
                reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + (invoice.Total_Sum.GetValueOrDefault());
                reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + (invoice.Grand_Total.GetValueOrDefault());
            }
            reportItem.Invoiced_Excl_Vat = reportItem.Invoiced_Excl_Vat + orderBalanceSale;
            reportItem.Invoiced_Incl_Vat = reportItem.Invoiced_Incl_Vat + orderBalanceSale;

            reportItem.Total_Db = reportItem.Invoiced_Excl_Vat - reportItem.Total_Cost;
            reportItem.UnInvoiced_Excl_Vat = unInvoicedExcludingVat;
            reportItem.KickBack = orderOverviewItems.Where(x => x.Order_Id == order.Id).Sum(x => (x.KickBack ?? 0));

            reportItem.Earning = reportItem.Invoiced_Excl_Vat - reportItem.Total_Cost;

            //
            reportItem.Total_Cost_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, reportItem.Total_Cost);

            reportItem.Invoiced_Excl_Vat_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, reportItem.Invoiced_Excl_Vat);

            reportItem.Earning_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, reportItem.Earning);

            reportItem.Invoiced_Incl_Vat_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, reportItem.Invoiced_Incl_Vat);

            reportItem.UnInvoiced_Excl_Vat_Nok = CommonHelper.GetNOKPriceWithExchangeRate(exchangeRate, reportItem.UnInvoiced_Excl_Vat);


            return reportItem;
        }

        public async Task<string> GenerateReportExcel(string reportName, List<OrderReportResult> records, List<string> columns)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);
            var translations = await _translationRepo.GetAll();

            var orderStatusList = await GetOrderStatusWithTranslationText();

            var lang = _authServices.GetSystemLang();
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "projectnumber":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.project", lang, translations);
                                break;
                            case "number":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.order", lang, translations);
                                break;
                            case "department_name":
                                title = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);
                                break;
                            case "fieldofexpertise_name":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.fieldOfExpertise", lang, translations);
                                break;
                            case "customer_name":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                                break;
                            case "customer_email":
                                title = TranslationHelper.GetTextByTranslationKey("message.customer.customerEmail", lang, translations);
                                break;
                            case "customer_phone":
                                title = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                                break;
                            case "departmentname":
                                title = TranslationHelper.GetTextByTranslationKey("message.user.department", lang, translations);
                                break;
                            case "buildingname":
                                title = TranslationHelper.GetTextByTranslationKey("message.facilities.address", lang, translations);
                                break;
                            case "startdate":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.startDate", lang, translations);
                                break;
                            case "status":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                                break;
                            case "ordertypename":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                                break;
                            case "orderequipmentsnumber":
                                title = TranslationHelper.GetTextByTranslationKey("message.layout.equipments", lang, translations);
                                break;
                            case "totalhours":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.hoursLogged", lang, translations);
                                break;
                            case "hourscost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.hoursCost", lang, translations);
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.actualCostOnlySupplierInvAndHours", lang, translations);
                                break;
                            case "costofunimportedsupplierinvoices":
                                title = TranslationHelper.GetTextByTranslationKey("message.reports.costOfUnImportedSupplierInvoices", lang, translations);
                                break;
                            case "materialcost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.materialCost", lang, translations);
                                break;
                            case "pickedmaterialcost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.pickedMaterialCost", lang, translations);
                            break;
                            case "total_cost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalCost", lang, translations);
                                break;
                            case "total_uninvoiced_cost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalUnInv", lang, translations);
                                break;
                            case "invoiced_excl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValExVat", lang, translations);
                                break;
                            case "earning":
                                title = TranslationHelper.GetTextByTranslationKey("message.invoice.earning", lang, translations);
                                break;
                            case "invoiced_incl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValIncVat", lang, translations);
                                break;
                            case "uninvoiced_excl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalUninvoicedPrice", lang, translations);
                                break;
                            case "kickback":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.kickback", lang, translations);
                                break;
                            case "total_db":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalDB", lang, translations);
                                break;
                            case "currency":
                                title = TranslationHelper.GetTextByTranslationKey("message.product.currency", lang, translations);
                                break;
                            case "createdbyinitial":
                                title = TranslationHelper.GetTextByTranslationKey("message.unimicro.createdBy", lang, translations);
                                break;
                            case "responsiblename":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.responsible", lang, translations);
                                break;
                            case "total_cost_nok":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalCost", lang, translations) + " (NOK)";
                                break;
                            case "earning_nok":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.earning", lang, translations) + " (NOK)";
                                break;
                            case "invoiced_excl_vat_nok":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValExVat", lang, translations) + " (NOK)";
                                break;
                            case "invoiced_incl_vat_nok":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValIncVat", lang, translations) + " (NOK)";
                                break;
                            case "uninvoiced_excl_vat_nok":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalUninvoicedPrice", lang, translations) + " (NOK)";
                                break;
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                        excelColumnIndex++;
                    }
                }
                foreach (var item in records)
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
                                case "projectnumber":
                                    value = item.ProjectNumber;
                                    break;
                                case "number":
                                    value = item.Number;
                                    break;
                                case "customer_name":
                                    value = item.Customer_Name;
                                    break;
                                case "customer_email":
                                    value = item.Customer_Email;
                                    break;
                                case "customer_phone":
                                    value = item.Customer_Phone;
                                    break;
                                case "department_name":
                                    value = item.Department_Name;
                                    break;
                                case "fieldofexpertise_name":
                                    value = item.FieldofExpertise_Name;
                                    break;
                                case "departmentname":
                                    value = item.DepartmentName;
                                    break;
                                case "buildingname":
                                    value = item.BuildingName;
                                    break;
                                case "startdate":
                                    value = item.StartDate != null ? Convert.ToDateTime(item.StartDate).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "status":
                                    value = CommonHelper.GetOrderStatus(item.Status ?? 0, orderStatusList);
                                    break;
                                case "ordertypename":
                                    value = item.OrderTypeName;
                                    break;
                                case "orderequipmentsnumber":
                                    value = item.OrderEquipmentsNumber;
                                    break;
                                case "totalhours":
                                    {
                                        var totalHours = Math.Round(item.TotalHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalHours != 0)
                                        {
                                            value = totalHours;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "hourscost":
                                    {
                                        var hourcost = Math.Round(item.HoursCost, 2, MidpointRounding.AwayFromZero);
                                        if (hourcost != 0)
                                        {
                                            value = hourcost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                                        }
                                    }
                                    break;
                                case "materialcost":
                                    {
                                        var materialcost = Math.Round(item.MaterialCost, 2, MidpointRounding.AwayFromZero);
                                        if (materialcost != 0)
                                        {
                                            value = materialcost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "pickedmaterialcost":
                                    {
                                        var pickedmaterialcost = Math.Round(item.PickedMaterialCost, 2, MidpointRounding.AwayFromZero);
                                        if (pickedmaterialcost != 0)
                                        {
                                            value = pickedmaterialcost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_excl_vat":
                                    {
                                        var exclVat = Math.Round(item.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (exclVat != 0)
                                        {
                                            value = exclVat;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "invoiced_incl_vat":
                                    {
                                        var inclVat = Math.Round(item.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (inclVat != 0)
                                        {
                                            value = inclVat;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_uninvoiced_cost":
                                    {
                                        var totalUninvoicedCost = Math.Round(item.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedCost != 0)
                                        {
                                            value = totalUninvoicedCost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_cost":
                                    {
                                        var totalCost = Math.Round(item.Total_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalCost != 0)
                                        {
                                            value = totalCost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "earning":
                                    {
                                        var earning = Math.Round((item.Invoiced_Excl_Vat - item.Total_Cost), 2, MidpointRounding.AwayFromZero);
                                        if (earning != 0)
                                        {
                                            value = earning;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "totalcostonlysupplierinvoiceandhours":
                                    {
                                        var totalcostonlysupplierinvoiceandhours = Math.Round(item.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalcostonlysupplierinvoiceandhours != 0)
                                        {
                                            value = totalcostonlysupplierinvoiceandhours;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "costofunimportedsupplierinvoices":
                                    {
                                        var costofunimportedsupplierinvoices = Math.Round(item.CostOfUnImportedSupplierInvoices, 2, MidpointRounding.AwayFromZero);
                                        if (costofunimportedsupplierinvoices != 0)
                                        {
                                            value = costofunimportedsupplierinvoices;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "uninvoiced_excl_vat":
                                    {
                                        var totalUninvoicedPrice = Math.Round(item.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedPrice != 0)
                                        {
                                            value = totalUninvoicedPrice;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "kickback":
                                    {
                                        var totalKickback = Math.Round(item.KickBack, 2, MidpointRounding.AwayFromZero);
                                        if (totalKickback != 0)
                                        {
                                            value = totalKickback;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "total_db":
                                    {
                                        var total_db = Math.Round(item.Total_Db, 2, MidpointRounding.AwayFromZero);

                                        if (total_db != 0)
                                        {
                                            value = total_db;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "currency":
                                    value = item.Currency;
                                    break;
                                case "createdbyinitial":
                                    value = item.CreatedByInitial;
                                    break;
                                case "responsiblename":
                                    value = item.ResponsibleName;
                                    break;
                                case "total_cost_nok":
                                    {
                                        var total_cost_nok = Math.Round(item.Total_Cost_Nok, 2, MidpointRounding.AwayFromZero);

                                        if (total_cost_nok != 0)
                                        {
                                            value = total_cost_nok;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "earning_nok":
                                    {
                                        var earning_nok = Math.Round(item.Earning_Nok, 2, MidpointRounding.AwayFromZero);

                                        if (earning_nok != 0)
                                        {
                                            value = earning_nok;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_excl_vat_nok":
                                    {
                                        var invoiced_excl_vat_nok = Math.Round(item.Invoiced_Excl_Vat_Nok, 2, MidpointRounding.AwayFromZero);

                                        if (invoiced_excl_vat_nok != 0)
                                        {
                                            value = invoiced_excl_vat_nok;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_incl_vat_nok":
                                    {
                                        var invoiced_incl_vat_nok = Math.Round(item.Invoiced_Incl_Vat_Nok, 2, MidpointRounding.AwayFromZero);

                                        if (invoiced_incl_vat_nok != 0)
                                        {
                                            value = invoiced_incl_vat_nok;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "uninvoiced_excl_vat_nok":
                                    {
                                        var uninvoiced_excl_vat_nok = Math.Round(item.UnInvoiced_Excl_Vat_Nok, 2, MidpointRounding.AwayFromZero);

                                        if (uninvoiced_excl_vat_nok != 0)
                                        {
                                            value = uninvoiced_excl_vat_nok;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                            }

                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }
                }

                row++;
                row++;
                excelColumnIndex = 0;
                var recordsList = records.ToList();
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        decimal value = 0;
                        switch (columns[i])
                        {
                            case "number":
                                break;
                            case "customer_name":
                                break;
                            case "startdate":
                                break;
                            case "status":
                                break;
                            case "totalhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "hourscost":
                                value = recordsList.Sum(x => Math.Round(x.HoursCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "materialcost":
                                value = recordsList.Sum(x => Math.Round(x.MaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "pickedmaterialcost":
                                value = recordsList.Sum(x => Math.Round(x.PickedMaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_incl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_uninvoiced_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "earning":
                                value = recordsList.Sum(x => Math.Round((x.Invoiced_Excl_Vat - x.Total_Cost), 2, MidpointRounding.AwayFromZero));
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "costofunimportedsupplierinvoices":
                                value = recordsList.Sum(x => Math.Round(x.CostOfUnImportedSupplierInvoices, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "uninvoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "kickback":
                                value = recordsList.Sum(x => Math.Round(x.KickBack, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_db":
                                value = recordsList.Sum(x => Math.Round(x.Total_Db, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "currency":
                                break;
                            case "createdbyinitial":
                                break;
                            case "responsiblename":
                                break;
                            case "total_cost_nok":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost_Nok, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "earning_nok":
                                value = recordsList.Sum(x => Math.Round(x.Earning_Nok, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_excl_vat_nok":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat_Nok, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_incl_vat_nok":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat_Nok, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "uninvoiced_excl_vat_nok":
                                value = recordsList.Sum(x => Math.Round(x.UnInvoiced_Excl_Vat_Nok, 2, MidpointRounding.AwayFromZero));
                                break;
                        }

                        Color colFromHex = ColorTranslator.FromHtml("#ffbac0");
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                        excelColumnIndex++;
                    }
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save();
            }
            return filePath;
        }

        public async Task<string> GenerateProjectReportExcel(string reportName, List<OrderReportResult> records, List<string> columns)
        {
            var projectStatus = await _projectStatusRepo.GetAllWithProjection<DTO_ProjectStatusListSimplifiedModel>();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//

            var translations = await _translationRepo.GetAll();
            var lang = _authServices.GetSystemLang();

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                row++;

                int excelColumnIndex = 0;
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        string title = string.Empty;
                        switch (columns[i])
                        {
                            case "number":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.number", lang, translations);
                                break;
                            case "customer_name":
                                title = TranslationHelper.GetTextByTranslationKey("message.customer.name", lang, translations);
                                break;
                            case "startdate":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.startDate", lang, translations);
                                break;
                            case "status":
                                title = TranslationHelper.GetTextByTranslationKey("message.common.status", lang, translations);
                                break;
                            case "totalhours":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.hoursLogged", lang, translations);
                                break;
                            case "hourscost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.hoursCost", lang, translations);
                                break;
                            case "materialcost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.materialCost", lang, translations);
                                break;
                            case "invoiced_excl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValExVat", lang, translations);
                                break;
                            case "earning":
                                title = TranslationHelper.GetTextByTranslationKey("message.invoice.earning", lang, translations);
                                break;
                            case "invoiced_incl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.invoicedValIncVat", lang, translations);
                                break;
                            case "total_uninvoiced_cost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalUnInv", lang, translations);
                                break;
                            case "total_cost":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalCost", lang, translations);
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.actualCostOnlySupplierInvAndHours", lang, translations);
                                break;
                            case "uninvoiced_excl_vat":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalUninvoicedPrice", lang, translations);
                                break;
                            case "total_db":
                                title = TranslationHelper.GetTextByTranslationKey("message.order.totalDB", lang, translations);
                                break;
                            case "createdbyinitial":
                                title = TranslationHelper.GetTextByTranslationKey("message.unimicro.createdBy", lang, translations);
                                break;
                        }

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = title;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Font.Bold = true;

                        excelColumnIndex++;
                    }
                }

                foreach (var item in records)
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
                                case "number":
                                    value = item.Number;
                                    break;
                                case "customer_name":
                                    value = item.Customer_Name;
                                    break;
                                case "startdate":
                                    value = item.StartDate != null ? Convert.ToDateTime(item.StartDate).ToString("dd.MM.yyyy") : string.Empty;
                                    break;
                                case "status":
                                    value = getProjectStatus(projectStatus.ToList(), item.Status ?? 0);
                                    break;
                                case "totalhours":
                                    {
                                        var totalHours = Math.Round(item.TotalHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalHours != 0)
                                        {
                                            value = totalHours;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "hourscost":
                                    {
                                        var hourcost = Math.Round(item.HoursCost, 2, MidpointRounding.AwayFromZero);
                                        if (hourcost != 0)
                                        {
                                            value = hourcost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";

                                        }
                                    }
                                    break;
                                case "materialcost":
                                    {
                                        var materialcost = Math.Round(item.MaterialCost, 2, MidpointRounding.AwayFromZero);
                                        if (materialcost != 0)
                                        {
                                            value = materialcost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "invoiced_excl_vat":
                                    {
                                        var exclVat = Math.Round(item.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (exclVat != 0)
                                        {
                                            value = exclVat;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "invoiced_incl_vat":
                                    {
                                        var inclVat = Math.Round(item.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (inclVat != 0)
                                        {
                                            value = inclVat;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_uninvoiced_cost":
                                    {
                                        var totalUninvoicedCost = Math.Round(item.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedCost != 0)
                                        {
                                            value = totalUninvoicedCost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "total_cost":
                                    {
                                        var totalCost = Math.Round(item.Total_Cost, 2, MidpointRounding.AwayFromZero);
                                        if (totalCost != 0)
                                        {
                                            value = totalCost;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "earning":
                                    {
                                        var earning = Math.Round((item.Invoiced_Excl_Vat - item.Total_Cost), 2, MidpointRounding.AwayFromZero);
                                        if (earning != 0)
                                        {
                                            value = earning;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "totalcostonlysupplierinvoiceandhours":
                                    {
                                        var totalcostonlysupplierinvoiceandhours = Math.Round(item.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero);
                                        if (totalcostonlysupplierinvoiceandhours != 0)
                                        {
                                            value = totalcostonlysupplierinvoiceandhours;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "uninvoiced_excl_vat":
                                    {
                                        var totalUninvoicedPrice = Math.Round(item.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero);
                                        if (totalUninvoicedPrice != 0)
                                        {
                                            value = totalUninvoicedPrice;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }

                                    }
                                    break;
                                case "total_db":
                                    {
                                        var total_db = Math.Round(item.Total_Db, 2, MidpointRounding.AwayFromZero);

                                        if (total_db != 0)
                                        {
                                            value = total_db;
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                                        }
                                    }
                                    break;
                                case "createdbyinitial":
                                    value = item.CreatedByInitial;
                                    break;
                            }

                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            excelColumnIndex++;
                        }
                    }
                }

                row++;
                row++;
                excelColumnIndex = 0;
                var recordsList = records.ToList();
                for (int i = 0; i < columns.Count; i++)
                {
                    if (columns.Contains(columns[i]))
                    {
                        decimal value = 0;
                        switch (columns[i])
                        {
                            case "number":
                                break;
                            case "customer_name":
                                break;
                            case "startdate":
                                break;
                            case "status":
                                break;
                            case "totalhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "hourscost":
                                value = recordsList.Sum(x => Math.Round(x.HoursCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "materialcost":
                                value = recordsList.Sum(x => Math.Round(x.MaterialCost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "invoiced_incl_vat":
                                value = recordsList.Sum(x => Math.Round(x.Invoiced_Incl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_uninvoiced_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Uninvoiced_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_cost":
                                value = recordsList.Sum(x => Math.Round(x.Total_Cost, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "earning":
                                value = recordsList.Sum(x => Math.Round((x.Invoiced_Excl_Vat - x.Total_Cost), 2, MidpointRounding.AwayFromZero));
                                break;
                            case "totalcostonlysupplierinvoiceandhours":
                                value = recordsList.Sum(x => Math.Round(x.TotalCostOnlySupplierInvoiceAndHours, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "uninvoiced_excl_vat":
                                value = recordsList.Sum(x => Math.Round(x.UnInvoiced_Excl_Vat, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "total_db":
                                value = recordsList.Sum(x => Math.Round(x.Total_Db, 2, MidpointRounding.AwayFromZero));
                                break;
                            case "createdbyinitial":
                                break;
                        }

                        Color colFromHex = ColorTranslator.FromHtml("#ffbac0");
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.PatternType = ExcelFillStyle.Solid;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Fill.BackgroundColor.SetColor(colFromHex);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[excelColumnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }

                        excelColumnIndex++;
                    }
                }

                for (int i = 1; i <= columns.Count; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save();
            }
            return filePath;
        }

        private string getProjectStatus(List<DTO_ProjectStatusListSimplifiedModel> status, int state)
        {
            string stateText = "";
            if (state <= 0)
            {
                return string.Empty;
            }

            if (state == 1)
            {
                stateText = "Venter på tildeling";
            }
            else if (state == 2)
            {
                stateText = "I gang";
            }
            else if (state == 3)
            {
                stateText = "Ferdig";
            }
            else if (state == 4)
            {
                stateText = "Kontrollert";
            }
            else if (state == 5)
            {
                stateText = "Fakturert";
            }
            else
            {
                var statusObj = status.FirstOrDefault(x => x.Status == state);
                if (statusObj != null)
                {
                    stateText = statusObj.Name;
                }
            }
            return stateText;
        }

        public async Task<string> ExportOrdersAsXlsx(IEnumerable<OrderPaginationModel> orders, string lang)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Orders_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            var translations = await _translationRepo.GetAll();
            var orderStatusList = await GetOrderStatusWithTranslationText();

            var visibleColumns = new List<string>();
            var checklistColumnPreference = await _listConfigurationRepository.GetSingle(x => x.Module == "order_list");
            if (checklistColumnPreference != null && !string.IsNullOrEmpty(checklistColumnPreference.VisibleColumns))
            {
                try
                {
                    visibleColumns = JsonConvert.DeserializeObject<List<string>>(checklistColumnPreference.VisibleColumns);
                } 
                catch
                {
                    visibleColumns = new List<string>();
                }
            }

            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Orders");

                int row = 0;
                int columnIndex = 0;
                
                //Headers
                row++;
                
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.CustomerId);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;


                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerEmail", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.phone", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.orderNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.orderName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.description", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.formattedDescription", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.tasksPerformed", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.formattedTasksPerformed", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.date", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.endDate", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Status);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Category_Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Type_Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Responsible_Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.ProjectLead_Id);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = nameof(Order.Payment_Term);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Contact Person";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.progress", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.sumeksMva", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.priceIncVat", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "DG";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.currency", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.totalExVatNok", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.totalInclVatNok", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (visibleColumns.Contains("equipment_serial_number"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.equipmentSNo", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (visibleColumns.Contains("equipment_model_name"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.equipmentModel", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (visibleColumns.Contains("equipment_fabricate_name"))
                {
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.equipmentFabricate", lang, translations);
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.totalCost", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.totalCostNok", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                int totalColumns = columnIndex;


                foreach (var order in orders)
                {
                    row++;
                    columnIndex = 0;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Id;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.CustomerId;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.CustomerName;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.CustomerEmail;
                    columnIndex++;

                    var customerPhone = string.Empty;
                    if (!string.IsNullOrEmpty(order.CustomerPhone))
                    {
                        customerPhone = $"{(!string.IsNullOrEmpty(order.CustomerPhone_Dialcode) ? order.CustomerPhone_Dialcode : Constants.DEFAULT_PHONE_DIAL_CODE)} {order.CustomerPhone}";
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = customerPhone;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Number;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Name;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Description;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.StripHtmlTags(order.Description);
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Tasks_Performed;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = CommonHelper.StripHtmlTags(order.Tasks_Performed);
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.StartDate != null ? order.StartDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.EndDate != null ? order.EndDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                    columnIndex++;

                    var statusName = string.Empty;
                    if (order.Status != null && order.Status > 0)
                    {
                        var statusObj = orderStatusList.FirstOrDefault(x => x.Status == order.Status);
                        if (statusObj != null)
                        {
                            statusName = statusObj.Name;
                        }
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = statusName;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Category_Id;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Type_Id;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Responsible_Id;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.ProjectLead_Id;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Payment_Term;
                    columnIndex++;

                    var contactNameProps = new List<string>() { order.Contact_FirstName, order.Contact_LastName }.Where(x => !string.IsNullOrEmpty(x));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = string.Join(" ", contactNameProps);
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Progress;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_Ex_Vat;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_Incl_Vat;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_DG;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Currency;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_ExVAT_NOK;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_InclVAT_NOK;
                    columnIndex++;


                    if (visibleColumns.Contains("equipment_serial_number"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.EquipmentSerialNumber ?? string.Empty;
                        columnIndex++;
                    }

                    if (visibleColumns.Contains("equipment_model_name"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Equipment_Model_Name ?? string.Empty;
                        columnIndex++;
                    }

                    if (visibleColumns.Contains("equipment_fabricate_name"))
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Equipment_Fabricate_Name ?? string.Empty;
                        columnIndex++;
                    }

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_Cost;
                    columnIndex++;

                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = order.Total_Cost_NOK;
                    columnIndex++;

                }

                for (int i = 1; i <= totalColumns; i++)
                {
                    worksheet.Column(i).Width = 20;
                }

                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        public async Task ImportOrders(string filePath, int userId)
        {
            var orders = await extractValuesFromXlsx(filePath);
            if (orders != null && orders.Count > 0)
            {
                await importOrders(orders, userId);
            }
            else
            {
                throw new Exception("No records found for importing!");
            }
        }

        public async Task importOrders(List<Order> orders, int userId)
        {
            var orderList = await _ordersRepository.GetAll();
            var allOrders = orderList.ToList();

            var allOrdersNumbers = _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>().Result.ToList();

            var allCustomers = await _customersRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCurrencyId>();
            var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            var domain = _authServices.GetDomain();

            var orderIds = new List<int>();

            foreach (var order in orders)
            {
                var existingObj = allOrders.FirstOrDefault(x => x.Id == order.Id);
                
                if (existingObj == null)
                {

                    //TODO: This logic has been fixed on quick request, so we need to update this logic soon
                    if (order.Number > 0)
                    {
                        var orderObjOnOrderNumber = allOrders.FirstOrDefault(x => x.Number == order.Number);
                        if (orderObjOnOrderNumber != null && orderObjOnOrderNumber.Id > 0)
                        {
                            existingObj = allOrders.FirstOrDefault(x => x.Id == orderObjOnOrderNumber.Id);
                        }
                    }


                    if (existingObj == null)
                    {
                        existingObj = order;
                        existingObj.Id = 0;
                    }

                }

                var customerObj = allCustomers.FirstOrDefault(x => x.Id == order.CustomerId);

                if (existingObj.Id == 0)
                {
                    existingObj.Number = order.Number;
                    if (existingObj.Number == null || existingObj.Number == 0)
                    {
                        existingObj.Number = OrderHelper.GetNextOrderNumber(allOrdersNumbers, domain, systemConfig);
                    }
                }

                //
                existingObj.Name = order.Name;
                existingObj.CustomerEmail = order.CustomerEmail;
                existingObj.CustomerPhone = order.CustomerPhone;
                existingObj.CustomerPhone_Dialcode = order.CustomerPhone_Dialcode;
                existingObj.CustomerId = order.CustomerId;
                existingObj.Description = order.Description;
                existingObj.Tasks_Performed = order.Tasks_Performed;
                existingObj.StartDate = order.StartDate;
                existingObj.EndDate = order.EndDate;
                existingObj.Category_Id = order.Category_Id;
                existingObj.Type_Id = order.Type_Id;
                existingObj.Responsible_Id = order.Responsible_Id;
                existingObj.ProjectLead_Id = order.ProjectLead_Id;
                existingObj.Payment_Term = order.Payment_Term;
                existingObj.Status = order.Status;
                existingObj.Contact_Id = order.Contact_Id;

                if (existingObj.Status == null || existingObj.Status == 0)
                {
                    existingObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                }

                if (defaultCategory != null && (existingObj.Category_Id == null || existingObj.Category_Id == 0))
                {
                    existingObj.Category_Id = defaultCategory.Id;
                }

                if (defaultType != null && (existingObj.Type_Id == null || existingObj.Type_Id == 0))
                {
                    existingObj.Type_Id = defaultType.Id;
                }

                if (existingObj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                {
                    if ((existingObj.Responsible_Id != null && existingObj.Responsible_Id != 0) || !string.IsNullOrEmpty(existingObj.Participant))
                    {
                        existingObj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }
                else
                {
                    if ((existingObj.Status == null || existingObj.Status == 0) 
                        && (existingObj.Responsible_Id == null || existingObj.Responsible_Id == 0) 
                        && string.IsNullOrEmpty(existingObj.Participant))
                    {
                        existingObj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                    }
                }

                
                if (existingObj.Responsible_Id != null && existingObj.Responsible_Id != 0)
                {
                    OrderStateModel orderStateModel = new OrderStateModel();
                    if (!string.IsNullOrEmpty(existingObj.Responsible_Status))
                    {
                        try
                        {
                            orderStateModel = JsonConvert.DeserializeObject<OrderStateModel>(existingObj.Responsible_Status);
                        }
                        catch (Exception ex)
                        {
                            orderStateModel = new OrderStateModel();
                        }
                    }
                    if (orderStateModel == null)
                    {
                        orderStateModel = new OrderStateModel();
                    }
                    orderStateModel.userid = order.Responsible_Id ?? 0;
                    
                    if (orderStateModel.state == 0)
                    {
                        orderStateModel.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                    existingObj.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                } else
                {
                    existingObj.Responsible_Status = null;
                }



                if (existingObj.Id == 0)
                {
                    if (customerObj != null && customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                    {
                        existingObj.InvoiceCurrencyId = customerObj.CurrencyId;
                    }
                    else
                    {
                        var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                        var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                        if (nokCurrency == null) nokCurrency = new CurrencyList();
                        existingObj.InvoiceCurrencyId = nokCurrency.Id;
                    }
                    existingObj.Created_By = userId;
                    existingObj.Created_On = DateTime.Now;
                    existingObj.Updated_By = userId;
                    existingObj.Updated_On = DateTime.Now;

                    // Set PriceFromByCustomerId based on customer hierarchy
                    // If InvoiceTo is set and different from customer, use InvoiceTo for pricing
                    // Otherwise use the main customer
                    if (existingObj.InvoiceTo > 0 && existingObj.InvoiceTo != existingObj.CustomerId)
                    {
                        existingObj.PriceFromByCustomerId = existingObj.InvoiceTo;
                    }
                    else if (existingObj.CustomerId > 0)
                    {
                        existingObj.PriceFromByCustomerId = existingObj.CustomerId;
                    }

                    var newOrder = await _ordersRepository.Add(existingObj);
                    orderIds.Add(newOrder.Id);

                    //must add it to allorders list
                    allOrders.Add(newOrder);

                    allOrdersNumbers.Add(new DTO_OrderSimplifiedModel() { Id = newOrder.Id, Number = newOrder.Number });
                }
                else
                {
                    existingObj.Updated_By = userId;
                    existingObj.Updated_On = DateTime.Now;
                    existingObj = await _ordersRepository.Update(existingObj);

                    orderIds.Add(existingObj.Id);
                }
            }
        }


        public async Task<List<Order>> extractValuesFromXlsx(string filePath)
        {
            List<Order> orders = new List<Order>();

            var allContacts = await _contactRepository.GetAllWithProjection<DTO_ContactSimplifiedModel>();

            FileInfo file = new FileInfo(filePath);
            
            var visibleColumns = new List<string>();
            var checklistColumnPreference = await _listConfigurationRepository.GetSingle(x => x.Module == "order_list");
            if (checklistColumnPreference != null && !string.IsNullOrEmpty(checklistColumnPreference.VisibleColumns))
            {
                try
                {
                    visibleColumns = JsonConvert.DeserializeObject<List<string>>(checklistColumnPreference.VisibleColumns);
                }
                catch
                {
                    visibleColumns = new List<string>();
                }
            }

            // var rowsHavingWithoutNumber = new List<int>();

            using (ExcelPackage package = new ExcelPackage(file))
            {

                _logger.LogInfo($"Tenant :{ _authServices.GetDomain()}, Sheets Count =" + package.Workbook.Worksheets.Count);
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                var allOrderStatuses = await _orderStatusRepo.GetAll();
                var statusTranslations = await _translationRepo.GetMultiple(x => x.SectionKey == "orderStatus" && Constants.DEFAULT_STATUS_TRANSLATION_KEYS.Contains(x.Key));
                int lastRow = workSheet.Dimension.End.Row;

                int row = 1;//start from the 2nd row
                while (row < lastRow)//!! DON'T do <= , because if it is reaching let's the last row, it means it is already read, and doing = will read one more empty row
                {
                    row++;
                    int columnIndex = 0;
                    Order order = new Order();

                    order.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;


                    order.CustomerId = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var customerName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    order.CustomerEmail = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    var customerPhoneWithDialCode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    if (!string.IsNullOrEmpty(customerPhoneWithDialCode))
                    {
                        var phoneNumberModel = CommonHelper.SplitPhoneNumber(customerPhoneWithDialCode);

                        if (phoneNumberModel != null)
                        {
                            order.CustomerPhone_Dialcode = phoneNumberModel.DialCode;
                            order.CustomerPhone = phoneNumberModel.PhoneNumber;

                        }
                        else
                        {
                            order.CustomerPhone = customerPhoneWithDialCode;
                        }
                    }
                    columnIndex++;

                    order.Number = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;


                    order.Name = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    order.Description = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    var formattedDescription = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;


                    order.Tasks_Performed = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    var formattedTasksPerformed = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    order.StartDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    order.EndDate = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    //Status
                    var statusText = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;
                    {

                        order.Status = 0;
                        if (!string.IsNullOrEmpty(statusText))
                        {
                            var statusObj = allOrderStatuses.FirstOrDefault(x => x.Name.ToLower() == statusText.ToLower());
                            if (statusObj != null)
                            {
                                order.Status = statusObj.Status;
                            }
                        }
                    }

                    order.Category_Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    order.Type_Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    order.Responsible_Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    _logger.LogError($"Row = {row}, Responsible Id = {order.Responsible_Id}, original val= {cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text}");
                    columnIndex++;

                    order.ProjectLead_Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    _logger.LogError($"Row = {row}, ProjectLead Id = {order.ProjectLead_Id}, original val= {cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text}");
                    columnIndex++;

                    order.Payment_Term = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var contactName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;
                    if (order.CustomerId != 0 && !string.IsNullOrEmpty(contactName) && !string.IsNullOrWhiteSpace(contactName))
                    {
                        var contactObj = allContacts.FirstOrDefault(x => x.Customer_Id == order.CustomerId && string.Concat(x.FirstName ?? string.Empty, " ", x.LastName ?? string.Empty).Equals(contactName));
                        if (contactObj != null)
                        {
                            order.Contact_Id = contactObj.Id;
                        }
                    }

                    order.Progress = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var totalExVat = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var totalInclVat = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var totalDG = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var currencyName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    var totalExVatNok = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var totalInclVatNok = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    if (visibleColumns.Contains("equipment_serial_number"))
                    {
                        var equipmentSerialNumber = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (visibleColumns.Contains("equipment_model_name"))
                    {
                        var equipmentModelName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (visibleColumns.Contains("equipment_fabricate_name"))
                    {
                        var equipmentFabricateName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    var totalCost = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    var totalCostNok = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;

                    orders.Add(order);
                }
            }
            return orders;
        }


        public async Task<ProductWrapper> GetProductDetails(string barCode)
        {
            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithBarcode>();
            if (!string.IsNullOrEmpty(barCode))
            {
                var getProduct = allProducts.FirstOrDefault(x => x.Barcode == barCode || x.Number == barCode);
                if (getProduct != null)
                {
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@product_id", getProduct.Id);
                    return await _dBProcedureRepository.GetProductInformation(parameters);
                }
            }
            return null;
        }

        public async Task<CustomerNetPrice> GetCustomerNetPriceForSaleOrder(Order orderObj, int productid)
        {
            var list = await _customerNetpricessRepository.GetMultiple(x => x.CustomerId == orderObj.CustomerId && x.ProductId == productid && x.ValidUntil >= DateTime.Now.Date);
            return list.OrderByDescending(x => x.ValidUntil).FirstOrDefault();
        }
        private async Task<bool> checkCustomerBlackListed(int customerId)
        {
            var customerObj = await _customersRepository.GetById(customerId);
            if (customerObj != null)
            {
                if (customerObj.IsBlacklisted == true)
                {
                    return true;
                }
            }
            return false;
        }

        public async Task<Order> CreateStoreSaleOrder(Order order)
        {
            if (order != null)
            {
                order.StartDate = DateTime.Now;
                order.OrderDate = DateTime.Now;
                var customerObj = await _customersRepository.GetById(order.CustomerId);
                if (customerObj != null)
                {
                    order.CustomerPhone = customerObj.Phone;
                    order.CustomerPhone_Dialcode = customerObj.Phone_Dialcode;

                    order.CustomerEmail = customerObj.Email;
                }

                var defaultOrderType = await _orderTypeListRepository.GetSingle(x => x.IsDefault == true);
                if (defaultOrderType != null)
                {
                    order.Type_Id = defaultOrderType.Id;
                }
                string orderObj = JsonConvert.SerializeObject(order);
                CreateOrderModel orderModel = JsonConvert.DeserializeObject<CreateOrderModel>(orderObj);
                order = await CreateOrder(orderModel, 0, 0, null, false);
            }
            return order;
        }

        public async Task<ProductsViewWithStock> GetProductView(string productCode)
        {
            ProductsViewWithStock productView = new ProductsViewWithStock();
            var getProduct = await _productsRepository.GetSingle(x => !x.IsPackage && x.Barcode == productCode || x.Number == productCode);

            if (getProduct != null)
            {
                var orders = await _receivedOrderRepository.GetMultiple(x => x.ProductId == getProduct.Id);
                var allReceiveOrders = orders.ToList();

                var locationsList = await _locationsRepository.GetAll();
                var allLocations = locationsList.ToList();
                var unitsList = await _productUnitRepository.GetAll();
                var allUnits = unitsList.ToList();

                var listOfStock = await _stocksRepository.GetMultiple(x => x.ProductId == getProduct.Id);
                var allStocks = listOfStock.ToList();

                productView.ProductId = getProduct.Id;
                productView.ProductNumber = getProduct.Number;
                productView.ProductName = getProduct.Name;
                productView.IsBatch = getProduct.BatchRequired;
                productView.Barcode = getProduct.Barcode;
                productView.CostPrice = getProduct.CostPrice ?? 0;
                productView.SalesPrice = getProduct.SalesPrice ?? 0;
                productView.UnitId = getProduct.UnitId ?? 0;
                var getUnit = allUnits.Find(x => x.Id == getProduct.UnitId);
                if (getUnit != null)
                {
                    productView.UnitName = getUnit.Name;
                }
                productView.ProductType = getProduct.Type;

                var stocks = allStocks.FindAll(x => x.ProductId == getProduct.Id);
                productView.Locations = new List<LocationWithQty>();
                foreach (var stock in stocks)
                {
                    LocationWithQty location = new LocationWithQty();
                    location.LocationId = stock.LocationId;
                    var getLocation = allLocations.Find(x => x.Id == stock.LocationId);
                    if (getLocation != null)
                    {
                        location.LocationName = getLocation.Name;
                    }
                    location.Batches = new List<ReceivedOrderWrapper>();

                    location.WarehouseId = stock.WarehouseId;
                    location.AvailableQty = stock.OnStock;

                    //logic from warehouseorderitem
                    var getBatchNumbers = allReceiveOrders.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.WarehouseId == stock.WarehouseId && x.ProductId == stock.ProductId && x.LocationId == stock.LocationId);

                    var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
                    foreach (var groupedByBatchNumber in groupedByBatchNumberList)
                    {
                        ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                        model.BatchNumber = groupedByBatchNumber.Key;
                        var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                        var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                        model.OnStock = receivedQties + adjustedQties;
                        if (model.OnStock != null && model.OnStock > 0)
                        {
                            location.Batches.Add(model);
                        }
                    }
                    productView.Locations.Add(location);
                }
                productView.Locations = productView.Locations.Where(x => x.AvailableQty > 0).OrderBy(x => x.LocationName).ToList();

                return productView;
            }
            return null;
        }

        public async Task<Order> CreateOrder(CreateOrderModel model, int equipment_id, int building_id, string from_module,
                                                    bool isfromequipmentrental, bool isfrompartialcredit = false, int clonedorder = 0, string selectedequipments = "", bool includeEquipmentProducts = true,
                                                    bool isRestOrder = false)
        {
            Order obj = JsonConvert.DeserializeObject<Order>(JsonConvert.SerializeObject(model));
            var blacklistedCustomer = await checkCustomerBlackListed(obj.CustomerId);
            if (blacklistedCustomer)
            {
                throw new Exception("Blacklisted customer. Can't create order.");
            }

            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
            if (nokCurrency == null) nokCurrency = new CurrencyList();
            // remove tripletex reference from new orders
            obj.Tripletex_Id = null;
            obj.Tripletex_Url = null;
            obj.PowerOfficeId = null;
            obj.AzureSharePath = null;
            obj.SharePoint_Id = null;
            obj.SharePoint_Link = null;

            obj = validateResponsibleStatus(obj);

            if (obj.Participant == "[]" || string.IsNullOrEmpty(obj.Participant))
            {
                obj.Participant = null;
            }
            List<int> participants = new List<int>();
            if (!string.IsNullOrEmpty(obj.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.Participant_Status);
                if (orderStates != null)
                {
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.userid != 0)
                        {
                            participants.Add(orderState.userid);
                        }
                    }
                }
            }

            if (participants.Count > 0)
            {
                obj.Participant = JsonConvert.SerializeObject(participants);
            }
            else
            {
                obj.Participant = null;
            }

            if (obj.Type_Id == null)
            {
                // If type is null then set default!
                var defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault != null && (bool)x.IsDefault);
                if (defaultType != null)
                {
                    obj.Type_Id = defaultType.Id;
                }
            }

            obj.Updated_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;

            if (obj.Number == null || obj.Number == 0)
            {
                obj.Number = await getNumber();
            }

            Customer customerObj = null;
            if (obj.CustomerId > 0)
            {
                customerObj = await _customersRepository.GetSingle(x => x.Id == obj.CustomerId);
                if (customerObj != null)
                {
                    if (customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                    {
                        obj.InvoiceCurrencyId = customerObj.CurrencyId;
                    }
                    else
                    {
                        obj.InvoiceCurrencyId = nokCurrency.Id;
                    }
                }
            }
            else
            {
                obj.InvoiceCurrencyId = nokCurrency.Id;
            }

            Customer invoiceCustomerObj = null;
            if (obj.InvoiceTo > 0)
            {
                invoiceCustomerObj = await _customersRepository.GetSingle(x => x.Id == obj.InvoiceTo);
            }

            //sync to sharepoint
            obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

            // When Responsible/Participant are not required on OrderStatus, then just update the Status with what is selected by the User!
            var statusObj = await _orderStatusRepo.GetSingle(x => x.Status == obj.Status && !x.IsResponsibleOrParticipantRequired);
            if (statusObj != null)
            {
                obj.Status = statusObj.Status;

                //eventhough the above condition gets passed, still for to_be_assigned state if the participant or responsible is found, then can change the status to ongoing
                if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                {
                    if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                    {
                        obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }
            }
            else
            {
                if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                {
                    if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                    {
                        obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    }
                }

                if (obj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                {
                    if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                    {
                        obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                    }
                }

                //check for response/participant status and set status to ongoing
                if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                {
                    if (!string.IsNullOrEmpty(obj.Responsible_Status))
                    {
                        var orderState = JsonConvert.DeserializeObject<OrderStateModel>(obj.Responsible_Status);
                        if (orderState.userid != 0)
                        {
                            if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                            {
                                obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                            }
                        }
                    }
                    if (!string.IsNullOrEmpty(obj.Participant_Status))
                    {
                        var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(obj.Participant_Status);
                        if (orderStates != null)
                        {
                            List<OrderStateModel> validStates = new List<OrderStateModel>();
                            foreach (var orderState in orderStates)
                            {
                                if (orderState.userid != 0)
                                {
                                    if (orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                                    {
                                        obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                    }
                                }
                            }
                        }
                    }
                }
            }


            if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
            {
                obj.UserWhoChangedToControlled = userId;
            }

            if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
            {
                obj.CompletedBy = userId;
                obj.CompletedOn = DateTime.Now;
            }

            obj = await _syncForIntegrations.On_OrderCreate(obj);

            if (from_module == "projects" && obj.Project_Id != null && obj.Project_Id > 0)
            {
                var projectObj = await _projectsRepository.GetById(obj.Project_Id ?? 0);
                if (projectObj != null)
                {
                    obj.HoursEstimation = projectObj.HoursEstimation;
                    obj.HoursNotifyPercentage = projectObj.HoursNotifyPercentage;
                    obj.NotifyWhenHoursReach = projectObj.NotifyWhenHoursReach;

                    obj.SumEstimation = projectObj.SumEstimation;
                    obj.SumNotifyPercentage = projectObj.SumNotifyPercentage;
                    obj.NotifyWhenSumReach = projectObj.NotifyWhenSumReach;

                    obj.ExpectedCost = projectObj.ExpectedCost;
                    obj.ExpectedEarning = projectObj.ExpectedEarning;
                    obj.ExpectedSale = projectObj.ExpectedSale;
                }
            }
            bool wasAddedFromBuilding = false;
            Building buildingObj = null;
            if (from_module == "buildings" && building_id > 0)
            {
                var building = await _buildingRepository.GetById(building_id);
                if (building != null)
                {
                    buildingObj = building;
                    obj.ExpectedCost = building.ExpectedCost;
                    obj.ExpectedEarning = building.ExpectedEarning;
                    obj.ExpectedSale = building.ExpectedSale;

                    obj.HoursEstimation = building.HoursEstimation;
                    obj.HoursNotifyPercentage = building.HoursNotifyPercentage;
                    obj.NotifyWhenHoursReach = building.NotifyWhenHoursReach;

                    obj.SumEstimation = building.SumEstimation;
                    obj.SumNotifyPercentage = building.SumNotifyPercentage;
                    obj.NotifyWhenSumReach = building.NotifyWhenSumReach;

                    obj.IsHourlyBased = building.IsHourlyBased;
                    obj.HasFixedPrice = building.HasFixedPrice;

                    obj.RoundTrip_Km = building.RoundTrip_Km;

                    wasAddedFromBuilding = true;
                }
            }
            bool wasAddedFromServiceContract= false;
            ServiceContract serviceContractObj = null;
            if (from_module == "servicecontracts" || obj.ServiceContractId > 0)
            {
                var servicecontract = await _serviceContractRepository.GetById(obj.ServiceContractId ?? 0);
                if (servicecontract != null)
                {
                    bool fixedPriceOrder = servicecontract.FixedPriceAgreement ?? false;
                    var fixedPriceProducts = await _serviceContractFixedPriceAgreementRepository.GetMultiple(x => x.ServiceContractId == servicecontract.Id && x.OrderType == obj.Type_Id);
                    if (fixedPriceProducts.Any())
                    {
                        var addonProducts = fixedPriceProducts.Where(x => x.Addon == true).ToList();
                        int fixedPriceCount = fixedPriceProducts.Count();
                        int addonCount = addonProducts.Count;
                        fixedPriceOrder = !(fixedPriceCount == addonCount);
                    } else
                    {
                        fixedPriceOrder = false;
                    }

                    serviceContractObj = servicecontract;
                    obj.IsHourlyBased = servicecontract.IsHourlyBased;
                    obj.HasFixedPrice = servicecontract.HasFixedPrice;
                    obj.IsFixedPriceOrder = fixedPriceOrder;
                    wasAddedFromServiceContract = true;
                }
            }

            obj.Description = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(obj.Description);
            obj.Tasks_Performed = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(obj.Tasks_Performed);
            obj.Internal_Comments = await _azureBlobServices.ReplaceBase64ImagesByBlobUrl(obj.Internal_Comments);

            //
            obj.CustomerPhone = CommonHelper.RemoveEmptySpacesFromPhone(obj.CustomerPhone);

            var newObj = new Order();
            if (obj.Id != 0)
            {
                newObj = await _ordersRepository.Update(obj);
            }
            else
            {
                // add logic to replace the placeholders in 
                obj.Name = await ReplacePlaceholdersInOrderName(obj);

                newObj = await _ordersRepository.Add(obj);
            }

            bool pricesWereCopiedFromBuilding = false;
            if (wasAddedFromBuilding)
            {
                // clone pricing options
                var buildingHourPricings = await _buildingHourPricingRepository.GetMultiple(x => x.BuildingId == building_id);
                if (buildingHourPricings != null && buildingHourPricings.Any())
                {
                    var orderHourPricings = new List<OrderHourPricing>();
                    foreach (var buildingHourPricing in buildingHourPricings)
                    {
                        var offerHourPricing = new OrderHourPricing()
                        {
                            OrderId = newObj.Id,
                            Type = buildingHourPricing.Type,
                            ProductId = buildingHourPricing.ProductId,
                            WorkTypeId = buildingHourPricing.WorkTypeId,
                            SalePrice = buildingHourPricing.SalePrice
                        };
                        orderHourPricings.Add(offerHourPricing);
                    }

                    await _orderHourPricingRepository.AddMultiple(orderHourPricings);

                    pricesWereCopiedFromBuilding = true;
                }

                //clone earning and discounts
                var earningAndDiscountsCopied = await CloneEarningAndDiscountsFromBuilding(newObj.Id, building_id);
                if (earningAndDiscountsCopied)
                {
                    pricesWereCopiedFromBuilding = true;
                }
            }

            bool pricesWereCopiedFromServiceContract = false;
            if (wasAddedFromServiceContract)
            {
                // clone pricing options
                var serviceContractHourPricings = await _serviceContractHourPricingRepository.GetMultiple(x => x.ServiceContractId == newObj.ServiceContractId);
                if (serviceContractHourPricings != null && serviceContractHourPricings.Any())
                {
                    var orderHourPricings = new List<OrderHourPricing>();
                    foreach (var serviceContractHourPricing in serviceContractHourPricings)
                    {
                        var orderHourPricing = new OrderHourPricing()
                        {
                            OrderId = newObj.Id,
                            Type = serviceContractHourPricing.Type,
                            ProductId = serviceContractHourPricing.ProductId,
                            WorkTypeId = serviceContractHourPricing.WorkTypeId,
                            SalePrice = serviceContractHourPricing.SalePrice
                        };
                        orderHourPricings.Add(orderHourPricing);
                    }

                    await _orderHourPricingRepository.AddMultiple(orderHourPricings);

                    pricesWereCopiedFromServiceContract = true;
                }

                //clone earning and discounts
                var earningAndDiscountsCopied = await CloneEarningAndDiscountsFromServiceContract(newObj.Id, (int)newObj.ServiceContractId);
                if (earningAndDiscountsCopied)
                {
                    pricesWereCopiedFromServiceContract = true;
                }

                // add products to order
                if (serviceContractObj != null)
                {
                    var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                    List<OrderOverview> orderOverviews = await _orderOverviewServices.AddProductsToOrderFromServiceContract((int)newObj.ServiceContractId, newObj.Id, allProducts.ToList(), userId);
                    if ((bool)newObj.IsFixedPriceOrder) await _orderProductServices.CreateFixedPriceRow(newObj.Id, userId, orderOverviews, true);

                    // recalculate
                    var allOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == newObj.Id);
                    var fixedPriceRow = allOrderOverviews.FirstOrDefault(x => x.IsFixedPriceRow == true);
                    if (fixedPriceRow != null)
                    {
                        await _orderOverviewServices.CalculateTotalSalePriceForFixedPriceRow(allOrderOverviews.ToList(), fixedPriceRow.Id);
                    }
                }

                // add service contract related equipments to order
                if (serviceContractObj != null)
                {
                    List<EquipmentServiceContract> equipmentServiceContracts = (List<EquipmentServiceContract>)await _equipmentServiceContractRepository.GetMultiple(x => x.ServiceContractId == serviceContractObj.Id);
                    List<int> equipmentServiceContractIds = equipmentServiceContracts.Select(x => x.EquipmentId).ToList();

                    var equipments = await _equipmentRepository.GetMultiple(x => equipmentServiceContractIds.Contains(x.Id));
                    if (!string.IsNullOrEmpty(selectedequipments))
                    {
                        var equipmentIdsFromServiceContract = selectedequipments.Split(",").Select(x => int.Parse(x));
                        equipments = await _equipmentRepository.GetMultiple(x => equipmentIdsFromServiceContract.Contains(x.Id));
                    }

                    if (equipments.Any())
                    {
                        foreach(var equipment in equipments)
                        {
                            OrderEquipment orderEquipment = new OrderEquipment();
                            orderEquipment.Order_Id = newObj.Id;
                            orderEquipment.Equipment_Id = equipment.Id;
                            orderEquipment = await _orderEquipmentsRepository.Add(orderEquipment);

                            if (includeEquipmentProducts && !equipment.AvailableForRental)
                            {
                                //include the equipment products to orderoverview
                                var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                                await _orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId, isfromequipmentrental);
                            }
                        }
                    }
                }
            }

            if (!pricesWereCopiedFromBuilding && !pricesWereCopiedFromServiceContract && clonedorder == 0)
            {
                //quick fix for Blikra's scenario
                if (newObj.Project_Id > 0)
                {
                    var projectObj = await _projectsRepository.GetById(newObj.Project_Id ?? 0);
                    if (projectObj != null)
                    {
                        newObj.HasFixedPrice = projectObj.HasFixedPrice;
                        newObj.IsHourlyBased = projectObj.IsHourlyBased;
                        newObj.PriceFromByCustomerId = newObj.CustomerId;
                        newObj = await _ordersRepository.Update(newObj);
                    }
                    // clone the earnings and discounts from project
                    await CloneEarningAndDiscountsFromProject(newObj.Id, newObj.Project_Id ?? 0);
                    await CloneFixedPricingFromProjectIntoOrder(newObj.Id, newObj.Project_Id ?? 0);
                }
                else if (newObj.CustomerId > 0)
                {
                    // Check if the Order is selected with Customer/InvoiceToCustomer!
                    Customer customerToDecideOnPrices = null;
                    if (invoiceCustomerObj != null)
                    {
                        newObj.OrderEarningAndDiscountAndSaleTypeFrom = Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER;
                    }
                    if (newObj.OrderEarningAndDiscountAndSaleTypeFrom == Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_INVOICETO_CUSTOMER)
                    {
                        customerToDecideOnPrices = invoiceCustomerObj;
                    }
                    else
                    {
                        customerToDecideOnPrices = customerObj;
                        newObj.OrderEarningAndDiscountAndSaleTypeFrom = Constants.ORDER_EARNINGANDDISCOUNT_SALETYPE_FROM_CUSTOMER;
                    }

                    if (customerToDecideOnPrices != null)
                    {
                        newObj.HasFixedPrice = customerToDecideOnPrices.HasFixedPrice;
                        newObj.IsHourlyBased = customerToDecideOnPrices.IsHourlyBased;
                        newObj.PriceFromByCustomerId = customerToDecideOnPrices.Id;
                        newObj = await _ordersRepository.Update(newObj);
                    }
                    await CloneEarningAndDiscountsFromCustomer(newObj.Id, customerToDecideOnPrices.Id);
                    await CloneFixedPricingFromCustomerIntoOrder(newObj.Id, customerToDecideOnPrices.Id);
                }
            }

            // update building lastvisitdate
            var buildingOrderObj = await _buildingRepository.GetById(building_id);
            if (buildingOrderObj != null && building_id != 0 && newObj != null && (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || newObj.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING))
            {
                buildingOrderObj.Last_visit = newObj.StartDate;
                buildingOrderObj.Planned_Visit = newObj.OrderDate;
                buildingOrderObj = await _buildingRepository.Update(buildingOrderObj);
            }

            //do auto add products
            if (!isfrompartialcredit && from_module != "servicecontracts" && clonedorder == 0 && !isRestOrder)
            {
                if (buildingObj == null && building_id != 0)
                {
                    buildingObj = await _buildingRepository.GetById(building_id);
                }

                await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, buildingObj);
            }
            // await _orderOverviewServices.AutoAddKilometerProductsToOrderOnCreation(newObj);

            var equipmentIds = new List<int>();
            if (equipment_id > 0 && clonedorder == 0)
            {
                equipmentIds.Add(equipment_id);
            }

            if (model.EquipmentIds != null && model.EquipmentIds.Any())
            {
                equipmentIds.AddRange(model.EquipmentIds);
            }

            if (equipmentIds != null && equipmentIds.Any())
            {
                var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                foreach (var equipment in equipments)
                {
                    //add orderequipment relation
                    OrderEquipment orderEquipment = new OrderEquipment();
                    orderEquipment.Order_Id = newObj.Id;
                    orderEquipment.Equipment_Id = equipment.Id;
                    orderEquipment = await _orderEquipmentsRepository.Add(orderEquipment);

                    if (includeEquipmentProducts && !equipment.AvailableForRental)
                    {
                        //include the equipment products to orderoverview
                        var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                        await _orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId, isfromequipmentrental);
                    }

                }
            }

            if (building_id > 0 && clonedorder == 0)
            {
                //add orderequipment relation
                OrderBuilding orderBuilding = new OrderBuilding();
                orderBuilding.Order_Id = newObj.Id;
                orderBuilding.Building_Id = building_id;
                orderBuilding = await _orderBuildingsRepository.Add(orderBuilding);

                if (from_module == "buildings")
                {
                    // #18161: Adding related Equipments when creating Orders from Facility Addresses
                    var buildingRelatedEquipments = await _equipmentRepository.GetMultiple(x => x.Building_Id == building_id);
                    if (buildingRelatedEquipments != null && buildingRelatedEquipments.Count() > 0)
                    {
                        foreach (var equipment in buildingRelatedEquipments)
                        {
                            //add orderequipment relation
                            OrderEquipment orderEquipment = new OrderEquipment();
                            orderEquipment.Order_Id = newObj.Id;
                            orderEquipment.Equipment_Id = equipment.Id;
                            await _orderEquipmentsRepository.Add(orderEquipment);
                        }
                    }
                }
            }

            if (clonedorder > 0)
            {
                var copyModel = new CopyOrderModel();
                copyModel.order_ids = new List<int>() { clonedorder };
                copyModel.copy_products = true;
                copyModel.copy_equipments = true;
                copyModel.copy_buildings = true;
                copyModel.copy_checklists = true;

                await CopyOrder(copyModel, newObj);
            }

            //add kilometer product
            await _orderOverviewServices.UpdateProductKilometer(newObj.Id);

            //add history
            await AddHistory(newObj, "Created");

            //check for response/participant status and set status to completed
            if (newObj.Status == Constants.CUSTOMER_ORDER_STATUS_ON_GOING)
            {
                bool responsibleOrParticipantIsSet = false;
                int state = Constants.CUSTOMER_ORDER_STATUS_COMPLETED;
                if (!string.IsNullOrEmpty(newObj.Responsible_Status))
                {
                    var orderState = JsonConvert.DeserializeObject<OrderStateModel>(newObj.Responsible_Status);
                    if (orderState.userid != 0)
                    {
                        responsibleOrParticipantIsSet = true;
                        if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                        {
                            orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                            newObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                        }
                        if (orderState != null && orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                        {
                            state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }
                    else
                    {
                        newObj.Responsible_Status = null;
                    }
                }
                if (!string.IsNullOrEmpty(newObj.Participant_Status))
                {
                    var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(newObj.Participant_Status);
                    if (orderStates != null)
                    {
                        List<OrderStateModel> validStates = new List<OrderStateModel>();
                        foreach (var orderState in orderStates)
                        {
                            if (orderState.userid != 0)
                            {
                                if (orderState.state == 0 || orderState.state == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED)
                                {
                                    orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                }

                                if (orderState.state != Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                                {
                                    state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                                }
                                validStates.Add(orderState);
                            }
                        }
                        if (validStates.Count > 0)
                        {
                            responsibleOrParticipantIsSet = true;
                            newObj.Participant_Status = JsonConvert.SerializeObject(validStates);
                        }
                    }
                }

                if (responsibleOrParticipantIsSet)
                {
                    //if only the responsible or the participant was set, we can allow this changing from Ongoing to completed 
                    newObj.Status = state;
                    newObj.Updated_On = DateTime.Now;
                    newObj.Updated_By = _authServices.GetUserId();

                    newObj = await _ordersRepository.Update(newObj);

                    newObj = await _syncForIntegrations.On_OrderUpdate(newObj);
                }
            }

            // send order status to project leader
            await Task.Run(() => SendOrderStatusToProjectLeader(null, newObj));
            await Task.Run(() => SendOrderNotificationToResponsibleOrParticipant(null, newObj));

            //participant states in seperate table
            await Task.Run(() => manageParticipantStates(newObj));

            await createOrderPlansForSpecificDays(newObj);

            // sync resource plannings in seperate table
            await SyncOrderResourcePlannings(newObj);

            // create default checklists
            if (clonedorder == 0) await Task.Run(() => CreateDefaultChecklistsForOrders(new List<Order> { newObj }));

            // sync order in outlook calendar
            await _outlookServices.SyncOrderAsOutlookEvent(newObj);

            //var dbName = _authServices.GetDbName();
            //await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

            await Task.Run(() => SendOrderNotificationFromSmsSetting(newObj, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION));

            return newObj;
        }

        private async Task createOrderPlansForSpecificDays(Order order)
        {
            if (order != null && order.OccurOnSpecificDays == true && order.StartDate != null)
            {
                var employeeIds = new HashSet<int>();

                if (order.Responsible_Id != null && order.Responsible_Id > 0)
                {
                    employeeIds.Add(order.Responsible_Id.Value);
                }

                if (!string.IsNullOrEmpty(order.Participant_Status))
                {
                    try
                    {
                        var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                        if (participants != null)
                        {
                            foreach (var participant in participants)
                            {
                                if (participant.userid != 0)
                                {
                                    employeeIds.Add(participant.userid);
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                }

                if (employeeIds.Any())
                {
                    var startDate = order.StartDate.Value.Date;
                    var endDate = order.EndDate?.Date ?? startDate;
                    
                    if (endDate < startDate || startDate == endDate)
                    {
                        endDate = startDate;
                    }

                    var dates = CommonHelper.GetAllBetweenDates(startDate, endDate);

                    var plansToAdd = new List<OrderPlan>();
                    foreach (var dateOn in dates)
                    {
                        foreach (var employeeId in employeeIds)
                        {
                            plansToAdd.Add(new OrderPlan
                            {
                                OrderId = order.Id,
                                DateOn = dateOn.Date,
                                StartAt = order.StartAt,
                                EndAt = order.EndAt,
                                EmployeeId = employeeId
                            });
                        }
                    }

                    if (plansToAdd.Any())
                    {
                        await _orderPlanRepository.AddMultiple(plansToAdd);
                    }
                }

            }

        }

        public async Task CreateRestOrderFromUninvoicedItems(int originalOrderId)
        {
            try
            {
                var originalOrder = await _ordersRepository.GetById(originalOrderId);
                if (originalOrder == null)
                {
                    throw new Exception($"Original order with ID {originalOrderId} not found.");
                }

                var uninvoicedItems = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == originalOrderId && (x.Invoice_Id == null || x.Invoice_Id == 0));

                if (uninvoicedItems == null || !uninvoicedItems.Any())
                {
                    return;
                }

                var unInvoicedOrderOverviewIds = uninvoicedItems.Select(x => x.Id).ToList();

                var warehouseOrderItems = await _warehouseOrderItemRepository.GetMultiple(x => x.SaleOrderId == originalOrderId && unInvoicedOrderOverviewIds.Contains(x.SaleOrderlineId ?? 0));

                var allRecords = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
                int nextOrderNumber = OrderHelper.GetNextOrderNumber(allRecords, _authServices.GetDomain());

                var restOrder = CommonHelper.Clone(originalOrder);
                restOrder.Number = nextOrderNumber;
                restOrder.SharePoint_Id = null;
                restOrder.SharePoint_Link = null;
                restOrder.CoBuilder_Folder_SharePoint_Id = string.Empty;
                restOrder.CoBuilder_Folder_SharePoint_Link = string.Empty;
                restOrder.Tripletex_Id = null;
                restOrder.Tripletex_Url = null;
                restOrder.Cordel_Id = null;
                restOrder.ExpenseSharepoint_Id = null;
                restOrder.ParentOfferId = null;
                restOrder.PcKasse_Id = null;
                restOrder.UniMicro_Id = 0;
                restOrder.VismaBusiness_Id = null;
                restOrder.ExpenseSharepoint_Link = null;
                restOrder.ParentOfferId = null;
                restOrder.ChildOfferId = null;
                restOrder.Id = 0;
                var userId = _authServices.GetUserId();
                restOrder.Created_On = DateTime.Now;
                restOrder.Created_By = userId;
                restOrder.Updated_On = DateTime.Now;
                restOrder.Updated_By = userId;
                restOrder.ShopifyId = null;
                restOrder.RestCreatedFrom = originalOrder.Id;

                var orderSaveModel = JsonConvert.DeserializeObject<CreateOrderModel>(JsonConvert.SerializeObject(restOrder));
                restOrder = await CreateOrder(orderSaveModel, 0, 0, null, false, false, 0, string.Empty, false, true);

                if (restOrder == null || restOrder.Id == 0)
                {
                    throw new Exception("Invoice has been created! Failed to create rest order!.");
                }

                var packingListItems = await _packingListItemRepository.GetMultiple(x => unInvoicedOrderOverviewIds.Contains(x.OrderOverviewId));

                var orderOverviewMapping = new Dictionary<int, int>();
                var itemsToUpdate = new List<OrderOverview>();
                foreach (var item in uninvoicedItems)
                {
                    var oldOrderOverviewId = item.Id;
                    item.Order_Id = restOrder.Id;
                    var updatedItem = await _orderOverviewRepository.Update(item);
                    orderOverviewMapping[oldOrderOverviewId] = updatedItem.Id;
                    itemsToUpdate.Add(updatedItem);
                }

                if (packingListItems != null && packingListItems.Any())
                {
                    var originalPackingLists = await _packingListRepository.GetMultiple(x => x.OrderId == originalOrderId);
                    var packingListItemsGrouped = packingListItems.GroupBy(x => x.PackingListId);
                    var packingListMapping = new Dictionary<int, int>();

                    foreach (var packingListGroup in packingListItemsGrouped)
                    {
                        var packingListId = packingListGroup.Key;
                        var itemsInThisList = packingListGroup.ToList();

                        var originalPackingList = originalPackingLists.FirstOrDefault(x => x.Id == packingListId);
                        if (originalPackingList == null) continue;

                        var remainingOriginalOrderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == originalOrderId);
                        var remainingOriginalOverviewIds = remainingOriginalOrderOverviews.Select(x => x.Id).ToList();
                        var remainingPackingListItems = await _packingListItemRepository.GetMultiple(x => remainingOriginalOverviewIds.Contains(x.OrderOverviewId) && x.PackingListId == packingListId);

                        PackingList restOrderPackingList;
                        if (remainingPackingListItems == null || !remainingPackingListItems.Any())
                        {
                            originalPackingList.OrderId = restOrder.Id;
                            restOrderPackingList = await _packingListRepository.Update(originalPackingList);
                            packingListMapping[packingListId] = restOrderPackingList.Id;
                        }
                        else
                        {
                            // Items exist in both orders for this packing list, create a new packing list for rest order
                            restOrderPackingList = CommonHelper.Clone(originalPackingList);
                            restOrderPackingList.Id = 0;
                            restOrderPackingList.OrderId = restOrder.Id;
                            restOrderPackingList.Number = await _orderOverviewServices.GetNextPackingListNumber();
                            restOrderPackingList = await _packingListRepository.Add(restOrderPackingList);
                            packingListMapping[packingListId] = restOrderPackingList.Id;
                        }

                        foreach (var packingItem in itemsInThisList)
                        {
                            if (orderOverviewMapping.ContainsKey(packingItem.OrderOverviewId))
                            {
                                packingItem.OrderOverviewId = orderOverviewMapping[packingItem.OrderOverviewId];
                                packingItem.PackingListId = packingListMapping[packingListId];

                                await _packingListItemRepository.Update(packingItem);
                            }
                        }
                    }
                }

                // Update WarehouseOrderItems to point to the new rest order
                if (warehouseOrderItems != null && warehouseOrderItems.Any())
                {
                    var warehouseOrderItemsToUpdate = new List<WarehouseOrderItem>();
                    foreach (var warehouseOrderItem in warehouseOrderItems)
                    {
                        // Update the SaleOrderId to point to the rest order
                        warehouseOrderItem.SaleOrderId = restOrder.Id;
                        // Update OrderOverviewId if it has changed (though it shouldn't in this case since we're updating the same record)
                        if (warehouseOrderItem.SaleOrderlineId.HasValue && orderOverviewMapping.ContainsKey(warehouseOrderItem.SaleOrderlineId.Value))
                        {
                            warehouseOrderItem.SaleOrderlineId = orderOverviewMapping[warehouseOrderItem.SaleOrderlineId.Value];
                        }
                        warehouseOrderItemsToUpdate.Add(warehouseOrderItem);
                    }

                    // Bulk update the warehouse order items
                    foreach (var item in warehouseOrderItemsToUpdate)
                    {
                        await _warehouseOrderItemRepository.Update(item);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error creating rest order from uninvoiced items: {ex.ToString()}");
                throw new Exception($"Invoice has been created! but Error creating rest order from uninvoiced items: {ex.Message}");
            }
        }

        public async Task<string> ReplacePlaceholdersInOrderName(Order order)
        {
            if (!string.IsNullOrEmpty(order.Name))
            {
                var orderName = order.Name;
                var orderNamePlaceholders = new List<string>() { "{Year}", "{ResponsibleInitial}", "{ResponsibleAutoNumber}" };
                var responsibleUserId = order.Responsible_Id ?? 0;
                foreach (var placeholder in orderNamePlaceholders)
                {
                    if (orderName.Contains(placeholder))
                    {
                        string value = string.Empty;
                        switch (placeholder)
                        {
                            case "{Year}":
                                {
                                    value = DateTime.Now.Year.ToString();
                                }
                                break;
                            case "{ResponsibleInitial}":
                                {
                                    if (responsibleUserId > 0)
                                    {
                                        var responsibleUserObj = await _usersRepository.GetById(responsibleUserId);
                                        if (responsibleUserObj != null)
                                        {
                                            if (!string.IsNullOrEmpty(responsibleUserObj.Initial))
                                            {
                                                value = responsibleUserObj.Initial;
                                            }
                                            else
                                            {
                                                value = CommonHelper.GetInitialFromName(responsibleUserObj.Name);
                                            }
                                        }
                                    }
                                }
                                break;
                            case "{ResponsibleAutoNumber}":
                                {
                                    if (responsibleUserId > 0)
                                    {
                                        // Get or create user running number record for current year
                                        var currentYear = DateTime.Now.Year.ToString();
                                        var userRunningNumber = await _userRunningNumberRepository.GetSingle(x => x.UserId == responsibleUserId);

                                        if (userRunningNumber == null)
                                        {
                                            // Create new record if it doesn't exist
                                            userRunningNumber = new UserRunningNumber
                                            {
                                                UserId = responsibleUserId,
                                                OrderNameAutomateNumber = $"{currentYear}_1"
                                            };
                                            userRunningNumber = await _userRunningNumberRepository.Add(userRunningNumber);
                                            value = "001"; // Format as 3 digits
                                        }
                                        else
                                        {
                                            // Parse existing number format (Year-Number)
                                            var parts = userRunningNumber.OrderNameAutomateNumber?.Split('_');
                                            if (parts != null && parts.Length == 2 &&
                                                int.TryParse(parts[0], out int storedYear) &&
                                                int.TryParse(parts[1], out int lastNumber))
                                            {
                                                if (storedYear == DateTime.Now.Year)
                                                {
                                                    // Same year - increment number
                                                    lastNumber++;
                                                    value = lastNumber.ToString("D3"); // Format as 3 digits with leading zeros
                                                    userRunningNumber.OrderNameAutomateNumber = $"{currentYear}_{lastNumber}";
                                                }
                                                else
                                                {
                                                    // New year - reset to 1
                                                    value = "001"; // Format as 3 digits
                                                    userRunningNumber.OrderNameAutomateNumber = $"{currentYear}_1";
                                                }
                                            }
                                            else
                                            {
                                                // Invalid format - reset
                                                value = "001"; // Format as 3 digits
                                                userRunningNumber.OrderNameAutomateNumber = $"{currentYear}_1";
                                            }

                                            await _userRunningNumberRepository.Update(userRunningNumber);
                                        }
                                    }
                                }
                                break;
                        }

                        orderName = orderName.Replace(placeholder, value);
                    }
                }

                return orderName;
            }
            else
            {
                return string.Empty;
            }
        }

        public async Task<bool> UpdatePriceFromSource(int orderId, string source)
        {
            Order order = await _ordersRepository.GetById(orderId);
            if (order != null)
            {
                await _orderEarningAndDiscountRepository.DeleteMultiple(x => x.OrderId == order.Id);
                await _orderHourPricingRepository.DeleteMultiple(x => x.OrderId == order.Id);

                switch (source)
                {
                    case "servicecontract":
                        ServiceContract serviceContractObj = await _serviceContractRepository.GetById((int)order.ServiceContractId);

                        if (serviceContractObj != null)
                        {
                            order.IsHourlyBased = serviceContractObj.IsHourlyBased;
                            order.HasFixedPrice = serviceContractObj.HasFixedPrice;
                            await _ordersRepository.Update(order);

                            // clone pricing options
                            var serviceContractHourPricings = await _serviceContractHourPricingRepository.GetMultiple(x => x.ServiceContractId == order.ServiceContractId);
                            if (serviceContractHourPricings != null && serviceContractHourPricings.Any())
                            {
                                var orderHourPricings = new List<OrderHourPricing>();
                                foreach (var serviceContractHourPricing in serviceContractHourPricings)
                                {
                                    var orderHourPricing = new OrderHourPricing()
                                    {
                                        OrderId = order.Id,
                                        Type = serviceContractHourPricing.Type,
                                        ProductId = serviceContractHourPricing.ProductId,
                                        WorkTypeId = serviceContractHourPricing.WorkTypeId,
                                        SalePrice = serviceContractHourPricing.SalePrice
                                    };
                                    orderHourPricings.Add(orderHourPricing);
                                }

                                await _orderHourPricingRepository.AddMultiple(orderHourPricings);
                            }

                            //clone earning and discounts
                            await CloneEarningAndDiscountsFromServiceContract(order.Id, (int)order.ServiceContractId);
                        }

                        break;
                    case "building":
                        OrderBuilding orderBldgObj = await _orderBuildingsRepository.GetSingle(x => x.Order_Id == order.Id);

                        if (orderBldgObj != null)
                        {
                            Building bldgObj = await _buildingRepository.GetById(orderBldgObj.Building_Id);
                            if (bldgObj != null)
                            {
                                order.IsHourlyBased = bldgObj.IsHourlyBased;
                                order.HasFixedPrice = bldgObj.HasFixedPrice;
                                order.ExpectedCost = bldgObj.ExpectedCost;
                                order.ExpectedEarning = bldgObj.ExpectedEarning;
                                order.ExpectedSale = bldgObj.ExpectedSale;
                                order.HoursEstimation = bldgObj.HoursEstimation;
                                order.HoursNotifyPercentage = bldgObj.HoursNotifyPercentage;
                                order.NotifyWhenHoursReach = bldgObj.NotifyWhenHoursReach;
                                order.SumEstimation = bldgObj.SumEstimation;
                                order.SumNotifyPercentage = bldgObj.SumNotifyPercentage;
                                order.NotifyWhenSumReach = bldgObj.NotifyWhenSumReach;
                                order.RoundTrip_Km = bldgObj.RoundTrip_Km;
                                await _ordersRepository.Update(order);

                                // clone pricing options
                                var buildingHourPricings = await _buildingHourPricingRepository.GetMultiple(x => x.BuildingId == bldgObj.Id);
                                if (buildingHourPricings != null && buildingHourPricings.Any())
                                {
                                    var orderHourPricings = new List<OrderHourPricing>();
                                    foreach (var buildingHourPricing in buildingHourPricings)
                                    {
                                        var offerHourPricing = new OrderHourPricing()
                                        {
                                            OrderId = order.Id,
                                            Type = buildingHourPricing.Type,
                                            ProductId = buildingHourPricing.ProductId,
                                            WorkTypeId = buildingHourPricing.WorkTypeId,
                                            SalePrice = buildingHourPricing.SalePrice
                                        };
                                        orderHourPricings.Add(offerHourPricing);
                                    }

                                    await _orderHourPricingRepository.AddMultiple(orderHourPricings);
                                }

                                //clone earning and discounts
                                await CloneEarningAndDiscountsFromBuilding(order.Id, bldgObj.Id);
                            }
                        }
                        break;
                    case "customer":
                        Customer customerObj = await _customersRepository.GetById(order.CustomerId);

                        if (customerObj != null)
                        {
                            order.HasFixedPrice = customerObj.HasFixedPrice;
                            order.IsHourlyBased = customerObj.IsHourlyBased;
                            order.PriceFromByCustomerId = order.CustomerId;
                            await _ordersRepository.Update(order);
                        }

                        await CloneEarningAndDiscountsFromCustomer(order.Id, order.CustomerId);
                        await CloneFixedPricingFromCustomerIntoOrder(order.Id, order.CustomerId);
                        break;
                    case "invoiceto":
                        Customer invoiceToObj = await _customersRepository.GetById(order.InvoiceTo);

                        if (invoiceToObj != null)
                        {
                            order.HasFixedPrice = invoiceToObj.HasFixedPrice;
                            order.IsHourlyBased = invoiceToObj.IsHourlyBased;
                            order.PriceFromByCustomerId = order.InvoiceTo;
                            await _ordersRepository.Update(order);
                        }

                        await CloneEarningAndDiscountsFromCustomer(order.Id, order.InvoiceTo);
                        await CloneFixedPricingFromCustomerIntoOrder(order.Id, order.InvoiceTo);
                        break;
                }
            }
            return true;
        }

        public async Task<Order> CreateOrderFromServiceContract(ServiceContract obj, int orderTypeId)
        {
            var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault == true);
            var defaultOrderStandard = await _orderStandardRepository.GetSingle(x => x.IsDefault == true);
            var allCustomers = await _customersRepository.GetAll(); // x => equipmentCustomerIds.Contains(x.Id)

            var defaultCurrency = await _currencyServices.GetDefaultCurrency();
            var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
            if (nokCurrency == null) nokCurrency = new CurrencyList();

            OrderType defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault == true);

            var orderObj = new Order();
            orderObj = await mapOrderDefautltFields((int)obj.CustomerId, orderObj, allCustomers, nokCurrency, defaultCategory, defaultOrderStandard, defaultType);
            orderObj.Name = obj.Name;
            orderObj.ServiceContractId = obj.Id;
            orderObj.Responsible_Id = _authServices.GetUserId();
            var orderState = new OrderStateModel() { state = 2, userid = orderObj.Responsible_Id ?? 0 };
            orderObj.Responsible_Status = JsonConvert.SerializeObject(orderState);
            orderObj.Internal_Comments = obj.InternalComment;
            orderObj.AdminComments = obj.Comment;
            if (orderTypeId > 0)
            {
                orderObj.Type_Id = orderTypeId;
            }

            var orderSaveModel = JsonConvert.DeserializeObject<CreateOrderModel>(JsonConvert.SerializeObject(orderObj));
            var newObj = await CreateOrder(orderSaveModel, 0, 0, "servicecontracts", false);
            return newObj;
        }

        public async Task<Order> CreateOrderFromProject(Project projectObj)
        {
            if (projectObj != null)
            {
                var orderObj = new Order();

                orderObj.Name = projectObj.Name;
                orderObj.CustomerId = projectObj.Customer_Id ?? 0;
                orderObj.Contact_Id = projectObj.Contact_Id;
                orderObj.ProjectLead_Id = projectObj.ProjectLead_Id;
                orderObj.StartDate = projectObj.StartDate;
                orderObj.EndDate = projectObj.EndDate;
                orderObj.Description = projectObj.Description;
                orderObj.DepartmentId = projectObj.DepartmentId;

                orderObj.OrderDate = DateTime.Now;
                orderObj.Created_On = DateTime.Now;
                orderObj.Created_By = _authServices.GetUserId();

                orderObj.Responsible_Id = projectObj.Responsible_Id;
                orderObj.Responsible_Status = projectObj.Responsible_Status;
                orderObj.Participant_Status = projectObj.Participant_Status;

                orderObj.Project_Id = projectObj.Id;
                orderObj.Created_By = _authServices.GetUserId();
                orderObj.Created_On = DateTime.Now;
                orderObj.OrderDate = DateTime.Now;


                if (orderObj.CustomerId > 0)
                {
                    var customerObj = await _customersRepository.GetById(orderObj.CustomerId);

                    if (customerObj != null)
                    {

                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == orderObj.CustomerId);
                        if (customerAddresses != null && customerAddresses.Any())
                        {
                            var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault == true);
                            if (defaultAddress == null)
                            {
                                defaultAddress = customerAddresses.FirstOrDefault();
                            }
                            if (defaultAddress != null)
                            {
                                orderObj.ProjectAddressId = defaultAddress.Id;
                                orderObj.DeliveryAddress = defaultAddress.Id;
                            }
                        }

                        orderObj.CustomerEmail = customerObj.Email;
                        orderObj.CustomerPhone = customerObj.Phone;
                        orderObj.CustomerPhone_Dialcode = customerObj.Phone_Dialcode;

                        orderObj.PaymentMethod = customerObj.PaymentMethod;
                        orderObj.Payment_Term = customerObj.PaymentTerm;
                        orderObj.RentalInvoicePeriod = customerObj.RentalInvoicePeriod;

                        if (customerObj.Company_Id != null && customerObj.Company_Id > 0)
                        {
                            orderObj.InvoiceTo = customerObj.Company_Id ?? 0;
                        }
                    }
                }

                if (orderObj.ProjectLead_Id != null && orderObj.ProjectLead_Id > 0)
                {
                    var projectLeadObj = await _usersRepository.GetById(orderObj.ProjectLead_Id ?? 0);
                    if (projectLeadObj != null)
                    {
                        orderObj.PowerOfficeDepartmentCodeId = projectLeadObj.PowerOfficeDepartmentCodeId;
                        orderObj.DepartmentId = projectLeadObj.Employee_DepartmentId;
                    }
                }

                var defaultStandard = await _orderStandardRepository.GetSingle(x => x.IsDefault == true);
                if (defaultStandard != null)
                {
                    orderObj.Standard_Id = defaultStandard.Id;
                }

                // setting a defualt order type
                var orderType = await _orderTypesRepository.GetSingle(x => x.IsDefault == true);
                if (orderType != null)
                {
                    orderObj.Type_Id = orderType.Id;
                }

                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();

                orderObj.InvoiceCurrencyId = nokCurrency.Id;

                orderObj.Category_Id = projectObj.Category_Id;

                var orderSaveModel = JsonConvert.DeserializeObject<CreateOrderModel>(JsonConvert.SerializeObject(orderObj));

                orderObj = await CreateOrder(orderSaveModel, 0, 0, "projects", false);

                return orderObj;
            } 
            else
            {
                throw new Exception("Project not found...");
            }
        }

        public async Task SendOrderNotificationFromSmsSetting(Order order, string action, Order oldOrder = null)
        {
            if (order != null)
            {
                var smsSettings = await _smsSettingRepository.GetMultiple(x => x.IsActive == true);
                if (smsSettings != null && smsSettings.Any())
                {
                    foreach (var setting in smsSettings)
                    {
                        var dbName = _authServices.GetDbName();
                        var settingOrderStatusIds = new List<int>();
                        if (!string.IsNullOrEmpty(setting.OrderStatusIds))
                        {
                            try
                            {
                                settingOrderStatusIds = JsonConvert.DeserializeObject<List<int>>(setting.OrderStatusIds);
                            }
                            catch
                            {
                                settingOrderStatusIds = new List<int>();
                            }
                        }

                        if ((!settingOrderStatusIds.Any() || (order.Status != null && order.Status > 0 && settingOrderStatusIds.Contains(order.Status ?? 0)))
                                                                && order.Type_Id == setting.OrderType)
                        {
                            switch (setting.ByHourOrTime)
                            {
                                case Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION:
                                    {
                                        var isAutomatedSmsEntryExists = await _automatedSmsEntryRepository.GetSingle(x => x.OrderId != null && x.OrderId == order.Id && x.SmsSettingId != null && x.SmsSettingId == setting.Id);
                                        
                                        bool creationSmsSentAlready = true;
                                        // automated sms entry check logic added on 17-6-2025
                                        if (order.Created_On != null && order.Created_On.Value.Date >= new DateTime(2025, 6, 16)
                                            && isAutomatedSmsEntryExists == null)
                                        {
                                            creationSmsSentAlready = false;
                                        }

                                        if (action == Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION || !creationSmsSentAlready)
                                        {
                                            var jobId = new Hangfire.BackgroundJobClient().Create(
                                                Hangfire.Common.Job.FromExpression(() => _notificationHangfireServices.SendOrderNotification(dbName, order.Id, setting.Id)),
                                                new Hangfire.States.EnqueuedState("critical")
                                            );
                                        }
                                    }
                                    break;
                                case Constants.SMS_SETTING_NOTIFY_AT_ORDER_DATE_TIME_CHANGE:
                                    {
                                        if (action == Constants.SMS_SETTING_NOTIFY_AT_ORDER_DATE_TIME_CHANGE)
                                        {
                                            var oldStartAt = oldOrder.StartAt ?? string.Empty;
                                            var newStartAt = order.StartAt ?? string.Empty;

                                            var oldEndAt = oldOrder.EndAt ?? string.Empty;
                                            var newEndAt = order.EndAt ?? string.Empty;

                                            var oldStartDate = oldOrder.StartDate != null ? oldOrder.StartDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                                            var newStartDate = order.StartDate != null ? order.StartDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                                            var oldEndDate = oldOrder.EndDate != null ? oldOrder.EndDate.Value.ToString("dd.MM.yyyy") : string.Empty;
                                            var newEndDate = order.EndDate != null ? order.EndDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                                            if (oldStartDate != newStartDate
                                                    || oldEndDate != newEndDate
                                                    || oldStartAt != newStartAt
                                                    || oldEndAt != newEndAt)
                                            {
                                                var jobId = new Hangfire.BackgroundJobClient().Create(
                                                    Hangfire.Common.Job.FromExpression(() => _notificationHangfireServices.SendOrderNotification(dbName, order.Id, setting.Id)),
                                                    new Hangfire.States.EnqueuedState("critical")
                                                );
                                                // await sendSmsNotficationForSmsSetting(order, setting);
                                            }
                                        }
                                    }
                                    break;
                                case Constants.SMS_SETTING_NOTIFY_ON_TIME:
                                case Constants.SMS_SETTING_NOTIFY_ON_HOUR:
                                    {
                                        if (order.StartDate != null)
                                        {
                                            // delete the existing jobs
                                            var existingJobs = await _orderNotificationBackgroundJobRepo.GetMultiple(x => x.NotificationSettingId == setting.Id && x.OrderId == order.Id);
                                            if (existingJobs != null && existingJobs.Any()) 
                                            {
                                                foreach(var job in existingJobs)
                                                {
                                                    Hangfire.BackgroundJob.Delete(job.HangfireJobId);
                                                    await _orderNotificationBackgroundJobRepo.Delete(job);
                                                }
                                            }

                                            //
                                            if (string.IsNullOrEmpty(setting.TimeValue))
                                            {
                                                setting.TimeValue = "00:00";
                                            }

                                            setting.HourValue = setting.HourValue ?? 1;

                                            var orderDateStr = order.StartDate.Value.ToString("yyyy-MM-dd");

                                            DateTime orderNotifyTime = (DateTime)CommonHelper.ParseStringToDate($"{orderDateStr}T{setting.TimeValue}:00", "yyyy-MM-ddTHH:mm:ss");

                                            if (setting.ByHourOrTime == Constants.SMS_SETTING_NOTIFY_ON_HOUR)
                                            {
                                                if (string.IsNullOrEmpty(order.StartAt))
                                                {
                                                    order.StartAt = "00:00";
                                                }

                                                var orderDateWithTime = (DateTime)CommonHelper.ParseStringToDate($"{orderDateStr}T{order.StartAt}:00", "yyyy-MM-ddTHH:mm:ss");
                                                orderNotifyTime = orderDateWithTime.AddHours((double)setting.HourValue * -1);
                                            }

                                            bool sendSms = orderNotifyTime > DateTime.Now;
                                            if (sendSms)
                                            {
                                                //
                                                var jobId = Hangfire.BackgroundJob.Schedule(() => _notificationHangfireServices.SendOrderNotification(dbName, order.Id, setting.Id), orderNotifyTime);

                                                var newHangfireJob = new OrderNotificationScheduledJob()
                                                {
                                                    OrderId = order.Id,
                                                    NotificationSettingId = setting.Id,
                                                    HangfireJobId = jobId,
                                                };

                                                await _orderNotificationBackgroundJobRepo.Add(newHangfireJob);
                                            }
                                        }
                                    }
                                    break;
                                }

                            }

                        }
                    }
                }
        }

        public async Task ManageParticipantStates(Order order)
        {
            var existingObjsEnumList = await _orderParticipantStatusRepository.GetMultiple(x => x.OrderId == order.Id);
            var existingObjs = existingObjsEnumList.ToList();
            List<int> addedUserIds = new List<int>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (orderStates != null)
                {
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.userid != 0)
                        {
                            addedUserIds.Add(orderState.userid);
                            var existingObj = existingObjs.FirstOrDefault(x => x.UserId == orderState.userid && x.State == orderState.state);
                            if (existingObj == null)
                            {
                                existingObj = new OrderParticipantStatu();
                                existingObj.UserId = orderState.userid;
                                existingObj.OrderId = order.Id;
                                existingObj.State = orderState.state;
                                existingObj = await _orderParticipantStatusRepository.Add(existingObj);
                                existingObjs.Add(existingObj);
                            }
                            else
                            {
                                existingObj.State = orderState.state;
                                await _orderParticipantStatusRepository.Update(existingObj);
                            }
                        }
                    }
                }

            }

            var deletableObjs = existingObjs.Where(x => !addedUserIds.Contains(x.UserId));
            foreach (var item in deletableObjs)
            {
                await _orderParticipantStatusRepository.Delete(item);
            }
        }

        public async Task<OrderOverviewModel> GetPickedAndToPickProducts(int orderId)
        {
            OrderOverviewModel material = new OrderOverviewModel();

            var allOrderMateials = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == orderId);
            var productIds = allOrderMateials.Select(x => x.Product_Id).ToList();
            if (!productIds.Any()) productIds = new List<int?>();
            var materialIds = allOrderMateials.Select(x => x.Id).ToList();
            if (!materialIds.Any()) materialIds = new List<int>();
            var allProductList = await _productsRepository.GetMultiple(x => productIds.Contains(x.Id));
            var allProducts = allProductList.ToList();
            var orderMateials = allOrderMateials.ToList();
            var allReceiveOrders = await _receivedOrderRepository.GetMultiple(x => productIds.Contains(x.ProductId));
            var packingListItems = await _packingListItemRepository.GetMultiple(x => materialIds.Contains(x.OrderOverviewId));

            var locationsList = await _locationsRepository.GetAll();
            var allLocations = locationsList.ToList();
            var unitsList = await _productUnitRepository.GetAll();
            var allUnits = unitsList.ToList();

            var listOfStock = await _stocksRepository.GetMultiple(x => productIds.Contains(x.ProductId));
            var allStocks = listOfStock.ToList();

            if (orderMateials != null)
            {
                material.PickedProducts = new List<PickedProducts>();
                material.ToPickProducts = new List<ToPickProducts>();
                for (int i = 0; i < orderMateials.Count; i++)
                {
                    decimal? packedQty = packingListItems.Where(x => x.OrderOverviewId == orderMateials[i].Id).Sum(x => x.PackedQty);
                    if (orderMateials[i].IsPackage != null && (bool)orderMateials[i].IsPackage)
                    {
                        //check for all its content
                        var childRows = orderMateials.Where(x => x.PackageId != null && x.PackageId == orderMateials[i].Id);
                            // && !childRows.Any(x => x.Qty != x.PickedQty))
                        if (childRows != null && childRows.Count() > 0)
                        {
                            var childIds = childRows.Select(x => x.Id).ToList();
                            var contentPackedList = packingListItems.Where(x => childIds.Contains(x.OrderOverviewId));

                            //if all is picked, then set this package as picked
                            var contentPacked = contentPackedList.Sum(x => x.PackedQty ?? 0);
                            var contentOrdered = childRows.Sum(x => x.Qty);
                            if (!(contentOrdered != contentPacked))
                            {
                                packedQty = contentPacked;
                            }
                        }
                    }
                    else
                    {
                        packedQty = packingListItems.Where(x => x.OrderOverviewId == orderMateials[i].Id).Sum(x => x.PackedQty);
                    }
                    // To pick products on material
                    if (packedQty == null || packedQty <= 0 || (orderMateials[i].Qty != packedQty))
                    {
                        if (orderMateials[i].MainPackageId != null && orderMateials[i].MainPackageId > 0 && !material.ToPickProducts.Any(x => x.Id == orderMateials[i].MainPackageId))
                        {
                            var mainParentItem = orderMateials.FirstOrDefault(x => x.Id == orderMateials[i].MainPackageId);
                            if (mainParentItem != null)
                            {
                                ToPickProducts toPickProductList = _mapper.Map<ToPickProducts>(mainParentItem);
                                toPickProductList.Id = mainParentItem.Id;
                                toPickProductList.Order_Id = mainParentItem.Order_Id;
                                toPickProductList.OrderedQty = mainParentItem.Qty ?? 0;
                                toPickProductList.Product_Id = mainParentItem.Product_Id;
                                toPickProductList.AlreadyPacked = packedQty ?? 0;
                                var getProductObj = allProducts.Find(x => x.Id == mainParentItem.Product_Id);
                                if (getProductObj != null)
                                {
                                    if (mainParentItem.Qty != packedQty)
                                    {
                                        toPickProductList.OrderedQty = (toPickProductList.Qty - packedQty) ?? 0; // Since it is remaining!
                                    }

                                    toPickProductList.ProductNumber = getProductObj.Number;
                                    toPickProductList.ProductName = getProductObj.Name;
                                    toPickProductList.IsBatch = getProductObj.BatchRequired;
                                    toPickProductList.Barcode = getProductObj.Barcode;
                                    var getUnit = allUnits.Find(x => x.Id == getProductObj.UnitId);
                                    if (getUnit != null)
                                    {
                                        toPickProductList.UnitName = getUnit.Name;
                                    }
                                    toPickProductList.ProductType = getProductObj.Type;

                                    var stocks = allStocks.FindAll(x => x.ProductId == getProductObj.Id);
                                    toPickProductList.Locations = new List<LocationWithQty>();
                                    foreach (var stock in stocks)
                                    {
                                        if (stock.OnStock != 0)
                                        {
                                            LocationWithQty location = new LocationWithQty();
                                            location.LocationId = stock.LocationId;
                                            var getLocation = allLocations.Find(x => x.Id == stock.LocationId);
                                            if (getLocation != null)
                                            {
                                                location.LocationName = getLocation.Name;
                                            }
                                            location.Batches = new List<ReceivedOrderWrapper>();

                                            location.WarehouseId = stock.WarehouseId;
                                            location.AvailableQty = stock.OnStock;

                                            //logic from warehouseorderitem
                                            var allOrderMaterials = allOrderMateials.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.Product_Id == getProductObj.Id && x.WarehouseId == stock.WarehouseId && x.LocationId == stock.LocationId);
                                            var getBatchNumbers = allReceiveOrders.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.WarehouseId == stock.WarehouseId && x.ProductId == stock.ProductId && x.LocationId == stock.LocationId);

                                            var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
                                            foreach (var groupedByBatchNumber in groupedByBatchNumberList)
                                            {
                                                ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                                                model.BatchNumber = groupedByBatchNumber.Key;
                                                var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                                                var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                                                model.OnStock = receivedQties + adjustedQties;
                                                if (model.OnStock != null && model.OnStock > 0)
                                                {
                                                    location.Batches.Add(model);
                                                }
                                            }
                                            toPickProductList.Locations.Add(location);
                                        }

                                    }
                                    toPickProductList.Locations = toPickProductList.Locations.OrderBy(x => x.LocationName).ToList();
                                    if (string.IsNullOrEmpty(toPickProductList.FirstLocationName) && toPickProductList.Locations.Count > 0)
                                    {
                                        toPickProductList.FirstLocationName = toPickProductList.Locations.FirstOrDefault().LocationName;
                                    }

                                }
                                material.ToPickProducts.Add(toPickProductList);
                            }
                        }

                        ToPickProducts toPickProducts = _mapper.Map<ToPickProducts>(orderMateials[i]);
                        toPickProducts.Id = orderMateials[i].Id;
                        toPickProducts.Order_Id = orderMateials[i].Order_Id;
                        toPickProducts.OrderedQty = orderMateials[i].Qty ?? 0;
                        toPickProducts.Product_Id = orderMateials[i].Product_Id;
                        var getProduct = allProducts.Find(x => x.Id == orderMateials[i].Product_Id);
                        if (getProduct != null)
                        {
                            if (orderMateials[i].Qty != packedQty)
                            {
                                toPickProducts.OrderedQty = (orderMateials[i].Qty - packedQty) ?? 0; // Since it is remaining!
                            }
                            toPickProducts.ProductNumber = getProduct.Number;
                            toPickProducts.ProductName = getProduct.Name;
                            toPickProducts.IsBatch = getProduct.BatchRequired;
                            toPickProducts.Barcode = getProduct.Barcode;
                            var getUnit = allUnits.Find(x => x.Id == getProduct.UnitId);
                            if (getUnit != null)
                            {
                                toPickProducts.UnitName = getUnit.Name;
                            }
                            toPickProducts.ProductType = getProduct.Type;

                            var stocks = allStocks.FindAll(x => x.ProductId == getProduct.Id);
                            toPickProducts.Locations = new List<LocationWithQty>();
                            foreach (var stock in stocks)
                            {
                                if (stock.OnStock != 0)
                                {
                                    LocationWithQty location = new LocationWithQty();
                                    location.LocationId = stock.LocationId;
                                    var getLocation = allLocations.Find(x => x.Id == stock.LocationId);
                                    if (getLocation != null)
                                    {
                                        location.LocationName = getLocation.Name;
                                    }
                                    location.Batches = new List<ReceivedOrderWrapper>();

                                    location.WarehouseId = stock.WarehouseId;
                                    location.AvailableQty = stock.OnStock;

                                    //logic from warehouseorderitem
                                    var allOrderMaterials = allOrderMateials.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.Product_Id == getProduct.Id && x.WarehouseId == stock.WarehouseId && x.LocationId == stock.LocationId);
                                    var getBatchNumbers = allReceiveOrders.Where(x => !string.IsNullOrEmpty(x.BatchNumber) && x.WarehouseId == stock.WarehouseId && x.ProductId == stock.ProductId && x.LocationId == stock.LocationId);

                                    var groupedByBatchNumberList = getBatchNumbers.GroupBy(x => x.BatchNumber);
                                    foreach (var groupedByBatchNumber in groupedByBatchNumberList)
                                    {
                                        ReceivedOrderWrapper model = new ReceivedOrderWrapper();
                                        model.BatchNumber = groupedByBatchNumber.Key;
                                        var receivedQties = groupedByBatchNumber.Sum(x => x.ReceivedQty);
                                        var adjustedQties = groupedByBatchNumber.Sum(x => x.AdjustedQty ?? 0);
                                        model.OnStock = receivedQties + adjustedQties;

                                        if (model.OnStock != null && model.OnStock > 0)
                                        {
                                            location.Batches.Add(model);
                                        }
                                    }
                                    toPickProducts.Locations.Add(location);
                                }
                            }
                            toPickProducts.Locations = toPickProducts.Locations.OrderBy(x => x.LocationName).ToList();
                            if (string.IsNullOrEmpty(toPickProducts.FirstLocationName) && toPickProducts.Locations.Count > 0)
                            {
                                toPickProducts.FirstLocationName = toPickProducts.Locations.FirstOrDefault().LocationName;
                            }
                        }
                        material.ToPickProducts.Add(toPickProducts);
                    }

                    // Assign picked products
                    if (packedQty > 0)
                    {
                        if (orderMateials[i].PackageId != null && orderMateials[i].PackageId > 0)
                        {
                            if (orderMateials[i].MainPackageId != null && orderMateials[i].MainPackageId > 0 && !material.PickedProducts.Any(x => x.Id == orderMateials[i].MainPackageId))
                            {
                                var mainParentItem = orderMateials.FirstOrDefault(x => x.Id == orderMateials[i].MainPackageId);
                                if (mainParentItem != null)
                                {
                                    var mainProductObj = PickedProductsManipulation(mainParentItem, packedQty, allLocations, allProducts, allUnits);
                                    material.PickedProducts.Add(mainProductObj);
                                }
                            }

                            var packId = orderMateials[i].PackageId;
                            var parentItemObj = orderMateials.Find(x => x.Id == packId);
                            if (parentItemObj.MainPackageId != null && parentItemObj.MainPackageId > 0 && !material.PickedProducts.Any(x => x.Id == parentItemObj.MainPackageId))
                            {
                                var mainParentItem = orderMateials.FirstOrDefault(x => x.Id == parentItemObj.MainPackageId);
                                if (mainParentItem != null)
                                {
                                    var mainProductObj = PickedProductsManipulation(mainParentItem, packedQty, allLocations, allProducts, allUnits);
                                    material.PickedProducts.Add(mainProductObj);
                                }
                            }
                            var childRows = orderMateials.Where(x => x.PackageId == parentItemObj.Id).ToList();
                            if (childRows != null && childRows.Count() > 0)
                                //&& !childRows.All(x => x.Qty == x.PickedQty))
                            {
                                var childIds = childRows.Select(x => x.Id).ToList();
                                var contentPackedList = packingListItems.Where(x => childIds.Contains(x.OrderOverviewId));

                                var contentPacked = contentPackedList.Sum(x => x.PackedQty ?? 0);
                                var contentOrdered = childRows.Sum(x => x.Qty);

                                if (!(contentOrdered == contentPacked))
                                {
                                    if (!material.PickedProducts.Any(x => x.Id == parentItemObj.Id))//if only the pack is not added yet, then add it
                                    {
                                        var getParentPackageObj = PickedProductsManipulation(parentItemObj, packedQty, allLocations, allProducts, allUnits);
                                        material.PickedProducts.Add(getParentPackageObj);
                                    }
                                }

                            }
                        }

                        var getProductObj = PickedProductsManipulation(orderMateials[i], packedQty, allLocations, allProducts, allUnits);
                        material.PickedProducts.Add(getProductObj);
                    }
                }
                material.ToPickProducts = material.ToPickProducts.Where(x => x.ProductType == Constants.PRODUCT_TYPE_PRODUCT).OrderBy(x => x.FirstLocationName).ToList();
                material.PickedProducts = material.PickedProducts.OrderBy(x => x.Order_Index).ToList();
            }
            return material;
        }

        private PickedProducts PickedProductsManipulation(OrderOverview mainParentItem, decimal? packedQty,
            List<WarehouseLocation> allLocations, List<Product> allProducts, List<ProductUnit> allUnits)
        {
            PickedProducts pickedProductsObj = _mapper.Map<PickedProducts>(mainParentItem);
            pickedProductsObj.Order_Id = mainParentItem.Order_Id;
            pickedProductsObj.Product_Id = mainParentItem.Product_Id;
            var getProductObj = allProducts.Find(x => x.Id == mainParentItem.Product_Id);
            if (getProductObj != null)
            {
                pickedProductsObj.ProductNumber = getProductObj.Number;
                pickedProductsObj.ProductAvaiable = getProductObj.Available ?? 0;
                var getUnit = allUnits.Find(x => x.Id == getProductObj.UnitId);
                if (getUnit != null)
                {
                    pickedProductsObj.UnitName = getUnit.Name;
                }
                pickedProductsObj.ProductType = getProductObj.Type;
            }
            pickedProductsObj.LocationId = mainParentItem.LocationId ?? 0;
            var getLocationObj = allLocations.Find(x => x.Id == mainParentItem.LocationId);
            if (getLocationObj != null)
            {
                pickedProductsObj.LocationName = getLocationObj.Name;
            }
            pickedProductsObj.OrderedQty = mainParentItem.Qty ?? 0;
            pickedProductsObj.Qty = packedQty;
            return pickedProductsObj;
        }

        public async Task<List<OrderOverviewWithPackedModel>> MaterialsForOrderIncludesPackedQty(int orderId)
        {
            List<OrderOverviewWithPackedModel> orderOverviewWithPackedModels = new List<OrderOverviewWithPackedModel>();
            var orderMaterials = await _orderOverviewRepository.GetMultipleWithProjection<DTO_OrderOverviewSimplifiedModelWithUnit>(x => x.Order_Id == orderId);
            var productIds = orderMaterials.Select(x => x.Product_Id).ToList();
            if (!productIds.Any()) productIds = new List<int?>();
            var overviewIds = orderMaterials.Select(x => x.Id).ToList();
            if (!overviewIds.Any()) overviewIds = new List<int>();
            var allUnits = await _productUnitRepository.GetAll();
            var allProducts = await _productsRepository.GetMultipleWithProjection<DTO_ProductSimplifiedModelWithAvailable>(x => productIds.Contains(x.Id));
            var allPackedItems = await _packingListItemRepository.GetMultiple(x => overviewIds.Contains(x.OrderOverviewId));
            if (orderMaterials.Any())
            {
                foreach (var item in orderMaterials)
                {
                    OrderOverviewWithPackedModel orderOverviewWithPacked = new OrderOverviewWithPackedModel();
                    orderOverviewWithPacked.Id = item.Id;
                    orderOverviewWithPacked.Qty = item.Qty;
                    orderOverviewWithPacked.Number = item.Number;
                    orderOverviewWithPacked.Description = item.Description;
                    orderOverviewWithPacked.IsPackage = item.IsPackage ?? false;
                    if (item.Unit_Id != null)
                    {
                        var unitObj = allUnits.FirstOrDefault(x => x.Id == item.Unit_Id);
                        if (unitObj != null)
                        {
                            orderOverviewWithPacked.ProductUnit_Name = unitObj.Name;
                        }

                        var productObj = allProducts.FirstOrDefault(x => x.Id == item.Product_Id);
                        if (productObj != null)
                        {
                            orderOverviewWithPacked.Product_Type = productObj.Type;
                            orderOverviewWithPacked.Product_Available = productObj.Available;
                        }
                    }
                    orderOverviewWithPacked.PackedQty = allPackedItems.Where(x => x.OrderOverviewId == item.Id).Sum(x => x.PackedQty);
                    orderOverviewWithPackedModels.Add(orderOverviewWithPacked);
                }
            }
            return orderOverviewWithPackedModels;
        }

        public async Task CopyOrder(CopyOrderModel model, Order destOrder = null)
        {
            IEnumerable<Order> allOrders = new List<Order>();
            if (model.OrderObj != null)
            {
                allOrders = new List<Order> { model.OrderObj };
            }
            else
            {
                allOrders = await _ordersRepository.GetMultiple(x => model.order_ids.Contains(x.Id));
            }
            var allOrderEquipments = await _orderEquipmentsRepository.GetMultiple(x => model.order_ids.Contains(x.Order_Id));
            var allOrderBuildings = await _orderBuildingsRepository.GetMultiple(x => model.order_ids.Contains(x.Order_Id));
            var allOrderHourPricings = await _orderHourPricingRepository.GetMultiple(x => model.order_ids.Contains(x.OrderId));

            foreach (var currentOrder in allOrders)
            {
                var item = CommonHelper.Clone(currentOrder);
                if (model.copy_as_sub_order == false)
                {
                    item.Main_Order_Id = null;
                }
                else
                {
                    List<int> orders = new List<int>();
                    orders.Add(item.Id);
                    item.Main_Order_Id = JsonConvert.SerializeObject(orders);
                }
                item.Number = await getNumber();
                item.SharePoint_Id = null;
                item.SharePoint_Link = null;
                item.CoBuilder_Folder_SharePoint_Id = string.Empty;
                item.CoBuilder_Folder_SharePoint_Link = string.Empty;
                item.Tripletex_Id = null;
                item.Tripletex_Url = null;
                item.Cordel_Id = null;
                item.ExpenseSharepoint_Id = null;
                item.ParentOfferId = null;
                item.PcKasse_Id = null;
                item.UniMicro_Id = 0;
                item.VismaBusiness_Id = null;
                item.ExpenseSharepoint_Link = null;
                item.ParentOfferId = null;
                item.ChildOfferId = null;
                item.Id = 0;
                // 
                var userId = _authServices.GetUserId();
                item.Created_On = DateTime.Now;
                item.Created_By = userId;

                item.Updated_On = DateTime.Now;
                item.Updated_By = userId;

                // sync to sharepoint
                if (string.IsNullOrEmpty(item.SharePoint_Id))
                {
                    item = await _sharePointFolderServices.SyncOrderFolder(item);
                }
                // Now CoBuilder_Folder will store on server 
                if (string.IsNullOrEmpty(item.CoBuilder_Folder_SharePoint_Id))
                {
                    item = await _sharePointFolderServices.SyncOrderCoBuilderFolder(item);
                }

                Order newOrder = null;
                if (destOrder == null)
                {
                    // Ensure PriceFromByCustomerId is set correctly when copying
                    if (item.PriceFromByCustomerId == null || item.PriceFromByCustomerId == 0)
                    {
                        if (item.InvoiceTo > 0 && item.InvoiceTo != item.CustomerId)
                        {
                            item.PriceFromByCustomerId = item.InvoiceTo;
                        }
                        else if (item.CustomerId > 0)
                        {
                            item.PriceFromByCustomerId = item.CustomerId;
                        }
                    }

                    newOrder = await _ordersRepository.Add(item);

                    await AddHistory(newOrder, $"Copied from order {currentOrder.Number}");
                }
                else
                {
                    newOrder = destOrder;

                }

                if (newOrder != null)
                {
                    if (model.copy_products)
                    {
                        await CopyOrderOverviewsToNewOrder(currentOrder, newOrder);
                    }

                    if (model.copy_equipments)
                    {
                        var orderEquipments = allOrderEquipments.Where(x => x.Order_Id == currentOrder.Id);
                        if (orderEquipments != null && orderEquipments.Count() > 0)
                        {
                            foreach (var orderEquipment in orderEquipments)
                            {
                                var newOrderEquipment = CommonHelper.Clone(orderEquipment);
                                newOrderEquipment.Order_Id = newOrder.Id;
                                newOrderEquipment.Id = 0;

                                newOrderEquipment = await _orderEquipmentsRepository.Add(newOrderEquipment);
                            }
                        }
                    }

                    if (model.copy_buildings)
                    {
                        var orderBuildings = allOrderBuildings.Where(x => x.Order_Id == currentOrder.Id);
                        if (orderBuildings != null && orderBuildings.Count() > 0)
                        {
                            foreach (var orderBuilding in orderBuildings)
                            {
                                var newOrderBuilding = CommonHelper.Clone(orderBuilding);
                                newOrderBuilding.Order_Id = newOrder.Id;
                                newOrderBuilding.Id = 0;

                                newOrderBuilding = await _orderBuildingsRepository.Add(newOrderBuilding);
                            }
                        }
                    }

                    if (model.copy_checklists)
                    {
                        bool copied = await _checklistServices.CopyChecklistsToAnotherModule((int)ModuleIdConstants.ORDER, currentOrder.Id, (int)ModuleIdConstants.ORDER, newOrder.Id);
                    }

                    if (model.copy_images)
                    {
                        var orderImages = await _orderImageRepo.GetMultiple(x => x.Order_Id == currentOrder.Id);
                        foreach (var image in orderImages)
                        {
                            var orderImage = CommonHelper.Clone(image);
                            orderImage.Id = 0;
                            orderImage.Order_Id = newOrder.Id;
                            string filePath = string.Empty;

                            if (orderImage.File_Path.StartsWith("https://"))
                            {
                                filePath = await CommonHelper.SaveImageFromUrl(orderImage.File_Path, _authServices.GetDomain());
                            }
                            else
                            {
                                string webRootPath = _configuration["FilesStorageLocation"];
                                filePath = webRootPath + orderImage.File_Path;
                            }

                            if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                            {
                                var copiedImagePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), $"{Guid.NewGuid()}.jpg");
                                CommonHelper.CopyFile(filePath, copiedImagePath, true);
                                orderImage.File_Path = await _azureBlobServices.UploadFile(copiedImagePath);
                            }

                            if (!string.IsNullOrEmpty(orderImage.File_Path))
                            {
                                await _orderImageRepo.Add(orderImage);
                            }
                        }
                    }

                    if (model.copy_folder_and_documents)
                    {
                        try
                        {
                            await _documentManagementServices.CopyFolder(currentOrder.SharePoint_Id, newOrder.SharePoint_Id, currentOrder.AzureSharePath, newOrder.AzureSharePath);
                        }
                        catch
                        {

                        }
                    }

                    await CloneEarningAndDiscountsFromAnotherOrder(newOrder.Id, currentOrder.Id);
                    await CloneFixedPricingFromAnotherOrder(newOrder.Id, currentOrder.Id);

                    //var dbName = _authServices.GetDbName();
                    //await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newOrder.Id);

                    await SendOrderNotificationFromSmsSetting(newOrder, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION);

                    await SyncOrderResourcePlannings(newOrder);

                    // send order status to project leader
                    await Task.Run(() => SendOrderStatusToProjectLeader(null, newOrder));
                    await Task.Run(() => SendOrderNotificationToResponsibleOrParticipant(null, newOrder));
                }
            }
        }

        private async Task<bool> CopyOrderOverviewsToNewOrder(Order parentOrder, Order newOrder)
        {
            var orderProducts = await _orderProductRepository.GetMultiple(x => x.OrderId == parentOrder.Id);
            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == parentOrder.Id);

            var overviewPackageContents = orderOverviews.Where(x => (x.PackageId != null || x.MainPackageId != null));
            overviewPackageContents = overviewPackageContents.OrderBy(x => x.Order_Index).ThenBy(x => x.Created_On);

            orderOverviews = orderOverviews.Where(x => (x.MainPackageId == null || x.MainPackageId == 0) && (x.PackageId == null || x.PackageId == 0));

            foreach (var offerOverviewObj in orderOverviews)
            {
                //add overview
                var neworderOverview = CommonHelper.Clone(offerOverviewObj);
                neworderOverview.Id = 0;

                if (neworderOverview.Entry_Type != Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT)
                {
                    neworderOverview.Entry_Type = Constants.ORDER_OVERVIEW_ENTRY_TYPE_PRODUCT;
                    neworderOverview.Entry_Id = 0;
                    neworderOverview.Product_Id = 0;
                }

                neworderOverview = clearOrderRowDataForOrder(neworderOverview, newOrder.Id);

                if (offerOverviewObj.Entry_Id != 0)
                {
                    var oldOrderProduct = orderProducts.FirstOrDefault(x => x.Id == offerOverviewObj.Entry_Id);
                    if (oldOrderProduct != null)
                    {
                        var newOrderProduct = CommonHelper.Clone(oldOrderProduct);
                        newOrderProduct.Id = 0;
                        newOrderProduct.OrderId = newOrder.Id;
                        newOrderProduct.OrderId = newOrder.Id;
                        newOrderProduct.Invoice_Id = null;
                        newOrderProduct.Invoice_Item_Id = null;
                        newOrderProduct.Supplier_Id = null;
                        newOrderProduct.Supplier_InvoiceId = null;
                        newOrderProduct.Supplier_InvoiceNumber = null;
                        newOrderProduct = await _orderProductRepository.Add(newOrderProduct);

                        neworderOverview.Id = 0;
                        neworderOverview.Entry_Id = newOrderProduct.Id;
                    }
                }
                if (neworderOverview.IsPackage == true)
                {
                    // copy it's nested as well!
                    await copyNestedItemFromOrderToOrder(parentOrder, overviewPackageContents, offerOverviewObj, 0, newOrder.Id, userId);
                }
                else
                {
                    neworderOverview = await _orderOverviewRepository.Add(neworderOverview);
                }
            }

            return true;
        }

        public async Task<List<OrderStatusWithTranslationText>> GetOrderStatusWithTranslationText()
        {

            var orderStatusList = await _orderStatusRepo.GetAll();
            var results = new List<OrderStatusWithTranslationText>();
            if (orderStatusList != null && orderStatusList.Any())
            {
                var conditionQueries = new List<string>();
                foreach (var offerStatus in orderStatusList)
                {
                    if (offerStatus.IsInternal == true)
                    {
                        var translationProps = offerStatus.Name.Split(".");
                        if (translationProps != null && translationProps.Any() && translationProps.Count() == 3)
                        {
                            var sectionKey = translationProps[1];
                            var key = translationProps[2];

                            var condionQuery = $"(SectionKey = '{sectionKey}' AND [Key] = '{key}')";

                            conditionQueries.Add(condionQuery);
                        }
                    }
                }

                var translationGetQuery = @"SELECT [Id]
                                                  ,[SectionKey]
                                                  ,[Key]
                                                  ,[En_Value]
                                                  ,[No_Value]
                                                  ,[Po_Value]
                                                  ,[Sw_Value]
                                              FROM [Translation]";

                if (conditionQueries.Any())
                {
                    translationGetQuery += $" Where {string.Join(" OR ", conditionQueries)}";
                }

                var parameters = new DynamicParameters();

                var translations = await _dBProcedureRepository.ExecuteCustomScript<Translation>(translationGetQuery, parameters);


                foreach (var offerStatus in orderStatusList)
                {
                    var record = JsonConvert.DeserializeObject<OrderStatusWithTranslationText>(JsonConvert.SerializeObject(offerStatus));

                    if (record.IsInternal == true)
                    {
                        if (translations != null && translations.Any())
                        {
                            var translationProps = record.Name.Split(".");
                            if (translationProps != null && translationProps.Any() && translationProps.Length == 3)
                            {
                                var sectionKey = translationProps[1];
                                var key = translationProps[2];

                                var translationObj = translations.FirstOrDefault(x => x.SectionKey == sectionKey && x.Key == translationProps[2]);
                                if (translationObj != null)
                                {
                                    record.TranslationObj = CommonHelper.ToDictionary<object>(translationObj);
                                }
                            }
                        }
                    }

                    results.Add(record);
                }
            }

            return results;
        }

        private async Task copyNestedItemFromOrderToOrder(Order order, IEnumerable<OrderOverview> overviewPackageContents, OrderOverview ownOrderOverview, int rowParentId, int targetOrderId, int userId)
        {
            var newOrderlineObj = CommonHelper.Clone(ownOrderOverview);
            newOrderlineObj.Id = 0;
            newOrderlineObj = clearOrderRowDataForOrder(newOrderlineObj, targetOrderId);

            var addedRow = await _orderOverviewRepository.Add(newOrderlineObj);
            if (rowParentId > 0)
            {
                addedRow.MainPackageId = rowParentId;
                await _orderOverviewRepository.Update(addedRow);
            }

            var children = overviewPackageContents.Where(x => x.PackageId == ownOrderOverview.Id || x.MainPackageId == ownOrderOverview.Id);

            // move nested as well!
            foreach (var childItem in children)
            {
                if (childItem.IsPackage == true)
                {
                    await copyNestedItemFromOrderToOrder(order, overviewPackageContents, childItem, addedRow.Id, targetOrderId, userId);
                }
                else
                {
                    var childItemObj = _mapper.Map<OrderOverview>(childItem);
                    childItemObj.Id = 0;
                    childItemObj = clearOrderRowDataForOrder(childItemObj, targetOrderId);
                    childItemObj.PackageId = addedRow.Id;
                    await _orderOverviewRepository.Add(childItemObj);
                }
            }
        }

        private OrderOverview clearOrderRowDataForOrder(OrderOverview neworderOverview, int orderId)
        {
            neworderOverview.Order_Id = orderId;
            neworderOverview.Created_By = userId;
            neworderOverview.Created_On = DateTime.Now;
            neworderOverview.Modified_By = userId;
            neworderOverview.Modified_On = DateTime.Now;
            neworderOverview.Invoice_Id = null;
            neworderOverview.Invoice_Item_Id = null;
            neworderOverview.IsPacked = null;
            neworderOverview.IsPackedAndStockAdjusted = null;
            neworderOverview.IsSupplierOrderCreatedByBackOrder = null;
            neworderOverview.SupplierOrderId = null;
            neworderOverview.SupplierOrderItemId = null;
            neworderOverview.Supplier_InvoiceId = null;
            neworderOverview.Supplier_InvoiceNumber = null;
            neworderOverview.Tripletex_Id = null;
            neworderOverview.Tripletex_Url = null;
            neworderOverview.VismaBusiness_Id = null;
            neworderOverview.PcKasse_Id = null;
            neworderOverview.Is_Locked = null;
            neworderOverview.RelatedInvoice_OrderOverviewId = null;
            neworderOverview.ProductionOrderId = null;
            neworderOverview.ProductionProductId = null;
            neworderOverview.ExpenseItemId = null;
            neworderOverview.EquipmentRentalProductId = null;
            neworderOverview.EquipmentRentalId = null;
            neworderOverview.Cordel_Id = null;
            neworderOverview.ExpenseId = null;
            neworderOverview.CopiedFromOrderOverviewId = null;
            neworderOverview.CopiedToOrderId = null;
            neworderOverview.SupplierOrderItemIdRef = null;
            neworderOverview.ShopifyId = null;
            neworderOverview.StockNotAdjustedDuringCredit = null;
            neworderOverview.IsFixedPriceRowForCredit = null;
            neworderOverview.AttachDataSheet = null;
            neworderOverview.GeneratedCode = null;
            neworderOverview.ShopifyId = null;
            neworderOverview.ShopifyFulFillmentOrderId = null;
            neworderOverview.ShopifyFulfillmentOrderLineItemId = null;
            neworderOverview.CommercialInvoiceId = null;
            neworderOverview.NotifiedUserForPicking = null;
            neworderOverview.DepartmentIdForPO = null;
            neworderOverview.EquipmentIdForPO = null;
            return neworderOverview;
        }

        private Order validateResponsibleStatus(Order obj)
        {
            if (!string.IsNullOrEmpty(obj.Responsible_Status))
            {
                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(obj.Responsible_Status);
                if (orderState.userid != 0)
                {
                    obj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
                else
                {
                    obj.Responsible_Status = null;
                }
            }
            else
            {
                if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
                {
                    var orderState = new OrderStateModel() { state = 2, userid = obj.Responsible_Id ?? 0 };
                    obj.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
            }
            return obj;
        }

        private async Task<int> getNumber()
        {
            var allRecords = await _ordersRepository.GetAllWithProjection<DTO_OrderSimplifiedModel>();
            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            return OrderHelper.GetNextOrderNumber(allRecords, _authServices.GetDomain(), systemConfig);
        }

        public async Task<bool> CloneEarningAndDiscountsFromBuilding(int orderId, int buildingId)
        {
            bool pricesCopiedfromBuilding = false;
            if (buildingId > 0)
            {
                var customerEarningAndDiscounts = await _buildingEarningAndDiscountRepository.GetMultiple(x => x.BuildingId == buildingId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var orderEarningAndDiscounts = new List<OrderEearningAndDiscount>();
                    foreach (var item in customerEarningAndDiscounts)
                    {
                        orderEarningAndDiscounts.Add(new OrderEearningAndDiscount()
                        {
                            OrderId = orderId,
                            ModuleType = item.ModuleType,
                            EarningOrDiscountType = item.EarningOrDiscountType,
                            GroupIds = item.GroupIds,
                            PercentageValue = item.PercentageValue
                        });
                    }

                    await _orderEarningAndDiscountRepository.AddMultiple(orderEarningAndDiscounts);
                    pricesCopiedfromBuilding = true;
                }
            }
            return pricesCopiedfromBuilding;
        }

        public async Task<bool> CloneEarningAndDiscountsFromServiceContract(int orderId, int serviceContractId)
        {
            bool pricesCopiedfromServiceContract = false;
            if (serviceContractId > 0)
            {
                var customerEarningAndDiscounts = await _serviceContractEarningAndDiscountRepository.GetMultiple(x => x.ServiceContractId == serviceContractId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var orderEarningAndDiscounts = new List<OrderEearningAndDiscount>();
                    foreach (var item in customerEarningAndDiscounts)
                    {
                        orderEarningAndDiscounts.Add(new OrderEearningAndDiscount()
                        {
                            OrderId = orderId,
                            ModuleType = item.ModuleType,
                            EarningOrDiscountType = item.EarningOrDiscountType,
                            GroupIds = item.GroupIds,
                            PercentageValue = item.PercentageValue
                        });
                    }

                    await _orderEarningAndDiscountRepository.AddMultiple(orderEarningAndDiscounts);
                    pricesCopiedfromServiceContract = true;
                }
            }
            return pricesCopiedfromServiceContract;
        }

        public async Task CloneEarningAndDiscountsFromProject(int orderId, int projectId)
        {
            if (projectId > 0)
            {
                var customerEarningAndDiscounts = await _projectEarningAndDiscountRepository.GetMultiple(x => x.ProjectId == projectId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var orderEarningAndDiscounts = new List<OrderEearningAndDiscount>();
                    foreach (var item in customerEarningAndDiscounts)
                    {
                        orderEarningAndDiscounts.Add(new OrderEearningAndDiscount()
                        {
                            OrderId = orderId,
                            ModuleType = item.ModuleType,
                            EarningOrDiscountType = item.EarningOrDiscountType,
                            GroupIds = item.GroupIds,
                            PercentageValue = item.PercentageValue
                        });
                    }

                    await _orderEarningAndDiscountRepository.AddMultiple(orderEarningAndDiscounts);
                }
            }
        }

        public async Task CloneEarningAndDiscountsFromCustomer(int orderId, int customerId, bool canOverwrite = false)
        {
            if (canOverwrite)
            {
                // Remove all entries from the customer.
                await _orderEarningAndDiscountRepository.DeleteMultiple(x => x.OrderId == orderId);
            }

            if (customerId > 0)
            {
                var customerEarningAndDiscounts = await _customerEarningAndDiscountRepository.GetMultiple(x => x.CustomerId == customerId);
                if (customerEarningAndDiscounts.Count() > 0)
                {
                    var orderEarningAndDiscounts = _mapper.Map<List<OrderEearningAndDiscount>>(customerEarningAndDiscounts);
                    foreach (var item in orderEarningAndDiscounts)
                    {
                        item.Id = 0;
                        item.OrderId = orderId;
                    }
                    await _orderEarningAndDiscountRepository.AddMultiple(orderEarningAndDiscounts);
                }
            }
        }
        public async Task CloneEarningAndDiscountsFromAnotherOrder(int targetOrderId, int sourceOrderId)
        {
            if (sourceOrderId > 0)
            {
                var sorceOrderEarningAndDiscounts = await _orderEarningAndDiscountRepository.GetMultiple(x => x.OrderId == sourceOrderId);
                if (sorceOrderEarningAndDiscounts.Any())
                {
                    var targetOrderEarningAndDiscounts = _mapper.Map<List<OrderEearningAndDiscount>>(sorceOrderEarningAndDiscounts);
                    foreach (var item in targetOrderEarningAndDiscounts)
                    {
                        item.Id = 0;
                        item.OrderId = targetOrderId;
                    }
                    await _orderEarningAndDiscountRepository.AddMultiple(targetOrderEarningAndDiscounts);
                }
            }
        }

        public async Task CloneFixedPricingFromProjectIntoOrder(int orderId, int? projectId)
        {
            if (projectId > 0)
            {
                var projectFixedPricings = await _projectFixedPricingRepository.GetMultiple(x => x.ProjectId == projectId);
                if (projectFixedPricings != null && projectFixedPricings.Any())
                {
                    var orderFixedPricings = new List<OrderHourPricing>();
                    foreach (var projectHourPricing in projectFixedPricings)
                    {
                        var orderFixedPricing = new OrderHourPricing()
                        {
                            OrderId = orderId,
                            Type = projectHourPricing.Type,
                            ProductId = projectHourPricing.ProductId,
                            WorkTypeId = projectHourPricing.WorkTypeId,
                            SalePrice = projectHourPricing.SalePrice
                        };
                        orderFixedPricings.Add(orderFixedPricing);
                    }

                    await _orderHourPricingRepository.AddMultiple(orderFixedPricings);
                }
            }
        }

        public async Task CloneFixedPricingFromCustomerIntoOrder(int orderId, int? customerId, bool canOverwrite = false)
        {
            if (canOverwrite)
            {
                // Remove all entries from the customer.
                await _orderHourPricingRepository.DeleteMultiple(x => x.OrderId == orderId);
            }

            if (customerId > 0)
            {
                var customerFixedPricings = await _customerFixedPricingRepository.GetMultiple(x => x.CustomerId == customerId);
                if (customerFixedPricings != null && customerFixedPricings.Any())
                {
                    var orderFixedPricings = new List<OrderHourPricing>();
                    foreach (var customerFixedPricing in customerFixedPricings)
                    {
                        var orderFixedPricing = new OrderHourPricing()
                        {
                            OrderId = orderId,
                            Type = customerFixedPricing.Type,
                            ProductId = customerFixedPricing.ProductId,
                            WorkTypeId = customerFixedPricing.WorkTypeId,
                            SalePrice = customerFixedPricing.SalePrice
                        };
                        orderFixedPricings.Add(orderFixedPricing);
                    }

                    await _orderHourPricingRepository.AddMultiple(orderFixedPricings);
                }
            }
        }

        public async Task CloneFixedPricingFromAnotherOrder(int targetOrderId, int? sourceOrderId)
        {
            if (sourceOrderId > 0)
            {
                var sourceOrderFixedPricings = await _orderHourPricingRepository.GetMultiple(x => x.OrderId == sourceOrderId);
                if (sourceOrderFixedPricings != null && sourceOrderFixedPricings.Any())
                {
                    var targetOrderFixedPricings = new List<OrderHourPricing>();
                    foreach (var customerFixedPricing in sourceOrderFixedPricings)
                    {
                        var orderFixedPricing = new OrderHourPricing()
                        {
                            OrderId = targetOrderId,
                            Type = customerFixedPricing.Type,
                            ProductId = customerFixedPricing.ProductId,
                            WorkTypeId = customerFixedPricing.WorkTypeId,
                            SalePrice = customerFixedPricing.SalePrice
                        };
                        targetOrderFixedPricings.Add(orderFixedPricing);
                    }

                    await _orderHourPricingRepository.AddMultiple(targetOrderFixedPricings);
                }
            }
        }

        public async Task AddHistory(Order obj, string comments = null, string recipients = null, string mailId = null)
        {
            if (string.IsNullOrEmpty(comments))
            {
                comments = "Updated";
            }
            OrderHistory orderHistory = new OrderHistory
            {
                OrderId = obj.Id,
                Status = obj.Status,
                UpdatedOn = DateTime.Now,
                Comments = comments,
                UpdatedBy = _authServices.GetUserId(),
                Recipients = recipients,
                MailId = mailId
            };
            await _orderHistoriesRepository.Add(orderHistory);
        }

        public async Task SyncOrderResourcePlannings(Order order)
        {
            if (order.StartDate != null)
            {
                var allResourcePlannings = await _resourcePlanningRepository.GetMultiple(x => x.OrderId == order.Id);
                var updatedResourcePlanningIds = new List<int>();

                if (order.OccurOnSpecificDays == true)
                {
                    var orderPlans = await _orderPlanRepository.GetMultiple(x => x.OrderId == order.Id);
                    if (orderPlans != null && orderPlans.Any())
                    {
                        foreach (var item in orderPlans)
                        {
                            var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.EmployeeId == item.EmployeeId && x.DateOn.Date == item.DateOn.Date);
                            if (resourcePlanObj != null)
                            {
                                resourcePlanObj.StartAt = item.StartAt;
                                resourcePlanObj.EndAt = item.EndAt;

                                resourcePlanObj = await _resourcePlanningRepository.Update(resourcePlanObj);
                                
                                updatedResourcePlanningIds.Add(resourcePlanObj.Id);
                            } else
                            {
                                resourcePlanObj = new ResourcePlanning();

                                resourcePlanObj.DateOn = item.DateOn;
                                resourcePlanObj.EmployeeId = item.EmployeeId ?? 0;
                                resourcePlanObj.StartAt = item.StartAt;
                                resourcePlanObj.EndAt = item.EndAt;

                                resourcePlanObj = await _resourcePlanningRepository.Add(resourcePlanObj);

                                updatedResourcePlanningIds.Add(resourcePlanObj.Id);
                            }
                        }

                    }  else
                    {
                        await _resourcePlanningRepository.DeleteMultiple(x => x.OrderId == order.Id);
                    }

                } else
                {
                    var orderUserIds = await getInvolvedEmployeesIdsFromOrder(order);
                    if (orderUserIds != null && orderUserIds.Any())
                    {
                        var startDate = order.StartDate;
                        var endDate = order.EndDate;

                        if (endDate == null)
                        {
                            endDate = startDate;
                        }

                        if (startDate.Value.Date <= endDate.Value.Date)
                        {

                            var users = await _usersRepository.GetMultiple(x => orderUserIds.Contains(x.Id));

                            if (users != null && users.Any())
                            {

                                var allDates = CommonHelper.GetAllBetweenDates((DateTime)startDate, (DateTime)endDate);
                                if (allDates != null && allDates.Any())
                                {
                                    foreach (var item in allDates)
                                    {
                                        foreach (var user in users)
                                        {
                                            var resourcePlanObj = allResourcePlannings.FirstOrDefault(x => x.OrderId == order.Id && x.EmployeeId == user.Id && x.DateOn.Date == item.Date);
                                            if (resourcePlanObj != null)
                                            {
                                                resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
                                                resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

                                                resourcePlanObj = await _resourcePlanningRepository.Update(resourcePlanObj);

                                                updatedResourcePlanningIds.Add(resourcePlanObj.Id);
                                            }
                                            else
                                            {
                                                resourcePlanObj = new ResourcePlanning();
                                                resourcePlanObj.DateOn = item.Date.Date;

                                                resourcePlanObj.StartAt = !string.IsNullOrEmpty(order.StartAt) ? order.StartAt : "07:00";
                                                resourcePlanObj.EndAt = !string.IsNullOrEmpty(order.EndAt) ? order.EndAt : "15:00";

                                                resourcePlanObj.OrderId = order.Id;
                                                resourcePlanObj.EmployeeId = user.Id;

                                                resourcePlanObj = await _resourcePlanningRepository.Add(resourcePlanObj);

                                                updatedResourcePlanningIds.Add(resourcePlanObj.Id);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                

                if (updatedResourcePlanningIds != null && updatedResourcePlanningIds.Any())
                {
                    // 
                    var unUsedResourcePlanIds = new List<int>();
                    foreach (var resourcePlan in allResourcePlannings)
                    {
                        if (!updatedResourcePlanningIds.Contains(resourcePlan.Id))
                        {
                            unUsedResourcePlanIds.Add(resourcePlan.Id);
                        }
                    }
                    if (unUsedResourcePlanIds != null && unUsedResourcePlanIds.Any())
                    {
                        await _resourcePlanningRepository.DeleteMultiple(x => unUsedResourcePlanIds.Contains(x.Id));
                    }
                }
            }
        }

        private async Task<List<int>> getInvolvedEmployeesIdsFromOrder(Order order)
        {
            var orderUserIds = new List<int>();

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            var includeProjectLeaderAlsoInMyOrders = (systemConfig != null && systemConfig.Include_ProjectLeader_Also_In_MyOrders == true);

            if (!string.IsNullOrEmpty(order.Responsible_Status))
            {
                var responsible = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
                if (responsible != null && responsible.state == 2)  // #20233: 2 - ongoing state
                {

                }
                orderUserIds.Add(order.Responsible_Id ?? 0);
            }

            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var participants = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (participants != null && participants.Any())
                {
                    var ongoingParticipants = participants.Where(x => x.state == 2).Select(x => x.userid); // #20233: 2 - ongoing state
                    orderUserIds.AddRange(ongoingParticipants);
                }
            }

            if (includeProjectLeaderAlsoInMyOrders && (order.ProjectLead_Id != null && order.ProjectLead_Id > 0))
            {
                orderUserIds.Add(order.ProjectLead_Id ?? 0);
            }

            return orderUserIds;
        }

        private async Task manageParticipantStates(Order order)
        {
            var existingObjsEnumList = await _orderParticipantStatusRepository.GetMultiple(x => x.OrderId == order.Id);
            var existingObjs = existingObjsEnumList.ToList();
            List<int> addedUserIds = new List<int>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (orderStates != null)
                {
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.userid != 0)
                        {
                            addedUserIds.Add(orderState.userid);
                            var existingObj = existingObjs.FirstOrDefault(x => x.UserId == orderState.userid && x.State == orderState.state);
                            if (existingObj == null)
                            {
                                existingObj = new OrderParticipantStatu();
                                existingObj.UserId = orderState.userid;
                                existingObj.OrderId = order.Id;
                                existingObj.State = orderState.state;
                                existingObj = await _orderParticipantStatusRepository.Add(existingObj);
                                existingObjs.Add(existingObj);
                            }
                            else
                            {
                                existingObj.State = orderState.state;
                                await _orderParticipantStatusRepository.Update(existingObj);
                            }
                        }
                    }
                }

            }

            var deletableObjs = existingObjs.Where(x => !addedUserIds.Contains(x.UserId));
            foreach (var item in deletableObjs)
            {
                await _orderParticipantStatusRepository.Delete(item);
            }
        }

        public async Task<List<int>> CreateOrderFromEquipments(CreateOrderFromEquipmentsModel model)
        {
            List<int> createdOrderIds = new List<int>();
            var createdOrders = new List<Order>();
            if (model != null && model.EquipmentIds.Any())
            {
                var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                if (nokCurrency == null) nokCurrency = new CurrencyList();

                var allEquipments = await _equipmentRepository.GetMultiple(x => model.EquipmentIds.Contains(x.Id));
                var equipmentCustomerIds = allEquipments.Where(x => x.Customer_Id != null && x.Customer_Id > 0).Select(x => x.Customer_Id ?? 0);


                OrderType defaultType = null;

                if (model.OrderTypeId != null && model.OrderTypeId > 0)
                {
                    defaultType = await _orderTypesRepository.GetById(model.OrderTypeId ?? 0);
                }

                if (defaultType == null)
                {
                    defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault == true);
                }

                var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault == true);
                var defaultOrderStandard = await _orderStandardRepository.GetSingle(x => x.IsDefault == true);
                var allCustomers = await _customersRepository.GetAll(); // x => equipmentCustomerIds.Contains(x.Id)

                var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
                var equipmentAsMachineEnabled = false;
                if (systemConfig != null)
                {
                    equipmentAsMachineEnabled = systemConfig.Equipment_As_Machine ?? false;
                }
                var allFabricates = new List<EquipmentFabricate>().AsEnumerable();
                var allModels = new List<EquipmentModel>().AsEnumerable();
                var transltionObjsForDescription = new List<Translation>().AsEnumerable();

                if (equipmentAsMachineEnabled)
                {
                    allFabricates = await _equipmentFabricateRepository.GetAll();
                    allModels = await _equipmentModelRepository.GetAll();
                    transltionObjsForDescription = await _translationRepo.GetMultiple(x => (x.SectionKey == "equipment" && x.Key == "serialNumber")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "hourmeter")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "producer")
                                                                                                            || (x.SectionKey == "products" && x.Key == "model")
                                                                                                            || (x.SectionKey == "equipment" && x.Key == "pnr"));
                }

                foreach (var equipment in allEquipments)
                {
                    Order obj = new Order();


                    Customer customerObj = null;

                    obj = await mapOrderDefautltFields(equipment.Customer_Id ?? 0, obj, allCustomers, nokCurrency, defaultCategory, defaultOrderStandard, defaultType);

                    if (model.OrderStartDate != null)
                    {
                        obj.StartDate = model.OrderStartDate;
                    }

                    obj = validateOrderParticipantAndResponsible(obj);

                    if (model.SetOrderDateFromInspectionDue == true)
                    {
                        var equipmentInspectionDetail = await _equipmentInspectionRepository.GetSingle(x => x.EquipmentId == equipment.Id && x.ControlTypeId == model.ControlTypeId);
                        if (equipmentInspectionDetail != null)
                        {
                            obj.StartDate = equipmentInspectionDetail.CalculatedNextVisitDate;
                            obj.EndDate = obj.StartDate;
                        }
                    }

                    //sync to sharepoint
                    obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                    //var userObj = _usersRepository.GetById(userId);
                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                        }
                    }

                    if (obj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                    {
                        if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                        {
                            obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                        }
                    }


                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                    {
                        obj.UserWhoChangedToControlled = userId;
                    }

                    if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                    {
                        obj.CompletedBy = userId;
                        obj.CompletedOn = DateTime.Now;
                    }

                    obj = await _syncForIntegrations.On_OrderCreate(obj);

                    if (equipmentAsMachineEnabled)
                    {
                        obj.Description = await GetOrderEquipmentDescriptionContent(0, equipment.Id);
                    }

                    if (model.ResponsibleId != null && model.ResponsibleId > 0)
                    {
                        model.ResponsibleId = model.ResponsibleId;

                        var orderStateModel = new OrderStateModel() { state = 2, userid = model.ResponsibleId ?? 0 };

                        obj.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                    }


                    var blacklistedCustomer = await checkCustomerBlackListed(obj.CustomerId);
                    if (!blacklistedCustomer)
                    {

                        obj.PriceFromByCustomerId = obj.CustomerId;
                        var newObj = await _ordersRepository.Add(obj);

                        if (newObj.Project_Id > 0)
                        {
                            var projectObj = await _projectsRepository.GetById(newObj.Project_Id ?? 0);
                            if (projectObj != null)
                            {
                                newObj.HasFixedPrice = projectObj.HasFixedPrice;
                                newObj.IsHourlyBased = projectObj.IsHourlyBased;
                                newObj.PriceFromByCustomerId = newObj.CustomerId;
                                newObj = await _ordersRepository.Update(newObj);
                            }
                            // clone the earnings and discounts from project
                            await CloneEarningAndDiscountsFromProject(newObj.Id, newObj.Project_Id ?? 0);
                            await CloneFixedPricingFromProjectIntoOrder(newObj.Id, newObj.Project_Id ?? 0);
                        }
                        else if (newObj.CustomerId > 0)
                        {
                            if (customerObj != null)
                            {
                                newObj.HasFixedPrice = customerObj.HasFixedPrice;
                                newObj.IsHourlyBased = customerObj.IsHourlyBased;
                                newObj.PriceFromByCustomerId = newObj.CustomerId;
                                newObj = await _ordersRepository.Update(newObj);
                            }
                            await CloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.CustomerId);
                            await CloneFixedPricingFromCustomerIntoOrder(newObj.Id, newObj.CustomerId);
                        }

                        //do auto add products
                        await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, null);

                        createdOrders.Add(newObj);
                        createdOrderIds.Add(newObj.Id);

                        //add orderequipment relation
                        OrderEquipment orderEquipment = new OrderEquipment();
                        orderEquipment.Order_Id = newObj.Id;
                        orderEquipment.Equipment_Id = equipment.Id;
                        await _orderEquipmentsRepository.Add(orderEquipment);

                        //add orderfacilityaddress relation
                        if (equipment.Building_Id != null && equipment.Building_Id != 0)
                        {
                            OrderBuilding building = new OrderBuilding();
                            building.Order_Id = newObj.Id;
                            building.Building_Id = (int)equipment.Building_Id;
                            await _orderBuildingsRepository.Add(building);
                        }

                        if (model.IncludeProducts == true && !equipment.AvailableForRental)//add this if only it is not available for rental
                        {
                            var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                            //include the equipment products to orderoverview
                            await _orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                        }

                        //var dbName = _authServices.GetDbName();
                        //await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

                        //add history
                        await AddHistory(newObj, "Created from equipment");

                        await SendOrderNotificationFromSmsSetting(newObj, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION);

                        if (model.CreateInspection == true)
                        {
                            // create default checklists
                            if (model.SetInspectionDateFromInspectionDue == true)
                            {
                                var equipmentInspectionDetail = await _equipmentInspectionRepository.GetSingle(x => x.EquipmentId == equipment.Id && x.ControlTypeId == model.ControlTypeId);
                                if (equipmentInspectionDetail != null)
                                {
                                    model.InspectionDate = equipmentInspectionDetail.CalculatedNextVisitDate;
                                }
                            }
                            await _inspectionServices.CreateInspectionsFromOrder(new List<Order>() { newObj }, model.ControlTypeId ?? 0, model.InspectionDate, model.InspectionBy, (model.WorkTypeId ?? 0));
                        }
                    }
                }
            }

                
            return createdOrderIds;
        }

        public async Task<Order> mapOrderDefautltFields(int customerId, Order obj, IEnumerable<Customer> allCustomers, 
            CurrencyList nokCurrency, OrderCategory defaultCategory, OrderStandard defaultOrderStandard, OrderType defaultType)
        {
            obj.Name = String.Empty;

            obj.StartDate = DateTime.Now;
            obj.OrderDate = DateTime.Now;
            obj.EndDate = obj.StartDate;
            obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
            obj.ProjectLead_Id = _authServices.GetUserId();

            obj.Updated_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Created_On = DateTime.Now;
            obj.Number = await getNumber();

            if (customerId > 0)
            {
                obj.CustomerId = customerId;
                if (obj.CustomerId > 0)
                {
                    var customerObj = allCustomers.FirstOrDefault(x => x.Id == obj.CustomerId);
                    if (customerObj != null)
                    {
                        // Address
                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                        if (customerAddresses != null && customerAddresses.Any())
                        {
                            var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault == true);
                            if (defaultAddress == null)
                            {
                                defaultAddress = customerAddresses.FirstOrDefault();
                            }
                            if (defaultAddress != null)
                            {
                                var addressProps = new List<string>() { defaultAddress.Address1, defaultAddress.Address2, defaultAddress.City, defaultAddress.PostCode };
                                addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                                // obj.Address = String.Join(", ", addressProps.ToArray());

                                obj.DeliveryAddress = defaultAddress.Id;
                                obj.ProjectAddressId = defaultAddress.Id;
                            }
                        }
                        // we don't have the address field any more
                        //else
                        //{

                        //    var addressProps = new List<string>() { customerObj.Address, customerObj.City, customerObj.PostCode };
                        //    addressProps = addressProps.FindAll(x => !string.IsNullOrEmpty(x));
                        //    obj.Address = String.Join(", ", addressProps.ToArray());
                        //}


                        obj.CustomerPhone = customerObj.Phone;
                        obj.CustomerPhone_Dialcode = customerObj.Phone_Dialcode;
                        obj.CustomerEmail = customerObj.Email;
                        if (customerObj.CurrencyId != null && customerObj.CurrencyId > 0)
                        {
                            obj.InvoiceCurrencyId = customerObj.CurrencyId;
                        }
                        else
                        {
                            obj.InvoiceCurrencyId = nokCurrency.Id;
                        }

                        // payment term
                        if (customerObj.Company_Id > 0)
                        {
                            var invoiceCustomerObj = allCustomers.FirstOrDefault(x => x.Id == customerObj.Company_Id);
                            if (invoiceCustomerObj != null)
                            {
                                obj.Payment_Term = invoiceCustomerObj.PaymentTerm;

                                obj.InvoiceTo = invoiceCustomerObj.Id;
                            }
                            else
                            {
                                obj.Payment_Term = customerObj.PaymentTerm;
                            }
                        }

                        // payment method
                        obj.PaymentMethod = customerObj.PaymentMethod;
                        obj.Payment_Term = customerObj.PaymentTerm;

                        // invoice rental period
                        obj.RentalInvoicePeriod = customerObj.RentalInvoicePeriod;

                        // Set default contact
                        var defaultContact = await _contactRepository.GetSingle(x => x.Customer_Id == customerObj.Id && x.Id != 0);
                        if (defaultContact != null)
                        {
                            obj.Contact_Id = defaultContact.Id;
                        }
                    }
                }
                else
                {
                    obj.InvoiceCurrencyId = nokCurrency.Id;
                }
            }

            if (defaultType != null)
            {
                obj.Type_Id = defaultType.Id;
            }

            if (defaultCategory != null)
            {
                obj.Category_Id = defaultCategory.Id;
            }

            if (defaultOrderStandard != null)
            {
                obj.Standard_Id = defaultOrderStandard.Id;
            }

            obj = validateOrderParticipantAndResponsible(obj);

            return obj;
        }

        public async Task<Order> CreateSingleOrderFromEquipments(CreateOrderFromEquipmentsModel model)
        {
            Order createdOrder = null;
            if (model != null && model.EquipmentIds != null && model.EquipmentIds.Any())
            {
                var allEquipments = await _equipmentRepository.GetMultiple(x => x.Customer_Id != null && x.Customer_Id > 0 && model.EquipmentIds.Contains(x.Id));

                if (allEquipments != null && allEquipments.Any())
                {

                    var equipmentCustomerIds = allEquipments.Where(x => x.Customer_Id != null && x.Customer_Id > 0).Select(x => x.Customer_Id ?? 0);

                    var defaultCurrency = await _currencyServices.GetDefaultCurrency();
                    var nokCurrency = await _currencyListRepository.GetSingle(x => x.Name == defaultCurrency);
                    if (nokCurrency == null) nokCurrency = new CurrencyList();

                    OrderType defaultType = null;

                    if (model.OrderTypeId != null && model.OrderTypeId > 0)
                    {
                        defaultType = await _orderTypesRepository.GetById(model.OrderTypeId ?? 0);
                    }

                    if (defaultType == null)
                    {
                        defaultType = await _orderTypesRepository.GetSingle(x => x.IsDefault == true);
                    }

                    var defaultCategory = await _orderCategoriesRepository.GetSingle(x => x.IsDefault == true);
                    var defaultOrderStandard = await _orderStandardRepository.GetSingle(x => x.IsDefault == true);
                    var allCustomers = await _customersRepository.GetAll(); // x => equipmentCustomerIds.Contains(x.Id)

                    var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
                    var equipmentAsMachineEnabled = false;
                    if (systemConfig != null)
                    {
                        equipmentAsMachineEnabled = systemConfig.Equipment_As_Machine ?? false;
                    }
                    var allFabricates = new List<EquipmentFabricate>().AsEnumerable();
                    var allModels = new List<EquipmentModel>().AsEnumerable();
                    var transltionObjsForDescription = new List<Translation>().AsEnumerable();

                    if (equipmentAsMachineEnabled)
                    {
                        allFabricates = await _equipmentFabricateRepository.GetAll();
                        allModels = await _equipmentModelRepository.GetAll();
                        transltionObjsForDescription = await _translationRepo.GetMultiple(x => (x.SectionKey == "equipment" && x.Key == "serialNumber")
                                                                                                                || (x.SectionKey == "equipment" && x.Key == "hourmeter")
                                                                                                                || (x.SectionKey == "equipment" && x.Key == "producer")
                                                                                                                || (x.SectionKey == "products" && x.Key == "model")
                                                                                                                || (x.SectionKey == "equipment" && x.Key == "pnr"));
                    }

                    var equipmentsFroupedByCustomer = allEquipments.GroupBy(x => x.Customer_Id);

                    foreach (var groupedEquipment  in equipmentsFroupedByCustomer)
                    {
                        var customerEquipments = groupedEquipment.ToList();

                        Order obj = new Order();

                        var customerId = groupedEquipment.Key ?? 0;
                        Customer customerObj = await _customersRepository.GetById(customerId);

                        obj = await mapOrderDefautltFields(customerId, obj, allCustomers, nokCurrency, defaultCategory, defaultOrderStandard, defaultType);

                        if (model.OrderStartDate != null)
                        {
                            obj.StartDate = model.OrderStartDate;
                        }

                        obj.Name = String.Empty;

                        obj = validateOrderParticipantAndResponsible(obj);

                        //sync to sharepoint
                        obj = await _sharePointFolderServices.SyncOrderFolder(obj); //commenting as asked in task 8670, to create only during doc uploading

                        //var userObj = _usersRepository.GetById(userId);
                        if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                        {
                            if ((obj.Responsible_Id != null && obj.Responsible_Id != 0) || !string.IsNullOrEmpty(obj.Participant))
                            {
                                obj.Status = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                            }
                        }

                        if (obj.Status != Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED || obj.Status == null)
                        {
                            if ((obj.Responsible_Id == null || obj.Responsible_Id == 0) && string.IsNullOrEmpty(obj.Participant))
                            {
                                obj.Status = Constants.CUSTOMER_ORDER_STATUS_TO_BE_ASSIGNED;
                            }
                        }


                        if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_CONTROLLED)
                        {
                            obj.UserWhoChangedToControlled = userId;
                        }

                        if (obj.Status == Constants.CUSTOMER_ORDER_STATUS_COMPLETED)
                        {
                            obj.CompletedBy = userId;
                            obj.CompletedOn = DateTime.Now;
                        }

                        if (model.ResponsibleId != null && model.ResponsibleId > 0)
                        {
                            model.ResponsibleId = model.ResponsibleId;

                            var orderStateModel = new OrderStateModel() { state = 2, userid = model.ResponsibleId ?? 0 };

                            obj.Responsible_Status = JsonConvert.SerializeObject(orderStateModel);
                        }

                        obj = await _syncForIntegrations.On_OrderCreate(obj);

                        var blacklistedCustomer = await checkCustomerBlackListed(obj.CustomerId);
                        if (!blacklistedCustomer)
                        {
                            var newObj = await _ordersRepository.Add(obj);
                            createdOrder = newObj;

                            if (newObj.Project_Id > 0)
                            {
                                var projectObj = await _projectsRepository.GetById(newObj.Project_Id ?? 0);
                                if (projectObj != null)
                                {
                                    newObj.HasFixedPrice = projectObj.HasFixedPrice;
                                    newObj.IsHourlyBased = projectObj.IsHourlyBased;
                                    newObj.PriceFromByCustomerId = newObj.CustomerId;
                                    newObj = await _ordersRepository.Update(newObj);
                                }
                                // clone the earnings and discounts from project
                                await CloneEarningAndDiscountsFromProject(newObj.Id, newObj.Project_Id ?? 0);
                                await CloneFixedPricingFromProjectIntoOrder(newObj.Id, newObj.Project_Id ?? 0);
                            }
                            else if (newObj.CustomerId > 0)
                            {
                                if (customerObj != null)
                                {
                                    newObj.HasFixedPrice = customerObj.HasFixedPrice;
                                    newObj.IsHourlyBased = customerObj.IsHourlyBased;
                                    newObj.PriceFromByCustomerId = newObj.CustomerId;
                                    newObj = await _ordersRepository.Update(newObj);
                                }
                                await CloneEarningAndDiscountsFromCustomer(newObj.Id, newObj.CustomerId);
                                await CloneFixedPricingFromCustomerIntoOrder(newObj.Id, newObj.CustomerId);
                            }

                            //do auto add products
                            await _orderOverviewServices.AutoAddProductsToOrderOnCreation(newObj, null);
                        
                            //add orderfacilityaddress relation
                            var newlyRelatedBuildingIds = new List<int>();
                        
                            foreach (var equipment in customerEquipments)
                            {
                                if (equipmentAsMachineEnabled)
                                {
                                    obj.Description = await GetOrderEquipmentDescriptionContent(0, equipment.Id);
                                }

                                //add orderequipment relation
                                OrderEquipment orderEquipment = new OrderEquipment();
                                orderEquipment.Order_Id = newObj.Id;
                                orderEquipment.Equipment_Id = equipment.Id;
                                await _orderEquipmentsRepository.Add(orderEquipment);

                                if (equipment.Building_Id != null && equipment.Building_Id != 0)
                                {
                                    // #23666 avoid duplicate relations
                                    if (!newlyRelatedBuildingIds.Contains(equipment.Building_Id ?? 0))
                                    {
                                        var orderBuilding = new OrderBuilding
                                        {
                                            Order_Id = newObj.Id,
                                            Building_Id = equipment.Building_Id ?? 0
                                        };
                                        orderBuilding = await _orderBuildingsRepository.Add(orderBuilding);

                                        newlyRelatedBuildingIds.Add(orderBuilding.Building_Id);
                                    }
                                }

                                if (model.IncludeProducts == true && !equipment.AvailableForRental)//add this if only it is not available for rental
                                {
                                    var allProducts = await _productsRepository.GetAllWithProjection<DTO_ProductSimplifiedModelWithPriceAndSupplierId>();
                                    //include the equipment products to orderoverview
                                    await _orderOverviewServices.AddProductsToOrderFromEquipment(equipment.Id, newObj.Id, allProducts.ToList(), userId);
                                }

                                CreateOrderFromEquipmentsModel payload = new CreateOrderFromEquipmentsModel()
                                {
                                    EquipmentIds = new List<int>() { equipment.Id },
                                    ControlTypeId = model.ControlTypeId ?? 0,
                                    OrderId = newObj.Id
                                };

                                // create default checklists
                                await _inspectionServices.CreateInspectionsFromEquipment(payload);
                            }

                            //var dbName = _authServices.GetDbName();
                            //await _notificationHangfireServices.CreateJobForBankGuaranteeReminder(dbName, newObj.Id);

                            //add history
                            await AddHistory(newObj, "Created from equipment");

                            await SendOrderNotificationFromSmsSetting(newObj, Constants.SMS_SETTING_NOTIFY_AT_ORDER_CREATION);
                        }

                    }
                }
            }

            return createdOrder;
        }

        public async Task<string> GetOrderEquipmentDescriptionContent(int order_id, int equipmentId)
        {
            var description = string.Empty;
            var templateContent = await _textTemplateRepository.GetSingle(x => x.Action == "equipment_order_description");
            if (templateContent != null)
            {
                description = templateContent.Content ?? string.Empty;
            }

            if (equipmentId == 0 && order_id > 0)
            {
                var firstOrderEquipment = await _orderEquipmentsRepository.GetSingle(x => x.Order_Id == order_id);
                if (firstOrderEquipment != null)
                {
                    equipmentId = firstOrderEquipment.Equipment_Id;
                }
            }

            var moduleFields = _moduleServices.GetModulePlaceholders((int)ModuleIdConstants.EQUIPMENT);
            if (moduleFields != null && moduleFields.Any())
            {
                var moduleFieldValues = await _moduleServices.GetModuleRecordPlaceholderValues((int)ModuleIdConstants.EQUIPMENT, equipmentId, 0, new Dictionary<string, string>());

                foreach (var moduleField in moduleFields)
                {
                    string placeholder = "{" + moduleField.Name + "}";
                    if (description.Contains(placeholder))
                    {
                        var keyValuePair = moduleFieldValues.FirstOrDefault(x => x.Key == moduleField.Name);
                        var valueToSet = keyValuePair.Value != null ? keyValuePair.Value.ToString() : "";
                        valueToSet = valueToSet.Replace(System.Environment.NewLine, "<br/>");
                        description = description.Replace(placeholder, valueToSet);
                    }
                }
            }

            return description;
        }

        public Order validateOrderParticipantAndResponsible(Order order)
        {
            if (order.Participant == "[]" || string.IsNullOrEmpty(order.Participant))
            {
                order.Participant = null;
            }

            List<OrderStateModel> participants_status = new List<OrderStateModel>();
            if (!string.IsNullOrEmpty(order.Participant_Status))
            {
                var orderStates = JsonConvert.DeserializeObject<List<OrderStateModel>>(order.Participant_Status);
                if (orderStates != null && orderStates.Any())
                {
                    orderStates = orderStates.Where(x => x.userid != 0).ToList();
                    foreach (var orderState in orderStates)
                    {
                        if (orderState.state == 0) orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING; 
                        participants_status.Add(new OrderStateModel()
                        {
                            userid = orderState.userid,
                            state = orderState.state
                        });
                    }
                }
            }

            if (participants_status.Any())
            {
                order.Participant_Status = JsonConvert.SerializeObject(participants_status);
                order.Participant = JsonConvert.SerializeObject(participants_status.Select(x => x.userid));
            }
            else
            {
                order.Participant_Status = null;
                order.Participant = null;
            }

            if (!string.IsNullOrEmpty(order.Responsible_Status))
            {
                var orderState = JsonConvert.DeserializeObject<OrderStateModel>(order.Responsible_Status);
                if (orderState.userid != 0)
                {
                    if (orderState.state == 0) orderState.state = Constants.CUSTOMER_ORDER_STATUS_ON_GOING;
                    order.Responsible_Status = JsonConvert.SerializeObject(orderState);
                }
                else
                {
                    order.Responsible_Status = null;
                }
            }

            return order;
        }


        public bool CheckIsResponsibleOrParticipantModified(Order oldOrder, Order newObj)
        {
            oldOrder = validateOrderParticipantAndResponsible(oldOrder);
            newObj = validateOrderParticipantAndResponsible(newObj);

            bool isResponsibleModified = IsResponsibleStatusModified(oldOrder.Responsible_Status, newObj.Responsible_Status);
            bool isParticipantModified = IsParticipantStatusModified(oldOrder.Participant_Status, newObj.Participant_Status);

            return isResponsibleModified || isParticipantModified;
        }

        // Method to check if Responsible Status is modified
        public bool IsResponsibleStatusModified(string oldStatus, string newStatus)
        {
            var oldResponsible = !string.IsNullOrEmpty(oldStatus) ? JsonConvert.DeserializeObject<OrderStateModel>(oldStatus) : null;
            var newResponsible = !string.IsNullOrEmpty(newStatus) ? JsonConvert.DeserializeObject<OrderStateModel>(newStatus) : null;

            return (oldResponsible == null && newResponsible != null) ||
                   (oldResponsible != null && newResponsible == null) ||
                   (oldResponsible != null && newResponsible != null &&
                    (oldResponsible.userid != newResponsible.userid || oldResponsible.state != newResponsible.state));
        }

        // Method to check if Participant Status is modified
        public bool IsParticipantStatusModified(string oldStatus, string newStatus)
        {
            var oldParticipants = !string.IsNullOrEmpty(oldStatus) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(oldStatus) : null;
            var newParticipants = !string.IsNullOrEmpty(newStatus) ? JsonConvert.DeserializeObject<List<OrderStateModel>>(newStatus) : null;

            if ((oldParticipants == null && newParticipants != null) ||
                (oldParticipants != null && newParticipants == null))
            {
                return true;
            }

            if (oldParticipants != null && newParticipants != null)
            {
                return oldParticipants.Count != newParticipants.Count ||
                       !oldParticipants.All(op => newParticipants.Any(np => CompareOrderStateModels(op, np)));
            }

            return false;
        }

        // Private method to compare two OrderStateModel objects
        private bool CompareOrderStateModels(OrderStateModel x, OrderStateModel y)
        {
            return x != null && y != null && x.userid == y.userid && x.state == y.state;
        }

        public async Task CreateDefaultChecklistsForOrders(List<Order> orders)
        {
            try
            {
                if (orders != null && orders.Any())
                {
                    var allChecklists = await _checklistRepository.GetAll();
                    foreach (Order order in orders)
                    {
                        if (order != null && order.ChecklistDefaultId != null && order.ChecklistDefaultId > 0)
                        {
                            var defaultChecklists = new List<CheckList>();

                            foreach (var checklist in allChecklists)
                            {
                                try
                                {
                                    if (!string.IsNullOrEmpty(checklist.ChecklistDefaultIds) && checklist.ChecklistDefaultIds != "[]")
                                    {
                                        var parsedDefaultIds = JsonConvert.DeserializeObject<List<int>>(checklist.ChecklistDefaultIds);
                                        if (parsedDefaultIds != null && parsedDefaultIds.Any() && parsedDefaultIds.Contains(order.ChecklistDefaultId ?? 0))
                                        {
                                            defaultChecklists.Add(checklist);
                                        }
                                    }
                                }
                                catch
                                {

                                }
                            }

                            // defaultChecklists = _checklistRepository.GetMultiple(x => x.ChecklistDefaultId != null && x.ChecklistDefaultId == order.ChecklistDefaultId);
                            if (defaultChecklists != null && defaultChecklists.Any())
                            {
                                var checklistBulkSaveModel = new List<ChecklistAPISaveModel>() { };
                                foreach (var checklist in defaultChecklists)
                                {
                                    checklistBulkSaveModel.Add(new ChecklistAPISaveModel()
                                    {
                                        Form_Id = checklist.Form_Id,
                                        Data = "{}"
                                    });
                                }
                                var savedChecklists = await makePostRequest<List<ChecklistAPISaveModel>>(checklistBulkSaveModel);

                                if (savedChecklists != null && savedChecklists.Any())
                                {
                                    var orderChecklistBulkModel = new List<OrderChecklist>();
                                    foreach (var checklist in savedChecklists)
                                    {
                                        var newOrderCheckList = new OrderChecklist()
                                        {
                                            Form_Id = checklist.Form_Id,
                                            Name = defaultChecklists.Find(x => x.Form_Id == checklist.Form_Id)?.Name,
                                            Checklist_Id = checklist._id,
                                            Checklist_Template_Id = defaultChecklists.Find(x => x.Form_Id == checklist.Form_Id)?.Id,
                                            Order_Id = order.Id,
                                            Updated_On = DateTime.Now,
                                            Updated_By = userId
                                        };
                                        orderChecklistBulkModel.Add(newOrderCheckList);
                                    }

                                    await _orderChecklistRepository.AddMultiple(orderChecklistBulkModel);
                                }
                            }
                        }

                    }
                }
            }
            catch
            {

            }
        }

        private async Task<T> makePostRequest<T>(List<ChecklistAPISaveModel> models)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/bulk_save";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("x-accesstoken", await _checklistApiServices.GetChecklistApiAccessToken());

                var json = JsonConvert.SerializeObject(models);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(url, data);
                var resposnseText = await response.Content.ReadAsStringAsync();
                try
                {

                    return JsonConvert.DeserializeObject<T>(resposnseText);
                }
                catch (Exception ex)
                {
                    _logger.LogError($"makePostRequest() : response: {resposnseText}");
                    throw ex;
                }
            }
        }

        public async Task SendOrderStatusToProjectLeader(Order oldOrderObj, Order newOrderObj)
        {
            if (newOrderObj.Status != null && newOrderObj.Status > 0)
            {
                var sendClosedNotification = oldOrderObj == null || oldOrderObj.Status == null || oldOrderObj.Status == 0
                       ? true
                       : (newOrderObj.Status != oldOrderObj.Status ? true : false);
                if (sendClosedNotification)
                {
                    var orderStatusObj = await _orderStatusRepo.GetSingle(x => x.Status == newOrderObj.Status);
                    if (orderStatusObj != null && orderStatusObj.CanSendNotification == true && !string.IsNullOrEmpty(orderStatusObj.MailTemplate))
                    {
                        // send mail to project leader
                        var _smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
                        var projectLeader = await _usersRepository.GetById(newOrderObj.ProjectLead_Id ?? 0);
                        if (projectLeader != null && !string.IsNullOrEmpty(projectLeader.Email))
                        {
                            var subject = $"Order status updated";
                            
                           
                            string body = orderStatusObj.MailTemplate;

                            var moduleFieldValues = CommonHelper.ToDictionary<object>(newOrderObj);
                            body = ReplaceDocPlaceholdersWithValues(body, moduleFieldValues);

                            body = constructOrderUpdateNotificationContent(body, newOrderObj.Id);

                            var mailId = await _mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string>() { projectLeader.Email }, null, null, subject, body, null, true, (int)ModuleIdConstants.ORDER, newOrderObj.Id);
                        }
                    }
                }
            }

        }

        public async Task SendOrderNotificationToResponsibleOrParticipant(Order oldOrderObj, Order newOrderObj)
        {
            var smtpConfiguration = await _smtpMailboxServices.GetSmtpConfiguration();
            var template = await _notificationTemplateRepo.GetSingle(x => x.TypeCode == Enum_NotificationCode.Order_User_Assigned.ToString());
            string link = _configuration["WebUrl"] + $"orders/{newOrderObj.Id}/detail";

            // Responsible and participant detection
            int oldRespId = 0;
            int newRespId = 0;
            try
            {
                if (!string.IsNullOrEmpty(oldOrderObj?.Responsible_Status))
                {
                    var oldResp = JsonConvert.DeserializeObject<OrderStateModel>(oldOrderObj.Responsible_Status);
                    oldRespId = oldResp?.userid ?? 0;
                }

                if (!string.IsNullOrEmpty(newOrderObj?.Responsible_Status))
                {
                    var newResp = JsonConvert.DeserializeObject<OrderStateModel>(newOrderObj.Responsible_Status);
                    newRespId = newResp?.userid ?? 0;
                }
            }
            catch
            {
                // don't block main flow on deserialization failures
            }

            var oldParticipantIds = new List<int>();
            var newParticipantIds = new List<int>();
            try
            {
                if (!string.IsNullOrEmpty(oldOrderObj?.Participant_Status))
                {
                    var oldParticipants = JsonConvert.DeserializeObject<List<OrderStateModel>>(oldOrderObj.Participant_Status);
                    if (oldParticipants != null && oldParticipants.Any())
                    {
                        oldParticipantIds = oldParticipants.Where(x => x.userid != 0).Select(x => x.userid).ToList();
                    }
                }

                if (!string.IsNullOrEmpty(newOrderObj?.Participant_Status))
                {
                    var newParticipants = JsonConvert.DeserializeObject<List<OrderStateModel>>(newOrderObj.Participant_Status);
                    if (newParticipants != null && newParticipants.Any())
                    {
                        newParticipantIds = newParticipants.Where(x => x.userid != 0).Select(x => x.userid).ToList();
                    }
                }
            }
            catch
            {
                // If participant parsing fails, continue without blocking
            }

            // newly added participants = in new but not in old
            var newlyAddedParticipantIds = newParticipantIds.Except(oldParticipantIds ?? Enumerable.Empty<int>()).ToList();

            // Build notify list: userId -> (isResponsible, isParticipant)
            var notifyMap = new Dictionary<int, (bool IsResponsible, bool IsParticipant)>();

            try
            {
                if (newRespId > 0 && newRespId != oldRespId)
                {
                    notifyMap[newRespId] = (IsResponsible: true, IsParticipant: false);
                }

                if (newlyAddedParticipantIds != null && newlyAddedParticipantIds.Any())
                {
                    foreach (var pId in newlyAddedParticipantIds)
                    {
                        if (notifyMap.ContainsKey(pId))
                        {
                            // mark existing entry as also participant
                            notifyMap[pId] = (IsResponsible: notifyMap[pId].IsResponsible, IsParticipant: true);
                        }
                        else
                        {
                            notifyMap[pId] = (IsResponsible: false, IsParticipant: true);
                        }
                    }
                }
            }
            catch
            {
                // ignore map building issues
            }

            // Send one email per user (avoid duplicates when same user is both responsible and participant)
            foreach (var kvp in notifyMap)
            {
                try
                {
                    var userIdToNotify = kvp.Key;
                    var roles = kvp.Value;

                    var user = await _usersRepository.GetById(userIdToNotify);
                    if (user == null || string.IsNullOrEmpty(user.Email))
                    {
                        continue;
                    }

                    var recepients = new List<string> { user.Email };

                    string bodyContent = template.EmailTemplate ?? string.Empty;
                    string subject = template.Subject ?? string.Empty;

                    // Replace placeholders
                    bodyContent = bodyContent.Replace("{EmployeeName}", user.Name ?? string.Empty)
                                             .Replace("{OrderNumber}", newOrderObj.Number > 0 ? newOrderObj.Number.ToString() : "")
                                             .Replace("{OrderName}", newOrderObj.Name)
                                             .Replace("{OrderLink}", link);

                    subject = subject.Replace("{EmployeeName}", user.Name ?? string.Empty)
                                     .Replace("{OrderNumber}", newOrderObj.Number > 0 ? newOrderObj.Number.ToString() : "")
                                     .Replace("{OrderName}", newOrderObj.Name)
                                     .Replace("{OrderLink}", link);

                    // If user has both roles, optionally adjust body/subject (keep simple: send single notification)
                    //if (roles.IsResponsible && roles.IsParticipant)
                    //{
                    //    bodyContent = bodyContent + "<br/><br/>" + "You have been assigned as Responsible and added as Participant for this order.";
                    //}
                    //else if (roles.IsResponsible)
                    //{
                    //    bodyContent = bodyContent + "<br/><br/>" + "You have been assigned as Responsible for this order.";
                    //}
                    //else if (roles.IsParticipant)
                    //{
                    //    bodyContent = bodyContent + "<br/><br/>" + "You have been added as Participant for this order.";
                    //}

                    await _mailServices.SendMail(smtpConfiguration, smtpConfiguration.From, recepients, null, null, subject, bodyContent, null, true);
                }
                catch
                {
                    // don't block main flow on notification failures
                }
            }
        }

        private string constructOrderUpdateNotificationContent(string content, int orderId)
        {
            string taskWebUrl = $"{_configuration["WebUrl"]}orders/{orderId}/detail";
            string taskPwaUrl = $"{_configuration["PwaUrl"]}orders/{orderId}/detail";

            string body = @"<!DOCTYPE html>
                    <html lang='en'>
                    <head>
                    <meta charset='UTF-8'>
                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                    <title>Notification</title>
                    <style>
                        /* Hide both links initially */
                        .device-link {
                            display: none;
                        }

                        /* Show the mobile link for devices with width 480px or less */
                        @media screen and (max-width: 480px) {
                            .mobile-link {
                                display: block;
                            }
                        }

                        /* Show the desktop link for devices with width 481px or more */
                        @media screen and (min-width: 481px) {
                            .desktop-link {
                                display: block;
                            }
                        }
                    </style>
                    </head>
                    <body>
                        {{content}}
                        <br>
                        <!-- Mobile link -->
                        <a class='device-link mobile-link' href='{{pwa_url}}' target='_blank'>Click here to view</a>

                        <!-- Desktop link -->
                        <a class='device-link desktop-link' href='{{web_url}}' target='_blank'>Click here to view</a>
                    </body>
                </html>";

            body = body.Replace("{{web_url}}", taskWebUrl)
                       .Replace("{{pwa_url}}", taskPwaUrl)
                       .Replace("{{taskUrl}}", taskPwaUrl)
                       .Replace("{{content}}", content);

            return body;
        }
        private string ReplaceDocPlaceholdersWithValues(string content, Dictionary<string, object> properties)
        {
            foreach (var item in properties)
            {
                var replaceContent = item.Value != null ? item.Value.ToString() : string.Empty;
                content = content.Replace("{" + item.Key + "}", replaceContent);
            }
            return content;
        }
    }
}
