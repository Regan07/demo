using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Extensions.Configuration;
using System.IO.Compression;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InspectionChecklistsController : ControllerBase
    {
        private readonly IDBRepository<InspectionChecklist> _dBRepository;
        private readonly IDBRepository<InspectionHistory> _inspectionHistoryRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IDBRepository<DefaultMailContent> _defaultMailContentRepository;
        private readonly ILoggerManager _logger;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        public InspectionChecklistsController(IDBRepository<InspectionChecklist> dBRepository,
            ILoggerManager logger,
            IConfiguration configuration,
            IDBRepository<InspectionHistory> inspectionHistoryRepository,
            IAuthServices authServices,
            IDBRepository<Inspection> inspectionRepository,
            IDBRepository<DefaultMailContent> defaultMailContentRepository)
        {
            _dBRepository = dBRepository;
            _logger = logger;
            _configuration = configuration;
            _inspectionHistoryRepository = inspectionHistoryRepository;
            _authServices = authServices;
            _inspectionRepository = inspectionRepository;
            _defaultMailContentRepository = defaultMailContentRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<InspectionChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InspectionChecklist>> Get(int id)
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

        [HttpGet]
        [Route("get_inspection_checklists/{inspection_id}")]
        public async Task<ActionResult<List<InspectionChecklistViewModel>>> GetInspectionChecklists(
            [FromServices] IDBRepository<User> usersRepository,
            [FromServices] IDBRepository<EquipmentModel> equipmentModelRepo,
            [FromServices] IDBRepository<EquipmentFabricate> equipmentFabricateRepo,
            [FromServices] IDBRepository<Product> productsRepository,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            int inspection_id)
        {
            List<InspectionChecklistViewModel> checklists = new List<InspectionChecklistViewModel>();
            /*Take all checklist template items*/
            var checklistTemplates = await checklistTemplatesRepository.GetAll();
            var inspectionChecklists = await _dBRepository.GetMultiple(x => x.Inspection_Id == inspection_id);
            var users = await usersRepository.GetAll();

            foreach (var item in inspectionChecklists)
            {
                InspectionChecklistViewModel checklist = new InspectionChecklistViewModel();
                checklist.ChecklistModule = (int)ModuleIdConstants.INSPECTION;
                checklist.Checklist_Id = item.Checklist_Id;
                checklist.Form_Id = item.Form_Id;
                checklist.Status = item.Status ?? 0;
                checklist.Id = item.Id;
                checklist.Name = item.Name;
                checklist.Inspection_Id = item.Inspection_Id;
                checklist.NameEdited = item.NameEdited;
                checklist.ChecklistProgressPercentage = item.ChecklistProgressPercentage;
                checklist.Updated_On = item.Updated_On;
                checklist.Updated_By = item.Updated_By;
                checklist.IncludeFillAndDrain = item.IncludeFillAndDrain;
                var userobj = users.FirstOrDefault(x => x.Id == item.Updated_By);
                if (userobj != null)
                {
                    checklist.Updated_By_Name = userobj.Name;
                    checklist.Updated_By_Initial = userobj.Initial;
                }
                checklist.Created_On = item.Created_On;
                checklist.Created_By = item.Created_By;
                var createdByUserobj = users.FirstOrDefault(x => x.Id == item.Created_By);
                if (createdByUserobj != null)
                {
                    checklist.Created_By_Name = createdByUserobj.Name;
                    checklist.Created_By_Initial = createdByUserobj.Initial;
                }
                /* Set template obj */
                var checklistTemplate = checklistTemplates.FirstOrDefault(x => x.Id == item.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklist.PdfTemplatePath = checklistTemplate.PdfTemplatePath;
                    checklist.IsMachineServiceChecklist = checklistTemplate.IsMachineServiceChecklist;
                    checklist.ChecklistHeader = checklistTemplate.ChecklistHeader;
                    checklist.ChecklistFooter = checklistTemplate.ChecklistFooter;
                    checklist.IsBlikraComponent = checklistTemplate.IsBlikraComponent;
                    checklist.Checklist_Template_Id = checklistTemplate.Id;
                    checklist.UpdateOrderOverview = checklistTemplate.UpdateOrderOverview != null ? (bool)checklistTemplate.UpdateOrderOverview : false;
                }

                checklists.Add(checklist);
            }

            return checklists;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InspectionChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut]
        [Route("update_name")]
        public async Task<ActionResult<InspectionChecklist>> Post(
            [FromServices] IAuthServices authServices,
            OrderEquipmentChecklistRenameModel model)
        {
            if (!string.IsNullOrEmpty(model.Name))
            {
                var checklistObj = await _dBRepository.GetById(model.Id);
                if (checklistObj != null)
                {
                    checklistObj.Updated_On = DateTime.Now;
                    checklistObj.NameEdited = model.NameEdited;
                    checklistObj.Name = model.Name;
                    checklistObj.Updated_By = authServices.GetUserId();
                    return await _dBRepository.Update(checklistObj);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                throw new Exception("Name Required");
            }
        }

        [HttpPost]
        public async Task<ActionResult<InspectionChecklist>> Post(
    [FromServices] IAuthServices authServices,
    [FromServices] IDBRepository<User> userRepo,
    [FromServices] IDBRepository<Inspection> inspectionRepo,
    [FromServices] IDBRepository<CheckList> checklistRepo,
    InspectionChecklist obj)
        {
            var userId = authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Created_By = userId;
            obj.Updated_On = DateTime.Now;
            obj.Updated_By = userId;

            //string controlNumber = string.Empty;
            //string checklistName = string.Empty;
            //string userInitial = string.Empty;

            //var userObj = await userRepo.GetById(userId);
            //if (userObj != null && !string.IsNullOrEmpty(userObj.Initial))
            //{
            //    userInitial = userObj.Initial;
            //}

            //var inspectionObj = await inspectionRepo.GetById(obj.Inspection_Id);
            //if (inspectionObj != null)
            //{
            //    controlNumber = inspectionObj.ControlNumber;
            //    var checklistObj = await checklistRepo.GetById(obj.Checklist_Template_Id);
            //    if (checklistObj != null)
            //    {
            //        checklistName = checklistObj.Name;
            //    }
            //}
            //var nameProps = new List<string>() { controlNumber, userInitial, checklistName };
            //var name = string.Join("-", nameProps.Where(x => !string.IsNullOrEmpty(x)));

            //if (!string.IsNullOrEmpty(name))
            //{
            //    obj.Name = name;
            //}

            obj.NameEdited = true; // #23456
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }
        [HttpGet]
        [Route("move_to_inspection/{id}/{inspection_id}")]
        public async Task<ActionResult<bool>> MoveToOrder(int id, int inspection_id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Inspection_Id = inspection_id;
                await _dBRepository.Update(obj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("get_checklists_ids_for_archive/{inspection_id}")]
        public async Task<IEnumerable<InspectionChecklistView>> GetChecklistsIdsForArchive(int inspection_id,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository)
        {
            List<InspectionChecklistView> inspectionChecklistViews = new List<InspectionChecklistView>();

            var inspectionChecklists = await _dBRepository.GetMultipleWithProjection<DTO_InspectionChecklistSimplifiedModel>(x => x.Inspection_Id == inspection_id);
            foreach (var checklist in inspectionChecklists)
            {
                var checklistObj = JsonConvert.SerializeObject(checklist);

                var checklistWrapper = JsonConvert.DeserializeObject<InspectionChecklistView>(checklistObj);

                var checklistTemplate = await checklistTemplatesRepository.GetById(checklist.Checklist_Template_Id);
                if (checklistTemplate != null)
                {
                    checklistWrapper.ChecklistHeader = checklistTemplate.ChecklistHeader;

                    checklistWrapper.HeaderId = checklistTemplate.HeaderId;
                    checklistWrapper.FooterId = checklistTemplate.FooterId;
                    checklistWrapper.AllowFlexibleHeaderAndFooter = checklistTemplate.AllowFlexibleHeaderAndFooter;
                    checklistWrapper.EnableVersion = checklistTemplate.EnableVersion;
                    checklistWrapper.InspectionId = inspection_id;
                }

                inspectionChecklistViews.Add(checklistWrapper);
            }
            return inspectionChecklistViews;
        }
        [HttpPost]
        [Route("get_multiple_checklists_ids_for_archive")]
        public async Task<IEnumerable<InspectionChecklistView>> GetMultipleChecklistsIdsForArchive(List<int> inspection_ids,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository)
        {
            List<InspectionChecklistView> inspectionChecklistViews = new List<InspectionChecklistView>();
            foreach (var inspection_id in inspection_ids)
            {

                var inspectionChecklists = await _dBRepository.GetMultipleWithProjection<DTO_InspectionChecklistSimplifiedModel>(x => x.Inspection_Id == inspection_id);
                foreach (var checklist in inspectionChecklists)
                {
                    var checklistObj = JsonConvert.SerializeObject(checklist);

                    var checklistWrapper = JsonConvert.DeserializeObject<InspectionChecklistView>(checklistObj);

                    var checklistTemplate = await checklistTemplatesRepository.GetById(checklist.Checklist_Template_Id);
                    if (checklistTemplate != null)
                    {
                        checklistWrapper.ChecklistHeader = checklistTemplate.ChecklistHeader;

                        checklistWrapper.HeaderId = checklistTemplate.HeaderId;
                        checklistWrapper.FooterId = checklistTemplate.FooterId;
                        checklistWrapper.AllowFlexibleHeaderAndFooter = checklistTemplate.AllowFlexibleHeaderAndFooter;
                        checklistWrapper.EnableVersion = checklistTemplate.EnableVersion;
                        checklistWrapper.InspectionId = inspection_id;
                    }

                    inspectionChecklistViews.Add(checklistWrapper);
                }
            }
            return inspectionChecklistViews;
        }

        [HttpPost]
        [Route("send_inspection_archive_file_link")]
        public async Task<ActionResult<bool>> SendInspectionArchiveFileLink(ShareInspectionChecklistAttachment model,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IDBRepository<CheckList> checklistTemplatesRepository,
            [FromServices] IDocumentManagementServices documentManagementServices)
        {
            var pdfFilePaths = new List<string>();
            if (model.Inspection_Ids != null && model.Inspection_Ids.Any())
            {
                var inspectionHistories = await _inspectionHistoryRepository.GetMultiple(x => model.Inspection_Ids.Contains(x.Inspection_Id));
                
                var tempPath = CommonHelper.GetTempFolderPath();
                string filesLocation = tempPath + $"order_{Guid.NewGuid()}/";
                
                foreach (var inspection_id in model.Inspection_Ids)
                {
                    var inspectionHistory = inspectionHistories
                                                        .Where(x => x.Inspection_Id == inspection_id)
                                                        .OrderByDescending(x => x.Id)
                                                        .FirstOrDefault();
                    if (inspectionHistory != null)
                    {
                        string docSharePointId = inspectionHistory.SharePointId;
                        string azureFilePath = inspectionHistory.AzurePath;

                        if (!string.IsNullOrEmpty(docSharePointId) || !string.IsNullOrEmpty(azureFilePath))
                        {
                            try 
                            {
                                var filePath = await documentManagementServices.DownloadFile(docSharePointId, azureFilePath);
                                if (System.IO.File.Exists(filePath))
                                {
                                    string destFilePath = Path.Combine(filesLocation, Path.GetFileName(filePath));
                                    if (System.IO.File.Exists(destFilePath))
                                    {
                                        System.IO.File.Delete(destFilePath);
                                    }
                                    string destDirectory = Path.GetDirectoryName(destFilePath);
                                    if (!Directory.Exists(destDirectory))
                                    {
                                        Directory.CreateDirectory(destDirectory);
                                    }
                                    System.IO.File.Copy(filePath, destFilePath);
                                    var inspectionObj = await _inspectionRepository.GetSingle(x => x.Id == inspection_id);
                                    inspectionObj.LastMailSent = DateTime.Now;
                                    await _inspectionRepository.Update(inspectionObj);
                                    pdfFilePaths.Add(filePath);
                                }
                            } 
                            catch (Exception ex) 
                            { 
                                //
                            }
                        }
                    }
                }
            }

            List<ArchiveFile> archiveFiles = new List<ArchiveFile>();
            foreach (var filePath in pdfFilePaths)
            {
                var getFile = getArchiveFile(filePath);
                archiveFiles.Add(getFile);
            }

            var rootDirectory = _configuration["FilesStorageLocation"];
            string filename = "InspectionChecklist_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".zip";
            string uploadFilePath = GetInspectionChecklistFolderPath(_authServices.GetDomain(), rootDirectory, filename);
            string finalPath = Path.GetFileName(CreateZipFile(uploadFilePath, archiveFiles));
            string domain = _authServices.GetDomain();
            string mailPath = _configuration["WebAPIUrl"] + domain + "/ArchievedMailAttachments/" + finalPath;

            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            var fromUser = model.FromMailAddress;
            if (string.IsNullOrEmpty(fromUser))
            {
                fromUser = _smtpConfiguration.From;
            }

            string body = string.Empty;
            if (!string.IsNullOrEmpty(model.Body))
            {
                body = model.Body;
            }

            var standardFooterObj = await _defaultMailContentRepository.GetSingle(x => x.Action == "standard_footer");
            var standardFooter = "";
            if (standardFooterObj != null)
            {
                standardFooter = standardFooterObj.Content;
            }

            body = body.Replace("{LinkOrButtonToDownloadFile}", mailPath);
            body = body.Replace("{standard_footer}", standardFooter);

            var mailId = MailSender.SendMailByApiKey(_smtpConfiguration, fromUser, model.To, model.Cc, model.Bcc, model.Subject, body, null);

            return true;
        }

        private string CreateZipFile(string zipPath, List<ArchiveFile> fileList)
        {
            byte[] result;

            using (var packageStream = new MemoryStream())
            {
                using (var archive = new ZipArchive(packageStream, ZipArchiveMode.Create, true))
                {
                    foreach (var virtualFile in fileList)
                    {
                        //Create a zip entry for each attachment
                        var zipFile = archive.CreateEntry(virtualFile.Name + "." + virtualFile.Extension);
                        using (var sourceFileStream = new MemoryStream(virtualFile.FileBytes))
                        using (var zipEntryStream = zipFile.Open())
                        {
                            sourceFileStream.CopyTo(zipEntryStream);
                        }
                    }
                }
                result = packageStream.ToArray();
            }
            System.IO.File.WriteAllBytes(zipPath, result);
            return zipPath;
        }

        private ArchiveFile getArchiveFile(string filePath)
        {
            return new ArchiveFile
            {
                Name = Path.GetFileNameWithoutExtension(filePath),
                Extension = Path.GetExtension(filePath).Replace(".", ""),
                FileBytes = System.IO.File.ReadAllBytes(filePath)
            };
        }

        public static string GetInspectionChecklistFolderPath(string domain, string webRootPath, string fileName)
        {
            string mainPath = Path.Combine(webRootPath, domain, "ArchievedMailAttachments");

            if (!System.IO.Directory.Exists(mainPath))
            {
                System.IO.Directory.CreateDirectory(mainPath);
            }

            string path = Path.Combine(mainPath, fileName);
            return path;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InspectionChecklist>> Put(
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<Inspection> inspectionRepository,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDocumentManagementServices documentManagementServices,
            [FromServices] IChecklistApiServices checklistApiServices,
            [FromServices] IInspectionServices inspectionServices,
            int id, ChecklistSaveModel<InspectionChecklist> checklistSaveModel)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var checklistObj = checklistSaveModel.Checklist;
                if (checklistObj != null)
                {
                    if (checklistObj.Status != null) obj.Status = checklistObj.Status;
                    obj.ChecklistProgressPercentage = checklistObj.ChecklistProgressPercentage;
                    obj.Defect1TotalCount = checklistObj.Defect1TotalCount;
                    obj.Defect2TotalCount = checklistObj.Defect2TotalCount;
                    obj.DefectCounts = checklistObj.DefectCounts;
                    obj.DefectsApproved = checklistObj.DefectsApproved;
                    obj.Is_Approved = checklistObj.Is_Approved;
                    if (checklistObj.MachineServiceRadioStatus != null) obj.MachineServiceRadioStatus = checklistObj.MachineServiceRadioStatus;
                }
                obj.Updated_On = DateTime.Now;
                var userId = authServices.GetUserId();
                obj.Updated_By = userId;
                var newObj = await _dBRepository.Update(obj);

                if (newObj.Status == Constants.CHECKLIST_STATUS_COMPLETED)
                {
                    var inspectionObj = await inspectionRepository.GetById(obj.Inspection_Id);
                    var userObj = await userRepository.GetById(obj.Updated_By);
                    if (userObj == null)
                    {
                        userObj = new User();
                    }

                    // add to orderoverview
                    await inspectionServices.AddProductsToOverviewWhenChecklistCompleted(inspectionObj, newObj);

                    //upload to sharepoint
                    if (inspectionObj != null && !string.IsNullOrEmpty(checklistSaveModel.ReportFileName))
                    {
                        string filename = $"{inspectionObj.ControlNumber}-{DateTime.Now.ToString("dd.MM.yyyyHH:mm")}";

                        if (userObj != null)
                        {
                            filename = filename + "-" + userObj.Initial ?? string.Empty;
                        }
                        filename = filename + "-" + obj.Name;

                        filename = CommonHelper.getSafeNameForSharepoint(filename);
                        filename = filename + ".pdf";
                        string pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), filename);

                        if (await checklistApiServices.IsChecklistCreatedOnDigitool(newObj.Checklist_Template_Id))
                        {
                            pdfFile = System.IO.Path.Combine(CommonHelper.GetTempFolderPath(), checklistSaveModel.ReportFileName);
                        }
                        else
                        {
                            pdfFile = await checklistApiServices.DownloadFile(checklistSaveModel.ReportFileName, pdfFile);
                        }

                        if (System.IO.File.Exists(pdfFile))
                        {
                            inspectionObj = await sharePointFolderServices.SyncInspectionFolder(inspectionObj);
                            await inspectionRepository.Update(inspectionObj);

                            string subFolderName = "Checklists";
                            var checklistFolderPath = await documentManagementServices.FindOrCreateFolder(inspectionObj.SharePoint_Id, inspectionObj.AzureSharePath, subFolderName);
                            var uploadedFile = await documentManagementServices.UploadFile(checklistFolderPath, pdfFile, new Dictionary<string, object>());
                            if (uploadedFile != null)
                            {
                                newObj.SharePoint_Id = uploadedFile.SharePointId;
                                newObj.AzureSharePath = uploadedFile.AzurePath;
                                await _dBRepository.Update(newObj);
                            }
                        }
                        else
                        {
                            throw new Exception("No report file is found!");
                        }
                    }
                }
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut]
        [Route("update_updatedon/{id}")]
        public async Task<ActionResult<InspectionChecklist>> UpdateUpdatedOn(int id, InspectionChecklist record)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                obj.Updated_On = record.Updated_On;
                return await _dBRepository.Update(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IAuthServices authServices,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {obj.Id}, name: {obj.Name}");
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(
            [FromServices] IAuthServices authServices,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var checklists = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var checklist in checklists)
                {
                    _logger.LogInfo($"{authServices.GetUserId()} is deleted checklist id: {checklist.Id}, name: {checklist.Name}");
                    await _dBRepository.Delete(checklist);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}