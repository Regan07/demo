using Avalia.Urdal.API.Services.Interfaces;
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

namespace Avalia.Urdal.API.Services
{
    public class DigiQuipServices : IDigiQuipServices
    {
        private readonly IDigiQuipAppSettings _digiQuipAppSettings;
        private readonly IAdminDBRepository<DigiQuipConfig> _digiQuipAppRepository;
        private readonly IDBRepository<EquipmentModel> _equipmentModelRepository;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly ILoggerManager _logger;
        public DigiQuipServices(IDigiQuipAppSettings digiQuipAppSettings,
            IAdminDBRepository<DigiQuipConfig> digiQuipAppRepository,
            IDBRepository<EquipmentModel> equipmentModelRepository,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            ILoggerManager logger)
        {
            _digiQuipAppSettings = digiQuipAppSettings;
            _digiQuipAppRepository = digiQuipAppRepository;
            _equipmentModelRepository = equipmentModelRepository;
            _equipmentFabricateRepository = equipmentFabricateRepository;

            _logger = logger;
        }

        public DigiQuipServices(
            IConfiguration configuration,
            IDigiQuipAppSettings digiQuipAppSettings,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            Tenant tenant)
        {
            _digiQuipAppSettings = digiQuipAppSettings;
            _digiQuipAppRepository = new AdminDBRepository<DigiQuipConfig>(configuration);

            _equipmentModelRepository = new DBRepository<EquipmentModel>(configuration, backgroundActionsManager, connectionStringProvider, tenant);
            _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(configuration, backgroundActionsManager, connectionStringProvider, tenant);

            _logger = logger;
        }

        public async Task SyncEquipment(Equipment equipment, EquipmentModel model, EquipmentFabricate fabricateObj)
        {
            string serialNumber = equipment.Serial_Number;
            if (string.IsNullOrEmpty(serialNumber) || string.IsNullOrWhiteSpace(serialNumber))
            {
                throw new Exception("Serial number is mandatory for syncing equipment to DigiQuip.");
            }

            string barcodeValue = equipment.Barcode;
            if (string.IsNullOrEmpty(barcodeValue) || string.IsNullOrWhiteSpace(barcodeValue))
            {
                throw new Exception("Barcode is mandatory for syncing equipment to DigiQuip.");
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

            var digiQuipAssetObj = await FindOrCreateEquipment(serialNumber, modelValue, fabricateValue);
            if (digiQuipAssetObj != null)
            {
                bool identifierFound = false;
                if (digiQuipAssetObj.identifiers != null && digiQuipAssetObj.identifiers.Any(x => x.identity == barcodeValue))
                {
                    identifierFound = true;
                }

                if (!identifierFound)
                {
                    //create identifier
                    await CreateIdentifier(digiQuipAssetObj.id, "asset", barcodeValue);
                }
            }
            else
            {
                throw new Exception("No asset object was returned!");
            }
        }

        public async Task<DigiQuipAsset> FindOrCreateEquipment(string serialNumber, string model, string fabricate)
        {
            DigiQuipAssetFindOrCreate findOrCreateModel = new DigiQuipAssetFindOrCreate();
            findOrCreateModel.serial_number = serialNumber;
            findOrCreateModel.model = model;
            findOrCreateModel.brand = fabricate;
            string url = $"assets/find?create=true";
            string accessToken = await GetAccessToken();
            var response = await MakeAPIRequest("POST", accessToken, url, findOrCreateModel);
            var newAssetObj = JsonConvert.DeserializeObject<DigiQuipAsset>(response);
            return newAssetObj;
        }

        public async Task CreateIdentifier(string foreingId, string type, string identityValue)
        {
            DigiQuipIdentifier identifier = new DigiQuipIdentifier();
            identifier.source = _digiQuipAppSettings.Source;
            identifier.foreign_id = foreingId;
            identifier.type = type;
            identifier.identity = identityValue;
            string url = $"identifiers/";
            string accessToken = await GetAccessToken();
            var response = await MakeAPIRequest("POST", accessToken, url, identifier);
           // var newAssetObj = JsonConvert.DeserializeObject<DigiQuipAsset>(response);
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

        private async Task<string> GetAccessToken()
        {
            var digiQuipConfig = await _digiQuipAppRepository.GetSingle(x => x.Id != 0);
            if (digiQuipConfig == null || string.IsNullOrEmpty(digiQuipConfig.AppId))
            {
                throw new Exception("DigiQuip configuration is missing!");
            }
            if(digiQuipConfig.AccessTokenExpiresAt > DateTime.Now && !string.IsNullOrEmpty(digiQuipConfig.AccessToken))
            {
                return digiQuipConfig.AccessToken;
            }

            string tokenEndpoint = _digiQuipAppSettings.LogToTokenEndpoint;
            string applicationId = digiQuipConfig.AppId;
            string applicationSecret = digiQuipConfig.AppSecret;

            using (var httpClient = new HttpClient())
            {
                // Construct the Basic Authorization header
                string basicAuth = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{applicationId}:{applicationSecret}"));

                // Create the request body
                var requestBody = new FormUrlEncodedContent(new[]
                {
                    new KeyValuePair<string, string>("grant_type", "client_credentials"),
                    new KeyValuePair<string, string>("resource", _digiQuipAppSettings.Resource),
                    new KeyValuePair<string, string>("scope", _digiQuipAppSettings.Scope)
                });

                // Add headers and send the POST request
                var request = new HttpRequestMessage(HttpMethod.Post, tokenEndpoint)
                {
                    Content = requestBody,
                };
                request.Headers.Add("Authorization", $"Basic {basicAuth}");

                var response = await httpClient.SendAsync(request);

                if (response.IsSuccessStatusCode)
                {
                    var responseStr = await response.Content.ReadAsStringAsync();
                    var responseModel = JsonConvert.DeserializeObject<DigiQuipAuthResponse>(responseStr);
                    digiQuipConfig.AccessToken = responseModel.access_token;
                    digiQuipConfig.AccessTokenExpiresAt = DateTime.Now.AddSeconds(responseModel.expires_in).AddMinutes(-5);//adding -5 mins for safety
                    await _digiQuipAppRepository.Update(digiQuipConfig);

                    return responseModel.access_token;
                }
                else
                {
                    throw new Exception($"Failed to fetch access token: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
        }

        private async Task<string> MakeAPIRequest(string method, string accessToken, string url, object formData = null)
        {
            try
            {

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{accessToken}");

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri($"{_digiQuipAppSettings.ApiBaseUrl}" + url);

                var jsonData = JsonConvert.SerializeObject(formData);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");

                switch (method)
                {
                    case "GET":
                        response = await httpClient.GetAsync(uri);
                        break;
                    case "POST":
                        response = await httpClient.PostAsync(uri, content);
                        break;
                    case "PUT":
                        response = await httpClient.PutAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new Exception($"Failed to fetch access token: {response.StatusCode} - {await response.Content.ReadAsStringAsync()}");
                }
            }
            catch (WebException ex)
            {
                throw new Exception("DigiQuip error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }
        }
    }
}
