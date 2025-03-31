using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ModuleFolderServices : IModuleFolderServices
    {
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAzureFolderServices _azureFolderServices;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IAuthServices _authServices;
        private readonly IInvoicePdfServices _invoicePdfServices;

        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;

        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<OfferEquipment> _offerEquipmentRepository;
        private readonly IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository;
        private readonly IDBRepository<Refrigerant> _refrigerentRepository;

        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<OrderStatusList> _orderStatusListRepository;
        private readonly IDBRepository<OfferStatusList> _offerStatusListRepository;
        
        private readonly IDBRepository<InternalEquipment> _internalEquipmentRepository;
        private readonly IDBRepository<Equipment> _equipmentRepo;
        private readonly IDBRepository<ChemicalList> _chemicalListRepo;
        private readonly IDBRepository<Expertise> _expertiseRepo;
        
        private readonly IDBRepository<ToDo> _todoRepo;
        private readonly IDBRepository<ToDoStatusType> _todoStatusRepo;
        private readonly IDBRepository<User> _usersRepo;
        private readonly IDBRepository<Offer> _offersRepo;
        
        private readonly IDBRepository<Project> _projectsRepo;
        private readonly IDBRepository<Event> _eventsRepo;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        
        private readonly IDBRepository<Expense> _expensesRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepo;
        private readonly IDBRepository<Invoice> _invoiceRepository;
        
        private readonly IDBRepository<Warehouse> _warehouseRepository;
        private readonly IDBRepository<Appointment> _appointmentRepository;
        private readonly IDBRepository<CalendarMeetingType> _calendarTypeRepository;
        private readonly IDBRepository<CalendarMeetingState> _calendarStateRepository;
        
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        private readonly IDBRepository<ProductionOrderItem> _productionOrderItemRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<OrderType> _orderTypeRepository;
        
        private readonly IDBRepository<OfferType> _offerTypeRepository;
        private readonly IDBRepository<OfferOrderOverview> _offerOrderOverviewRepository;
        private readonly IDBRepository<OrderOverview> _orderOverviewRepository;
        private readonly IDBRepository<CommonSetting> _commonSettinRepository;
        private readonly IDBRepository<InvoiceItem> _invoiceItemRepository;
        private readonly IDBRepository<InspectionControlType> _inspectionControlTypeRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionDetailRepository;

        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;

        private int userId = 0;

        public ModuleFolderServices(ISharePointFolderServices sharePointFolderServices,
            ISharePointGraphServices sharePointGraphServices,
            IAzureFolderServices azureFolderServices,
            IAzureStorageServices azureStorageServices,
            IInvoiceServices invoiceServices,
            IAuthServices authServices,
            IInvoicePdfServices invoicePdfServices,
            IDBRepository<User> userRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Lead> leadRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<InvoiceItem> invoiceItemRepository,
            IDBRepository<InternalEquipment> internalEquipmentRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<OfferEquipment> offerEquipmentRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<OrderStatusList> orderStatusListRepository,
            IDBRepository<Equipment> equipmentRepo,
            IDBRepository<EquipmentRefrigerantDetail> equipmentRefrigerentDetailRepository,
            IDBRepository<Refrigerant> refrigerentRepository,
            IDBRepository<ChemicalList> chemicalListRepo,
            IDBRepository<Expertise> expertiseRepo,
            IDBRepository<User> usersRepo,
            IDBRepository<Offer> offersRepo,
            IDBRepository<Project> projectsRepo,
            IDBRepository<ToDo> todoRepo,
            IDBRepository<ToDoStatusType> todoStatusRepo,
            IDBRepository<Event> eventsRepo,
            IDBRepository<Product> productsRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<Expense> expenseRepository,
            IDBRepository<OfferStatusList> offerStatusListRepository,
            IDBRepository<DAL.Models.Translation> translationRepo,
            IDBRepository<Invoice> invoiceRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<Warehouse> warehouseRepository,
            IDBRepository<Appointment> appointmentRepository,
            IDBRepository<CalendarMeetingType> calendarTypeRepository,
            IDBRepository<CalendarMeetingState> calendarStateRepository,
            IDBRepository<ProductionOrder> productionOrderRepository,
            IDBRepository<ProductionOrderItem> productionOrderItemRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<OrderType> orderTypeRepository,
            IDBRepository<OfferType> offerTypeRepository,
            IDBRepository<OfferOrderOverview> offerOrderOverviewRepository,
            IDBRepository<OrderOverview> orderOverviewRepository,
            IDBRepository<CommonSetting> commonSettinRepository,
            IDBRepository<InspectionControlType> inspectionControlTypeRepository,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepository,
            IDBProcedureRepository dbProcedureRepository,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment
            )
        {
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointGraphServices = sharePointGraphServices;
            _azureFolderServices = azureFolderServices;
            _azureStorageServices = azureStorageServices;
            _authServices = authServices;

            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _contactRepository = contactRepository;
            _leadRepository = leadRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _invoiceItemRepository = invoiceItemRepository;
            _invoicePdfServices = invoicePdfServices;
            _orderEquipmentRepository = orderEquipmentRepository;
            _equipmentRefrigerentDetailRepository = equipmentRefrigerentDetailRepository;
            _refrigerentRepository = refrigerentRepository;
            _offerEquipmentRepository = offerEquipmentRepository;
            _buildingsRepository = buildingsRepository;
            _serviceContractRepository = serviceContractRepository;
            _ordersRepository = ordersRepository;
            _orderStatusListRepository = orderStatusListRepository;
            _equipmentRepo = equipmentRepo;
            _chemicalListRepo = chemicalListRepo;
            _expertiseRepo = expertiseRepo;
            _usersRepo = usersRepo;
            _offersRepo = offersRepo;
            _projectsRepo = projectsRepo;
            _eventsRepo = eventsRepo;
            _todoRepo = todoRepo;
            _todoStatusRepo = todoStatusRepo;
            _offerStatusListRepository = offerStatusListRepository;
            _productsRepository = productsRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _tenantsRepository = tenantsRepository;
            _translationRepo = translationRepo;
            _expensesRepository = expenseRepository;
            _invoiceRepository = invoiceRepository;
            _warehouseRepository = warehouseRepository;
            _appointmentRepository = appointmentRepository;
            _calendarTypeRepository = calendarTypeRepository;
            _calendarStateRepository = calendarStateRepository;
            _productionOrderRepository = productionOrderRepository;
            _productionOrderItemRepository = productionOrderItemRepository;
            _inspectionRepository = inspectionRepository;
            _orderTypeRepository = orderTypeRepository;
            _offerTypeRepository = offerTypeRepository;
            _offerOrderOverviewRepository = offerOrderOverviewRepository;
            _orderOverviewRepository = orderOverviewRepository;
            _commonSettinRepository = commonSettinRepository;
            _inspectionControlTypeRepository = inspectionControlTypeRepository;
            _equipmentInspectionDetailRepository = equipmentInspectionDetailRepository;

            _dbProcedureRepository = dbProcedureRepository;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;
            
            userId = _authServices.GetUserId();
        }

        public async Task<string> GetRecordsSharePoinFoldertId(int module, int recordId)
        {
            string folderId = null;
            switch (module)
            {
                case (int)ModuleIdConstants.ORDER:
                    {
                        var obj = await _ordersRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncOrderFolder(obj);
                            await _ordersRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.CUSTOMER:
                    {
                        var obj = await _customerRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncCustomerFolder(obj);
                            await _customerRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EQUIPMENT:
                    {
                        var obj = await _equipmentRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncEquipmentFolder(obj);
                            await _equipmentRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.OFFER:
                    {
                        var obj = await _offersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncOfferFolder(obj);
                            await _offersRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PROJECT:
                    {
                        var obj = await _projectsRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncProjectFolder(obj);
                            await _projectsRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EMPLOYEE:
                    {
                        var obj = await _usersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncEmployeeFolder(obj);
                            await _usersRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.BUILDING:
                    {
                        var obj = await _buildingsRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncBuildingFolder(obj);
                            await _buildingsRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EVENT:
                    {
                        var obj = await _eventsRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncEventsFolder(obj);
                            await _eventsRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.CHEMICALLIST:
                    {
                        var obj = await _chemicalListRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncChemicalListFolder(obj);
                            await _chemicalListRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.EXPERTISE:
                    {
                        var obj = await _expertiseRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncExpertiseFolder(obj);
                            await _expertiseRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.HSE:
                    {
                        folderId = await FindHseBaseFolderId();
                    }
                    break;
                case (int)ModuleIdConstants.TASK:
                    {
                        var obj = await _todoRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncTodoFolder(obj);
                            await _todoRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PRODUCT:
                    {
                        var obj = await _productsRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncProductFolder(obj);
                            await _productsRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER:
                    {
                        var obj = await _warehouseOrderRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncSupplierOrderFolder(obj);
                            await _warehouseOrderRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INTERNAL_EQUIPMENT:
                    {
                        var obj = await _internalEquipmentRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncInternalEquipmentFolder(obj);
                            await _internalEquipmentRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 16: //Expense
                    {
                        var obj = await _expensesRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncExpenseFolder(obj);
                            await _expensesRepository.Update(obj);
                            folderId = obj.Sharepoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PRODUCTION_ORDER:
                    {
                        var obj = await _productionOrderRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncProductionOrder(obj);
                            await _productionOrderRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.LEAD:
                    {
                        var obj = await _leadRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncLeadFolder(obj);
                            await _leadRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INSPECTION:
                    {
                        var obj = await _inspectionRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncInspectionFolder(obj);
                            await _inspectionRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.SERVICECONTRACT:
                    {
                        var obj = await _serviceContractRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncServiceContractFolder(obj);
                            await _serviceContractRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;

            }
            return folderId;
        }

        public async Task<Dictionary<string, object>> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties, int parentModuleId = 0, int parentRecordId = 0, int userId = 0)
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
                            if (obj.CustomerId > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.CustomerId);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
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

                                            var parentRecordList = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_OrderWithContactInfo> (subquery, subparameters);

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
                                }
                            }

                            obj.CalculatedLastVisitDate = null;
                            obj.CalculatedNextVisitDate = null;

                            var defaultInspecctionTypeObj = await _inspectionControlTypeRepository.GetSingle(x => x.IsDefault == true);
                            if (defaultInspecctionTypeObj != null)
                            {

                                var inspectionDetail = await _equipmentInspectionDetailRepository.GetSingle(x => x.EquipmentId == obj.Id && x.ControlTypeId == defaultInspecctionTypeObj.Id);
                                if (inspectionDetail != null)
                                {
                                    obj.CalculatedLastVisitDate = inspectionDetail.CalculatedLastVisitDate;
                                    obj.CalculatedNextVisitDate = inspectionDetail.CalculatedNextVisitDate;
                                }
                            }


                            moduleFieldValues["Next_Visit"] = obj.CalculatedNextVisitDate;
                            moduleFieldValues["last_Visit"] = obj.CalculatedLastVisitDate;  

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
                            string customerNumber = string.Empty;
                            string customerPhone = string.Empty;
                            string customerEmail = string.Empty;

                            string customerAddress = string.Empty;
                            string customerPostCode = string.Empty;
                            string customerCity = string.Empty;

                            string contactName = string.Empty;
                            string contactEmail = string.Empty;

                            if (obj.Customer_Id > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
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
                                        }
                                    }
                                }
                            }
                            moduleFieldValues["customer_name"] = customerName;
                            moduleFieldValues["customer_phone"] = customerPhone;
                            moduleFieldValues["customer_email"] = customerEmail;
                            moduleFieldValues["customer_number"] = customerNumber;

                            moduleFieldValues["customer_address"] = customerAddress;
                            moduleFieldValues["customer_city"] = customerCity;
                            moduleFieldValues["customer_zip"] = customerPostCode;

                            moduleFieldValues["contact_name"] = contactName;
                            moduleFieldValues["contact_email"] = contactEmail;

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
                            if (obj.Customer_Id > 0)
                            {
                                var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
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
                            if (userId > 0)
                            {
                                var assignedToObj = allUsers.FirstOrDefault(x => x.Id == userId);
                                if (assignedToObj != null)
                                {
                                    assignedToName = assignedToObj.Name;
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
                            if (obj.DeliverTo != null && obj.DeliverTo> 0)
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

                            var kidNumber = await _invoicePdfServices.GenerateKidNunmber(recordObj.Number.ToString(), recordObj.Customer_Id ?? 0);
                            moduleFieldValues["KidNumber"] = kidNumber?.KidNumber ?? string.Empty;

                            decimal grandTotal = 0;
                            decimal sumExVat = 0;
                            decimal sumMva = 0;
                            var invoiceItems = await _invoiceItemRepository.GetMultiple(x => x.Invoice_Id == recordObj.Id);
                            if (invoiceItems != null && invoiceItems.Any())
                            {
                                var totalValues = _invoicePdfServices.CalculateTotalValues(recordObj, invoiceItems.ToList());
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
	                                        EquipmentCustomer.Name As EquipmentCustomerName

                                        From  Inspection 

                                        LEFT JOIN Equipment On Equipment.Id = Inspection.EquipmentId
                                        LEFT JOIN Building On Building.Id = Equipment.Building_Id
                                        LEFT JOIN Customer On Customer.Id = Inspection.CustomerId
                                        LEFT JOIN Customer As EquipmentCustomer On EquipmentCustomer.Id = Equipment.Customer_Id
                                        LEFT JOIN [User] As InspectedBy On InspectedBy.Id = Inspection.InspectedBy
                                        where Inspection.Id = @recordId";

                        parameters.Add("@recordId", recordId);

                        var recordObj = await _dbProcedureRepository.ExecuteCustomScript<CustomQuery_InspectionWithPlacholders>(query, parameters);

                        if (recordObj != null && recordObj.Any())
                        {
                            var inspectionObj = recordObj.FirstOrDefault();
                            inspectionObj.StatusText = getInspectionStatusTextById(inspectionObj.Status);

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
            var userObj = await _userRepository.GetById(_authServices.GetUserId());
            if (userObj != null)
            {
                if (!string.IsNullOrEmpty(userObj.Name)) senderName = userObj.Name;
                if (!string.IsNullOrEmpty(userObj.Email)) senderEmail = userObj.Email;
            }

            moduleFieldValues["SenderEmail"] = senderEmail;
            moduleFieldValues["SenderName"] = senderName;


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

        public async Task<int> getDMSType()
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No such tenant found!");
            }

            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenantObj.NotUsingSharePoint != null && (bool)tenantObj.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }

        public async Task<bool> RenameFolderAsDeleted(int module, int recordId)
        {
            int dmsType = await getDMSType();

            var folderId = string.Empty;
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                folderId = await _sharePointFolderServices.GetRecordsSharePoinFoldertId(module, recordId);
                if (!string.IsNullOrEmpty(folderId))
                {
                    var folderObj = await _sharePointGraphServices.GetDocument(folderId);
                    if (folderObj != null)
                    {
                        var oldName = folderObj.Name;
                        var newName = folderObj.Name + " - deleted";
                        await _sharePointGraphServices.RenameFolder(folderObj.Id, newName);
                    }
                }
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                folderId = await _azureFolderServices.GetRecordsFolderPath(module, recordId);
                if (!string.IsNullOrEmpty(folderId))
                {
                    var folderObj = await _azureStorageServices.GetFolder(folderId);
                    if (folderObj != null)
                    {
                        var oldName = folderObj.Name;
                        var newName = folderObj.Name + " - deleted";
                        await _azureStorageServices.RenameFolder(Path.GetDirectoryName(folderObj.Path), oldName, newName);
                    }
                }
            }

            return true;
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

        private string getInspectionStatusTextById(string status)
        {
            var statusText = "";
            if (!string.IsNullOrEmpty(status))
            {
               switch (status)
               {
                    case "not_controlled":
                        {
                            statusText = "Ikke kontrollert";
                            break;
                        }
                    case "not_approved":
                        {
                            statusText = "Ikke godkjent";
                            break;
                        }
                    case "approved":
                        {
                            statusText = "Godkjent";
                            break;
                        }
                    case "repaired_approved":
                        {
                            statusText = "Repaired approved";
                            break;
                        }
                    case "repaired_approved_with_remarks":
                        {
                            statusText = "Godkjent med unntak";
                            break;
                        }
                    case "overdue":
                        {
                            statusText = "Passert";
                            break;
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

        public async Task<int> GetDMSType()
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No such tenant found!");
            }

            int type = Constants.DMS_TYPE_SHAREPOINT;
            if (tenantObj.NotUsingSharePoint != null && (bool)tenantObj.NotUsingSharePoint)
            {
                type = Constants.DMS_TYPE_AZURE_SHARE;
            }
            return type;
        }

        public async Task<Order> SyncOrderFolder(Order obj)
        {
            int dmsType = await GetDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncOrderFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncOrderFolder(obj);
            }
            return obj;
        }

        public async Task<Offer> SyncOfferFolder(Offer obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncOfferFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncOfferFolder(obj);
            }


            return obj;
        }

        public async Task<Inspection> SyncInspectionFolder(Inspection obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncInspectionFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncInspectionFolder(obj);
            }


            return obj;
        }

        public async Task<Order> SyncOrderCoBuilderFolder(Order obj)
        {

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncOrderCoBuilderFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                var order = await _azureFolderServices.SyncOrderFolder(obj);
                await _azureFolderServices.SyncOrderCoBuilderFolder(order.AzureSharePath);
            }


            return obj;
        }

        //public async Task<Order> SyncOrderImagesFolder(Order obj)
        //{
        //    int dmsType = await GetDMSType();

        //    if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
        //    {
        //        obj = await _sharePointFolderServices.SyncOrderImagesFolder(obj);
        //    }
        //    else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
        //    {
        //        await _azureFolderServices.SyncOrderImagesFolder(obj);
        //    }
        //    return obj;
        //}


        public async Task<Customer> SyncCustomerFolder(Customer obj)
        {
            if (obj == null)
            {
                return obj;
            }

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncCustomerFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncCustomerFolder(obj);
            }

            return obj;
        }

        public async Task<Lead> SyncLeadFolder(Lead obj)
        {
            if (obj == null)
            {
                return obj;
            }

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncLeadFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncLeadFolder(obj);
            }

            return obj;
        }

        public async Task<Expense> SyncExpenseFolder(Expense obj)
        {
            if (obj == null)
            {
                return obj;
            }

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncExpenseFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncExpenseFolder(obj);
            }

            return obj;
        }

        public async Task<User> SyncEmployeeFolder(User obj)
        {
            if (obj == null)
            {
                return obj;
            }

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncEmployeeFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncEmployeeFolder(obj);
            }

            return obj;
        }



        public async Task<Project> SyncProjectFolder(Project obj)
        {
            if (obj == null)
            {
                return obj;
            }

            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncProjectFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncProjectFolder(obj);
            }

            return obj;
        }

        public async Task<string> FindHseBaseFolderId()
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointFolderServices.FindHseBaseFolderId();
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                return await _azureFolderServices.FindHseBaseFolderId();
            }
            return null;
        }

        public async Task<string> SyncDocumentTemplateFolder()
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                return await _sharePointFolderServices.FindDocumentTemplateFolderId();
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                return await _azureFolderServices.FindDocumentTemplateFolderId();
            }

            return null;
        }

        public async Task<Event> SyncEventsFolder(Event obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncEventsFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncEventsFolder(obj);
            }

            return obj;
        }


        public async Task<ChemicalList> SyncChemicalListFolder(ChemicalList obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncChemicalListFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncChemicalListFolder(obj);
            }
            return obj;
        }


        public async Task<Expertise> SyncExpertiseFolder(Expertise obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncExpertiseFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncExpertiseFolder(obj);
            }
            return obj;
        }

        public async Task<HSEProcessDiagram> SyncProcessFolder(HSEProcessDiagram obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncProcessFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncProcessFolder(obj);
            }
            return obj;
        }

        public async Task<ToDo> SyncTodoFolder(ToDo obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncTodoFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncTodoFolder(obj);
            }
            return obj;
        }

        public async Task<Product> SyncProductFolder(Product obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncProductFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncProductFolder(obj);
            }
            return obj;
        }

        public async Task<Equipment> SyncEquipmentFolder(Equipment obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncEquipmentFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncEquipmentFolder(obj);
            }

            return obj;
        }

        public async Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncInternalEquipmentFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncInternalEquipmentFolder(obj);
            }
            return obj;
        }

        public async Task<Building> SyncBuildingFolder(Building obj)
        {
            int dmsType = await GetDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncBuildingFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncBuildingFolder(obj);
            }
            return obj;
        }

        public async Task<ProductionOrder> SyncProductionOrder(ProductionOrder obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncProductionOrderFolderAsync(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncProductionOrder(obj);
            }
            return obj;
        }

        public async Task BulkSyncBuildingFolders(List<Building> objs)
        {
            if (objs != null && objs.Count > 0)
            {

                int dmsType = await GetDMSType();

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    await _sharePointFolderServices.BulkSyncBuildingFolders(objs);
                }
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {
                    await _azureFolderServices.BulkSyncBuildingFolders(objs);
                }
            }
        }

        public async Task BulkSyncProjectFolders(List<Project> objs)
        {
            if (objs != null && objs.Count > 0)
            {
                int dmsType = await GetDMSType();

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    await _sharePointFolderServices.BulkSyncProjectFolders(objs);
                }
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {
                    await _azureFolderServices.BulkSyncProjectFolders(objs);
                }
            }
        }

        public async Task<ServiceContract> SyncServiceContractFolder(ServiceContract obj)
        {
            int dmsType = await GetDMSType();
            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncServiceContractFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncServiceContractFolder(obj);
            }
            return obj;
        }

        public async Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                obj = await _sharePointFolderServices.SyncSupplierOrderFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.SyncSupplierOrderFolder(obj);
            }

            return obj;
        }

        public async Task MoveLeadToCustomerBaseFolder(Lead lead, Customer customer)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                await _sharePointFolderServices.MoveFolderToCustomerBaseFolder(lead.SharePoint_Id);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                //
            }
        }

        public async Task MoveFolderToCustomerFolder(int newCustomerId, string folderId, int moduleId)
        {
            if (!string.IsNullOrEmpty(folderId))
            {
                int dmsType = await GetDMSType();

                if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                {
                    await _sharePointFolderServices.MoveFolderToCustomerFolder(newCustomerId, folderId, moduleId);
                }
                else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                {
                    //
                }
            }
        }

        public List<SharePointField> GetModuleFieldsByModule(int module)
        {
            var placeHoldersPath = Path.Combine(_hostingEnvironment.WebRootPath, "DocumentTemplatePlaceholders");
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
                    }
                }
                else
                {
                    throw new Exception("No such file found: " + filePath);
                }
            }
            return moduleFields;
        }

        public async Task<string> ReplacePlaceholdersByCustomScript(string customScriptRef, int module, int recordId, string content)
        {
            var fieldValues = new Dictionary<string, object>();
            if (module > 0 && recordId > 0)
            {
                switch (module)
                {
                    case (int)ModuleIdConstants.ORDER:
                        {
                            DynamicParameters parameters = new DynamicParameters();
                            var query = @"Select 
                                [Order].*
                                from [Order]
                                where [Order].Id = @recordId";

                            if (!string.IsNullOrEmpty(customScriptRef) && customScriptRef == Constants.LAKK_SPESIALISTEN_AS_FIRST_PAGE_TEMPLATE)
                            {
                                query = @"Select 
                                [Order].Id,
                                [Order].Name As Name,
                                [Order].StartDate As StartDate,
                                [Order].EndDate As EndDate,
                                [Order].Description As Description,
                                [Order].Tasks_Performed As Tasks_Performed,
                                [Order].Internal_Comments As Internal_Comments,
                                [Order].CustomerId as CustomerId,
                                [Order].Contact_Id as Contact_Id,
                                CONCAT([Contact].FirstName, [Contact].LastName) as ContactName,
                                [Customer].Name as CustomerName,
                                [Order].InvoiceReference,
                                [Order].Your_Reference,
                                [Order].Main_Order_Id,
                                [Order].HoursEstimation As HoursEstimation,
                                [Order].OrderDate,
                                [User].Name as ResponsibleName,
                                [Order].VismaBusiness_Id As Visma_Order_Number,
                                (Select Sum([Hour].To_Invoice) from [Hour] Where [Hour].Order_Id = [Order].Id) As HoursLogged,
                                [OrderType].Name as TypeName,
                                [Order].[DeliveryDate]
                                from [Order]
                                LEFT JOIN Customer ON [Order].CustomerId = Customer.Id
                                LEFT JOIN Contact ON [Order].Contact_Id = Contact.Id
                                LEFT JOIN [User] ON [User].Id = [Order].Responsible_Id
                                LEFT JOIN [OrderType] ON [OrderType].Id = [Order].[Type_Id]
                                where [Order].Id = @recordId";
                            }

                            parameters.Add("@recordId", recordId);
                            var recordObj = await _dbProcedureRepository.ExecuteCustomScript<object>(query, parameters);

                            if (recordObj != null && recordObj.Any())
                            {
                                fieldValues = CommonHelper.ToDictionary<object>(recordObj.FirstOrDefault());
                            }

                        }
                        break;
                    default:
                        {
                            fieldValues = await GetSharepointModuleFieldValues(module, recordId, new Dictionary<string, string>());
                        }
                        break;
                }

            }

            string pattern = @"\{\{(\w+)\}\}";
            MatchCollection matches = Regex.Matches(content, pattern);
            foreach (Match match in matches)
            {
                // The captured word will be in match.Groups[1].Value
                string placeholder = match.Groups[1].Value;
                string placeholderValue = string.Empty;

                if (!string.IsNullOrEmpty(placeholder))
                {
                    var placeholderValueObj = fieldValues.ContainsKey(placeholder) && fieldValues[placeholder] != null ? fieldValues[placeholder] : null;

                    if (placeholderValueObj != null)
                    {
                        if (placeholderValueObj.GetType() == typeof(DateTime))
                        {
                            placeholderValue = ((DateTime)placeholderValueObj).ToString("dd.MM.yyyy");
                        }
                        else
                        {
                            placeholderValue = placeholderValueObj.ToString();
                        }
                    }
                }

                content = content.Replace("{{" + placeholder + "}}", placeholderValue);
            }
            return content;
        }
    }
}
