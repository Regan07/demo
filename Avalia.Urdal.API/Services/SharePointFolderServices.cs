using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class SharePointFolderServices : ISharePointFolderServices
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderNames _sharePointFolderNames;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<InternalEquipment> _internalEquipmentRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        private readonly IDBRepository<Equipment> _equipmentRepo;
        private readonly IDBRepository<ChemicalList> _chemicalListRepo;
        private readonly IDBRepository<Expertise> _expertiseRepo;
        private readonly IDBRepository<ToDo> _todoRepo;
        private readonly IDBRepository<User> _usersRepo;
        private readonly IDBRepository<Offer> _offersRepo;
        private readonly IDBRepository<Project> _projectsRepo;
        private readonly IDBRepository<Event> _eventsRepo;
        private readonly IDBRepository<Product> _productsRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;
        private readonly IDBProcedureRepository _dbRepositoryProcedure;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;

        public SharePointFolderServices(ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderNames sharePointFolderNames,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Lead> leadRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<InternalEquipment> internalEquipmentRepository,
            IDBRepository<Building> buildingsRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<Order> ordersRepository,
            IDBRepository<Equipment> equipmentRepo,
            IDBRepository<ChemicalList> chemicalListRepo,
            IDBRepository<Expertise> expertiseRepo,
            IDBRepository<User> usersRepo,
            IDBRepository<Offer> offersRepo,
            IDBRepository<Project> projectsRepo,
            IDBRepository<ToDo> todoRepo,
            IDBRepository<Event> eventsRepo,
            IDBRepository<Product> productsRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<EnabledIntegration> enabledIntegrationsRepository,
            IDBProcedureRepository dbRepositoryProcedure,
            IDBRepository<SystemConfiguration> systemConfigRepository
            )
        {
            _sharePointGraphServices = sharePointGraphServices;
            _sharePointFolderNames = sharePointFolderNames;
            _sharePointSettingRepository = sharePointSettingRepository;

            _customerRepository = customerRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _buildingsRepository = buildingsRepository;
            _serviceContractRepository = serviceContractRepository;
            _ordersRepository = ordersRepository;
            _leadRepository = leadRepository;
            _equipmentRepo = equipmentRepo;
            _chemicalListRepo = chemicalListRepo;
            _expertiseRepo = expertiseRepo;
            _usersRepo = usersRepo;
            _offersRepo = offersRepo;
            _projectsRepo = projectsRepo;
            _eventsRepo = eventsRepo;
            _todoRepo = todoRepo;
            _productsRepository = productsRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _inspectionRepository = inspectionRepository;
            _enabledIntegrationsRepository = enabledIntegrationsRepository;
            _dbRepositoryProcedure = dbRepositoryProcedure;
            _systemConfigRepository = systemConfigRepository;
        }

        public async Task<string> GetRecordsSharePoinFoldertId(int module, int recordId)
        {
            string folderId = null;

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig == null) systemConfig = new SystemConfiguration();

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

                            if (systemConfig.ExpertiseFolderPerUser == true && !string.IsNullOrEmpty(obj.Sub_SharePoint_Id))
                            {
                                folderId = obj.Sub_SharePoint_Id;
                            }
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
                case (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER: //Warehouse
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


            }
            return folderId;
        }

        //public async Task<Dictionary<string, object>> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties)
        //{
        //    var moduleFieldValues = new Dictionary<string, object>();
        //    switch (module)
        //    {
        //        case (int)ModuleIdConstants.ORDER: //Order
        //            {
        //                var obj = await _ordersRepository.GetById(recordId);

        //                if (obj != null)
        //                {
        //                    moduleFieldValues = CommonHelper.ToDictionary<object>(obj);

        //                    // status
        //                    moduleFieldValues["status"] = getOrderStatusTextById(obj.Status ?? 0);
        //                    var allUsers = await _usersRepo.GetAllWithProjection<DTO_UserSimplifiedModel>();

        //                    // cusotmer
        //                    string customerName = string.Empty;
        //                    if (obj.CustomerId > 0)
        //                    {
        //                        var customerObj = await _customerRepository.GetById(obj.CustomerId);
        //                        if (customerObj != null)
        //                        {
        //                            customerName = customerObj.Name;
        //                            if (string.IsNullOrEmpty(customerObj.City))
        //                            {
        //                                var customerAddresses = await _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
        //                                if (customerAddresses != null && customerAddresses.Count() > 0)
        //                                {
        //                                    var defaultAddress = customerAddresses.FirstOrDefault(x => x.IsDefault != null && (bool)x.IsDefault);
        //                                    if (defaultAddress == null)
        //                                    {
        //                                        defaultAddress = customerAddresses.FirstOrDefault();
        //                                    }
        //                                    if (defaultAddress != null)
        //                                    {
        //                                        moduleFieldValues["customerzipcode"] = defaultAddress.PostCode;
        //                                        moduleFieldValues["customerpostalplace"] = defaultAddress.City;
        //                                        moduleFieldValues["customerzipandpostal"] = $"{defaultAddress.PostCode}, {defaultAddress.City}";
        //                                    }
        //                                }
        //                            }
        //                            else
        //                            {
        //                                moduleFieldValues["customerzipcode"] = customerObj.PostCode;
        //                                moduleFieldValues["customerpostalplace"] = customerObj.City;
        //                                moduleFieldValues["customerzipandpostal"] = $"{customerObj.PostCode}, {customerObj.City}";
        //                            }
        //                        }
        //                    }
        //                    moduleFieldValues["customer"] = customerName;

        //                    // contact
        //                    string contactName = string.Empty;
        //                    if (obj.Contact_Id != null && obj.Contact_Id > 0)
        //                    {
        //                        var contactObj = await _contactRepository.GetById(obj.Contact_Id ?? 0);
        //                        if (contactObj != null)
        //                        {
        //                            contactName = $"{contactObj.FirstName} {contactObj.LastName}";
        //                        }
        //                    }
        //                    moduleFieldValues["contact"] = contactName;

        //                    // responsible
        //                    string responsibleName = string.Empty;
        //                    if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
        //                    {
        //                        var responsibleObj = allUsers.FirstOrDefault(x => x.Id == obj.Responsible_Id);
        //                        if (responsibleObj != null)
        //                        {
        //                            responsibleName = responsibleObj.Name;
        //                        }
        //                    }
        //                    moduleFieldValues["responsible"] = responsibleName;

        //                    // participants
        //                    var orderParticipants = new List<int>();
        //                    string participantNamesString = string.Empty;
        //                    if (!string.IsNullOrEmpty(obj.Participant))
        //                    {
        //                        try
        //                        {
        //                            orderParticipants = JsonConvert.DeserializeObject<List<int>>(obj.Participant);
        //                        }
        //                        catch
        //                        {
        //                            orderParticipants = new List<int>();
        //                        }
        //                        if (orderParticipants != null && orderParticipants.Count > 0)
        //                        {
        //                            var participantList = allUsers.Where(x => orderParticipants.Contains(x.Id));
        //                            if (participantList.Count() > 0)
        //                            {
        //                                var participantNamesList = new List<string>();
        //                                foreach (var participant in participantList)
        //                                {
        //                                    participantNamesList.Add(participant.Name);
        //                                }
        //                                participantNamesString = String.Join(", ", participantNamesList.ToArray());
        //                            }
        //                        }
        //                    }
        //                    moduleFieldValues["participants"] = participantNamesString;

        //                    if (obj.Project_Id != null && obj.Project_Id > 0)
        //                    {
        //                        var projectObj = await _projectsRepo.GetById(obj.Project_Id ?? 0);
        //                        if (projectObj != null)
        //                        {
        //                            // Project Number 
        //                            moduleFieldValues["projectnumber"] = projectObj.Number;

        //                            // Project Responsible
        //                            string projectResponsibleName = string.Empty;
        //                            if (projectObj.Responsible_Id != null && projectObj.Responsible_Id > 0)
        //                            {
        //                                var responsibleObj = allUsers.FirstOrDefault(x => x.Id == projectObj.Responsible_Id);
        //                                if (responsibleObj != null)
        //                                {
        //                                    projectResponsibleName = responsibleObj.Name;
        //                                }
        //                            }
        //                            moduleFieldValues["projectresponsible"] = projectResponsibleName;

        //                            // Project Leader
        //                            string projectLeaderName = string.Empty;
        //                            if (projectObj.ProjectLead_Id != null && projectObj.ProjectLead_Id > 0)
        //                            {
        //                                var leadObj = allUsers.FirstOrDefault(x => x.Id == projectObj.ProjectLead_Id);
        //                                if (leadObj != null)
        //                                {
        //                                    projectLeaderName = leadObj.Name;
        //                                }
        //                            }
        //                            moduleFieldValues["projectleader"] = projectLeaderName;
        //                        }
        //                    }

        //                    var orderEquipmentObj = await _orderEquipmentRepository.GetSingle(x => x.Order_Id == obj.Id);
        //                    if (orderEquipmentObj != null)
        //                    {
        //                        var equipmentObj = await _equipmentRepo.GetById(orderEquipmentObj.Equipment_Id);
        //                        if (equipmentObj != null)
        //                        {
        //                            // Equipment Number 
        //                            moduleFieldValues["equipmentnumber"] = equipmentObj.Number;

        //                            // Equipment Name 
        //                            moduleFieldValues["equipmentname"] = equipmentObj.Machine;

        //                            // Equipment Model
        //                            string fabricateName = string.Empty;
        //                            if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id > 0)
        //                            {
        //                                var fabriicateObj = await _equipmentFabricateRepository.GetById(equipmentObj.Fabricate_Id ?? 0);
        //                                if (fabriicateObj != null)
        //                                {
        //                                    fabricateName = fabriicateObj.Name;
        //                                }
        //                            }
        //                            moduleFieldValues["equipmentfabricate"] = fabricateName;

        //                            // Equipment Model
        //                            string modelName = string.Empty;
        //                            if (equipmentObj.Model_Id != null && equipmentObj.Model_Id > 0)
        //                            {
        //                                var modelObj = await _equipmentModelRepository.GetById(equipmentObj.Model_Id ?? 0);
        //                                if (modelObj != null)
        //                                {
        //                                    modelName = modelObj.Name;
        //                                }
        //                            }
        //                            moduleFieldValues["equipmentmodel"] = modelName;

        //                            // Equipment Serial Number 
        //                            moduleFieldValues["equipmentserialnumber"] = equipmentObj.Serial_Number;

        //                            // Equipment Year 
        //                            moduleFieldValues["equipmentyear"] = equipmentObj.Year;
        //                        }
        //                    }
        //                }
        //            }
        //            break;
        //        case (int)ModuleIdConstants.CUSTOMER: //Customer
        //            {
        //                var obj = await _customerRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.EQUIPMENT: //Equipment
        //            {
        //                var obj = await _equipmentRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.OFFER://Offer
        //            {
        //                var obj = await _offersRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.PROJECT://Project
        //            {
        //                var obj = await _projectsRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.EMPLOYEE: //Employee
        //            {
        //                var obj = await _usersRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.BUILDING: //Building
        //            {
        //                var obj = await _buildingsRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.EVENT: //Event
        //            {
        //                var obj = await _eventsRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.CHEMICALLIST: //ChemicalList
        //            {
        //                var obj = await _chemicalListRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.EXPERTISE: //Expertise
        //            {
        //                var obj = await _expertiseRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.HSE: // HSE
        //            {
        //            }
        //            break;
        //        case (int)ModuleIdConstants.TASK: //Task
        //            {
        //                var obj = await _todoRepo.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.PRODUCT: //Product
        //            {
        //                var obj = await _productsRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER: //SupplierOrder
        //            {
        //                var obj = await _warehouseOrderRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case 15: //Internal Equipment
        //            {
        //                var obj = await _internalEquipmentRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //        case (int)ModuleIdConstants.INSPECTION: // Inspection
        //            {
        //                var obj = await _inspectionRepository.GetById(recordId);
        //                if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
        //            }
        //            break;
        //    }

        //    // do the template filling action here
        //    foreach (var item in properties)
        //    {
        //        if (!moduleFieldValues.ContainsKey(item.Key))
        //        {
        //            moduleFieldValues[item.Key] = item.Value;
        //        }
        //    }
        //    return moduleFieldValues;
        //}

        //private string getOrderStatusTextById(int status)
        //{
        //    switch (status)
        //    {
        //        case 1:
        //            return "Venter på tildeling"; // toBeAssigned
        //        case 2:
        //            return "I gang"; // onGoing
        //        case 3:
        //            return "Ferdig"; // completed
        //        case 4:
        //            return "Kontrollert"; // controlled
        //        case 5:
        //            return "Fakturert"; // invoiced
        //        case 6:
        //            return "Maskinen er på service"; // onService
        //        case 7:
        //            return "Pause"; // paused
        //        default:
        //            return "";

        //    }
        //}

        public async Task MoveFolderToCustomerBaseFolder(string folderId)
        {
            // move the lead's folder content into customer's base folder
            if (!string.IsNullOrEmpty(folderId))
            {
                var settings = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                await _sharePointGraphServices.MoveFolder(folderId, settings.Customer_Base_Folder_Id);
            }
        }

        public async Task MoveFolderToCustomerFolder(int newCustomerId, string orderFolderId, int moduleId)
        {
            SharePointFolder modulesBaseFolderCustomer = null;
            switch (moduleId)
            {
                case (int)ModuleIdConstants.ORDER:
                case (int)ModuleIdConstants.OFFER:
                    modulesBaseFolderCustomer = await GetModuleRootFolderForCustomer(newCustomerId, moduleId);
                    break;
            }

            if (modulesBaseFolderCustomer != null)
            {
                await _sharePointGraphServices.MoveFolder(orderFolderId, modulesBaseFolderCustomer.Id);
            }
        }

        public async Task<SharePointFolder> GetModuleRootFolderForCustomer(int customerId, int moduleId)
        {
            SharePointFolder moduleBaseFolder = null;

            var customerObj = await _customerRepository.GetById(customerId);
            if (customerObj != null)
            {
                customerObj = await SyncCustomerFolder(customerObj);

                string defaultFolderName = string.Empty;
                switch (moduleId)
                {
                    case (int)ModuleIdConstants.ORDER:
                        defaultFolderName = _sharePointFolderNames.OrderFolder;
                        break;
                    case (int)ModuleIdConstants.OFFER:
                        defaultFolderName = _sharePointFolderNames.OfferFolder;
                        break;
                }

                if (!string.IsNullOrEmpty(defaultFolderName))
                {
                    var resolvedFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule(moduleId) ?? defaultFolderName;

                    moduleBaseFolder = await _sharePointGraphServices.FindOrCreateFolder(customerObj.SharePoint_Id, resolvedFolderName);
                }
            }

            return moduleBaseFolder;
        }

        public async Task<Order> SyncOrderFolder(Order obj)
        {
            if (obj == null)
            {
                return obj;
            }
            
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            string name = ModuleFolderNamingHelper.GetOrderFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _ordersRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var orderRootFolder = await GetModuleRootFolderForCustomer(obj.CustomerId, (int)ModuleIdConstants.ORDER);
                if (orderRootFolder != null)
                {
                    var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(orderRootFolder.Id, name);
                    if (sPFolder != null)
                    {
                        obj.SharePoint_Link = sPFolder.WebUrl;
                        obj.SharePoint_Id = sPFolder.Id;
                    }
                }
            }

            //Create Images Folder on Share Point
            // Now images will store on server 
            if (string.IsNullOrEmpty(obj.CoBuilder_Folder_SharePoint_Id))
            {
                //Create Images Folder on Share Point
                obj = await SyncOrderCoBuilderFolder(obj);
            }
            return obj;
        }

        public async Task<Offer> SyncOfferFolder(Offer obj)
        {
            if (obj == null)
            {
                return obj;
            }

            // Following logic added, to prevent issues while folder is deleted form sharepoint
            string name = ModuleFolderNamingHelper.GetOfferFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _offersRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                if (obj.Customer_Id != null && obj.Customer_Id > 0)
                {
                    var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
                    if (customerObj != null)
                    {
                        customerObj = await SyncCustomerFolder(customerObj);

                        var offerFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.OFFER) ?? _sharePointFolderNames.OfferFolder;
                        var orderRootFolder = await _sharePointGraphServices.FindOrCreateFolder(customerObj.SharePoint_Id, offerFolderName);//create order folder inside of customer folder and create current order folder
                        if (orderRootFolder != null)
                        {
                            var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(orderRootFolder.Id, name);
                            if (sPFolder != null)
                            {
                                obj.SharePoint_Link = sPFolder.WebUrl;
                                obj.SharePoint_Id = sPFolder.Id;
                            }
                        }
                    }
                }
                else if (obj.LeadId != null && obj.LeadId > 0)
                {
                    var leadObj = await _leadRepository.GetById(obj.LeadId ?? 0);
                    if (leadObj != null)
                    {
                        leadObj = await SyncLeadFolder(leadObj);

                        var offerFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.OFFER) ?? _sharePointFolderNames.OfferFolder;

                        var orderRootFolder = await _sharePointGraphServices.FindOrCreateFolder(leadObj.SharePoint_Id, offerFolderName);//create order folder inside of customer folder and create current order folder
                        if (orderRootFolder != null)
                        {
                            var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(orderRootFolder.Id, name);
                            if (sPFolder != null)
                            {
                                obj.SharePoint_Link = sPFolder.WebUrl;
                                obj.SharePoint_Id = sPFolder.Id;
                            }
                        }
                    }
                }

            }

            return obj;
        }
        public async Task<Inspection> SyncInspectionFolder(Inspection obj)
        {
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var inspectionFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (inspectionFolderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {

                var equipmentObj = await _equipmentRepo.GetById(obj.EquipmentId ?? 0);
                if (equipmentObj != null)
                {
                    equipmentObj = await SyncEquipmentFolder(equipmentObj);

                    var inspectionFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.INSPECTION) ?? _sharePointFolderNames.InspectionFolder;
                    var inspectionFolder = await _sharePointGraphServices.FindOrCreateFolder(equipmentObj.SharePoint_Id, inspectionFolderName);//create inspection folder inside of equipment folder and create current inspection folder
                    var moduleFolderId = inspectionFolder.Id;
                    string name = ModuleFolderNamingHelper.GetInspectionFolderName(obj);
                    var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                    if (sPFolder != null)
                    {
                        obj.SharePoint_Link = sPFolder.WebUrl;
                        obj.SharePoint_Id = sPFolder.Id;
                    }
                }

            }

            return obj;
        }

        public async Task<Order> SyncOrderCoBuilderFolder(Order obj)
        {
            var integration = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            if (integration != null && !string.IsNullOrEmpty(integration.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(integration.Integrations);
                if (integrations != null && integrations.Contains(Integrations.COBUILDER))//if only co-builder is enabled then create the folder
                {
                    if (string.IsNullOrEmpty(obj.CoBuilder_Folder_SharePoint_Id))
                    {
                        var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(obj.SharePoint_Id, "CoBuilderDocs");
                        if (sPFolder != null)
                        {
                            obj.CoBuilder_Folder_SharePoint_Link = sPFolder.WebUrl;
                            obj.CoBuilder_Folder_SharePoint_Id = sPFolder.Id;
                        }
                    }
                }

            }

            return obj;
        }

        private async Task<SharePointFolder> syncFolderName(string newFolderName, SharePointFolder spFolderObj)
        {
            if (spFolderObj != null)
            {
                var oldFolderName = spFolderObj.Name;

                newFolderName = CommonHelper.getSafeName(newFolderName);

                var isFolderRenameNeeded = oldFolderName != newFolderName;
                if (isFolderRenameNeeded)
                {
                    try
                    {
                        var updateFolder = await _sharePointGraphServices.RenameFolder(spFolderObj.Id, newFolderName);
                        if (updateFolder != null && !string.IsNullOrEmpty(updateFolder.WebUrl))
                        {
                            return updateFolder;
                        }
                    }
                    catch
                    {

                    }
                }
            }
            return null;
        }

        public async Task<Customer> SyncCustomerFolder(Customer obj)
        {
            if (obj == null)
            {
                return obj;
            }
            
            var settings = await getSharepointSetting();
            string name = ModuleFolderNamingHelper.GetCustomerFolderName(obj, settings.CustomerFolderProperty);

            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _customerRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getCustomerBaseFolder();
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public async Task<Lead> SyncLeadFolder(Lead obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSharepointSetting();
            string name = ModuleFolderNamingHelper.GetLeadFolderName(obj, setting.CustomerFolderProperty);

            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _leadRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getLeadBaseFolder();
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }


        public async Task<ProductionOrder> SyncProductionOrderFolderAsync(ProductionOrder obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetProductionFolderName(obj);

            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    //
                } else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getProductionBaseFolder();
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public async Task<User> SyncEmployeeFolder(User obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetEmployeeFolderName(obj);
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _usersRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string parentFolderId = await getEmployeeBaseFolder();
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(parentFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public async Task<Project> SyncProjectFolder(Project obj)
        {
            if (obj == null)
            {
                return obj;
            }
            string name = ModuleFolderNamingHelper.GetProjectFolderName(obj);

            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _projectsRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(await getProjectBaseFolder(), name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<string> FindHseBaseFolderId()
        {
            var moduleFolderId = await getHseBaseFolder();
            return moduleFolderId;
        }

        public async Task<string> FindDocumentTemplateFolderId()
        {
            var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.DocumentTemplatesFolder);
            return sPFolder.Id;
        }

        public async Task<Event> SyncEventsFolder(Event obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetEventFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _eventsRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getEventsListFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<ChemicalList> SyncChemicalListFolder(ChemicalList obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetChemicalListFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _chemicalListRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getChemicalListFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<Expertise> SyncExpertiseFolder(Expertise obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var systemConfig = await _systemConfigRepository.GetSingle(x => x.Id != 0);
            if (systemConfig == null) systemConfig = new SystemConfiguration();

            string userName = null;
            var userObj = await _usersRepo.GetById(obj.UserId);
            if (userObj != null)
            {
                userName = userObj.Name;
            }

            string name = ModuleFolderNamingHelper.GetExpertiseFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _expertiseRepo.Update(obj);
                        }
                    }

                    // Create or update sub folder
                    if (systemConfig.ExpertiseFolderPerUser == true && obj.UserId > 0)
                    {
                        if (obj.Sub_SharePoint_Id == null)
                        {
                            // Create sub folder
                            var spFolderObj2 = await _sharePointGraphServices.FindOrCreateFolder(spFolderObj.Id, userName);
                            if (spFolderObj2 != null)
                            {
                                obj.Sub_SharePoint_Link = spFolderObj2.WebUrl;
                                obj.Sub_SharePoint_Id = spFolderObj2.Id;
                                obj = await _expertiseRepo.Update(obj);
                            }
                        }
                        else
                        {
                            var spFolderObj2 = await _sharePointGraphServices.GetFolder(obj.Sub_SharePoint_Id);
                            if (spFolderObj2 != null)
                            {
                                var updateFolder2 = await syncFolderName(userName, spFolderObj2);
                                if (updateFolder2 != null)
                                {
                                    obj.SharePoint_Link = updateFolder2.WebUrl;
                                    await _expertiseRepo.Update(obj);
                                }
                            }
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                    obj = await _expertiseRepo.Update(obj);
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getExpertiseFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                    obj = await _expertiseRepo.Update(obj);

                    // Create sub folder
                    if (systemConfig.ExpertiseFolderPerUser == true && obj.UserId > 0) {
                        var spFolderObj2 = await _sharePointGraphServices.FindOrCreateFolder(spFolderObj.Id, userName);
                        if (spFolderObj2 != null)
                        {
                            obj.Sub_SharePoint_Link = spFolderObj2.WebUrl;
                            obj.Sub_SharePoint_Id = spFolderObj2.Id;
                            obj = await _expertiseRepo.Update(obj);
                        }
                    }
                }
            }
            return obj;
        }

        public async Task<HSEProcessDiagram> SyncProcessFolder(HSEProcessDiagram obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    //
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = ModuleFolderNamingHelper.GetProcessFolderName(obj);
                var moduleFolderId = await getProcessFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<ToDo> SyncTodoFolder(ToDo obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetTodoFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _todoRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getTodoFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<Product> SyncProductFolder(Product obj)
        {
            if (obj == null)
            {
                return obj;
            }
            
            string name = ModuleFolderNamingHelper.GetProductFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _productsRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getProductBaseFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }
            return obj;
        }

        public async Task<Equipment> SyncEquipmentFolder(Equipment obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var modelObj = await _equipmentModelRepository.GetById(obj.Model_Id ?? 0);
            string name = ModuleFolderNamingHelper.GetEquipmentFolderName(obj, modelObj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _equipmentRepo.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getEquipmentBaseFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                }
            }

            return obj;
        }

        public async Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var modelObj = await _equipmentModelRepository.GetById(obj.Model_Id ?? 0);
            var name = ModuleFolderNamingHelper.GetInternalEquipmentFolderName(obj, modelObj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _internalEquipmentRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {

                var moduleFolderId = await getInternalEquipmentBaseFolder();
                
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                    await _internalEquipmentRepository.Update(obj);
                }
            }
            return obj;
        }

        public async Task<Building> SyncBuildingFolder(Building obj)
        {
            if (obj == null)
            {
                return obj;
            }
            
            string name = ModuleFolderNamingHelper.GetBuildingFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _buildingsRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getFacilityAddressBaseFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                    await _buildingsRepository.Update(obj);
                }
            }
            return obj;
        }

        public async Task<ServiceContract> SyncServiceContractFolder(ServiceContract obj)
        {
            if (obj == null)
            {
                return obj;
            }

            string name = ModuleFolderNamingHelper.GetServiceContractFolderName(obj);

            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var spFolderObj = await _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (spFolderObj != null)
                {
                    // check and rename 
                    if (obj.Id > 0)
                    {
                        var updateFolder = await syncFolderName(name, spFolderObj);
                        if (updateFolder != null)
                        {
                            obj.SharePoint_Link = updateFolder.WebUrl;
                            await _serviceContractRepository.Update(obj);
                        }
                    }
                }
                else
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var moduleFolderId = await getServiceContractBaseFolder();
                var spFolderObj = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (spFolderObj != null)
                {
                    obj.SharePoint_Link = spFolderObj.WebUrl;
                    obj.SharePoint_Id = spFolderObj.Id;
                    await _serviceContractRepository.Update(obj);
                }
            }
            return obj;
        }

        public async Task BulkSyncBuildingFolders(List<Building> objs)
        {
            if (objs != null && objs.Count > 0)
            {
                List<string> folderNames = new List<string>();
                foreach (var obj in objs)
                {
                    if (string.IsNullOrEmpty(obj.SharePoint_Id))
                    {
                        string name = ModuleFolderNamingHelper.GetBuildingFolderName(obj);
                        folderNames.Add(name);
                    }
                }
                if (folderNames.Count > 0)
                {
                    var moduleFolderId = await getFacilityAddressBaseFolder();
                    await _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
                }
            }
        }

        public async Task BulkSyncProjectFolders(List<Project> objs)
        {
            if (objs != null && objs.Count > 0)
            {
                List<string> folderNames = new List<string>();
                foreach (var obj in objs)
                {
                    if (string.IsNullOrEmpty(obj.SharePoint_Id))
                    {
                        string name = ModuleFolderNamingHelper.GetProjectFolderName(obj);
                        folderNames.Add(name);
                    }
                }
                if (folderNames.Count > 0)
                {
                    var moduleFolderId = await getProjectBaseFolder();
                    await _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
                }
            }
        }


        private async Task<string> getCustomerBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Customer_Base_Folder_Id))
            {
                var customerFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CUSTOMER) ?? _sharePointFolderNames.CustomerFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, customerFolderName);
                if (sPFolder != null)
                {
                    setting.Customer_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Customer_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getLeadBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Lead_Base_Folder_Id))
            {
                var leadFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.LEAD) ?? _sharePointFolderNames.LeadFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, leadFolderName);
                if (sPFolder != null)
                {
                    setting.Lead_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Lead_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getProductionBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Production_Base_Folder_Id))
            {
                var productionFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.PRODUCTION_ORDER) ?? _sharePointFolderNames.ProductionFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, productionFolderName);
                if (sPFolder != null)
                {
                    setting.Production_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Production_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getEmployeeBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Employee_Base_Folder_Id))
            {
                var employeeFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.EMPLOYEE) ?? _sharePointFolderNames.EmployeeFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, employeeFolderName);
                if (sPFolder != null)
                {
                    setting.Employee_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Employee_Base_Folder_Id;
        }

        private async Task<string> getProjectBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Project_Base_Folder_Id))
            {
                var projectFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.PROJECT) ?? _sharePointFolderNames.ProjectFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, projectFolderName);
                if (sPFolder != null)
                {
                    setting.Project_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Project_Base_Folder_Id;
        }

        public async Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var customerObj = await _customerRepository.GetById(obj.SupplierId);
                if (customerObj != null)
                {
                    string name = ModuleFolderNamingHelper.GetSupplierOrderFolderName(obj);
                    var parentModule = await SyncCustomerFolder(customerObj);//create it inside of Customer
                    var moduleFolderId = parentModule.SharePoint_Id;
                    var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                    if (sPFolder != null)
                    {
                        obj.SharePoint_Link = sPFolder.WebUrl;
                        obj.SharePoint_Id = sPFolder.Id;
                    }
                }

            }
            return obj;
        }

        public async Task<Expense> SyncExpenseFolder(Expense obj)
        {
            if (string.IsNullOrEmpty(obj.Sharepoint_Id))
            {
                var orderObj = await _ordersRepository.GetById(obj.Order_Id);
                if (orderObj != null)
                {
                    // string name = ModuleFolderNamingHelper.GetExpenseFolderName(obj);
                    //create it inside of Order
                    Order parentModule = await SyncOrderFolder(orderObj);
                    //create expense folder inside of Order
                    SharePointExpenseWrapper baseFolderForExpense = await getExpenseBaseFolder(parentModule);

                    // var moduleFolderId = baseFolderForExpense;
                    // var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                    if (baseFolderForExpense != null)
                    {
                        obj.Sharepoint_Link = baseFolderForExpense.ExpenseSharepoint_WebUrl;
                        obj.Sharepoint_Id = baseFolderForExpense.ExpenseSharepoint_Id;
                    }
                }
            }
            return obj;
        }

        private async Task<SharePointExpenseWrapper> getExpenseBaseFolder(Order obj)
        {
            if (string.IsNullOrEmpty(obj.ExpenseSharepoint_Id))
            {
                var expenseFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.EXPENSE) ?? _sharePointFolderNames.ExpenseFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(obj.SharePoint_Id, expenseFolderName);
                if (sPFolder != null)
                {
                    obj.ExpenseSharepoint_Id = sPFolder.Id;
                    obj.ExpenseSharepoint_Link = sPFolder.WebUrl;
                    await _ordersRepository.Update(obj);
                    return new SharePointExpenseWrapper() { ExpenseSharepoint_Id = obj.ExpenseSharepoint_Id, ExpenseSharepoint_WebUrl = obj.ExpenseSharepoint_Link };
                }
            }
            else
            {
                return new SharePointExpenseWrapper() { ExpenseSharepoint_Id = obj.ExpenseSharepoint_Id, ExpenseSharepoint_WebUrl = obj.ExpenseSharepoint_Link }; ;
            }
            return null;
        }

        private async Task<string> getHseBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Hse_Base_Folder_Id))
            {
                var hseFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.HSE) ?? _sharePointFolderNames.HseFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, hseFolderName);
                if (sPFolder != null)
                {
                    setting.Hse_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Hse_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getEventsListFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Events_Base_Folder_Id))
            {
                var parentId = await getHseBaseFolder();
                var eventFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.EVENT) ?? _sharePointFolderNames.EventsFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(parentId, eventFolderName);
                if (sPFolder != null)
                {
                    setting.Events_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Events_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getChemicalListFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.ChemicalList_Base_Folder_Id))
            {
                var parentId = await getHseBaseFolder();
                var chemicalFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.CHEMICALLIST) ?? _sharePointFolderNames.ChemicalListFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(parentId, chemicalFolderName);
                if (sPFolder != null)
                {
                    setting.ChemicalList_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.ChemicalList_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getExpertiseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Expertise_Base_Folder_Id))
            {
                var parentId = await getHseBaseFolder();
                var expertiseFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.EXPERTISE) ?? _sharePointFolderNames.ExpertiseFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(parentId, expertiseFolderName);
                if (sPFolder != null)
                {
                    setting.Expertise_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Expertise_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getProcessFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.HSEProcess_Base_Folder_Id))
            {
                var parentId = await getHseBaseFolder();
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.ProcessFolder);
                if (sPFolder != null)
                {
                    setting.HSEProcess_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.HSEProcess_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getTodoFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Todo_Base_Folder_Id))
            {
                var taskFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.TASK) ?? _sharePointFolderNames.TodoFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, taskFolderName);
                if (sPFolder != null)
                {
                    setting.Todo_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Todo_Base_Folder_Id;
        }


        private async Task<string> getEquipmentBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Equipment_Base_Folder_Id))
            {
                var equipmentFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.EQUIPMENT) ?? _sharePointFolderNames.EquipmentFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, equipmentFolderName);
                if (sPFolder != null)
                {
                    setting.Equipment_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Equipment_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getInternalEquipmentBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.InternalEquipment_Base_Folder_Id))
            {
                var internalEquipmentFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.INTERNAL_EQUIPMENT) ?? _sharePointFolderNames.InternalEquipmentFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, internalEquipmentFolderName);
                if (sPFolder != null)
                {
                    setting.InternalEquipment_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.InternalEquipment_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getProductBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Product_Base_Folder_Id))
            {
                var productFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.PRODUCT) ?? _sharePointFolderNames.ProductFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, productFolderName);
                if (sPFolder != null)
                {
                    setting.Product_Base_Folder_Id = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Product_Base_Folder_Id;
            return moduleFolderId;
        }

        private async Task<string> getFacilityAddressBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.FacilityAddress_Base_Folder))
            {
                var buildingFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.BUILDING) ?? _sharePointFolderNames.FacilityAddressFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, buildingFolderName);
                if (sPFolder != null)
                {
                    setting.FacilityAddress_Base_Folder = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.FacilityAddress_Base_Folder;
            return moduleFolderId;
        }

        private async Task<string> getServiceContractBaseFolder()
        {
            var setting = await getSharepointSetting();

            if (string.IsNullOrEmpty(setting.ServiceContract_Base_Folder))
            {
                var serviceFolderName = await _dbRepositoryProcedure.GetFolderNameForDMSByModule((int)ModuleIdConstants.SERVICECONTRACT) ?? _sharePointFolderNames.ServiceContractFolder;
                var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, serviceFolderName);
                if (sPFolder != null)
                {
                    setting.ServiceContract_Base_Folder = sPFolder.Id;
                    await _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.ServiceContract_Base_Folder;
            return moduleFolderId;
        }

        private async Task<SharePointSetting> getSharepointSetting()
        {
            var setting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint setting is missing!");
            }
            else
            {
                return setting;
            }
        }
    }
}
