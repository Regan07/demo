using AutoMapper;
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
    public class InspectionHistoriesController : ControllerBase
    {
        private readonly IDBRepository<InspectionHistory> _inspectionHistoriesRepository;
        private readonly IDBRepository<User> _usersRepository;
        private readonly IDBRepository<Inspection> _inspectionRepository;
        private readonly IMapper _mapper;
        private readonly IAuthServices _authServices;
        public InspectionHistoriesController(IDBRepository<InspectionHistory> inspectionHistoriesRepository,
            IDBRepository<User> usersRepository,
            IDBRepository<Inspection> inspectionRepository,
            IMapper mapper,
            IAuthServices authServices)
        {
            _inspectionHistoriesRepository = inspectionHistoriesRepository;
            _usersRepository = usersRepository;
            _inspectionRepository = inspectionRepository;
            _mapper = mapper;
            _authServices = authServices;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<InspectionHistory> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("add_to_history/{inspection_id}")]
        public async Task<ActionResult<bool>> AddDownloadLog(
            [FromServices] IInspectionServices inspectionServices,
            [FromServices] ISyncForIntegrations syncForIntegrationService,
            int inspection_id, string pdf_file_name, InspectionHistoryStatusModel inspectionHistoryStatusModel)
        {
            var inspectionObj = await _inspectionRepository.GetById(inspection_id);
            if (inspectionObj != null)
            {
                InspectionHistory inspectionHistory = new InspectionHistory();
                inspectionHistory.Inspection_Id = inspectionObj.Id;
                inspectionHistory.WorkTypeId = inspectionObj.WorkTypeId;
                inspectionHistory.FileName= Path.GetFileNameWithoutExtension(pdf_file_name);
                inspectionHistory.Type = Constants.INSPECTION_HISTORY_TYPE_ARCHIVE;
                inspectionHistory.CreatedBy = _authServices.GetUserId();
                inspectionHistory.CreatedAt = DateTime.Now;
                inspectionHistory.Subject = String.Empty;
                if (inspectionHistoryStatusModel != null)
                {
                    inspectionHistory.StatusFrom = inspectionHistoryStatusModel.StatusFrom;
                    inspectionHistory.StatusTo = inspectionHistoryStatusModel.StatusTo;
                }

                //upload the invoice pdf to sharepoint 
                var docUploadResult = await inspectionServices.UploadInspectionHistoryPdfToDMS(inspectionObj, pdf_file_name);
                if (docUploadResult != null)
                {
                    if (!string.IsNullOrEmpty(docUploadResult.SharePointId))
                    {
                        inspectionHistory.SharePointId = docUploadResult.SharePointId;
                    }
                    else if (!string.IsNullOrEmpty(docUploadResult.AzurePath))
                    {
                        inspectionHistory.AzurePath = docUploadResult.AzurePath;
                    }
                }
                inspectionHistory = await _inspectionHistoriesRepository.Add(inspectionHistory);

                //add action & action documents on DigiQuip
                var tenantDomain = _authServices.GetDomain(); 
                string tempDir = CommonHelper.GetTempFolderPath();
                string pdfPath = Path.Combine(tempDir, pdf_file_name);
                if(System.IO.File.Exists(pdfPath))
                {
                    await syncForIntegrationService.SyncInspectionToDigiQuip(inspectionHistory.Id, inspectionObj, pdfPath, tenantDomain);
                    await syncForIntegrationService.SyncInspectionToReginn(inspectionHistory.Id, inspectionObj, pdfPath, tenantDomain);
                }
            }
            return true;
        }

        [HttpGet]
        [Route("download_latest/{inspection_id}")]
        public async Task<ActionResult<string>> DownloadLatestInspectionHistory(
            [FromServices] IDocumentManagementServices documentManagementServices,
            int inspection_id)
        {
            try
            {
                var inspectionObj = await _inspectionRepository.GetById(inspection_id);
                if (inspectionObj == null)
                {
                    return String.Empty;
                }
                if (inspectionObj.isFinalized == false)
                {
                    return String.Empty;
                }
                // Get the latest inspection history for the given inspection ID
                var inspectionHistories = await _inspectionHistoriesRepository.GetMultipleWithProjection<DTO_InspectionSimplifiedModel>(x => x.Inspection_Id == inspection_id);

                var latestInspectionHistory = inspectionHistories.OrderByDescending(x => x.Id).FirstOrDefault();

                if (latestInspectionHistory == null)
                {
                    return String.Empty;
                }

                // Check if either SharePointId or AzurePath exists
                if (string.IsNullOrEmpty(latestInspectionHistory.SharePointId) && string.IsNullOrEmpty(latestInspectionHistory.AzurePath))
                {
                    return String.Empty;
                }

                // Get temp directory
                string tempDir = CommonHelper.GetTempFolderPath();

                // Download the file using DocumentManagementServices
                string downloadedFilePath = await documentManagementServices.DownloadFile(latestInspectionHistory.SharePointId, latestInspectionHistory.AzurePath, tempDir);

                if (string.IsNullOrEmpty(downloadedFilePath) || !System.IO.File.Exists(downloadedFilePath))
                {
                    return String.Empty;
                }

                // Return just the filename
                return Ok(Path.GetFileName(downloadedFilePath));
            }
            catch (Exception ex)
            {
                return String.Empty;
            }
        }
    }
}