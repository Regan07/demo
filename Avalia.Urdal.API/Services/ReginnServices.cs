using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Core;
using Humanizer;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.Configuration;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Spire.Doc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.IdentityModel.Tokens.Jwt;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ReginnServices : IReginnServices
    {
        private readonly IReginnAPIConfiguration _reginnConfiguration;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<InspectionReginn> _inspectionReginnRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistoryRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly IDBRepository<ReginnConfiguration> _reginnConfigurationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly ISecondarySharePointGraphServices _secondarySharePointServices;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
        private readonly IHttpClientFactory _httpClientFactory;
        private static readonly HttpClient _sharedHttpClient = new HttpClient();
        private string _accessToken;
        private string _sessionId;
        private List<int> _mreg;

        public ReginnServices(
            IReginnAPIConfiguration reginnConfiguration,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<InspectionReginn> inspectionReginnRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<InspectionHistory> inspectionHistoryRepository,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            IDBRepository<ReginnConfiguration> reginnConfigurationRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            ISecondarySharePointGraphServices secondarySharePointServices,
            IAzureStorageServices azureStorageServices,
            ILoggerManager logger,
            IMapper mapper,
            IHttpClientFactory httpClientFactory
        )
        {
            _reginnConfiguration = reginnConfiguration;
            _tenantsRepository = tenantsRepository;
            _customerRepository = customerRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _inspectionRepository = inspectionRepository;
            _inspectionReginnRepository = inspectionReginnRepository;
            _usersRepository = usersRepository;
            _inspectionHistoryRepository = inspectionHistoryRepository;
            _sharePointSettingRepository = sharePointSettingRepository;
            _reginnConfigurationRepository = reginnConfigurationRepository;
            _secondarySharePointServices = secondarySharePointServices;
            _azureStorageServices = azureStorageServices;
            _commonSettingRepository = commonSettingRepository;
            _logger = logger;
            _mapper = mapper;
            _httpClientFactory = httpClientFactory;
            _accessToken = null;
            _sessionId = null;
            _mreg = null;
        }

        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public ReginnServices(
            IReginnAPIConfiguration reginnConfiguration,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            IMapper mapper,
            Tenant tenant,
            ISecondarySharePointGraphServices secondarySharePointGraphServices,
            IAzureStorageServices azureStorageServices)
        {
            _reginnConfiguration = reginnConfiguration;
            _configuration = configuration;
            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);
            _customerRepository = new DBRepository<Customer>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionRepository = new DBRepository<Inspection>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionReginnRepository = new DBRepository<InspectionReginn>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionHistoryRepository = new DBRepository<InspectionHistory>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _reginnConfigurationRepository = new DBRepository<ReginnConfiguration>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _commonSettingRepository = new DBRepository<CommonSetting>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _secondarySharePointServices = secondarySharePointGraphServices;
            _azureStorageServices = azureStorageServices;
            _logger = logger;
            _mapper = mapper;
            _httpClientFactory = null; // fallback to shared client when constructed manually
            _accessToken = null;
            _sessionId = null;
            _mreg = null;
        }

        public async Task<List<ReginnManufacturer_Manufacturer_Result>> GetManufacturers()
        {
            string url = $"mreg/manufacturers/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnManufacturer_Response();
                data = JsonConvert.DeserializeObject<ReginnManufacturer_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Manufacturers_Results;
                    return records;
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get manufacturers: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnManufacturer_Manufacturer_Result> FindManufacturer(string manufacturerName)
        {
            object formData = new
            {
                manufacturerName = manufacturerName
            };

            var records = new List<ReginnManufacturer_Manufacturer_Result>();
            string url = $"mreg/manufacturers/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnManufacturer_Response();
                data = JsonConvert.DeserializeObject<ReginnManufacturer_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Manufacturers_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            } else
            {
                _logger.LogError($"Reginn: Failed to find manufacturer {manufacturerName}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnManufacturer_Manufacturer_Result> GetManufacturer(int manufacturerId)
        {
            object formData = new
            {
                manufacturerId = manufacturerId
            };

            string url = $"mreg/manufacturers/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnManufacturer_Response();
                data = JsonConvert.DeserializeObject<ReginnManufacturer_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Manufacturers_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get manufacturer by id {manufacturerId}: {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnCategoryGroup_Category_Group_Result>> GetCategoryGroups()
        {
            var records = new List<ReginnCategoryGroup_Category_Group_Result>();
            string url = $"mreg/categorygroups/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnCategoryGroup_Response();
                data = JsonConvert.DeserializeObject<ReginnCategoryGroup_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Category_Group_Results;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get category groups: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnCategoryGroup_Category_Group_Result> GetCategoryGroup(int categoryGroupId)
        {
            object formData = new
            {
                categoryGroupId = categoryGroupId
            };

            string url = $"mreg/categorygroups/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnCategoryGroup_Response();
                data = JsonConvert.DeserializeObject<ReginnCategoryGroup_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Category_Group_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get category group by id {categoryGroupId}: {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnCategory_Categories_Result>> GetCategories(List<int> categoryGroupIds)
        {
            var records = new List<ReginnCategory_Categories_Result>();
            if (categoryGroupIds == null || categoryGroupIds.Count == 0) return records;

            object formData = new
            {
                categoryGroupIds = categoryGroupIds
            };

            string url = $"mreg/categories/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnCategory_Response();
                data = JsonConvert.DeserializeObject<ReginnCategory_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Categories_Results;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get categories: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnCategory_Categories_Result> GetCategory(int categoryId)
        {
            object formData = new
            {
                categoryId = categoryId
            };
            string url = $"mreg/categories/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnCategory_Response();
                data = JsonConvert.DeserializeObject<ReginnCategory_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Categories_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get category by id {categoryId}: {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnModel_Model_Result>> GetModels(List<int> categoryIds)
        {
            var records = new List<ReginnModel_Model_Result>();
            if (categoryIds == null || categoryIds.Count == 0) return records;

            object formData = new
            {
                categoryIds = categoryIds
            };

            string url = $"mreg/models/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnModel_Response();
                data = JsonConvert.DeserializeObject<ReginnModel_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Model_Results;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get models: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnModel_Model_Result> GetModel(int modelId)
        {
            object formData = new
            {
                modelId = modelId
            };

            string url = $"mreg/models/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnModel_Response();
                data = JsonConvert.DeserializeObject<ReginnModel_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Model_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get model by id {modelId}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnModel_Model_Result> FindModel(string modelName)
        {
            var categoryGroups = await GetCategoryGroups();
            var categoryGroupIds = categoryGroups.Select(x => x.Category_Group_Id).ToList();

            var categories = await GetCategories(categoryGroupIds);
            var categoryIds = categories.Select(x => x.Category_Id).ToList();

            object formData = new {
                categoryIds = categoryIds,
                modelName = modelName
            };

            string url = $"mreg/models/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnModel_Response();
                data = JsonConvert.DeserializeObject<ReginnModel_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Model_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to find model by name {modelName}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnModel_Model_Result> CreateModel(ReginnModelCreate_Data machineData)
        {
            string url = $"mreg/models/create";
            var response = await MakeAPIRequest("POST", $"{url}", machineData);

            if (response.IsSuccess)
            {
                var data = new ReginnModel_Response();
                data = JsonConvert.DeserializeObject<ReginnModel_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Model_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to create model ({JsonConvert.SerializeObject(machineData)}): {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnOwnership_Ownership_Result>> GetOwnerships(
            int? machineId = null,
            string srRegistrationTag = null,
            string serialNumber = null
        )
        {
            var formData = new Dictionary<string, object>();
            if (machineId.HasValue)
                formData["machineId"] = machineId.Value;
            if (!string.IsNullOrWhiteSpace(srRegistrationTag))
                formData["srRegistrationTag"] = srRegistrationTag;
            if (!string.IsNullOrWhiteSpace(serialNumber))
                formData["serialNumber"] = serialNumber;

            var records = new List<ReginnOwnership_Ownership_Result>();

            string url = $"mreg/ownership/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = JsonConvert.DeserializeObject<ReginnOwnership_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Machine_Ownership_Results;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get ownership ({machineId}, {srRegistrationTag}, {serialNumber}): {response.Data}");
                return null;
            }
        }

        public async Task<ReginnOwnership_Ownership_Result> UpdateOwnership(int machineId, string machineOwnershipVatId)
        {
            object formData = new
            {
                machineId = machineId,
                machineOwnershipVatId = machineOwnershipVatId,
                machineUsershipVatId = machineOwnershipVatId,
            };

            string url = $"mreg/ownership/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnOwnership_Ownership_Result();
                data = JsonConvert.DeserializeObject<ReginnOwnership_Ownership_Result>(response.Data);

                return data;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to update ownership ({machineId}, {machineOwnershipVatId}): {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnMachine_Machine_Result>> GetMachines()
        {
            var records = new List<ReginnMachine_Machine_Result>();
            string url = $"mreg/machines/list";
            var response = await MakeAPIRequest("POST", $"{url}", null);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    records = data.Result.Result_Data.Machine_Results;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get machines: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnMachine_Machine_Result> GetMachine(int machineId)
        {
            object formData = new
            {
                machineId = machineId
            };

            string url = $"mreg/machines/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get machine {machineId}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnMachine_Machine_Result> FindMachine(string srRegistrationTag, string serialNumber)
        {
            object formData = new {
                srRegistrationTag = srRegistrationTag,
                serialNumber = serialNumber
            };

            string url = $"mreg/machines/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to find machine ({srRegistrationTag}, {serialNumber}): {response.Data}");
                return null;
            }
        }

        public async Task<ReginnMachine_Machine_Result> CreateMachineFromEquipment(int id, string barcode, string serialNumber, string modelName, string fabricateName)
        {
            var equipmentObj = await _equipmentRepository.GetById(id);
            if (equipmentObj != null)
            {
                var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id != 0);
                var customerObj = await _customerRepository.GetById((int)equipmentObj.Customer_Id);

                EquipmentModel equipmentModel = null;
                if (equipmentObj.Model_Id != null && equipmentObj.Model_Id != 0)
                {
                    equipmentModel = await _equipmentModelRepository.GetById((int)equipmentObj.Model_Id);
                }

                EquipmentFabricate fabricateModel = null;
                if (equipmentObj.Fabricate_Id != null && equipmentObj.Fabricate_Id != 0)
                {
                    fabricateModel = await _equipmentFabricateRepository.GetById((int)equipmentObj.Fabricate_Id);
                }

                if (equipmentModel != null && fabricateModel != null)
                {
                    var reginnModel = await FindModel(equipmentModel.Name.ToLower());
                    if (reginnModel != null)
                    {
                        var machineData = new ReginnMachineCreate_MachineData();
                        machineData.srRegistrationTag = barcode;
                        machineData.serialNumber = serialNumber;
                        machineData.emissionStage = "EL";
                        machineData.manufactoryData = new ReginnMachineCreate_ManufactoryData()
                        {
                            model_data = new ReginnMachineCreate_ModelData()
                            {
                                id = reginnModel.Model_Id
                            }
                        };
                        machineData.hourCounter = 1;
                        var machineObj = await CreateMachine(machineData);
                        if (machineObj != null && !string.IsNullOrEmpty(customerObj.OrganizationNumber))
                        {
                            await UpdateOwnership(machineObj.Machine_Id, customerObj.OrganizationNumber);
                        }
                        return machineObj;
                    }
                }  
            }

            return null;
        }

        public async Task<ReginnMachine_Machine_Result> CreateMachine(ReginnMachineCreate_MachineData machineData)
        {
            object formData = new {
                machineData = machineData
            };

            string url = $"mreg/machines/create";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to create machine ({JsonConvert.SerializeObject(formData)}): {response.Data}");
                return null;
            }
        }

        public async Task<ReginnMachine_Machine_Result> UpdateMachine(int machineId, ReginnMachineCreate_MachineData machineData)
        {
           object formData = new
            {
                machineId = machineId,
                machineData = machineData
            };
            string url = $"mreg/machines/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnMachine_Response();
                data = JsonConvert.DeserializeObject<ReginnMachine_Response>(response.Data);

                if (data != null && data.Result != null && data.Result.Result_Data != null)
                {
                    var records = data.Result.Result_Data.Machine_Results;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to update machine ({JsonConvert.SerializeObject(formData)}): {response.Data}");
                return null;
            }
        }

        public async Task<List<ReginnInspection_Inspection_Result>> GetInspections(int machineId)
        {
            object formData = new
            {
                machineId = machineId
            };

            var records = new List<ReginnInspection_Inspection_Result>();
            string url = $"mreg/inspections/list";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    records = data.result.result_data.inspection_list;
                }
                return records;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get inspections for machine {machineId}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnInspection_Inspection_Result> GetInspection(string uuid)
        {
            object formData = new
            {
                inspectionUuid = uuid
            };

            string url = $"mreg/inspections/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_list;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get inspections by uuid {uuid}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnInspection_Inspection_Result> CreateInspection(int machineId, ReginnInspection_Create_Data inspectionData)
        {
            object formData = new
            {
                machineId = machineId,
                inspectionData = inspectionData
            };

            string url = $"mreg/inspections/create";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_list;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to create inspection ({JsonConvert.SerializeObject(formData)}): {response.Data}");
                return null;
            }
        }

        public async Task<ReginnInspection_Inspection_Result> UpdateInspection(int inspectionUuid, ReginnInspection_Update_Data inspectionData)
        {
            object formData = new
            {
                inspectionUuid = inspectionUuid,
                inspectionData = inspectionData
            };

            string url = $"mreg/inspections/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspection_Response();
                data = JsonConvert.DeserializeObject<ReginnInspection_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.inspection_list;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to update inspection ({JsonConvert.SerializeObject(formData)}): {response.Data}");
                return null;
            }
        }

        public async Task<ReginnInspectionReport_File> GetInspectionReport(string uuid)
        {
            object formData = new
            {
                inspectionUuid = uuid
            };

            string url = $"mreg/inspectionreport/get";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspectionReport_Response();
                data = JsonConvert.DeserializeObject<ReginnInspectionReport_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.files_list;
                    if (records.Any() && records.Count > 0) return records.First();
                }
                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to get inspection report {uuid}: {response.Data}");
                return null;
            }
        }

        public async Task<ReginnInspectionReport_File> UpdateInspectionReport(ReginnInspectionReport_Update_Data formData)
        {
            string url = $"mreg/inspectionreport/update";
            var response = await MakeAPIRequest("POST", $"{url}", formData);

            if (response.IsSuccess)
            {
                var data = new ReginnInspectionReport_Response();
                data = JsonConvert.DeserializeObject<ReginnInspectionReport_Response>(response.Data);

                if (data != null && data.result != null && data.result.result_data != null)
                {
                    var records = data.result.result_data.files_list;
                    if (records.Any() && records.Count > 0) return records.First();
                }

                return null;
            }
            else
            {
                _logger.LogError($"Reginn: Failed to update inspection report ({JsonConvert.SerializeObject(formData)}): {response.Data}");
                return null;
            }
        }

        public async Task<Inspection> CreateInspectionAndReport(string domain, int inspectionHistoryId, Inspection inspection, string filePath)
        {
            if (inspection.isFinalized != null && inspection.isFinalized == true)
            {
                var inspectionHistory = await _inspectionHistoryRepository.GetById(inspectionHistoryId);

                var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
                if (tenant == null)
                {
                    throw new Exception("Tenant is not found!");
                }

                //sync person
                if (inspection.InspectedBy == null)
                {
                    throw new Exception("Inspection 'by' is missing");
                }

                var userObj = await _usersRepository.GetById((int)inspection.InspectedBy);
                string performedByName = null;
                if (userObj != null)
                {
                    performedByName = userObj.Name;
                }
                string firstName = string.Empty;
                string lastName = string.Empty;
                CommonHelper.GetFirstAndLastNameFromName(performedByName, out firstName, out lastName);

                //create inspection
                var equipment = await _equipmentRepository.GetById(inspection.EquipmentId ?? 0);
                if (equipment == null)
                {
                    throw new Exception("Respective equipment is not found!");
                }

                if (equipment.ReginnId == null || equipment.ReginnId == 0)
                {
                    EquipmentModel equipmentModel = null;
                    if (equipment.Model_Id != null && equipment.Model_Id != 0)
                    {
                        equipmentModel = await _equipmentModelRepository.GetById((int)equipment.Model_Id);
                    }

                    EquipmentFabricate fabricateModel = null;
                    if (equipment.Fabricate_Id != null && equipment.Fabricate_Id != 0)
                    {
                        fabricateModel = await _equipmentFabricateRepository.GetById((int)equipment.Fabricate_Id);
                    }
                    equipment = await SyncEquipment(domain, equipment, equipmentModel, fabricateModel);
                }

                if (equipment.ReginnId != null && equipment.ReginnId > 0)
                {
                    var inspectionReginn = await _inspectionReginnRepository.GetSingle(x => x.InspectionId == inspection.Id);
                    if (inspectionReginn == null)
                    {
                        inspectionReginn = new InspectionReginn();
                        inspectionReginn.InspectionId = inspection.Id;
                        inspectionReginn = await _inspectionReginnRepository.Add(inspectionReginn);
                    }

                    //Create or Update Action
                    var reginnInspectionModel = new ReginnInspection_Create_Data();

                    // Values need to check
                    reginnInspectionModel.highestFault = "1";
                    reginnInspectionModel.machineHourCounter = 1;
                    reginnInspectionModel.odometerCounter = 1;

                    reginnInspectionModel.inspectionStartedTimeTS = inspection.CreatedAt.Value.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                    reginnInspectionModel.inspectionFinalizedTimeTS = DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                    reginnInspectionModel.nextInspectionTS = inspection.NextInspection.Value.ToString("yyyy-MM-ddTHH:mm:ss.fffZ");
                    reginnInspectionModel.inspectorFirstName = firstName ?? "NA";
                    reginnInspectionModel.inspectorLastName = lastName ?? "NA";
                    reginnInspectionModel.inspectionStatus = true;
                    reginnInspectionModel.inspectionType = "1";

                    if (inspection.Status == Constants.INSPECTION_STATUS_NOT_APPROVED)
                    {
                        reginnInspectionModel.inspectionStatus = false;
                    }

                    var reginnInspection = await CreateInspection((int)equipment.ReginnId, reginnInspectionModel);
                    if (reginnInspection != null)
                    {
                        inspectionReginn.ReginnInspectionId = reginnInspection.inspection_uuid;
                        await _inspectionReginnRepository.Update(inspectionReginn);

                        if (!string.IsNullOrEmpty(filePath))
                        {
                            FileInfo fileInfo = new FileInfo(filePath);

                            var inspectionReportModel = new ReginnInspectionReport_Update_Data();
                            inspectionReportModel.inspectionUuid = reginnInspection.inspection_uuid;
                            inspectionReportModel.Sha1Checksum = CommonHelper.GetFileSha1(filePath);
                            inspectionReportModel.fileObject = new ReginnInspectionReport_File_Data();
                            inspectionReportModel.fileObject.name = Path.GetFileName(filePath);
                            inspectionReportModel.fileObject.type = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
                            inspectionReportModel.fileObject.size = fileInfo.Length;
                            inspectionReportModel.fileObject.base64 = await CommonHelper.ConvertFileToBase64(filePath);

                            var inspectionReport = await UpdateInspectionReport(inspectionReportModel);
                            if (inspectionReport != null)
                            {
                                // inspection report does not have an Id. It uses the inspection_uuid
                                inspectionReginn.ReginnInspectionReportId = reginnInspection.inspection_uuid;
                                await _inspectionReginnRepository.Update(inspectionReginn);
                            }
                        }
                    }
                }
            }
            return inspection;
        }

        public async Task<Equipment> SyncEquipment(string tenantDomain, Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj)
        {
            string barcodeValue = equipment.Barcode;
            if (string.IsNullOrEmpty(barcodeValue) || string.IsNullOrWhiteSpace(barcodeValue))
            {
                //if the barcode is empty, then don't sync the equipment to reginn
                return equipment;
            }

            string serialNumber = equipment.Serial_Number;
            if (string.IsNullOrEmpty(serialNumber) || string.IsNullOrWhiteSpace(serialNumber))
            {
                _logger.LogError($"Reginn: Failed to sync equipment. Serial number is mandatory for syncing equipment to Reginn: {equipment.Id}");
                return equipment;
                // throw new Exception("Serial number is mandatory for syncing equipment to Reginn.");
            }

            string modelValue = string.Empty;
            if (model != null)
            {
                modelValue = model.Name;
            }

            if (string.IsNullOrEmpty(modelValue) || string.IsNullOrWhiteSpace(modelValue))
            {
                _logger.LogError($"Reginn: Failed to sync equipment. Model is mandatory for syncing equipment to Reginn: {equipment.Id}");
                return equipment;
                // throw new Exception("Model is mandatory for syncing equipment to Reginn.");
            }

            var fabricateValue = string.Empty;
            if (fabricateObj != null)
            {
                fabricateValue = fabricateObj.Name;
            }

            if (string.IsNullOrEmpty(fabricateValue) || string.IsNullOrWhiteSpace(fabricateValue))
            {
                _logger.LogError($"Reginn: Failed to sync equipment. Fabricate is mandatory for syncing equipment to Reginn: {equipment.Id}");
                return equipment;
                // throw new Exception("Fabricate is mandatory for syncing equipment to Reginn.");
            }

            ReginnMachine_Machine_Result reginnMachine = null;
            if (equipment.ReginnId != null && equipment.ReginnId > 0)
            {
                reginnMachine = await GetMachine((int)equipment.ReginnId);
            }
            if (reginnMachine == null)
            {
                reginnMachine = await FindMachine(barcodeValue, serialNumber);
            }
            if (reginnMachine == null)
            {
                reginnMachine = await CreateMachineFromEquipment(equipment.Id, barcodeValue, serialNumber, modelValue, fabricateValue);
            }

            if (reginnMachine != null)
            {
                equipment.ReginnId = reginnMachine.Machine_Id;
                equipment.IntegrationErrorMessage = null;
                await _equipmentRepository.Update(equipment);

                //check if equipment has reports, and inspection exists and create it for status update
                var equipmenInspections = await _inspectionRepository.GetMultiple(x => x.EquipmentId != null && x.EquipmentId == equipment.Id);
                if (equipmenInspections != null && equipmenInspections.Any())
                {
                    var latestInspection = equipmenInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                    if (latestInspection != null)
                    {
                        var reginnInspectionObj = await _inspectionReginnRepository.GetSingle(x => x.InspectionId == latestInspection.Id);
                        if (reginnInspectionObj == null
                            || string.IsNullOrEmpty(reginnInspectionObj.ReginnInspectionId)
                            || string.IsNullOrEmpty(reginnInspectionObj.ReginnInspectionReportId))
                        {
                            //so it means the inspections is not synced yet, so sync it
                            var inspectionHistories = await _inspectionHistoryRepository.GetMultiple(x => x.Inspection_Id == latestInspection.Id);
                            if (inspectionHistories != null && inspectionHistories.Any())
                            {
                                var lastHistory = inspectionHistories.OrderByDescending(x => x.CreatedAt).Where(x => !string.IsNullOrEmpty(x.SharePointId) || !string.IsNullOrEmpty(x.AzurePath)).FirstOrDefault();
                                if (lastHistory != null)
                                {
                                    string filePath = null;
                                    if (!string.IsNullOrEmpty(lastHistory.SharePointId))
                                    {
                                        var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id > 0);
                                        if (sharePointSetting != null)
                                        {
                                            var sharePointAccessToken = await _secondarySharePointServices.GeSystemUser_SharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                                            filePath = await _secondarySharePointServices.DownloadFile(lastHistory.SharePointId, sharePointAccessToken, sharePointSetting);
                                        }

                                    }
                                    else if (!string.IsNullOrEmpty(lastHistory.AzurePath))
                                    {
                                        //need to implement for azure
                                        filePath = await _azureStorageServices.DownloadFileWithOptionalDownloadPath(lastHistory.AzurePath);
                                    }
                                    await CreateInspectionAndReport(tenantDomain, lastHistory.Id, latestInspection, filePath);
                                }
                            }
                        }
                    }
                }
            }

            return equipment;
        }

        private async Task<ReginnAuthVariableResponse> GetBearerToken()
        {
            var config = _reginnConfiguration;
            var reginnConfig = await _reginnConfigurationRepository.GetSingle(x => x.Id != 0);

            if (reginnConfig == null || config == null)
            {
                throw new Exception("Reginn config is missing...");
            }

            if (reginnConfig != null && string.IsNullOrEmpty(reginnConfig.ApiKey) || string.IsNullOrEmpty(reginnConfig.ApiSecret))
            {
                throw new Exception("Reginn key/secret is missing...");
            }

            string url = config.BaseUrl + "auth/session/get";
            string epoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
            string key = ComputeSha512Hash(reginnConfig.ApiKey + reginnConfig.ApiSecret + epoch);

            var body = new
            {
                apiSecret = reginnConfig.ApiSecret,
                epoch = epoch,
                key = key
            };

            var jsonBody = JsonConvert.SerializeObject(body);
            using var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

            HttpClient httpClient = new HttpClient();
            HttpResponseMessage response = await httpClient.PostAsync(url, content);
            var result1 = await response.Content.ReadAsStringAsync();
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadAsStringAsync();
                ReginnAuthRoot resultObj = JsonConvert.DeserializeObject<ReginnAuthRoot>(result);

                if (!string.IsNullOrEmpty(resultObj.Result.Result_Data.Access_Token))
                {
                    _accessToken = resultObj.Result.Result_Data.Access_Token;
                    _sessionId = resultObj.Session_Id;
                    _mreg = resultObj.Result.Result_Data.User_Data.Permission_Data.System_Contexts.Mreg;

                    var data = new ReginnAuthVariableResponse();
                    data.Access_Token = _accessToken;  
                    data.Session_Id = _sessionId;
                    data.Mreg = _mreg;
                    return data;
                }

                return null;
            }
            else
            {
                throw new Exception($"Reginn error: {response.StatusCode} : {await response.Content.ReadAsStringAsync()}");
            }
        }

        private async Task<ReginnResponse> MakeAPIRequest(string method, string url, object formData, bool addContext = false)
        {
            try
            {
                var config = _reginnConfiguration;
                var reginnConfig = await _reginnConfigurationRepository.GetSingle(x => x.Id != 0);

                if (reginnConfig == null || config == null)
                {
                    throw new Exception("Reginn config is missing...");
                }

                if (reginnConfig != null && string.IsNullOrEmpty(reginnConfig.ApiKey) || string.IsNullOrEmpty(reginnConfig.ApiSecret))
                {
                    throw new Exception("Reginn key/secret is missing...");
                }

                ReginnAuthVariableResponse tokens = await GetBearerToken();
                if (tokens == null)
                {
                    throw new Exception("Reginn sessionid/accesstoken is missing...");
                }

                var uri = new Uri(config.BaseUrl + url);
                string epoch = DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString();
                string key = ComputeSha512Hash(tokens.Access_Token + tokens.Session_Id + epoch);

                var body = new
                {
                    epoch = epoch,
                    key = key,
                    sessionId = tokens.Session_Id,
                    contexts = tokens.Mreg.ToArray()
                };
                Dictionary<string, object> merged = MergeObjects(formData, body);

                // Build JSON content once (may be null for GET/DELETE)
                StringContent content = null;
                var jsonData = JsonConvert.SerializeObject(merged);
                if (!string.IsNullOrEmpty(jsonData))
                {
                    content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                }

                // Use IHttpClientFactory when available, otherwise fall back to shared client.
                HttpClient httpClient = _httpClientFactory?.CreateClient() ?? _sharedHttpClient;

                // Per-request timeout using CancellationTokenSource.
                int timeoutSeconds = 30;

                using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(timeoutSeconds));
                using var request = method?.ToUpperInvariant() switch
                {
                    "GET" => new HttpRequestMessage(HttpMethod.Get, uri),
                    "POST" => new HttpRequestMessage(HttpMethod.Post, uri) { Content = content },
                    "PUT" => new HttpRequestMessage(HttpMethod.Put, uri) { Content = content },
                    "DELETE" => new HttpRequestMessage(HttpMethod.Delete, uri) { Content = content },
                    _ => new HttpRequestMessage(HttpMethod.Get, uri)
                };

                HttpResponseMessage response = await httpClient.SendAsync(request, cts.Token);
                var responseBody = await response.Content.ReadAsStringAsync();
                var responseObj = new ReginnResponse();
                responseObj.StatusCode = response.StatusCode;
                responseObj.IsSuccess = response.IsSuccessStatusCode;

                if (response.IsSuccessStatusCode)
                {
                    responseObj.Data = responseBody;
                }
                else
                {
                    responseObj.Data = GetErrorMessage(responseBody);
                }

                return responseObj;
            }
            catch (OperationCanceledException ex) when (!ex.CancellationToken.IsCancellationRequested)
            {
                // treat as timeout
                _logger?.LogInfo($"Reginn request timed out: {ex.Message}");
                return new ReginnResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.RequestTimeout,
                    Data = "Request timed out"
                };
            }
            catch (TaskCanceledException)
            {
                // also a timeout
                _logger?.LogInfo("Reginn request canceled (timeout).");
                return new ReginnResponse
                {
                    IsSuccess = false,
                    StatusCode = HttpStatusCode.RequestTimeout,
                    Data = "Request timed out"
                };
            }
            catch (WebException ex)
            {
                throw new Exception("Reginn error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }

        private static dynamic MergeObjects(object obj1, object obj2)
        {
            var data = new Dictionary<string, object>();

            if (obj1 != null)
            {
                var dict1 = obj1.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .ToDictionary(prop => prop.Name, prop => prop.GetValue(obj1));

                foreach (var kvp in dict1)
                {
                    data.Add(kvp.Key, kvp.Value);
                }
            }
            
            if (obj2 != null)
            {
                var dict2 = obj2.GetType()
                            .GetProperties(BindingFlags.Public | BindingFlags.Instance)
                            .ToDictionary(prop => prop.Name, prop => prop.GetValue(obj2));
                foreach (var kvp in dict2)
                {
                    data.Add(kvp.Key, kvp.Value);
                }
            }
            

            return data;
        }

        private static string ComputeSha512Hash(string rawData)
        {
            // Create a SHA512 instance
            using (SHA512 sha512Hash = SHA512.Create())
            {
                // Convert the input string to a byte array and compute the hash
                byte[] bytes = sha512Hash.ComputeHash(Encoding.UTF8.GetBytes(rawData));

                // Convert the byte array to a hexadecimal string
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }
        }

        private static string GetErrorMessage(string json)
        {
            try
            {
                using var document = JsonDocument.Parse(json);
                var root = document.RootElement;

                if (root.TryGetProperty("result", out JsonElement result) &&
                    result.TryGetProperty("result_state", out JsonElement state) &&
                    state.GetString() == "FAILED" &&
                    result.TryGetProperty("error_message", out JsonElement errorMessage))
                {
                    return errorMessage.GetString();
                }

                return "No error message found or result state is not FAILED.";
            }
            catch (Exception ex)
            {
                return $"Invalid JSON format: {ex.Message}, {json}";
            }
        }
    }
}
