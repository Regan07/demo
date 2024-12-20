using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.HangfireJobs;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Microsoft.Extensions.Azure;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InspectionController : ControllerBase
    {
        private readonly IDBRepository<Inspection> _dbRepository;
        private readonly IAuthServices _authServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<EquipmentInspectionDetail> _equipmentInspectionDetialRepository;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<ModuleAttachmentFile> _moduleAttachmentFileRepository;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IInspectionServices _inspectionServices;
        private readonly IAzureBlobServices _azureBlobServices;
        private readonly IConfiguration _configuration;
        IDBRepository<Equipment> _equipmentRepository;
        public InspectionController(
            IDBRepository<Inspection> dbRepository,
            IAuthServices authServices,
            IAzureBlobServices azureBlobServices,
            IModuleFolderServices sharePointFolderServices,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetialRepository,
            IDBRepository<OrderEquipment> orderEquipmentRepository,
            IDBRepository<InspectionChecklist> inspectionChecklistRepository,
            IDBRepository<Equipment> equipmentRepository,
            IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository,
            IChecklistApiServices checklistApiServices,
            IInspectionServices inspectionServices,
            IConfiguration configuration)
        {
            _dbRepository = dbRepository;
            _authServices = authServices;
            _azureBlobServices = azureBlobServices;
            _sharePointFolderServices = sharePointFolderServices;
            _checklistRepository = checklistRepository;
            _equipmentInspectionDetialRepository = equipmentInspectionDetialRepository;
            _orderEquipmentRepository = orderEquipmentRepository;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _moduleAttachmentFileRepository = moduleAttachmentFileRepository;
            _equipmentRepository = equipmentRepository;
            _checklistApiServices = checklistApiServices;
            _inspectionServices = inspectionServices;
            _configuration = configuration;
        }
        [HttpGet]
        public async Task<IEnumerable<Inspection>> Get()
        {
            return await _dbRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Inspection>> Get(int id)
        {
            var obj = await _dbRepository.GetById(id);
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
        [Route("get_view/{id}")]
        public async Task<ActionResult<InspectionDetailViewModel>> GetView(
             [FromServices] IDBRepository<User> userRepository,
             [FromServices] IDBRepository<ModuleAttachmentFile> moduleAttachmentFileRepository,
             [FromServices] IDBProcedureRepository dBProcedureRepository,
            int id)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@id", id);
            var result = await dBProcedureRepository.GetInspectionDetailView(parameters);

            if (result == null)
            {
                return NotFound();
            }

            result.UserHavePermissionOnEquipmentCategory = false;
            if (result.EquipmentCategoryId != null && result.EquipmentCategoryId > 0)
            {
                var currentUser = _authServices.GetUserId();
                var userObj = await userRepository.GetById(currentUser);
                if (userObj != null)
                {
                    List<int> categoryIdsList = new List<int>();
                    if (!string.IsNullOrEmpty(userObj.EquipmentCategoryIds))
                    {
                        try
                        {
                            categoryIdsList = JsonConvert.DeserializeObject<List<int>>(userObj.EquipmentCategoryIds);
                        }
                        catch
                        {
                            categoryIdsList = new List<int>();
                        }
                    }

                    if (categoryIdsList.Any())
                    {
                        if (categoryIdsList.Contains(result.EquipmentCategoryId ?? 0))
                        {
                            result.UserHavePermissionOnEquipmentCategory = true;
                        }
                    }
                    else
                    {
                        result.UserHavePermissionOnEquipmentCategory = true;
                    }
                }
            }

            result.AttachmentsCount = await moduleAttachmentFileRepository.GetTotalCount(x => x.Record_Id == id && x.Module_Id == (int)ModuleIdConstants.INSPECTION);

            return result;
        }

        [HttpGet("get_next_inspection_number")]
        public async Task<ActionResult<string>> GetNextInspectionNumber([FromServices] IDBProcedureRepository dBProcedureRepository)
        {
            return  await dBProcedureRepository.GetNextInspectionNumber();
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Inspection> pDOData, PDOQuery query)//, Query query
        {

            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<InspectionPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            InspectionSearchRequest paginationRequest)
        {
            DynamicParameters parameters = _inspectionServices.GetPaginationParams(paginationRequest);
            PaginationResponse<InspectionPaginationModel> inspectionPaginationResult = new PaginationResponse<InspectionPaginationModel>();
            
            inspectionPaginationResult.items = await dBProcedureRepository.PaginateInspections(parameters);
            inspectionPaginationResult.total = inspectionPaginationResult.items != null && inspectionPaginationResult.items.Any() ? (int)inspectionPaginationResult.items.FirstOrDefault().Total : 0;
            return inspectionPaginationResult;
        }

        [HttpGet]
        [Route("get_module_attachments")]
        public async Task<List<ModuleAttachments>> GetModuleAttachments(int recordId)
        {
            List<ModuleAttachments> moduleAttachments = new List<ModuleAttachments>();
            var _datas = await _moduleAttachmentFileRepository.GetMultiple(x => x.Record_Id == recordId && x.Module_Id == (int)ModuleIdConstants.INSPECTION);
            var _data = _datas.OrderBy(x => x.Position);
            foreach (var item in _data)
            {
                moduleAttachments.Add(new ModuleAttachments
                {
                    FileId = item.FilePath,
                    FileName = item.FileName,
                    Position = item.Position ?? 0
                });
            }
            return moduleAttachments;
        }

        [HttpPost]
        [Route("save_module_attachments")]
        public async Task<ActionResult<bool>> InvoiceAttachmentsFiles(ModuleAttachmentsRequest request)
        {
            try
            {
                if (request.Attachments != null)
                {
                    await SaveInvoiceAttachments(request.Attachments, request.RecordId);
                }

                return true;
            }
            catch
            {

                return false;
            }
        }

        private async Task SaveInvoiceAttachments(List<ModuleAttachments> invoiceAttachments, int recordId)
        {
            await _moduleAttachmentFileRepository.DeleteMultiple(x => x.Record_Id == recordId);
            int _position = 0;
            foreach (var item in invoiceAttachments)
            {
                await _moduleAttachmentFileRepository.Add(new ModuleAttachmentFile
                {
                    FileName = item.FileName,
                    FilePath = item.FileId, // sharepoint - sharepoit id, azure - file path
                    Module_Id = (int)ModuleIdConstants.INSPECTION,
                    Record_Id = recordId,
                    Position = _position,
                    Storage_Types = 0,//share point ,1 local,2 aws or etc
                });
                _position = _position + 1;
            }
        }

        [HttpPost]
        [Route("paginate_filter_as_simplified/{inspection_id}")]
        public async Task<IEnumerable<InspectionSimplifiedPaginationModel>> PaginateAndFilterAsSimplified(
            [FromServices] IDBProcedureRepository dBProcedureRepository, 
            int inspection_id,
            InspectionSearchRequest paginationRequest)
        {
            int start = paginationRequest.page;
            if (paginationRequest.rowsPerPage < 0) paginationRequest.rowsPerPage = Int32.MaxValue;
            int length = paginationRequest.rowsPerPage;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }
            string searchTerm = string.Empty;
            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", searchTerm);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);
            parameters.Add("@id", inspection_id);

            var items = await dBProcedureRepository.PaginateInspectionsAsSimplified(parameters);
            return items;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_signatures/{inspection_id}/{signatureType}")]
        public async Task<ActionResult<string>> SaveEditedImage(EditImageModel inspectionSign, int inspection_id, SignatureType signatureType)
        {
            var inspection = await _dbRepository.GetById(inspectionSign.id);
            if (inspection != null)
            {
                var oldSign = "";
                bool saveEmptySign = string.IsNullOrEmpty(inspectionSign.base64content);
                var filePath = saveEmptySign ? "" : ModuleImagesHelper.SaveImageFromBase64(inspectionSign.base64content);
                var newUrl = saveEmptySign ? "" : await _azureBlobServices.UploadFile(filePath);
                
                // Handle deletion and update based on signatureType enum
                switch (signatureType)
                {
                    case SignatureType.customersignature:
                        oldSign = inspection.CustomerSignature;
                        inspection.CustomerSignature = newUrl;
                        break;

                    case SignatureType.inspectorsignature:
                        oldSign = inspection.InspectorSignature;
                        inspection.InspectorSignature = newUrl;
                        break;

                    case SignatureType.responsiblesignature:
                        oldSign = inspection.ResponsibleSignature;
                        inspection.ResponsibleSignature = newUrl;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }

                if (!string.IsNullOrEmpty(oldSign) && oldSign.StartsWith("https"))
                {
                    // delete the existing file
                    await _azureBlobServices.DeleteFile(oldSign);
                }

                await _dbRepository.Update(inspection);

                return newUrl;
            }

            return null;
        }

        //[HttpPost, DisableRequestSizeLimit]
        //[Route("upload_signatures/{inspection_id}/{signatureType}")]
        //public async Task<ActionResult<string>> UploadProfile([FromServices] IAzureBlobServices azureBlobServices, int inspection_id, SignatureType signatureType)
        //{
        //    var obj = await _dbRepository.GetById(inspection_id);
        //    if (obj != null)
        //    {
        //        var files = Request.Form.Files;
        //        if (files != null && files.Any())
        //        {
        //            var file = files[0];
        //            if (file.Length > 0)
        //            {
        //                string storagePath = CommonHelper.GetTempFolderPath();
        //                if (!Directory.Exists(storagePath))
        //                {
        //                    Directory.CreateDirectory(storagePath);
        //                }

        //                string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
        //                string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
        //                string fullPath = Path.Combine(storagePath, newFileName);

        //                using (var stream = new FileStream(fullPath, FileMode.Create))
        //                {
        //                    await file.CopyToAsync(stream);
        //                }

        //                if (ModuleImagesHelper.CheckImageIsNotCorrupted(fullPath))
        //                {
        //                    // Handle deletion and update based on signatureType enum
        //                    switch (signatureType)
        //                    {
        //                        case SignatureType.customersignature:
        //                            //if (!string.IsNullOrEmpty(obj.CustomerSignature) && !IsBase64Image(obj.CustomerSignature))
        //                            //{
        //                            //    await azureBlobServices.DeleteFile(obj.CustomerSignature);
        //                            //}
        //                            obj.CustomerSignature = await azureBlobServices.UploadFile(fullPath);
        //                            break;

        //                        case SignatureType.inspectorsignature:
        //                            //if (!string.IsNullOrEmpty(obj.InspectorSignature) && !IsBase64Image(obj.InspectorSignature))
        //                            //{
        //                            //    await azureBlobServices.DeleteFile(obj.InspectorSignature);
        //                            //}
        //                            obj.InspectorSignature = await azureBlobServices.UploadFile(fullPath);
        //                            break;

        //                        case SignatureType.responsiblesignature:
        //                            //if (!string.IsNullOrEmpty(obj.ResponsibleSignature) && !IsBase64Image(obj.ResponsibleSignature))
        //                            //{
        //                            //    await azureBlobServices.DeleteFile(obj.ResponsibleSignature);
        //                            //}
        //                            obj.ResponsibleSignature = await azureBlobServices.UploadFile(fullPath);
        //                            break;

        //                        default:
        //                            throw new ArgumentOutOfRangeException();
        //                    }

        //                    await _dbRepository.Update(obj);

        //                    return signatureType switch
        //                    {
        //                        SignatureType.customersignature => obj.CustomerSignature,
        //                        SignatureType.inspectorsignature => obj.InspectorSignature,
        //                        SignatureType.responsiblesignature => obj.ResponsibleSignature,
        //                        _ => null
        //                    };
        //                }
        //                else
        //                {
        //                    throw new Exception("Uploaded image is corrupted.");
        //                }
        //            }
        //        }
        //        else
        //        {
        //            throw new Exception("No file provided.");
        //        }
        //    }
        //    return NotFound();
        //}

        [HttpGet("get_sign_base64/{inspection_id}/{signatureType}")]
        public async Task<ActionResult<string>> GetBase64ContentForSign(int inspection_id, SignatureType signatureType)
        {
            var obj = await _dbRepository.GetById(inspection_id);
            if (obj != null)
            {
                string signUrl = string.Empty;
                switch (signatureType)
                {
                    case SignatureType.customersignature:
                        signUrl = obj.CustomerSignature;
                        break;

                    case SignatureType.inspectorsignature:
                        signUrl = obj.InspectorSignature;
                        break;

                    case SignatureType.responsiblesignature:
                        signUrl = obj.ResponsibleSignature;
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
                if (!string.IsNullOrEmpty(signUrl))
                {
                    if (IsBase64Image(signUrl)) return signUrl;
                    using (var httpClient = new HttpClient())
                    {
                        try
                        {
                            byte[] imageBytes = await httpClient.GetByteArrayAsync(signUrl);

                            return $"data:image/png;base64,{Convert.ToBase64String(imageBytes)}";
                        }
                        catch (Exception ex)
                        {
                            return null;
                        }
                    }
                }
            }
            return string.Empty;
        }


        [HttpGet]
        [Route("get_inspection_from_equipment_inspection_detail/{equipmentInspectionDetailId}")]
        public async Task<ActionResult<Inspection>> CreateInspectionFromInspectionSetting(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IDBRepository<Equipment> equipmentRepo,
            [FromServices] IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepo,
            [FromServices] IDBRepository<InspectionControlType> inspectionControlTypeRepo,
            int equipmentInspectionDetailId)
        {
            Inspection inspection = null;

            var equipmentInspectionDetail = await equipmentInspectionDetailRepo.GetById(equipmentInspectionDetailId);
            if (equipmentInspectionDetail != null)
            {
                var inspectionControlTypeObj = await inspectionControlTypeRepo.GetById(equipmentInspectionDetail.ControlTypeId);
                var equipmentObj = await equipmentRepo.GetById(equipmentInspectionDetail.EquipmentId);
                if (equipmentObj != null)
                {
                    var userId = _authServices.GetUserId();
                    inspection = new Inspection()
                    {
                        ControlNumber = await dBProcedureRepository.GetNextInspectionNumber(),
                        Date = DateTime.Now.Date,
                        EquipmentId = equipmentInspectionDetail.EquipmentId,
                        TypeId = equipmentInspectionDetail.ControlTypeId,
                        ChecklistTemplateId = equipmentInspectionDetail.ChecklistId,
                        CustomerId = equipmentObj.Customer_Id,
                        Status = Constants.INSPECTION_STATUS_NOT_CONTROLLED
                    };

                    inspection.NextInspection = await _inspectionServices.CalculateNextInspectionDate(equipmentObj, inspectionControlTypeObj, inspection.Date.Value);

                    return inspection;
                }
            }
            else
            {
                return NotFound();
            }

            return inspection;
        }

        [HttpPost]
        public async Task<ActionResult<Inspection>> Post(
            [FromServices] IDBRepository<UserSignature> userSignatureRepo,
            [FromServices] IDBRepository<Translation> translationRepo,
            [FromServices] IDBRepository<Contact> contactRepo,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            Inspection obj)
        {

            obj.CreatedBy = _authServices.GetUserId();
            obj.CreatedAt = DateTime.Now;
            obj.ModifiedBy = obj.CreatedBy;
            obj.ModifiedAt = DateTime.Now;
            obj.InspectedBy = _authServices.GetUserId();

            var userSignatureObj = await userSignatureRepo.GetSingle(x => x.UserId == obj.InspectedBy);
            if (userSignatureObj != null && !string.IsNullOrEmpty(userSignatureObj.Signature))
            {
                if(string.IsNullOrEmpty(userSignatureObj.SignatureUrl) || string.IsNullOrWhiteSpace(userSignatureObj.SignatureUrl))
                {
                    userSignatureObj = await _inspectionServices.SyncUserSignature(userSignatureObj.UserId, userSignatureObj.Signature);
                }

                obj.InspectorSignature = userSignatureObj.SignatureUrl ?? userSignatureObj.Signature;
            }

            if (string.IsNullOrEmpty(obj.ControlNumber)) obj.ControlNumber = await dBProcedureRepository.GetNextInspectionNumber();

            // sync to sharepoint
            obj = await _sharePointFolderServices.SyncInspectionFolder(obj);

            if (obj.CustomerId != null && obj.CustomerId > 0)
            {
                var customerContacts = await contactRepo.GetMultiple(x => x.Customer_Id == obj.CustomerId);
                if (customerContacts != null && customerContacts.Any())
                {
                    var customerContact = customerContacts.OrderByDescending(x => x.IsMain).FirstOrDefault();

                    if (customerContact != null)
                    {
                        obj.ContactId = customerContact.Id;
                    }
                }
            }

            //do inspection number unique validation
            if (!string.IsNullOrEmpty(obj.ControlNumber))
            {
                var existingObj = await _dbRepository.GetSingle(x => x.ControlNumber == obj.ControlNumber);
                if (existingObj != null)
                {
                    var translationObj = await translationRepo.GetSingle(x => x.SectionKey == "inspection" && x.Key == "controlNumberExistsWarning");
                    var warningMsg = "Controlnumber has been used. Please change it.";

                    if (translationObj != null)
                    {
                        var lang = _authServices.GetSystemLang();
                        warningMsg = TranslationHelper.GetTextByTranslationKey("message.inspection.controlNumberExistsWarning", lang, new List<Translation>() { translationObj });
                    }

                    throw new Exception(warningMsg);
                }
            }

            var newObj = await _dbRepository.Add(obj);

            // create checklist if selected
            if (newObj != null && newObj.ChecklistTemplateId != null && newObj.ChecklistTemplateId > 0)
            {
                await _inspectionServices.CreateDefaultChecklists(newObj, newObj.ChecklistTemplateId ?? 0);
            }

            await _inspectionServices.UpdateOrderEquipmentRelation(newObj);

            return newObj;
        }

        [HttpPost]
        [Route("check_can_create_inpsections_for_selected_equipments")]
        public async Task<List<EquipmentDetailForCreateInspection>> CheckCanCreateInspectionForSelctedEquipments(
            [FromServices] IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepo,
            [FromBody] List<int> equipment_ids, int controltype_id)
        {
            var results = new List<EquipmentDetailForCreateInspection>();
            if (controltype_id == 0)
            {
                throw new Exception("control type id must be passed..");
            }
            if (equipment_ids != null && equipment_ids.Any())
            {
                var equipments = await _equipmentRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                if (equipments != null && equipments.Any())
                {
                    var equipmentInspectionDetails = await equipmentInspectionDetailRepo.GetMultiple(x => x.ControlTypeId == controltype_id && equipment_ids.Contains(x.EquipmentId));

                    foreach (var equipment in equipments)
                    {
                        var equipmentInspectionInfo = equipmentInspectionDetails.FirstOrDefault(x => x.EquipmentId == equipment.Id);

                        var obj = new EquipmentDetailForCreateInspection()
                        {
                            Id = equipment.Id,
                            Number = equipment.Number,
                            Serial_Number = equipment.Serial_Number,
                            Machine = equipment.Machine,
                            ChecklistIdExists = equipmentInspectionInfo != null && equipmentInspectionInfo.ChecklistId != null && equipmentInspectionInfo.ChecklistId > 0,
                            ControlTypeExists = equipmentInspectionInfo != null
                        };
                        results.Add(obj);
                    }
                }
            }

            return results;
        }


        [HttpPost]
        [Route("create_inpsections_from_equipment")]
        public async Task<IEnumerable<Inspection>> CreateOrders(
            [FromServices] IInspectionServices inspectionServices,
            [FromBody] CreateOrderFromEquipmentsModel model)
        {
            var createdOrderIds = await inspectionServices.CreateInspectionsFromEquipment(model);

            return createdOrderIds;
        }

        [HttpPost]
        [Route("update_order_relation/{id}")]
        public async Task<ActionResult<Inspection>> UpdateOrderRelation(int id, int order_id)
        {
            var inspectionObj = await _dbRepository.GetById(id);

            if (inspectionObj != null)
            {
                inspectionObj.OrderId = order_id;
                inspectionObj = await _dbRepository.Update(inspectionObj);
            }
            else
            {
                return NotFound();
            }

            return inspectionObj;
        }

        [HttpGet]
        [Route("get_next_inspection_date/{equipment_id}/{inspection_type_id}/{inspection_date}")]
        public async Task<DateTime> GetNextInspectioDate(
            [FromServices] IDBRepository<InspectionControlType> inspectionControlTypeRepo,
            int equipment_id, int inspection_type_id, DateTime inspection_date)
        {
            var equipmentObj = await _equipmentRepository.GetById(equipment_id);
            if(equipmentObj == null)
            {
                throw new Exception("Equipment not found!");
            }

            var inspectionType = await inspectionControlTypeRepo.GetById(inspection_type_id);
            if(inspectionType == null)
            {
                throw new Exception("Inspection type is not found!");
            }

            return await _inspectionServices.CalculateNextInspectionDate(equipmentObj, inspectionType, inspection_date);
        }
        

        [HttpPut("{id}")]
        public async Task<ActionResult<Inspection>> Put(int id, Inspection obj)
        {
            if (obj != null)
            {
                var userId = _authServices.GetUserId();
                var newObj = await _sharePointFolderServices.SyncInspectionFolder(obj);
                newObj.ModifiedBy = userId;
                newObj.ModifiedAt = DateTime.Now;

                newObj = await _dbRepository.Update(newObj);

                await _inspectionServices.UpdateOrderEquipmentRelation(newObj);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("has_machine_service_checklist/{id}")]
        public async Task<ActionResult<bool>> HasMachineServiceChecklist(int id,
            [FromServices] IInspectionServices inspectionServices)
        {
            return await inspectionServices.InspectionHasMachineServiceChecklists(id);
        }

        [HttpPost("finalize_inspection/{id}")]
        public async Task<ActionResult<InspectionDetailViewModel>> FinalizeInspection(int id, string overwriteStatus,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            [FromServices] IInspectionServices inspectionServices)
        {
            var existingObj = await _dbRepository.GetById(id);
            if (existingObj != null)
            {
                // check if inspection has checklist
                var inspectionChecklists = await _inspectionChecklistRepository.GetMultiple(x => x.Inspection_Id == existingObj.Id);
                if (inspectionChecklists != null && inspectionChecklists.Any())
                {
                    /*var notCompletedChecklists = inspectionChecklists.Where(x => x.Status != 2 && x.MachineServiceRadioStatus != 2).ToList();
                    if (notCompletedChecklists.Count() > 0) return StatusCode(205);*/

                    /* Updated status to completed to unlocked checklists */
                    var inspectionChecklistsToUpdateStatus = inspectionChecklists.Where(x => x.Status != 2 || x.Is_Approved != true).ToList(); // x.MachineServiceRadioStatus == "Ja" && 
                    Dictionary<string, object> updateProperty = new Dictionary<string, object>();
                    updateProperty.Add("status", 2);
                    updateProperty.Add("is_approved", 1);
                    var updatedChecklists = await _inspectionChecklistRepository.UpdateMultiple(inspectionChecklistsToUpdateStatus, updateProperty);

                    if (updatedChecklists != null)
                    {
                        foreach (var inspectionChecklist in updatedChecklists)
                        {
                            await inspectionServices.AddProductsToOverviewWhenChecklistCompleted(existingObj, inspectionChecklist);
                        }
                    }

                    var userId = _authServices.GetUserId();
                    existingObj.isFinalized = true;
                    // Set status based on the checklist's defect status
                    var inpsectionChecklits = inspectionChecklists.Where(x => x.DefectCounts != null && (int)x.DefectCounts > 0);
                    string inspectionStatus = string.Empty;
                    
                    var havingDefects3 = inspectionChecklists.Any(x => x.DefectCounts != null && (int)x.DefectCounts > 0);
                    var havingDefects1Or2 = inpsectionChecklits.Any(x => (x.Defect1TotalCount != null && x.Defect1TotalCount > 0)
                                                                                        || (x.Defect2TotalCount != null && x.Defect2TotalCount > 0));

                    var havingDefects = havingDefects1Or2 || havingDefects3;

                    if (havingDefects) // One or more checklist has defects
                    {
                        var isAllDefectsApproved = inpsectionChecklits.All(x => x.DefectCounts == x.DefectsApproved);
                        if (havingDefects3 && !isAllDefectsApproved)
                        {
                            inspectionStatus = Constants.INSPECTION_STATUS_NOT_APPROVED;
                        } 
                        else
                        {
                            inspectionStatus = Constants.INSPECTION_STATUS_REPAIRED_APPROVED;

                            if (havingDefects1Or2)
                            {
                                inspectionStatus = Constants.INSPECTION_STATUS_REPAIRED_APPROVED_WITH_REMARKS;
                            }
                        }
                        //inspectionStatus = isAllDefectsApproved ? Constants.INSPECTION_STATUS_REPAIRED_APPROVED : Constants.INSPECTION_STATUS_NOT_APPROVED;

                        //if (inspectionStatus == Constants.INSPECTION_STATUS_REPAIRED_APPROVED)
                        //{
                        //    if (inspectionStatus == Constants.INSPECTION_STATUS_REPAIRED_APPROVED)
                        //    {
                        //        var isHavingSmallDefects = inpsectionChecklits.Any(x => (x.Defect1TotalCount != null && x.Defect1TotalCount > 0)
                        //                                                                || (x.Defect2TotalCount != null && x.Defect2TotalCount > 0));

                        //        if (isHavingSmallDefects)
                        //        {
                        //            inspectionStatus = Constants.INSPECTION_STATUS_REPAIRED_APPROVED_WITH_REMARKS;
                        //        }
                        //    }
                        //}
                    }
                    else // No defects in checklists
                    {
                        bool isAllAreYes = inspectionChecklists.All(x => !string.IsNullOrEmpty(x.MachineServiceRadioStatus) && string.Equals(x.MachineServiceRadioStatus, "Ja", StringComparison.OrdinalIgnoreCase));
                        if (isAllAreYes)
                        {
                            inspectionStatus = Constants.INSPECTION_STATUS_APPROVED;
                        }
                    }

                    // If at all there is no defects or defects are approved then check if there are checklist's status not completed. // as discussion with Ruban/Vitali on 21.02.2024, don't consider Yes/No for Inspection Status change, just consider defects solved/not.
                    /*var statusNotCompletedChecklists = inspectionChecklists.Where(x => x.Status != 2);
                    if ((inspectionStatus == Constants.INSPECTION_STATUS_APPROVED || inspectionStatus == Constants.INSPECTION_STATUS_REPAIRED_APPROVED) && statusNotCompletedChecklists.Count() > 0)
                    {
                        inspectionStatus = Constants.INSPECTION_STATUS_NOT_APPROVED;
                    }*/

                    var statusNotCompletedChecklists = inspectionChecklists.Any(x => string.IsNullOrEmpty(x.MachineServiceRadioStatus) || (string.Equals(x.MachineServiceRadioStatus, "Nei", StringComparison.OrdinalIgnoreCase)));
                    if (statusNotCompletedChecklists)
                    {
                        inspectionStatus = Constants.INSPECTION_STATUS_NOT_APPROVED;
                    }

                    if(string.IsNullOrEmpty(inspectionStatus))
                    {
                        //if no state was found, then set it to not approved
                        inspectionStatus = Constants.INSPECTION_STATUS_NOT_APPROVED;
                    }

                    // this is to make sure if it is not machineservice checklist, then set the value from user.
                    if (!string.IsNullOrEmpty(overwriteStatus))
                    {
                        inspectionStatus = overwriteStatus;
                    }

                    existingObj.Status = inspectionStatus;

                    if (existingObj.Status == Constants.INSPECTION_STATUS_APPROVED || existingObj.Status == Constants.INSPECTION_STATUS_REPAIRED_APPROVED)
                    {
                        existingObj.ApprovedBy = userId;
                        existingObj.ApprovedAt = DateTime.Now;
                    }
                    existingObj.ModifiedBy = userId;
                    existingObj.ModifiedAt = DateTime.Now;
                    UpdateEquipmentNextInspectionDate(existingObj, existingObj.EquipmentId ?? 0);
                    var newObj = await _dbRepository.Update(existingObj);
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@id", newObj.Id);
                    return await dBProcedureRepository.GetInspectionDetailView(parameters);
                } else return StatusCode(204); // No checklist found for the inspection.
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("update_by_property/{id}")]
        public async Task<ActionResult<Inspection>> UpdatebyProperty(int id, Dictionary<string, object> parameters)
        {
            var existingObj = await _dbRepository.GetById(id);
            if (parameters != null)
            {
                var userId = _authServices.GetUserId();
                parameters.Add("ModifiedBy", userId);
                parameters.Add("ModifiedAt", DateTime.Now);

                var newObj = await _dbRepository.Update(existingObj, parameters);

                // #23456:
                await _inspectionServices.UpdateOrderEquipmentRelation(newObj);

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
            var obj = await _dbRepository.GetById(id);
            if (obj != null)
            {
                await _dbRepository.Delete(obj);

                await _inspectionServices.UpdateOrderEquipmentRelation(obj, true);

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("relate_to_order")]
        public async Task<ActionResult<bool>> RelateToOrder(MultipleIntIds ids, int order_id)
        {
            if (ids != null && ids.ids != null)
            {
                if (order_id > 0)
                {
                    var inspections = await _dbRepository.GetMultiple(x => ids.ids.Contains(x.Id));

                    if (inspections != null && inspections.Any())
                    {
                        foreach(var inspection in inspections)
                        {
                            inspection.OrderId = order_id;
                            var newObj = await _dbRepository.Update(inspection);

                            await _inspectionServices.UpdateOrderEquipmentRelation(newObj);
                        }
                    }
                }

                return true;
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
                var inspections = await _dbRepository.GetMultiple(x => ids.ids.Contains(x.Id));

                if (inspections != null && inspections.Any())
                {
                    foreach (var inspection in inspections)
                    {
                        await _dbRepository.Delete(inspection);

                        await _inspectionServices.UpdateOrderEquipmentRelation(inspection, true);
                    }
                }

                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("change_checklist_status/{inspection_id}")]
        public async Task<ActionResult<bool>> ChangeChecklistStatus(int inspection_id)
        {
            var inspectionChecklists = await _inspectionChecklistRepository.GetMultiple(x => x.Inspection_Id == inspection_id && x.Status == 2);
            if (inspectionChecklists != null && inspectionChecklists.Count() > 0)
            {
                Dictionary<string, object> updateProperties = new Dictionary<string, object>();
                updateProperties.Add("status", 1);
                await _inspectionChecklistRepository.UpdateMultiple(inspectionChecklists.ToList(), updateProperties);
            }
            var inspectionObj = await _dbRepository.GetById(inspection_id);
            if (inspectionObj != null)
            {
                // inspectionObj.Status = Constants.INSPECTION_STATUS_NOT_CONTROLLED;
                inspectionObj.isFinalized = false;
                inspectionObj.ModifiedBy = _authServices.GetUserId();
                inspectionObj.ModifiedAt = DateTime.Now;
                await _dbRepository.Update(inspectionObj);
                return true;
            }
            return false;
        }
        
        private async void UpdateEquipmentNextInspectionDate(Inspection inspectionObj, int EquipmentId)
        {
            if (inspectionObj != null && inspectionObj.NextInspection != null
                && inspectionObj.EquipmentId != null && inspectionObj.EquipmentId > 0 
                && inspectionObj.TypeId != null && inspectionObj.TypeId > 0)
            {
                var equipmentInspectionDetail = await _equipmentInspectionDetialRepository.GetSingle(x => x.ControlTypeId == inspectionObj.TypeId && x.EquipmentId == EquipmentId);
                if (equipmentInspectionDetail != null)
                {
                    equipmentInspectionDetail.CalculatedNextVisitDate = inspectionObj.NextInspection;
                    await _equipmentInspectionDetialRepository.Update(equipmentInspectionDetail);
                }
            } 
        }

        private bool IsBase64Image(string str)
        {
            var base64ImagePattern = @"^data:image\/[a-zA-Z]+;base64,";
            var regex = new Regex(base64ImagePattern, RegexOptions.Compiled);
            return regex.IsMatch(str);
        }
    }
}
