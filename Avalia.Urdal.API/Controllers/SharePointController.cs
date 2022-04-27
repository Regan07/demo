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
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly ISharePointFolderServices _sharePointFolderServices;
        private readonly IDBRepository<DocumentTemplate> _documentTemplateRepository;
        private readonly IDBRepository<SharePointSetting> _sharepointSettingRepository;
        private readonly ISpireDocServices _spireDocServices;
        private readonly IAuthServices _authServices;
        private int userId = 0;

        public SharePointController(ISharePointGraphServices sharePointGraphServices,
            ISharePointFolderServices sharePointFolderServices,
            IDBRepository<DocumentTemplate> documentTemplateRepository,
            IDBRepository<SharePointSetting> sharepointSettingRepository,
            ISpireDocServices spireDocServices,
            IAuthServices authServices)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _sharePointGraphServices = sharePointGraphServices;
            _documentTemplateRepository = documentTemplateRepository;
            _sharepointSettingRepository = sharepointSettingRepository;
            _spireDocServices = spireDocServices;
            _authServices = authServices;
            userId = _authServices.GetUserId();

            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(), DateTime.Now.AddHours(-1), null);
        }

        [HttpGet]
        [Route("test_sp")]
        public ActionResult<List<SharePointFolder>> TestSP()
        {
            _sharePointGraphServices.GetAllFields();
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
            return _sharePointGraphServices.GetAllFields();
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
            result.BaseFolder = _sharePointGraphServices.GetBaseFolder();
            result.Fields = _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpGet]
        [Route("get_root_folders")]
        public ActionResult<List<SharePointFolder>> GetRootFolders()
        {
            return _sharePointGraphServices.GetRootFolders();
        }

        [HttpGet]
        [Route("get_sites")]
        public ActionResult<List<SharePointSite>> GetSites()
        {
            return _sharePointGraphServices.GetSites();
        }

        [HttpGet]
        [Route("get_children_folders/{id}")]
        public ActionResult<List<SharePointFolder>> GetFolders(string id)
        {
            return _sharePointGraphServices.GetChildrenFolders(id);
        }

        [HttpGet]
        [Route("get_users")]
        public ActionResult<List<SharePointUser>> GetUsers()
        {
            return _sharePointGraphServices.GetUsers(); ;
        }

        [HttpGet]
        [Route("get_not_registered_users")]
        public ActionResult<List<SharePointUser>> GetAvailableUsers(
            [FromServices] IDBRepository<User> userRepository
            )
        {
            var allUsers = userRepository.GetMultiple(x => x.Is_Employee != null && (bool)x.Is_Employee);
            var usernames = allUsers.Select(x => x.UserName);
            var spUsers = _sharePointGraphServices.GetUsers();
            if (usernames != null && usernames.Count() > 0)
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
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointDocument>();
            }
            return _sharePointGraphServices.GetChildrenDocuments(id);
        }

        [HttpGet]
        [Route("get_all_folder_items/{id}")]
        public ActionResult<List<SharePointItem>> GetAllFolderItems(string id)
        {
            return _sharePointGraphServices.GetFolderItems(id);
        }

        [HttpGet]
        [Route("get_all_folder_items_and_fields/{id}")]
        public ActionResult<SharePointItemsAndFields> GetAllFolderItemsAndFields(string id)
        {
            SharePointItemsAndFields result = new SharePointItemsAndFields();
            result.Items = _sharePointGraphServices.GetFolderItems(id);
            result.Fields = _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpGet]
        [Route("get_subfolder_items/{id}")]
        public ActionResult<List<SharePointItem>> GetSubfolderFolderItems(string id)
        {
            return _sharePointGraphServices.GetFolderItems(id);
        }

        [HttpGet]
        [Route("get_documents_and_fields/{id}")]
        public ActionResult<SharePointDocumentsAndFields> GetDocumentsAndFields(string id)
        {
            SharePointDocumentsAndFields result = new SharePointDocumentsAndFields();
            result.Documents = _sharePointGraphServices.GetChildrenDocuments(id);
            result.Fields = _sharePointGraphServices.GetSelectedFields();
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
            if (orderObj != null && !string.IsNullOrEmpty(orderObj.SharePoint_Id))
            {
                List<string> equipmentdSpIds = new List<string>();
                var relatedEquipments = orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                if (relatedEquipments != null && relatedEquipments.Count > 0)
                {
                    var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                    var equipments = eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && equipmentIds.Contains(x.Id));
                    if (equipments != null && equipments.Count > 0)
                    {
                        equipmentdSpIds = equipments.Select(x => x.SharePoint_Id).ToList();
                    }
                }
                result.SharePointMultiFolderItems = _sharePointGraphServices.GetMultiFoldersItems(orderObj.SharePoint_Id, equipmentdSpIds);
            }

            result.Fields = _sharePointGraphServices.GetSelectedFields();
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
                result.SharePointMultiFolderItems = _sharePointGraphServices.GetMultiFoldersItems(customerObj.SharePoint_Id, equipmentdSpIds);
            }
            result.Fields = _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpGet]
        [Route("get_hse_base_folder_sharepointid")]
        public string GetHSeDocumentsAndFields()
        {
            List<SharePointItem> result = new List<SharePointItem>();
            var baseFolderId = _sharePointFolderServices.findHseBaseFolderId();
            return baseFolderId;
        }

        [HttpGet]
        [Route("get_document_versions/{id}")]
        public ActionResult<List<SharePointDocumentVersion>> GetDocumentVersions(string id)
        {
            return _sharePointGraphServices.GetDocumentVersions(id);
        }

        [HttpPost]
        [Route("create_folder")]
        public ActionResult<SharePointFolder> CreateFolder(
            [FromServices] IDBRepository<Order> _orderRepo,
            [FromServices] IDBRepository<Customer> _customerRepo,
            [FromServices] IDBRepository<Equipment> _equipmentRepo,
            [FromServices] IDBRepository<Building> _buildingRepo,
            [FromServices] IDBRepository<ChemicalList> _chemicalListRepo,
            [FromServices] IDBRepository<Expertise> _expertiseRepo,
            [FromServices] IDBRepository<User> _usersRepo,
            [FromServices] IDBRepository<Offer> _offersRepo,
            [FromServices] IDBRepository<Project> _projectsRepo,
            [FromServices] IDBRepository<Event> _eventsRepo,
            SharePointCreateFolder model)
        {
            string parentId = model.Parent_Id;
            if (string.IsNullOrEmpty(parentId))
            {
                int module = model.module;
                int recordId = model.record_id;
                if (module == 1)//Customer
                {
                    var obj = _customerRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncCustomerFolder(obj);
                        _customerRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 2)//Order
                {
                    var obj = _orderRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncOrderFolder(obj);
                        _orderRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 3)//Equipment
                {
                    var obj = _equipmentRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncEquipmentFolder(obj);
                        _equipmentRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 4)//Offer
                {
                    var obj = _offersRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncOfferFolder(obj);
                        _offersRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 5)//Project
                {
                    var obj = _projectsRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncProjectFolder(obj);
                        _projectsRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 6)//Employee
                {
                    var obj = _usersRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncEmployeeFolder(obj);
                        _usersRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 7)//Building
                {
                    var obj = _buildingRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncBuildingFolder(obj);
                        _buildingRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 8)//Event
                {
                    var obj = _eventsRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncEventsFolder(obj);
                        _eventsRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 9)//ChemicalList
                {
                    var obj = _chemicalListRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncChemicalListFolder(obj);
                        _chemicalListRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 10)//Expertise
                {
                    var obj = _expertiseRepo.GetSingle(x => x.Id == recordId);
                    if (obj != null)
                    {
                        obj = _sharePointFolderServices.SyncExpertiseFolder(obj);
                        _expertiseRepo.Update(obj);
                        parentId = obj.SharePoint_Id;
                    }
                }
                else if (module == 11)// HSE
                {
                    parentId = _sharePointFolderServices.findHseBaseFolderId();
                }

                if (string.IsNullOrEmpty(parentId))
                {
                    var setting = _sharepointSettingRepository.GetSingle(x => x.Id != 0);
                    if (setting != null)
                    {
                        parentId = setting.Crm_Base_Folder_Id;
                    }
                }
            }

            return _sharePointGraphServices.CreateFolder(parentId, model.Name);
        }

        [HttpPost]
        [Route("create_from_template")]
        public ActionResult<bool> CreateTemplate(SharePointCreateFromTemplateModel model)
        {
            _sharePointGraphServices.CopyFolder(model.TemplateId, model.FolderId);
            return true;
        }

        [HttpPut]
        [Route("rename")]
        public ActionResult<bool> Rename(SharePointFolder model)
        {
            return _sharePointGraphServices.RenameFolder(model.Id, model.Name);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public async Task<ActionResult<List<SharePointDocument>>> Upload(
            [FromServices] IDBRepository<Order> _orderRepo,
            [FromServices] IDBRepository<Customer> _customerRepo,
            [FromServices] IDBRepository<Equipment> _equipmentRepo,
            [FromServices] IDBRepository<Building> _buildingRepo,
            [FromServices] IDBRepository<ChemicalList> _chemicalListRepo,
            [FromServices] IDBRepository<Expertise> _expertiseRepo,
            [FromServices] IDBRepository<User> _usersRepo,
            [FromServices] IDBRepository<Offer> _offersRepo,
            [FromServices] IDBRepository<Project> _projectsRepo,
            [FromServices] IDBRepository<Event> _eventsRepo
            )
        {
            string parentId = string.Empty;
            var setting = _sharepointSettingRepository.GetSingle(x => x.Id != 0);
            if (Request.Form.ContainsKey("parent_id"))
            {
                string value = Request.Form["parent_id"];
                if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
                {
                    parentId = Request.Form["parent_id"];
                }
                else
                {
                    if (Request.Form.ContainsKey("module") && Request.Form.ContainsKey("record_id"))
                    {
                        int module = Convert.ToInt32(Request.Form["module"]);
                        int recordId = Convert.ToInt32(Request.Form["record_id"]);
                        if (module == 1)//Customer
                        {
                            var obj = _customerRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncCustomerFolder(obj);
                                _customerRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 2)//Order
                        {
                            var obj = _orderRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncOrderFolder(obj);
                                _orderRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 3)//Equipment
                        {
                            var obj = _equipmentRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncEquipmentFolder(obj);
                                _equipmentRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 4)//Offer
                        {
                            var obj = _offersRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncOfferFolder(obj);
                                _offersRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 5)//Project
                        {
                            var obj = _projectsRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncProjectFolder(obj);
                                _projectsRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 6)//Employee
                        {
                            var obj = _usersRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncEmployeeFolder(obj);
                                _usersRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 7)//Building
                        {
                            var obj = _buildingRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncBuildingFolder(obj);
                                _buildingRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 8)//Event
                        {
                            var obj = _eventsRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncEventsFolder(obj);
                                _eventsRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 9)//ChemicalList
                        {
                            var obj = _chemicalListRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncChemicalListFolder(obj);
                                _chemicalListRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 10)//Expertise
                        {
                            var obj = _expertiseRepo.GetSingle(x => x.Id == recordId);
                            if (obj != null)
                            {
                                obj = _sharePointFolderServices.SyncExpertiseFolder(obj);
                                _expertiseRepo.Update(obj);
                                parentId = obj.SharePoint_Id;
                            }
                        }
                        else if (module == 11)// HSE
                        {
                            parentId = _sharePointFolderServices.findHseBaseFolderId();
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
            Dictionary<string, object> properties = prepareSharePointProperties(setting, formProperties);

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

            return _sharePointGraphServices.UploadFile(parentId, uploadedFiles, properties);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_version")]
        public async Task<ActionResult<SharePointDocument>> UploadNewVersion(
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepo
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
            Dictionary<string, object> properties = prepareSharePointProperties(setting, formProperties);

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
                    string filePath = _sharePointGraphServices.GetFilePath(documentId);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var result = _sharePointGraphServices.UploadFile(parentId, new List<string> { filePath }, properties);
                    if (result != null && result.Count > 0)
                    {
                        return result[0];
                    }
                    else
                    {
                        throw new Exception("Something went wrong!");
                    }
                }
            }
            return null;
        }

        [HttpPost]
        [Route("create_for_order")]
        public ActionResult<SharePointDocument> CreateForOrder(
            [FromServices] IDBRepository<Order> orderRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {
            var record = orderRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncOrderFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_customer")]
        public ActionResult<SharePointDocument> CreateForCustomer(
            [FromServices] IDBRepository<Customer> customerRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {
            
            var record = customerRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncCustomerFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        private SharePointDocument createFileFromTemplate(int template_id, string parentFolderId, Dictionary<string, string> properties, Dictionary<string, object> moduleFieldValues)
        {
            var templateObj = _documentTemplateRepository.GetSingle(x => x.Id == template_id);
            if (templateObj != null && !string.IsNullOrEmpty(templateObj.SharePoint_Id))
            {
                var filePath = _sharePointGraphServices.DownloadFile(templateObj.SharePoint_Id);

                //do the template filling action here
                _spireDocServices.ReplaceDocPlaceholdersWithValues(filePath, moduleFieldValues);

                //upload the file now
                var setting = _sharepointSettingRepository.GetSingle(x => x.Id != 0);
                Dictionary<string, object> sp_properties = PrepareSharePointProperties(setting, properties);
                var uploadedFiles = _sharePointGraphServices.UploadFile(parentFolderId, new List<string> { filePath }, sp_properties);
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
                throw new Exception("No such template is found!");
            }
        }

        [HttpPost]
        [Route("create_for_equipments")]
        public ActionResult<SharePointDocument> CreateForEquipment(
            [FromServices] IDBRepository<Equipment> equipmentRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = equipmentRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncEquipmentFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_offer")]
        public ActionResult<SharePointDocument> CreateForOffer(
            [FromServices] IDBRepository<Offer> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncOfferFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_project")]
        public ActionResult<SharePointDocument> CreateForProject(
            [FromServices] IDBRepository<Project> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncProjectFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_employee")]
        public ActionResult<SharePointDocument> CreateForEmployee(
            [FromServices] IDBRepository<User> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncEmployeeFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_building")]
        public ActionResult<SharePointDocument> CreateForBuilding(
            [FromServices] IDBRepository<Building> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncBuildingFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_event_report")]
        public ActionResult<SharePointDocument> CreateForEventReport(
            [FromServices] IDBRepository<Event> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncEventsFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_chemical_list")]
        public ActionResult<SharePointDocument> CreateForChemicalList(
            [FromServices] IDBRepository<ChemicalList> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncChemicalListFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("create_for_expertise")]
        public ActionResult<SharePointDocument> CreateForExpertise(
            [FromServices] IDBRepository<Expertise> dbRepository,
            int parent_id, int template_id, string folder_id,
            [FromBody] Dictionary<string, string> properties)
        {

            var record = dbRepository.GetSingle(x => x.Id == parent_id);
            if (record != null)
            {
                //do the template filling action here
                var values = CommonHelper.ToDictionary<object>(record);
                foreach (var item in properties)
                {
                    if (!values.ContainsKey(item.Key))
                    {
                        values[item.Key] = item.Value;
                    }
                }

                if (string.IsNullOrEmpty(record.SharePoint_Id))
                {
                    record = _sharePointFolderServices.SyncExpertiseFolder(record);
                }

                string sharepointId = folder_id;
                if (string.IsNullOrEmpty(sharepointId))
                {
                    sharepointId = record.SharePoint_Id;
                }

                return createFileFromTemplate(template_id, sharepointId, properties, values);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_doc_meta_data/{id}")]
        public ActionResult<SharePointDocument> UpdateDocument(
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepo,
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
            Dictionary<string, object> properties = prepareSharePointProperties(setting, parameters);

            SharePointDocument sharePointDoc = _sharePointGraphServices.UpdateDocumentMetaData(id, properties);

            return sharePointDoc;
        }

        [HttpGet]
        [Route("get_file_directory/{file_sharepoint_id}")]
        public ActionResult<string> GetFilePath(string file_sharepoint_id)//file id
        {
            var result = string.Empty;
            var baseFolder = _sharePointGraphServices.GetBaseFolder();
            if (baseFolder != null)
            {
                var baseFolderUrl = baseFolder.WebUrl;
                var uri = new Uri(baseFolderUrl);

                var noLastSegment = string.Format("{0}://{1}", uri.Scheme, uri.Authority);

                for (int i = 0; i < uri.Segments.Length - 1; i++)
                {
                    noLastSegment += uri.Segments[i];
                }

                noLastSegment = noLastSegment.Trim("/".ToCharArray()); // remove trailing `/`
                var fileObj = _sharePointGraphServices.GetParentFolderOfDocument(file_sharepoint_id);
                if (fileObj != null)
                {
                    result = noLastSegment + fileObj.ParentPath;
                }

            }

            return result;
        }

        [HttpGet]
        [Route("download/{id}")]
        public ActionResult<string> Download(string id)//file id
        {
            string filePath = _sharePointGraphServices.DownloadFile(id);
            return Path.GetFileName(filePath);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public ActionResult<bool> Delete(string id)
        {
            return _sharePointGraphServices.Delete(id);
        }

        [HttpPost]
        [Route("search")]
        public ActionResult<List<SharePointSearchResult>> Search(SharePointSearchModel searchModel)
        {
            return _sharePointGraphServices.Search(searchModel.term, searchModel.path, searchModel.onlyDocument);
        }

        [HttpGet]
        [Route("get_recent_modified_documents")]
        public ActionResult<List<SharePointSearchResult>> GetRecentlyModifiedDocuments()
        {
            int limit = 10;
            return _sharePointGraphServices.GetRecentlyEditedDocuments(limit);
        }

        #region PrivateMethods

        private Dictionary<string, object> PrepareSharePointProperties(SharePointSetting setting, Dictionary<string, string> parameters)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>();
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

        private Dictionary<string, object> prepareSharePointProperties(SharePointSetting setting, List<SharePointPropertySaveModel> formProperties)
        {
            Dictionary<string, object> properties = new Dictionary<string, object>();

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