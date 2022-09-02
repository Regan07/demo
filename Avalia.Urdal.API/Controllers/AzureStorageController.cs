using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class AzureStorageController : ControllerBase
    {
        private readonly IDBRepository<AzureFolderItem> _dBRepository;
        public AzureStorageController(IDBRepository<AzureFolderItem> dBRepository)
        {
            _dBRepository = dBRepository;
        }

        [HttpPost]
        [Route("create_folder")]
        public async Task<ActionResult<AzureFolderItem>> CreateFolder(AzureCreateFolder azureCreateFolder)
        {
            int id = azureCreateFolder.id;
            int module_id = azureCreateFolder.module_id;
            string name = azureCreateFolder.Name;
            int current_folder_id = azureCreateFolder.current_folder_id;

            if (current_folder_id == 0)
            {
                var currentObjFolder = await getCurrentRecordFolder(id, module_id);
                current_folder_id = currentObjFolder.Id;
            }

            if(current_folder_id != 0)
            {
                var folderObj = await _dBRepository.GetSingle(x => x.ParentId == current_folder_id && x.Name != null && x.Name.ToLower() == name && x.IsFolder != null && (bool)x.IsFolder);
                if(folderObj == null)
                {
                    folderObj = new AzureFolderItem();
                    folderObj.Name = name;
                    folderObj.ParentId = current_folder_id;
                    folderObj.IsFolder = true;
                    folderObj = await _dBRepository.Add(folderObj);
                }
                return folderObj;
            }
            return BadRequest();
        }

        //[HttpPost, DisableRequestSizeLimit]
        //[Route("upload_document/{id}/{module_id}/{current_folder_id}")]
        //public async Task<ActionResult<List<SharePointDocument>>> Upload()
        //{
        //    string parentId = string.Empty;
        //    var setting = await _sharepointSettingRepository.GetSingle(x => x.Id != 0);
        //    if (Request.Form.ContainsKey("parent_id"))
        //    {
        //        string value = Request.Form["parent_id"];
        //        if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
        //        {
        //            parentId = Request.Form["parent_id"];
        //        }
        //        else
        //        {
        //            if (Request.Form.ContainsKey("module") && Request.Form.ContainsKey("record_id"))
        //            {
        //                int module = Convert.ToInt32(Request.Form["module"]);
        //                int recordId = Convert.ToInt32(Request.Form["record_id"]);
        //                parentId = await _sharePointFolderServices.GetRecordsSharePoinFoldertId(module, recordId);
        //            }
        //        }
        //    }
        //    if (string.IsNullOrEmpty(parentId) && setting != null)
        //    {
        //        parentId = setting.Crm_Base_Folder_Id;
        //    }
        //    var formProperties = parsePropertiesFromForm(Request);

        //    //prepare sharepoint properties
        //    Dictionary<string, object> properties = prepareSharePointProperties(setting, formProperties);

        //    List<string> uploadedFiles = new List<string>();
        //    var files = Request.Form.Files;

        //    if (files != null && files.Count > 0)
        //    {
        //        for (int i = 0; i < files.Count; i++)
        //        {
        //            var file = files[i];
        //            string storagePath = CommonHelper.GetTempFolderPath();
        //            if (!Directory.Exists(storagePath))
        //            {
        //                Directory.CreateDirectory(storagePath);
        //            }
        //            if (file.Length > 0)
        //            {
        //                string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
        //                string fullPath = Path.Combine(storagePath, fileName);
        //                using (var stream = new FileStream(fullPath, FileMode.Create))
        //                {
        //                    await file.CopyToAsync(stream);
        //                }

        //                uploadedFiles.Add(fullPath);
        //            }
        //        }
        //    }

        //    return await _sharePointGraphServices.UploadFile(parentId, uploadedFiles, properties);
        //}

        [HttpGet]
        [Route("get_folder_items/{id}/{module_id}/{current_folder_id}")]
        public async Task<IEnumerable<AzureFolderItem>> GetFolderItems(int id, int module_id, int current_folder_id)
        {
            if (current_folder_id == 0)
            {
                var currentObjFolder = await getCurrentRecordFolder(id, module_id);
                current_folder_id = currentObjFolder.Id;
            }

            var folderItems = await _dBRepository.GetMultiple(x => x.ParentId != null && x.ParentId == current_folder_id);
            return folderItems.OrderBy(x => x.Name);
        }

        private async Task<AzureFolderItem> getCurrentRecordFolder(int id, int module_id)
        {
            var obj = await _dBRepository.GetSingle(x => x.ModuleId != null && x.RecordId != null && x.ModuleId == module_id && x.RecordId == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                obj = new AzureFolderItem();
                obj.Name = string.Empty;
                obj.ModuleId = module_id;
                obj.IsFolder = true;
                obj.RecordId = id;
                obj = await _dBRepository.Add(obj);
                return obj;
            }
        }

    }
}
