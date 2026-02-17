using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.API.Helpers;

namespace Avalia.Urdal.API.Services
{
    public class BoligmappaServices : IBoligmappaServices
    {
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly ILoggerManager _loggerManager;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IBoligmappaAPIConfiguration _boligmappaAPIConfiguration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBRepository<BoligmappaConfiguration> _boligmappaConfigRepository;
        private readonly int _fetchRecordsCount = 10000;
        public BoligmappaServices(
            IAuthServices authServices,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            ILoggerManager loggerManager,
            IDBBackgroundActionsManager backgroundActionsManager,
            IBoligmappaAPIConfiguration boligmappaAPIConfiguration,
            IDBRepository<BoligmappaConfiguration> boligmappaConfigRepository)
        {
            _authServices = authServices;
            _configuration = configuration;
            _loggerManager = loggerManager;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _boligmappaAPIConfiguration = boligmappaAPIConfiguration;
            _boligmappaConfigRepository = boligmappaConfigRepository;
        }

        // test environment link
        // https://testbedrift.boligmappa.no/Account/LogOn

        // Documentation link
        // https://boligmappa.stoplight.io/docs/proff-api/44bc01dcfdf34-get-all-plants

        // https://boligmappa.stoplight.io/docs/professional-apis/024df6b0fbe78-post-create-plant

        private async Task<BoligmappaConfiguration> getBoligmappaConfiguration()
        {
            var config = await _boligmappaConfigRepository.GetSingle(x => x.Id != 0);

            if (config == null || string.IsNullOrEmpty(config.Username) || string.IsNullOrEmpty(config.Password))
            {
                throw new Exception("Boligmappa Configuration not found");
            }

            if (string.IsNullOrEmpty(config.AccessToken) || config.ExpiresIn == null || config.ExpiresIn < DateTime.Now)
            {
                var boligmappaTokenServices = new BoligmappaTokenServices(_boligmappaAPIConfiguration, _configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager);
                var tokenResponse = await boligmappaTokenServices.GetNewTokenUsingCredentials(config);

                config = boligmappaTokenServices.MapTokenToConfigurationModel(tokenResponse, config);

                config = await _boligmappaConfigRepository.Update(config);
            }

            return config;
        }


        public async Task<BoligmappaConfiguration> SaveTokensUsingCredentials(BoligmappaConfiguration model)
        {

            var boligmappaTokenServices = new BoligmappaTokenServices(_boligmappaAPIConfiguration, _configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager);
            var tokenResponse = await boligmappaTokenServices.GetNewTokenUsingCredentials(model);

            model = boligmappaTokenServices.MapTokenToConfigurationModel(tokenResponse, model);

            return model;
        }

        //public async Task<BoligmappaConfiguration> GetAccessTokenFromCode(BoligmappaConfiguration model, string code)
        //{

        //    var boligmappaTokenServices = new BoligmappaTokenServices(_boligmappaAPIConfiguration, _configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager);
        //    var tokenResponse = await boligmappaTokenServices.GetAccessTokenFromCode(model, code);

        //    model = boligmappaTokenServices.MapTokenToConfigurationModel(tokenResponse, model);

        //    return model;
        //}

        //public async Task<BoligmappaConfiguration> GetAccessTokenFromRefreshToken(BoligmappaConfiguration model)
        //{
        //    if (model.ExpiresIn < DateTime.Now)
        //    {
        //        var boligmappaTokenServices = new BoligmappaTokenServices(_boligmappaAPIConfiguration, _configuration, _connectionStringProvider, _backgroundActionsManager, _loggerManager);
        //        var tokenResponse = await boligmappaTokenServices.GetNewTokenUsingCredentials(model);

        //        model = boligmappaTokenServices.MapTokenToConfigurationModel(tokenResponse, model);

        //        model = await _boligmappaConfigRepository.Update(model);
        //    }
        //    return model;
        //}

        public async Task<List<BoligmappaPlant>> GetPlants()
        {
            var result = new List<BoligmappaPlant>();
            var response = await MakeAPIRequest("GET", $"plants?pageSize={_fetchRecordsCount}", null);
            if (!string.IsNullOrEmpty(response))
            {
                // Get the response content
                var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaPlant>>>(response);
                if (boligmappaResponse != null && boligmappaResponse.response != null)
                {
                    result = boligmappaResponse.response;
                }
            }

            return result;
        }

        public async Task<List<BoligmappaChapterTag>> GetChapterTags()
        {
            var result = new List<BoligmappaChapterTag>();
            var response = await MakeAPIRequest("GET", $"types/chapterTags?pageSize={_fetchRecordsCount}", null);
            if (!string.IsNullOrEmpty(response))
            {
                // Get the response content
                var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaChapterTag>>>(response);
                if (boligmappaResponse != null && boligmappaResponse.response != null)
                {
                    result = boligmappaResponse.response;
                }
            }

            return result;
        }

        public async Task<List<BoligmappaRecordBasicInfo>> GetDocumentTypes()
        {
            var result = new List<BoligmappaRecordBasicInfo>();
            var response = await MakeAPIRequest("GET", $"types/documentTypes?pageSize={_fetchRecordsCount}", null);
            if (!string.IsNullOrEmpty(response))
            {
                // Get the response content
                var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaRecordBasicInfo>>>(response);
                if (boligmappaResponse != null && boligmappaResponse.response != null)
                {
                    result = boligmappaResponse.response;
                }
            }

            return result;
        }

        public async Task<List<BoligmappaRoom>> GetRooms(string boligmappaNumber)
        {
            var result = new List<BoligmappaRoom>();
            var response = await MakeAPIRequest("GET", $"plants/{boligmappaNumber}/rooms?pageSize={_fetchRecordsCount}", null);
            if (!string.IsNullOrEmpty(response))
            {
                // Get the response content
                var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaRoom>>>(response);
                if (boligmappaResponse != null && boligmappaResponse.response != null)
                {
                    result = boligmappaResponse.response;
                }
            }

            return result;
        }

        public async Task<int> UploadFile(BoligmappaFile model, string boligmappa_number, string filePath)
        {
            var createFileResponse = await MakeAPIRequest("POST", $"plants/{boligmappa_number}/files", model);
            if (!string.IsNullOrEmpty(createFileResponse))
            {
                // Get the response content
                var createFileObj = JsonConvert.DeserializeObject<BoligmappaResponse<BoligmappaFile>>(createFileResponse);
                if (createFileObj != null && createFileObj.response != null && !string.IsNullOrEmpty(createFileObj.response.uploadLink))
                {
                    using (HttpClient client1 = new HttpClient())
                    {
                        MultipartFormDataContent formDataContent = new MultipartFormDataContent();
                        // Read the PDF file as bytes
                        byte[] fileBytes = File.ReadAllBytes(filePath);
                        ByteArrayContent fileContent = new ByteArrayContent(fileBytes);
                        formDataContent.Add(fileContent, "file", Path.GetFileName(filePath));

                        // Send the HTTP request with the form data
                        HttpResponseMessage fileUploadResponse = await client1.PutAsync(createFileObj.response.uploadLink, formDataContent);

                        // Check the response status
                        if (fileUploadResponse.IsSuccessStatusCode)
                        {

                            var result = await fileUploadResponse.Content.ReadAsStringAsync();

                            return createFileObj.response.id;
                        }
                    }
                }
            }

            return 0;
        }

        public async Task<List<BoligmappaFile>> GetFiles(string boligmappaNumber)
        {
            var result = new List<BoligmappaFile>();

            if (!string.IsNullOrEmpty(boligmappaNumber))
            {
                var response = await MakeAPIRequest("GET", $"plants/{boligmappaNumber}/files?pageSize={_fetchRecordsCount}", null);
                if (!string.IsNullOrEmpty(response))
                {
                    // Get the response content
                    var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaFile>>>(response);
                    if (boligmappaResponse != null && boligmappaResponse.response != null)
                    {
                        result = boligmappaResponse.response;
                    }
                }
            }

            return result;
        }

        public async Task<bool> DeleteFile(string boligmappaNumber, int fileId)
        {
            try
            {
                if (string.IsNullOrEmpty(boligmappaNumber) || fileId <= 0)
                {
                    return false;
                }

                var response = await MakeAPIRequest("DELETE", $"plants/{boligmappaNumber}/files/{fileId}", null);
                
                // If we get here without exception, the delete was successful
                return true;
            }
            catch (Exception)
            {
                // If any exception occurs during deletion, return false
                return false;
            }
        }

        public async Task<string> DownloadFile(int fileId, string fileName)
        {
            try
            {
                // Get configuration for authentication
                var boligmappaConfig = await getBoligmappaConfiguration();
                if (string.IsNullOrEmpty(boligmappaConfig.AccessToken))
                {
                    throw new Exception("Boligmappa access token is missing...");
                }

                // Use the proper API endpoint to get document byte stream
                using (var httpClient = new HttpClient())
                {
                    httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", boligmappaConfig.AccessToken);
                    
                    string baseUrl = _boligmappaAPIConfiguration.ApiUrl;
                    string apiEndpoint = $"{baseUrl}documents/{fileId}/download";
                    
                    var response = await httpClient.GetAsync(apiEndpoint);
                    response.EnsureSuccessStatusCode();

                    var fileBytes = await response.Content.ReadAsByteArrayAsync();
                    
                    // Store file in temp storage like other reports
                    string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    string filePath = Path.Combine(tempDir, $"{fileName}_{DateTime.Now.ToString("dd.MM.yyyy_HH.mm.ss")}");
                    
                    await File.WriteAllBytesAsync(filePath, fileBytes);
                    
                    return fileName;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Error downloading file {fileId} for boligmappa: {ex.Message}");
            }
        }

        public async Task<List<BoligmappaStreet>> SearchStreetsByName(string streetName)
        {
            var result = new List<BoligmappaStreet>();

            if (!string.IsNullOrEmpty(streetName))
            {
                var response = await MakeAPIRequest("GET", $"search/streets?q={streetName}&pageSize={_fetchRecordsCount}", null);
                if (!string.IsNullOrEmpty(response))
                {
                    // Get the response content
                    var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaStreet>>>(response);
                    if (boligmappaResponse != null && boligmappaResponse.response != null)
                    {
                        result = boligmappaResponse.response;
                    }
                }
            }

            return result;
        }

        public async Task<List<BoligmappaAddress>> GetAddressesByStreetId(string streetId)
        {
            var result = new List<BoligmappaAddress>();

            if (!string.IsNullOrEmpty(streetId))
            {
                var response = await MakeAPIRequest("GET", $"streets/{streetId}/addresses?pagesize={_fetchRecordsCount}", null);
                if (!string.IsNullOrEmpty(response))
                {
                    // Get the response content
                    var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaAddress>>>(response);
                    if (boligmappaResponse != null && boligmappaResponse.response != null)
                    {
                        result = boligmappaResponse.response;
                    }
                }
            }

            return result;
        }

        public async Task<List<BoligmappaAddress>> GetAddressesByCadastre(BoligmappaCadastre model)
        {
            var result = new List<BoligmappaAddress>();
            var cadastreString = $"{model.knr}-{model.gnr}-{model.bnr}-{model.fnr}-{model.snr}";
            if (!string.IsNullOrEmpty(cadastreString))
            {
                var response = await MakeAPIRequest("GET", $"cadastres/{cadastreString}/addresses?pagesize={_fetchRecordsCount}", null);
                if (!string.IsNullOrEmpty(response))
                {
                    // Get the response content
                    var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaAddress>>>(response);
                    if (boligmappaResponse != null && boligmappaResponse.response != null)
                    {
                        result = boligmappaResponse.response;
                    }
                }
            }

            return result;
        }

        public async Task<List<BoligmappaProperty>> GetPropertiesByAddressId(string addressId)
        {
            var result = new List<BoligmappaProperty>();

            if (!string.IsNullOrEmpty(addressId))
            {
                var response = await MakeAPIRequest("GET", $"addresses/{addressId}/properties?owners=true&pagesize={_fetchRecordsCount}", null);
                if (!string.IsNullOrEmpty(response))
                {
                    // Get the response content
                    var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<List<BoligmappaProperty>>>(response);
                    if (boligmappaResponse != null && boligmappaResponse.response != null)
                    {
                        result = boligmappaResponse.response;
                    }
                }
            }

            return result;
        }

        public async Task<BoligmappaProperty> CreatePlant(string boligmappaNumber)
        {
            var model = new BoligmappaPlant();
            model.boligmappaNumber = boligmappaNumber;
            var response = await MakeAPIRequest("POST", $"plants", model);
            if (!string.IsNullOrEmpty(response))
            {
                // Get the response content
                var boligmappaResponse = JsonConvert.DeserializeObject<BoligmappaResponse<BoligmappaProperty>>(response);
                if (boligmappaResponse != null && boligmappaResponse.response != null)
                {
                    return boligmappaResponse.response;
                }
            }

            return null;
        }



        private async Task<string> MakeAPIRequest(string method, string url, object formData)
        {
            try
            {
                var boligmappaConfig = await getBoligmappaConfiguration();
                if (string.IsNullOrEmpty(boligmappaConfig.AccessToken))
                {
                    throw new Exception("Boligmappa access token is missing...");
                }

                HttpClient httpClient = new HttpClient();
                httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", $"{boligmappaConfig.AccessToken}");
                string baseUrl = _boligmappaAPIConfiguration.ApiUrl;

                HttpResponseMessage response = new HttpResponseMessage();
                var uri = new Uri(baseUrl + url);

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
                    case "PATCH":
                        response = await httpClient.PatchAsync(uri, content);
                        break;
                    case "DELETE":
                        await httpClient.DeleteAsync(uri);
                        break;
                }

                var responseText = await response.Content.ReadAsStringAsync();
                if (response.IsSuccessStatusCode)
                {
                    return responseText;
                }
                else
                {
                    var error = JsonConvert.DeserializeObject<BoligmappaErrorResponse>(responseText);
                    throw new Exception(error.code);
                }

            }
            catch (WebException ex)
            {
                throw new Exception("Boligmappa error: " + ex.ToString() + "  Error Message: " + ex.Message);
            }

        }

    }
}
