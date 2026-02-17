using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentReportsController : ControllerBase
    {
        private readonly IDBRepository<DocumentReport> _commonManipulations;
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;

        public DocumentReportsController(IDBRepository<DocumentReport> commonManipulations,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _configuration = configuration;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<DocumentReport>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DocumentReport>> Get(int id)
        {
            var obj = await _commonManipulations.GetById(id);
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
        [Route("get_by_module/{module}")]
        public async Task<IEnumerable<DocumentReport>> GetByModule(int module)
        {
            var documentReports = await _commonManipulations.GetAll();

            documentReports = documentReports.Where(x => string.IsNullOrEmpty(x.OnlyForModules)
                                                            || (JsonConvert.DeserializeObject<List<int>>(x.OnlyForModules)).Count == 0
                                                            || (JsonConvert.DeserializeObject<List<int>>(x.OnlyForModules)).Any(x => module == x));

            return documentReports;

        }

        [HttpPost]
        public async Task<ActionResult<DocumentReport>> Post(DocumentReport obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<DocumentReport> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<DocumentReport>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("generate_report/{id}")]
        public async Task<ActionResult<string>> GenerateReport(
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] ISharePointGraphServices sharePointGraphServices,
            [FromServices] IDBRepository<FirstPageTemplate> firstPageTemplateRepo,
            int id, bool uploadtodms, string sharepoint_id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                if (!string.IsNullOrEmpty(obj.Documents))
                {
                    var documents = JsonConvert.DeserializeObject<List<DocumentReportDocuments>>(obj.Documents);
                    
                    string filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), Guid.NewGuid().ToString());
                    if (!Directory.Exists(filePath)) Directory.CreateDirectory(filePath);

                    if (documents.Any())
                    {
                        for (int i = 0; i < documents.Count; i++)
                        {
                            var filePrefix = GenerateFilePrefix(i);
                            await sharePointGraphServices.DownloadFile(documents[i].id, filePath, filePrefix);
                        }
                    }

                    if (!filePath.EndsWith("\\")) filePath += "\\";

                    // merge two pdfs
                    string pdfPath = Path.Combine(filePath, $"{obj.Title}_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.pdf");

                   /* if (!string.IsNullOrEmpty(obj.FirstPageContent))
                    {
                        pdfPath = generatePdfReport(pdfPath, obj.FirstPageContent, false);
                    }*/

                    if (obj.FirstPageTemplateId != null && obj.FirstPageTemplateId > 0)
                    {
                        var firstPageTemplate = await firstPageTemplateRepo.GetById(obj.FirstPageTemplateId ?? 0);
                        if (firstPageTemplate != null && !string.IsNullOrEmpty(firstPageTemplate.HtmlContent))
                        {
                            pdfPath = generatePdfReport(pdfPath, firstPageTemplate.HtmlContent, false);
                        }
                    }

                    pdfPath = pdfMergerServices.MergeDocuments(filePath, Path.GetFileName(pdfPath), _authServices.GetDomain());

                    if (System.IO.File.Exists(pdfPath))
                    {
                        if (uploadtodms && !string.IsNullOrEmpty(sharepoint_id))
                        {
                            await sharePointGraphServices.UploadFile(sharepoint_id, new List<string>() { pdfPath }, new Dictionary<string, object>());
                        }

                        return Path.GetFileName(pdfPath);
                    }
                    else
                    {
                        throw new Exception("No Pdf File found, something went wrong!");
                    }
                }
                return null;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("generate_quick_report")]
        public async Task<ActionResult<string>> GenerateQuickReport(
            [FromServices] IModuleFolderServices moduleFolderServices,
            [FromServices] IPdfMergerServices pdfMergerServices,
            [FromServices] ISharePointGraphServices sharePointGraphServices,
            [FromServices] IAzureStorageServices azureStorageServices,
            [FromServices] IDBRepository<FirstPageTemplate> firstPageTemplateRepo,
            [FromBody] DocumentQuickReportRequestModel model)
        {
            int dmsType = await moduleFolderServices.GetDMSType();
            string filePath = Path.Combine(CommonHelper.GetTempFolderPath(_authServices.GetDomain()), Guid.NewGuid().ToString());
            var documentNames = new List<string>();
            if (model.Documents.Any())
            {
                documentNames = model.Documents.Select(x => x.name).Where(x => !string.IsNullOrEmpty(x)).ToList();
                for (int i = 0; i < model.Documents.Count; i++)
                {
                    try
                    {
                        var fileRef = model.Documents[i].id;
                        var filePrefix = GenerateFilePrefix(i);
                        if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                        {
                            await sharePointGraphServices.DownloadFile(fileRef, filePath, filePrefix);
                        }
                        else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                        {
                            var fileFullPath = fileRef;
                            var fileName = Path.GetFileName(fileFullPath);
                            var fileDirectory = fileFullPath.Replace(fileName, "");

                            await azureStorageServices.DownloadFile(fileDirectory, fileName, filePath, filePrefix);
                        }
                    }
                    catch
                    {
                        // document might deleted from dms
                    }
                }
            }
            // merge two pdfs
            string pdfPath = Path.Combine(filePath, $"{model.Title}.pdf");

            if (model.FirstPageTemplateId != null && model.FirstPageTemplateId > 0)
            {
                var firstPageTemplate = await firstPageTemplateRepo.GetById(model.FirstPageTemplateId ?? 0);
                if (!string.IsNullOrEmpty(firstPageTemplate.TemplateRef))
                {
                    firstPageTemplate.HtmlContent = await moduleFolderServices.ReplacePlaceholdersByCustomScript(firstPageTemplate.TemplateRef, model.Module ?? 0, model.RecordId ?? 0, firstPageTemplate.HtmlContent);
                }

                if (firstPageTemplate != null && !string.IsNullOrEmpty(firstPageTemplate.HtmlContent))
                {
                    var firstPageContent = @"<html>
                                                    <head>
                                                        <meta content='text/html; charset=utf-8' http-equiv='Content-Type'/>
                                                    </head>
                                                    <body>" + firstPageTemplate.HtmlContent +
                                                    @"</body>
                                                </html>";

                    var documentNamesHtmlContent = string.Empty;
                    if (documentNames != null && documentNames.Any())
                    {
                        documentNamesHtmlContent = string.Join("<br>", documentNames);

                        firstPageContent = firstPageContent.Replace("{DocumentNames}", documentNamesHtmlContent);
                    }

                    pdfPath = generatePdfReport(pdfPath, firstPageContent, false);
                }
            }

            if (!filePath.EndsWith("\\")) filePath += "\\";

            pdfPath = pdfMergerServices.MergeDocuments(filePath, Path.GetFileName(pdfPath), _authServices.GetDomain());

            if (System.IO.File.Exists(pdfPath))
            {
                if (model.UploadToDms)
                {
                    if (dmsType == Constants.DMS_TYPE_SHAREPOINT)
                    {
                        if (!string.IsNullOrEmpty(model.SharepointId))
                        {
                            await sharePointGraphServices.UploadFile(model.SharepointId, new List<string>() { pdfPath }, new Dictionary<string, object>());
                        }
                    }
                    else if (dmsType == Constants.DMS_TYPE_AZURE_SHARE)
                    {
                        if (!string.IsNullOrEmpty(model.AzurePath))
                        {
                            await azureStorageServices.UploadFile(model.AzurePath, pdfPath, new Dictionary<string, string>());
                        }
                    }
                }

                return Path.GetFileName(pdfPath);
            }
            else
            {
                throw new Exception("No Pdf File found, something went wrong!");
            }
        }

        private string generatePdfReport(string filePath, string htmlContent, bool islandscape)
        {
            var pdfSetting = new PdfConversionSettings
            {
                Title = $"{_configuration["SystemName"]} Rapport",
                Content = htmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (islandscape)
            {
                pdfSetting.Orientation = PdfPageOrientation.Landscape;
            }
            PdfConvert.Convert(pdfSetting);

            return filePath;
        }

        public static string GenerateFilePrefix(int index)
        {
            if (index < 26)
            {
                return ((char)('A' + index)).ToString();
            }

            return GenerateFilePrefix(index / 26 - 1) + GenerateFilePrefix(index % 26);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }
    }
}
