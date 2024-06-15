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

        public ChecklistApiServices(
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IChecklistApiConfiguration checklistApiConfiguration,
            IAdminDBRepository<Tenant> tenantsRepository,
            IDBRepository<CheckList> checklistsRepository)
        {
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _checklistApiConfiguration = checklistApiConfiguration;
            _tenantsRepository = tenantsRepository;
            _checklistsRepository = checklistsRepository;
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

        public async Task<string> DownloadFile(string fileName, string filePath)
        {
            string url = $"{_checklistApiConfiguration.Url}api/files/download?fileName={fileName}";
            var httpClient = new System.Net.Http.HttpClient();
            // httpClient
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _checklistApiConfiguration.AuthToken);
            byte[] bytes = await httpClient.GetByteArrayAsync(url);
            System.IO.File.WriteAllBytes(filePath, bytes);
            System.IO.Path.GetFileName(filePath);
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

            var allChecklists = await fromTenantChecklistRepository.GetAll();

            DBRepository<CheckList> toTenantChecklistRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);

            if (model.SpecificIds != null && model.SpecificIds.Count > 0)
            {
                allChecklists = allChecklists.Where(x => model.SpecificIds.Contains(x.Id));
            }

            foreach (var checklistObj in allChecklists)
            {
                //copy it on checklist api
                string url = $"{_checklistApiConfiguration.Url}api/forms/copy/{checklistObj.Form_Id}";
                var httpClient = new System.Net.Http.HttpClient();
                // httpClient
                httpClient.DefaultRequestHeaders.Add("X-AccessToken", _checklistApiConfiguration.AuthToken);
                var result = await httpClient.PostAsync(url, null);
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
                                File.Copy(filePath, destinationFilePath);
                            }
                        }

                        await toTenantChecklistRepository.Add(newChecklistObj);
                    }
                }
                Thread.Sleep(TimeSpan.FromSeconds(2));
            }

            return true;
        }


        public async Task<ApiChecklistModel> CopyChecklist(string checklistRecordId)
        {
            //copy it on checklist api
            string url = $"{_checklistApiConfiguration.Url}api/checklists/copy/{checklistRecordId}";
            var httpClient = new System.Net.Http.HttpClient();
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _checklistApiConfiguration.AuthToken);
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
            httpClient.DefaultRequestHeaders.Add("X-AccessToken", _checklistApiConfiguration.AuthToken);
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
                httpClient.DefaultRequestHeaders.Add("x-accesstoken", _checklistApiConfiguration.AuthToken);

                var json = JsonConvert.SerializeObject(models);
                var data = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await httpClient.PostAsync(url, data);
                var resposnseText = await response.Content.ReadAsStringAsync();
                return JsonConvert.DeserializeObject<T>(resposnseText);
            }
        }
    }


}
