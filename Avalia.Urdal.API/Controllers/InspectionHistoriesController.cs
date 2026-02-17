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
            [FromBody] InspectionHistoryStatusModel inspectionHistoryStatusModel,
            int inspection_id, string pdf_file_name)
        {
            if (inspectionHistoryStatusModel == null)
            {
                throw new Exception("InspectionHistoryStatusModel is null");
            }

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string pdfPath = Path.Combine(tempDir, pdf_file_name);

            inspectionHistoryStatusModel.InspectionId = inspection_id;

            await inspectionServices.CreateInspectionHistory(inspectionHistoryStatusModel, pdfPath);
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
                string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());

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