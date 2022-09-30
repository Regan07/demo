using Microsoft.AspNetCore.Authentication.JwtBearer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;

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
        private readonly ISharePointGraphServices _sharePointGraphServices;

        public DocumentTemplatesController(IDBRepository<DocumentTemplate> dBRepository,
            IDBRepository<SharePointSetting> sharePointSettingRepo,
            ISharePointGraphServices sharePointGraphServices)
        {
            _dBRepository = dBRepository;
            _sharePointSettingRepo = sharePointSettingRepo;
            _sharePointGraphServices = sharePointGraphServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DocumentTemplate>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x =>x.Name).ToList();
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }


        [HttpPost, DisableRequestSizeLimit]
        public async Task<ActionResult<DocumentTemplate>> Post([FromServices]IAuthServices autheServices)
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

            if (files != null && files.Count > 0)
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath();

                if (file.Length > 0)
                {
                    string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                    string fullPath = Path.Combine(storagePath, name + Path.GetExtension(fileName));
                    using (var stream = new FileStream(fullPath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }
                    int userId = autheServices.GetUserId();
                    string sharePointId = await getSharePointId(userId);
                    var spDoc = await _sharePointGraphServices.UploadFile(sharePointId, new List<string> { fullPath }, new Dictionary<string, object>());
                    if (spDoc != null && spDoc.Count > 0)
                    {
                        obj.SharePoint_Id = spDoc[0].Id;
                        obj.Module = module_id;
                        obj.Name = name;
                        obj.SharePoint_Link = spDoc[0].WebUrl;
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
        public async Task<ActionResult<TemplateVariablesView>> GetTemplateVariables(
            [FromServices]IAuthServices authServices,
            [FromServices]IWebHostEnvironment hostingEnvironment,
            int module)
        {
            TemplateVariablesView templateVariablesView = new TemplateVariablesView();
            int userId = authServices.GetUserId();
            templateVariablesView.SharePointFields = await _sharePointGraphServices.GetAllFields();

            var placeHoldersPath = Path.Combine(hostingEnvironment.WebRootPath, "DocumentTemplatePlaceholders");
            string moduleName = string.Empty;
            if (module == (int)ModuleIdConstants.ORDER)//Orders
            {
                moduleName = nameof(Order);
            }
            else if(module == (int)ModuleIdConstants.CUSTOMER)//Customer
            {
                moduleName = nameof(Customer);
            }
            else if(module == (int)ModuleIdConstants.EQUIPMENT)//Equipment
            {
                moduleName = nameof(Equipment);
            }
            else if (module == (int)ModuleIdConstants.OFFER)//Offer
            {
                moduleName = nameof(Offer);
            }
            else if (module == (int)ModuleIdConstants.PROJECT)//Project
            {
                moduleName = nameof(Project);
            }
            else if (module == (int)ModuleIdConstants.EMPLOYEE)//Employee
            {
                moduleName = nameof(DAL.Models.User);
            }
            else if (module == (int)ModuleIdConstants.BUILDING)//Building
            {
                moduleName = nameof(Building);
            }
            else if (module == (int)ModuleIdConstants.EVENT)//Event
            {
                moduleName = nameof(Event);
            }
            else if (module == (int)ModuleIdConstants.CHEMICALLIST)//ChemicalList
            {
                moduleName = nameof(ChemicalList);
            }
            else if (module == (int)ModuleIdConstants.EXPERTISE)//Expertise
            {
                moduleName = nameof(Expertise);
            }
            else if (module == (int)ModuleIdConstants.TASK)//Todo
            {
                moduleName = nameof(ToDo);
            }
            else if (module == (int)ModuleIdConstants.INTERNAL_EQUIPMENT)//InternalEquipment
            {
                moduleName = nameof(InternalEquipment);
            }
            string filePath = Path.Combine(placeHoldersPath, moduleName + ".txt");
            if (System.IO.File.Exists(filePath))
            {
                var fileContent = System.IO.File.ReadAllText(filePath);
                if (!string.IsNullOrEmpty(fileContent))
                {
                    if(fileContent.Contains("\r"))
                    {
                        fileContent = fileContent.Replace("\r", string.Empty);
                    }
                    if (fileContent.Contains("\n"))
                    {
                        fileContent = fileContent.Replace("\n", string.Empty);
                    }
                    var variables = JsonConvert.DeserializeObject<List<SharePointField>>(fileContent);
                    templateVariablesView.ModuleFields = variables;
                }
            }
            else
            {
                throw new Exception("No such file found: " + filePath);
            }
            return templateVariablesView;
        }

        [HttpGet]
        [Route("get_module_field_values")]
        public async Task<Dictionary<string, object>> GetModuleFieldValues(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int module, int record_id)
        {
            return await sharePointFolderServices.GetSharepointModuleFieldValues(module, record_id, new Dictionary<string, string>());
        }

        private async Task<string> getSharePointId(int userId)
        {
            string sharepointId = null;
            var sharePointSetting = await _sharePointSettingRepo.GetSingle(x => x.Id != 0);
            
            if (sharePointSetting != null)
            {
                if (string.IsNullOrEmpty(sharePointSetting.Document_Template_Folder_Id))
                {
                    var sPFolder = await _sharePointGraphServices.FindOrCreateFolder(null, "DocumentTemplates");
                    if (sPFolder != null)
                    {
                        sharePointSetting.Document_Template_Folder_Id = sPFolder.Id;
                        await _sharePointSettingRepo.Update(sharePointSetting);
                    }
                }

                sharepointId = sharePointSetting.Document_Template_Folder_Id;
            }
            if (string.IsNullOrEmpty(sharepointId))
            {
                throw new Exception("The module is not synced to SharePoint!");
            }
            return sharepointId;
        }
    }
}