using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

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
        private readonly IDBRepository<ExpertiseSubtype> _expertiseSubtypeRepository;
        private readonly IDBRepository<User> _userRepository;
        private readonly IDBRepository<Department> _departmentRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBRepository<SystemConfiguration> _systemConfigurationRepository;
        public ExpertiseController(IDBRepository<Expertise> dBRepository,
            IDBRepository<ExpertiseType> expertiseTypeRepository,
            IDBRepository<ExpertiseSubtype> expertiseSubtypeRepository,
            IDBRepository<User> userRepository,
            IDBRepository<Department> departmentRepository,
            IDBRepository<Translation> translationRepository,
            IDBProcedureRepository dBProcedureRepository,
            IModuleFolderServices sharePointFolderServices,
            IDocumentManagementServices documentManagementServices,
            IAuthServices authServices,
            IConfiguration configuration,
            IWebHostEnvironment hostingEnvironment,
            IDBRepository<SystemConfiguration> systemConfigurationRepository)
        {
            _sharePointFolderServices = sharePointFolderServices;
            _documentManagementServices = documentManagementServices;
            _dBProcedureRepository = dBProcedureRepository;
            _translationRepository = translationRepository;
            _dBRepository = dBRepository;
            _expertiseTypeRepository = expertiseTypeRepository;
            _expertiseSubtypeRepository = expertiseSubtypeRepository;
            _userRepository = userRepository;
            _departmentRepository = departmentRepository;
            _authServices = authServices;
            _configuration = configuration;
            _hostingEnvironment = hostingEnvironment;
            _systemConfigurationRepository = systemConfigurationRepository;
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
                obj = await _sharePointFolderServices.SyncExpertiseFolder(obj); // 27074 - This is to constantly check if the flag for expertise sub folder is checked, and then sync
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
            parameters.Add("@subtypeId", paginationRequest.SubtypeId ?? 0);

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

            // await notificationHangfireServices.CreateJobToExpertiseExpiredReminder(dbName, obj.Id);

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
                    //await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Title);
                }

                var newObjClone = CommonHelper.Clone(newObj);

                //if ((oldObjClone.Notification != newObjClone.Notification))
                //{
                //    var dbName = authServices.GetDbName();

                //    await notificationHangfireServices.CreateJobToExpertiseExpiredReminder(dbName, obj.Id);
                //}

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
        [Route("generate_pdf/{id}")]
        public async Task<ActionResult<string>> GeneratePdfAsync(int id)
        {
            return Path.GetFileName(await GeneratePdfReportAsync(id));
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
        public async Task<string> GetCertificateNumberForUser(
            [FromServices] IUserAccessService userAccessServices,
            int userId)
        {
            if (userId != 0)
            {
                return await userAccessServices.GetUserCertificateNumber(userId);
            }
            else return string.Empty;
        }

        private async Task<string> ConstructXlsx(IEnumerable<ExpertisePaginationModel> expertises)
        {
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());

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
                // "Title";
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.documents.title", lang, translations);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                // "Employee";
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.user", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                // "Expertise Type";
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expertiseType", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expires", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.description", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.expertiseProgress", lang, translations);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.employee.certificateNumber", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;


                if (expertises.Any())
                {
                    // store product meta data 
                    foreach (var expertise in expertises)
                    {
                        row++;
                        worksheet.Cells[$"A{row}"].Value = expertise.Title ?? string.Empty;

                        worksheet.Cells[$"B{row}"].Value = expertise.User_Name ?? string.Empty;

                        worksheet.Cells[$"C{row}"].Value = expertise.Type_Name ?? string.Empty;

                        worksheet.Cells[$"D{row}"].Value = expertise.Expires != null ? expertise.Expires.Value.ToString("dd.MM.yyyy") : string.Empty;

                        worksheet.Cells[$"E{row}"].Value = expertise.Description ?? string.Empty;

                        worksheet.Cells[$"F{row}"].Value = expertise.Progress_Name ?? string.Empty;

                        worksheet.Cells[$"G{row}"].Value = expertise.CertificateNumber ?? string.Empty;
                    }
                }

                for (int i = 1; i <= 7; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private async Task<string> GeneratePdfReportAsync(int id)
        {
            var user = await _userRepository.GetById(id);
            var department = await _departmentRepository.GetById(user.Employee_DepartmentId ?? 0);

            var systemConfig = await _systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig == null)
            {
                systemConfig = new SystemConfiguration();
            }

            string tenantLogo = _configuration["WebAPIUrl"] + systemConfig.Logo;
            string digitoolLogo = _configuration["WebAPIUrl"] + "images/digitool.png";

            /* Content */
            string contentString = string.Empty;
            string contentPath = _hostingEnvironment.WebRootPath + "/expertisePDFTemplates/expertiseContent.txt";

            if (System.IO.File.Exists(contentPath))
            {
                contentString = System.IO.File.ReadAllText(contentPath);
            }

            if (!string.IsNullOrEmpty(contentString))
            {
                var expertise = await _dBRepository.GetMultiple(x => x.UserId == id);

                //var expandedExpertise = new List<Expertise>();
                //foreach (var item in expertise)
                //{
                //    for (int i = 0; i < 50; i++)
                //    {
                //        expandedExpertise.Add(item);
                //    }
                //}
                //expertise = expandedExpertise.ToList();

                var groupedExpertise = expertise.GroupBy(x => x.ExpertiseType);
                var allExpertiseTypes = await _expertiseTypeRepository.GetAll();
                var allExpertiseSubtypes = await _expertiseSubtypeRepository.GetAll();

                var expertiseString = string.Empty;
                expertiseString += "<table class='competency-table'><tbody>";
                foreach (var group in groupedExpertise)
                {
                    var firstItem = group.FirstOrDefault();
                    var firstType = allExpertiseTypes.FirstOrDefault(x => x.Id == (firstItem.ExpertiseType ?? 0));

                    expertiseString += "<tr>";
                    expertiseString += "<td colspan='4' class='expertise-type'>" + firstType.Name + "</td>";
                    expertiseString += "</tr>";

                    foreach (var item in group.ToList())
                    {
                        var subtype = allExpertiseSubtypes.FirstOrDefault(x => x.Id == (item.SubtypeId ?? 0));

                        var title = item.Title;
                        if (subtype != null)
                        {
                            title = subtype.Name;
                        }
                        if (!string.IsNullOrEmpty(item.CertificateNumber))
                        {
                            title += " (" + item.CertificateNumber.Trim() + ")";
                        }

                        expertiseString += "<tr>";
                        expertiseString += "<td width='40%' class='expertise-td'>- " + title + "</td>";
                        expertiseString += "<td width='15%' class='expertise-td'>" + (item.Achieved != null ? item.Achieved.Value.ToString("dd.MM.yyyy") : "") + "</td>";
                        expertiseString += "<td width='30%' class='expertise-td'>" + item.IssuedBy + "</td>";
                        expertiseString += "<td width='15%' class='expertise-td'>" + (item.Expires != null ? item.Expires.Value.ToString("dd.MM.yyyy") : "") + "</td>";
                        expertiseString += "</tr>";
                    }

                    expertiseString += "<tr>";
                    expertiseString += "<td colspan='4' class='expertise-type'>&nbsp;</td>";
                    expertiseString += "</tr>";
                }
                expertiseString += "</tbody></table>";

                contentString = contentString.Replace("{{user_name}}", user.Name);
                contentString = contentString.Replace("{{user_birthdate}}", user.Date_Of_Birth != null ? user.Date_Of_Birth.Value.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) : "");

                string departmentName = string.Empty;
                if (department != null)
                {
                    departmentName = department.Name;
                }
                contentString = contentString.Replace("{{user_department}}", departmentName);

                string userImage = string.Empty;
                if (!string.IsNullOrEmpty(user.ImageUrl))
                {
                    string userImageUrl = _configuration["WebAPIUrl"] + user.ImageUrl;
                    userImage = "<img class='employee-picture' src='" + userImageUrl + "' />";
                }
                contentString = contentString.Replace("{{user_image}}", userImage);

                contentString = contentString.Replace("{{expertise_data}}", expertiseString);
            }

            /* Header */
            var headerTemplatepath = _hostingEnvironment.WebRootPath + "/expertisePDFTemplates/expertiseHeader.txt";
            string headerString = string.Empty;
            if (System.IO.File.Exists(headerTemplatepath))
            {
                headerString = System.IO.File.ReadAllText(headerTemplatepath);
            }

            if (!string.IsNullOrEmpty(headerString))
            {
                headerString = headerString.Replace("{{tenant_logo}}", tenantLogo);
                headerString = headerString.Replace("{{digitool_logo}}", digitoolLogo);
            }

            /* Footer */
            var footerTemplatepath = _hostingEnvironment.WebRootPath + "/expertisePDFTemplates/expertiseFooter.txt";
            string footerString = string.Empty;
            if (System.IO.File.Exists(footerTemplatepath))
            {
                footerString = System.IO.File.ReadAllText(footerTemplatepath);
            }

            if (!string.IsNullOrEmpty(footerString))
            {
                footerString = footerString.Replace("{{generated_date}}", DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss"));
            }

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string fileNameWrapper = "Expertise_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss");
            string filePath = tempDir + fileNameWrapper + ".pdf";

            var pdfSetting = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Expertise Report",
                Content = contentString,
                OutputPath = filePath,
                PageFooterHtml = footerString,
                PageHeaderHtml = headerString,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            PdfConvert.Convert(pdfSetting);

            return filePath;
        }
    }
}
