﻿using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using System;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using System.Text;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Net;
using Avalia.Urdal.DAL.Models;
using System.Linq;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL;
using Microsoft.Extensions.Configuration;
using Azure.Core;
using System.IO;
using Spire.Doc.Interface;
using Avalia.Urdal.API.Helpers;
using AutoMapper;
using Avalia.Urdal.DTO.Projections;
using FuzzySharp;

namespace Avalia.Urdal.API.Services
{
    public class DigiQuipServices : IDigiQuipServices
    {
        private readonly IDigiQuipAppSettings _digiQuipAppSettings;
        private readonly IAdminDBRepository<DigiQuipConfig> _digiQuipAppRepository;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<Equipment> _equipmentRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<InspectionDigiQuip> _inspectionDigiQuipRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistoryRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepository;
        private readonly ISecondarySharePointGraphServices _secondarySharePointServices;
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly ILoggerManager _logger;
        private readonly IMapper _mapper;
        private readonly IConfiguration _configuration;
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly HttpClient _sharedHttpClient = new HttpClient();

        public DigiQuipServices(
            IConfiguration configuration,
            IDigiQuipAppSettings digiQuipAppSettings,
            IAdminDBRepository<DigiQuipConfig> digiQuipAppRepository,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<InspectionDigiQuip> inspectionDigiQuipRepository,
            IDBRepository<InspectionHistory> inspectionHistoryRepository,
            IDBRepository<SharePointSetting> sharePointSettingRepository,
            ISecondarySharePointGraphServices secondarySharePointServices,
            IAzureStorageServices azureStorageServices,
            ILoggerManager logger,
            IMapper mapper,
            IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _digiQuipAppSettings = digiQuipAppSettings;
            _digiQuipAppRepository = digiQuipAppRepository;
            _tenantsRepository = tenantsRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentRepository = equipmentRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _inspectionRepository = inspectionRepository;
            _usersRepository = usersRepository;
            _inspectionDigiQuipRepository = inspectionDigiQuipRepository;
            _inspectionHistoryRepository = inspectionHistoryRepository;
            _sharePointSettingRepository = sharePointSettingRepository;
            _secondarySharePointServices = secondarySharePointServices;
            _azureStorageServices = azureStorageServices;

            _logger = logger;
            _mapper = mapper;
            _httpClientFactory = httpClientFactory;
        }

        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public DigiQuipServices(
            IConfiguration configuration,
            IDigiQuipAppSettings digiQuipAppSettings,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            IMapper mapper,
            Tenant tenant,
            ISecondarySharePointGraphServices secondarySharePointGraphServices,
            IAzureStorageServices azureStorageServices)
        {
            _configuration = configuration;
            _digiQuipAppSettings = digiQuipAppSettings;
            _digiQuipAppRepository = new AdminDBRepository<DigiQuipConfig>(configuration);

            _tenantsRepository = new AdminDBRepository<Tenant>(configuration);

            _equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentRepository = new DBRepository<Equipment>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionRepository = new DBRepository<Inspection>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _usersRepository = new DBRepository<User>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionDigiQuipRepository = new DBRepository<InspectionDigiQuip>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _inspectionHistoryRepository = new DBRepository<InspectionHistory>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _secondarySharePointServices = secondarySharePointGraphServices;
            _azureStorageServices = azureStorageServices;
            _logger = logger;
            _mapper = mapper;
            _httpClientFactory = null; // fallback to shared client when constructed manually
        }

        public async Task<Equipment> SyncEquipment(string tenantDomain, Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj)
        {

            string barcodeValue = equipment.Barcode;

            if(string.IsNullOrEmpty(barcodeValue) || string.IsNullOrWhiteSpace(barcodeValue))
            {
                //if the barcode is empty, then don't sync the equipment to digiquip
                return equipment;
            }

            string serialNumber = equipment.Serial_Number;
            if (string.IsNullOrEmpty(serialNumber) || string.IsNullOrWhiteSpace(serialNumber))
            {
                throw new Exception("Serial number is mandatory for syncing equipment to DigiQuip.");
            }


            string modelValue = string.Empty;

            if (model != null)
            {
                modelValue = model.Name;
            }

            if (string.IsNullOrEmpty(modelValue) || string.IsNullOrWhiteSpace(modelValue))
            {
                throw new Exception("Model is mandatory for syncing equipment to DigiQuip.");
            }

            var fabricateValue = string.Empty;
            if (fabricateObj != null)
            {
                fabricateValue = fabricateObj.Name;
            }

            if (string.IsNullOrEmpty(fabricateValue) || string.IsNullOrWhiteSpace(fabricateValue))
            {
                throw new Exception("Fabricate is mandatory for syncing equipment to DigiQuip.");
            }

            string accessToken = await GetAccessToken();
            DigiQuipAssetWithIdentifiers digiQuipAssetObj = null;
            if (!string.IsNullOrEmpty(equipment.DigiQuipId))
            {
                digiQuipAssetObj = await GetAsset(accessToken, equipment.DigiQuipId);
                if(digiQuipAssetObj != null && digiQuipAssetObj.serial_number != serialNumber) 
                {
                    //Check if there exists any asset with same serial number
                    var existingAsset = await FindEquipment(accessToken, serialNumber, modelValue, fabricateValue);
                    if(existingAsset != null && !string.IsNullOrEmpty(existingAsset.id) && existingAsset.id != digiQuipAssetObj.id)
                    {
                        digiQuipAssetObj = existingAsset;
                        //Update the equipment with the existing asset id
                        equipment.DigiQuipId = existingAsset.id;
                        await _equipmentRepository.Update(equipment);
                    }
                    else
                    {
                        //if the serial number is different update it
                        var digiQuipUpdateObj = _mapper.Map<DigiQuipAsset>(digiQuipAssetObj);
                        await UpdateAsset(accessToken, equipment.DigiQuipId, digiQuipUpdateObj, serialNumber);
                    }
                }
            }
            else
            {
                digiQuipAssetObj = await FindOrCreateEquipment(accessToken, serialNumber, modelValue, fabricateValue);
            }
            if (digiQuipAssetObj != null)
            {
                equipment.DigiQuipId = digiQuipAssetObj.id;
                equipment.IntegrationErrorMessage = null;
                equipment.SensorId = "1";
                await _equipmentRepository.Update(equipment);

                if (!string.IsNullOrEmpty(barcodeValue) && !string.IsNullOrWhiteSpace(barcodeValue))
                {
                    string identityWithDomain = $"{tenantDomain}{equipment.Id.ToString()}";
                    bool shouldCreateDomainIdentifier = true;
                    bool shouldCreateBarcodeIdentifier = true;

                    //Check existing identifiers and only delete equipment.Id.ToString() matches
                    if (digiQuipAssetObj.identifiers != null && digiQuipAssetObj.identifiers.Count > 0)
                    {
                        foreach (var identifierObj in digiQuipAssetObj.identifiers)
                        {
                            // Check if barcodeValue identifier already exists - if so, don't create it
                            if (identifierObj.identity == barcodeValue)
                            {
                                shouldCreateBarcodeIdentifier = false;
                            }
                            
                            // Check if identityWithDomain identifier already exists - if so, don't create it
                            if (identifierObj.identity == identityWithDomain)
                            {
                                shouldCreateDomainIdentifier = false;
                            }

                            // Only delete identifiers that match equipment.Id.ToString()
                            if (identifierObj.identity == equipment.Id.ToString())
                            {
                                await DeleteIdentifier(accessToken, identifierObj.identity, identifierObj.source);
                            }
                        }
                    }
                    else
                    {
                        //check if there is an identifier with digitool's identity and source and delete it
                        try
                        {
                            await DeleteIdentifier(accessToken, identityWithDomain, _digiQuipAppSettings.Source);
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error while deleting identifier with digitool source: {equipment.Id}, {ex.Message}");
                        }
                        //check if identifier with barcodeValue exists, with same tenant url and delete it
                        try
                        {
                            //do this if only external_content.Url contains the current domain
                            string sourceOfDigiquip = Constants.DIGIQUIP_DIGIQUIP_QR;
                            var existingIdentifier = await GetIdentifier(accessToken, barcodeValue, sourceOfDigiquip);
                            if(existingIdentifier != null
                                    && existingIdentifier.identity == barcodeValue
                                    && existingIdentifier.source == sourceOfDigiquip
                                    && existingIdentifier.external_content != null
                                    && existingIdentifier.external_content.Url != null
                                    && existingIdentifier.external_content.Url.StartsWith($"{_configuration["PwaUrl"]}{tenantDomain}"))
                            {
                                await DeleteIdentifier(accessToken, barcodeValue, sourceOfDigiquip);
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError($"Error while deleting identifier with barcodeValue: {barcodeValue}, {ex.Message}");
                        }
                    }

                    //create identifiers only if they don't already exist
                    await CreateIdentifier(equipment.Id, digiQuipAssetObj.id, "asset", barcodeValue, equipment.QrCodeSource, tenantDomain, shouldCreateDomainIdentifier, shouldCreateBarcodeIdentifier);
                }

                //check if equipment has actions, and inspection exists and create it for status update
                var equipmenInspections = await _inspectionRepository.GetMultiple(x => x.EquipmentId != null && x.EquipmentId == equipment.Id);
                if (equipmenInspections != null && equipmenInspections.Any())
                {
                    var latestInspection = equipmenInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                    if (latestInspection != null)
                    {
                        var digiquipInspectionObj = await _inspectionDigiQuipRepository.GetSingle(x => x.InspectionId == latestInspection.Id);
                        if (digiquipInspectionObj == null
                            || string.IsNullOrEmpty(digiquipInspectionObj.DigiQuipId)
                            || string.IsNullOrEmpty(digiquipInspectionObj.DigiQuipActionDocumentId))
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
                                            filePath = await _secondarySharePointServices.DownloadFile(lastHistory.SharePointId, sharePointAccessToken, tenantDomain, sharePointSetting);
                                        }

                                    }
                                    else if (!string.IsNullOrEmpty(lastHistory.AzurePath))
                                    {
                                        //need to implement for azure
                                        filePath = await _azureStorageServices.DownloadFileWithOptionalDownloadPath(lastHistory.AzurePath);
                                    }
                                    await CreateActionAndActionDocument(tenantDomain, lastHistory.Id, latestInspection, filePath);
                                }
                            }
                        }
                    }
                }

                return equipment;
            }
            else
            {
                throw new Exception("No asset object was returned!");
            }
        }

        //Get all assets by serial number
        //ignore this function from code coverage
        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        public async Task<List<DigiQuipAssetWithAssetType>> FindAssetsBySerialNumber(string serialNumber, string fabricate, string model)
        {
            //check if serial number is null or empty
            if (string.IsNullOrEmpty(serialNumber))
            {
                throw new ArgumentException("Serial number cannot be null or empty.", nameof(serialNumber));
            }
            string accessToken = await GetAccessToken();
            string url = $"assets/find_all_by_serial_number?serial_number={serialNumber}";
            var response = await MakeAPIRequest("GET", accessToken, url);
            var assetList = JsonConvert.DeserializeObject<List<DigiQuipAssetWithAssetType>>(response);

            //if assetList is not empty, check if records are matching with same serial_number, and same fabricate and partial model
            if (assetList != null && assetList.Any())
            {
                assetList = assetList.Where(x => x.serial_number != null && x.serial_number.ToLower().Trim() == serialNumber.ToLower().Trim() && x.asset_type != null &&
                                                  (string.IsNullOrEmpty(fabricate) || x.asset_type.brand.ToLower().Trim() == fabricate.ToLower().Trim()) &&
                                                  (string.IsNullOrEmpty(model) || x.asset_type.model.ToLower().Trim() == model.ToLower().Trim()
                                                            || Fuzz.Ratio(x.asset_type.model, model) > 70)).ToList();
            }

            return assetList;
        }

        private async Task<DigiQuipIdentifierWithExternalContent> GetIdentifier(string accessToken, string identityValue, string qrCodeSource)
        {
            try
            {
                string url = $"identifiers/{identityValue}?source={qrCodeSource}";
                var response = await MakeAPIRequest("GET", accessToken, url);
                var identifierObj = JsonConvert.DeserializeObject<DigiQuipIdentifierWithExternalContent>(response);
                return identifierObj;
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while getting identifier: {identityValue}, {ex.Message}");
                return null;
            }
        }

        public async Task<DigiQuipIdentifierWithExternalContentAndAsset> GetIdentifier(string identityValue, string qrCodeSource)
        {
            DigiQuipIdentifierWithExternalContentAndAsset result = null;
            try
            {
                string accessToken = await GetAccessToken();
                var identifier = await GetIdentifier(accessToken, identityValue, qrCodeSource);
                if (identifier != null)
                {
                    var asset = await GetAsset(accessToken, identifier.foreign_id);
                    if (asset != null)
                    {
                        result = new DigiQuipIdentifierWithExternalContentAndAsset();
                        result.asset = asset;
                        result.external_content = identifier.external_content;
                        result.foreign_id = identifier.foreign_id;
                        result.identity = identifier.identity;
                        result.source = identifier.source;
                        result.type = identifier.type;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error while getting identifier: {identityValue}, {ex.Message}");
                return null;
            }
            
            return result;
        }

        public async Task<DigiQuipAssetWithIdentifiers> FindOrCreateEquipment(string accessToken, string serialNumber, string model, string fabricate)
        {
            var existingAssets = await FindAssetsBySerialNumber(serialNumber, fabricate, model);
            if (existingAssets != null && existingAssets.Any())
            {
                if (existingAssets.Count == 1)
                {
                    //if there are existing assets, return the first one
                    var asset_id = existingAssets.FirstOrDefault().id;
                    return await GetAsset(accessToken, asset_id);
                }
                else
                {
                    //if there are multiple assets, throw an exception
                    throw new Exception($"Multiple assets found with serial number {serialNumber}, fabricate {fabricate} and model {model}. Please fix this manually from UI.");
                }
            }
            DigiQuipAssetFindOrCreate findOrCreateModel = new DigiQuipAssetFindOrCreate();
            findOrCreateModel.serial_number = serialNumber.Trim();
            findOrCreateModel.model = model;
            findOrCreateModel.brand = fabricate;
            string url = $"assets/find?create=true";
            var response = await MakeAPIRequest("POST", accessToken, url, findOrCreateModel);
            var newAssetObj = JsonConvert.DeserializeObject<DigiQuipAssetWithIdentifiers>(response);
            return newAssetObj;
        }

        public async Task<DigiQuipAssetWithIdentifiers> FindEquipment(string accessToken, string serialNumber, string model, string fabricate)
        {
            try
            {
                DigiQuipFindAsset findOrCreateModel = new DigiQuipFindAsset();
                findOrCreateModel.serial_number = serialNumber;
                string url = $"assets/find";
                var response = await MakeAPIRequest("POST", accessToken, url, findOrCreateModel);
                var newAssetObj = JsonConvert.DeserializeObject<DigiQuipAssetWithIdentifiers>(response);
                return newAssetObj;
            }
            catch
            {
                return null;
            }
        }

        public async Task<DigiQuipAssetWithIdentifiers> GetAsset(string accessToken, string assetId)
        {
            string url = $"assets/{assetId}";
            var response = await MakeAPIRequest("GET", accessToken, url);
            var assetObj = JsonConvert.DeserializeObject<DigiQuipAssetWithIdentifiers>(response);
            return assetObj;
        }

        public async Task<DigiQuipAssetWithIdentifiers> GetAsset(string assetId)
        {
            string url = $"assets/{assetId}";
            var accessToken = await GetAccessToken();
            var response = await MakeAPIRequest("GET", accessToken, url);
            var assetObj = JsonConvert.DeserializeObject<DigiQuipAssetWithIdentifiers>(response);
            return assetObj;
        }

        public async Task UpdateAsset(string accessToken, string assetId, DigiQuipAsset digiQuipAsset, string serialNumber)
        {
            string url = $"assets/{assetId}";
            digiQuipAsset.serial_number = serialNumber;
            //Update the asset
            var updatedResponse = await MakeAPIRequest("PUT", accessToken, url, digiQuipAsset);
        }

        public async Task CreateIdentifier(int equipmentId, string foreingId, string type, string identityValue, string qrCodeSource, string tenantDomain, bool createDomainIdentifier = true, bool createBarcodeIdentifier = true)
        {
            //as #25701 mentioned here, we need to always create two identifiers if the qrCodeSource is digiquip
            if (createDomainIdentifier)
            {
                //Create first identity with equipment id and source as "digitool"
                DigiQuipIdentifierWithExternalContent identifier = new DigiQuipIdentifierWithExternalContent();
                identifier.source = _digiQuipAppSettings.Source;//soure will always be set as digitool in first
                identifier.foreign_id = foreingId;
                identifier.type = type;
                identifier.identity = $"{tenantDomain}{equipmentId.ToString()}";//for first identifier
                identifier.external_content = new DigiQuipIdentifierExternalContent { Url = $"{_configuration["PwaUrl"]}{tenantDomain}/equipment/{identityValue}", Source = _digiQuipAppSettings.Source };
                string url = $"identifiers/";
                string accessToken = await GetAccessToken();
                var response = await MakeAPIRequest("POST", accessToken, url, identifier);
            }
            
            if (createBarcodeIdentifier)
            {
                //Create 2nd identity with equipment id, if the qrsource is digiquip
                if (string.IsNullOrEmpty(qrCodeSource))
                {
                    qrCodeSource = _digiQuipAppSettings.Source;
                }
                if (qrCodeSource.StartsWith("https"))
                {
                    if (Uri.TryCreate(qrCodeSource, UriKind.Absolute, out Uri uri) && uri.Host == Constants.DIGIQUIP_DIGIQUIP_HOST)
                    {
                        qrCodeSource = Constants.DIGIQUIP_DIGIQUIP_QR;
                    }
                }

                if(identityValue.Length == 7)
                {
                    //21.03.2025 - according to Vitali, if the barcode length is 7, we can consider it as digiquip_qr as source
                    qrCodeSource = Constants.DIGIQUIP_DIGIQUIP_QR;
                }

                if (qrCodeSource == Constants.DIGIQUIP_DIGIQUIP_QR)
                {
                    DigiQuipIdentifierWithExternalContent identifier = new DigiQuipIdentifierWithExternalContent();
                    identifier.source = qrCodeSource;
                    identifier.foreign_id = foreingId;
                    identifier.type = type;
                    identifier.identity = identityValue;
                    identifier.external_content = new DigiQuipIdentifierExternalContent { Url = $"{_configuration["PwaUrl"]}{tenantDomain}/equipment/{identityValue}", Source = _digiQuipAppSettings.Source };
                    string url = $"identifiers/";
                    string accessToken = await GetAccessToken();
                    var response = await MakeAPIRequest("POST", accessToken, url, identifier);
                }
            }

        }

        public async Task DeleteIdentifier(string accessToken, string identityValue, string qrCodeSource)
        {
            string url = $"identifiers/{identityValue}?source={qrCodeSource}";
            var response = await MakeAPIRequest("DELETE", accessToken, url, null);
        }

        public async Task<T> GetEntity<T>(string url)
        {
            string accessToken = await GetAccessToken();
            var response = await MakeAPIRequest("GET", accessToken, url);
            var responseObj = JsonConvert.DeserializeObject<T>(response);
            return responseObj;
        }

        public async Task<DigiQuipAssetType> CreateAssetType(string model, string fabricate)
        {
            DigiQuipAssetType assetType = new DigiQuipAssetType();
            assetType.model = model;
            assetType.brand = fabricate;
            string url = $"asset_types";
            string accessToken = await GetAccessToken();
            var response = await MakeAPIRequest("POST", accessToken, url, assetType);
            var newAssetObj = JsonConvert.DeserializeObject<DigiQuipAssetType>(response);
            return newAssetObj;
        }

        public async Task<DigiQuipAssetType> GetAssetTypeByBrandAndModel(string model, string fabricate)
        {
            string url = $"asset_types/by_brand_model_version?brand={fabricate}&model={model}&latest=true";
            string accessToken = await GetAccessToken();
            try
            {
                var response = await MakeAPIRequest("GET", accessToken, url);
                if (!string.IsNullOrEmpty(response))
                {
                    var assetType = JsonConvert.DeserializeObject<DigiQuipAssetType>(response);
                    if (!string.IsNullOrEmpty(assetType.id))
                    {
                        return assetType;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("GetAssetType() : " + ex.ToString());
            }
            return null;
        }

        public async Task<Inspection> CreateActionAndActionDocument(string domain, int inspectionHistoryId, Inspection inspection, string filePath)
        {
            if (inspection.isFinalized != null && inspection.isFinalized == true)
            {
                var tenant = await _tenantsRepository.GetSingle(x => x.Domain == domain);
                if (tenant == null)
                {
                    throw new Exception("Tenant is not found!");
                }

                string accessToken = await GetAccessToken();

                //sync organization
                if (string.IsNullOrEmpty(tenant.DigiQuipId))
                {
                    if (string.IsNullOrEmpty(tenant.OrganizationNumber))
                    {
                        throw new Exception("Org number is missing on tenant setting!");
                    }

                    string countryName = "NO";
                    var digiQuipOrg = await FindOrganization(accessToken, tenant.OrganizationNumber, countryName);
                    if (digiQuipOrg == null)
                    {
                        //create org
                        digiQuipOrg = await CreateOrganization(accessToken, tenant.Name, tenant.OrganizationNumber, countryName);
                    }
                    tenant.DigiQuipId = digiQuipOrg.id;
                    await _tenantsRepository.Update(tenant);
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

                //create action
                var equipment = await _equipmentRepository.GetById(inspection.EquipmentId ?? 0);
                if (equipment == null)
                {
                    throw new Exception("Respective equipment is not found!");
                }

                if (string.IsNullOrEmpty(equipment.DigiQuipId))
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

                if (!string.IsNullOrEmpty(equipment.DigiQuipId))
                {
                    var inspectionDigiQuip = await _inspectionDigiQuipRepository.GetSingle(x => x.InspectionId == inspection.Id);
                    if (inspectionDigiQuip == null)
                    {
                        inspectionDigiQuip = new InspectionDigiQuip();
                        inspectionDigiQuip.InspectionId = inspection.Id;
                        inspectionDigiQuip = await _inspectionDigiQuipRepository.Add(inspectionDigiQuip);
                    }

                    //Create or Update Action
                    var actionModel = await CreateOrUpdateAction(accessToken, domain, performedByName, tenant.DigiQuipId, tenant.Name, equipment.DigiQuipId, inspectionDigiQuip.DigiQuipId, inspection);
                    inspectionDigiQuip.DigiQuipId = actionModel.id;
                    await _inspectionDigiQuipRepository.Update(inspectionDigiQuip);

                    if (!string.IsNullOrEmpty(filePath))
                    {
                        //create action document
                        if (string.IsNullOrEmpty(inspectionDigiQuip.DigiQuipActionDocumentId))
                        {
                            var actionDoc = await CreateActionDocument(accessToken, domain, inspectionHistoryId, inspection.ControlNumber, filePath, inspectionDigiQuip.DigiQuipId);

                            inspectionDigiQuip.DigiQuipActionDocumentId = actionDoc.id;
                            await _inspectionDigiQuipRepository.Update(inspectionDigiQuip);
                        }
                        else
                        {
                            //Update the action document
                            await UpdateActionDocument(accessToken, domain, inspectionHistoryId, inspection.ControlNumber, filePath, inspectionDigiQuip.DigiQuipId, inspectionDigiQuip.DigiQuipActionDocumentId);
                        }
                    }
                }
            }
            return inspection;
        }

        private async Task<DigiQuipOrganization> FindOrganization(string accessToken, string orgNumber, string country)
        {
            string url = $"organizations/find";
            try
            {
                var response = await MakeAPIRequest("POST", accessToken, url, new { registration_number = orgNumber, country = country });
                if (!string.IsNullOrEmpty(response))
                {
                    var orgObj = JsonConvert.DeserializeObject<DigiQuipOrganization>(response);
                    if (!string.IsNullOrEmpty(orgObj.id))
                    {
                        return orgObj;
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError("FindOrganization() : " + ex.ToString());
            }
            return null;
        }

        private async Task<DigiQuipOrganization> CreateOrganization(string accessToken, string name, string orgNumber, string country)
        {
            string url = $"organizations/";
            var org = new
            {
                country = country,
                organization_type = "private",
                registration_number = orgNumber,
                name = name,
            };
            var response = await MakeAPIRequest("POST", accessToken, url, org);
            var orgObj = JsonConvert.DeserializeObject<DigiQuipOrganization>(response);
            return orgObj;
        }

        private async Task<DigiQuipPerson> FindOrCreatePerson(string accessToken, string firstName, string lastName, DateTime? dateOfBirth)
        {
            string url = $"people/find?create=true";
            DigiQuipPerson person = new DigiQuipPerson()
            {
                first_name = firstName,
                last_name = lastName
            };

            if (dateOfBirth == null)
            {
                throw new Exception("Date of birth of user is mandatory!");
            }
            if (dateOfBirth != null)
            {
                person.date_of_birth = dateOfBirth.Value.ToString("yyyy-MM-dd");
            }
            var response = await MakeAPIRequest("POST", accessToken, url, person);
            var orgObj = JsonConvert.DeserializeObject<DigiQuipPerson>(response);
            return orgObj;
        }

        private async Task<DigiQuipPerson> LinkPersonToOrganization(string accessToken, string personId, string organizationId)
        {
            string url = $"people/{personId}/organizations/{organizationId}?relation_type=employee";
            var response = await MakeAPIRequest("POST", accessToken, url);
            var orgObj = JsonConvert.DeserializeObject<DigiQuipPerson>(response);
            return orgObj;
        }

        private async Task<DigiQuipAction> CreateOrUpdateAction(string accessToken, string tenantDomain, string performedByPersonName, string orgId, string orgName, string assetId, string actionId, Inspection inspection)
        {
            if (inspection.isFinalized != null && inspection.isFinalized == true)
            {

                DigiQuipActionCreateModel digiQuipAction = new DigiQuipActionCreateModel();
                digiQuipAction.asset_id = assetId;

                digiQuipAction.organization_id = orgId;
                digiQuipAction.performed_by_organization = orgName;

                digiQuipAction.performed_by_person = performedByPersonName;

                if (inspection.Date != null)
                {
                    digiQuipAction.performed_at = inspection.Date.Value.ToString("yyyy-MM-dd");
                }
                digiQuipAction.reference = inspection.ControlNumber;

                digiQuipAction.action_type = "expert_control";
                digiQuipAction.action_subtype = "yearly_inspection";
                digiQuipAction.status = inspection.Status;

                digiQuipAction.status_ok = true;
                digiQuipAction.status_finalized = true;
                digiQuipAction.status_use_ok = true;

                if (inspection.Status == Constants.INSPECTION_STATUS_NOT_APPROVED)
                {
                    digiQuipAction.status_use_ok = false;
                    digiQuipAction.status_ok = false;
                }

                if (inspection.NextInspection != null)
                {
                    digiQuipAction.status_valid_through = inspection.NextInspection.Value.ToString("yyyy-MM-dd");
                }

                digiQuipAction.source_system = _digiQuipAppSettings.Source;

                digiQuipAction.source_reference = $"{tenantDomain}_{inspection.ControlNumber}";

                digiQuipAction.data = null;
                digiQuipAction.meta_data = null;

                string method = "POST";
                string url = $"actions/";
                object payloadModel = digiQuipAction;
                if (!string.IsNullOrEmpty(actionId))
                {
                    method = "PUT";
                    url = $"actions/{actionId}";
                    DigiQuipAction updateModel = _mapper.Map<DigiQuipAction>(digiQuipAction);
                    updateModel.id = actionId;
                    payloadModel = updateModel;
                }

                var response = await MakeAPIRequest(method, accessToken, url, payloadModel);
                var actionResult = JsonConvert.DeserializeObject<DigiQuipAction>(response);
                return actionResult;
            }
            return null;
        }

        private async Task<DigiQuipActionDocument> CreateActionDocument(string accessToken, string tenantDomain, int inspectionHistoryId, string inspectionControlNumber, string filePath, string actionId)
        {

            var docModel = await CreateDocument(accessToken, filePath);

            //create Action document
            DigiQuipActionDocumentCreateModel actionDocModel = new DigiQuipActionDocumentCreateModel()
            {
                action_id = actionId,
                document_id = docModel.id,
                source_system = _digiQuipAppSettings.Source,
                source_reference = $"{tenantDomain}_{inspectionControlNumber}_{inspectionHistoryId}"
            };

            string url = $"actions/{actionId}/action_documents";
            var actionDocReponse = await MakeAPIRequest("POST", accessToken, url, actionDocModel);
            var actionDocResponseModel = JsonConvert.DeserializeObject<DigiQuipActionDocument>(actionDocReponse);
            return actionDocResponseModel;
        }

        private async Task<DigiQuipDocument> CreateDocument(string accessToken, string filePath)
        {

            string url = "documents/";

            //first create the document
            List<KeyValuePair<string, string>> parameters = new List<KeyValuePair<string, string>>();
            parameters.Add(new KeyValuePair<string, string>("document_type", "expert_control_report"));

            var response = await UploadFileWithParams(url, accessToken, filePath, parameters);

            var docModel = JsonConvert.DeserializeObject<DigiQuipDocument>(response);
            return docModel;
        }

        private async Task UpdateActionDocument(string accessToken, string tenantDomain, int inspectionHistoryId, string inspectionControlNumber, string filePath, string actionId, string actionDocumentId)
        {
            var docModel = await CreateDocument(accessToken, filePath);

            //create Action document
            DigiQuipActionDocumentCreateModel actionDocModel = new DigiQuipActionDocumentCreateModel()
            {
                action_id = actionId,
                document_id = docModel.id,
                source_system = _digiQuipAppSettings.Source,
                source_reference = $"{tenantDomain}_{inspectionControlNumber}_{inspectionHistoryId}"
            };

            string url = $"actions/{actionId}/action_documents/{actionDocumentId}";
            var actionDocReponse = await MakeAPIRequest("PUT", accessToken, url, actionDocModel);
        }

        private async Task<string> UploadFileWithParams(string url, string accessToken, string filePath, List<KeyValuePair<string, string>> parameters)
        {
            var client = _httpClientFactory?.CreateClient("DigiQuip") ?? _sharedHttpClient;
            using (var content = new MultipartFormDataContent())
            {
                // Add file content (streaming to avoid large byte[] allocation)
                var fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read, FileShare.Read, 128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan);
                var fileContent = new StreamContent(fileStream);
                fileContent.Headers.ContentType = MediaTypeHeaderValue.Parse("application/octet-stream");
                try { fileContent.Headers.ContentLength = fileStream.Length; } catch { }
                content.Add(fileContent, "file", Path.GetFileName(filePath));

                foreach (var param in parameters)
                {
                    content.Add(new StringContent(param.Value), param.Key);
                }

                var uri = new Uri($"{_digiQuipAppSettings.ApiBaseUrl}" + url);
                using var request = new HttpRequestMessage(HttpMethod.Post, uri)
                {
                    Content = content
                };
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                using var response = await client.SendAsync(request).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                }
                throw new Exception($"Failed to upload file: {response.StatusCode} - {await response.Content.ReadAsStringAsync().ConfigureAwait(false)}");
            }
        }

        //ignore this function from code coverage
        [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
        protected virtual async Task<string> GetAccessToken()
        {
            var digiQuipConfig = await _digiQuipAppRepository.GetSingle(x => x.Id != 0);
            if (digiQuipConfig == null || string.IsNullOrEmpty(digiQuipConfig.AppId))
            {
                throw new Exception("DigiQuip configuration is missing!");
            }
            if (digiQuipConfig.AccessTokenExpiresAt > DateTime.Now && !string.IsNullOrEmpty(digiQuipConfig.AccessToken))
            {
                return digiQuipConfig.AccessToken;
            }

            string tokenEndpoint = _digiQuipAppSettings.LogToTokenEndpoint;
            string applicationId = digiQuipConfig.AppId;
            string applicationSecret = digiQuipConfig.AppSecret;
            var client = _httpClientFactory?.CreateClient("DigiQuip") ?? _sharedHttpClient;
            // Construct the Basic Authorization header
            string basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{applicationId}:{applicationSecret}"));

            // Create the request body
            var requestBody = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("grant_type", "client_credentials"),
                new KeyValuePair<string, string>("resource", _digiQuipAppSettings.Resource),
                new KeyValuePair<string, string>("scope", _digiQuipAppSettings.Scope)
            });

            using var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
            {
                Content = requestBody,
            };
            request.Headers.Add("Authorization", $"Basic {basicAuth}");

            using var response = await client.SendAsync(request).ConfigureAwait(false);
            if (response.IsSuccessStatusCode)
            {
                var responseStr = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                var responseModel = JsonConvert.DeserializeObject<DigiQuipAuthResponse>(responseStr);
                digiQuipConfig.AccessToken = responseModel.access_token;
                digiQuipConfig.AccessTokenExpiresAt = DateTime.Now.AddSeconds(responseModel.expires_in).AddMinutes(-5);//adding -5 mins for safety
                await _digiQuipAppRepository.Update(digiQuipConfig);
                return responseModel.access_token;
            }
            throw new Exception($"Failed to fetch access token: {response.StatusCode} - {await response.Content.ReadAsStringAsync().ConfigureAwait(false)}");
        }

        public virtual async Task<string> MakeAPIRequest(string method, string accessToken, string url, object formData = null)
        {
            try
            {
                var client = _httpClientFactory?.CreateClient("DigiQuip") ?? _sharedHttpClient;
                var uri = new Uri($"{_digiQuipAppSettings.ApiBaseUrl}" + url);

                using var request = new HttpRequestMessage(new HttpMethod(method), uri);
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

                if (formData != null && (method == "POST" || method == "PUT"))
                {
                    var jsonData = JsonConvert.SerializeObject(formData);
                    request.Content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                }

                using var response = await client.SendAsync(request).ConfigureAwait(false);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync().ConfigureAwait(false);
                }
                throw new Exception($"DigiQuip error : {response.StatusCode} - {await response.Content.ReadAsStringAsync().ConfigureAwait(false)}");
            }
            catch (WebException ex)
            {
                throw new Exception("DigiQuip error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}