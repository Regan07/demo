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
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SharePointController : ControllerBase
    {
        private readonly ISharePointServices _sharePointServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IAuthServices _authServices;
        private int userId = 0;

        public SharePointController(ISharePointServices sharePointServices,
            ISharePointFolderServices sharePointFolderServices,
            IAuthServices authServices)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointServices = sharePointServices;
            _authServices = authServices;
            userId = _authServices.GetUserId();

            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(), DateTime.Now.AddHours(-1), null);
        }

        [HttpGet]
        [Route("test_sp")]
        public ActionResult<List<SharePointFolder>> TestSP()
        {
            _sharePointServices.GetAllFields(userId);
            return null;
            //sharePointServices.Authenticate();
            //return _sharePointServices.GetChildrenFolders(userId, "36873f92-e303-4891-b82f-4c1cec728dea");
            //sharePointServices.GetChildrenFiles("36873f92-e303-4891-b82f-4c1cec728dea");
            //sharePointServices.RenameFolder("36873f92-e303-4891-b82f-4c1cec728dea", "Noso (updating name)");
            //sharePointServices.UploadFile("36873f92-e303-4891-b82f-4c1cec728dea", @"C:\Users\ProcessDrive\Desktop\pendrive.jpg");
            //sharePointServices.CreateFolder("36873f92-e303-4891-b82f-4c1cec728dea", "New Folder from web 2");
            //return true;
        }

        [HttpGet]
        [Route("get_all_fields")]
        public ActionResult<List<SharePointField>> GetFields()
        {
            return _sharePointServices.GetAllFields(userId);
        }

        /* [HttpGet]
         [Route("get_selected_fields")]
         public ActionResult<List<SharePointField>> GetSelectedFields()
         {
             return _sharePointServices.GetSelectedFields(userId);
         }*/

        [HttpGet]
        [Route("get_base_folder_and_fields")]
        public ActionResult<SharePointBaseFolderAndFields> GetBaseFolder()
        {
            SharePointBaseFolderAndFields result = new SharePointBaseFolderAndFields();
            result.BaseFolder = _sharePointServices.GetBaseFolder(userId);
            result.Fields = _sharePointServices.GetSelectedFields(userId);
            return result;
        }

        [HttpGet]
        [Route("get_root_folders")]
        public ActionResult<List<SharePointFolder>> GetRootFolders()
        {
            return _sharePointServices.GetRootFolders(userId);
        }

        [HttpGet]
        [Route("get_sites")]
        public ActionResult<List<SharePointSite>> GetSites()
        {
            return _sharePointServices.GetSites(userId);
        }

        [HttpGet]
        [Route("get_children_folders/{id}")]
        public ActionResult<List<SharePointFolder>> GetFolders(string id)
        {
            return _sharePointServices.GetChildrenFolders(userId, id);
        }

        [HttpGet]
        [Route("get_users")]
        public ActionResult<List<SharePointUser>> GetUsers()
        {
            return _sharePointServices.GetUsers(userId); ;
        }

        [HttpGet]
        [Route("get_not_registered_users")]
        public ActionResult<List<SharePointUser>> GetAvailableUsers(
            [FromServices]IDBRepository<User> userRepository
            )
        {
            var allUsers = userRepository.GetMultiple(x =>x.Is_Employee != null && (bool)x.Is_Employee);
            var usernames = allUsers.Select(x => x.UserName);
            var spUsers = _sharePointServices.GetUsers(userId);
            if(usernames != null && usernames.Count() > 0)
            {
                spUsers = spUsers.Where(x => !usernames.Contains(x.Email)).ToList();
            }
            return spUsers;
        }

        [HttpGet]
        [Route("get_children_documents/{id}")]
        public ActionResult<List<SharePointDocument>> GetDocuments(
            string id)
        {
            if(string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointDocument>();
            }
            return _sharePointServices.GetChildrenDocuments(userId, id);
        }

        [HttpGet]
        [Route("get_all_folder_items/{id}")]
        public ActionResult<List<SharePointItem>> GetAllFolderItems(string id)
        {
            return _sharePointServices.GetFolderItems(userId, id);
        }

        [HttpGet]
        [Route("get_all_folder_items_and_fields/{id}")]
        public ActionResult<SharePointItemsAndFields> GetAllFolderItemsAndFields(string id)
        {
            SharePointItemsAndFields result = new SharePointItemsAndFields();
            result.Items = _sharePointServices.GetFolderItems(userId, id);
            result.Fields = _sharePointServices.GetSelectedFields(userId);
            return result;
        }

        [HttpGet]
        [Route("get_subfolder_items/{id}")]
        public ActionResult<List<SharePointItem>> GetSubfolderFolderItems(string id)
        {
            return _sharePointServices.GetFolderItems(userId, id);
        }

        [HttpGet]
        [Route("get_documents_and_fields/{id}")]
        public ActionResult<SharePointDocumentsAndFields> GetDocumentsAndFields(string id)
        {
            SharePointDocumentsAndFields result = new SharePointDocumentsAndFields();
            result.Documents = _sharePointServices.GetChildrenDocuments(userId, id);
            result.Fields = _sharePointServices.GetSelectedFields(userId);
            return result;
        }

        [HttpGet]
        [Route("get_order_documents_and_fields/{id}")]
        public ActionResult<SharePointMultiItemsAndFields> GetOrderDocumentsAndFields(
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            int id)
        {
            SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
            var orderObj = orderRepository.GetSingle(x => x.Id == id);
            if(orderObj != null && !string.IsNullOrEmpty(orderObj.SharePoint_Id))
            {
                List<string> equipmentdSpIds = new List<string>();
                var relatedEquipments = orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                if(relatedEquipments != null && relatedEquipments.Count > 0)
                {
                    var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                    var equipments = eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && equipmentIds.Contains(x.Id));
                    if(equipments != null && equipments.Count > 0)
                    {
                        equipmentdSpIds = equipments.Select(x => x.SharePoint_Id).ToList();
                    }
                }
                result.SharePointMultiFolderItems = _sharePointServices.GetMultiFoldersItems(userId, orderObj.SharePoint_Id, equipmentdSpIds);
            }
            
            result.Fields = _sharePointServices.GetSelectedFields(userId);
            return result;
        }

        [HttpGet]
        [Route("get_customer_documents_and_fields/{id}")]
        public ActionResult<SharePointMultiItemsAndFields> GetCustomerDocumentsAndFields(
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            int id)
        {
            SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
            var customerObj = customerRepository.GetSingle(x => x.Id == id);
            if (customerObj != null && !string.IsNullOrEmpty(customerObj.SharePoint_Id))
            {
                List<string> equipmentdSpIds = new List<string>();
                var equipments = eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && x.Customer_Id != null && x.Customer_Id == customerObj.Id);
                if (equipments != null && equipments.Count > 0)
                {
                    equipmentdSpIds = equipments.Select(x => x.SharePoint_Id).ToList();
                }
                result.SharePointMultiFolderItems = _sharePointServices.GetMultiFoldersItems(userId, customerObj.SharePoint_Id, equipmentdSpIds);
            }
            result.Fields = _sharePointServices.GetSelectedFields(userId);
            return result;
        }

        [HttpGet]
        [Route("get_expertise_documents_and_fields/{id}")]
        public ActionResult<List<SharePointItem>> GetExpertiseDocumentsAndFields(
            [FromServices] IDBRepository<Expertise> expertiseRepository,
            int id)
        {
            List<SharePointItem> result = new List<SharePointItem>();
            var expertiseObj = expertiseRepository.GetSingle(x => x.Id == id);
            if (expertiseObj != null && !string.IsNullOrEmpty(expertiseObj.SharePoint_Id))
            {
                result = _sharePointServices.GetFolderItems(userId, expertiseObj.SharePoint_Id);
            }
            return result;
        }

        [HttpGet]
        [Route("get_chemicallist_documents_and_fields/{id}")]
        public ActionResult<List<SharePointItem>> GetChemicalListDocumentsAndFields(
            [FromServices] IDBRepository<ChemicalList> chemicalListRepository,
            int id)
        {
            List<SharePointItem> result = new List<SharePointItem>();
            var expertiseObj = chemicalListRepository.GetSingle(x => x.Id == id);
            if (expertiseObj != null && !string.IsNullOrEmpty(expertiseObj.SharePoint_Id))
            {
                result = _sharePointServices.GetFolderItems(userId, expertiseObj.SharePoint_Id);
            }
            return result;
        }

        [HttpGet]
        [Route("get_hse_documents_and_fields")]
        public ActionResult<List<SharePointItem>> GetHSeDocumentsAndFields()
        {
            List<SharePointItem> result = new List<SharePointItem>();
            var baseFolderId = _sharePointFolderServices.findHseBaseFolderId();
            if (baseFolderId != null && !string.IsNullOrEmpty(baseFolderId))
            {
                result = _sharePointServices.GetFolderItems(userId, baseFolderId);
            }
            return result;
        }

        [HttpGet]
        [Route("get_document_versions/{id}")]
        public ActionResult<List<SharePointDocumentVersion>> GetDocumentVersions(string id)
        {
            return _sharePointServices.GetDocumentVersions(userId, id);
        }

        [HttpPost]
        [Route("create_folder")]
        public ActionResult<SharePointFolder> CreateFolder(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            SharePointCreateFolder model)
        {
            if (string.IsNullOrEmpty(model.Parent_Id))
            {
                var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
                if (setting != null)
                {
                    model.Parent_Id = setting.Crm_Base_Folder_Id;
                }
            }

            return _sharePointServices.CreateFolder(userId, model.Parent_Id, model.Name);
        }

        [HttpPut]
        [Route("rename")]
        public ActionResult<bool> Rename(SharePointFolder model)
        {
            return _sharePointServices.RenameFolder(userId, model.Id, model.Name);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public async Task<ActionResult<List<SharePointDocument>>> Upload(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            [FromServices]ISharePointFolderServices sharePointFolderServices,
            [FromServices]IDBRepository<Order> _orderRepo,
            [FromServices]IDBRepository<Customer> _customerRepo,
            [FromServices]IDBRepository<Equipment> _equipmentRepo,
            [FromServices] IDBRepository<ChemicalList> _chemicalListRepo,
            [FromServices] IDBRepository<Expertise> _expertiseRepo
            )
        {
            string parentId = string.Empty;
            var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (Request.Form.ContainsKey("parent_id"))
            {
                string value = Request.Form["parent_id"];
                if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
                {
                    parentId = Request.Form["parent_id"];
                }
                else
                {
                    if(Request.Form.ContainsKey("module") && Request.Form.ContainsKey("record_id"))
                    {
                        int module = Convert.ToInt32(Request.Form["module"]);
                        int recordId = Convert.ToInt32(Request.Form["record_id"]);
                        if (module == 1)//Customer
                        {
                            var obj = _customerRepo.GetSingle(x => x.Id == recordId);
                            if(obj != null)
                            {
                                obj = sharePointFolderServices.SyncCustomerFolder(obj);
                                _customerRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 2)//Order
                        {
                            var obj = _orderRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = sharePointFolderServices.SyncOrderFolder(obj);
                                _orderRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 3)//Equipment
                        {
                            var obj = _equipmentRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = sharePointFolderServices.SyncEquipmentFolder(obj);
                                _equipmentRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 4)//ChemicalList
                        {
                            var obj = _chemicalListRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = sharePointFolderServices.SyncChemicalListFolder(obj);
                                _chemicalListRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 5)//Expertise
                        {
                            var obj = _expertiseRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = sharePointFolderServices.SyncExpertiseFolder(obj);
                                _expertiseRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 6)// HSE
                        {
                            parentId = sharePointFolderServices.findHseBaseFolderId();
                        }    
                    }
                }
            }
            if (string.IsNullOrEmpty(parentId) && setting != null)
            {
                parentId = setting.Crm_Base_Folder_Id;
            }
            var formProperties = parsePropertiesFromForm(Request);

            //prepare sharepoint properties
            Dictionary<string, string> properties = prepareSharePointProperties(setting, formProperties);

            List<string> uploadedFiles = new List<string>();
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

                        uploadedFiles.Add(fullPath);
                    }
                }
            }

            return _sharePointServices.UploadFile(userId, parentId, uploadedFiles, properties);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_version")]
        public async Task<ActionResult<SharePointDocument>> UploadNewVersion(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo
            )
        {
            string parentId = string.Empty;
            string documentId = string.Empty;
            var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
            if (Request.Form.ContainsKey("parent_id"))
            {
                string value = Request.Form["parent_id"];
                if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
                {
                    parentId = Request.Form["parent_id"];
                }
                else
                {
                    if (setting != null)
                    {
                        parentId = setting.Crm_Base_Folder_Id;
                    }
                }
            }

            if (Request.Form.ContainsKey("document_id"))
            {
                string value = Request.Form["document_id"];
                if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
                {
                    documentId = Request.Form["document_id"];
                }
            }

            var formProperties = parsePropertiesFromForm(Request);

            //prepare sharepoint properties
            Dictionary<string, string> properties = prepareSharePointProperties(setting, formProperties);

            List<string> uploadedFiles = new List<string>();
            var files = Request.Form.Files;

            if (files != null && files.Count > 0)
            {
                var file = files[0];
                string storagePath = CommonHelper.GetTempFolderPath();
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (file.Length > 0)
                {
                    string filePath = _sharePointServices.GetFilePath(userId, documentId);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    return _sharePointServices.UploadFileVersion(userId, parentId, filePath, properties);
                }
            }
            return null;
            
        }

        [HttpPost]
        [Route("create_for_order")]
        public ActionResult<SharePointDocument> CreateForOrder(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            [FromServices]IDBRepository<DocumentTemplate> templatesRepo,
            [FromServices]IDocumentTemplateServices documentTemplateServices,
            [FromServices]ISharePointFolderServices sharePointFolderServices,
            [FromServices]IDBRepository<Order> orderRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {
            var templateObj = templatesRepo.GetSingle(x => x.Id == template_id);
            if (templateObj != null && !string.IsNullOrEmpty(templateObj.SharePoint_Id))
            {
                var filePath = _sharePointServices.DownloadFile(userId, templateObj.SharePoint_Id);

                //do the template filling action here
                var record = orderRepository.GetSingle(x => x.Id == parent_id);
                if (record != null)
                {
                    var values = CommonHelper.ToDictionary<object>(record);
                    foreach (var item in properties)
                    {
                        if (!values.ContainsKey(item.Key))
                        {
                            values[item.Key] = item.Value;
                        }
                    }
                    documentTemplateServices.ApplyTemplateValues(filePath, values);
                }
                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = sharePointFolderServices.SyncOrderFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                //upload the file now
                var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
                Dictionary<string, string> sp_properties = PrepareSharePointProperties(setting, properties);
                var uploadedFiles = _sharePointServices.UploadFile(userId, sharepointId, new List<string> { filePath }, sp_properties);
                if (uploadedFiles != null && uploadedFiles.Count > 0)
                {
                    return uploadedFiles[0];
                }
                else
                {
                    throw new Exception("No document created, something went wrong!");
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_customer")]
        public ActionResult<SharePointDocument> CreateForCustomer(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            [FromServices]IDBRepository<DocumentTemplate> templatesRepo,
            [FromServices]IDocumentTemplateServices documentTemplateServices,
            [FromServices]IDBRepository<Customer> customerRepository,
            [FromServices]ISharePointFolderServices sharePointFolderServices,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var templateObj = templatesRepo.GetSingle(x => x.Id == template_id);
            if (templateObj != null && !string.IsNullOrEmpty(templateObj.SharePoint_Id))
            {
                var filePath = _sharePointServices.DownloadFile(userId, templateObj.SharePoint_Id);

                //do the template filling action here
                var record = customerRepository.GetSingle(x => x.Id == parent_id);
                if (record != null)
                {
                    var values = CommonHelper.ToDictionary<object>(record);
                    foreach (var item in properties)
                    {
                        if (!values.ContainsKey(item.Key))
                        {
                            values[item.Key] = item.Value;
                        }
                    }
                    documentTemplateServices.ApplyTemplateValues(filePath, values);
                }
                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = sharePointFolderServices.SyncCustomerFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                //upload the file now
                var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
                Dictionary<string, string> sp_properties = PrepareSharePointProperties(setting, properties);
                var uploadedFiles = _sharePointServices.UploadFile(userId, sharepointId, new List<string> { filePath }, sp_properties);
                if (uploadedFiles != null && uploadedFiles.Count > 0)
                {
                    return uploadedFiles[0];
                }
                else
                {
                    throw new Exception("No document created, something went wrong!");
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_equipments")]
        public ActionResult<SharePointDocument> CreateForEquipment(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            [FromServices]IDBRepository<DocumentTemplate> templatesRepo,
            [FromServices]IDocumentTemplateServices documentTemplateServices,
            [FromServices]IDBRepository<Equipment> equipmentRepository,
            [FromServices]ISharePointFolderServices sharePointFolderServices,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var templateObj = templatesRepo.GetSingle(x => x.Id == template_id);
            if (templateObj != null && !string.IsNullOrEmpty(templateObj.SharePoint_Id))
            {
                var filePath = _sharePointServices.DownloadFile(userId, templateObj.SharePoint_Id);
                //upload the file now
                var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
                Dictionary<string, string> sp_properties = PrepareSharePointProperties(setting, properties);

                //do the template filling action here
                var record = equipmentRepository.GetSingle(x => x.Id == parent_id);
                if (record != null)
                {
                    var values = CommonHelper.ToDictionary<object>(record);

                    foreach (var item in properties)
                    {
                        if (!values.ContainsKey(item.Key))
                        {
                            values[item.Key] = item.Value;
                        }
                    }

                    documentTemplateServices.ApplyTemplateValues(filePath, values);
                }
                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = sharePointFolderServices.SyncEquipmentFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }
                
                var uploadedFiles = _sharePointServices.UploadFile(userId, sharepointId, new List<string> { filePath }, sp_properties);
                if (uploadedFiles != null && uploadedFiles.Count > 0)
                {
                    return uploadedFiles[0];
                }
                else
                {
                    throw new Exception("No document created, something went wrong!");
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_doc_meta_data/{id}")]
        public ActionResult<SharePointDocument> UpdateDocument(
            [FromServices]IDBRepository<SharePointSetting> sharePointSettingRepo,
            string id, SharePointUpdateMetaDataModel model)
        {
            var setting = sharePointSettingRepo.GetSingle(x => x.Id != 0);
            //prepare sharepoint properties

            string parent_id = model.parent_id;
            var parameters = new List<SharePointPropertySaveModel>();
            if (!string.IsNullOrEmpty(model.properties))
            {
                parameters = JsonConvert.DeserializeObject<List<SharePointPropertySaveModel>>(model.properties);
            }
            //prepare sharepoint properties
            Dictionary<string, string> properties = prepareSharePointProperties(setting, parameters);

            SharePointDocument sharePointDoc = _sharePointServices.UpdateDocumentMetaData(userId, id, properties);

            return sharePointDoc;
        }

        [HttpGet]
        [Route("download/{id}")]
        public ActionResult<string> Download(string id)//file id
        {
            string filePath = _sharePointServices.DownloadFile(userId, id);
            return Path.GetFileName(filePath);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public ActionResult<bool> Delete(string id)
        {
            return _sharePointServices.Delete(userId, id);
        }

        [HttpPost]
        [Route("search")]
        public ActionResult<List<SharePointSearchResult>> Search(SharePointSearchModel searchModel)
        {
            return _sharePointServices.Search(userId, searchModel.term, searchModel.path, searchModel.onlyDocument);
        }

        [HttpGet]
        [Route("get_recent_modified_documents")]
        public ActionResult<List<SharePointSearchResult>> GetRecentlyModifiedDocuments()
        {
            return _sharePointServices.GetRecentlyEditedDocuments(userId);
        }

        #region PrivateMethods

        private Dictionary<string, string> PrepareSharePointProperties(SharePointSetting setting, Dictionary<string, string> parameters)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>();
            if (parameters != null && setting != null && !string.IsNullOrEmpty(setting.Properties))
            {
                List<string> sp_properties = JsonConvert.DeserializeObject<List<string>>(setting.Properties);

                if (sp_properties != null && sp_properties.Count > 0)
                {
                    foreach (var sp_prop in sp_properties)
                    {
                        if (parameters.ContainsKey(sp_prop))
                        {
                            string prop_value = parameters[sp_prop];
                            if (prop_value != null)
                            {
                                properties.Add(sp_prop, prop_value);
                            }
                        }
                    }
                }
            }
            return properties;
        }

        private Dictionary<string, string> prepareSharePointProperties(SharePointSetting setting, List<SharePointPropertySaveModel> formProperties)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>();

            if (setting != null && !string.IsNullOrEmpty(setting.Properties))
            {
                List<string> sp_properties = JsonConvert.DeserializeObject<List<string>>(setting.Properties);

                if (sp_properties != null && sp_properties.Count > 0)
                {
                    foreach (var sp_prop in sp_properties)
                    {
                        var propObj = formProperties.FirstOrDefault(x => x.Name == sp_prop);
                        if (propObj != null)
                        {
                            properties.Add(propObj.Name, propObj.Value);
                        }
                    }
                }
            }
            return properties;
        }

        private Dictionary<string, string> prepareSharePointPropertiesForHeader(SharePointSetting setting, List<SharePointPropertySaveModel> formProperties)
        {
            Dictionary<string, string> properties = new Dictionary<string, string>();
            if (setting != null && !string.IsNullOrEmpty(setting.Properties))
            {
                List<string> sp_properties = JsonConvert.DeserializeObject<List<string>>(setting.Properties);

                if (sp_properties != null && sp_properties.Count > 0)
                {
                    foreach (var sp_prop in sp_properties)
                    {
                        var propObj = formProperties.FirstOrDefault(x => x.Name == sp_prop);
                        if (propObj != null)
                        {
                            if (propObj.Type == 20)//user type
                            {
                                properties.Add(propObj.Name, propObj.Label);
                            }
                            else
                            {
                                properties.Add(propObj.Name, propObj.Value);
                            }
                        }
                    }
                }
            }

            return properties;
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

        #endregion
    }
}