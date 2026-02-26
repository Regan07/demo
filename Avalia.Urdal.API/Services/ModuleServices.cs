using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using DbUp;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting.Internal;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ModuleServices : IModuleServices
    {
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;

        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository;
        private readonly IDBRepository<Refrigerant> _refrigerentRepository;

        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<OfferEquipment> _offerEquipmentRepository;
        private readonly IDBRepository<OrderBuilding> _orderBuildingRepository;
        private readonly IDBRepository<OfferBuilding> _offerBuildingRepository;

        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OfferStatusList> _offerStatusListRepository;
        private readonly IDBRepository<Equipment> _equipmentRepo;

        private readonly IDBRepository<ToDo> _todoRepo;
        private readonly IDBRepository<TaskAssignee> _taskAssigneeRepo;
        private readonly IDBRepository<ToDoStatusType> _todoStatusRepo;
        private readonly IDBRepository<User> _usersRepo;
        private readonly IDBRepository<Offer> _offersRepo;

        private readonly IDBRepository<Project> _projectsRepo;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        private readonly IDBRepository<ProductionOrderItem> _productionOrderItemRepository;

        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<CalendarMeetingType> _calendarTypeRepository;
        private readonly IDBRepository<CalendarMeetingState> _calendarStateRepository;

        private readonly IDBRepository<Invoice> _invoiceRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<InspectionControlType> _inspectionControlTypeRepository;
        private readonly IDBRepository<InspectionWorkType> _inspectionWorkTypeRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionDetailRepository;

        private readonly IDBRepository<OrderType> _orderTypeRepository;
        private readonly IDBRepository<OfferType> _offerTypeRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderOverviewRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        
        private readonly IDBRepository<CommonSetting> _commonSettinRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepo;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;

        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IUserAccessService _userAccessServices;
        private readonly IPricesCalculationServices _pricesCalculationServices;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _logger;
        private readonly IWebHostEnvironment _hostingEnvironment;

        private readonly string _webRootPath = string.Empty;

        private static string ResolveWebRootPath(string webRootPath)
        {
            if (!string.IsNullOrWhiteSpace(webRootPath))
            {
                return webRootPath;
            }

            var contentRoot = Directory.GetCurrentDirectory();
            var candidate = Path.Combine(contentRoot, "wwwroot");
            if (Directory.Exists(candidate))
            {
                return candidate;
            }

            return Path.Combine(AppContext.BaseDirectory, "wwwroot");
        }

        public ModuleServices(
            IDBRepository<User> userRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Lead> leadRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Contact> contactRepository,

            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerentDetailRepository,
            IDBRepository<Refrigerant> refrigerentRepository,

            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<OfferEquipment> offerEquipmentRepository,
            IDBRepository<OrderBuilding> orderBuildingRepository,
            IDBRepository<OfferBuilding> offerBuildingRepository,


            IDBRepository<Building> buildingsRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<OfferStatusList> offerStatusListRepository,
            IDBRepository<Equipment> equipmentRepo,

            IDBRepository<ToDo> todoRepo,
            IDBRepository<TaskAssignee> taskAssigneeRepo,
            IDBRepository<ToDoStatusType> todoStatusRepo,
            IDBRepository<User> usersRepo,
            IDBRepository<Offer> offersRepo,

            IDBRepository<Project> projectsRepo,
            IDBRepository<Product> productsRepository,
            IDBRepository<Warehouse> warehouseRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<ProductionOrder> productionOrderRepository,
            IDBRepository<ProductionOrderItem> productionOrderItemRepository,


            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<CalendarMeetingType> calendarTypeRepository,
            IDBRepository<CalendarMeetingState> calendarStateRepository,

            IDBRepository<Invoice> invoiceRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            IDBRepository<InspectionWorkType> inspectionWorkTypeRepository,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepository,


            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<OfferType> offerTypeRepository,
            IDBRepository<OfferOrderOverview> offerOrderOverviewRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,

            IDBRepository<CommonSetting> commonSettinRepository,
            IDBRepository<DAL.Models.Translation> translationRepo,
            IDBRepository<SystemConfiguration> systemConfigurationRepository,

            IDBProcedureRepository dbProcedureRepository,
            IPricesCalculationServices pricesCalculationServices,
            IUserAccessService userAccessServices,

            IDBBackgroundActionsManager backgroundActionsManager,
            IConnectionStringProvider connectionStringProvider,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            ILoggerManager logger)
        {

            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _leadRepository = leadRepository;
            _customerAddressRepository = customerAddressRepository;
            _contactRepository = contactRepository;

            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _equipmentRefrigerentDetailRepository = equipmentRefrigerentDetailRepository;
            _refrigerentRepository = refrigerentRepository;

            _orderEquipmentRepository = orderEquipmentRepository;
            _offerEquipmentRepository = offerEquipmentRepository;
            _orderBuildingRepository = orderBuildingRepository;
            _offerBuildingRepository = offerBuildingRepository;

            _buildingsRepository = buildingsRepository;
            _ordersRepository = ordersRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _offerStatusListRepository = offerStatusListRepository;
            _equipmentRepo = equipmentRepo;

            _todoRepo = todoRepo;
            _taskAssigneeRepo = taskAssigneeRepo;
            _todoStatusRepo = todoStatusRepo;
            _usersRepo = usersRepo;
            _offersRepo = offersRepo;

            _projectsRepo = projectsRepo;
            _productsRepository = productsRepository;
            _warehouseRepository = warehouseRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _invoiceRepository = invoiceRepository;
            _invoiceItemRepository = invoiceItemRepository;


            _appointmentRepository = appointmentRepository;
            _calendarTypeRepository = calendarTypeRepository;
            _calendarStateRepository = calendarStateRepository;

            _productionOrderRepository = productionOrderRepository;
            _productionOrderItemRepository = productionOrderItemRepository;

            _inspectionRepository = inspectionRepository;
            _inspectionWorkTypeRepository = inspectionWorkTypeRepository;
            _inspectionControlTypeRepository = inspectionControlTypeRepository;
            _equipmentInspectionDetailRepository = equipmentInspectionDetailRepository;

            _orderTypeRepository = orderTypeRepository;
            _offerTypeRepository = offerTypeRepository;
            _offerOrderOverviewRepository = offerOrderOverviewRepository;
            _orderOverviewRepository = orderOverviewRepository;

            _commonSettinRepository = commonSettinRepository;
            _translationRepo = translationRepo;
            _systemConfigurationRepository = systemConfigurationRepository;
            
            _dbProcedureRepository = dbProcedureRepository;
            _pricesCalculationServices = pricesCalculationServices;
            _userAccessServices = userAccessServices;

            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _logger = logger;

            _webRootPath = ResolveWebRootPath(_hostingEnvironment?.WebRootPath);
        }

        public ModuleServices(string dbName, IConfiguration configuration, IDBBackgroundActionsManager backgroundActionsManager, IConnectionStringProvider connectionStringProvider, ILoggerManager logger)
        {
            _webRootPath = ResolveWebRootPath(null);
            _configuration = configuration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _logger = logger;

            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenant = adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim()).Result;

            _userRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _leadRepository = new DBRepository<Lead>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _customerAddressRepository = new DBRepository<CustomerAddress>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _contactRepository = new DBRepository<Contact>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentRefrigerentDetailRepository = new DBRepository<EquipmentRefrigerantDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _refrigerentRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _orderEquipmentRepository = new DBRepository<OrderEquipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offerEquipmentRepository = new DBRepository<OfferEquipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderBuildingRepository = new DBRepository<OrderBuilding>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offerBuildingRepository = new DBRepository<OfferBuilding>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _buildingsRepository = new DBRepository<Building>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _ordersRepository = new DBRepository<Order>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderStatusListRepository = new DBRepository<OrderStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offerStatusListRepository = new DBRepository<OfferStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentRepo = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _todoRepo = new DBRepository<ToDo>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _taskAssigneeRepo = new DBRepository<TaskAssignee>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _todoStatusRepo = new DBRepository<ToDoStatusType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _usersRepo = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offersRepo = new DBRepository<Offer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _projectsRepo = new DBRepository<Project>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productsRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehouseRepository = new DBRepository<Warehouse>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _warehouseOrderRepository = new DBRepository<WarehouseOrder>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productionOrderRepository = new DBRepository<ProductionOrder>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _productionOrderItemRepository = new DBRepository<ProductionOrderItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);


            _appointmentRepository = new DBRepository<Appointment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _calendarTypeRepository = new DBRepository<CalendarMeetingType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _calendarStateRepository = new DBRepository<CalendarMeetingState>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _invoiceRepository = new DBRepository<Invoice>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _invoiceItemRepository = new DBRepository<InvoiceItem>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _inspectionRepository = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _inspectionControlTypeRepository = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _inspectionWorkTypeRepository = new DBRepository<InspectionWorkType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _equipmentInspectionDetailRepository = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _orderTypeRepository = new DBRepository<OrderType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offerTypeRepository = new DBRepository<OfferType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _offerOrderOverviewRepository = new DBRepository<OfferOrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _orderOverviewRepository = new DBRepository<OrderOverview>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _commonSettinRepository = new DBRepository<CommonSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _translationRepo = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            _dbProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
            _pricesCalculationServices = new PricesCalculationServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);
            _userAccessServices = new UserAccessService(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
        }


        public List<SharePointField> GetModulePlaceholders(int module)
        {
            var placeHoldersPath = Path.Combine(_webRootPath, "DocumentTemplatePlaceholders");
            List<SharePointField> moduleFields = new List<SharePointField>();
            string moduleName = string.Empty;
            switch (module)
            {
                case (int)ModuleIdConstants.ORDER:
                    moduleName = nameof(Order);
                    break;
                case (int)ModuleIdConstants.CUSTOMER:
                    moduleName = nameof(Customer);
                    break;
                case (int)ModuleIdConstants.EQUIPMENT:
                    moduleName = nameof(Equipment);
                    break;
                case (int)ModuleIdConstants.OFFER:
                    moduleName = nameof(Offer);
                    break;
                case (int)ModuleIdConstants.PROJECT:
                    moduleName = nameof(Project);
                    break;
                case (int)ModuleIdConstants.EMPLOYEE:
                    moduleName = nameof(User);
                    break;
                case (int)ModuleIdConstants.BUILDING:
                    moduleName = nameof(Building);
                    break;
                case (int)ModuleIdConstants.EVENT:
                    moduleName = nameof(Event);
                    break;
                case (int)ModuleIdConstants.CHEMICALLIST:
                    moduleName = nameof(ChemicalList);
                    break;
                case (int)ModuleIdConstants.EXPERTISE:
                    moduleName = nameof(Expertise);
                    break;
                case (int)ModuleIdConstants.TASK:
                    moduleName = nameof(ToDo);
                    break;
                case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                    moduleName = nameof(InternalEquipment);
                    break;
                case (int)ModuleIdConstants.INVOICE:
                    moduleName = nameof(Invoice);
                    break;
                case (int)ModuleIdConstants.WAREHOUSE_ORDER:
                    moduleName = nameof(WarehouseOrder);
                    break;
                case (int)ModuleIdConstants.APPOINTMENT:
                    moduleName = nameof(Appointment);
                    break;
                case (int)ModuleIdConstants.EXPENSE:
                    moduleName = nameof(Expense);
                    break;
                case (int)ModuleIdConstants.INSPECTION:
                    moduleName = nameof(Inspection);
                    break;
                case (int)ModuleIdConstants.LEAD:
                    moduleName = nameof(Lead);
                    break;
                case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    moduleName = nameof(ProductionOrderItem);
                    break;
                case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                    moduleName = nameof(ProductionOrderItem);
                    break;
                case (int)ModuleIdConstants.BOOKING:
                    moduleName = nameof(Booking);
                    break;
                case (int)ModuleIdConstants.FOOTER:
                    moduleName = "Footer";
                    break;
            }

            if (!string.IsNullOrEmpty(moduleName))
            {
                string filePath = Path.Combine(placeHoldersPath, moduleName + ".txt");
                if (File.Exists(filePath))
                {
                    var fileContent = File.ReadAllText(filePath);
                    if (!string.IsNullOrEmpty(fileContent))
                    {
                        if (fileContent.Contains("\r"))
                        {
                            fileContent = fileContent.Replace("\r", string.Empty);
                        }
                        if (fileContent.Contains("\n"))
                        {
                            fileContent = fileContent.Replace("\n", string.Empty);
                        }
                        var variables = JsonConvert.DeserializeObject<List<SharePointField>>(fileContent);
                        moduleFields = variables.Where(x => x.isHide != true).ToList();


                        // add logged in user info placeholders
                        moduleFields.Add(new SharePointField() { Title = "Logged in user's name", Name = "LoggedinUserName" });
                        moduleFields.Add(new SharePointField() { Title = "Logged in user's email", Name = "LoggedinUserEmail" });
                        moduleFields.Add(new SharePointField() { Title = "Logged in user's certificate no", Name = "LoggedinUserCertificateNumber" });
                    }
                }
                else
                {
                    throw new Exception("No such file found: " + filePath);
                }
            }
            return moduleFields;
        }

        public async Task<Dictionary<string, object>> GetModuleRecordPlaceholderValues(int module, int recordId, int userId, Dictionary<string, string> properties, int parentModuleId = 0, int parentRecordId = 0)
        {
            var moduleFieldValues = new Dictionary<string, object>();
            var allUsers = await _usersRepo.GetAllWithProjection<DTO_UserSimplifiedModel>();
            switch (module)
            {
                case (int)ModuleIdConstants.ORDER: //Order
                    {
                        var obj = await _ordersRepository.GetById(recordId);

                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // status
                            var statusText = await getOrderStatusTextById(obj.Status ?? 0);
                            moduleFieldValues["status"] = statusText;
                            moduleFieldValues["Status"] = statusText;

                            // customer
                            string customerName = string.Empty;
                            string customerFirstName = string.Empty;
                            string customerMiddleName = string.Empty;
                            string customerLastName = string.Empty;
                            if (obj.CustomerId > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.CustomerId);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
                                    var nameParts = splitName(customerName);
                                    if (nameParts != null)
                                    {
                                        customerFirstName = nameParts.FirstName ?? string.Empty;
                                        customerMiddleName = nameParts.MiddleName ?? string.Empty;
                                        customerLastName = nameParts.LastName ?? string.Empty;
                                    }

                                    var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                    if (customerAddresses != null && customerAddresses.Any())
                                    {
                                        var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                        if (defaultAddress == null)
                                        {
                                            defaultAddress = customerAddresses.FirstOrDefault();
                                        }
                                        if (defaultAddress != null)
                                        {
                                            moduleFieldValues["customerzipcode"] = defaultAddress.PostCode;
                                            moduleFieldValues["customerpostalplace"] = defaultAddress.City;

                                            var cityAndZip = new List<string>() { defaultAddress.PostCode, defaultAddress.City }.Where(x => !string.IsNullOrEmpty(x));
                                            moduleFieldValues["customerzipandpostal"] = string.Join(" ", cityAndZip);
                                        }
                                    }
                                    else
                                    {
                                        moduleFieldValues["customerzipcode"] = customerObj.PostCode;
                                        moduleFieldValues["customerpostalplace"] = customerObj.City;
                                        var cityAndZip = new List<string>() { customerObj.PostCode, customerObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                        moduleFieldValues["customerzipandpostal"] = string.Join(" ", cityAndZip);
                                    }

                                    if (string.IsNullOrEmpty(customerObj.Phone_Dialcode)) customerObj.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;

                                    moduleFieldValues["customerphone"] = $"{customerObj.Phone_Dialcode} {customerObj.Phone}";
                                    moduleFieldValues["customeremail"] = customerObj.Email;
                                    moduleFieldValues["custom_number"] = customerObj.Custom_Number;
                                }
                            }
                            moduleFieldValues["customer"] = customerName;
                            moduleFieldValues["CustomerName"] = customerName;
                            moduleFieldValues["CustomerFirstName"] = customerFirstName;
                            moduleFieldValues["CustomerMiddleName"] = customerMiddleName;
                            moduleFieldValues["CustomerLastName"] = customerLastName;

                            // invoiceto customer
                            string invoiceToCustomerName = string.Empty;
                            if (obj.InvoiceTo > 0)
                            {
                                var invoiceToCustomerObj = await _customerRepository.GetById(obj.InvoiceTo);
                                if (invoiceToCustomerObj != null)
                                {
                                    invoiceToCustomerName = invoiceToCustomerObj.Name;
                                }
                            }
                            moduleFieldValues["invoicetocustomername"] = invoiceToCustomerName;

                            // Customer address/delivery address
                            string customerAddress = string.Empty;
                            if (obj.DeliveryAddress > 0)
                            {
                                var deliveryAddressObj = await _customerAddressRepository.GetSingle(x => x.Id == obj.DeliveryAddress);
                                if (deliveryAddressObj != null)
                                {
                                    var cityAndZip = new List<string>() { deliveryAddressObj.PostCode, deliveryAddressObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                    var cityAndZipStr = string.Join(" ", cityAndZip);

                                    var deliveryAddress = new List<string>() { deliveryAddressObj.Address1, deliveryAddressObj.Address2, cityAndZipStr }.Where(x => !string.IsNullOrEmpty(x));
                                    customerAddress = string.Join(", ", deliveryAddress);
                                }
                            }
                            moduleFieldValues["deliveryaddress"] = customerAddress;

                            string projectAddress = string.Empty;
                            if (obj.ProjectAddressId > 0)
                            {
                                var projectAddressObj = await _customerAddressRepository.GetSingle(x => x.Id == obj.ProjectAddressId);
                                if (projectAddressObj != null)
                                {
                                    var cityAndZip = new List<string>() { projectAddressObj.PostCode, projectAddressObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                    var cityAndZipStr = string.Join(" ", cityAndZip);

                                    var projectAddressItems = new List<string>() { projectAddressObj.Address1, projectAddressObj.Address2, cityAndZipStr }.Where(x => !string.IsNullOrEmpty(x));
                                    projectAddress = string.Join(", ", projectAddressItems);
                                }
                            }
                            else if (!string.IsNullOrEmpty(obj.Address)) projectAddress = obj.Address;
                            moduleFieldValues["address"] = projectAddress;

                            // contact
                            string contactName = string.Empty;
                            string contactEmail = string.Empty;
                            string contactPhone = string.Empty;
                            if (obj.Contact_Id != null && obj.Contact_Id > 0)
                            {
                                var contactObj = await _contactRepository.GetById(obj.Contact_Id ?? 0);
                                if (contactObj != null)
                                {
                                    contactName = $"{contactObj.FirstName} {contactObj.LastName}";
                                    contactEmail = contactObj.Email;
                                    contactPhone = $"{contactObj.Phone_Dialcode} {contactObj.MobilePhone}";
                                }
                            }
                            moduleFieldValues["contact"] = contactName;
                            moduleFieldValues["contactname"] = contactName;
                            moduleFieldValues["contact_email"] = contactEmail;
                            moduleFieldValues["contact_phone"] = contactPhone;

                            // responsible
                            string responsibleName = string.Empty;
                            string responsiblePhone = string.Empty;
                            if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
                            {
                                var responsibleObj = await _usersRepo.GetById(obj.Responsible_Id ?? 0);
                                if (responsibleObj != null)
                                {
                                    responsibleName = responsibleObj.Name;
                                    if (!string.IsNullOrEmpty(responsibleObj.Mobile))
                                    {
                                        if (string.IsNullOrEmpty(responsibleObj.Phone_Dialcode)) responsibleObj.Phone_Dialcode = Constants.DEFAULT_PHONE_DIAL_CODE;
                                        responsiblePhone = $"{responsibleObj.Phone_Dialcode} {responsibleObj.Mobile}";
                                    }
                                }
                            }
                            moduleFieldValues["responsible"] = responsibleName;
                            moduleFieldValues["responsible_phone"] = responsiblePhone;

                            // participants
                            var orderParticipants = new List<int>();
                            string participantNamesString = string.Empty;
                            if (!string.IsNullOrEmpty(obj.Participant))
                            {
                                try
                                {
                                    orderParticipants = JsonConvert.DeserializeObject<List<int>>(obj.Participant);
                                }
                                catch
                                {
                                    orderParticipants = new List<int>();
                                }
                                if (orderParticipants != null && orderParticipants.Count > 0)
                                {
                                    var participantList = allUsers.Where(x => orderParticipants.Contains(x.Id));
                                    if (participantList.Any())
                                    {
                                        var participantNamesList = new List<string>();
                                        foreach (var participant in participantList)
                                        {
                                            participantNamesList.Add(participant.Name);
                                        }
                                        participantNamesString = String.Join(", ", participantNamesList.ToArray());
                                    }
                                }
                            }
                            moduleFieldValues["participants"] = participantNamesString;

                            if (obj.Project_Id != null && obj.Project_Id > 0)
                            {
                                var projectObj = await _projectsRepo.GetById(obj.Project_Id ?? 0);
                                if (projectObj != null)
                                {
                                    // Project Number 
                                    moduleFieldValues["projectnumber"] = projectObj.Number;
                                    // Project Name
                                    moduleFieldValues["projectname"] = projectObj.Name;

                                    // Project Responsible
                                    string projectResponsibleName = string.Empty;
                                    if (projectObj.Responsible_Id != null && projectObj.Responsible_Id > 0)
                                    {
                                        var responsibleObj = allUsers.FirstOrDefault(x => x.Id == projectObj.Responsible_Id);
                                        if (responsibleObj != null)
                                        {
                                            projectResponsibleName = responsibleObj.Name;
                                        }
                                    }
                                    moduleFieldValues["projectresponsible"] = projectResponsibleName;
                                }
                            }

                            // Project Leader
                            string projectLeaderName = string.Empty;
                            if (obj.ProjectLead_Id != null && obj.ProjectLead_Id > 0)
                            {
                                var projectLeadUserObj = allUsers.FirstOrDefault(x => x.Id == obj.ProjectLead_Id);
                                if (projectLeadUserObj != null)
                                {
                                    projectLeaderName = projectLeadUserObj.Name;
                                }
                            }
                            moduleFieldValues["projectleader"] = projectLeaderName;

                            // equipment
                            var orderEquipmentObj = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == obj.Id);
                            if (orderEquipmentObj != null)
                            {
                                var equipmentObj = await _equipmentRepo.GetById(orderEquipmentObj.Equipment_Id);
                                if (equipmentObj != null)
                                {
                                    // Equipment Number 
                                    moduleFieldValues["equipmentnumber"] = equipmentObj.Number;

                                    // Equipment Name 
                                    moduleFieldValues["equipmentname"] = equipmentObj.Machine;

                                    // Equipment Model
                                    string fabricateName = string.Empty;
                                    if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                                    {
                                        var fabriicateObj = await _equipmentFabricateRepository.GetById(equipmentObj.Fabricate_Id ?? 0);
                                        if (fabriicateObj != null)
                                        {
                                            fabricateName = fabriicateObj.Name;
                                        }
                                    }
                                    moduleFieldValues["equipmentfabricate"] = fabricateName;

                                    // Equipment Model
                                    string modelName = string.Empty;
                                    if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                                    {
                                        var modelObj = await _equipmentModelRepository.GetById(equipmentObj.Model_Id ?? 0);
                                        if (modelObj != null)
                                        {
                                            modelName = modelObj.Name;
                                        }
                                    }
                                    moduleFieldValues["equipmentmodel"] = modelName;

                                    // Equipment Serial Number 
                                    moduleFieldValues["equipmentserialnumber"] = equipmentObj.Serial_Number;

                                    // Equipment Year 
                                    moduleFieldValues["equipmentyear"] = equipmentObj.Year;
                                }
                            }


                            // Order type
                            string orderTypeName = string.Empty;
                            if (obj.Type_Id != null && obj.Type_Id > 0)
                            {
                                var orderTypeObj = await _orderTypeRepository.GetSingle(x => x.Id == obj.Type_Id);
                                if (orderTypeObj != null)
                                {
                                    orderTypeName = orderTypeObj.Name;
                                }
                            }
                            moduleFieldValues["Ordertype"] = orderTypeName;

                            // invoiceNumber
                            string invoiceNumber = string.Empty;
                            var invoices = await _invoiceRepository.GetMultiple(x => x.Order_Id == obj.Id && x.Number != null && x.Number > 0);
                            if (invoices != null && invoices.Any())
                            {
                                var recentInvoice = invoices.OrderByDescending(x => x.Id).FirstOrDefault();
                                if (recentInvoice != null)
                                {
                                    if (recentInvoice.Number != null && recentInvoice.Number > 0)
                                    {
                                        invoiceNumber = recentInvoice.Number.ToString();
                                    }
                                }
                            }
                            moduleFieldValues["Invoice_Number"] = invoiceNumber;

                            // orderItems
                            var orderItemHtml = string.Empty;
                            var orderOverviews = await _orderOverviewRepository.GetMultiple(x => x.Order_Id == recordId);
                            if (orderOverviews != null && orderOverviews.Any())
                            {
                                orderItemHtml = @"<table style='border: 1px solid #bfbfbf; border-collapse: collapse; border-spacing: 0; width: 100%'>
                                                        <tr>
                                                            <th style='border: 1px solid #bfbfbf;'> Product </th>
                                                            <th style='border: 1px solid #bfbfbf;'> Incl. vat </th>
                                                        </tr>";

                                foreach (var orderItem in orderOverviews)
                                {
                                    orderItemHtml += "<tr>";
                                    orderItemHtml += $"<td style='border: 1px solid #bfbfbf;'> {orderItem.Description} </td>";
                                    orderItemHtml += $"<td style='border: 1px solid #bfbfbf; text-align: right;'> {CommonHelper.FormatNumberToNorwegianFormat(Math.Round(orderItem.Price ?? 0, 2, MidpointRounding.AwayFromZero))} </td>";
                                    orderItemHtml += "</tr>";
                                }

                                orderItemHtml += @"<tr>
                                                        <th style='border: 1px solid #bfbfbf;'> Total </th>"
                                                  + $"<th style='border: 1px solid #bfbfbf; text-align: right;'> {CommonHelper.FormatNumberToNorwegianFormat(Math.Round(orderOverviews.Sum(x => x.Price ?? 0), 2, MidpointRounding.AwayFromZero))} </th> " +
                                                  "</tr>";

                                orderItemHtml += "</table>";
                            }

                            moduleFieldValues["overviewItems"] = orderItemHtml;

                            // Building address
                            string buildingAddress = string.Empty;
                            string buildingCity = string.Empty;
                            string buildingZip = string.Empty;

                            var orderBuildings = await _orderBuildingRepository.GetMultiple(x => x.Order_Id == obj.Id);
                            if (orderBuildings != null && orderBuildings.Any())
                            {
                                var buildingIds = orderBuildings.Select(x => x.Building_Id).ToList();
                                var buildingObj = await _buildingsRepository.GetSingle(x => buildingIds.Contains(x.Id));
                                if (buildingObj != null)
                                {
                                    buildingAddress = buildingObj.Address ?? string.Empty; // string.Join(", ", buildingStrings);
                                    buildingCity = buildingObj.City ?? string.Empty;
                                    buildingZip = buildingObj.Zip ?? string.Empty;
                                }
                            }
                            moduleFieldValues["building_address"] = buildingAddress;
                            moduleFieldValues["building_zip"] = buildingZip;
                            moduleFieldValues["building_city"] = buildingCity;

                            // user
                            string createdByName = string.Empty;
                            if (obj.Created_By > 0)
                            {
                                var createdByObj = await _userRepository.GetById(obj.Created_By ?? 0);
                                if (createdByObj != null)
                                {
                                    if (!string.IsNullOrEmpty(createdByObj.Name)) createdByName = createdByObj.Name;
                                }
                            }
                            moduleFieldValues["CreatedByName"] = createdByName;

                            // Notification url
                            string webUrl = _configuration["WebUrl"];
                            string notificationUrl = $"{webUrl}orders/{obj.Id}/detail";
                            moduleFieldValues["NotificationUrl"] = notificationUrl;

                        }
                    }
                    break;
                case (int)ModuleIdConstants.CUSTOMER: //Customer
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                            [Customer].*,
                                            PrimaryResponsible.Name as Responsible_Name,
                                            secondaryResponsible.Name as SecondaryResponsible_Name
                                        from [Customer]
                                            LEFT JOIN [User] AS PrimaryResponsible ON Customer.ResponsibleId = PrimaryResponsible.Id
		                                    LEFT JOIN [User] AS secondaryResponsible ON Customer.SecondaryResponsibleId = secondaryResponsible.Id
                                        where [Customer].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Customer>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());

                            var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == recordId);
                            if (customerAddresses != null && customerAddresses.Any())
                            {
                                var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                if (defaultAddress == null)
                                {
                                    defaultAddress = customerAddresses.FirstOrDefault();
                                }
                                if (defaultAddress != null)
                                {
                                    var cityAndZipProps = new List<string>() { defaultAddress.PostCode, defaultAddress.City }.Where(x => !string.IsNullOrEmpty(x));
                                    var cityAndZip = string.Join(" ", cityAndZipProps);

                                    var defaultAddressItems = new List<string>() { defaultAddress.Address1, defaultAddress.Address2, cityAndZip }.Where(x => !string.IsNullOrEmpty(x));

                                    moduleFieldValues["Standard_Address"] = string.Join(", ", defaultAddressItems);
                                }
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.LEAD: //Lead
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Lead].*
                                        from [Lead]
                                        where [Lead].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Lead>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EQUIPMENT: //Equipment
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Equipment].*,
	                                    EquipmentModel.Name As ModelName,
	                                    EquipmentFabricate.Name As FabricateName
                                        from [Equipment]
	                                        LEFT JOIN EquipmentModel ON EquipmentModel.Id = [Equipment].Model_Id
	                                        LEFT JOIN EquipmentFabricate ON EquipmentFabricate.Id = [Equipment].Fabricate_Id
                                        where [Equipment].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_EquipmentWithPlacholders>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {

                            var obj = recordObj.FirstOrDefault();
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            if (parentRecordId > 0 && parentModuleId > 0)
                            {
                                switch (parentModuleId)
                                {
                                    case (int)ModuleIdConstants.ORDER:
                                        {
                                            DynamicParameters subparameters = new DynamicParameters();

                                            var subquery = @"Select 
                                                                [Order].Id,                                                                
                                                                [Order].Number,
	                                                            Contact.FirstName As Contact_FirstName,
	                                                            Contact.LastName As Contact_LastName
                                                            from [Order]
	                                                            LEFT JOIN Contact ON Contact.Id = [Order].Contact_Id
                                                            where [Order].Id = @recordId";

                                            subparameters.Add("@recordId", parentRecordId);

                                            var parentRecordList = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_OrderWithContactInfo>(subquery, subparameters);

                                            if (parentRecordList != null && parentRecordList.Any())
                                            {
                                                var parentRecordObj = parentRecordList.FirstOrDefault();

                                                var orderNumber = parentRecordObj.Number;

                                                var contactNameProps = new List<string>() { parentRecordObj.Contact_FirstName, parentRecordObj.Contact_LastName }.Where(x => !string.IsNullOrEmpty(x));
                                                var order_contact_name = string.Join(" ", contactNameProps);

                                                moduleFieldValues["order_number"] = orderNumber;
                                                moduleFieldValues["order_contact_name"] = order_contact_name;
                                            }
                                        }
                                        break;
                                    case (int)ModuleIdConstants.INSPECTION:
                                        {
                                            var inspectionObj = await getPlaceholdersForInspection(parentRecordId);
                                            if (inspectionObj != null)
                                            {
                                                var inspectionStats = inspectionObj.Inspection_NextVisitDate != null && inspectionObj.Inspection_NextVisitDate.Value.Date < DateTime.Now.Date ? "overdue" : inspectionObj.Inspection_Status;
                                                var inspectionStatusText = await getInspectionStatusTextById(inspectionStats);
                                                //
                                                moduleFieldValues["Inspection_ControlNumber"] = inspectionObj.Inspection_ControlNumber;
                                                moduleFieldValues["Inspection_Status"] = inspectionStatusText;
                                                moduleFieldValues["Inspection_Date"] = inspectionObj.Inspection_Date;
                                                moduleFieldValues["Inspection_NextVisitDate"] = inspectionObj.Inspection_NextVisitDate;
                                                //
                                                moduleFieldValues["Inspection_InspectedbyName"] = inspectionObj.Inspection_InspectedbyName;
                                                moduleFieldValues["Inspection_WorkTypeName"] = inspectionObj.Inspection_WorkTypeName;
                                                moduleFieldValues["Inspection_WorkTypeValue"] = inspectionObj.Inspection_WorkTypeValue;
                                                moduleFieldValues["Inspection_ControlTypeName"] = inspectionObj.Inspection_ControlTypeName;
                                                moduleFieldValues["Inspection_ContactName"] = inspectionObj.Inspection_ContactName;
                                            }
                                        }
                                        break;
                                }
                            }

                            obj.CalculatedLastVisitDate = null;
                            obj.CalculatedNextVisitDate = null;

                            var defaultInspecctionTypeObj = await _inspectionControlTypeRepository.GetSingle(x => x.IsDefault == true);
                            var inspectionControlStatus = string.Empty;

                            if (defaultInspecctionTypeObj != null)
                            {

                                var inspectionDetail = await _equipmentInspectionDetailRepository.GetSingle(x => x.EquipmentId == obj.Id && x.ControlTypeId == defaultInspecctionTypeObj.Id);
                                if (inspectionDetail != null)
                                {
                                    obj.CalculatedLastVisitDate = inspectionDetail.CalculatedLastVisitDate;
                                    obj.CalculatedNextVisitDate = inspectionDetail.CalculatedNextVisitDate;

                                    if (inspectionDetail.CalculatedNextVisitDate != null && inspectionDetail.CalculatedNextVisitDate.Value.Date < DateTime.Now.Date)
                                    {
                                        inspectionControlStatus = "overdue";
                                    }
                                    else
                                    {
                                        var inspections = await _inspectionRepository.GetMultiple(x => x.EquipmentId == obj.Id && x.TypeId == defaultInspecctionTypeObj.Id);
                                        if (inspections != null && inspections.Any())
                                        {
                                            inspectionControlStatus = inspections.OrderByDescending(x => x.Date).FirstOrDefault()?.Status;
                                        }
                                    }
                                }
                            }


                            moduleFieldValues["Next_Visit"] = obj.CalculatedNextVisitDate;
                            moduleFieldValues["Last_Visit"] = obj.CalculatedLastVisitDate;
                            moduleFieldValues["ControlStatus"] = await getInspectionStatusTextById(inspectionControlStatus);
                            
                            moduleFieldValues["last_Visit"] = obj.CalculatedLastVisitDate; // Placeholder with different format

                            // responsible
                            string responsibleName = string.Empty;
                            if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
                            {
                                var responsibleObj = allUsers.FirstOrDefault(x => x.Id == obj.Responsible_Id);
                                if (responsibleObj != null)
                                {
                                    responsibleName = responsibleObj.Name;
                                    if (!string.IsNullOrEmpty(responsibleObj.Initial)) responsibleName = !string.IsNullOrEmpty(responsibleName) ? $"{responsibleName} {responsibleObj.Initial}" : responsibleObj.Initial;
                                }
                            }
                            moduleFieldValues["responsible_name"] = responsibleName;

                            moduleFieldValues["fabricate_name"] = obj.FabricateName;

                            moduleFieldValues["model_name"] = obj.ModelName;


                            // refrigerent details
                            var refrigerentDetailsName = string.Empty;
                            decimal? refrigerentDetailsCo2Total = null;

                            var equipmentRefrigerentDetails = await _equipmentRefrigerentDetailRepository.GetMultiple(x => x.EquipmentId == obj.Id);
                            if (equipmentRefrigerentDetails != null && equipmentRefrigerentDetails.Any())
                            {
                                refrigerentDetailsCo2Total = equipmentRefrigerentDetails.Sum(x => x.CO2 ?? 0);
                                var refrigerentIds = equipmentRefrigerentDetails.Select(x => x.Refrigerant_Id);
                                if (refrigerentIds != null && refrigerentIds.Any())
                                {
                                    var refrigerants = await _refrigerentRepository.GetMultiple(x => refrigerentIds.Contains(x.Id));
                                    if (refrigerants != null && refrigerants.Any())
                                    {
                                        var refrigerantNames = refrigerants.Select(x => x.Name).ToList();
                                        refrigerentDetailsName = String.Join(", ", refrigerantNames);
                                    }
                                }
                            }

                            moduleFieldValues["RefrigerentDetailsNames"] = refrigerentDetailsName;
                            moduleFieldValues["RefrigerentDetailsCo2Total"] = refrigerentDetailsCo2Total;

                            // Customer data
                            string customerName = string.Empty;
                            string customerFirstName = string.Empty;
                            string customerMiddleName = string.Empty;
                            string customerLastName = string.Empty;
                            string customerNumber = string.Empty;
                            string customerPhone = string.Empty;
                            string customerEmail = string.Empty;

                            string customerAddress = string.Empty;
                            string customerPostCode = string.Empty;
                            string customerCity = string.Empty;

                            string contactName = string.Empty;
                            string contactEmail = string.Empty;
                            string contactPhone = string.Empty;

                            if (obj.Customer_Id > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;

                                    var nameParts = splitName(customerName);
                                    if (nameParts != null)
                                    {
                                        customerFirstName = nameParts.FirstName ?? string.Empty;
                                        customerMiddleName = nameParts.MiddleName ?? string.Empty;
                                        customerLastName = nameParts.LastName ?? string.Empty;
                                    }

                                    customerPhone = $"{customerObj.Phone_Dialcode} {customerObj.Phone}";
                                    customerEmail = customerObj.Email;
                                    customerAddress = customerObj.Address;
                                    customerCity = customerObj.City;
                                    customerPostCode = customerObj.PostCode;

                                    customerNumber = customerObj.Custom_Number != null && customerObj.Custom_Number > 0 ? customerObj.Custom_Number.ToString() : string.Empty;

                                    var customerContacts = await _contactRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                    if (customerContacts != null && customerContacts.Any())
                                    {
                                        var customerContact = customerContacts.FirstOrDefault(x => x.IsMain == true);
                                        if (customerContact == null) customerContact = customerContacts.FirstOrDefault();
                                        if (customerContact != null)
                                        {
                                            List<string> strings = new List<string>() { customerContact.FirstName, customerContact.LastName };
                                            contactName = string.Join(' ', strings.Where(x => !string.IsNullOrEmpty(x)));
                                            contactEmail = customerContact.Email;
                                            contactPhone = $"{customerContact.Phone_Dialcode} {customerContact.MobilePhone}";
                                        }
                                    }
                                }
                            }
                            moduleFieldValues["customer_name"] = customerName;
                            moduleFieldValues["CustomerFirstName"] = customerFirstName;
                            moduleFieldValues["CustomerMiddleName"] = customerMiddleName;
                            moduleFieldValues["CustomerLastName"] = customerLastName;

                            moduleFieldValues["customer_phone"] = customerPhone;
                            moduleFieldValues["customer_email"] = customerEmail;
                            moduleFieldValues["customer_number"] = customerNumber;

                            moduleFieldValues["customer_address"] = customerAddress;
                            moduleFieldValues["customer_city"] = customerCity;
                            moduleFieldValues["customer_zip"] = customerPostCode;

                            moduleFieldValues["contact_name"] = contactName;
                            moduleFieldValues["contact_email"] = contactEmail;
                            moduleFieldValues["contact_phone"] = contactPhone;

                            // Building address
                            string buildingAddress = string.Empty;
                            string buildingCity = string.Empty;
                            string buildingZip = string.Empty;
                            if (obj.Building_Id > 0)
                            {
                                var buildingObj = await _buildingsRepository.GetById(obj.Building_Id ?? 0);
                                if (buildingObj != null)
                                {
                                    buildingAddress = buildingObj.Address; // string.Join(", ", buildingStrings);
                                    buildingCity = buildingObj.City;
                                    buildingZip = buildingObj.Zip;

                                }
                            }
                            moduleFieldValues["building_address"] = buildingAddress;
                            moduleFieldValues["building_zip"] = buildingZip;
                            moduleFieldValues["building_city"] = buildingCity;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.OFFER: //Offer
                    {
                        var obj = await _offersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // customer
                            string customerName = string.Empty;
                            string customerFirstName = string.Empty;
                            string customerMiddleName = string.Empty;
                            string customerLastName = string.Empty;
                            if (obj.Customer_Id > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
                                    var nameParts = splitName(customerName);
                                    if (nameParts != null)
                                    {
                                        customerFirstName = nameParts.FirstName ?? string.Empty;
                                        customerMiddleName = nameParts.MiddleName ?? string.Empty;
                                        customerLastName = nameParts.LastName ?? string.Empty;
                                    }

                                    if (string.IsNullOrEmpty(customerObj.City))
                                    {
                                        var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                        if (customerAddresses != null && customerAddresses.Any())
                                        {
                                            var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
                                            if (defaultAddress == null)
                                            {
                                                defaultAddress = customerAddresses.FirstOrDefault();
                                            }
                                            if (defaultAddress != null)
                                            {
                                                moduleFieldValues["customerzipcode"] = defaultAddress.PostCode;
                                                moduleFieldValues["customerpostalplace"] = defaultAddress.City;

                                                var cityAndZip = new List<string>() { defaultAddress.PostCode, defaultAddress.City }.Where(x => !string.IsNullOrEmpty(x));
                                                moduleFieldValues["customerzipandpostal"] = string.Join(" ", cityAndZip);
                                            }
                                        }
                                    }
                                    else
                                    {
                                        moduleFieldValues["customerzipcode"] = customerObj.PostCode;
                                        moduleFieldValues["customerpostalplace"] = customerObj.City;

                                        var cityAndZip = new List<string>() { customerObj.PostCode, customerObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                        moduleFieldValues["customerzipandpostal"] = string.Join(" ", cityAndZip);
                                    }
                                    moduleFieldValues["customerphone"] = $"{customerObj.Phone_Dialcode} {customerObj.Phone}";
                                    moduleFieldValues["customeremail"] = customerObj.Email;
                                }
                            }
                            moduleFieldValues["customer"] = customerName;
                            moduleFieldValues["CustomerName"] = customerName;
                            moduleFieldValues["CustomerFirstName"] = customerFirstName;
                            moduleFieldValues["CustomerMiddleName"] = customerMiddleName;
                            moduleFieldValues["CustomerLastName"] = customerLastName;

                            // user
                            string createdByName = string.Empty;
                            if (obj.Created_By > 0)
                            {
                                var createdByObj = await _userRepository.GetById(obj.Created_By ?? 0);
                                if (createdByObj != null)
                                {
                                    if (!string.IsNullOrEmpty(createdByObj.Name)) createdByName = createdByObj.Name;
                                }
                            }
                            moduleFieldValues["CreatedByName"] = createdByName;

                            // All other fields 
                            {
                                // status
                                var statusText = await getOfferStatusTextById(obj.Status ?? 0);
                                moduleFieldValues["status"] = statusText;
                                moduleFieldValues["Status"] = statusText;

                                // Customer address/delivery address
                                string customerAddress = string.Empty;
                                if (obj.DeliveryAddress > 0)
                                {
                                    var deliveryAddressObj = await _customerAddressRepository.GetSingle(x => x.Id == obj.DeliveryAddress);
                                    if (deliveryAddressObj != null)
                                    {
                                        var cityAndZip = new List<string>() { deliveryAddressObj.PostCode, deliveryAddressObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                        var cityAndZipStr = string.Join(" ", cityAndZip);

                                        var deliveryAddress = new List<string>() { deliveryAddressObj.Address1, deliveryAddressObj.Address2, cityAndZipStr }.Where(x => !string.IsNullOrEmpty(x));
                                        customerAddress = string.Join(", ", deliveryAddress);
                                    }
                                }
                                moduleFieldValues["deliveryaddress"] = customerAddress;

                                // contact
                                string contactName = string.Empty;
                                if (obj.Contact_Id != null && obj.Contact_Id > 0)
                                {
                                    var contactObj = await _contactRepository.GetById(obj.Contact_Id ?? 0);
                                    if (contactObj != null)
                                    {
                                        contactName = $"{contactObj.FirstName} {contactObj.LastName}";
                                    }
                                }
                                moduleFieldValues["contact"] = contactName;
                                moduleFieldValues["contactname"] = contactName;


                                if (obj.Project_Id != null && obj.Project_Id > 0)
                                {
                                    var projectObj = await _projectsRepo.GetById(obj.Project_Id ?? 0);
                                    if (projectObj != null)
                                    {
                                        // Project Number 
                                        moduleFieldValues["projectnumber"] = projectObj.Number;
                                        // Project Name
                                        moduleFieldValues["projectname"] = projectObj.Name;

                                        // Project Responsible
                                        string projectResponsibleName = string.Empty;
                                        if (projectObj.Responsible_Id != null && projectObj.Responsible_Id > 0)
                                        {
                                            var responsibleObj = allUsers.FirstOrDefault(x => x.Id == projectObj.Responsible_Id);
                                            if (responsibleObj != null)
                                            {
                                                projectResponsibleName = responsibleObj.Name;
                                            }
                                        }

                                        moduleFieldValues["projectresponsible"] = projectResponsibleName;
                                    }
                                }

                                // Project Leader
                                string projectLeaderName = string.Empty;
                                if (obj.ProjectLead_Id != null && obj.ProjectLead_Id > 0)
                                {
                                    var projectLeadUserObj = allUsers.FirstOrDefault(x => x.Id == obj.ProjectLead_Id);
                                    if (projectLeadUserObj != null)
                                    {
                                        projectLeaderName = projectLeadUserObj.Name;
                                    }
                                }
                                moduleFieldValues["projectleader"] = projectLeaderName;

                                // equipment
                                var offerEquipmentObj = await _offerEquipmentRepository.GetSingle(x => x.Offer_Id == obj.Id);
                                if (offerEquipmentObj != null)
                                {
                                    var equipmentObj = await _equipmentRepo.GetById(offerEquipmentObj.Equipment_Id);
                                    if (equipmentObj != null)
                                    {
                                        // Equipment Number 
                                        moduleFieldValues["equipmentnumber"] = equipmentObj.Number;

                                        // Equipment Name 
                                        moduleFieldValues["equipmentname"] = equipmentObj.Machine;

                                        // Equipment Model
                                        string fabricateName = string.Empty;
                                        if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
                                        {
                                            var fabriicateObj = await _equipmentFabricateRepository.GetById(equipmentObj.Fabricate_Id ?? 0);
                                            if (fabriicateObj != null)
                                            {
                                                fabricateName = fabriicateObj.Name;
                                            }
                                        }
                                        moduleFieldValues["equipmentfabricate"] = fabricateName;

                                        // Equipment Model
                                        string modelName = string.Empty;
                                        if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
                                        {
                                            var modelObj = await _equipmentModelRepository.GetById(equipmentObj.Model_Id ?? 0);
                                            if (modelObj != null)
                                            {
                                                modelName = modelObj.Name;
                                            }
                                        }
                                        moduleFieldValues["equipmentmodel"] = modelName;

                                        // Equipment Serial Number 
                                        moduleFieldValues["equipmentserialnumber"] = equipmentObj.Serial_Number;

                                        // Equipment Year 
                                        moduleFieldValues["equipmentyear"] = equipmentObj.Year;
                                    }
                                }

                                // Order type
                                string orderTypeName = string.Empty;
                                if (obj.Type != null && obj.Type > 0)
                                {
                                    var orderTypeObj = await _offerTypeRepository.GetSingle(x => x.Id == obj.Type);
                                    if (orderTypeObj != null)
                                    {
                                        orderTypeName = orderTypeObj.Name;
                                    }
                                }
                                moduleFieldValues["Offertype"] = orderTypeName;

                                // orderItems
                                var orderItemHtml = string.Empty;
                                var offerOrderOverviews = await _offerOrderOverviewRepository.GetMultiple(x => x.Offer_Id == recordId);
                                if (offerOrderOverviews != null && offerOrderOverviews.Any())
                                {
                                    orderItemHtml = @"<table style='border: 1px solid #bfbfbf; border-collapse: collapse; border-spacing: 0; width: 100%'>
                                                        <tr>
                                                            <th style='border: 1px solid #bfbfbf;'> Product </th>
                                                            <th style='border: 1px solid #bfbfbf;'> Incl. vat </th>
                                                        </tr>";

                                    foreach (var orderItem in offerOrderOverviews)
                                    {
                                        orderItemHtml += "<tr>";
                                        orderItemHtml += $"<td style='border: 1px solid #bfbfbf;'> {orderItem.Description} </td>";
                                        orderItemHtml += $"<td style='border: 1px solid #bfbfbf; text-align: right;'> {CommonHelper.FormatNumberToNorwegianFormat(Math.Round(orderItem.Price ?? 0, 2, MidpointRounding.AwayFromZero))} </td>";
                                        orderItemHtml += "</tr>";
                                    }

                                    orderItemHtml += @"<tr>
                                                        <th style='border: 1px solid #bfbfbf;'> Total </th>"
                                                      + $"<th style='border: 1px solid #bfbfbf; text-align: right;'> {CommonHelper.FormatNumberToNorwegianFormat(Math.Round(offerOrderOverviews.Sum(x => x.Price ?? 0), 2, MidpointRounding.AwayFromZero))} </th> " +
                                                      "</tr>";

                                    orderItemHtml += "</table>";
                                }

                                moduleFieldValues["overviewItems"] = orderItemHtml;

                                // Building address
                                string buildingAddress = string.Empty;
                                string buildingCity = string.Empty;
                                string buildingZip = string.Empty;

                                var orderBuildings = await _offerBuildingRepository.GetMultiple(x => x.Offer_Id == obj.Id);
                                if (orderBuildings != null && orderBuildings.Any())
                                {
                                    var buildingIds = orderBuildings.Select(x => x.Building_Id).ToList();
                                    var buildingObj = await _buildingsRepository.GetSingle(x => buildingIds.Contains(x.Id));
                                    if (buildingObj != null)
                                    {
                                        buildingAddress = buildingObj.Address ?? string.Empty; // string.Join(", ", buildingStrings);
                                        buildingCity = buildingObj.City ?? string.Empty;
                                        buildingZip = buildingObj.Zip ?? string.Empty;
                                    }
                                }
                                moduleFieldValues["building_address"] = buildingAddress;
                                moduleFieldValues["building_zip"] = buildingZip;
                                moduleFieldValues["building_city"] = buildingCity;

                                // Notification url
                                string webUrl = _configuration["WebUrl"];
                                string notificationUrl = $"{webUrl}offers/{obj.Id}/detail";
                                moduleFieldValues["NotificationUrl"] = notificationUrl;
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PROJECT://Project
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Project].*
                                        from [Project]
                                        where [Project].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Project>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EMPLOYEE: //Employee
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [User].*
                                        from [User]
                                        where [User].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<User>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.BUILDING: //Building
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Building].*
                                        from [Building]
                                        where [Building].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Building>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EVENT: //Event
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Event].*
                                        from [Event]
                                        where [Event].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Event>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.CHEMICALLIST: //ChemicalList
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [ChemicalList].*
                                        from [ChemicalList]
                                        where [ChemicalList].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<ChemicalList>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EXPERTISE: //Expertise
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Expertise].*
                                        from [Expertise]
                                        where [Expertise].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Expertise>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.HSE: // HSE
                    {
                    }
                    break;
                case (int)ModuleIdConstants.TASK: //Task
                    {
                        var obj = await _todoRepo.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // AssignedTo
                            string assignedToName = string.Empty;
                            var taskAssignees = await _taskAssigneeRepo.GetMultiple(x => x.TaskId == obj.Id);
                            if (taskAssignees != null && taskAssignees.Any())
                            {
                                var taskAssigneeUserIds = taskAssignees.Select(x => x.UserId);

                                var assignees = allUsers.Where(x => taskAssigneeUserIds.Contains(x.Id)).Select(x => x.Name).Where(x => !string.IsNullOrEmpty(x));
                                if (assignees != null && assignees.Any())
                                {
                                    assignedToName = string.Join(", ", assignees);
                                }
                            }

                            moduleFieldValues["AssignedTo"] = assignedToName;

                            // Task url
                            string webUrl = _configuration["WebUrl"];
                            moduleFieldValues["TaskUrl"] = $"{webUrl}tasks/actions/{obj.Id}";

                            // Task mobile url
                            string mobileUrl = _configuration["PwaUrl"];
                            moduleFieldValues["TaskMobileUrl"] = $"{mobileUrl}tasks/actions/{obj.Id}";

                            //Created by
                            string createdByName = string.Empty;
                            if (obj.CreatedBy != null && obj.CreatedBy > 0)
                            {
                                var createdByObj = allUsers.FirstOrDefault(x => x.Id == obj.CreatedBy);
                                if (createdByObj != null)
                                {
                                    createdByName = createdByObj.Name;
                                }
                            }
                            moduleFieldValues["CreatedBy"] = createdByName;

                            //Updated by
                            string updatedByName = string.Empty;
                            if (obj.UpdatedBy != null && obj.UpdatedBy > 0)
                            {
                                var updatedByObj = allUsers.FirstOrDefault(x => x.Id == obj.UpdatedBy);
                                if (updatedByObj != null)
                                {
                                    updatedByName = updatedByObj.Name;
                                }
                            }
                            moduleFieldValues["UpdatedBy"] = updatedByName;

                            // Task status
                            if (obj.TaskStatusId > 0)
                            {
                                var statusText = "";
                                var statusObj = await _todoStatusRepo.GetSingle(x => x.Id == obj.TaskStatusId);
                                if (statusObj != null)
                                {
                                    statusText = statusObj.Name;
                                }
                                moduleFieldValues["TaskStatus"] = statusText;
                            }

                            // Customer
                            if (obj.CustomerId != null && obj.CustomerId > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.CustomerId ?? 0);
                                moduleFieldValues["Customer"] = customerObj != null ? customerObj.Name : string.Empty;
                            }

                            // Equipment
                            if (obj.EquipmentId != null && obj.EquipmentId > 0)
                            {
                                var equipmentObj = await _equipmentRepo.GetById(obj.CustomerId ?? 0);
                                moduleFieldValues["Equipment"] = equipmentObj != null ? equipmentObj.Machine : string.Empty;
                            }

                            // Order
                            if (obj.ProjectId != null && obj.ProjectId > 0)
                            {
                                var orderObj = await _ordersRepository.GetById(obj.ProjectId ?? 0);
                                moduleFieldValues["Project"] = orderObj != null ? $"{orderObj.Number}-{orderObj.Name}" : string.Empty;
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PRODUCT: //Product
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Product].*
                                        from [Product]
                                        where [Product].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Product>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER: //SupplierOrder
                    {
                        var obj = await _warehouseOrderRepository.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            // Warehouse
                            if (obj.WarehouseId != 0)
                            {
                                var warehouseobj = await _warehouseRepository.GetById(obj.WarehouseId);
                                if (warehouseobj != null) moduleFieldValues["WarehouseName"] = warehouseobj.Name;
                            }

                            // Destination Warehouse
                            if (obj.DestinationWarehouseId != null && obj.DestinationWarehouseId > 0)
                            {
                                var destinationWarehouseobj = await _warehouseRepository.GetById(obj.DestinationWarehouseId ?? 0);
                                if (destinationWarehouseobj != null) moduleFieldValues["DestinationWarehouseName"] = destinationWarehouseobj.Name;
                            }

                            // responsible
                            if (obj.Responsible != null && obj.Responsible > 0)
                            {
                                var responsibleObj = allUsers.FirstOrDefault(x => x.Id == obj.Responsible);
                                moduleFieldValues["ResponsibleName"] = responsibleObj != null ? responsibleObj.Name : string.Empty;
                            }

                            // deliverto
                            if (obj.DeliverTo != null && obj.DeliverTo > 0)
                            {
                                var deliverToObj = await _customerRepository.GetById(obj.DeliverTo ?? 0);
                                moduleFieldValues["DeliverTo"] = deliverToObj != null ? deliverToObj.Name : string.Empty;
                            }

                            // deliverto address
                            if (obj.DeliveryAddress != null && obj.DeliveryAddress > 0)
                            {
                                var deliveryAddressObj = await _customerAddressRepository.GetById(obj.DeliveryAddress ?? 0);
                                if (deliveryAddressObj != null)
                                {
                                    var cityAndZip = new List<string>() { deliveryAddressObj.PostCode, deliveryAddressObj.City }.Where(x => !string.IsNullOrEmpty(x));
                                    var cityAndZipStr = string.Join(" ", cityAndZip);

                                    var deliveryAddressProperties = new List<string>() { deliveryAddressObj.Address1, deliveryAddressObj.Address2, cityAndZipStr }.Where(x => !string.IsNullOrEmpty(x));
                                    var deliveryAddressCombined = string.Join(", ", deliveryAddressProperties.Where(x => !string.IsNullOrEmpty(x)));
                                    moduleFieldValues["DeliveryAddress"] = deliveryAddressCombined;
                                }
                            }

                            // supplier
                            if (obj.SupplierId > 0)
                            {
                                var supplierObj = await _customerRepository.GetById(obj.SupplierId);
                                moduleFieldValues["SupplierName"] = supplierObj != null ? supplierObj.Name : string.Empty;
                            }

                            // supplier contact
                            if (obj.SupplierContactId != null && obj.SupplierContactId > 0)
                            {
                                var supplierContactObj = await _contactRepository.GetById(obj.SupplierContactId ?? 0);
                                moduleFieldValues["SupplierContactName"] = supplierContactObj != null ? $"{supplierContactObj.FirstName} {supplierContactObj.LastName}" : string.Empty;
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [InternalEquipment].*
                                        from [InternalEquipment]
                                        where [InternalEquipment].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<InternalEquipment>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INVOICE:
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Invoice].*
                                        from [Invoice]
                                        where [Invoice].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObjs = await _dbProcedureRepository.ExecuteCustomScript<Invoice>(query, parameters);

                        if (recordObjs != null && recordObjs.Any())
                        {
                            var recordObj = recordObjs.FirstOrDefault();

                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj);

                            var kidNumber = await GenerateKidNunmber(recordObj.Number.ToString(), recordObj.Customer_Id ?? 0);
                            moduleFieldValues["KidNumber"] = kidNumber?.KidNumber ?? string.Empty;

                            decimal grandTotal = 0;
                            decimal sumExVat = 0;
                            decimal sumMva = 0;
                            var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == recordObj.Id);
                            if (invoiceItems != null && invoiceItems.Any())
                            {
                                var totalValues = _pricesCalculationServices.CalculateTotalValues(recordObj, invoiceItems.ToList());
                                if (totalValues != null)
                                {
                                    sumExVat = totalValues.Sum;
                                    sumExVat = Math.Round(sumExVat, 2, MidpointRounding.AwayFromZero);

                                    sumMva = totalValues.Mva;
                                    sumMva = Math.Round(sumMva, 2, MidpointRounding.AwayFromZero);

                                    grandTotal = Math.Round(sumExVat + sumMva, 2, MidpointRounding.AwayFromZero);
                                }
                            }

                            moduleFieldValues["Sum_Incl_Vat"] = grandTotal;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.APPOINTMENT:
                    {
                        var obj = await _appointmentRepository.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                            // CustomerName
                            string orderCustomerName = string.Empty;
                            if (obj.OrderId != null && obj.OrderId > 0)
                            {
                                var orderObj = await _ordersRepository.GetSingle(x => x.Id == obj.OrderId);
                                if (orderObj != null && orderObj.CustomerId != 0)
                                {
                                    var customerObj = await _customerRepository.GetSingle(x => x.Id == orderObj.CustomerId);
                                    if (customerObj != null)
                                    {
                                        orderCustomerName = customerObj.Name;
                                    }
                                }
                            }
                            moduleFieldValues["CustomerName"] = orderCustomerName;

                            // Number
                            string orderNumber = string.Empty;
                            if (obj.OrderId != null && obj.OrderId > 0)
                            {
                                var orderObj = await _ordersRepository.GetSingle(x => x.Id == obj.OrderId);
                                if (orderObj != null && orderObj.Number != 0)
                                {
                                    orderNumber = orderObj.Number.ToString();
                                }
                            }
                            moduleFieldValues["Number"] = orderNumber;

                            // Status
                            string statusName = string.Empty;
                            var statusObj = await _calendarStateRepository.GetSingle(x => x.Id == obj.Status);
                            if (statusObj != null)
                            {
                                statusName = statusObj.Name;
                            }
                            moduleFieldValues["Status"] = statusName;

                            // Type
                            string typeName = string.Empty;
                            var typeObj = await _calendarTypeRepository.GetSingle(x => x.Id == obj.Type);
                            if (typeObj != null)
                            {
                                typeName = typeObj.Name;
                            }
                            moduleFieldValues["AppointmentType"] = typeName;

                            // Startdate format
                            if (obj.StartDate != null)
                            {
                                moduleFieldValues["StartDate"] = obj.StartDate.Value.Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);

                            }
                            string webUrl = _configuration["WebUrl"];

                            var leadOrCustomerName = string.Empty;
                            var leadOrCustomerPhone = string.Empty;
                            var leadOrCustomerEmail = string.Empty;
                            var leadOrCustomerResponsibleName = string.Empty;
                            string leadOrCustomerUrl = string.Empty;

                            if (obj.LeadId != null && obj.LeadId > 0)
                            {
                                var leadObj = await _leadRepository.GetById(obj.LeadId ?? 0);
                                if (leadObj != null)
                                {

                                    leadOrCustomerUrl = $"{webUrl}leads/{leadObj.Id}/detail";

                                    leadOrCustomerName = leadObj.Name ?? string.Empty;
                                    leadOrCustomerPhone = leadObj.Phone ?? string.Empty;
                                    leadOrCustomerEmail = leadObj.Email ?? string.Empty;

                                    if (leadObj.Responsible != null && leadObj.Responsible > 0)
                                    {
                                        var responsibleObj = await _usersRepo.GetById(leadObj.Responsible ?? 0);
                                        if (responsibleObj != null)
                                        {
                                            leadOrCustomerResponsibleName = responsibleObj.Name ?? string.Empty;
                                        }
                                    }
                                }
                            }
                            else if (obj.CustomerId != null && obj.CustomerId > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.CustomerId ?? 0);
                                if (customerObj != null)
                                {
                                    leadOrCustomerUrl = $"{webUrl}customers/{customerObj.Id}/detail";


                                    leadOrCustomerName = customerObj.Name ?? string.Empty;
                                    leadOrCustomerPhone = customerObj.Phone ?? string.Empty;
                                    leadOrCustomerEmail = customerObj.Email ?? string.Empty;

                                    if (customerObj.ResponsibleId != null && customerObj.ResponsibleId > 0)
                                    {
                                        var responsibleObj = await _usersRepo.GetById(customerObj.ResponsibleId ?? 0);
                                        if (responsibleObj != null)
                                        {
                                            leadOrCustomerResponsibleName = responsibleObj.Name ?? string.Empty;
                                        }
                                    }
                                }
                            }

                            moduleFieldValues["CustomerOrLeadName"] = leadOrCustomerName;
                            moduleFieldValues["CustomerOrLeadEmail"] = leadOrCustomerEmail;
                            moduleFieldValues["CustomerOrLeadPhone"] = leadOrCustomerPhone;
                            moduleFieldValues["CustomerOrLeadResponsible"] = leadOrCustomerResponsibleName;
                            moduleFieldValues["CustomerOrLeadLink"] = leadOrCustomerUrl;


                            // Duration
                            string appointStartsAt = string.IsNullOrEmpty(obj.StartAt) ? "00:00" : obj.StartAt;
                            string appointEndsAt = string.IsNullOrEmpty(obj.EndAt) ? "23:00" : obj.EndAt;
                            string date = DateTime.Today.ToString("dd-MM-yyyy");
                            var startDateTime = DateTime.ParseExact(date + " " + appointStartsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
                            var endDateTime = DateTime.ParseExact(date + " " + appointEndsAt, "dd-MM-yyyy HH:mm", CultureInfo.InvariantCulture);
                            TimeSpan timeSpan = endDateTime - startDateTime;
                            moduleFieldValues["Duration"] = CommonHelper.FormatNumberToNorwegianFormat(timeSpan.TotalHours);

                        }
                    }
                    break;
                case (int)ModuleIdConstants.EXPENSE:
                    {
                        DynamicParameters parameters = new DynamicParameters();

                        var query = @"Select 
                                        [Expense].*,
                                        ExpensePaymentType.Name As ExpensePaymentType_Name,
                                        Project.Name As Project_Name,
                                        Project.Number As Project_Number,
                                        [Order].Name As Order_Name,
                                        [Order].Number As Order_Number
                                        from [Expense]
                                        LEFT JOIN [Order] ON [Order].Id = [Expense].Order_Id
                                        LEFT JOIN Project ON Project.Id = [Expense].Project_Id
                                        LEFT JOIN ExpensePaymentType ON ExpensePaymentType.Id = [Expense].ExpensePaymentTypeId
                                        where [Expense].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_ExpenseWithPlacholders>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INSPECTION: // Inspection
                    {
                        var obj = await _inspectionRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
	                                        Inspection.*,
	                                        Customer.Name As CustomerName,
	                                        InspectedBy.Name As InspectedByName,
	                                        Equipment.Serial_Number As EquipmentSerialNumber,
	                                        Equipment.Machine As EquipmentName,
	                                        Equipment.Number As EquipmentNumber,
	                                        Equipment.Location As EquipmentLocation,
	                                        Building.Short_Name As EquipmentBuildingShortName,
	                                        Building.Address As EquipmentBuildingAddress,
	                                        EquipmentCustomer.Name As EquipmentCustomerName,
                                            
                                            [InspectionWorkType].Name as WorkTypeName,
                                            [InspectionWorkType].Value as WorkTypeValue,
			                                [InspectionControlType].Name as ControlTypeName

                                        From  Inspection 

                                        LEFT JOIN Equipment On Equipment.Id = Inspection.EquipmentId
                                        LEFT JOIN Building On Building.Id = Equipment.Building_Id
                                        LEFT JOIN Customer On Customer.Id = Inspection.CustomerId

                                        LEFT JOIN Customer As EquipmentCustomer On EquipmentCustomer.Id = Equipment.Customer_Id
                                        LEFT JOIN [User] As InspectedBy On InspectedBy.Id = Inspection.InspectedBy
                                        LEFT JOIN [InspectionControlType] ON InspectionControlType.Id = Inspection.TypeId
		                                LEFT JOIN [InspectionWorkType] ON InspectionWorkType.Id = Inspection.WorkTypeId

                                        where Inspection.Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_InspectionWithPlacholders>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            var inspectionObj = recordObj.FirstOrDefault();
                            inspectionObj.StatusText = await getInspectionStatusTextById(inspectionObj.Status);

                            moduleFieldValues = CommonHelper.ToDictionary<object>(inspectionObj);
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PRODUCTION_ORDER_ITEM:
                    {
                        var obj = await _productionOrderItemRepository.GetById(recordId);
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

                            string orderNumber = string.Empty;
                            string saleOrderName = string.Empty;
                            string saleOrderNumber = string.Empty;
                            var productName = string.Empty;
                            var productNumber = string.Empty;

                            if (obj.Order_Id > 0)
                            {
                                var productionOrderObj = await _productionOrderRepository.GetSingle(x => x.Id == obj.Order_Id);
                                if (productionOrderObj != null)
                                {
                                    orderNumber = productionOrderObj.Number;

                                    var saleOrderObj = await _ordersRepository.GetSingle(x => x.Id == productionOrderObj.SaleOrderId);
                                    if (saleOrderObj != null)
                                    {
                                        saleOrderName = saleOrderObj.Name;
                                        if (saleOrderObj.Number != null && saleOrderObj.Number > 0)
                                        {
                                            saleOrderNumber = saleOrderObj.Number.Value.ToString();
                                        }
                                    }
                                }
                            }

                            if (obj.Product_Id > 0)
                            {
                                var productObj = await _productsRepository.GetSingle(x => x.Id == obj.Product_Id);
                                if (productObj != null)
                                {
                                    productName = productObj.Name;
                                    productNumber = productObj.Number;
                                }
                            }

                            moduleFieldValues["Production_Order_Number"] = orderNumber;
                            moduleFieldValues["Sale_Order_Number"] = saleOrderNumber;
                            moduleFieldValues["Sale_Order_Name"] = saleOrderName;

                            moduleFieldValues["Product_Number"] = productNumber;
                            moduleFieldValues["Product_Name"] = productName;

                            moduleFieldValues["Product_Batch"] = obj.BatchNumber;
                            moduleFieldValues["Product_Qty"] = obj.In_Production ?? 0;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.BOOKING: //Booking
                    {
                        DynamicParameters parameters = new DynamicParameters();
                        var query = @"Select 
                                        [Booking].*
                                        from [Booking]
                                        where [Booking].Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<Booking>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                        }
                    }
                    break;
            }

            var commonSettings = await _commonSettinRepository.GetSingle(x => x.Id != 0);
            string commonSetting_machinechecklistfooter_description = string.Empty;
            string partyName = string.Empty;
            if (commonSettings != null)
            {
                if (!string.IsNullOrEmpty(commonSettings.PartyName)) partyName = commonSettings.PartyName;
                if (!string.IsNullOrEmpty(commonSettings.MachineChecklistFooter_Description)) commonSetting_machinechecklistfooter_description = commonSettings.MachineChecklistFooter_Description;
            }

            moduleFieldValues["commonsetting_machinechecklistfooter_description"] = commonSetting_machinechecklistfooter_description;
            moduleFieldValues["OrganizationName"] = partyName;


            //sender info
            var senderName = string.Empty;
            var senderEmail = string.Empty;
            var senderMobile = string.Empty;
            var senderWorkPhone = string.Empty;
            var userObj = await _userRepository.GetById(userId);
            if (userObj != null)
            {
                if (!string.IsNullOrEmpty(userObj.Name)) senderName = userObj.Name;
                if (!string.IsNullOrEmpty(userObj.Email)) senderEmail = userObj.Email;
                if (!string.IsNullOrEmpty(userObj.Mobile)) senderMobile = userObj.Mobile;
                if (!string.IsNullOrEmpty(userObj.WorkPhone)) senderWorkPhone = userObj.WorkPhone;

                if (!string.IsNullOrEmpty(userObj.Phone_Dialcode) && !string.IsNullOrEmpty(senderMobile))
                {
                    senderMobile = $"{userObj.Phone_Dialcode} {senderMobile}";
                }

                if (!string.IsNullOrEmpty(userObj.WorkPhone_Dialcode) && !string.IsNullOrEmpty(senderWorkPhone))
                {
                    senderWorkPhone = $"{userObj.WorkPhone_Dialcode} {senderWorkPhone}";
                }
            }

            moduleFieldValues["SenderEmail"] = senderEmail;
            moduleFieldValues["SenderName"] = senderName;
            moduleFieldValues["SenderMobile"] = senderMobile;
            moduleFieldValues["SenderWorkMobile"] = senderWorkPhone;
            moduleFieldValues["DateTime"] = DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            // logged in user info
            moduleFieldValues["LoggedinUserName"] = senderName;
            moduleFieldValues["LoggedinUserEmail"] = senderEmail;

            var loggedInCertificateNumber = string.Empty;
            if (_userAccessServices != null)
            {
                loggedInCertificateNumber = await _userAccessServices.GetUserCertificateNumber(userId);
            }
            moduleFieldValues["LoggedinUserCertificateNumber"] = loggedInCertificateNumber;

            // do the template filling action here
            foreach (var item in properties)
            {
                if (!moduleFieldValues.ContainsKey(item.Key))
                {
                    moduleFieldValues[item.Key] = item.Value;
                }
            }

            foreach (var item in moduleFieldValues)
            {
                if (item.Value != null && item.Value.GetType() == typeof(DateTime))
                {
                    moduleFieldValues[item.Key] = ((DateTime)item.Value).ToString("dd.MM.yyyy");
                }
            }

            return moduleFieldValues;
        }

        private async Task<KidNumberStringObject> GenerateKidNunmber(string invoiceNumber, int customerId)
        {
            KidNumberStringObject kidNumberObject = new KidNumberStringObject();
            string customerAccNumber = string.Empty;
            var customerObj = await _customerRepository.GetById(customerId);
            if (customerObj != null && customerObj.Custom_Number != null)
            {
                customerAccNumber = customerObj.Custom_Number.ToString();
            }
            kidNumberObject.KidNumber = InvoiceHelper.CreateInvoiceKIDNumber(invoiceNumber, customerAccNumber, await _systemConfigurationRepository.GetSingle(x => x.Id != 0));
            return kidNumberObject;
        }

        private async Task<CustomQuery_SpecificInspectionWithPlacholders> getPlaceholdersForInspection(int recordId)
        {
            var obj = await _inspectionRepository.GetById(recordId);
            DynamicParameters parameters = new DynamicParameters();
            var query = @"Select 
	                        Inspection.[ControlNumber] AS Inspection_ControlNumber,
                            Inspection.[Date] AS Inspection_Date,
                            Inspection.[Status] AS Inspection_Status,
                            Inspection.[NextInspection] AS Inspection_NextVisitDate,
	                        Customer.Name As CustomerName,
	                        InspectedBy.Name As Inspection_InspectedbyName,
                            CONCAT(Contact.[Firstname], ' ', Contact.[LastName]) AS Inspection_ContactName,
                            [InspectionWorkType].Name as Inspection_WorkTypeName,
                            [InspectionWorkType].Value as Inspection_WorkTypeValue,
			                [InspectionControlType].Name as Inspection_ControlTypeName
                        From  Inspection 
                        LEFT JOIN Customer On Customer.Id = Inspection.CustomerId
                        LEFT JOIN Contact On Contact.Id = Inspection.ContactId
                        LEFT JOIN [User] As InspectedBy On InspectedBy.Id = Inspection.InspectedBy
                        LEFT JOIN [InspectionControlType] ON InspectionControlType.Id = Inspection.TypeId
		                LEFT JOIN [InspectionWorkType] ON InspectionWorkType.Id = Inspection.WorkTypeId
                        
                        where Inspection.Id = @recordId"
            ;

            parameters.Add("@recordId", recordId);

            var recordObj = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_SpecificInspectionWithPlacholders>(query, parameters);

            if (recordObj != null && recordObj.Any())
            {
                var inspectionObj = recordObj.FirstOrDefault();
                // inspectionObj.Inspection_Status = await getInspectionStatusTextById(inspectionObj.Inspection_Status);
                return inspectionObj;
            }
            return null;
        }

        private async Task<string> getOrderStatusTextById(int status)
        {
            var statusText = "";
            if (status > 0)
            {
                var statusObj = await _orderStatusListRepository.GetSingle(x => x.Status == status);
                if (statusObj != null)
                {
                    statusText = statusObj.Name;
                    if (statusObj.Status < 8)
                    {
                        var translationObj = await _translationRepo.GetSingle(x => x.SectionKey == "orderStatus" && x.Key == statusObj.Name);
                        if (translationObj != null)
                        {
                            statusText = translationObj.No_Value;
                        }
                    }
                }
            }
            return statusText;
        }

        private async Task<string> getInspectionStatusTextById(string status)
        {
            var statusText = "";
            var translatonKey = "";
            if (!string.IsNullOrEmpty(status))
            {
                switch (status)
                {
                    case "not_controlled":
                        {
                            statusText = "Ikke kontrollert";
                            translatonKey = "notControlled";
                            break;
                        }
                    case "not_approved":
                        {
                            statusText = "Ikke godkjent";
                            translatonKey = "notApproved";
                            break;
                        }
                    case "approved":
                        {
                            statusText = "Godkjent";
                            translatonKey = "approved";
                            break;
                        }
                    case "repaired_approved":
                        {
                            statusText = "Repaired approved";
                            translatonKey = "repairedApproved";
                            break;
                        }
                    case "repaired_approved_with_remarks":
                        {
                            statusText = "Godkjent med unntak";
                            translatonKey = "repairedApprovedWithRemarks";
                            break;
                        }
                    case "approved_with_remarks":
                        {
                           statusText = "Godkjent med merknader";
                            translatonKey = "approvedWithRemarks";
                            break;
                        }
                    case "overdue":
                        {
                            statusText = "Passert";
                            translatonKey = "Overdue";
                            break;
                        }
                }

                if (!string.IsNullOrEmpty(translatonKey))
                {
                    var translationObj = await _translationRepo.GetSingle(x => x.SectionKey == "common" && x.Key == translatonKey);
                    if (translationObj != null)
                    {
                        statusText = translationObj.No_Value;
                    }
                }
            }

            return statusText;
        }

        private async Task<string> getOfferStatusTextById(int status)
        {
            var statusText = "";
            if (status > 0)
            {
                var statusObj = await _offerStatusListRepository.GetSingle(x => x.Status == status);
                if (statusObj != null)
                {
                    statusText = statusObj.Name;
                    if (statusObj.Status <= 6)
                    {
                        var translationProps = statusObj.Name.Split(".");

                        if (translationProps != null && translationProps.Any() && translationProps.Count() == 3)
                        {
                            var sectionKey = translationProps[1];

                            var translationObj = await _translationRepo.GetSingle(x => x.SectionKey == sectionKey && x.Key == translationProps[2]);
                            if (translationObj != null)
                            {
                                statusText = translationObj.No_Value;
                            }
                        }
                    }
                }
            }
            return statusText;
        }

        private NameParts splitName(string fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
            {
                return new NameParts();
            }

            // Split by whitespace and remove empty entries
            var parts = fullName.Trim()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            var result = new NameParts();

            if (parts.Length == 1)
            {
                // Only one name provided - treat as first name
                result.FirstName = parts[0];
            }
            else if (parts.Length == 2)
            {
                // Two names - first and last
                result.FirstName = parts[0];
                result.LastName = parts[1];
            }
            else if (parts.Length >= 3)
            {
                // Three or more names
                result.FirstName = parts[0];
                result.LastName = parts[parts.Length - 1];
                // Everything in between is middle name
                result.MiddleName = string.Join(" ", parts.Skip(1).Take(parts.Length - 2));
            }

            return result;
        }
    }
}
