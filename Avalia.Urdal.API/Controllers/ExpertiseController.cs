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
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ExpertiseController : ControllerBase
    {
        private readonly IDBRepository<Expertise> _dBRepository;
        private readonly IDBRepository<ExpertiseType> _expertiseTypeRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        public ExpertiseController(IDBRepository<Expertise> dBRepository,
            IDBRepository<ExpertiseType> expertiseTypeRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Translation> translationRepository,
            IDBProcedureRepository dBProcedureRepository,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IAuthServices authServices)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;
            _translationRepository = translationRepository;
            _dBRepository = dBRepository;
            _expertiseTypeRepository = expertiseTypeRepository;
            _userRepository = userRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Expertise>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.ToList();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Expertise>> Get(int id)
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


        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ExpertisePaginationModel>>> PaginateAndFilter(ExpertisePaginationRequest paginationRequest)
        {
            return await PaginateExpertise(paginationRequest);
        }

        [HttpPost]
        [Route("get_matrix_view")]
        public async Task<ActionResult<ExpertiseMatrixViewResponse>> ExpertiseListByMatrixView() // ExpertisePaginationRequest paginationRequest
        {
            return await PaginateExpertiseMatrixView(); // paginationRequest
        }

        private async Task<PaginationResponse<ExpertisePaginationModel>> PaginateExpertise(ExpertisePaginationRequest paginationRequest)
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

            PaginationResponse<ExpertisePaginationModel> expertisePaginationResult = new PaginationResponse<ExpertisePaginationModel>();

            if (length <= 0) length = Int32.MaxValue;
            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            parameters.Add("@expiresFrom", paginationRequest.ExpiresFrom != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.ExpiresFrom) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@expiresTo", paginationRequest.ExpiresTo != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.ExpiresTo) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@userId", paginationRequest.UserId ?? 0);
            parameters.Add("@typeId", paginationRequest.TypeId ?? 0);
            parameters.Add("@progressId", paginationRequest.ProgressId ?? 0);

            expertisePaginationResult.items = await _dBProcedureRepository.PaginateExpertise(parameters);
            expertisePaginationResult.total = expertisePaginationResult.items != null && expertisePaginationResult.items.Any() ? (expertisePaginationResult.items.FirstOrDefault().Total ?? 0) : 0;

            return expertisePaginationResult;
        }


        private async Task<ExpertiseMatrixViewResponse> PaginateExpertiseMatrixView()
        {
            DynamicParameters parameters = new DynamicParameters();
            ExpertiseMatrixViewResponse expertiseMatrixViewResponse = new ExpertiseMatrixViewResponse();
            expertiseMatrixViewResponse.Users = await _userRepository.GetMultipleWithProjection<DTO_UserSimplifiedModelWithUserName>(x => x.Is_Active != null && (bool)x.Is_Active && x.IsSystemUser != true);
            expertiseMatrixViewResponse.ExpertiseTypes = await _expertiseTypeRepository.GetMultiple(x => x.IsActive != null && (bool)x.IsActive);
            var expertiseUserReport = await _dBProcedureRepository.PaginateExpertiseMatrixView(parameters);
            if (expertiseUserReport != null && expertiseUserReport.Count() > 0)
            {
                expertiseMatrixViewResponse.UsersExpertiseReport = new Dictionary<string, UserExpertise>();
                foreach (var item in expertiseUserReport)
                {
                    UserExpertise userExpertise = new UserExpertise();
                    userExpertise.HasExpertise = item.HasExpertise;
                    userExpertise.ExpertiseStatus = item.ExpertiseStatus;

                    string key = $"{item.ExpertiseId}_{item.UserId}";
                    expertiseMatrixViewResponse.UsersExpertiseReport[key] = userExpertise;
                }
            }
            return expertiseMatrixViewResponse;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Expertise> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }


        [HttpPost]
        public async Task<ActionResult<Expertise>> Post([FromServices] INotificationHangfireServices notificationHangfireServices,
                                                        [FromServices] IAuthServices authServices,
                                                        Expertise obj)
        {
            //sync to sharepoint
            obj = await _sharePointFolderServices.SyncExpertiseFolder(obj);

            var newObj = await _dBRepository.Add(obj);

            var dbName = authServices.GetDbName();

            await notificationHangfireServices.CreateJobToExpertiseExpiredReminder(dbName, obj.Id);

            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Expertise>> Put([FromServices] INotificationHangfireServices notificationHangfireServices,
                                                       [FromServices] IAuthServices authServices,
                                                       [FromBody] Expertise parameters, int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var oldObjClone = CommonHelper.Clone(obj);

                string oldTitle = obj.Title;
                var newObj = await _dBRepository.Update(parameters);

                newObj = await _sharePointFolderServices.SyncExpertiseFolder(newObj);

                if (oldTitle != newObj.Title)
                {
                    await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Title);
                }

                var newObjClone = CommonHelper.Clone(newObj);

                if ((oldObjClone.Notification != newObjClone.Notification))
                {
                    var dbName = authServices.GetDbName();

                    await notificationHangfireServices.CreateJobToExpertiseExpiredReminder(dbName, obj.Id);
                }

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
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                // delete the reminder jobs
                if (!string.IsNullOrEmpty(obj.ExpertiseExpiredReminderJobId))
                {
                    Hangfire.BackgroundJob.Delete(obj.ExpertiseExpiredReminderJobId);
                }

                return await _dBRepository.Delete(obj);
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
                // delete the reminder jobs
                var records = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                if (records != null && records.Any())
                {
                    foreach(var record in records)
                    {
                        if (!string.IsNullOrEmpty(record.ExpertiseExpiredReminderJobId))
                        {
                            Hangfire.BackgroundJob.Delete(record.ExpertiseExpiredReminderJobId);
                        }
                    }
                }

                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(ExpertisePaginationRequest paginationRequest)
        {
            var expertises = await PaginateExpertise(paginationRequest);
            var filePath = await ConstructXlsx(expertises.items);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("check_if_same_already_exists")]
        public async Task<bool> ExportXlsx(Expertise expertiseObj)
        {
            if (expertiseObj != null)
            {
                return await CheckIfUserWithExpertiseAlreadyAdded(expertiseObj);
            }
            else return false;
        }
        private async Task<bool> CheckIfUserWithExpertiseAlreadyAdded(Expertise expertiseObj)
        {
            var isExists = false;
            var obj = await _dBRepository.GetSingle(x => x.UserId == expertiseObj.UserId && x.ExpertiseType == expertiseObj.ExpertiseType);
            if (obj != null && obj.Id != 0)
            {
                isExists = true;
            }
            return isExists;
        }

        [HttpGet]
        [Route("get_certificate_no/{userId}")]
        public async Task<string> GetCertificateNumberForUser(int userId)
        {
            if (userId != 0)
            {
                return await getUserCertificateNumber(userId);
            }
            else return string.Empty;
        }

        private async Task<string> getUserCertificateNumber(int userId)
        {
            var protocolTypes = await _expertiseTypeRepository.GetMultiple(x => x.IsDefaultInProtocol == true);
            if (protocolTypes != null)
            {
                var protocolList = protocolTypes.Select(x => x.Id).ToList();
                if (protocolList != null && protocolList.Count > 0)
                {
                    var obj = await _dBRepository.GetSingle(x => x.UserId == userId && protocolList.Contains(x.ExpertiseType ?? 0));
                    if (obj != null)
                    {
                        return obj.CertificateNumber;
                    }
                }
            }
            return string.Empty;
        }

        private async Task<string> ConstructXlsx(IEnumerable<ExpertisePaginationModel> expertises)
        {
            string tempDir = CommonHelper.GetTempFolderPath();

            var lang = _authServices.GetSystemLang();
            var translations = await _translationRepository.GetAll();

            string filePath = tempDir + "Expertise_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Expertise");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.documents.title", lang, translations); // "Title";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.user", lang, translations);  // "Employee";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expertiseType", lang, translations);  // "Expertise Type";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expires", lang, translations);  // "Expires";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.description", lang, translations);  // "Description";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expertiseProgress", lang, translations);  // "Expertise Type";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;


                if (expertises.Any())
                {
                    // store product meta data 
                    foreach (var expertise in expertises)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = expertise.Title;

                        if (!string.IsNullOrEmpty(expertise.User_Name))
                        {
                            worksheet.Cells[$"B{row}"].Value = expertise.User_Name;
                        }

                        if (!string.IsNullOrEmpty(expertise.Type_Name))
                        {
                            worksheet.Cells[$"C{row}"].Value = expertise.Type_Name;
                        }

                        if (expertise.Expires != null)
                        {
                            worksheet.Cells[$"D{row}"].Value = expertise.Expires.Value.ToString("dd.MM.yyyy");
                        }

                        if (!string.IsNullOrEmpty(expertise.Description))
                        {
                            worksheet.Cells[$"E{row}"].Value = expertise.Description;
                        }

                        if (!string.IsNullOrEmpty(expertise.Progress_Name))
                        {
                            worksheet.Cells[$"F{row}"].Value = expertise.Progress_Name;
                        }
                    }
                }

                for (int i = 1; i <= 6; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }
    }
}
