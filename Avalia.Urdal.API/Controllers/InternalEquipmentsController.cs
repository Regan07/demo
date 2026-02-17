using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class InternalEquipmentsController : ControllerBase
    {
        private readonly IDBRepository<InternalEquipment> _dBRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingsRepository;
        private readonly IDBRepository<InternalEquipmentApprovalHistory> _approvalHistoryRepository;
        private readonly IDBRepository<User> _userDBRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<InternalEquipmentChecklist> _internalEquipmentChecklist;
        private readonly IDBRepository<InternalEquipmentUsageHistory> _internalEquipmentUsageHistory;
        private readonly IDBRepository<SystemCertificate> _systemCertificateRepository;

        public InternalEquipmentsController(IDBRepository<InternalEquipment> dBRepository,
            IDBProcedureRepository dBProcedureRepository,
            IDBRepository<CommonSetting> commonSettingsRepository,
            IDBRepository<InternalEquipmentApprovalHistory> approvalHistoryRepository,
             IDBRepository<User> userDBRepository,
             IDBRepository<Translation> translationRepository,
            IAuthServices authServices,
            IDBRepository<InternalEquipmentChecklist> internalEquipmentChecklist,
            IDBRepository<InternalEquipmentUsageHistory> internalEquipmentUsageHistory,
            IDBRepository<SystemCertificate> systemCertificateRepository)
        {
            _dBProcedureRepository = dBProcedureRepository;
            _authServices = authServices;
            _dBProcedureRepository = dBProcedureRepository;
            _dBRepository = dBRepository;
            _approvalHistoryRepository = approvalHistoryRepository;
            _userDBRepository = userDBRepository;
            _translationRepository = translationRepository;
            _commonSettingsRepository = commonSettingsRepository;
            _internalEquipmentChecklist = internalEquipmentChecklist;
            _internalEquipmentUsageHistory = internalEquipmentUsageHistory;
            _systemCertificateRepository = systemCertificateRepository;
        }

        [HttpGet]
        public async Task<List<InternalEquipment>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.Number).ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<InternalEquipment>> Get(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpGet("get_view/{id}")]
        public async Task<ActionResult<InternalEquipmentViewModel>> GetView(int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<InternalEquipmentViewModel>(JsonConvert.SerializeObject(obj));
                result.InternalEquipmentChecklistCount = await _internalEquipmentChecklist.GetTotalCount(x => x.InternalEquipment_Id == id);
                var internalEquipmentHistory = await _internalEquipmentUsageHistory.GetMultiple(x => x.InternalEquipmentId == id);
                if (internalEquipmentHistory != null && internalEquipmentHistory.Any())
                {
                    var latestRecord = internalEquipmentHistory
                        .OrderByDescending(record => record.Id)
                        .FirstOrDefault();
                    result.InternalEquipmentHistoryId = latestRecord.Id;
                    result.CheckedInAt = latestRecord.CheckedInAt;
                    result.CheckedOutAt = latestRecord.CheckedOutAt;
                    result.CheckedInBy = latestRecord.CheckedInBy;
                    result.CheckedOutBy = latestRecord.CheckedOutBy;
                }
                return result;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InternalEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<InternalEquipmentViewModel>>> PaginateAndFilter(
            InternalEquipmentPaginationRequest paginationRequest)
        {

            return await PaginateInternalEquipments(paginationRequest);
        }

        [HttpPost]
        public async Task<ActionResult<InternalEquipment>> Post(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            InternalEquipment obj)
        {
            var equipmentExistWithSameNum = await _dBRepository.GetSingle(x => x.Number == obj.Number);
            if (equipmentExistWithSameNum != null)
            {
                throw new Exception("Same number exists in another internal equipment !");
            }


            obj.UpdatedBy = _authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);

            //sync to sharepoint
            newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
            return await _dBRepository.Update(newObj);
        }


        [HttpPost]
        [Route("copy_equipments")]
        public async Task<ActionResult<bool>> CopyEquipments(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromBody] List<int> equipmentIds)
        {
            if (equipmentIds != null && equipmentIds.Count > 0)
            {
                var allEquipmentsResult = await _dBRepository.GetAll();
                var allEquipments = allEquipmentsResult.ToList();
                var allEquipmentsWithoutReference = CommonHelper.Clone(allEquipments);
                var equipments = allEquipments.Where(x => equipmentIds.Contains(x.Id));
                // var allEquipmentProducts = equipmentProductRepository.GetAll();
                var userId = _authServices.GetUserId();

                foreach (var equipment in equipments)
                {
                    var newObj = CommonHelper.Clone(equipment);
                    newObj.Id = 0;
                    newObj.SharePoint_Id = null;
                    newObj.SharePoint_Link = null;
                    newObj.UpdatedBy = userId;
                    int equipmentCloneNumber = 1;

                    if (!string.IsNullOrEmpty(newObj.Machine))
                    {
                        newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                        while (allEquipmentsWithoutReference.Any(x => x.Machine == newObj.Machine))
                        {
                            equipmentCloneNumber++;
                            newObj.Machine = $"{newObj.Machine} ({equipmentCloneNumber})";
                        }
                    }
                    else if (!string.IsNullOrEmpty(newObj.Number))
                    {
                        newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                        while (allEquipmentsWithoutReference.Any(x => x.Number == newObj.Number))
                        {
                            equipmentCloneNumber++;
                            newObj.Number = $"{newObj.Number} ({equipmentCloneNumber})";
                        }
                    }
                    else if (!string.IsNullOrEmpty(newObj.Serial_Number))
                    {
                        newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                        while (allEquipmentsWithoutReference.Any(x => x.Serial_Number == newObj.Serial_Number))
                        {
                            equipmentCloneNumber++;
                            newObj.Serial_Number = $"{newObj.Serial_Number} ({equipmentCloneNumber})";
                        }
                    }

                    //sync to sharepoint
                    newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
                    newObj = await _dBRepository.Add(newObj);

                    allEquipmentsWithoutReference.Add(newObj);

                    //copy the equipment products 
                    /*var equipmentProducts = allEquipmentProducts.FindAll(x => x.Equipment_Id == equipment.Id);
                    if (equipmentProducts.Count > 0)
                    {
                        foreach (var item in equipmentProducts)
                        {
                            item.Id = 0;
                            item.Equipment_Id = newObj.Id;
                        }
                        equipmentProductRepository.AddMultiple(equipmentProducts);
                    }*/
                }
            }
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<InternalEquipment>> Put(
            [FromServices] IModuleFolderServices sharePointFolderServices,
            [FromServices] IDBRepository<User> userRepository,
            [FromServices] IDBRepository<CustomerBuilding> customerBuildingRepository,
            int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);
                newObj.UpdatedBy = _authServices.GetUserId();

                // sync to sharepoint
                newObj = await sharePointFolderServices.SyncInternalEquipmentFolder(newObj);
                return await _dBRepository.Update(newObj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPut("updatefollowup/{id}")]
        public async Task<ActionResult<bool>> UpdateFollowUp(int id, Equipment equipment)
        {
            bool isSet = false;
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null && equipment.FollowUp != null)
            {
                obj.FollowUp = equipment.FollowUp;
                await _dBRepository.Update(obj);
                isSet = true;
            }
            return isSet;
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(
            [FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            int id)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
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
            //[FromServices] IDBRepository<OrderEquipment> orderEquipmentRepo,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                var objs = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                //var allOrderEquipments = await orderEquipmentRepo.GetAll();
                foreach (var obj in objs)
                {
                    await _dBRepository.Delete(obj);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("approve")]
        public async Task<ActionResult<bool>> ApproveEquipments([FromBody] List<int> equipmentIds)
        {
            if (equipmentIds != null)
            {
                var objs = await _dBRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
                foreach (var obj in objs)
                {
                    InternalEquipmentApprovalHistory approvalHistory = new InternalEquipmentApprovalHistory();
                    approvalHistory.InternalEquipmentId = obj.Id;
                    approvalHistory.ApprovedBy = _authServices.GetUserId();
                    approvalHistory.ApprovedOn = DateTime.Now;
                    await _approvalHistoryRepository.Add(approvalHistory);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("approval_query")]
        public async Task<ActionResult<dynamic>> ApprovalQuery(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InternalEquipmentApprovalHistory> pDOData, PDOQuery query)
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(InternalEquipmentPaginationRequest paginationRequest)
        {
            var intenalEquipments = await PaginateInternalEquipments(paginationRequest);
            var filePath = await ConstructXlsx(intenalEquipments.items);
            return Path.GetFileName(filePath);
        }


        private async Task<string> ConstructXlsx(IEnumerable<InternalEquipmentViewModel> internalEquipments)
        {
            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            var internalApprovalList = await _approvalHistoryRepository.GetAll();
            var usersList = await _userDBRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();
            var commonSettings = await _commonSettingsRepository.GetSingle(x => x.Id > 0);
            if (commonSettings == null) commonSettings = new CommonSetting();
            var systemCertificate = await _systemCertificateRepository.GetSingle(x => x.Id > 0);
            if (systemCertificate == null) systemCertificate = new SystemCertificate();
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Internal_Equipments_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Internal Equipments");
                int row = 1;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.company", lang, translations); // "Company";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = commonSettings.PartyName;

                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.certificateCategory", lang, translations); // "Certificate category";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = systemCertificate.CertificateCategory;

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.certificateNr", lang, translations); // "Certificatenr";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = systemCertificate.CertificateNumber;
                row++;

                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.companyNr", lang, translations); // "Companynr";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = commonSettings.OrganizationNumber;

                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.responsible", lang, translations);  // "Responsible";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = commonSettings.Responsible;

                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.companyAddress", lang, translations); // "Company address";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = commonSettings.Post_Address;

                //Headers
                row += 4;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serialNumber", lang, translations); // "Serial Number";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentName", lang, translations); // "Equipment Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentType", lang, translations); // "Equipment Type";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.ApprovedAt", lang, translations); // "Approved";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.timer.ApprovedBy", lang, translations);  // "Approved by";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.internalequipment.checkoutby", lang, translations);  // "Checked out by";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;


                if (internalEquipments.Count() > 0)
                {
                    foreach (var internalEquipment in internalEquipments)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = internalEquipment.Serial_Number;

                        if (!string.IsNullOrEmpty(internalEquipment.Machine))
                        {
                            worksheet.Cells[$"B{row}"].Value = internalEquipment.Machine;
                        }

                        if (!string.IsNullOrEmpty(internalEquipment.Type_Name))
                        {
                            worksheet.Cells[$"C{row}"].Value = internalEquipment.Type_Name;
                        }

                        var lastApprovalRecord = internalApprovalList.Where(x => x.InternalEquipmentId == internalEquipment.Id).OrderByDescending(x => x.ApprovedOn).FirstOrDefault(x => x.ApprovedBy > 0);
                        if (lastApprovalRecord != null)
                        {
                            if (lastApprovalRecord.ApprovedOn != null)
                            {
                                worksheet.Cells[$"D{row}"].Value = lastApprovalRecord.ApprovedOn.Value.ToString("dd.MM.yyyy");
                            }
                            var approvedByObj = usersList.FirstOrDefault(x => x.Id == lastApprovalRecord.ApprovedBy);
                            if (approvedByObj != null && !string.IsNullOrEmpty(approvedByObj.Name))
                            {
                                worksheet.Cells[$"E{row}"].Value = approvedByObj.Name;
                            }
                        }
                        if (internalEquipment.CheckedOutBy != 0 && internalEquipment.CheckedInBy == 0)
                        {
                            var checkedOutBy = usersList.FirstOrDefault(x => x.Id == internalEquipment.CheckedOutBy);
                            if (checkedOutBy != null && !string.IsNullOrEmpty(checkedOutBy.Name))
                            {
                                worksheet.Cells[$"F{row}"].Value = checkedOutBy.Name;
                            }
                        }
                    }
                }

                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private async Task<PaginationResponse<InternalEquipmentViewModel>> PaginateInternalEquipments(InternalEquipmentPaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            PaginationResponse<InternalEquipmentViewModel> productsPaginationResult = new PaginationResponse<InternalEquipmentViewModel>();

            DynamicParameters parameters = new DynamicParameters();

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@search", searchTerm);
            parameters.Add("@plannedfilter", paginationRequest.PlannedFilter ?? 0);

            parameters.Add("@typeId", paginationRequest.Type_Id ?? 0);
            parameters.Add("@fabricateId", paginationRequest.FabricateId ?? 0);
            parameters.Add("@modelId", paginationRequest.ModelId ?? 0);

            bool filterServiceAgreement = (paginationRequest.ServiceAgreement != null && paginationRequest.ServiceAgreement == true);
            parameters.Add("@serviceagreement", filterServiceAgreement); // for now it added only for paginate equipments alone

            parameters.Add("@followupFrom", paginationRequest.Followup_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_From) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@followupTo", paginationRequest.Followup_To != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_To) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@nextVisitFrom", paginationRequest.From_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.From_Date) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@nextVisitTo", paginationRequest.To_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.To_Date) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"
            parameters.Add("@status", paginationRequest.Status);

            var typeIds = string.Empty;
            if (paginationRequest.Type_Ids != null && paginationRequest.Type_Ids.Count > 0)
            {
                typeIds = JsonConvert.SerializeObject(paginationRequest.Type_Ids);
            }
            parameters.Add("@typeIds", typeIds);

            var responsibleIds = string.Empty;
            if (paginationRequest.ResponsibleIds != null && paginationRequest.ResponsibleIds.Count > 0)
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.ResponsibleIds);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            productsPaginationResult.items = await _dBProcedureRepository.PaginateInternalEquipments(parameters);
            foreach (var product in productsPaginationResult.items)
            {
                var internalEquipmentHistory = await _internalEquipmentUsageHistory.GetMultiple(x => x.InternalEquipmentId == product.Id);
                if (internalEquipmentHistory != null && internalEquipmentHistory.Any())
                {
                    var latestRecord = internalEquipmentHistory
                        .OrderByDescending(record => record.Id)
                        .FirstOrDefault();
                    product.InternalEquipmentHistoryId = latestRecord.Id;
                    product.CheckedInAt = latestRecord.CheckedInAt;
                    product.CheckedOutAt = latestRecord.CheckedOutAt;
                    product.CheckedInBy = latestRecord.CheckedInBy;
                    product.CheckedOutBy = latestRecord.CheckedOutBy;
                }
            }
            productsPaginationResult.total = productsPaginationResult.items != null && productsPaginationResult.items.Count() > 0 ? (int)productsPaginationResult.items.FirstOrDefault().Total : 0;
            return productsPaginationResult;
        }
    }
}
