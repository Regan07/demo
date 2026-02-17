using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using System.IO;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using System.Collections.Generic;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class VismaSignConfigurationController : ControllerBase
    {
        private readonly IDBRepository<VismaSignConfiguration> _commonManipulations;
        public VismaSignConfigurationController(IDBRepository<VismaSignConfiguration> commonManipulations)
        {
            _commonManipulations = commonManipulations;
        }

        [HttpGet]
        public async Task<VismaSignConfigurationViewModel> Get([FromServices] IVismaSignServices vismaSignServices)
        {
            var result = new VismaSignConfigurationViewModel();
            result.Configuration = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (result.Configuration == null) result.Configuration = new VismaSignConfiguration();

            if (!string.IsNullOrEmpty(result.Configuration.BusinessId))
            {
                result.Organization = await vismaSignServices.GetOrganization(result.Configuration);

                if (result.Organization != null)
                {
                    result.Configuration.OrganizationId = result.Organization.uuid;
                    result.Configuration = await _commonManipulations.Update(result.Configuration);
                }
            }

            return result;
        }


        [HttpPost]
        public async Task<ActionResult<VismaSignConfiguration>> Post(VismaSignConfiguration obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Id != 0);
            if (existingObj == null)
            {
                existingObj = await _commonManipulations.Add(obj);
            }
            else
            {
                obj.Id = existingObj.Id;
                existingObj = await _commonManipulations.Update(obj);
            }

            return existingObj;
        }

        [HttpGet]
        [Route("request_access_to_organization")]
        public async Task<ActionResult<bool>> RequestOrganizationAccess([FromServices] IVismaSignServices vismaSignServices)
        {
            var configuration = await _commonManipulations.GetSingle(x => x.Id != 0);

            if (configuration != null && !string.IsNullOrEmpty(configuration.BusinessId))
            {
                await vismaSignServices.RequestAccessToOrganization(configuration);
            }
            return true;
        }

        [HttpGet]
        [Route("get_file_signature_info")]
        public async Task<ActionResult<VismaSignDocumentViewModel>> Get(
            [FromServices] IVismaSignServices vismaSignServices,
            [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
            string filePath)
        {
            
            if (!string.IsNullOrEmpty(filePath))
            {
                var signExists = await vismaSignTrackRepo.GetSingle(x => x.FilePath == filePath
                                                                        || x.SharePointId == filePath
                                                                        || x.AzureSharePath == filePath);
                if (signExists != null)
                {
                    var documentObj = await vismaSignServices.DocumentGet(signExists.DocumentId);

                    if (documentObj != null)
                    {
                        documentObj.DocumentUpdatedOnDms = signExists.DocumentUpdatedOnDms;

                        return documentObj;
                    }
                }
            }
            return null;
        }

        [HttpGet]
        [Route("replace_source_file_with_signed_pdf/{document_id}")]
        public async Task<ActionResult> ReplaceSourceFileWithSignedPdf(
           [FromServices] IVismaSignRecurringJobServices vismaSignRecurringJobServices,
           [FromServices] IAuthServices authServices,
           [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
           string document_id)
        {

            if (!string.IsNullOrEmpty(document_id))
            {
                var signExists = await vismaSignTrackRepo.GetSingle(x => x.DocumentId == document_id);
                if (signExists != null && signExists.DocumentUpdatedOnDms == null)
                {
                    var dbName = authServices.GetDbName();
                    await vismaSignRecurringJobServices.UploadSignedDocumentsToDMS(new List<VismaSignTrack>() { signExists }, null, dbName);

                    return Ok();
                }
            }

            return null;
        }

        [HttpGet]
        [Route("download_signed_pdf/{document_id}")]
        public async Task<ActionResult<string>> DownloadSignedPdf(
            [FromServices] IVismaSignServices vismaSignServices,
            [FromServices] IAuthServices authServices,
            [FromServices] IDBRepository<VismaSignTrack> vismaSignTrackRepo,
            string document_id)
        {
            var signExists = await vismaSignTrackRepo.GetSingle(x => x.DocumentId == document_id);
            if (signExists != null)
            {
                var pdfPath = await vismaSignServices.DownloadDocument(signExists.DocumentId, authServices.GetDomain());
                return Path.GetFileName(pdfPath);
            }
            else
            {
                return NotFound();
            }
        }

    }
}
