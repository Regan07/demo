using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.SharePoint.Client.RecordsRepository;
using Newtonsoft.Json;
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
    public class AzureStorageController : ControllerBase
    {
        private readonly IAzureStorageServices _azureStorageServices;
        private readonly IAzureFolderServices _azureFolderServices;

        public AzureStorageController(
            IAzureStorageServices azureStorageServices,
            IAzureFolderServices azureFolderServices)
        {
            _azureStorageServices = azureStorageServices;
            _azureFolderServices = azureFolderServices;
        }

        [HttpPost]
        [Route("create_folder")]
        public async Task<ActionResult<ShareDirectoryClient>> CreateFolder(AzureCreateFolder azureCreateFolder)
        {
            int id = azureCreateFolder.id;
            int module_id = azureCreateFolder.module_id;
            string name = azureCreateFolder.Name;
            string current_folder_path = azureCreateFolder.Path;

            if (string.IsNullOrEmpty(current_folder_path))
            {
                current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            }
            return await _azureStorageServices.FindOrCreateFolder(current_folder_path, name, null);
        }

        [HttpGet]
        [Route("get_folder_path/{id}/{module_id}")]
        public async Task<string> GetFolderPath(int id, int module_id)
        {
            return await _azureFolderServices.GetRecordsFolderPath(module_id, id);
        }

        [HttpGet]
        [Route("get_folder/{id}/{module_id}")]
        public async Task<AzureStorageFolder> GetFolder(int id, int module_id)
        {
            string path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            return await _azureStorageServices.GetFolder(path);
        }

        [HttpGet]
        [Route("get_folder_items/{id}/{module_id}")]
        public async Task<ActionResult<AzureItemsAndCurrentPath>> GetFolderItems(
            int id, int module_id, string current_folder_path)
        {

            if (string.IsNullOrEmpty(current_folder_path))
            {
                current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            }

            AzureItemsAndCurrentPath result = new AzureItemsAndCurrentPath();
            result.CurrentPath = current_folder_path;
            result.Items = await _azureStorageServices.GetItems(current_folder_path);
            return result;
        }

        [HttpGet]
        [Route("get_children_documents/{id}/{module_id}")]
        public async Task<List<ShareFileItem>> GetChildrenDocuments(
            int id, int module_id, string current_folder_path)
        {

            if (string.IsNullOrEmpty(current_folder_path))
            {
                current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            }

            return await _azureStorageServices.GetChildrenDocuments(current_folder_path);
        }

        [HttpGet]
        [Route("get_order_documents_and_fields/{id}")]
        public async Task<ActionResult<AzureMultiFolderItems>> GetOrderDocumentsAndFields(
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            [FromServices] IDBRepository<EquipmentModel> eqiupmentModelRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            AzureMultiFolderItems result = new AzureMultiFolderItems();
            var orderObj = await orderRepository.GetById(id);
            if (orderObj != null)
            {
                var orderFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.ORDER, orderObj.Id); //Order

                result.ParentFolderItems = new AzureItemsAndCurrentPath();
                result.ParentFolderItems.CurrentPath = orderFolderPath;
                result.ParentFolderItems.Items = await _azureStorageServices.GetItems(orderFolderPath);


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
                            var equipmentFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.EQUIPMENT, equipment.Id);//Equipment
                            AzureFolderItemsWithParentFolder folderItemsWithParentFolder = new AzureFolderItemsWithParentFolder();
                            folderItemsWithParentFolder.Equipment_Id = equipment.Id;
                            folderItemsWithParentFolder.CurrentPath = equipmentFolderPath;
                            var modelObj = await eqiupmentModelRepository.GetById(equipment.Model_Id ?? 0);
                            folderItemsWithParentFolder.Folder_Name = ModuleFolderNamingHelper.GetEquipmentFolderName(equipment, modelObj);
                            folderItemsWithParentFolder.Items = await _azureStorageServices.GetItems(equipmentFolderPath);
                            result.ChildrenFolderItems.Add(folderItemsWithParentFolder);
                        }
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("get_offer_documents_and_fields/{id}")]
        public async Task<ActionResult<AzureMultiFolderItems>> GetOfferDocumentsAndFields(
            [FromServices] IDBRepository<Offer> offerRepository,
            [FromServices] IDBRepository<OfferEquipment> offerEquipmentRepository,
            [FromServices] IDBRepository<Equipment> eqiupmentRepository,
            [FromServices] IDBRepository<EquipmentModel> eqiupmentModelRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            AzureMultiFolderItems result = new AzureMultiFolderItems();
            var offerObj = await offerRepository.GetById(id);
            if (offerObj != null)
            {
                var offerFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.OFFER, offerObj.Id); //Order

                result.ParentFolderItems = new AzureItemsAndCurrentPath();
                result.ParentFolderItems.CurrentPath = offerFolderPath;
                result.ParentFolderItems.Items = await _azureStorageServices.GetItems(offerFolderPath);


                result.ChildrenFolderItems = new List<AzureFolderItemsWithParentFolder>();

                List<string> equipmentdSpIds = new List<string>();
                var relatedEquipments = await offerEquipmentRepository.GetMultiple(x => x.Offer_Id == offerObj.Id);
                if (relatedEquipments != null && relatedEquipments.Count() > 0)
                {
                    var equipmentIds = relatedEquipments.Select(x => x.Equipment_Id).ToList();
                    var equipments = await eqiupmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                    if (equipments != null && equipments.Count() > 0)
                    {
                        foreach (var equipment in equipments)
                        {
                            var equipmentFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.EQUIPMENT, equipment.Id);//Equipment
                            AzureFolderItemsWithParentFolder folderItemsWithParentFolder = new AzureFolderItemsWithParentFolder();
                            folderItemsWithParentFolder.Equipment_Id = equipment.Id;
                            folderItemsWithParentFolder.CurrentPath = equipmentFolderPath;
                            var modelObj = await eqiupmentModelRepository.GetById(equipment.Model_Id ?? 0);
                            folderItemsWithParentFolder.Folder_Name = ModuleFolderNamingHelper.GetEquipmentFolderName(equipment, modelObj);
                            folderItemsWithParentFolder.Items = await _azureStorageServices.GetItems(equipmentFolderPath);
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
            [FromServices] IModuleFolderServices sharePointFolderServices,
            int id)
        {
            AzureMultiFolderItems result = new AzureMultiFolderItems();
            var customerObj = await customerRepository.GetById(id);
            if (customerObj != null)
            {
                var orderFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.CUSTOMER, customerObj.Id);

                result.ParentFolderItems = new AzureItemsAndCurrentPath();
                result.ParentFolderItems.CurrentPath = orderFolderPath;
                result.ParentFolderItems.Items = await _azureStorageServices.GetItems(orderFolderPath);

                result.ChildrenFolderItems = new List<AzureFolderItemsWithParentFolder>();

                List<string> equipmentdSpIds = new List<string>();
                var equipments = await eqiupmentRepository.GetMultiple(x => x.Customer_Id != null && x.Customer_Id == customerObj.Id);
                if (equipments != null && equipments.Count() > 0)
                {
                    foreach (var equipment in equipments)
                    {
                        var equipmentFolderPath = await _azureFolderServices.GetRecordsFolderPath(module: (int)ModuleIdConstants.EQUIPMENT, equipment.Id);//Equipment
                        AzureFolderItemsWithParentFolder folderItemsWithParentFolder = new AzureFolderItemsWithParentFolder();
                        folderItemsWithParentFolder.Equipment_Id = equipment.Id;
                        folderItemsWithParentFolder.CurrentPath = equipmentFolderPath;
                        var modelObj = await eqiupmentModelRepository.GetById(equipment.Model_Id ?? 0);
                        folderItemsWithParentFolder.Folder_Name = ModuleFolderNamingHelper.GetEquipmentFolderName(equipment, modelObj);
                        folderItemsWithParentFolder.Items = await _azureStorageServices.GetItems(equipmentFolderPath);
                        result.ChildrenFolderItems.Add(folderItemsWithParentFolder);
                    }
                }
            }
            return result;
        }

        [HttpPut]
        [Route("rename_folder")]
        public async Task<ShareDirectoryClient> RenameFolder(AzureRenameFolder azureRenameFolder)
        {
            return await _azureStorageServices.RenameFolder(azureRenameFolder.Path, azureRenameFolder.OldName, azureRenameFolder.Name);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_document/{id}/{module_id}")]
        public async Task<ActionResult<List<ShareFileClient>>> Upload(int id, int module_id, string current_folder_path,
            [FromServices] IDBRepository<ProductInvoiceAttachment> productInvoiceAttachmentRepository,
            [FromServices] IDBRepository<ProductOfferAttachment> productOfferAttachmentRepository,
            [FromServices] IDBRepository<WarehouseOrderItem> warehourseOrderItemRepository
            )
        {
            if (string.IsNullOrEmpty(current_folder_path))
            {
                current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            }

            var formProperties = parsePropertiesFromForm(Request);
            //prepare sharepoint properties
            Dictionary<string, string> properties = new Dictionary<string, string>();
            foreach (var item in formProperties)
            {
                properties.Add(item.Name, item.Value);
            }

            List<ShareFileClient> result = new List<ShareFileClient>();
            var files = Request.Form.Files;

            var addToInvoiceAttachment = Request.Form.ContainsKey("add_to_invoice_attachment") ? CommonHelper.ParseStringToBoolean(Request.Form["add_to_invoice_attachment"]) : false;
            var addToOfferAttachment = Request.Form.ContainsKey("add_to_offer_attachment") ? CommonHelper.ParseStringToBoolean(Request.Form["add_to_offer_attachment"]) : false;

            if (files != null && files.Any())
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

                        var uploadedFile = await _azureStorageServices.UploadFile(current_folder_path, fullPath, null);
                        result.Add(uploadedFile);

                        if (module_id == (int)ModuleIdConstants.WARHOUSE_SUPPLIER_ORDER)
                        {
                            var firstOrderItem = await warehourseOrderItemRepository.GetSingle(x => x.OrderId == id && x.SaleOrderId > 0);
                            if (firstOrderItem != null && (int)firstOrderItem.SaleOrderId > 0)
                            {
                                int saleOrderId = (int)firstOrderItem.SaleOrderId;
                                if (saleOrderId > 0)
                                {
                                    string orderFolderPath = await _azureFolderServices.GetRecordsFolderPath((int)ModuleIdConstants.ORDER, saleOrderId);
                                    await _azureStorageServices.UploadFile(orderFolderPath, fullPath, null);
                                }
                            }
                        }
                    }
                }
            }
            if (module_id == (int)ModuleIdConstants.PRODUCT && id != 0)
            {
                if (addToInvoiceAttachment)
                {
                    foreach (var doc in result)
                    {
                        ProductInvoiceAttachment productInvoiceAttachment = new ProductInvoiceAttachment();
                        productInvoiceAttachment.ProductId = id;
                        productInvoiceAttachment.FileName = doc.Name;
                        productInvoiceAttachment.FileStorageReference = $"{current_folder_path}/{doc.Name}";
                        productInvoiceAttachment = await productInvoiceAttachmentRepository.Add(productInvoiceAttachment);
                    }
                }

                if (addToOfferAttachment)
                {
                    foreach (var doc in result)
                    {
                        ProductOfferAttachment productOfferAttachment = new ProductOfferAttachment();
                        productOfferAttachment.ProductId = id;
                        productOfferAttachment.FileName = doc.Name;
                        productOfferAttachment.FileStorageReference = $"{current_folder_path}/{doc.Name}";
                        productOfferAttachment = await productOfferAttachmentRepository.Add(productOfferAttachment);
                    }
                }
            }

            return result;
        }

        [HttpGet]
        [Route("download")]
        public async Task<ActionResult<string>> Download(string current_folder_path, string file_name)//file id
        {
            string filePath = await _azureStorageServices.DownloadFile(current_folder_path, file_name);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("create_visma_sign")]
        public async Task<ActionResult<VismaSignDocumentViewModel>> CreateVismaSignature(
            [FromServices] IVismaSignServices vismaSignServices,
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
            VismaSignPostModel model)//file id
        {
            var filePath = await _azureStorageServices.DownloadFile(model.CurrentFolderPath, model.FileName);
            if (System.IO.File.Exists(filePath))
            {
                var documentObj = await vismaSignServices.DocumentCreateWithAddInvitees(model.Document, filePath, model.Invites);
                if (documentObj != null)
                {
                    var signTrack = new VismaSignTrack();
                    
                    signTrack.FilePath = $"{model.CurrentFolderPath}/{model.FileName}";
                    signTrack.AzureSharePath = $"{model.CurrentFolderPath}/{model.FileName}";

                    signTrack.CreatedOn = DateTime.Now;
                    signTrack.CreatedBy = authServices.GetUserId();
                    signTrack.DocumentId = documentObj.uuid;

                    await vismaSignTrackRepo.Add(signTrack);
                }
                return documentObj;
            }
            return null;
        }

        [HttpPost]
        [Route("upload_file_to_boligmappa/{order_id}")]
        public async Task<ActionResult<BoligmappaFileUploadHistory>> UploadFileToBoligmappa(
            [FromServices] IBoligmappaServices boligmappaServices,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDBRepository<BoligmappaFileUploadHistory> boligmappaFileUploadHistoryRepository,
            BoligmappaFile model, int order_id, string current_folder_path, string file_name)
        {
            var orderObj = await orderRepository.GetById(order_id);
            if (orderObj != null)
            {
                if (!string.IsNullOrEmpty(orderObj.Boligmappa_Number))
                {
                    string filePath = await _azureStorageServices.DownloadFile(current_folder_path, file_name);
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        model.id = 0;
                        model.title = Path.GetFileNameWithoutExtension(filePath);
                        model.fileName = Path.GetFileName(filePath);
                        if (model.chapterTags == null) model.chapterTags = new List<BoligmappaChapterTag>();
                        if (model.rooms == null) model.rooms = new List<BoligmappaRoom>();
                        if (model.professionType == null) model.professionType = new BoligmappaRecordBasicInfo() { id = 1 };
                        var boligmappaFileId = await boligmappaServices.UploadFile(model, orderObj.Boligmappa_Number, filePath);
                        if (boligmappaFileId > 0)
                        {
                            var history = new BoligmappaFileUploadHistory();
                            history.OrderId = orderObj.Id;
                            history.BoligmappaNumber = orderObj.Boligmappa_Number;
                            history.BoligmappaFileId = boligmappaFileId;
                            history.FilePath = $"{current_folder_path}/{file_name}";

                            history = await boligmappaFileUploadHistoryRepository.Add(history);

                            return history;
                        }
                    }
                }
                else
                {
                    throw new Exception("Boligmappa property reference not exists on order");
                }
            }

            return null;

        }

        [HttpPost]
        [Route("convert_to_pdf/{id}/{module_id}")]
        public async Task<ActionResult<bool>> ConvertToPdf(
            [FromServices] ISpireDocServices spireDocServices,
            int id, int module_id, string current_folder_path, string file_name)
        {
            bool isConverted = false;
            if (string.IsNullOrEmpty(current_folder_path))
            {
                current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            }

            string azureFilePath = await _azureStorageServices.DownloadFile(current_folder_path, file_name);
            if (!string.IsNullOrEmpty(azureFilePath))
            {
                string newFileName = Path.GetFileNameWithoutExtension(file_name) + ".pdf";
                var newPdfPath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), newFileName);
                var pdfPath = spireDocServices.ConvertFileToPdf(azureFilePath, newPdfPath);

                if (System.IO.File.Exists(pdfPath))
                {
                    var uploadedFile = await _azureStorageServices.UploadFile(current_folder_path, pdfPath, null);
                    // Implement upload part here
                    isConverted = true;
                }
                else
                {
                    throw new Exception("No converted file found!");
                }
            }
            return isConverted;
        }

        [HttpGet]
        [Route("download_by_fullpath")]
        public async Task<ActionResult<string>> DownloadByFullPath(string path)//file id
        {
            string file_name = Path.GetFileName(path);
            string current_folder_path = Path.GetDirectoryName(path);
            string filePath = await _azureStorageServices.DownloadFile(current_folder_path, file_name);
            return Path.GetFileName(filePath);
        }

        [HttpDelete]
        [Route("delete")]
        public async Task<ActionResult<bool>> Delete(string path, bool isdirectory)//file id
        {
            return await _azureStorageServices.Delete(path, isdirectory);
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
