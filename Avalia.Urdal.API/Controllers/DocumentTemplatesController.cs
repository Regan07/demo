using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph.ExternalConnectors;
using Microsoft.SharePoint.Client.RecordsRepository;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentTemplatesController : ControllerBase
    {
        private readonly IDBRepository<DocumentTemplate> _dBRepository;
        private readonly IDBRepository<SharePointSetting> _sharePointSettingRepo;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IModuleServices _moduleServices;
        private readonly IConfiguration _configuration;

        public DocumentTemplatesController(IDBRepository<DocumentTemplate> dBRepository,
            IDBRepository<SharePointSetting> sharePointSettingRepo,
            IDocumentManagementServices documentManagementServices,
            IConfiguration configuration,
            IModuleServices moduleServices,
            IModuleFolderServices moduleFolderServices)
        {
            _dBRepository = dBRepository;
            _configuration = configuration;
            _moduleServices = moduleServices;
            _sharePointSettingRepo = sharePointSettingRepo;
            _documentManagementServices = documentManagementServices;
            _moduleFolderServices = moduleFolderServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DocumentTemplate>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Name).ToList();
        }

        [HttpGet]
        [Route("get_by_module/{module_id}")]
        public async Task<IEnumerable<DocumentTemplate>> GetByModule(int module_id)
        {
            return await _dBRepository.GetMultiple(x => x.Module == module_id);
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentTemplate>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DocumentTemplate> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<DocumentTemplate>> Post([FromServices] IAuthServices autheServices)
        {
            DocumentTemplate obj = new DocumentTemplate();

            var files = Request.Form.Files;

            int module_id = 0;
            string name = string.Empty;

            if (Request.Form.ContainsKey("module_id"))
            {
                module_id = Convert.ToInt32(Request.Form["module_id"]);
            }
            if (Request.Form.ContainsKey("name"))
            {
                name = Request.Form["name"];
            }

            if (files != null && files.Any())
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath(autheServices.GetDomain());

                if (file.Length > 0)
                {
                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    string fullPath = Path.Combine(storagePath, name + Path.GetExtension(fileName));
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    string sharePointIdOrPath = await _moduleFolderServices.SyncDocumentTemplateFolder();
                    var spDoc = await _documentManagementServices.UploadFile(sharePointIdOrPath, fullPath, new Dictionary<string, object>());
                    if (spDoc != null)
                    {
                        obj.SharePoint_Id = spDoc.SharePointId;
                        obj.Module = module_id;
                        obj.Name = name;
                        obj.SharePoint_Link = spDoc.SharepointWebUrl;
                        obj.AzureSharePath = spDoc.AzurePath;
                        var newObj = await _dBRepository.Add(obj);
                        return newObj;
                    }
                    else
                    {
                        throw new Exception("No document created in SharePoint!");
                    }
                }
            }
            return null;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DocumentTemplate>> Put(int id, DocumentTemplate obj)
        {
            var existingObj = await _dBRepository.GetById(id);
            if (existingObj != null)
            {
                obj.Id = id;
                var newObj = await _dBRepository.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var existingObj = await _dBRepository.GetById(id);
            if (existingObj != null)
            {
                return await _dBRepository.Delete(existingObj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_template_variables")]
        public async Task<ActionResult<TemplateVariablesView>> GetTemplateVariables(int module)
        {
            TemplateVariablesView templateVariablesView = new TemplateVariablesView()
            {
                SharePointFields = new List<SharePointField>(),
                ModuleFields = new List<SharePointField>()
            };
            // int userId = authServices.GetUserId();
            try
            {
                templateVariablesView.SharePointFields = await _documentManagementServices.GetAllFields();
            } catch
            {
                // No permission to read sharepoint fields
            }
            templateVariablesView.ModuleFields = _moduleServices.GetModulePlaceholders(module);
            return templateVariablesView;
        }

        [HttpGet]
        [Route("get_module_field_values")]
        public async Task<Dictionary<string, object>> GetModuleFieldValues(
            [FromServices] IModuleServices modulePlaceholderServices,
            [FromServices] IAuthServices authServices,
            int module, int record_id, 
            int parentModuleId, int parentRecordId)
        {
            var loggedInUserId = authServices.GetUserId();
            var result = await modulePlaceholderServices.GetModuleRecordPlaceholderValues(module, record_id, loggedInUserId, new Dictionary<string, string>(), parentModuleId, parentRecordId);
            
            return result;
        }

        [HttpPost]
        [Route("get_placeholder_fields")]
        public ActionResult<List<ModuleWithFieldsList>> GetPlaceholderFieldsByModules(
            List<int> moduleIds)
        {
            if (moduleIds != null && moduleIds.Any())
            {
                List<ModuleWithFieldsList> moduleWithFields = new List<ModuleWithFieldsList>();
                foreach (int module in moduleIds)
                {
                    ModuleWithFieldsList moduleWithField = new ModuleWithFieldsList();
                    moduleWithField.Module = module;
                    moduleWithField.Fields = _moduleServices.GetModulePlaceholders(module);
                    moduleWithFields.Add(moduleWithField);
                }

                return moduleWithFields;
            }
            else
            {
                return NotFound();
            }
        }
    }
}