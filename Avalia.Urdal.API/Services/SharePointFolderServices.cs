using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Avalia.Urdal.API.Services
{
    public class SharePointFolderServices : ISharePointFolderServices
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IAuthServices _authServices;
        private readonly ISharePointFolderNames _sharePointFolderNames;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<CustomerAddress> _customerAddressRepository;
        private readonly IDBRepository<Contact> _contactRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<Building> _buildingsRepository;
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
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;

        private int userId = 0;

        public SharePointFolderServices(ISharePointGraphServices sharePointGraphServices,
            IAuthServices authServices,
            ISharePointFolderNames sharePointFolderNames,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<CustomerAddress> customerAddressRepository,
            IDBRepository<Contact> contactRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<InternalEquipment> internalEquipmentRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<Building> buildingsRepository,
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
            IDBRepository<EnabledIntegration> enabledIntegrationsRepository
            )
        {
            _sharePointGraphServices = sharePointGraphServices;
            _authServices = authServices;
            _sharePointFolderNames = sharePointFolderNames;
            _sharePointSettingRepository = sharePointSettingRepository;

            _customerRepository = customerRepository;
            _customerAddressRepository = customerAddressRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _contactRepository = contactRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _buildingsRepository = buildingsRepository;
            _ordersRepository = ordersRepository;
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
            _enabledIntegrationsRepository = enabledIntegrationsRepository;

            userId = _authServices.GetUserId();
        }

        public string GetRecordsSharePoinFoldertId(int module, int recordId)
        {
            string folderId = null;
            switch (module)
            {
                case 1: //Customer
                    {
                        var obj = _customerRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncCustomerFolder(obj);
                            _customerRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 2: //Order
                    {
                        var obj = _ordersRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncOrderFolder(obj);
                            _ordersRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 3: //Equipment
                    {
                        var obj = _equipmentRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncEquipmentFolder(obj);
                            _equipmentRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 4://Offer
                    {
                        var obj = _offersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncOfferFolder(obj);
                            _offersRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 5://Project
                    {
                        var obj = _projectsRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncProjectFolder(obj);
                            _projectsRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 6: //Employee
                    {
                        var obj = _usersRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncEmployeeFolder(obj);
                            _usersRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 7: //Building
                    {
                        var obj = _buildingsRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncBuildingFolder(obj);
                            _buildingsRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 8: //Event
                    {
                        var obj = _eventsRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncEventsFolder(obj);
                            _eventsRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 9: //ChemicalList
                    {
                        var obj = _chemicalListRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncChemicalListFolder(obj);
                            _chemicalListRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 10: //Expertise
                    {
                        var obj = _expertiseRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncExpertiseFolder(obj);
                            _expertiseRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 11: // HSE
                    {
                        folderId = findHseBaseFolderId();
                    }
                    break;
                case 12: //Task
                    {
                        var obj = _todoRepo.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncTodoFolder(obj);
                            _todoRepo.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 13: //Product
                    {
                        var obj = _productsRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncProductFolder(obj);
                            _productsRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 14: //Warehouse
                    {
                        var obj = _warehouseOrderRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncSupplierOrderFolder(obj);
                            _warehouseOrderRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;
                case 15: //Internal Equipment
                    {
                        var obj = _internalEquipmentRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = SyncInternalEquipmentFolder(obj);
                            _internalEquipmentRepository.Update(obj);
                            folderId = obj.SharePoint_Id;
                        }
                    }
                    break;

            }
            return folderId;
        }

        public Dictionary<string, object> GetSharepointModuleFieldValues(int module, int recordId, Dictionary<string, string> properties)
        {
            var moduleFieldValues = new Dictionary<string, object>();
            switch (module)
            {
                case 1: //Customer
                    {
                        var obj = _customerRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 2: //Order
                    {

                        var obj = _ordersRepository.GetById(recordId);
                     
                        if (obj != null)
                        {
                            moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                            
                            // status
                            moduleFieldValues["status"] = getOrderStatusTextById(obj.Status ?? 0);
                            
                            var allUsers = _usersRepo.GetAll();

                            // cusotmer
                            string customerName = string.Empty;
                            if (obj.CustomerId > 0)
                            {
                                var customerObj = _customerRepository.GetSingle(x => x.Id == obj.CustomerId);
                                if (customerObj != null)
                                {
                                    customerName = customerObj.Name;
                                    if (string.IsNullOrEmpty(customerObj.City))
                                    {
                                        var customerAddresses = _customerAddressRepository.GetMultiple(x => x.Customer_Id == customerObj.Id);
                                        if (customerAddresses != null && customerAddresses.Count() > 0)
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
                                                moduleFieldValues["customerzipandpostal"] = $"{defaultAddress.PostCode}, {defaultAddress.City}";
                                            }
                                        }
                                    } else
                                    {
                                        moduleFieldValues["customerzipcode"] = customerObj.PostCode;
                                        moduleFieldValues["customerpostalplace"] = customerObj.City;
                                        moduleFieldValues["customerzipandpostal"] = $"{customerObj.PostCode}, {customerObj.City}";
                                    }
                                }
                            }
                            moduleFieldValues["customer"] = customerName;

                            // contact
                            string contactName = string.Empty;
                            if (obj.Contact_Id != null && obj.Contact_Id > 0)
                            {
                                var contactObj = _contactRepository.GetSingle(x => x.Id == obj.Contact_Id);
                                if (contactObj != null)
                                {
                                    contactName = $"{contactObj.FirstName} {contactObj.LastName}";
                                }
                            }
                            moduleFieldValues["contact"] = contactName;

                            // responsible
                            string responsibleName = string.Empty;
                            if (obj.Responsible_Id != null && obj.Responsible_Id > 0)
                            {
                                var responsibleObj = allUsers.Find(x => x.Id == obj.Responsible_Id);
                                if (responsibleObj != null)
                                {
                                    responsibleName = responsibleObj.Name;
                                }
                            }
                            moduleFieldValues["responsible"] = responsibleName;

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
                                    var participantList = allUsers.FindAll(x => orderParticipants.Contains(x.Id));
                                    if (participantList.Count > 0)
                                    {
                                        var participantNamesList = new List<string>();
                                        foreach(var participant in participantList)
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
                                var projectObj = _projectsRepo.GetSingle(x => x.Id == obj.Project_Id);
                                if (projectObj != null)
                                {
                                    // Project Number 
                                    moduleFieldValues["projectnumber"] = projectObj.Number;

                                    // Project Responsible
                                    string projectResponsibleName = string.Empty;
                                    if (projectObj.Responsible_Id != null && projectObj.Responsible_Id > 0)
                                    {
                                        var responsibleObj = allUsers.Find(x => x.Id == projectObj.Responsible_Id);
                                        if (responsibleObj != null)
                                        {
                                            projectResponsibleName = responsibleObj.Name;
                                        }
                                    }
                                    moduleFieldValues["projectresponsible"] = projectResponsibleName;

                                    // Project Leader
                                    string projectLeaderName = string.Empty;
                                    if (projectObj.ProjectLead_Id != null && projectObj.ProjectLead_Id > 0)
                                    {
                                        var leadObj = allUsers.Find(x => x.Id == projectObj.ProjectLead_Id);
                                        if (leadObj != null)
                                        {
                                            projectLeaderName = leadObj.Name;
                                        }
                                    }
                                    moduleFieldValues["projectleader"] = projectLeaderName;
                                }
                            }

                            var orderEquipmentObj = _orderEquipmentRepository.GetSingle(x => x.Order_Id == obj.Id);
                            if (orderEquipmentObj != null)
                            {
                                var equipmentObj = _equipmentRepo.GetSingle(x => x.Id == orderEquipmentObj.Equipment_Id);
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
                                        var fabriicateObj = _equipmentFabricateRepository.GetSingle(x => x.Id == equipmentObj.Fabricate_Id);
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
                                        var modelObj = _equipmentModelRepository.GetSingle(x => x.Id == equipmentObj.Model_Id);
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
                        }
                    }
                    break;
                case 3: //Equipment
                    {
                        var obj = _equipmentRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 4://Offer
                    {
                        var obj = _offersRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 5://Project
                    {
                        var obj = _projectsRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 6: //Employee
                    {
                        var obj = _usersRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 7: //Building
                    {
                        var obj = _buildingsRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 8: //Event
                    {
                        var obj = _eventsRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 9: //ChemicalList
                    {
                        var obj = _chemicalListRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 10: //Expertise
                    {
                        var obj = _expertiseRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 11: // HSE
                    {
                    }
                    break;
                case 12: //Task
                    {
                        var obj = _todoRepo.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 13: //Product
                    {
                        var obj = _productsRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 14: //SupplierOrder
                    {
                        var obj = _warehouseOrderRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
                case 15: //Internal Equipment
                    {
                        var obj = _internalEquipmentRepository.GetById(recordId);
                        if (obj != null) moduleFieldValues = CommonHelper.ToDictionary<object>(obj);
                    }
                    break;
            }

            // do the template filling action here
            foreach (var item in properties)
            {
                if (!moduleFieldValues.ContainsKey(item.Key))
                {
                    moduleFieldValues[item.Key] = item.Value;
                }
            }
            return moduleFieldValues;
        }

        private string getOrderStatusTextById(int status)
        {
            switch (status) 
            {
                case 1:
                    return "Venter på tildeling"; // toBeAssigned
                case 2:
                    return "I gang"; // onGoing
                case 3:
                    return "Ferdig"; // completed
                case 4:
                    return "Kontrollert"; // controlled
                case 5:
                    return "Fakturert"; // invoiced
                case 6:
                    return "Maskinen er på service"; // onService
                case 7:
                    return "Pause"; // paused
                default:
                    return "";

            }
        }

        public Order SyncOrderFolder(Order obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string folderName = string.Empty;
                if (obj.Number != null)
                {
                    folderName = $"{obj.Number}";
                }
                if (!string.IsNullOrEmpty(obj.Name))
                {
                    folderName = $"{folderName} - {obj.Name}"; 
                }

                var customerObj = _customerRepository.GetById(obj.CustomerId);
                if (customerObj != null)
                {
                    customerObj = SyncCustomerFolder(customerObj);

                    var orderFolder = _sharePointGraphServices.FindOrCreateFolder(customerObj.SharePoint_Id, _sharePointFolderNames.OrderFolder);//create order folder inside of customer folder and create current order folder
                    var moduleFolderId = orderFolder.Id;

                    var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, folderName);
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
                obj = SyncOrderCoBuilderFolder(obj);
            }
            return obj;
        }

        public Offer SyncOfferFolder(Offer obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string orderNumber = string.Empty;
                if (obj.Number != null)
                {
                    orderNumber = obj.Number.ToString();
                }

                var customerObj = _customerRepository.GetById(obj.Customer_Id ?? 0);
                if (customerObj != null)
                {
                    customerObj = SyncCustomerFolder(customerObj);

                    var orderFolder = _sharePointGraphServices.FindOrCreateFolder(customerObj.SharePoint_Id, _sharePointFolderNames.OfferFolder);//create order folder inside of customer folder and create current order folder
                    var moduleFolderId = orderFolder.Id;

                    var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, orderNumber);
                    if (sPFolder != null)
                    {
                        obj.SharePoint_Link = sPFolder.WebUrl;
                        obj.SharePoint_Id = sPFolder.Id;
                    }
                }

            }

            return obj;
        }

        public Order SyncOrderCoBuilderFolder(Order obj)
        {
            var integration = _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            if(integration != null && !string.IsNullOrEmpty(integration.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(integration.Integrations);
                if (integrations != null && integrations.Contains(Integrations.COBUILDER))//if only co-builder is enabled then create the folder
                {
                    if (string.IsNullOrEmpty(obj.CoBuilder_Folder_SharePoint_Id))
                    {
                        var sPFolder = _sharePointGraphServices.FindOrCreateFolder(obj.SharePoint_Id, "CoBuilderDocs");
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
        public Order SyncOrderImagesFolder(Order obj)
        {
            if (string.IsNullOrEmpty(obj.Images_Folder_SharePoint_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(obj.SharePoint_Id, "CoBuilderDocs");
                if (sPFolder != null)
                {
                    obj.Images_Folder_SharePoint_Link = sPFolder.WebUrl;
                    obj.Images_Folder_SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Customer SyncCustomerFolder(Customer obj)
        {
            if (obj == null)
            {
                return obj;
            }
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            { 
                var customerFolderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (customerFolderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Name != null)
                {
                    name = obj.Name;
                }
                var moduleFolderId = getCustomerBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }
        public User SyncEmployeeFolder(User obj)
        {
            if (obj == null)
            {
                return obj;
            }
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            { 
                var employeeFolderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (employeeFolderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = CommonHelper.getSafeNameForSharepoint(obj.Name).Replace(" ","_") +"_"+ obj.Id.ToString();
                
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(getEmployeeBaseFolder(), name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }
        public Project SyncProjectFolder(Project obj)
        {
            if (obj == null)
            {
                return obj;
            }
            // Following logic added, to prevent issues while folder is deleted form sharepoint
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            { 
                var projectFolderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (projectFolderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }

            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = $"{obj.Number}-{obj.Name}";

                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(getProjectBaseFolder(), name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public string findHseBaseFolderId ()
        {
            var moduleFolderId = getHseBaseFolder();
            return moduleFolderId;
        }

        public Event SyncEventsFolder(Event obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            { 
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Title != null)
                {
                    name = obj.Title;
                }
                var moduleFolderId = getEventsListFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }
        public ChemicalList SyncChemicalListFolder(ChemicalList obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Name != null)
                {
                    name = obj.Name;
                }
                var moduleFolderId = getChemicalListFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Expertise SyncExpertiseFolder(Expertise obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Title != null)
                {
                    name = obj.Title;
                }
                var moduleFolderId = getExpertiseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public ToDo SyncTodoFolder(ToDo obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if (obj.Title != null)
                {
                    name = obj.Title;
                }
                var moduleFolderId = getTodoFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Product SyncProductFolder(Product obj)
        {
            var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
            if (folderObj == null)
            {
                obj.SharePoint_Id = null;
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = string.Empty;
                if(!string.IsNullOrEmpty(obj.Number))
                {
                    name = $"{obj.Number}-{obj.Name}";
                }
                else
                {
                    name = obj.Name;
                }
                var moduleFolderId = getProductBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                }
            }
            return obj;
        }

        public Equipment SyncEquipmentFolder(Equipment obj)
        {
            if(obj.Building_Id != null)
            {
                if (!string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                    if (folderObj == null)
                    {
                        obj.SharePoint_Id = null;
                    }
                }
                if (string.IsNullOrEmpty(obj.SharePoint_Id))
                {
                    string name = obj.Id.ToString();
                    if (obj.Number != null)
                    {
                        name = name + "-" + obj.Number;
                    }
                    if (!string.IsNullOrEmpty(obj.Serial_Number))
                    {
                        name = name + "-" + obj.Serial_Number;
                    }
                    if (obj.Model_Id != null)
                    {
                        var modelObj = _equipmentModelRepository.GetSingle(x => x.Id == obj.Model_Id);
                        if (modelObj != null)
                        {
                            name = name + "-" + modelObj.Name;
                        }
                    }
                    var buildingObj = _buildingsRepository.GetById(obj.Building_Id ?? 0);
                    if(buildingObj != null)
                    {
                        buildingObj = SyncBuildingFolder(buildingObj);//get buildings sharepoint id and create equipment inside of it
                        string buildingFolderId = buildingObj.SharePoint_Id;
                        var sPFolder = _sharePointGraphServices.FindOrCreateFolder(buildingFolderId, name);
                        if (sPFolder != null)
                        {
                            obj.SharePoint_Link = sPFolder.WebUrl;
                            obj.SharePoint_Id = sPFolder.Id;
                        }
                    }
                }
            }
            
            return obj;
        }

        public InternalEquipment SyncInternalEquipmentFolder(InternalEquipment obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = obj.Id.ToString();
                if (obj.Number != null)
                {
                    name = name + "-" + obj.Number;
                }
                if (!string.IsNullOrEmpty(obj.Serial_Number))
                {
                    name = name + "-" + obj.Serial_Number;
                }
                if (obj.Model_Id != null)
                {
                    var modelObj = _equipmentModelRepository.GetSingle(x => x.Id == obj.Model_Id);
                    if (modelObj != null)
                    {
                        name = name + "-" + modelObj.Name;
                    }
                }

                var moduleFolderId = getInternalEquipmentBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                    _internalEquipmentRepository.Update(obj);
                }
            }
            return obj;
        }

        public Building SyncBuildingFolder(Building obj)
        {
            if (!string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var folderObj = _sharePointGraphServices.GetFolder(obj.SharePoint_Id);
                if (folderObj == null)
                {
                    obj.SharePoint_Id = null;
                }
            }
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                string name = getFolderNameForBuilding(obj);

                var moduleFolderId = getEquipmentBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                if (sPFolder != null)
                {
                    obj.SharePoint_Link = sPFolder.WebUrl;
                    obj.SharePoint_Id = sPFolder.Id;
                    _buildingsRepository.Update(obj);
                }
            }
            return obj;
        }

        public void BulkSyncBuildingFolders(List<Building> objs)
        {
            if(objs != null && objs.Count > 0)
            {
                List<string> folderNames = new List<string>();
                foreach (var obj in objs)
                {
                    if (string.IsNullOrEmpty(obj.SharePoint_Id))
                    {
                        string name = getFolderNameForBuilding(obj);
                        folderNames.Add(name);
                    }
                }
                if (folderNames.Count > 0)
                { 
                    var moduleFolderId = getEquipmentBaseFolder();
                    _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
                }
            }
        }

        public void BulkSyncProjectFolders(List<Project> objs)
        {
            if (objs != null && objs.Count > 0)
            {

                List<string> folderNames = new List<string>();
                foreach (var obj in objs)
                {
                    if (string.IsNullOrEmpty(obj.SharePoint_Id))
                    {
                        string name = $"{obj.Number}-{obj.Name}";
                        folderNames.Add(name);
                    }
                }
                if (folderNames.Count > 0)
                {
                    var moduleFolderId = getProjectBaseFolder();
                    _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
                }
            }
        }

        private string getFolderNameForBuilding(Building obj)
        {
            string name = string.Empty;
            if (!string.IsNullOrEmpty(obj.Short_Name))
            {
                name = $"{obj.Short_Name}";
            }
            if (!string.IsNullOrEmpty(obj.Address))
            {
                if (!string.IsNullOrEmpty(name))
                {
                    name = $"{name}-{obj.Address}";
                }
                else
                {
                    name = obj.Address;
                }
            }
            if (!string.IsNullOrEmpty(obj.Zip))
            {
                if (!string.IsNullOrEmpty(name))
                {
                    name = $"{name}-{obj.Zip}";
                }
                else
                {
                    name = obj.Zip;
                }
            }
            if (!string.IsNullOrEmpty(obj.City))
            {
                if (!string.IsNullOrEmpty(name))
                {
                    name = $"{name}-{obj.City}";
                }
                else
                {
                    name = obj.City;
                }
            }
            return name;
        }

        private string getUniqueEquipmentName(string name, string moduleFolderId, int index)
        {
            var sPFolder = _sharePointGraphServices.FindFolder(moduleFolderId, name);
            if(sPFolder != null)
            {
                index++;
                name = getUniqueEquipmentName(name + "-" + index, moduleFolderId, index);
            }
            return name;
        }

        private string getCustomerBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Customer_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.CustomerFolder);
                if (sPFolder != null)
                {
                    setting.Customer_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Customer_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getEmployeeBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Employee_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.EmployeeFolder);
                if (sPFolder != null)
                {
                    setting.Employee_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Employee_Base_Folder_Id;
        }

        private string getProjectBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Project_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.ProjectFolder);
                if (sPFolder != null)
                {
                    setting.Project_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Project_Base_Folder_Id;
        }

        public WarehouseOrder SyncSupplierOrderFolder(WarehouseOrder obj)
        {
            if (string.IsNullOrEmpty(obj.SharePoint_Id))
            {
                var customerObj = _customerRepository.GetById(obj.SupplierId);
                if (customerObj != null)
                {
                    string name = obj.Number;
                    var parentModule = SyncCustomerFolder(customerObj);//create it inside of Customer
                    var moduleFolderId = parentModule.SharePoint_Id;
                    var sPFolder = _sharePointGraphServices.FindOrCreateFolder(moduleFolderId, name);
                    if (sPFolder != null)
                    {
                        obj.SharePoint_Link = sPFolder.WebUrl;
                        obj.SharePoint_Id = sPFolder.Id;
                    }
                }

            }
            return obj;
        }

        private string getOfferBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Offers_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.OfferFolder);
                if (sPFolder != null)
                {
                    setting.Offers_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Offers_Base_Folder_Id; 
        }

        private string getHseBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Hse_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.HseFolder);
                if (sPFolder != null)
                {
                    setting.Hse_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Hse_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getEventsListFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Events_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.EventsFolder);
                if (sPFolder != null)
                {
                    setting.Events_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Events_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getChemicalListFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.ChemicalList_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.ChemicalListFolder);
                if (sPFolder != null)
                {
                    setting.ChemicalList_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.ChemicalList_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getExpertiseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Expertise_Base_Folder_Id))
            {
                var parentId = getHseBaseFolder();
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(parentId, _sharePointFolderNames.ExpertiseFolder);
                if (sPFolder != null)
                {
                    setting.Expertise_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Expertise_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getTodoFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Todo_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.TodoFolder);
                if (sPFolder != null)
                {
                    setting.Todo_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            return setting.Todo_Base_Folder_Id;
        }


        private string getEquipmentBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Equipment_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.EquipmentFolder);
                if (sPFolder != null)
                {
                    setting.Equipment_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Equipment_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getInternalEquipmentBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.InternalEquipment_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.InternalEquipmentFolder);
                if (sPFolder != null)
                {
                    setting.InternalEquipment_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.InternalEquipment_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getProductBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.Product_Base_Folder_Id))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.ProductFolder);
                if (sPFolder != null)
                {
                    setting.Product_Base_Folder_Id = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.Product_Base_Folder_Id;
            return moduleFolderId;
        }

        private string getFacilityAddressBaseFolder()
        {
            var setting = getSharepointSetting();

            if (string.IsNullOrEmpty(setting.FacilityAddress_Base_Folder))
            {
                var sPFolder = _sharePointGraphServices.FindOrCreateFolder(null, _sharePointFolderNames.FacilityAddressFolder);
                if (sPFolder != null)
                {
                    setting.FacilityAddress_Base_Folder = sPFolder.Id;
                    _sharePointSettingRepository.Update(setting);
                }
            }
            var moduleFolderId = setting.FacilityAddress_Base_Folder;
            return moduleFolderId;
        }

        private SharePointSetting getSharepointSetting()
        {
            var setting = _sharePointSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null)
            {
                throw new Exception("SharePoint setting is missing!");
            } else
            {
                return setting;
            }
        }
     }
}
