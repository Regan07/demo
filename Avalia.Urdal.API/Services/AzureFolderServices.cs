using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class AzureFolderServices : IAzureFolderServices
    {
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly ISharePointFolderNames _sharePointFolderNames;
        private readonly IDBRepository<AzureStorageSetting> _azureSettingRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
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
        private readonly IDBRepository<Lead> _leadRepository;
        private readonly IDBRepository<WarehouseOrder> _warehouseOrderRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistoryRepository;
        private readonly IDBRepository<EnabledIntegration> _enabledIntegrationsRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<ProductInvoiceAttachment> _productInvoiceAttachmentRepository;
        private readonly IDBRepository<ProductOfferAttachment> _productOfferAttachmentRepository;
        private readonly IMapper _mapper;
        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;

        public AzureFolderServices(
            IAzureStorageServices azureStorageServices,
            ISharePointFolderNames sharePointFolderNames,
            IDBRepository<AzureStorageSetting> azureSettingRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<InternalEquipment> internalEquipmentRepository,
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
            IDBRepository<Lead> leadRepository,
            IDBRepository<Product> productsRepository,
            IDBRepository<WarehouseOrder> warehouseOrderRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<InspectionHistory> inspectionHistoryRepository,
            IDBRepository<EnabledIntegration> enabledIntegrationsRepository,
            IDBRepository<ServiceContract> serviceContractRepository,
            IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentRepository,
            IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            IMapper mapper,
            IDBRepository<SystemConfiguration> systemConfigRepository
            )
        {
            _azureStorageServices = azureStorageServices;
            _sharePointFolderNames = sharePointFolderNames;
            _azureSettingRepository = azureSettingRepository;

            _customerRepository = customerRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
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
            _leadRepository = leadRepository;
            _productsRepository = productsRepository;
            _warehouseOrderRepository = warehouseOrderRepository;
            _inspectionRepository = inspectionRepository;
            _inspectionHistoryRepository = inspectionHistoryRepository;
            _enabledIntegrationsRepository = enabledIntegrationsRepository;
            _serviceContractRepository = serviceContractRepository;
            _productInvoiceAttachmentRepository = productInvoiceAttachmentRepository;
            _productOfferAttachmentRepository = productOfferAttachmentRepository;
            _mapper = mapper;
            _systemConfigRepository = systemConfigRepository;
        }

        public async Task<string> GetRecordsFolderPath(int module, int recordId)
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;

                            if (systemConfig.ExpertiseFolderPerUser == true && !string.IsNullOrEmpty(obj.Sub_AzureSharePath))
                            {
                                folderId = obj.Sub_AzureSharePath;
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
                            folderId = obj.AzureSharePath;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.PRODUCT:
                    {
                        var obj = await _productsRepository.GetById(recordId);
                        if (obj != null)
                        {
                            string oldPath = obj.AzureSharePath;
                            obj = await SyncProductFolder(obj);
                            await _productsRepository.Update(obj);
                            // Update related ProductInvoiceAttachment paths if product folder changed
                            if (!string.IsNullOrEmpty(oldPath) && !string.IsNullOrEmpty(obj.AzureSharePath) && oldPath != obj.AzureSharePath)
                            {
                                await UpdateRelatedProductInvoiceAttachmentPaths(obj.Id);
                            }
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
                        }
                    }
                    break;
                case 15: //Internal Equipment
                    {
                        var obj = await _internalEquipmentRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncInternalEquipmentFolder(obj);
                            await _internalEquipmentRepository.Update(obj);
                            folderId = obj.AzureSharePath;
                        }
                    }
                    break;
                case (int)ModuleIdConstants.INSPECTION: // Inspection
                    {
                        var obj = await _inspectionRepository.GetById(recordId);
                        if (obj != null)
                        {
                            obj = await SyncInspectionFolder(obj);
                            await _inspectionRepository.Update(obj);
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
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
                            folderId = obj.AzureSharePath;
                        }
                    }
                    break;

            }
            return folderId;
        }

        public async Task<Order> SyncOrderFolder(Order obj)
        {
            var setting = await getSetting();
            var customerObj = await _customerRepository.GetById(obj.CustomerId);
            if (customerObj != null)
            {
                customerObj = await SyncCustomerFolder(customerObj);
                string name = ModuleFolderNamingHelper.GetOrderFolderName(obj);

                var orderFolder = await _azureStorageServices.FindOrCreateFolder(customerObj.AzureSharePath, setting.SharePointFolderNames.OrderFolder, null);//create order folder inside of customer folder and create current order folder
                if(orderFolder != null)
                {
                    var moduleFolderPath = orderFolder.Path;

                    string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

                    var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
                    if (sPFolder != null)
                    {

                        //Create Images Folder on Share Point
                        // Now images will store on server 
                        await SyncOrderCoBuilderFolder(sPFolder.Path);

                        obj.AzureSharePath = sPFolder.Path;
                    }
                }
                
            }


            return obj;
        }

        public async Task<Offer> SyncOfferFolder(Offer obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var customerObj = await _customerRepository.GetById(obj.Customer_Id ?? 0);
            if (customerObj != null)
            {
                customerObj = await SyncCustomerFolder(customerObj);
                string name = ModuleFolderNamingHelper.GetOfferFolderName(obj);

                var orderFolder = await _azureStorageServices.FindOrCreateFolder(customerObj.AzureSharePath, setting.SharePointFolderNames.OfferFolder, null);//create order folder inside of customer folder and create current order folder
                
                if(orderFolder != null)
                {
                    var moduleFolderPath = orderFolder.Path;

                    string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

                    var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
                    if (sPFolder != null)
                    {
                        obj.AzureSharePath = sPFolder.Path;
                    }
                }
                
            }
            return obj;
        }

        public async Task<Inspection> SyncInspectionFolder(Inspection obj, bool dontSyncEquipmetFolder = false)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var equipmentObj = await _equipmentRepo.GetById(obj.EquipmentId ?? 0);
            if (equipmentObj != null)
            {
                if (!dontSyncEquipmetFolder) equipmentObj = await SyncEquipmentFolder(equipmentObj);
                string name = ModuleFolderNamingHelper.GetInspectionFolderName(obj);

                var moduleFolder = await _azureStorageServices.FindOrCreateFolder(equipmentObj.AzureSharePath, setting.SharePointFolderNames.InspectionFolder, null);
                if(moduleFolder != null)
                {
                    var moduleFolderPath = moduleFolder.Path;

                    string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

                    var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
                    if(sPFolder != null)
                    {
                        obj.AzureSharePath = sPFolder.Path;
                    }
                }
                
            }
            return obj;
        }

        public async Task<string> SyncOrderCoBuilderFolder(string orderPath)
        {
            var integration = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            if (integration != null && !string.IsNullOrEmpty(integration.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(integration.Integrations);
                if (integrations != null && integrations.Contains(Integrations.COBUILDER))//if only co-builder is enabled then create the folder
                {

                    var sPFolder = await _azureStorageServices.FindOrCreateFolder(orderPath, "CoBuilderDocs", null);
                    return sPFolder.Path;
                }

            }

            return string.Empty;
        }

        public Order SyncOrderImagesFolder(Order obj)
        {
            //if (string.IsNullOrEmpty(obj.Images_Folder_SharePoint_Id))
            //{
            //    var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(obj.SharePoint_Id, "CoBuilderDocs");
            //    if (sPFolder != null)
            //    {
            //        obj.Images_Folder_SharePoint_Link = sPFolder.WebUrl;
            //        obj.Images_Folder_SharePoint_Id = sPFolder.Id;
            //    }
            //}
            return obj;
        }

        public async Task<Customer> SyncCustomerFolder(Customer obj)
        {
            if (obj == null)
            {
                return obj;
            }
            var setting = await getSetting();
            string name = ModuleFolderNamingHelper.GetCustomerFolderName(obj, setting.CustomerFolderProperty);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.CustomerFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<Lead> SyncLeadFolder(Lead obj)
        {
            if (obj == null)
            {
                return obj;
            }
            var setting = await getSetting();
            string name = ModuleFolderNamingHelper.GetLeadFolderName(obj, setting.CustomerFolderProperty);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

            if (string.IsNullOrEmpty(setting.SharePointFolderNames.LeadFolder))
            {
                setting.SharePointFolderNames.LeadFolder = _sharePointFolderNames.LeadFolder;
            }

            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.LeadFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<Expense> SyncExpenseFolder(Expense obj)
        {
            if (obj == null)
            {
                return obj;
            }
            string name = ModuleFolderNamingHelper.GetExpenseFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);

            var setting = await getSetting();
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.ExpenseFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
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
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var setting = await getSetting();
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.EmployeeFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }

            return obj;
        }

        public async Task<Project> SyncProjectFolder(Project obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetProjectFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.ProjectFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<string> FindHseBaseFolderId()
        {
            var setting = await getSetting();
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.HseFolder, null, null);
            if(sPFolder != null)
            {
                return sPFolder.Path;
            }
            return null;
        }

        public async Task<string> FindDocumentTemplateFolderId()
        {
            var setting = await getSetting();
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.DocumentTemplatesFolder, null, null);
            return sPFolder.Path;
        }

        public async Task<Event> SyncEventsFolder(Event obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var hseBaseFolderPath = await FindHseBaseFolderId();

            var eventsFolder = await _azureStorageServices.FindOrCreateFolder(hseBaseFolderPath, setting.SharePointFolderNames.EventsFolder, null);//create order folder inside of customer folder and create current order folder
            var moduleFolderPath = eventsFolder.Path;

            string name = ModuleFolderNamingHelper.GetEventFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<ChemicalList> SyncChemicalListFolder(ChemicalList obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var hseBaseFolderPath = await FindHseBaseFolderId();

            var eventsFolder = await _azureStorageServices.FindOrCreateFolder(hseBaseFolderPath, setting.SharePointFolderNames.ChemicalListFolder, null);//create order folder inside of customer folder and create current order folder
            var moduleFolderPath = eventsFolder.Path;

            string name = ModuleFolderNamingHelper.GetChemicalListFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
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

            var setting = await getSetting();
            var hseBaseFolderPath = await FindHseBaseFolderId();

            var eventsFolder = await _azureStorageServices.FindOrCreateFolder(hseBaseFolderPath, setting.SharePointFolderNames.ExpertiseFolder, null);//create order folder inside of customer folder and create current order folder
            var moduleFolderPath = eventsFolder.Path;
            var spFolderPath = moduleFolderPath;

            if (systemConfig.ExpertiseFolderPerUser == true && obj.UserId > 0)
            {
                // Create parent folder
                string oldName2 = getOldNameIfItIsDifferent(moduleFolderPath, userName);
                var sPFolder2 = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, userName, oldName2);
                if (sPFolder2 != null)
                {
                    obj.Sub_AzureSharePath = sPFolder2.Path;
                    obj = await _expertiseRepo.Update(obj);

                    spFolderPath = sPFolder2.Path;
                }
            }

            string name = ModuleFolderNamingHelper.GetExpertiseFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(spFolderPath, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
                obj = await _expertiseRepo.Update(obj);
            }
            return obj;
        }

        public async Task<HSEProcessDiagram> SyncProcessFolder(HSEProcessDiagram obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var hseBaseFolderPath = await FindHseBaseFolderId();

            var eventsFolder = await _azureStorageServices.FindOrCreateFolder(hseBaseFolderPath, setting.SharePointFolderNames.ProcessFolder, null);//create order folder inside of customer folder and create current order folder
            var moduleFolderPath = eventsFolder.Path;

            string name = ModuleFolderNamingHelper.GetProcessFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);
            obj.AzureSharePath = sPFolder.Path;
            return obj;
        }

        public async Task<ToDo> SyncTodoFolder(ToDo obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetTodoFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.TodoFolder, name, oldName);
            obj.AzureSharePath = sPFolder.Path;
            return obj;
        }

        public async Task<Product> SyncProductFolder(Product obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetProductFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.ProductFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<Equipment> SyncEquipmentFolder(Equipment obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var modelObj = await _equipmentModelRepository.GetById(obj.Model_Id ?? 0);
            string name = ModuleFolderNamingHelper.GetEquipmentFolderName(obj, modelObj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.EquipmentFolder, name, oldName);
            
            // Check if equipment folder path has changed
            bool equipmentFolderChanged = !string.IsNullOrEmpty(obj.AzureSharePath) && obj.AzureSharePath != sPFolder.Path;
            
            obj.AzureSharePath = sPFolder.Path;

            return obj;
        }

        /// <summary>
        /// Updates all inspection folder paths for a given equipment when equipment folder changes
        /// </summary>
        /// <param name="equipmentId">The ID of the equipment whose inspections need to be updated</param>
        public async Task UpdateRelatedInspectionAndDocumentsPaths(int equipmentId)
        {
            try
            {
                var equipmentObj = await _equipmentRepo.GetById(equipmentId);
                if (string.IsNullOrEmpty(equipmentObj.AzureSharePath)) return;

                // Get all inspections for this equipment
                var relatedInspections = await _inspectionRepository.GetMultiple(x => x.EquipmentId == equipmentId);
                if (relatedInspections != null && relatedInspections.Any())
                {
                    var setting = await getSetting();

                    foreach (var inspection in relatedInspections)
                    {
                        // Store the old inspection path before updating
                        string oldInspectionPath = inspection.AzureSharePath;

                        // Re-sync each inspection folder to update its path based on the new equipment path
                        string name = ModuleFolderNamingHelper.GetInspectionFolderName(inspection);

                        var moduleFolder = await _azureStorageServices.FindOrCreateFolder(equipmentObj.AzureSharePath, setting.SharePointFolderNames.InspectionFolder, null);
                        var moduleFolderPath = moduleFolder.Path;
                        string oldName = getOldNameIfItIsDifferent(inspection.AzureSharePath, name);

                        var sPFolder = await _azureStorageServices.FindOrCreateFolder(moduleFolderPath, name, oldName);

                        inspection.AzureSharePath = sPFolder.Path;

                        await _inspectionRepository.Update(inspection);

                        // Update inspection history paths if the inspection path changed
                        var newInspectionPath = inspection.AzureSharePath;
                        if (!string.IsNullOrEmpty(oldInspectionPath) && oldInspectionPath != inspection.AzureSharePath)
                        {
                            // Get all inspection histories for this inspection that have Azure paths
                            var inspectionHistories = await _inspectionHistoryRepository.GetMultiple(x => x.Inspection_Id == inspection.Id && !string.IsNullOrEmpty(x.AzurePath));

                            if (inspectionHistories != null && inspectionHistories.Any())
                            {
                                foreach (var history in inspectionHistories)
                                {
                                    var fileName = Path.GetFileName(history.AzurePath);
                                    var newPath = $"{inspection.AzureSharePath}/{Constants.INSPECTION_HISTORY}/{fileName}";
                                    var currentPdfPath = await _azureStorageServices.CheckFileExists(inspection.AzureSharePath, fileName);

                                    if (!string.IsNullOrEmpty(currentPdfPath))
                                    {
                                        history.AzurePath = newPath;
                                        await _inspectionHistoryRepository.Update(history);
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception)
            {

            }
        }

        /// <summary>
        /// Updates all ProductInvoiceAttachment and ProductOfferAttachment paths for a given product when product folder changes
        /// </summary>
        /// <param name="productId">The ID of the product whose attachments need to be updated</param>
        public async Task UpdateRelatedProductInvoiceAttachmentPaths(int productId)
        {
            try
            {
                var productObj = await _productsRepository.GetById(productId);
                if (productObj == null || string.IsNullOrEmpty(productObj.AzureSharePath)) 
                    return;

                // Ensure the product path doesn't have a trailing slash
                string productPath = productObj.AzureSharePath.TrimEnd('/');

                // Get all ProductInvoiceAttachments for this product that have FileStorageReference
                var productInvoiceAttachments = await _productInvoiceAttachmentRepository.GetMultiple(x => x.ProductId == productId && !string.IsNullOrEmpty(x.FileStorageReference));

                if (productInvoiceAttachments != null && productInvoiceAttachments.Any())
                {
                    foreach (var attachment in productInvoiceAttachments)
                    {
                        try
                        {
                            // Parse the old path to extract the filename
                            // Expected format: 'Produkter/1129-Azure product1/labels_10183.pdf'
                            string oldPath = attachment.FileStorageReference;
                            if (!string.IsNullOrEmpty(oldPath) && !string.IsNullOrEmpty(Path.GetFileName(oldPath)))
                            {
                                // Get the filename from the path
                                string fileName = Path.GetFileName(oldPath);
                                // Build the new path using current product folder path
                                string newPath = $"{productPath}/{fileName}";
                                // Only update if the path has actually changed
                                if (oldPath != newPath)
                                {
                                    // Update the attachment with the new path
                                    attachment.FileStorageReference = newPath;
                                    await _productInvoiceAttachmentRepository.Update(attachment);
                                }
                            }
                        }
                        catch (Exception)
                        {
                            // Continue processing other attachments even if one fails
                            continue;
                        }
                    }
                }

                // Get all ProductOfferAttachments for this product that have FileStorageReference
                var productOfferAttachments = await _productOfferAttachmentRepository.GetMultiple(x => x.ProductId == productId && !string.IsNullOrEmpty(x.FileStorageReference));

                if (productOfferAttachments != null && productOfferAttachments.Any())
                {
                    foreach (var attachment in productOfferAttachments)
                    {
                        try
                        {
                            // Parse the old path to extract the filename
                            string oldPath = attachment.FileStorageReference;
                            if (!string.IsNullOrEmpty(oldPath) && !string.IsNullOrEmpty(Path.GetFileName(oldPath)))
                            {
                                // Get the filename from the path
                                string fileName = Path.GetFileName(oldPath);
                                // Build the new path using current product folder path
                                string newPath = $"{productPath}/{fileName}";
                                // Only update if the path has actually changed
                                if (oldPath != newPath)
                                {
                                    // Update the attachment with the new path
                                    attachment.FileStorageReference = newPath;
                                    await _productOfferAttachmentRepository.Update(attachment);
                                }
                            }
                        }
                        catch (Exception)
                        {
                            // Continue processing other attachments even if one fails
                            continue;
                        }
                    }
                }
            }
            catch (Exception)
            {
                // For now, we'll just continue without failing the operation
            }
        }

        public async Task<InternalEquipment> SyncInternalEquipmentFolder(InternalEquipment obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var modelObj = await _equipmentModelRepository.GetById(obj.Model_Id ?? 0);
            string name = ModuleFolderNamingHelper.GetInternalEquipmentFolderName(obj, modelObj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.InternalEquipmentFolder, name, oldName);
            obj.AzureSharePath = sPFolder.Path;

            return obj;
        }

        public async Task<Building> SyncBuildingFolder(Building obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetBuildingFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.FacilityAddressFolder, name, oldName);
            if(sPFolder != null)
            {
                obj.AzureSharePath = sPFolder.Path;
            }
            return obj;
        }

        public async Task<ServiceContract> SyncServiceContractFolder(ServiceContract obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetServiceContractFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.ServiceContractFolder, name, oldName);
            obj.AzureSharePath = sPFolder.Path;
            return obj;
        }

        public async Task<ProductionOrder> SyncProductionOrder(ProductionOrder obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();

            string name = ModuleFolderNamingHelper.GetProductionFolderName(obj);
            string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
            var sPFolder = await _azureStorageServices.FindOrCreateFolder(setting.SharePointFolderNames.ProductionFolder, name, oldName);
            obj.AzureSharePath = sPFolder.Path;
            return obj;
        }

        public async Task BulkSyncBuildingFolders(List<Building> objs)
        {
            //if (objs != null && objs.Count > 0)
            //{
            //    List<string> folderNames = new List<string>();
            //    foreach (var obj in objs)
            //    {
            //        if (string.IsNullOrEmpty(obj.SharePoint_Id))
            //        {
            //            string name = ModuleFolderNamingHelper.GetBuildingFolderName(obj);
            //            folderNames.Add(name);
            //        }
            //    }
            //    if (folderNames.Count > 0)
            //    {
            //        var moduleFolderId = await getEquipmentBaseFolder();
            //        await _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
            //    }
            //}
        }

        public async Task BulkSyncProjectFolders(List<Project> objs)
        {
            //if (objs != null && objs.Count > 0)
            //{
            //    List<string> folderNames = new List<string>();
            //    foreach (var obj in objs)
            //    {
            //        if (string.IsNullOrEmpty(obj.SharePoint_Id))
            //        {
            //            string name = ModuleFolderNamingHelper.GetProjectFolderName(obj);
            //            folderNames.Add(name);
            //        }
            //    }
            //    if (folderNames.Count > 0)
            //    {
            //        var moduleFolderId = await getProjectBaseFolder();
            //        await _sharePointGraphServices.FindOrCreateFolders(moduleFolderId, folderNames);
            //    }
            //}
        }

        public async Task<WarehouseOrder> SyncSupplierOrderFolder(WarehouseOrder obj)
        {
            if (obj == null)
            {
                return obj;
            }

            var setting = await getSetting();
            var customerObj = await _customerRepository.GetById(obj.SupplierId);
            if (customerObj != null)
            {
                var parentModule = await SyncCustomerFolder(customerObj);//create it inside of Customer
                
                // Create "Purchase orders" folder inside customer folder
                var purchaseOrdersFolderName = Constants.PURCHASE_ORDER_FOLDER_NAME;
                var purchaseOrdersFolder = await _azureStorageServices.FindOrCreateFolder(parentModule.AzureSharePath, purchaseOrdersFolderName, null);
                
                if (purchaseOrdersFolder != null)
                {
                    // Create warehouse order folder inside "Purchase orders" folder
                    string name = ModuleFolderNamingHelper.GetSupplierOrderFolderName(obj);
                    string oldName = getOldNameIfItIsDifferent(obj.AzureSharePath, name);
                    var sPFolder = await _azureStorageServices.FindOrCreateFolder(purchaseOrdersFolder.Path, name, oldName);
                    if(sPFolder != null)
                    {
                        obj.AzureSharePath = sPFolder.Path;
                    }
                }
            }
            return obj;
        }

        private async Task<AzureStorageSettingViewModel> getSetting()
        {
            var setting = await _azureSettingRepository.GetSingle(x => x.Id != 0);
            if (setting == null || string.IsNullOrEmpty(setting.ConnectionString))
            {
                throw new Exception("Azure setting is missing!");
            }
            else
            {
                var result = _mapper.Map<AzureStorageSettingViewModel>(setting);
                if (!string.IsNullOrEmpty(result.RootFolderNames))
                {
                    result.SharePointFolderNames = JsonConvert.DeserializeObject<SharePointFolderNames>(result.RootFolderNames);
                }

                if (result.SharePointFolderNames != null)
                {
                    var baseFolderNames = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(result.SharePointFolderNames));
                    if (baseFolderNames.Values.Any(folderName => string.IsNullOrEmpty(folderName)))
                    {
                        var baseFolderNamesFromAppSettings = JsonConvert.DeserializeObject<Dictionary<string, string>>(JsonConvert.SerializeObject(_sharePointFolderNames));

                        foreach (var folderName in baseFolderNames)
                        {
                            if (string.IsNullOrEmpty(folderName.Value) && baseFolderNamesFromAppSettings.ContainsKey(folderName.Key))
                            {
                                baseFolderNames[folderName.Key] = baseFolderNamesFromAppSettings[folderName.Key];
                            }
                        }

                        setting.RootFolderNames = JsonConvert.SerializeObject(baseFolderNames);

                        result.SharePointFolderNames = JsonConvert.DeserializeObject<SharePointFolderNames>(setting.RootFolderNames);
                        
                        await _azureSettingRepository.Update(setting);

                    }
                }

                return result;
            }
        }

        private string getOldNameIfItIsDifferent(string azureSharePath, string name)
        {
            string oldName = null;
            if (!string.IsNullOrEmpty(azureSharePath))
            {
                string dirName = new DirectoryInfo(azureSharePath).Name;
                if (dirName != name)
                {
                    //need to rename
                    oldName = dirName;
                }
            }
            return oldName;
        }
    }
}
