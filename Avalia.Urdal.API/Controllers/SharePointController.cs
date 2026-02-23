using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using static MsgReader.Outlook.Storage;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SharePointController : ControllerBase
    {
        private readonly ISharePointGraphServices _sharePointGraphServices;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IModuleServices _moduleServices;
        private readonly IDBRepository<DocumentTemplate> _documentTemplateRepository;
        private readonly IDBRepository<SharePointSetting> _sharepointSettingRepository;
        private readonly ISpireDocServices _spireDocServices;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private int userId = 0;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;

        public SharePointController(ISharePointGraphServices sharePointGraphServices,
            IModuleFolderServices moduleFolderServices,
            IModuleServices moduleServices,
            IDBRepository<DocumentTemplate> documentTemplateRepository,
            IDBRepository<SharePointSetting> sharepointSettingRepository,
            ISpireDocServices spireDocServices,
            IConfiguration configuration,
            IAuthServices authServices,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration)
        {
            _moduleFolderServices = moduleFolderServices;
            _moduleServices = moduleServices;
            _sharePointGraphServices = sharePointGraphServices;
            _documentTemplateRepository = documentTemplateRepository;
            _sharepointSettingRepository = sharepointSettingRepository;
            _spireDocServices = spireDocServices;
            _authServices = authServices;
            _configuration = configuration;
            userId = _authServices.GetUserId();
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;

            //delete temp files older than 1 hr
            CommonHelper.DeleteTempFiles(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), DateTime.Now.AddHours(-1), null, _authServices.GetDomain());
        }

        [HttpGet]
        [Route("test_sp")]
        public ActionResult<List<SharePointFolder>> TestSP()
        {
            _sharePointGraphServices.GetAllFields();
            return null;
        }

        [HttpGet]
        [Route("get_all_fields")]
        public async Task<List<SharePointField>> GetFields()
        {
            return await _sharePointGraphServices.GetAllFields();
        }

        /* [HttpGet]
         [Route("get_selected_fields")]
         public ActionResult<List<SharePointField>> GetSelectedFields()
         {
             return _sharePointServices.GetSelectedFields(userId);
         }*/

        [HttpGet]
        [Route("get_base_folder_and_fields")]
        public async Task<ActionResult<SharePointBaseFolderAndFields>> GetBaseFolder()
        {
            SharePointBaseFolderAndFields result = new SharePointBaseFolderAndFields();
            result.BaseFolder = await _sharePointGraphServices.GetBaseFolder();
            result.Fields = await _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpGet]
        [Route("get_root_folders")]
        public async Task<ActionResult<List<SharePointFolder>>> GetRootFolders()
        {
            return await _sharePointGraphServices.GetRootFolders();
        }

        [HttpGet]
        [Route("get_sites")]
        public async Task<ActionResult<List<SharePointSite>>> GetSites()
        {
            return await _sharePointGraphServices.GetSites();
        }

        [HttpGet]
        [Route("get_children_folders/{id}")]
        public async Task<ActionResult<List<SharePointFolder>>> GetFolders(string id)
        {
            return await _sharePointGraphServices.GetChildrenFolders(id);
        }

        [HttpGet]
        [Route("get_users")]
        public async Task<List<SharePointUser>> GetUsers()
        {
            return await _sharePointGraphServices.GetUsers();
        }

        [HttpGet]
        [Route("get_groups")]
        public async Task<List<SharePointGroup>> GetGroups()
        {
            return await _sharePointGraphServices.GetGroups();
        }

        [HttpGet]
        [Route("get_people")]
        public async Task<List<SharePointPeople>> GetPeople(string searchTerm)
        {
            return await _sharePointGraphServices.GetPeople(searchTerm);
        }

        [HttpGet]
        [Route("get_not_registered_users")]
        public async Task<ActionResult<List<SharePointUser>>> GetAvailableUsers(
            [FromServices] IDBRepository<User> userRepository)
        {
            var allUsers = await userRepository.GetMultiple(x => x.Is_Employee != null && (bool)x.Is_Employee);
            var usernames = allUsers.Select(x => x.UserName);
            var spUsers = await _sharePointGraphServices.GetUsers();
            if (usernames != null && usernames.Count() > 0)
            {
                spUsers = spUsers.Where(x => !usernames.Contains(x.Email)).ToList();
            }
            return spUsers;
        }

        [HttpGet]
        [Route("get_children_documents/{id}")]
        public async Task<ActionResult<List<SharePointDocument>>> GetDocuments(
            string id)
        {
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointDocument>();
            }
            return await _sharePointGraphServices.GetChildrenDocuments(id);
        }

        [HttpGet]
        [Route("get_children_documents_from_all_layers/{id}")]
        public async Task<ActionResult<List<SharePointDocument>>> GetDocumentsFromAllLayers(
            string id)
        {
            if (string.IsNullOrEmpty(id) || id == "null")
            {
                return new List<SharePointDocument>();
            }

            return await _sharePointGraphServices.GetDocumentsFromAllFolderLayers(id, new List<SharePointDocument>());
        }

        [HttpGet]
        [Route("get_all_folder_items/{id}")]
        public async Task<ActionResult<List<SharePointItem>>> GetAllFolderItems(string id)
        {
            return await _sharePointGraphServices.GetFolderItems(id);
        }

        [HttpGet]
        [Route("get_all_folder_items_and_fields/{id}")]
        public async Task<ActionResult<SharePointItemsAndFields>> GetAllFolderItemsAndFields(
            [FromServices] IDBRepository<CommonSetting> commonSettingRepo,
            string id, bool fromCustomerPortal)
        {

            SharePointItemsAndFields result = new SharePointItemsAndFields();
            var accessToParent = false;

            var commonSettingObj = await commonSettingRepo.GetSingle(x => x.Id != 0);
            if (commonSettingObj != null && commonSettingObj.Show_All_Files_To_CustomerPortal == true)
            {
                accessToParent = true;
            }

            result.Items = await _sharePointGraphServices.GetFolderItems(id, null, null, fromCustomerPortal, accessToParent);
            result.Fields = await _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpPost]
        [Route("get_subfolder_items/{id}")]
        public async Task<ActionResult<List<SharePointItem>>> GetSubfolderFolderItems(
            [FromBody] SharePointParentIds sharePointParentIds,
            [FromServices] IDBRepository<OpenDocument> orderDocupmentRepository,
            [FromServices] IDBRepository<CommonSetting> commonSettingRepo,
            [FromServices] IDBRepository<SharePointSetting> sharepointSettingSettingRepo,
            string id, string sortColumn, string sortOrder, bool fromCustomerPortal)
        {
            var sharepointIds = new List<string>();

            if (id == "-1")
            {
                
            }

            if (sharePointParentIds != null && sharePointParentIds.ParentIds != null && sharePointParentIds.ParentIds.Any())
            {
                sharepointIds.AddRange(sharePointParentIds.ParentIds);
                sharepointIds.Add(id);
            }

            var accessToParent = true;

            var commonSettingObj = await commonSettingRepo.GetSingle(x => x.Id != 0);
            if (commonSettingObj != null && commonSettingObj.Show_All_Files_To_CustomerPortal == true)
            {
                accessToParent = true;
            }
            else
            {
                var openDocuments = await orderDocupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId) && x.ShowInCustomerPortal == true);
                var openDocumentSharepointIds = openDocuments.Select(x => x.SharePointId).ToList();
                accessToParent = sharepointIds != null && sharepointIds.Any(id => openDocumentSharepointIds.Contains(id));
            }

            return await _sharePointGraphServices.GetFolderItems(id, sortColumn, sortOrder, fromCustomerPortal, accessToParent);
        }

        [HttpGet]
        [Route("get_documents_and_fields/{id}")]
        public async Task<ActionResult<SharePointDocumentsAndFields>> GetDocumentsAndFields(string id)
        {
            SharePointDocumentsAndFields result = new SharePointDocumentsAndFields();
            result.Documents = await _sharePointGraphServices.GetChildrenDocuments(id);
            result.Fields = await _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        [HttpGet]
        [Route("get_order_documents_and_fields/{id}")]
        public async Task<ActionResult<SharePointMultiItemsAndFields>> GetOrderDocumentsAndFields(
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            int id, string sortOrder, string sortColumn)
        {
            SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
            var orderObj = await orderRepository.GetById(id);
            

            if (orderObj != null && !string.IsNullOrEmpty(orderObj.SharePoint_Id))
            {
                List<string> equipmentdSpIds = new List<string>();
                result.SharePointMultiFolderItems = await _sharePointGraphServices.GetMultiFoldersItems(orderObj.SharePoint_Id, equipmentdSpIds, sortColumn, sortOrder);
            }

            result.Fields = await _sharePointGraphServices.GetSelectedFields();
            return result;
        }

        //[HttpGet]
        //[Route("get_production_order_documents_and_fields/{id}")]
        //public async Task<ActionResult<SharePointMultiItemsAndFields>> GetProductionOrderDocumentsAndFieldsAsync(
        //    [FromServices] IModuleFolderServices sharePointFolderServices,
        //    [FromServices] IDBRepository<ProductionOrder> productionOrderRepository,
        //    int id, string sortOrder, string sortColumn)
        //{
        //    SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
        //    var productionObj = await productionOrderRepository.GetById(id);
        //    if (productionObj != null && !string.IsNullOrEmpty(productionObj.SharePoint_Id))
        //    {
        //        List<string> spIds = new List<string>();
        //        result.SharePointMultiFolderItems = await _sharePointGraphServices.GetMultiFoldersItems(productionObj.SharePoint_Id, spIds, sortColumn, sortOrder);

        //    }
        //    result.Fields = await _sharePointGraphServices.GetSelectedFields();
        //    return result;
        //}

        //[HttpGet]
        //[Route("get_offer_documents_and_fields/{id}")]
        //public async Task<ActionResult<SharePointMultiItemsAndFields>> GetOfferDocumentsAndFields(
        //    [FromServices] IDBRepository<Offer> offerRepository,
        //    [FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
        //    [FromServices] IDBRepository<Equipment> eqiupmentRepository,
        //    int id, string sortOrder, string sortColumn)
        //{
        //    SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
        //    var offerObj = await offerRepository.GetById(id);
        //    if (offerObj != null && !string.IsNullOrEmpty(offerObj.SharePoint_Id))
        //    {
        //        List<string> equipmentdSpIds = new List<string>();
        //        result.SharePointMultiFolderItems = await _sharePointGraphServices.GetMultiFoldersItems(offerObj.SharePoint_Id, equipmentdSpIds, sortColumn, sortOrder);
        //    }

        //    result.Fields = await _sharePointGraphServices.GetSelectedFields();
        //    return result;
        //}

        [HttpGet]
        [Route("get_customer_documents_and_fields/{id}")]
        public async Task<ActionResult<SharePointMultiItemsAndFields>> GetCustomerDocumentsAndFields(
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            int id, string sortOrder, string sortColumn)
        {
            SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields();
            var customerObj = await customerRepository.GetById(id);
            if (customerObj != null && !string.IsNullOrEmpty(customerObj.SharePoint_Id))
            {
                List<string> equipmentdSpIds = new List<string>();
                result.SharePointMultiFolderItems = await _sharePointGraphServices.GetMultiFoldersItems(customerObj.SharePoint_Id, equipmentdSpIds, sortColumn, sortOrder);
            }
            result.Fields = await _sharePointGraphServices.GetSelectedFields();
            return result;
        }




        [HttpGet]
        [Route("get_related_record_documents/{module_id}/{id}")]
        public async Task<ActionResult<SharePointMultiItemsAndFields>> GetRelatedRecordDocuments(
            [FromServices] IDBRepository<Customer> customerRepository,
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            int id, int module_id, string sortOrder, string sortColumn)
        {
            List<string> relatedRecordFolderIds = new List<string>();
            switch (module_id)
            {
                case (int)ModuleIdConstants.CUSTOMER:
                    {
                        var customerObj = await customerRepository.GetById(id);
                        if (customerObj != null)
                        {
                            var equipments = await eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && x.Customer_Id != null && x.Customer_Id == customerObj.Id);
                            if (equipments != null && equipments.Any())
                            {
                                relatedRecordFolderIds = equipments.Select(x => x.SharePoint_Id).ToList();
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.ORDER:
                    {
                        var orderObj = await orderRepository.GetById(id);
                        if (orderObj != null)
                        {
                            var relatedEquipments = await orderEquipmentRepository.GetMultiple(x => x.Order_Id == orderObj.Id);
                            if (relatedEquipments != null && relatedEquipments.Any())
                            {
                                var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                                var equipments = await eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && equipmentIds.Contains(x.Id));
                                if (equipments != null && equipments.Any())
                                {
                                    relatedRecordFolderIds = equipments.Select(x => x.SharePoint_Id).ToList();
                                }
                            }
                        }
                    }
                    break;
                case (int)ModuleIdConstants.OFFER:
                    {
                        var offerObj = await offerRepository.GetById(id);
                        if (offerObj != null)
                        {
                            var relatedEquipments = await offerEquipmentRepository.GetMultiple(x => x.Offer_Id == offerObj.Id);
                            if (relatedEquipments != null && relatedEquipments.Any())
                            {
                                var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                                var equipments = await eqiupmentRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePoint_Id) && equipmentIds.Contains(x.Id));
                                if (equipments != null && equipments.Any())
                                {
                                    relatedRecordFolderIds = equipments.Select(x => x.SharePoint_Id).ToList();
                                }
                            }
                        }
                    }
                    break;
            }

            //
            var multipleFolderItems = new List<SharePointFolderItems>();
            if (relatedRecordFolderIds != null && relatedRecordFolderIds.Any())
            {
                multipleFolderItems = await _sharePointGraphServices.GetMultipleFoldersItems(relatedRecordFolderIds, sortColumn, sortOrder);
            }
            //
            SharePointMultiItemsAndFields result = new SharePointMultiItemsAndFields()
            {
                SharePointMultiFolderItems = new SharePointMultiFolderItems()
                {
                    ParentFolderItems = new List<SharePointItem>(),
                    ChildrenFolderItems = multipleFolderItems
                }
            };

            return result;
        }

        [HttpGet]
        [Route("get_hse_base_folder_sharepointid")]
        public async Task<string> GetHSeDocumentsAndFields()
        {
            List<SharePointItem> result = new List<SharePointItem>();
            var baseFolderId = await _moduleFolderServices.FindHseBaseFolderId();
            return baseFolderId;
        }

        [HttpGet]
        [Route("get_document_versions/{id}")]
        public async Task<ActionResult<List<SharePointDocumentVersion>>> GetDocumentVersions(string id)
        {
            return await _sharePointGraphServices.GetDocumentVersions(id);
        }

        [HttpPost]
        [Route("make_sure_record_sharepoint_folder")]
        public async Task<ActionResult<string>> MakeSureRecordSharePointFolder(SharePointCreateFolder model)
        {
            return await _moduleFolderServices.GetRecordsSharePoinFoldertId(model.module, model.record_id);
        }

        [HttpPost]
        [Route("create_folder")]
        public async Task<ActionResult<SharePointFolder>> CreateFolder(
            SharePointCreateFolder model)
        {
            string parentId = model.Parent_Id;
            if (string.IsNullOrEmpty(parentId))
            {
                parentId = await _moduleFolderServices.GetRecordsSharePoinFoldertId(model.module, model.record_id);

                if (string.IsNullOrEmpty(parentId))
                {
                    var setting = await _sharepointSettingRepository.GetSingle(x => x.Id != 0);
                    if (setting != null)
                    {
                        parentId = setting.Crm_Base_Folder_Id;
                    }
                }
            }

            return await _sharePointGraphServices.CreateFolder(parentId, model.Name);
        }

        [HttpPost]
        [Route("create_url_file")]
        public async Task<bool> CreateUrlFile(SharePointCreateUrlFile model)
        {
            if (!string.IsNullOrEmpty(model.Parent_Id))
            {
                if (model.Urls != null && model.Urls.Any())
                {
                    var filePaths = new List<string>();
                    foreach (var urlObj in model.Urls)
                    {
                        var urlFilePath = CommonHelper.CreateUrlFile(urlObj.Url, urlObj.FileName, _authServices.GetDomain());

                        filePaths.Add(urlFilePath);
                    }

                    await _sharePointGraphServices.UploadFile(model.Parent_Id, filePaths, new Dictionary<string, object>());
                }
            }

            return true;
        }

        [HttpPost]
        [Route("edit_url_file")]
        public async Task<bool> CreateUrlFile([FromServices] ISharePointGraphServices sharePointGraphServices,
                                              SharePointUrlFileModel model)
        {
            if (!string.IsNullOrEmpty(model.Sharepoint_Id))
            {
                var urlFilePath = CommonHelper.CreateUrlFile(model.Url, null, _authServices.GetDomain());

                await _sharePointGraphServices.UploadFileVersion(model.Sharepoint_Id, urlFilePath, new Dictionary<string, object>());
            }

            return true;
        }

        [HttpPost]
        [Route("get_url_from_urlfile/{sharepoint_id}")]
        public async Task<ActionResult<string>> GetUrlFromUrlFile(string sharepoint_id,
           [FromServices] ISharePointGraphServices sharePointGraphServices)
        {
            var spFilePath = await sharePointGraphServices.DownloadFile(sharepoint_id);
            if (System.IO.File.Exists(spFilePath))
            {
                string[] lines = System.IO.File.ReadAllLines(spFilePath);
                string urlLine = Array.Find(lines, line => line.StartsWith("URL="));

                if (!string.IsNullOrEmpty(urlLine))
                {
                    string url = urlLine.Substring(4); // Skip "URL=" prefix
                    return url;
                }
                else
                {
                    throw new Exception("URL not found in the .url file.");
                }
            }
            else
            {
                throw new Exception("Unable to download the .url file.");
            }
        }

        [HttpPost]
        [Route("parse_msg_file/{sharepoint_id}")]
        public async Task<ActionResult<MsgFileInfo>> GetContentFromUrlFile(string sharepoint_id,
           [FromServices] ISharePointGraphServices sharePointGraphServices)
        {
            var spFilePath = await sharePointGraphServices.DownloadFile(sharepoint_id, null, DateTime.Now.ToString("ddMMyyyyHHmmss"));
            if (System.IO.File.Exists(spFilePath))
            {
                var result = MsgHelper.ConvertMsgToHtml(spFilePath);

                if (result == null)
                {
                    throw new Exception("Unable to read from .msg file.");
                }

                return result;

            }
            else
            {
                throw new Exception("Unable to download the .msg file.");
            }
        }


        [HttpPost]
        [Route("create_from_template")]
        public async Task<ActionResult<bool>> CreateTemplate(SharePointCreateFromTemplateModel model)
        {
            await _sharePointGraphServices.CopyFolder(model.TemplateId, model.FolderId);
            return true;
        }

        [HttpPost]
        [Route("copy_folder_and_documents/{destination_id}")]
        public async Task<ActionResult<bool>> CopyFolderAndDocuments(string destination_id, List<SharePointCopyFolderAndDocModel> models)
        {
            await _sharePointGraphServices.CopyFolderAndDocuments(destination_id, models);
            return true;
        }

        [HttpPut]
        [Route("rename")]
        public async Task<ActionResult<SharePointFolder>> Rename(SharePointFolder model)
        {
            return await _sharePointGraphServices.RenameFolder(model.Id, model.Name);
        }

        [HttpPost]
        [Route("checkin_or_checkout_document/{id}")]
        public async Task<ActionResult<bool>> CheckInOrCheckOutDocument(string id, bool isCheckIn)
        {
            return await _sharePointGraphServices.CheckinCheckoutDocument(id, isCheckIn);
        }

        
        [HttpPost, DisableRequestSizeLimit]
        [Route("upload")]
        public async Task<ActionResult<List<SharePointDocument>>> Upload(
            [FromServices] IDBRepository<Expense> expenseRepo,
            [FromServices] IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentRepository,
            [FromServices] IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            [FromServices] IDBRepository<WarehouseOrderItem> warehourseOrderItemRepository
            )
        {
            string parentId = string.Empty;
            var setting = await _sharepointSettingRepository.GetSingle(x => x.Id != 0);
            int module = 0;
            int recordId = 0;
           
            if (Request.Form.ContainsKey("parent_id"))
            {
                if (Request.Form.ContainsKey("module") && Request.Form.ContainsKey("record_id"))
                {
                    module = Convert.ToInt32(Request.Form["module"]);
                    recordId = Convert.ToInt32(Request.Form["record_id"]);
                }

                string value = Request.Form["parent_id"];
                if (!string.IsNullOrEmpty(value) && !value.Equals("null"))
                {
                    parentId = Request.Form["parent_id"];
                }
                else
                {
                    if (Request.Form.ContainsKey("module") && Request.Form.ContainsKey("record_id"))
                    {
                        parentId = await _moduleFolderServices.GetRecordsSharePoinFoldertId(module, recordId);
                    }
                }
            }

            var addToInvoiceAttachment = Request.Form.ContainsKey("add_to_invoice_attachment") ? CommonHelper.ParseStringToBoolean(Request.Form["add_to_invoice_attachment"]) : false;
            var addToOfferAttachment = Request.Form.ContainsKey("add_to_offer_attachment") ? CommonHelper.ParseStringToBoolean(Request.Form["add_to_offer_attachment"]) : false;
           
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
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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

                        if (CommonHelper.IsValidImageFile(fullPath))
                        {
                            var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _smtpConfiguration);
                            ModuleImagesHelper.CompressImageByHeight(fullPath, 1080, 65, _authServices.GetDomain());
                            var fileInfo = new FileInfo(fullPath);
                            if (fileInfo.Length > 1 * 1024 * 1024)
                            {
                                fullPath = imageHangeFireServices.CompressImage(fullPath, _authServices.GetDomain(), true);
                            }
                        }

                        uploadedFiles.Add(fullPath);
                    }
                }
            }

            List<SharePointDocument> documents = await _sharePointGraphServices.UploadFile(parentId, uploadedFiles, properties);
            // If it is expenses then store the details to be shown on the edit page!
            if (module == (int)ModuleIdConstants.INVOICE && recordId != 0)
            {
                var expenses = await expenseRepo.GetById(recordId);
                if (expenses != null && documents != null && documents[0] != null)
                {
                    expenses.Sharepoint_Id = documents[0].Id;
                    expenses.Sharepoint_Link = documents[0].WebUrl;
                    expenses.Sharepoint_ReceiptName = documents[0].Name;
                    await expenseRepo.Update(expenses);
                }
            }

            if (module == (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER && recordId != 0)
            {
                var firstOrderItem = await warehourseOrderItemRepository.GetSingle(x => x.OrderId == recordId && x.SaleOrderId > 0);
                if (firstOrderItem != null && (int)firstOrderItem.SaleOrderId > 0)
                {
                    int saleOrderId = (int)firstOrderItem.SaleOrderId;
                    if (saleOrderId > 0)
                    {
                        var orderParentId = await _moduleFolderServices.GetRecordsSharePoinFoldertId((int)ModuleIdConstants.ORDER, saleOrderId);
                        if (!string.IsNullOrEmpty(orderParentId))
                        {
                            await _sharePointGraphServices.UploadFile(orderParentId, uploadedFiles, properties);
                        }
                    }
                    
                }
                
            }

            if (module == (int)ModuleIdConstants.PRODUCT && recordId != 0)
            {
                if (addToInvoiceAttachment)
                {
                    foreach (var doc in documents)
                    {
                        ProductInvoiceAttachment productInvoiceAttachment = new ProductInvoiceAttachment();
                        productInvoiceAttachment.ProductId = recordId;
                        productInvoiceAttachment.FileName = doc.Name;
                        productInvoiceAttachment.FileStorageReference = doc.Id;
                        productInvoiceAttachment = await productInvoiceAttachmentRepository.Add(productInvoiceAttachment);
                    }
                }

                if (addToOfferAttachment)
                {
                    foreach (var doc in documents)
                    {
                        ProductOfferAttachment productOfferAttachment = new ProductOfferAttachment();
                        productOfferAttachment.ProductId = recordId;
                        productOfferAttachment.FileName = doc.Name;
                        productOfferAttachment.FileStorageReference = doc.Id;
                        productOfferAttachment = await productOfferAttachmentRepository.Add(productOfferAttachment);
                    }
                }
            }

            return documents;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_version")]
        public async Task<ActionResult<SharePointDocument>> UploadNewVersion(
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepo
            )
        {
            string parentId = string.Empty;
            string documentId = string.Empty;
            var setting = await sharePointSettingRepo.GetSingle(x => x.Id != 0);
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
                string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                if (!Directory.Exists(storagePath))
                {
                    Directory.CreateDirectory(storagePath);
                }
                if (file.Length > 0)
                {
                    string filePath = await _sharePointGraphServices.GetFilePath(documentId);
                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    var result = await _sharePointGraphServices.UploadFileVersion(documentId, filePath, properties);
                    if (result != null)
                    {
                        return result;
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
        [Route("download_for_preview/{sharepoint_id}")]
        public async Task<ActionResult<string>> GetWebURLForExpense(string sharepoint_id,
            [FromServices] ISharePointGraphServices sharePointGraphServices)
        {
            var spFilePath = await sharePointGraphServices.DownloadFile(sharepoint_id);

            string fileName = Path.GetFileName(spFilePath);
            string mainPath = Path.Combine(_configuration["FilesStorageLocation"], "preview", sharepoint_id);
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }
            string path = Path.Combine(mainPath, fileName);
            System.IO.File.Move(spFilePath, path, true);

            return Path.Combine("preview", sharepoint_id, fileName);
        }

        [HttpGet]
        [Route("download_document_as_pdf/{sharepoint_id}")]
        public async Task<ActionResult<string>> DownloadDocumentAsPdf(string sharepoint_id,
            [FromServices] ISharePointGraphServices sharePointGraphServices,
            [FromServices] IWebHostEnvironment _env,
            [FromServices] IPdfMergerServices pdfMergerServices)
        {
            var spFilePath = await sharePointGraphServices.DownloadFile(sharepoint_id);

            string fileName = Path.GetFileName(spFilePath);
            string mainPath = Path.Combine(_env.WebRootPath, "_pdfconvert//");
            if (Directory.Exists(mainPath))
            {
                Directory.Delete(mainPath, true);
            }
            Directory.CreateDirectory(mainPath);
            string path = Path.Combine(mainPath, fileName);
            System.IO.File.Move(spFilePath, path, true);
            var pdfPath = pdfMergerServices.MergeDocuments(mainPath, fileName, _authServices.GetDomain(), true);
            return Path.GetFileName(pdfPath);
        }

        [HttpDelete]
        [Route("delete_preview_file/{sharepoint_id}")]
        public bool DeleteExpenseImage(string sharepoint_id)
        {
            string mainPath = Path.Combine(_configuration["FilesStorageLocation"], "preview", sharepoint_id);
            if(System.IO.File.Exists(mainPath))
            {
                Directory.Delete(mainPath, true);
            }
            return true;
        }

        [HttpPost]
        [Route("create_document_template")]
        public async Task<ActionResult<SharePointDocument>> CreateDocumentTemplate(SharePointCreateDocumentTemplate model)
        {
            if (model.Parent_Id == "undefined") model.Parent_Id = string.Empty;
            string sharepointId = model.Parent_Id;
            if (string.IsNullOrEmpty(model.Parent_Id) && model.module > 0 && model.record_id > 0)
            {
                sharepointId = await _moduleFolderServices.GetRecordsSharePoinFoldertId(model.module, model.record_id);
            }

            if (!string.IsNullOrEmpty(sharepointId))
            {
                var userId = _authServices.GetUserId();
                var moduleFieldValues = await _moduleServices.GetModuleRecordPlaceholderValues(model.module, model.record_id, userId, model.properties);
                return await createFileFromTemplate(model.template_id, sharepointId, model.properties, moduleFieldValues);
            }

            return null;
        }

        private async Task<SharePointDocument> createFileFromTemplate(int template_id, string parentFolderId, Dictionary<string, string> properties, Dictionary<string, object> moduleFieldValues)
        {
            var templateObj = await _documentTemplateRepository.GetById(template_id);
            if (templateObj != null && !string.IsNullOrEmpty(templateObj.SharePoint_Id))
            {
                var filePath = await _sharePointGraphServices.DownloadFile(templateObj.SharePoint_Id);

                //do the template filling action here
                _spireDocServices.ReplaceDocPlaceholdersWithValues(filePath, moduleFieldValues);

                //upload the file now
                var setting = await _sharepointSettingRepository.GetSingle(x => x.Id != 0);
                Dictionary<string, object> sp_properties = PrepareSharePointProperties(setting, properties);
                var uploadedFiles = await _sharePointGraphServices.UploadFile(parentFolderId, new List<string> { filePath }, sp_properties);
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
        [Route("bulk_doc_update")]
        public async Task<ActionResult<BackgroundJob>> BulkDocumentUpdate(
            [FromServices] IBackgroundJobServices backgroundJobServices,
            BackgroundJobSharePointBulkUpdateMetaDataModel model)
        {
            var backgroundJob = await backgroundJobServices.AddNewJob(new BackgroundJobDetailModel() { Action = model.Action, SharePointBulkUpdateMetaDataModel = model });

            return backgroundJob;
        }

        [HttpPut]
        [Route("update_doc_meta_data/{id}")]
        public async Task<ActionResult<SharePointDocument>> UpdateDocument(
            [FromServices] IDBRepository<SharePointSetting> sharePointSettingRepo,
            string id, SharePointUpdateMetaDataModel model)
        {
            var setting = await sharePointSettingRepo.GetSingle(x => x.Id != 0);
            //prepare sharepoint properties

            var parameters = new List<SharePointPropertySaveModel>();
            if (!string.IsNullOrEmpty(model.properties))
            {
                parameters = JsonConvert.DeserializeObject<List<SharePointPropertySaveModel>>(model.properties);
            }
            //prepare sharepoint properties
            Dictionary<string, object> properties = prepareSharePointProperties(setting, parameters);
            bool needToUpdateOnlyProperty = false;
            if (setting.EnablePropertyUpdateOnDoc != null && (bool)setting.EnablePropertyUpdateOnDoc)
            {
                var fileName = await _sharePointGraphServices.GetFilePath(id);
                string[] docs = new string[] { ".doc", ".docx" };
                if (docs.Contains(Path.GetExtension(fileName)))
                {
                    //need to update the document with properties
                    string filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), Guid.NewGuid().ToString());

                    filePath = await _sharePointGraphServices.DownloadFile(id, filePath);
                    var sharePointFields = await _sharePointGraphServices.GetSelectedFields();
                    _spireDocServices.UpdateDocumentWithValues(filePath, properties, sharePointFields);
                    return await _sharePointGraphServices.UploadFileVersion(id, filePath, properties);
                }
                else
                {
                    needToUpdateOnlyProperty = true;
                }
            }
            else
            {
                needToUpdateOnlyProperty = true;
            }
            if (needToUpdateOnlyProperty)
            {
                SharePointDocument sharePointDoc = await _sharePointGraphServices.UpdateDocumentMetaData(id, properties);
                return sharePointDoc;
            }
            return null;
        }

        [HttpGet]
        [Route("get_file_directory/{file_sharepoint_id}")]
        public async Task<ActionResult<string>> GetFilePath(string file_sharepoint_id)//file id
        {
            var result = string.Empty;
            var baseFolder = await _sharePointGraphServices.GetBaseFolder();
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
                var fileObj = await _sharePointGraphServices.GetParentFolderOfDocument(file_sharepoint_id);
                if (fileObj != null)
                {
                    result = noLastSegment + fileObj.ParentPath;
                }

            }

            return result;
        }


        [HttpPost]
        [Route("create_visma_sign")]
        public async Task<ActionResult<VismaSignDocumentViewModel>> CreateVismaSignature(
            [FromServices] IVismaSignServices vismaSignServices,
            [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
            VismaSignPostModel model)//file id
        {
            var filePath = await _sharePointGraphServices.DownloadFile(model.SharepointId);
            if (System.IO.File.Exists(filePath))
            {
                var documentObj = await vismaSignServices.DocumentCreateWithAddInvitees(model.Document, filePath, model.Invites);
                if (documentObj != null)
                {
                    var signTrack = new VismaSignTrack();
                    signTrack.FilePath = model.SharepointId;
                    signTrack.CreatedOn = DateTime.Now;
                    signTrack.CreatedBy = _authServices.GetUserId();
                    signTrack.SharePointId = model.SharepointId;
                    signTrack.DocumentId = documentObj.uuid;
                    await vismaSignTrackRepo.Add(signTrack);
                }
                return documentObj;

            }
            return null;
        }

        [HttpGet]
        [Route("download/{id}")]
        public async Task<ActionResult<string>> Download(string id)//file id
        {
            string filePath = await _sharePointGraphServices.DownloadFile(id);
            return Path.GetFileName(filePath);
        }

        [HttpDelete]
        [Route("delete/{id}")]
        public async Task<ActionResult<bool>> Delete(string id)
        {
            return await _sharePointGraphServices.Delete(id);
        }

        [HttpPost]
        [Route("search")]
        public async Task<ActionResult<List<SharePointSearchResult>>> Search(SharePointSearchModel searchModel)
        {
            return await _sharePointGraphServices.Search(searchModel.term, searchModel.path, searchModel.onlyDocument);
        }

        [HttpGet]
        [Route("get_recent_modified_documents")]
        public async Task<ActionResult<List<SharePointSearchResult>>> GetRecentlyModifiedDocuments()
        {
            int limit = 10;
            return await _sharePointGraphServices.GetRecentlyEditedDocuments(limit);
        }

        [HttpGet]
        [Route("get_folder/{id}")]
        public async Task<ActionResult<SharePointFolder>> GetFolder(string id)
        {
            return await _sharePointGraphServices.GetFolder(id);
        }

        [HttpPost]
        [Route("convert_to_pdf")]
        public async Task<ActionResult<SharePointDocument>> ConvertToPdf(
            [FromServices] ISpireDocServices spireDocServices,
            DocumentPdfConversionModel model)
        {
            if (model != null)
            {
                var spFilePath = await _sharePointGraphServices.DownloadFile(model.DocumentId);
                if (!string.IsNullOrEmpty(spFilePath))
                {
                    string newFileName = Guid.NewGuid().ToString() + ".pdf";
                    var newPdfPath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), newFileName);
                    var pdfPath = spireDocServices.ConvertFileToPdf(spFilePath, newPdfPath);
                    if (System.IO.File.Exists(pdfPath))
                    {

                        var docs = await _sharePointGraphServices.UploadFile(model.ParentSharePointId, new List<string> { pdfPath }, model.Properties);
                        if (docs != null && docs.Count > 0)
                        {
                            return docs[0];
                        }
                        else
                        {
                            throw new Exception("Something went wrong!");
                        }
                    }
                    else
                    {
                        throw new Exception("No converted file found!");
                    }
                } return NotFound();
            } return NotFound();

        }

        [HttpPost]
        [Route("upload_file_to_boligmappa/{order_id}/{file_id}")]
        public async Task<ActionResult<BoligmappaFileUploadHistory>> UploadFileToBoligmappa(
            [FromServices] IBoligmappaServices boligmappaServices,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<BoligmappaFileUploadHistory> boligmappaFileUploadHistoryRepository,
            BoligmappaFile model, int order_id, string file_id)
        {
            var orderObj = await orderRepository.GetById(order_id);
            if (orderObj != null)
            {
                if (!string.IsNullOrEmpty(orderObj.Boligmappa_Number))
                {
                    var spFilePath = await _sharePointGraphServices.DownloadFile(file_id);
                    if (!string.IsNullOrEmpty(spFilePath))
                    {
                        model.id = 0;
                        model.title = Path.GetFileNameWithoutExtension(spFilePath);
                        model.fileName = Path.GetFileName(spFilePath);
                        if (model.professionType == null) model.professionType = new BoligmappaRecordBasicInfo() { id = 1};
                        var boligmappaFileId = await boligmappaServices.UploadFile(model, orderObj.Boligmappa_Number, spFilePath);
                        if (boligmappaFileId > 0)
                        {
                            var history = new BoligmappaFileUploadHistory
                            {
                                OrderId = orderObj.Id,
                                BoligmappaNumber = orderObj.Boligmappa_Number,
                                BoligmappaFileId = boligmappaFileId,
                                FilePath = file_id
                            };

                            history = await boligmappaFileUploadHistoryRepository.Add(history);
                            
                            return history;
                        }
                    }
                } else
                {
                    throw new Exception("Boligmappa property reference not exists on order");
                }
            }

            return null;

        }

        [HttpGet]
        [Route("get_permissions/{sharepoint_id}")]
        public async Task<ActionResult<List<SharepointPermission>>> GetPermissions(string sharepoint_id)//file id
        {
            var result = await _sharePointGraphServices.GetPermissions(sharepoint_id);
            return result;
        }

        [HttpPost]
        [Route("add_permission")]
        public async Task<ActionResult<bool>> AddSharingPermission(SharepointAddPermissionModel model)
        {
            var result = await _sharePointGraphServices.AddSharingPermission(model);
            return true;
        }

        [HttpPost]
        [Route("update_permission")]
        public async Task<ActionResult<bool> > UpdateSharingPermission(SharepointUpdatePermissionModel model)
        {
            var result = await _sharePointGraphServices.UpdateSharingPermission(model);
            return true;
        }

        [HttpPost]
        [Route("delete_permission")]
        public async Task<ActionResult<bool> > DeleteSharingPermission(SharepointDeletePermissionModel model)
        {
            var result = await _sharePointGraphServices.DeleteSharingPermission(model);
            return true;
        }

        [HttpPost]
        [Route("weburl_to_base64/{sharepointId}")]
        public async Task<ActionResult<string>> WebUrlToBase64(string sharepointId)
        {
            var item = await _sharePointGraphServices.GetDocument(sharepointId);
            var stream = await _sharePointGraphServices.FileToStream(sharepointId);

            if (stream == null || item == null) return NotFound();

            using var memoryStream = new MemoryStream();
            await stream.CopyToAsync(memoryStream);
            var bytes = memoryStream.ToArray();

            var base64 = Convert.ToBase64String(bytes);
            var extension = Path.GetExtension(item.Name).ToLowerInvariant().TrimStart('.');

            var result = new
            {
                FileName = item.Name,
                Extension = extension,
                MimeType = GetMimeType(extension),
                Base64 = $"data:{GetMimeType(extension)};base64,{base64}"
            };

            return Ok(result);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("update_image_from_base64/{sharePointId}")]
        //public async Task<SharePointDocument> ReplaceImageWithBase64(string sharePointId, string base64File, string fileName = null, Dictionary<string, object> properties = null)
        public async Task<SharePointDocument> ReplaceImageWithBase64(string sharepointId, [FromForm] IFormFile imageFile)
        {
            var item = await _sharePointGraphServices.GetDocument(sharepointId);
            var properties = new Dictionary<string, object>();

            if (item != null && imageFile != null && imageFile.Length > 0)
            {
                using (var memoryStream = new MemoryStream())
                {
                    await imageFile.CopyToAsync(memoryStream);
                    byte[] fileBytes = memoryStream.ToArray();

                    string base64 = Convert.ToBase64String(fileBytes);

                    // Write bytes to a temporary file
                    string tempFilePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), Guid.NewGuid() + "_" + item.Name);
                    await System.IO.File.WriteAllBytesAsync(tempFilePath, fileBytes);

                    try
                    {
                        // Replace the file using versioning
                        var result = await _sharePointGraphServices.UploadFileVersion(sharepointId, tempFilePath, properties);
                        return result;
                    }
                    finally
                    {
                        // Clean up temp file
                        if (System.IO.File.Exists(tempFilePath))
                            System.IO.File.Delete(tempFilePath);
                    }
                }
            }

            return null;
        }

        private string GetMimeType(string extension)
        {
            extension = extension?.ToLowerInvariant();

            if (extension == "png")
                return "image/png";
            else if (extension == "jpg" || extension == "jpeg")
                return "image/jpeg";
            else if (extension == "gif")
                return "image/gif";
            else
                return "application/octet-stream";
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