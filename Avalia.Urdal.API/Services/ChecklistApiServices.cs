using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Azure.Core;
using Microsoft.AspNetCore.Http;

namespace Avalia.Urdal.API.Services
{
    public class ChecklistApiServices : IChecklistApiServices
    {
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IDBRepository<CheckList> _checklistsRepository;
        private readonly IDBRepository<ChecklistApiSetting> _checklistApiSettingRepository;
        private readonly IDBRepository<AzureStorageSetting> _azureStorageSettingRepository;
        private static readonly HttpClient _httpClient = new HttpClient();

        public ChecklistApiServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IChecklistApiConfiguration checklistApiConfiguration,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<CheckList> checklistsRepository,
            IDBRepository<AzureStorageSetting> azureStorageSettingRepository,
            IDBRepository<ChecklistApiSetting> checklistApiSettingRepository)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _checklistApiConfiguration = checklistApiConfiguration;
            _tenantsRepository = tenantsRepository;
            _checklistsRepository = checklistsRepository;
            _azureStorageSettingRepository = azureStorageSettingRepository;
            _checklistApiSettingRepository = checklistApiSettingRepository;
        }

        public async Task<bool> IsChecklistCreatedOnDigitool(int checklistTemplateId)
        {
            bool isCreatedOnDigitool = false;
            var obj = await _checklistsRepository.GetById(checklistTemplateId);
            if (obj != null && (obj.IsMachineServiceChecklist || obj.IsBlikraComponent || !string.IsNullOrEmpty(obj.PdfTemplatePath)))
            {
                isCreatedOnDigitool = true;
            }
            return isCreatedOnDigitool;
        }

        public async Task<string> GetChecklistApiAccessToken()
        {
            string accessToken = string.Empty;
            var checklistApiSetting = await _checklistApiSettingRepository.GetSingle(x => x.Id != 0);
            if (checklistApiSetting != null && !string.IsNullOrEmpty(checklistApiSetting.AccessToken))
            {
                accessToken = checklistApiSetting.AccessToken;
            }
            else
            {
                throw new Exception("No Checklist configuration found!");
            }
            return accessToken;
        }

        public async Task SyncAzureConfigOnChecklistTenant(string domain)
        {
            var azureSetting = await _azureStorageSettingRepository.GetSingle(x => x.Id != 0);
            if (azureSetting != null)
            {
                string dbNamePrefix = _configuration["DBNamePrefix"];
                string containerName = CommonHelper.GetAzureBlobContainerName(dbNamePrefix, domain);

                var accessToken = await GetChecklistApiAccessToken();

                ChecklistApiTenant checklistApiTenant = new ChecklistApiTenant()
                {
                    AzureBlob_ConnectionString = azureSetting.ConnectionString,
                    AzureBlob_ContainerName = containerName,
                    AccessToken = accessToken
                };

                //copy it on checklist api

                string url = $"{_checklistApiConfiguration.Url}api/tenants/update_azure_config";
                var httpClient = new System.Net.Http.HttpClient();
                // httpClient
                httpClient.DefaultRequestHeaders.Add("X-AccessToken", accessToken);
                httpClient.DefaultRequestHeaders.Add("x-auth-token", _checklistApiConfiguration.SuperAdminAuthToken);
                var jsonData = JsonConvert.SerializeObject(checklistApiTenant);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var result = await httpClient.PostAsync(url, content);
                string resultContent = await result.Content.ReadAsStringAsync();

                //string url = $"{_checklistApiConfiguration.Url}api/tenants/update_azure_config";
                //using var request = new HttpRequestMessage(HttpMethod.Post, url);
                //request.Headers.Remove("X-AccessToken");
                //request.Headers.Add("X-AccessToken", accessToken);
                //request.Headers.Add("x-auth-token", _checklistApiConfiguration.SuperAdminAuthToken);

                //var json = JsonConvert.SerializeObject(checklistApiTenant);
                //var data = new StringContent(json, Encoding.UTF8, "application/json");
                
                // using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
                // var result = response.EnsureSuccessStatusCode();

                if (result.IsSuccessStatusCode)
                {
                    //
                }
            }

        }

        public async Task<string> DownloadFile(string fileName, string filePath)
        {
            if (string.IsNullOrWhiteSpace(fileName)) throw new ArgumentException("fileName required", nameof(fileName));
            // Ensure file name is safe (no path traversal)
            fileName = Path.GetFileName(fileName);
            var url = $"{_checklistApiConfiguration.Url}api/files/download?fileName={Uri.EscapeDataString(fileName)}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Remove("X-AccessToken");
            request.Headers.Add("X-AccessToken", await GetChecklistApiAccessToken());

            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            // Stream directly to disk to avoid large in-memory buffer
            await using (var responseStream = await response.Content.ReadAsStreamAsync().ConfigureAwait(false))
            await using (var fs = new FileStream(filePath, FileMode.Create, FileAccess.Write, FileShare.None, 128 * 1024, FileOptions.Asynchronous | FileOptions.SequentialScan))
            {
                await responseStream.CopyToAsync(fs).ConfigureAwait(false);
            }

            return filePath;
        }

        public async Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model)
        {
            var fromTenant = await _tenantsRepository.GetSingle(x => x.Domain == model.FromTenantDomain);
            if (fromTenant == null)
            {
                throw new Exception("FROM Tenant is not found");
            }

            var toTenant = await _tenantsRepository.GetSingle(x => x.Domain == model.ToTenantDomain);
            if (toTenant == null)
            {
                throw new Exception("TO Tenant is not found");
            }

            DBRepository<CheckList> fromTenantChecklistRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);
            DBRepository<ChecklistApiSetting> fromTenantChecklistApiSettingRepository = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);

            string checklistApiAccessToken;
            var targetChecklistApiSetting = await fromTenantChecklistApiSettingRepository.GetSingle(x => x.Id != 0);
            if (targetChecklistApiSetting != null && !string.IsNullOrEmpty(targetChecklistApiSetting.AccessToken))
            {
                checklistApiAccessToken = targetChecklistApiSetting.AccessToken;
            }
            else
            {
                throw new Exception("No Checklist configuration found!");
            }

            var allChecklists = await fromTenantChecklistRepository.GetAll();

            DBRepository<CheckList> toTenantChecklistRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);

            if (model.SpecificIds != null && model.SpecificIds.Count > 0)
            {
                allChecklists = allChecklists.Where(x => model.SpecificIds.Contains(x.Id));
            }

            IDBRepository<ChecklistApiSetting> _checklistApiSettingRepository = new DBRepository<ChecklistApiSetting>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);

            var checklistApiConfig = await _checklistApiSettingRepository.GetSingle(x => x.Id != 0);
            if (checklistApiConfig == null) checklistApiConfig = new ChecklistApiSetting();

            foreach (var checklistObj in allChecklists)
            {
                FormCopyToNewTenantModel formCopyToNewTenantModel = new FormCopyToNewTenantModel();
                formCopyToNewTenantModel.Form_Id = checklistObj.Form_Id;
                formCopyToNewTenantModel.TargetTenantAccessToken = checklistApiConfig.AccessToken;
                //copy it on checklist api
                string url = $"{_checklistApiConfiguration.Url}api/forms/copy_to_new_tenant";
                var httpClient = new System.Net.Http.HttpClient();
                // httpClient
               httpClient.DefaultRequestHeaders.Add("X-AccessToken", checklistApiAccessToken);
                var jsonData = JsonConvert.SerializeObject(formCopyToNewTenantModel);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var result = await httpClient.PostAsync(url, content);
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var formObj = JsonConvert.DeserializeObject<AFForm>(resultContent);
                    if (formObj != null)
                    {
                        var newChecklistObj = CommonHelper.Clone<CheckList>(checklistObj);
                        newChecklistObj.Form_Id = formObj._id;
                        newChecklistObj.Id = 0;
                        newChecklistObj.Created_By = -100;
                        newChecklistObj.Created_On = DateTime.Now;

                        if(!string.IsNullOrEmpty(newChecklistObj.PdfTemplatePath))
                        {
                            string templatePath = Path.Combine(_configuration["FilesStorageLocation"], fromTenant.Domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                            if (!Directory.Exists(templatePath))
                            {
                                Directory.CreateDirectory(templatePath);
                            }

                            var filePath = Path.Combine(templatePath, newChecklistObj.PdfTemplatePath);
                            if (File.Exists(filePath))
                            {
                                string destinationTemplatePath = Path.Combine(_configuration["FilesStorageLocation"], toTenant.Domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                                if (!Directory.Exists(destinationTemplatePath))
                                {
                                    Directory.CreateDirectory(destinationTemplatePath);
                                }
                                string destinationFilePath = Path.Combine(destinationTemplatePath, newChecklistObj.PdfTemplatePath);
                                File.Copy(filePath, destinationFilePath, true);
                            }
                        }

                        await toTenantChecklistRepository.Add(newChecklistObj);
                    }
                }
                Thread.Sleep(TimeSpan.FromSeconds(2));
            }

            return true;
        }

        public async Task<string> GenerateChecklistPdf(string formId, string checklistId, ChecklistAPI_HtmlContentModel model)
        {
            //copy it on checklist api
            string url = $"{_checklistApiConfiguration.Url}api/checklists/generate_pdf/{formId}/{checklistId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await GetChecklistApiAccessToken());

            var json = JsonConvert.SerializeObject(model);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await httpClient.PostAsync(url, data);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var checklistPdfFileName = resultContent;
                    return checklistPdfFileName;
                }
            }
            return null;
        }

        public async Task UpdateAttachment(string checklistDocumentId, IFormFile imageFile)
        {
            // Checklist Document update logic
            var httpClient = new HttpClient();
            var url = $"{_checklistApiConfiguration.Url}api/documents/update_attachment/{checklistDocumentId}";

            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await GetChecklistApiAccessToken());

            using (var formData = new MultipartFormDataContent())
            {
                using (var stream = imageFile.OpenReadStream())
                {
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(imageFile.ContentType);
                    formData.Add(fileContent, "files", imageFile.FileName);

                    var response = await httpClient.PostAsync(url, formData);
                    response.EnsureSuccessStatusCode(); // throws exception on failure
                }
            }
        }

        public async Task<List<ChecklistAPI_ChecklistWithDocuments>> GetMultipleChecklistDocuments(ChecklistAPI_MultipleIds checklistRecordIds)
        {
            //copy it on checklist api
            string url = $"{_checklistApiConfiguration.Url}api/documents/get_documents_of_all_checklists";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await GetChecklistApiAccessToken());

            var json = JsonConvert.SerializeObject(checklistRecordIds);
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var result = await httpClient.PostAsync(url, data);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var newChecklist = JsonConvert.DeserializeObject<List<ChecklistAPI_ChecklistWithDocuments>>(resultContent);
                    if (newChecklist != null)
                    {
                        return newChecklist;
                    }
                }
            }
            return null;
        }

        public async Task<ApiChecklistModel> CopyChecklist(string checklistRecordId)
        {
            //copy it on checklist api
            string url = $"{_checklistApiConfiguration.Url}api/checklists/copy/{checklistRecordId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await GetChecklistApiAccessToken());
            var result = await httpClient.PostAsync(url, null);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var newChecklist = JsonConvert.DeserializeObject<ApiChecklistModel>(resultContent);
                    if (newChecklist != null)
                    {
                        return newChecklist;
                    }
                }
            }
            return null;
        }
        public async Task<AFForm> CopyChecklistsForms(string checklistFormId)
        {
            //copy it on checklist api
            string url = $"{_checklistApiConfiguration.Url}api/forms/copy/{checklistFormId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", await GetChecklistApiAccessToken());
            var result = await httpClient.PostAsync(url, null);
            if (result.IsSuccessStatusCode)
            {
                string resultContent = await result.Content.ReadAsStringAsync();
                if (!string.IsNullOrEmpty(resultContent))
                {
                    var newChecklistForm = JsonConvert.DeserializeObject<AFForm>(resultContent);
                    if (newChecklistForm != null)
                    {
                        return newChecklistForm;
                    }
                }
            }
            return null;
        }

        public async Task<T> CreateChecklists<T>(List<ChecklistAPISaveModel> models)
        {
            string url = $"{_checklistApiConfiguration.Url}api/checklists/bulk_save";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("x-accesstoken", await GetChecklistApiAccessToken());

                var json = JsonConvert.SerializeObject(models);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(url, data);
                var resposnseText = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(resposnseText);
            }
        }

        public async Task<ChecklistApiTenant> CreateChecklistTenant(ChecklistApiTenant checklistTenant)
        {
            try
            {
                //copy it on checklist api
                string url = $"{_checklistApiConfiguration.Url}api/tenants";
                var httpClient = new System.Net.Http.HttpClient();
                httpClient.DefaultRequestHeaders.Add("x-auth-token", _checklistApiConfiguration.SuperAdminAuthToken);
                var jsonData = JsonConvert.SerializeObject(checklistTenant);
                StringContent content = new StringContent(jsonData, Encoding.UTF8, "application/json");
                var result = await httpClient.PostAsync(url, content);
                if (result.IsSuccessStatusCode)
                {
                    string resultContent = await result.Content.ReadAsStringAsync();
                    if (!string.IsNullOrEmpty(resultContent))
                    {
                        var newChecklistTenant = JsonConvert.DeserializeObject<ChecklistApiTenant>(resultContent);
                        if (newChecklistTenant != null)
                        {
                            return newChecklistTenant;
                        }
                    }
                }
                else
                {
                    string resultContent = await result.Content.ReadAsStringAsync();
                    throw new Exception("Something went wrong during checklist tenant creation! Error: " + resultContent);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error when creating checklist tenant: {ex.ToString()}");
            }
            throw new Exception("Something went wrong during checklist tenant creation!");

        }
    }


}
