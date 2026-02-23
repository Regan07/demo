using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Microsoft.AspNetCore.Http;
using NuGet.Packaging;
using Avalia.Urdal.API.Services;
using Microsoft.SqlServer.Management.Common;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersImageController : ControllerBase
    {
        private readonly IDBRepository<OrderImage> _orderImage;
        private readonly IDBRepository<AzureStorageSetting> _azureStorageRepository;
        private readonly IDBRepository<SystemConfiguration_V2> _systemConfigV2Repository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private int userId = 0;
        public OrdersImageController(
                IDBProcedureRepository dBProcedureRepository,
                IDBRepository<OrderImage> orderImage,
                IDBRepository<AzureStorageSetting> azureStorageRepository,
                IDBRepository<SystemConfiguration_V2> systemConfigV2Repository,
                IAuthServices authServices,
                IAzureBlobServices azureBlobServices,
                IChecklistApiServices checklistApiServices,
                IConfiguration configuration,
                IConnectionStringProvider connectionStringProvider,
                IDBBackgroundActionsManager backgroundActionsManager,
                ILoggerManager logger,
                ISmtpConfiguration smtpConfiguration)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _orderImage = orderImage;
            _azureStorageRepository = azureStorageRepository;
            _systemConfigV2Repository = systemConfigV2Repository;
            _authServices = authServices;
            _checklistApiServices = checklistApiServices;
            _azureBlobServices = azureBlobServices;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            userId = _authServices.GetUserId();
        }

        [HttpGet]
        public async Task<IEnumerable<OrderImage>> Get()
        {
            var result = await _orderImage.GetAll();
            return result.OrderBy(x => x.Id);
        }

        [HttpPost]
        [Route("filter")]
        public async Task<IEnumerable<OrderImageModel>> GetOrderImages(
            [FromServices] IDBRepository<OrderChecklist> orderChecklistRepository,
            [FromServices] IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            ModuleImageSearchFilter filter)
        {
            var result = await _dBProcedureRepository.GetOrderImages(filter);

            var orderImages = result.ToList();

            var showingChecklistImagesInModuleImagesEnabled = await _systemConfigV2Repository.GetSingle(x => x.KeyName == SystemConfigurationV2_Constants.SHOW_CHECKLIST_IMAGES_IN_MODULE_IMAGES_TAB);
            if (showingChecklistImagesInModuleImagesEnabled != null && !string.IsNullOrEmpty(showingChecklistImagesInModuleImagesEnabled.Value) && showingChecklistImagesInModuleImagesEnabled.Value == "true")
            {
                var checklistIds =  new List<string>();
                // order checklist
                var checklistIdAndItsName = new Dictionary<string, string>();
                var orderChecklists = await orderChecklistRepository.GetMultiple(x => x.Order_Id == filter.Record_Id);
                if (orderChecklists != null && orderChecklists.Any())
                {
                    foreach (var item in orderChecklists)
                    {
                        var nameProps = new List<string>() { (item.Updated_On != null ? item.Updated_On.Value.ToString("dd.MM.yyyy HH:mm") : ""), item.Name };
                        var name = string.Join(" - ", nameProps.Where(x => !string.IsNullOrEmpty(x)));
                        if (item.NameEdited == true)
                        {
                            name = item.Name;
                        }

                        checklistIdAndItsName.Add(item.Checklist_Id, name);
                        checklistIds.Add(item.Checklist_Id);
                    }
                }

                // order checklist
                var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Order_Id == filter.Record_Id);
                if (equipmentChecklists != null && equipmentChecklists.Any())
                {
                    foreach (var item in equipmentChecklists)
                    {
                        var nameProps = new List<string>() { (item.Updated_On != null ? item.Updated_On.Value.ToString("dd.MM.yyyy HH:mm") : ""), item.Name };
                        var name = string.Join(" - ", nameProps.Where(x => !string.IsNullOrEmpty(x)));
                        if (item.NameEdited == true)
                        {
                            name = item.Name;
                        }

                        checklistIdAndItsName.Add(item.Checklist_Id, name);
                        checklistIds.Add(item.Checklist_Id);
                    }
                }


                if (checklistIds != null && checklistIds.Any())
                {
                    var payload = new ChecklistAPI_MultipleIds()
                    {
                        ids = checklistIds
                    };
                    var checklistsAndItsDocuments = await _checklistApiServices.GetMultipleChecklistDocuments(payload);

                    if  (checklistsAndItsDocuments != null && checklistsAndItsDocuments.Any())
                    {
                        var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };

                        foreach (var checklist in checklistsAndItsDocuments)
                        {
                            if (checklist.Documents != null && checklist.Documents.Any())
                            {
                                foreach (var document in checklist.Documents)
                                {
                                    var extension = Path.GetExtension(document.File_Guid)?.ToLowerInvariant();

                                    if (!string.IsNullOrEmpty(extension) && imageExtensions.Contains(extension))
                                    {
                                        var checklistImageModel = new OrderImageModel()
                                        {
                                            ChecklistDocumentId = document._id,
                                            ChecklistId = document.Checklist_Id,
                                            File_Name = document.File_Original_Name,
                                            File_Path = document.File_Guid,
                                            Comment = checklistIdAndItsName[document.Checklist_Id],
                                            Created_On = CommonHelper.ParseStringToDate(document.Modified_At, "dd.MM.yyyyTHH.mm.ss")
                                        };

                                        orderImages.Add(checklistImageModel);
                                    }
                                }
                            }
                        }
                    }

                }
            }

            orderImages = orderImages.OrderByDescending(x => x.Created_On).ToList();

            return orderImages;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderImage>> Get(int id)
        {
            var obj = await _orderImage.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderImage>> Put(int id, OrderImage ordImages)
        {
            var obj = await _orderImage.GetById(id);
            if (obj != null)
            {
                obj.File_Name = ordImages.File_Name;
                obj.Comment = ordImages.Comment;

                var newObj = await _orderImage.Update(obj);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<OrderImage> list)
        {
            if (list != null)
            {
                var listIds = list.Select(x => x.Id).ToList();
                var existObjs = await _orderImage.GetMultiple(x => listIds.Contains(x.Id));
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        var existObj = existObjs.FirstOrDefault(x => x.Id == list[i].Id);
                        if (existObj != null)
                        {
                            existObj.File_Name = list[i].File_Name;
                            existObj.Comment = list[i].Comment;
                            await _orderImage.Update(list[i]);
                        }
                    }
                }
            }
            return true;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            try
            {
                var obj = await _orderImage.GetById(id);
                if (obj != null)
                {
                    await _orderImage.Delete(obj);
                    if (obj.File_Path.StartsWith("https://"))
                    {
                        await _azureBlobServices.DeleteFile(obj.File_Path);
                    }
                    else
                    {
                        var targetPath = Path.Join(_configuration["FilesStorageLocation"], obj.File_Path);
                        if (System.IO.File.Exists(targetPath))
                        {
                            System.IO.File.Delete(targetPath);
                        }
                    }
                    
                    return true;
                }
                else
                {
                    return NotFound();
                }
            }
            catch
            {
                throw;
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_chunk")]
        public async Task<ActionResult<bool>> UploadAsChunks()
        {
            /*var azureSetting = await _azureStorageRepository.GetSingle(x => x.Id != 0);
            if (azureSetting == null || string.IsNullOrEmpty(azureSetting.ConnectionString))
            {
                throw new Exception("Azure storage configuration is missing");
            }*/

            try
            {
                bool _result = false;
                var files = Request.Form.Files;
                var orderId = Convert.ToInt32(Request.Form["record_id"]);
                var fileId = Request.Form["file_id"].ToString();
                bool isLastChunk = false;
                if (Request.Form.ContainsKey("is_last"))
                {
                    isLastChunk = Convert.ToBoolean(Request.Form["is_last"]);
                }

                if (files != null && files.Count > 0)
                {
                    foreach (var file in files)
                    {
                        // create the file in chunks first!
                        var rootDirectory = _configuration["FilesStorageLocation"];
                        string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                        if (!Directory.Exists(storagePath))
                        {
                            Directory.CreateDirectory(storagePath);
                        }

                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string fullPath = Path.Combine(storagePath, $"{orderId}_{fileId}_{DateTime.Now.ToString("yyyyMMdd")}_{fileName}");
                        using (var stream = new FileStream(fullPath, FileMode.Append))
                        {
                            await file.CopyToAsync(stream);
                            stream.Dispose();
                            stream.Close();
                        }

                        if (isLastChunk)
                        {
                            if (ModuleImagesHelper.CheckImageIsNotCorrupted(fullPath) || file.ContentType == "image/webp")
                            {
                                var fileExtension = Path.GetFileNameWithoutExtension(Path.GetFileName(fullPath));
                                string finalFileName = Guid.NewGuid() + Path.GetExtension(fileExtension);
                                string uploadImagePath = ModuleImagesHelper.GetModuleImageFolderPath(_authServices.GetDomain(), rootDirectory, finalFileName);
                                CommonHelper.CopyFile(fullPath, uploadImagePath, true);
                                System.IO.File.Delete(fullPath);
                                OrderImage ordImage = new OrderImage()
                                {
                                    Order_Id = orderId,
                                    ImageType = Path.GetExtension(uploadImagePath),
                                    File_Name = Path.GetFileNameWithoutExtension(fileName),
                                    File_Path = uploadImagePath.Replace(rootDirectory, ""),
                                    Created_By = userId,
                                    Created_On = DateTime.Now.Date,
                                    Taken_Date = null,
                                    Taken_With = null,
                                    IsUnderProcessing = false,
                                };
                                var newObj = await _orderImage.Add(ordImage);

                                var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger , _smtpConfiguration);

                                var dbName = _authServices.GetDbName();
                                var domain = _authServices.GetDomain();

                                new Hangfire.BackgroundJobClient().Create(
                                    Hangfire.Common.Job.FromExpression(() => imageHangeFireServices.ProcessModuleImages(dbName, domain, (int)ModuleIdConstants.ORDER, newObj.Id, true)),
                                    new Hangfire.States.EnqueuedState("critical")
                                );
                            }
                        }
                    }
                }
                return _result;
            }
            catch
            {
                throw;
            }
        }

        /*[HttpPost, DisableRequestSizeLimit]
        [Route("rotateimage")]
        public async Task<ActionResult<bool>> RotateImage(BaseModel request)
        {

            bool _result = false;
            var ordImage = await _orderImage.GetById(request.id);
            if (ordImage != null)
            {
                var rootDirectory = _configuration["FilesStorageLocation"];
                var targetPath = Path.Join(rootDirectory, ordImage.File_Path);
                _result = ModuleImagesHelper.RotateImage(targetPath);
            }

            return _result;
        }*/

        [HttpPost, DisableRequestSizeLimit]
        [Route("convertimagetobase64")]
        public async Task<ActionResult<string>> ConvertToBase64(BaseModel request)
        {
            string base64content = "";
            string mimeType = "";
            var targetPath = string.Empty;
            if (!string.IsNullOrEmpty(request.ChecklistImageUrl))
            {
                targetPath = await CommonHelper.SaveImageFromUrl(request.ChecklistImageUrl, _authServices.GetDomain());
            }
            else
            {

                var orderImage = await _orderImage.GetById(request.id);
                if (orderImage != null)
                {
                    if (orderImage.File_Path.StartsWith("https://"))
                    {
                        targetPath = await CommonHelper.SaveImageFromUrl(orderImage.File_Path, _authServices.GetDomain());
                    }
                    else
                    {
                        var rootDirectory = _configuration["FilesStorageLocation"];
                        targetPath = Path.Join(rootDirectory, orderImage.File_Path);
                    }

                    mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(orderImage.File_Path));
                }
            }

            if (!string.IsNullOrEmpty(targetPath) && System.IO.File.Exists(targetPath))
            {
                base64content = await CommonHelper.ConvertFileToBase64(targetPath);
                base64content = $"data:{mimeType};base64,{base64content}";
            }

            return base64content;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("saveeditedimage/{id}")]
        public async Task<bool> SaveEditedImage(int id, string checklistDocumentId, [FromForm] IFormFile imageFile)
        {
            if (string.IsNullOrEmpty(checklistDocumentId))
            {
                var imageObj = await _orderImage.GetById(id);
                if (imageObj != null)
                {
                    // delete the existing file
                    await _azureBlobServices.DeleteFile(imageObj.File_Path);

                    var rootDirectory = _configuration["FilesStorageLocation"];
                    string finalFileName = $"{Guid.NewGuid()}.jpg";
                    string uploadImagePath = ModuleImagesHelper.GetModuleImageFolderPath(_authServices.GetDomain(), rootDirectory, finalFileName);

                    using (var stream = new FileStream(uploadImagePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    imageObj.File_Path = uploadImagePath.Replace(rootDirectory, "");
                    imageObj = await _orderImage.Update(imageObj);

                    var dbName = _authServices.GetDbName();
                    var domain = _authServices.GetDomain();
                    var imageHangeFireServices = new ModuleImageHangfireServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, _smtpConfiguration);
                    new Hangfire.BackgroundJobClient().Create(
                        Hangfire.Common.Job.FromExpression(() => imageHangeFireServices.ProcessModuleImages(dbName, domain, (int)ModuleIdConstants.ORDER, id, false)),
                        new Hangfire.States.EnqueuedState("critical")
                    );
                }
            }
            else
            {
                await _checklistApiServices.UpdateAttachment(checklistDocumentId, imageFile);
            }
            
            return true;
        }

        [HttpPost]
        [Route("generate_pdf/{record_id}")]
        public async Task<ActionResult<string>> UploadRepotToDMS(
            [FromServices] IHtmlToPdfConverter htmlToPdfConverter,
            [FromServices] IDBRepository<Order> orderRepository,
            [FromServices] IDocumentManagementServices documentManagementServices,
            int record_id,
            [FromBody] HtmlContentModel htmlContent,
            bool upload_to_dms)
        {
            var recordObj = await orderRepository.GetById(record_id);
            if (recordObj == null)
            {
                return null;
            }

            string pdfFile = await htmlToPdfConverter.GeneratePdfReport(htmlContent.Content, htmlContent.IsLandscape, htmlContent.FileName, _authServices.GetDomain());

            if (upload_to_dms)
            {
                var pathOrSharePointId = recordObj.SharePoint_Id;

                if (string.IsNullOrEmpty(pathOrSharePointId))
                {
                    pathOrSharePointId = recordObj.AzureSharePath;
                }

                if (!string.IsNullOrEmpty(pathOrSharePointId))
                {
                    await documentManagementServices.UploadFile(pathOrSharePointId, pdfFile, new Dictionary<string, object>());
                }
            }

            return Path.GetFileName(pdfFile);
        }

    }
}