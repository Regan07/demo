using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
    public class AzureStorageController : ControllerBase
    {
        private readonly IDBRepository<AzureFolderItem> _dBRepository;
        private readonly IAzureStorageServices _azureStorageServices;

        public AzureStorageController(IDBRepository<AzureFolderItem> dBRepository,
            IAzureStorageServices azureStorageServices)
        {
            _dBRepository = dBRepository;
            _azureStorageServices = azureStorageServices;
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

        [HttpGet]
        [Route("get_folderitems")]
        public async Task<ActionResult<AsyncPageable<ShareFileItem>>> GetFolderItems()
        {
            return await _azureStorageServices.GetItems(string.Empty);
        }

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

        [HttpGet]
        [Route("get_order_documents_and_fields/{id}")]
        public async Task<ActionResult<AzureMultiFolderItems>> GetOrderDocumentsAndFields(
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            [FromServices] IDBRepository<EquipmentModel> eqiupmentModelRepository,
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id)
        {
            AzureMultiFolderItems result = new AzureMultiFolderItems();
            var orderObj = await orderRepository.GetById(id);
            if (orderObj != null)
            {
                var orderFolder = await getCurrentRecordFolder(orderObj.Id, module_id: (int)ModuleIdConstants.ORDER); //Order

                result.ParentFolderItems = await _dBRepository.GetMultiple(x => x.ParentId != null && x.ParentId == orderFolder.Id);
                result.ParentFolderItems = result.ParentFolderItems.OrderBy(x => x.Name);
                result.ChildrenFolderItems = new List<AzureFolderItemsWithParentFolder>();

                List<string> equipmentdSpIds = new List<string>();
                var relatedEquipments = await orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                if (relatedEquipments != null && relatedEquipments.Count() > 0)
                {
                    var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                    var equipments = await eqiupmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                    if (equipments != null && equipments.Count() > 0)
                    {
                        foreach (var equipment in equipments)
                        {
                            var equipmentFolder = await getCurrentRecordFolder(equipment.Id, module_id: 3);//Equipment
                            var equipmentFolderItems = await _dBRepository.GetMultiple(x => x.ParentId != null && x.ParentId == equipmentFolder.Id);
                            AzureFolderItemsWithParentFolder folderItemsWithParentFolder = new AzureFolderItemsWithParentFolder();
                            folderItemsWithParentFolder.Equipment_Id = equipment.Id;
                            folderItemsWithParentFolder.Folder_Id = equipmentFolder.Id;
                            var modelObj = await eqiupmentModelRepository.GetById(equipment.Model_Id ?? 0);
                            folderItemsWithParentFolder.Folder_Name = ModuleFolderNamingHelper.GetEquipmentFolderName(equipment, modelObj);
                            folderItemsWithParentFolder.Items = equipmentFolderItems.OrderBy(x => x.Name);
                            result.ChildrenFolderItems.Add(folderItemsWithParentFolder);
                        }
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_customer_documents_and_fields/{id}")]
        public async Task<ActionResult<AzureMultiFolderItems>> GetCustomerDocumentsAndFields(
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            [FromServices] IDBRepository<EquipmentModel> eqiupmentModelRepository,
            [FromServices] ISharePointFolderServices sharePointFolderServices,
            int id)
        {
            AzureMultiFolderItems result = new AzureMultiFolderItems();
            var customerObj = await customerRepository.GetById(id);
            if (customerObj != null)
            {
                var orderFolder = await getCurrentRecordFolder(customerObj.Id, module_id: (int)ModuleIdConstants.CUSTOMER); 

                result.ParentFolderItems = await _dBRepository.GetMultiple(x => x.ParentId != null && x.ParentId == orderFolder.Id);
                result.ParentFolderItems = result.ParentFolderItems.OrderBy(x => x.Name);
                result.ChildrenFolderItems = new List<AzureFolderItemsWithParentFolder>();

                List<string> equipmentdSpIds = new List<string>();
                var equipments = await eqiupmentRepository.GetMultiple(x => x.Customer_Id != null && x.Customer_Id == customerObj.Id);
                if (equipments != null && equipments.Count() > 0)
                {
                    foreach (var equipment in equipments)
                    {
                        var equipmentFolder = await getCurrentRecordFolder(equipment.Id, module_id: (int)ModuleIdConstants.EQUIPMENT);//Equipment
                        var equipmentFolderItems = await _dBRepository.GetMultiple(x => x.ParentId != null && x.ParentId == equipmentFolder.Id);
                        AzureFolderItemsWithParentFolder folderItemsWithParentFolder = new AzureFolderItemsWithParentFolder();
                        folderItemsWithParentFolder.Equipment_Id = equipment.Id;
                        folderItemsWithParentFolder.Folder_Id = equipmentFolder.Id;
                        var modelObj = await eqiupmentModelRepository.GetById(equipment.Model_Id ?? 0);
                        folderItemsWithParentFolder.Folder_Name = ModuleFolderNamingHelper.GetEquipmentFolderName(equipment, modelObj);
                        folderItemsWithParentFolder.Items = equipmentFolderItems.OrderBy(x => x.Name);
                        result.ChildrenFolderItems.Add(folderItemsWithParentFolder);
                    }
                }
            }
            return result;
        }

        [HttpPut]
        [Route("rename_folder/{folder_id}")]
        public async Task<ActionResult<AzureFolderItem>> RenameFolder(int folder_id, AzureRenameFolder azureRenameFolder)
        {
            var obj = await _dBRepository.GetById(folder_id);
            if (obj != null)
            {
                obj.Name = azureRenameFolder.Name;
                return await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_document/{id}/{module_id}/{current_folder_id}")]
        public async Task<ActionResult<List<AzureFolderItem>>> Upload(int id, int module_id, int current_folder_id)
        {
            if (current_folder_id == 0)
            {
                var currentObjFolder = await getCurrentRecordFolder(id, module_id);
                current_folder_id = currentObjFolder.Id;
            }

            var formProperties = parsePropertiesFromForm(Request);
            
            //prepare sharepoint properties
            Dictionary<string, object> properties = new Dictionary<string, object>();
            foreach (var item in formProperties)
            {
                properties.Add(item.Name, item.Value);
            }

            List<AzureFolderItem> result = new List<AzureFolderItem>();
            var files = Request.Form.Files;

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath();
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, fileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        var blobFileName = await _azureStorageServices.UploadFile(string.Empty, fullPath, null);
                        AzureFolderItem azureFolderItem = new AzureFolderItem();
                        azureFolderItem.ParentId = current_folder_id;
                        azureFolderItem.BlobName = blobFileName;
                        azureFolderItem.Name = fileName;
                        azureFolderItem.IsFolder = false;
                        azureFolderItem.Properties = JsonConvert.SerializeObject(properties);
                        azureFolderItem = await _dBRepository.Add(azureFolderItem);
                        result.Add(azureFolderItem);
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("download/{file_id}")]
        public async Task<ActionResult<string>> Download(int file_id)//file id
        {
            var obj = await _dBRepository.GetById(file_id);
            if(obj != null)
            {

                string filePath = await _azureStorageServices.DownloadFile(obj.BlobName, obj.Name);
                return Path.GetFileName(filePath);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete/{item_id}")]
        public async Task<ActionResult<bool>> Delete(int item_id)//file id
        {
            var obj = await _dBRepository.GetById(item_id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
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

        private List<SharePointPropertySaveModel> parsePropertiesFromForm(HttpRequest Request)
        {
            List<SharePointPropertySaveModel> result = new List<SharePointPropertySaveModel>();
            if (Request.Form != null && Request.Form.ContainsKey("properties"))
            {
                var formPropertiesStr = Request.Form["properties"].ToString();
                if (!string.IsNullOrEmpty(formPropertiesStr))
                {
                    result = JsonConvert.DeserializeObject<List<SharePointPropertySaveModel>>(formPropertiesStr);
                }

            }
            return result;
        }
    }
}
