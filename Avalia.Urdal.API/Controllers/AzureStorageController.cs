using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Azure.Storage.Files.Shares;
using Azure.Storage.Files.Shares.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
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
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IAuthServices _authServices;

        public AzureStorageController(
            IAzureStorageServices azureStorageServices,
            IAzureFolderServices azureFolderServices,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IAuthServices authServices)
        {
            _azureStorageServices = azureStorageServices;
            _azureFolderServices = azureFolderServices;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _authServices = authServices;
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
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
                var newPdfPath = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), newFileName);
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

        /// <summary>
        /// CKEditor File Upload Endpoint with Chunked Upload Support
        /// Supports both single file uploads and chunked uploads for large files
        /// </summary>
        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_ckeditor_file")]
        public async Task<ActionResult<object>> UploadCKEditorFile(
            [FromServices] IAzureBlobServices azureBlobServices)
        {
            try
            {
                var files = Request.Form.Files;
                
                // Handle chunked upload
                if (Request.Form.ContainsKey("chunk"))
                {
                    return await HandleChunkedUpload();
                }
                
                // Handle finalize chunked upload
                if (Request.Form.ContainsKey("action") && Request.Form["action"] == "finalize")
                {
                    return await FinalizeChunkedUpload(azureBlobServices);
                }
                
                // Handle single file upload
                if (files != null && files.Any())
                {
                    var file = files.FirstOrDefault();
                    if (file != null && file.Length > 0)
                    {
                        return await HandleSingleFileUpload(file, azureBlobServices);
                    }
                }

                return BadRequest(new { error = "No file provided" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        /// <summary>
        /// Handle single file upload for CKEditor
        /// </summary>
        private async Task<ActionResult<object>> HandleSingleFileUpload(IFormFile file, IAzureBlobServices azureBlobServices)
        {
            try
            {
                // Validate file type (images only for CKEditor)
                var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp", "image/svg+xml" };
                if (!allowedTypes.Contains(file.ContentType?.ToLower()))
                {
                    return BadRequest(new { error = "Invalid file type. Only images are allowed." });
                }

                // Validate file size (max 10MB)
                const long maxSize = 10 * 1024 * 1024; // 10MB
                if (file.Length > maxSize)
                {
                    return BadRequest(new { error = "File size exceeds 10MB limit." });
                }

                // Create temporary file
                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                if (!Directory.Exists(tempDir))
                {
                    Directory.CreateDirectory(tempDir);
                }

                string fileName = $"ckeditor_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                string tempFilePath = Path.Combine(tempDir, fileName);

                // Save file to temp location
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Validate image integrity before processing
                if (!ModuleImagesHelper.CheckImageIsNotCorrupted(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                    return BadRequest(new { error = "Uploaded image is corrupted." });
                }

                // Compress image for web optimization (only for JPEG and PNG files)
                var fileExtension = Path.GetExtension(file.FileName)?.ToLower();
                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                {
                    try
                    {
                        // Always call CompressImageByHeight - it handles all scenarios optimally:
                        // - Large images: Resizes to 1080px + compresses
                        // - Small images: Only fixes orientation + compresses (no resize)
                        // - All images: Handles EXIF orientation properly
                        ModuleImagesHelper.CompressImageByHeight(tempFilePath, 1080, 75, _authServices.GetDomain());

                        var fileInfo = new FileInfo(tempFilePath);

                        // Only use the more aggressive CompressImage if still too large
                        // (This should be rare now since CompressImageByHeight is very effective)
                        if (fileInfo.Length > 1 * 1024 * 1024) // 1MB
                        {
                            // Apply additional size-based compression
                            ModuleImagesHelper.CompressImage(tempFilePath, _authServices.GetDomain(), (int)(1 * 1024 * 1024));
                        }
                    }
                    catch (Exception compressionEx)
                    {
                        // Handle compression errors
                    }
                }

                // Upload to Azure Blob Storage
                string blobUrl = await azureBlobServices.UploadFile(tempFilePath);

                // Clean up temp file
                if (System.IO.File.Exists(tempFilePath))
                {
                    System.IO.File.Delete(tempFilePath);
                }

                if (string.IsNullOrEmpty(blobUrl))
                {
                    return BadRequest(new { error = "Failed to upload file to storage." });
                }

                // Return response expected by CKEditor
                return Ok(new { 
                    url = blobUrl,
                    uploaded = true,
                    fileName = file.FileName,
                    size = file.Length
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Upload failed: {ex.Message}" });
            }
        }

        /// <summary>
        /// Handle chunked file upload for large files
        /// </summary>
        private async Task<ActionResult<object>> HandleChunkedUpload()
        {
            try
            {
                var chunk = Request.Form.Files.FirstOrDefault();
                var fileId = Request.Form["fileId"].ToString();
                var chunkIndex = int.Parse(Request.Form["chunkIndex"]);
                var isLastChunk = bool.Parse(Request.Form["isLastChunk"]);
                var fileName = Request.Form["fileName"].ToString();
                var fileType = Request.Form["fileType"].ToString();

                if (chunk == null || chunk.Length == 0)
                {
                    return BadRequest(new { error = "No chunk data provided" });
                }

                // Validate file type for first chunk
                if (chunkIndex == 0)
                {
                    var allowedTypes = new[] { "image/jpeg", "image/jpg", "image/png", "image/gif", "image/webp", "image/svg+xml" };
                    if (!allowedTypes.Contains(fileType?.ToLower()))
                    {
                        return BadRequest(new { error = "Invalid file type. Only images are allowed." });
                    }
                }

                // Create temp directory for chunks
                string tempDir = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), "ckeditor_chunks");
                if (!Directory.Exists(tempDir))
                {
                    Directory.CreateDirectory(tempDir);
                }

                string chunkFilePath = Path.Combine(tempDir, $"{fileId}_{chunkIndex}");
                
                // Save chunk to temporary file
                using (var stream = new FileStream(chunkFilePath, FileMode.Create))
                {
                    await chunk.CopyToAsync(stream);
                }

                // If this is the last chunk, combine all chunks
                if (isLastChunk)
                {
                    string finalFilePath = Path.Combine(tempDir, $"{fileId}_final{Path.GetExtension(fileName)}");
                    await CombineChunks(fileId, finalFilePath, tempDir);
                    
                    // Clean up individual chunks
                    CleanupChunks(fileId, tempDir);
                }

                return Ok(new { 
                    success = true, 
                    chunkIndex = chunkIndex,
                    isLastChunk = isLastChunk
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Chunk upload failed: {ex.Message}" });
            }
        }

        /// <summary>
        /// Finalize chunked upload and upload to blob storage
        /// </summary>
        private async Task<ActionResult<object>> FinalizeChunkedUpload(IAzureBlobServices azureBlobServices)
        {
            try
            {
                var fileId = Request.Form["fileId"].ToString();
                var fileName = Request.Form["fileName"].ToString();

                string tempDir = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), "ckeditor_chunks");
                string finalFilePath = Path.Combine(tempDir, $"{fileId}_final{Path.GetExtension(fileName)}");

                if (!System.IO.File.Exists(finalFilePath))
                {
                    return BadRequest(new { error = "File not found. Upload may have failed." });
                }

                // Validate combined file
                if (!ModuleImagesHelper.CheckImageIsNotCorrupted(finalFilePath))
                {
                    System.IO.File.Delete(finalFilePath);
                    return BadRequest(new { error = "Uploaded image is corrupted." });
                }

                // Compress image for web optimization (only for JPEG and PNG files)
                var fileExtension = Path.GetExtension(fileName)?.ToLower();
                if (fileExtension == ".jpg" || fileExtension == ".jpeg" || fileExtension == ".png")
                {
                    try
                    {
                        var fileInfo = new FileInfo(finalFilePath);
                        long originalSize = fileInfo.Length;
                        // Check if image needs resizing by dimensions first
                        bool needsDimensionCompression = false;
                        using (var img = System.Drawing.Image.FromFile(finalFilePath))
                        {
                            if (img.Height > 1080)
                            {
                                needsDimensionCompression = true;
                            }
                        }
                        if (needsDimensionCompression)
                        {
                            // Resize dimensions first with conservative quality
                            ModuleImagesHelper.CompressImageByHeight(finalFilePath, 1080, 75, _authServices.GetDomain());
                            fileInfo = new FileInfo(finalFilePath); // Update file info after resizing
                        }
                        // Then check if still needs file size compression
                        if (fileInfo.Length > 1.5 * 1024 * 1024) // 1.5MB
                        {
                            ModuleImagesHelper.CompressImage(finalFilePath, _authServices.GetDomain(), (int)(1.5 * 1024 * 1024));
                        }
                    }
                    catch (Exception compressionEx)
                    {
                    }
                }

                // Upload to Azure Blob Storage
                string blobUrl = await azureBlobServices.UploadFile(finalFilePath);

                // Clean up temp file
                if (System.IO.File.Exists(finalFilePath))
                {
                    System.IO.File.Delete(finalFilePath);
                }

                if (string.IsNullOrEmpty(blobUrl))
                {
                    return BadRequest(new { error = "Failed to upload file to storage." });
                }

                return Ok(new { 
                    url = blobUrl,
                    uploaded = true,
                    fileName = fileName
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = $"Finalization failed: {ex.Message}" });
            }
        }

        /// <summary>
        /// Combine uploaded chunks into a single file
        /// </summary>
        private async Task CombineChunks(string fileId, string outputFilePath, string tempDir)
        {
            using (var output = new FileStream(outputFilePath, FileMode.Create))
            {
                int chunkIndex = 0;
                while (true)
                {
                    string chunkPath = Path.Combine(tempDir, $"{fileId}_{chunkIndex}");
                    if (!System.IO.File.Exists(chunkPath))
                        break;

                    using (var input = new FileStream(chunkPath, FileMode.Open))
                    {
                        await input.CopyToAsync(output);
                    }
                    chunkIndex++;
                }
            }
        }

        /// <summary>
        /// Clean up temporary chunk files
        /// </summary>
        private void CleanupChunks(string fileId, string tempDir)
        {
            try
            {
                var chunkFiles = Directory.GetFiles(tempDir, $"{fileId}_*")
                    .Where(f => !f.EndsWith("_final" + Path.GetExtension(f)));
                
                foreach (var chunkFile in chunkFiles)
                {
                    System.IO.File.Delete(chunkFile);
                }
            }
            catch (Exception ex)
            {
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
