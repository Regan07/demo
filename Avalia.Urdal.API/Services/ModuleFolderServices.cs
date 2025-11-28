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
        
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Lead> _leadRepository;

        private readonly IDBRepository<Building> _buildingsRepository;
        private readonly IDBRepository<ServiceContract> _serviceContractRepository;
        private readonly IDBRepository<Order> _ordersRepository;
        
        private readonly IDBRepository<InternalEquipment> _internalEquipmentRepository;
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
        
        private readonly IDBRepository<Expense> _expensesRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepo;
        private readonly IDBRepository<ProductionOrder> _productionOrderRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;

        private readonly IDBProcedureRepository _dbProcedureRepository;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IModuleServices _modulePlaceholderServices;

        private readonly IDBRepository<SystemConfiguration> _systemConfigRepository;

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
            IWebHostEnvironment hostingEnvironment,
            IModuleServices modulePlaceholderServices,
            IDBRepository<SystemConfiguration> systemConfigRepository
            )
        {
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointGraphServices = sharePointGraphServices;
            _azureFolderServices = azureFolderServices;
            _azureStorageServices = azureStorageServices;
            _authServices = authServices;

            _userRepository = userRepository;
            _customerRepository = customerRepository;
            _internalEquipmentRepository = internalEquipmentRepository;
            _leadRepository = leadRepository;
            _buildingsRepository = buildingsRepository;
            _serviceContractRepository = serviceContractRepository;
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
            _tenantsRepository = tenantsRepository;
            _translationRepo = translationRepo;
            _expensesRepository = expenseRepository;
            _productionOrderRepository = productionOrderRepository;
            _inspectionRepository = inspectionRepository;

            _modulePlaceholderServices = modulePlaceholderServices;
            _dbProcedureRepository = dbProcedureRepository;
            _hostingEnvironment = hostingEnvironment;
            _configuration = configuration;

            _systemConfigRepository = systemConfigRepository;
            userId = _authServices.GetUserId();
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
            var loggedInUserId = _authServices.GetUserId();
            return await _modulePlaceholderServices.GetModuleRecordPlaceholderValues(module, recordId, loggedInUserId, properties, parentModuleId, parentRecordId);
        }

        public async Task<int> getDMSType()
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No such tenant found!");
            }

            int type = CommonHelper.GetDMSType(tenantObj);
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

        public async Task<int> GetDMSType()
        {
            var tenantObj = await _tenantsRepository.GetSingle(x => x.Domain == _authServices.GetDomain());
            if (tenantObj == null)
            {
                throw new Exception("No such tenant found!");
            }

            int type = CommonHelper.GetDMSType(tenantObj);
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


        public async Task<bool> SyncEquipmentRelatedInspectionAndDocumentsPaths(int equipmentId)
        {
            int dmsType = await GetDMSType();

            if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
            {
                // obj = await _sharePointFolderServices.SyncEquipmentFolder(obj);
            }
            else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
            {
                await _azureFolderServices.UpdateRelatedInspectionAndDocumentsPaths(equipmentId);
            }

            return true;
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
