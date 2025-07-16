using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using Spire.Pdf;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using NuGet.Packaging.Signing;
using Spire.Pdf.Graphics;
using Microsoft.SqlServer.Management.HadrModel;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CheckListsController : ControllerBase
    {
        private readonly IChecklistApiConfiguration _checklistApiConfiguration;
        private readonly IDBRepository<CheckList> _dBRepository;


        //
        private readonly IDBRepository<CustomerChecklist> _customerChecklistRepository;
        private readonly IDBRepository<OrderChecklist> _orderChecklistRepository;
        private readonly IDBRepository<EquipmentChecklist> _equipmentChecklistRepository;
        private readonly IDBRepository<OfferChecklist> _offerChecklistRepository;
        private readonly IDBRepository<HseChecklist> _hseChecklistRepository;
        private readonly IDBRepository<InspectionChecklist> _inspectionChecklistRepository;
        private readonly IDBRepository<InternalEquipmentChecklist> _internalEquipmentChecklistRepository;
        private readonly IDBRepository<ProductionOrderChecklist> _productionOrderChecklistRepository;

        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IChecklistApiServices _checklistApiServices;
        private readonly IInspectionServices _inspectionServices;
        private readonly ISpireDocServices _spireDocServices;
        private readonly IModuleFolderServices _moduleFolderServices;
        private readonly IChecklistServices _checklistPdfMappingServices;

        private readonly IPdfMergerServices _pdfMergerServices;

        public CheckListsController(IDBRepository<CheckList> dBRepository,

            IDBRepository<CustomerChecklist> customerChecklistRepository,
            IDBRepository<OrderChecklist> orderChecklistRepository,
            IDBRepository<EquipmentChecklist> equipmentChecklistRepository,
            IDBRepository<OfferChecklist> offerChecklistRepository,
            IDBRepository<HseChecklist> hseChecklistRepository,
            IDBRepository<InspectionChecklist> inspectionChecklistRepository,
            IDBRepository<InternalEquipmentChecklist> internalEquipmentChecklistRepository,
            IDBRepository<ProductionOrderChecklist> productionOrderChecklistRepository,

            IChecklistApiConfiguration checklistApiConfiguration,
            IConfiguration configuration,
            IAuthServices authServices,
            IChecklistApiServices checklistApiServices,
            IInspectionServices inspectionServices,
            ISpireDocServices spireDocServices,
            IModuleFolderServices moduleFolderServices,
            IPdfMergerServices pdfMergerServices,
            IChecklistServices checklistPdfMappingServices)
        {
            _checklistApiConfiguration = checklistApiConfiguration;
            _dBRepository = dBRepository;

            _customerChecklistRepository = customerChecklistRepository;
            _orderChecklistRepository = orderChecklistRepository;
            _equipmentChecklistRepository = equipmentChecklistRepository;
            _offerChecklistRepository = offerChecklistRepository;
            _hseChecklistRepository = hseChecklistRepository;
            _inspectionChecklistRepository = inspectionChecklistRepository;
            _internalEquipmentChecklistRepository = internalEquipmentChecklistRepository;
            _productionOrderChecklistRepository = productionOrderChecklistRepository;

            _configuration = configuration;
            _authServices = authServices;
            _pdfMergerServices = pdfMergerServices;
            _moduleFolderServices = moduleFolderServices;
            _checklistPdfMappingServices = checklistPdfMappingServices;
            _inspectionServices = inspectionServices;
            _checklistApiServices = checklistApiServices;
            _spireDocServices = spireDocServices;
            _moduleFolderServices = moduleFolderServices;
            _checklistPdfMappingServices = checklistPdfMappingServices;
        }

        [HttpGet]
        public async Task<IEnumerable<CheckList>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChecklistTemplateViewModel>> Get(
            [FromServices] IDBRepository<SystemCertificate> systemCertificateRepository,
            int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var result = JsonConvert.DeserializeObject<ChecklistTemplateViewModel>(JsonConvert.SerializeObject(obj));
                if (obj.CertificateId != null && obj.CertificateId > 0)
                {
                    var systemCertificateObj = await systemCertificateRepository.GetById(obj.CertificateId ?? 0);
                    if (systemCertificateObj != null)
                    {
                        result.CertificateLogo = systemCertificateObj.CertificateLogo;
                    }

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
            [FromServices] IPDOData<CheckList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CheckList>> Post(CheckList obj)
        {
            obj.Created_By = _authServices.GetUserId();
            obj.Created_On = DateTime.Now;
            obj.Updated_By = obj.Created_By;
            obj.Updated_On = DateTime.Now;

            var defaultCheckpointValue = new MachineServiceCheckpointLabelModel() {
                label0 = "0",
                label1 = "1",
                label2 = "2",
                label3 = "3",
                explaination = "NA: Ikke relevant, 0: OK, 1: Feil rettes, ingen etterkontroll, 2: Feil rettes, krever etterkontroll,3: Anbefalt bruksforbud, krever etterkontroll, -: Ikke aktuell" 
            };
            obj.CheckPointLabels = JsonConvert.SerializeObject(defaultCheckpointValue);

            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CheckList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                var newObj = await _dBRepository.Update(obj, parameters);

                // try to remove following block if have time
                obj.Updated_By = _authServices.GetUserId();
                obj.Updated_On = DateTime.Now;

                newObj = await _dBRepository.Update(newObj);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ChecklistPaginationModel>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ChecklistTemplatePaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            start = paginationRequest.page;
            length = paginationRequest.rowsPerPage;

            DynamicParameters parameters = new DynamicParameters();
            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            parameters.Add("@search", searchTerm);

            if (length < 0) length = Int32.MaxValue;

            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);

            var moduleIds = string.Empty;
            if (paginationRequest.ModuleIds != null && paginationRequest.ModuleIds.Any())
            {
                moduleIds = JsonConvert.SerializeObject(paginationRequest.ModuleIds);
            }
            parameters.Add("@moduleIds", moduleIds);

            var status = string.Empty;
            if (paginationRequest.Status != null && paginationRequest.Status.Any())
            {
                status = JsonConvert.SerializeObject(paginationRequest.Status);
            }
            parameters.Add("@status", status);

            PaginationResponse<ChecklistPaginationModel> paginationResult = new PaginationResponse<ChecklistPaginationModel>();
            paginationResult.items = await dBProcedureRepository.PaginateChecklists(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpPost]
        [Route("module_checklists_paginate_filter")]
        public async Task<ActionResult<PaginationResponse<AllModuleChecklistPagiantionModel>>> ModuleChecklistsPaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ChecklistPaginationRequest paginationRequest)
        {
            var parameters = await ConstructPaginateParameters(paginationRequest);

            PaginationResponse<AllModuleChecklistPagiantionModel> paginationResult = new PaginationResponse<AllModuleChecklistPagiantionModel>();
            paginationResult.items = await dBProcedureRepository.PaginateModuleChecklists(parameters);
            paginationResult.total = paginationResult.items != null && paginationResult.items.Any() ? paginationResult.items.FirstOrDefault().Total : 0;
            return paginationResult;
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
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
        [Route("delete_pdf_template/{checklist_template_id}")]
        public async Task<ActionResult<bool>> RemoveTemplate(
             [FromServices] IAuthServices authServices,
             int checklist_template_id)
        {
            var checklistObj = await _dBRepository.GetById(checklist_template_id);
            if (checklistObj != null)
            {
                string pdfTemplatePath = checklistObj.PdfTemplatePath;

                checklistObj.PdfTemplatePath = null;
                checklistObj.TemplateOriginalName = string.Empty;
                await _dBRepository.Update(checklistObj);

                if (!string.IsNullOrEmpty(pdfTemplatePath))
                {
                    // delete the uploaded template
                    var domain = authServices.GetDomain();
                    string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                    var filePath = Path.Combine(templatePath, pdfTemplatePath);
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
            }

            return true;

        }


        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_pdf_template/{checklist_template_id}")]
        public async Task<ActionResult<string>> Upload(
             [FromServices] IAuthServices authServices,
             int checklist_template_id)
        {
            var checklistObj = await _dBRepository.GetById(checklist_template_id);
            if (checklistObj != null)
            {
                var files = Request.Form.Files;

                if (files != null && files.Any())
                {
                    var domain = authServices.GetDomain();
                    var file = files[0];
                    string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                    if (!Directory.Exists(templatePath))
                    {
                        Directory.CreateDirectory(templatePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        checklistObj.TemplateOriginalName = fileName;
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(templatePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }

                        //Load pdf file and check for it has form elements
                        PdfDocument doc = new PdfDocument();
                        doc.LoadFromFile(fullPath);
                        // if (doc.Form == null) throw new Exception("There is no form elements in template");


                        checklistObj.PdfTemplatePath = newFileName;
                        await _dBRepository.Update(checklistObj);
                    }
                }
                return checklistObj.PdfTemplatePath;
            }
            else
            {
                return NotFound();
            }

        }

        [HttpGet]
        [Route("download_pdf_template/{checklist_template_id}")]
        public async Task<ActionResult<string>> Download(
             [FromServices] IAuthServices authServices,
            int checklist_template_id)//file name
        {
            var checklistObj = await _dBRepository.GetById(checklist_template_id);
            if (checklistObj != null)
            {
                var domain = authServices.GetDomain();
                string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                if (!Directory.Exists(templatePath))
                {
                    Directory.CreateDirectory(templatePath);
                }

                var filePath = Path.Combine(templatePath, checklistObj.PdfTemplatePath);
                if (!System.IO.File.Exists(filePath))
                {
                    throw new Exception("File not exists!");
                }
                else
                {
                    string fileName = !string.IsNullOrEmpty(checklistObj.TemplateOriginalName) ? checklistObj.TemplateOriginalName : checklistObj.PdfTemplatePath;
                    string pathToCopy = Path.Combine(CommonHelper.GetTempFolderPath(), fileName);
                    if (System.IO.File.Exists(pathToCopy))
                    {
                        System.IO.File.Delete(pathToCopy);
                    }
                    System.IO.File.Copy(filePath, pathToCopy);
                    return Path.GetFileName(pathToCopy);
                }

            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("production_workflow_checklists/{statusId}")]
        public async Task<ActionResult<List<CheckList>>> GetWorkflowChecklistTemplatesAsync(int statusId,
            [FromServices] IDBRepository<WorkflowState> workflowStateRepo)
        {
            if (statusId != 0)
            {
                var alWorkflowStates = await workflowStateRepo.GetById(statusId);
                if (alWorkflowStates != null)
                {
                    var templateIds = new List<int>();
                    if (alWorkflowStates.Checklist_Template_Ids != null)
                    {
                        templateIds = JsonConvert.DeserializeObject<List<int>>(alWorkflowStates.Checklist_Template_Ids);
                    }
                    var allTemplates = await _dBRepository.GetMultiple(x => x.Status == Constants.CHECKLIST_STATUS_COMPLETED && templateIds.Contains(x.Id));
                    return allTemplates.ToList();
                }
                else return new List<CheckList>();
            }
            else return new List<CheckList>();
        }

        [HttpPost]
        [Route("bulk_generate_pdf_v2")]
        public async Task<ActionResult<string>> BulkGeneratePdfV2([FromBody] List<ChecklistPdfTemplateGeneratePdfModel> models)
        {
            var pdfFileNames = new List<string>();
            string checklistName = "checklist_export";

            foreach (var model in models)
            {
                var checklistInfo = await getChecklistInfo(model.ModuleName, model.ModuleChecklistId);
                if (checklistInfo != null && checklistInfo.Checklist_Template_Id > 0)
                {
                    if (models.Count == 1) checklistName = checklistInfo.ChecklistName;
                    //
                    var fileName = await generateChecklistPdf(model, model.ModuleChecklistId, checklistInfo.Module);
                    pdfFileNames.Add(fileName);
                }
            }

            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"checklist_{Guid.NewGuid()}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }

            foreach(var fileName in pdfFileNames)
            {
                System.IO.File.Copy(Path.Combine(CommonHelper.GetTempFolderPath(), fileName), Path.Combine(filesLocation, fileName));
            }


            // merge two pdfs
            var pdfPath = _pdfMergerServices.MergeDocuments(filesLocation, checklistName + ".pdf");
            if (System.IO.File.Exists(pdfPath))
            {
                var fileName = Path.GetFileName(pdfPath);
                return fileName;
            }
            else
            {
                throw new Exception("No Pdf File found, something went wrong!");
            }
        }

        [HttpPost]
        [Route("generate_pdf_v2/{id}")]
        public async Task<ActionResult<string>> GeneratePdfV2(
            [FromBody] ChecklistPdfTemplateGeneratePdfModel model,
            int id, string module)
        {

            await generateChecklistPdf(model, id, module);
            return NotFound();
        }

        private async Task<string> generateChecklistPdf (ChecklistPdfTemplateGeneratePdfModel model, int id, string module) 
        {
            var checklistInfo = await getChecklistInfo(module, id);
            if (checklistInfo != null && checklistInfo.Checklist_Template_Id > 0)
            {
                var domain = _authServices.GetDomain();
                var checklistObj = await _dBRepository.GetById(checklistInfo.Checklist_Template_Id);
                if (checklistObj != null)
                {
                    string fileName = string.Empty;
                    if (!string.IsNullOrEmpty(checklistObj.PdfTemplatePath))
                    {
                        // method 1
                        fileName = await generatePdfFromPdfTemplate(model, checklistInfo, checklistObj.PdfTemplatePath, domain);
                    }
                    else if (checklistObj.IsMachineServiceChecklist == true || checklistObj.IsBlikraComponent == true)
                    {
                        // method 2 & method 3
                        string tempPdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), Path.GetFileName(GeneratePdfReport(model.HtmlContentModel)));
                        if (System.IO.File.Exists(tempPdfPath))
                        {
                            fileName = Path.GetFileName(tempPdfPath);
                        }
                        else
                        {
                            throw new Exception("No Pdf File found, something went wrong!");
                        }
                    }
                    else
                    {
                        // checklist api call
                        var pdfFileName = await _checklistApiServices.GenerateChecklistPdf(checklistInfo.FormId, checklistInfo.ChecklistId, model.ChecklistAPI_HtmlContentModel);
                        string tempPdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), pdfFileName);

                        await _checklistApiServices.DownloadFile(pdfFileName, tempPdfPath);

                        if (System.IO.File.Exists(tempPdfPath))
                        {
                            fileName = Path.GetFileName(tempPdfPath);
                        }
                        else
                        {
                            throw new Exception("No Pdf File found, something went wrong!");
                        }

                    }

                    if (model.IsPdfForPrint)
                    {
                        var cheklistPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}ChecklistPreview/{domain}/";

                        // Delete 2 days before created files
                        CommonHelper.DeleteTempFiles(cheklistPdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

                        if (!Directory.Exists(cheklistPdfpreviewFilePath))
                        {
                            Directory.CreateDirectory(cheklistPdfpreviewFilePath);
                        }
                        cheklistPdfpreviewFilePath = cheklistPdfpreviewFilePath + fileName;

                        if (System.IO.File.Exists(cheklistPdfpreviewFilePath))
                        {
                            System.IO.File.Delete(cheklistPdfpreviewFilePath);
                        }

                        var pdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), fileName);

                        System.IO.File.Copy(pdfPath, cheklistPdfpreviewFilePath, true);
                        var pdfFileName = Path.GetFileName(cheklistPdfpreviewFilePath);
                        fileName = "ChecklistPreview/" + domain + "/" + pdfFileName;
                    }

                    return fileName;
                }
            }

            return string.Empty;
        }


        private async Task<string> generatePdfFromPdfTemplate(ChecklistPdfTemplateGeneratePdfModel model, ChecklistModuleInfo checklistInfo, string pdfTemplatePath, string domain)
        {
            var tempPath = CommonHelper.GetTempFolderPath();
            string filesLocation = tempPath + $"checklist_{Guid.NewGuid()}/";
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }

            try
            {
                await getChecklistDocumentsPdf(model.ChecklistApi_ChecklistId, filesLocation);
            }
            catch
            {
                // will add handling
            }

            // generate field mapped pdf
            // var domain = authServices.GetDomain();
            string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
            if (!Directory.Exists(templatePath))
            {
                Directory.CreateDirectory(templatePath);
            }
            var filePath = Path.Combine(templatePath, pdfTemplatePath);
            if (!System.IO.File.Exists(filePath))
            {
                throw new Exception("File not exists!");
            }

            string destMappedPdfPath = Path.Combine(filesLocation, checklistInfo.ChecklistName.Trim() + ".pdf");

            if (checklistInfo.ModuleId > 0)
            {
                var moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(checklistInfo.ModuleId, checklistInfo.RecordId, new Dictionary<string, string>());
                foreach (var item in moduleFieldValues)
                {

                    var field = new ChecklistPdfTemplateFieldDataSet();
                    field.Type = getModuleFieldType(item.Key, checklistInfo.ModuleId);
                    field.Name = "{" + item.Key + "}";
                    field.Value = item.Value;
                    model.Fields.Add(field);
                    // spireDocServices.ReplacePdfPlaceholdersWithValues(destMappedPdfPath, moduleFieldValues);
                }
            }
            destMappedPdfPath = await _checklistPdfMappingServices.MapChecklistToPdf(filePath, destMappedPdfPath, model.Fields);


            // merge two pdfs
            string pdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), checklistInfo.ChecklistName + ".pdf");
            pdfPath = _pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
            if (System.IO.File.Exists(pdfPath))
            {
                var fileName = Path.GetFileName(pdfPath);
                return fileName;
            }
            else
            {
                throw new Exception("No Pdf File found, something went wrong!");
            }
        }

        private async Task<ChecklistModuleInfo> getChecklistInfo(string module, int id)
        {
            int moduleId = 0;
            int recordId = 0;
            string checklistName = "checklist_export";
            string formId = string.Empty;
            string checklistId = string.Empty;
            int checklistTemplateId = 0;
            switch (module)
            {
                case "order":
                    {
                        var moduleChecklist = await _orderChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.ORDER;
                            recordId = moduleChecklist.Order_Id;
                        }
                    }
                    break;
                case "equipment":
                    {
                        var moduleChecklist = await _equipmentChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.EQUIPMENT;
                            recordId = moduleChecklist.Equipment_Id;
                        }
                    }
                    break;
                case "offer":
                    {
                        var moduleChecklist = await _offerChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.OFFER;
                            recordId = moduleChecklist.Offer_Id;
                        }
                    }
                    break;
                case "hse":
                    {
                        var moduleChecklist = await _hseChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.HSE;
                        }
                    }
                    break;
                case "productionorder":
                    {
                        var moduleChecklist = await _productionOrderChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id;
                            moduleId = (int)ModuleIdConstants.PRODUCTION_ORDER;
                        }
                    }
                    break;
                case "internalequipment":
                    {
                        var moduleChecklist = await _internalEquipmentChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.INTERNAL_EQUIPMENT;
                        }
                }
                    break;
                case "inspection":
                    {
                        var moduleChecklist = await _inspectionChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id;
                            recordId = moduleChecklist.Inspection_Id;
                            moduleId = (int)ModuleIdConstants.INSPECTION;
                        }
                    }
                    break;
                case "customer":
                    {
                        var moduleChecklist = await _customerChecklistRepository.GetById(id);
                        if (moduleChecklist != null)
                        {
                            checklistName = moduleChecklist.Name;
                            formId = moduleChecklist.Form_Id;
                            checklistId = moduleChecklist.Checklist_Id;
                            checklistTemplateId = moduleChecklist.Checklist_Template_Id ?? 0;
                            recordId = moduleChecklist.Customer_Id ?? 0;
                            moduleId = (int)ModuleIdConstants.CUSTOMER;
                        }
                    }
                    break;
            }
            checklistName = CommonHelper.getSafeName(checklistName);

            var result = new ChecklistModuleInfo()
            {
                Checklist_Template_Id = checklistTemplateId,
                ChecklistName = checklistName,
                Module = module,
                ModuleId = moduleId,
                RecordId = recordId,
                FormId = formId,
                ChecklistId = checklistId
            };

        return result;
    }

        [HttpPost]
        [Route("generate_pdf/{id}")]
        public async Task<ActionResult<string>> GeneratePdf(
            [FromBody] ChecklistPdfTemplateGeneratePdfModel model,
            int id,
            string module)
        {
            int checklistTemplateId = 0;
            string checklistName = "checklist_export";
            int moduleId = 0;
            int recordId = 0;
            switch (module)
            {
                case "order":
                    var orderObj = await _orderChecklistRepository.GetById(id);
                    if (orderObj != null)
                    {
                        checklistName = orderObj.Name;
                        checklistTemplateId = orderObj.Checklist_Template_Id ?? 0;
                        moduleId = (int)ModuleIdConstants.ORDER;
                        recordId = orderObj.Order_Id;
                    }
                    break;
                case "equipment":
                    var equipmentObj = await _equipmentChecklistRepository.GetById(id);
                    if (equipmentObj != null)
                    {
                        checklistName = equipmentObj.Name;
                        checklistTemplateId = equipmentObj.Checklist_Template_Id ?? 0;
                        moduleId = (int)ModuleIdConstants.EQUIPMENT;
                        recordId = equipmentObj.Equipment_Id;
                    }
                    break;
                case "offer":
                    var offerObj = await _offerChecklistRepository.GetById(id);
                    if (offerObj != null)
                    {
                        checklistName = offerObj.Name;
                        checklistTemplateId = offerObj.Checklist_Template_Id ?? 0;
                        moduleId = (int)ModuleIdConstants.OFFER;
                        recordId = offerObj.Offer_Id;
                    }
                    break;
                case "hse":
                    var hseObj = await _hseChecklistRepository.GetById(id);
                    if (hseObj != null)
                    {
                        checklistName = hseObj.Name;
                        checklistTemplateId = hseObj.Checklist_Template_Id ?? 0;
                        moduleId = (int)ModuleIdConstants.HSE;
                    }
                    break;
                case "productionorder":
                    var productionOrderObj = await _productionOrderChecklistRepository.GetById(id);
                    if (productionOrderObj != null)
                    {
                        checklistName = productionOrderObj.Name;
                        checklistTemplateId = productionOrderObj.Checklist_Template_Id;
                        moduleId = (int)ModuleIdConstants.PRODUCTION_ORDER;
                    }
                    break;
                case "internalequipment":
                    var internalEquipmentObj = await _internalEquipmentChecklistRepository.GetById(id);
                    if (internalEquipmentObj != null)
                    {
                        checklistName = internalEquipmentObj.Name;
                        checklistTemplateId = internalEquipmentObj.Checklist_Template_Id ?? 0;
                        moduleId = (int)ModuleIdConstants.INTERNAL_EQUIPMENT;
                    }
                    break;
                case "inspection":
                    var inspectionChecklistObj = await _inspectionChecklistRepository.GetById(id);
                    if (inspectionChecklistObj != null)
                    {
                        checklistName = inspectionChecklistObj.Name;
                        checklistTemplateId = inspectionChecklistObj.Checklist_Template_Id;
                        recordId = inspectionChecklistObj.Inspection_Id;
                        moduleId = (int)ModuleIdConstants.INSPECTION;
                    }
                    break;
            }
           
            checklistName = CommonHelper.getSafeName(checklistName);

            if (checklistTemplateId > 0)
            {
                var checklistObj = await _dBRepository.GetById(checklistTemplateId);
                if (checklistObj != null)
                {

                    if (!string.IsNullOrEmpty(checklistObj.PdfTemplatePath))
                    {

                        var tempPath = CommonHelper.GetTempFolderPath();
                        string filesLocation = tempPath + $"checklist_{Guid.NewGuid()}/";
                        if (!Directory.Exists(filesLocation))
                        {
                            Directory.CreateDirectory(filesLocation);
                        }

                        try
                        {
                            await getChecklistDocumentsPdf(model.ChecklistApi_ChecklistId, filesLocation);
                        }
                        catch
                        {
                            // will add handling
                        }

                        // generate field mapped pdf
                        var domain = _authServices.GetDomain();
                        string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                        if (!Directory.Exists(templatePath))
                        {
                            Directory.CreateDirectory(templatePath);
                        }
                        var filePath = Path.Combine(templatePath, checklistObj.PdfTemplatePath);
                        if (!System.IO.File.Exists(filePath))
                        {
                            throw new Exception("File not exists!");
                        }

                        string destMappedPdfPath = Path.Combine(filesLocation, checklistName.Trim() + ".pdf");

                        if (moduleId > 0)
                        {
                            var moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(moduleId, recordId, new Dictionary<string, string>());
                            foreach (var item in moduleFieldValues)
                            {

                                var field = new ChecklistPdfTemplateFieldDataSet();
                                field.Type = getModuleFieldType(item.Key, moduleId);
                                field.Name = "{" + item.Key + "}";
                                field.Value = item.Value;
                                model.Fields.Add(field);
                                // spireDocServices.ReplacePdfPlaceholdersWithValues(destMappedPdfPath, moduleFieldValues);
                            }
                        }
                        destMappedPdfPath = await _checklistPdfMappingServices.MapChecklistToPdf(filePath, destMappedPdfPath, model.Fields);


                        // merge two pdfs
                        string pdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), checklistName + ".pdf");
                        pdfPath = _pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));
                        if (System.IO.File.Exists(pdfPath))
                        {
                            var fileName = Path.GetFileName(pdfPath);
                            if (model.IsPdfForPrint)
                            {
                                var cheklistPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}ChecklistPreview/{domain}/";

                                // Delete 2 days before created files
                                CommonHelper.DeleteTempFiles(cheklistPdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

                                if (!Directory.Exists(cheklistPdfpreviewFilePath))
                                {
                                    Directory.CreateDirectory(cheklistPdfpreviewFilePath);
                                }
                                cheklistPdfpreviewFilePath = cheklistPdfpreviewFilePath + fileName;

                                if (System.IO.File.Exists(cheklistPdfpreviewFilePath))
                                {
                                    System.IO.File.Delete(cheklistPdfpreviewFilePath);
                                }

                                System.IO.File.Copy(pdfPath, cheklistPdfpreviewFilePath, true);
                                var pdfFileName =  Path.GetFileName(cheklistPdfpreviewFilePath);
                                fileName = "ChecklistPreview/" + domain + "/" + pdfFileName;
                            }
                            return fileName;
                        }
                        else
                        {
                            throw new Exception("No Pdf File found, something went wrong!");
                        }
                    }
                }

            }

            return NotFound();
        }

        private int getModuleFieldType(string fieldName, int moduleId)
        {
            var fieldType = FieldTypes.TEXT;

            if (moduleId == (int)ModuleIdConstants.INSPECTION)
            {
                var signatureFieldNames = new List<string>() { nameof(Inspection.ResponsibleSignature), nameof(Inspection.CustomerSignature), nameof(Inspection.InspectorSignature) };

                if (!string.IsNullOrEmpty(fieldName) && signatureFieldNames.Any(x => x.ToLower() == fieldName.ToLower()))
                {
                    fieldType = FieldTypes.SIGNATURE;
                }
            }

            return fieldType;

        }

        [HttpDelete]
        [Route("delete_checklist_preview")]
        public ActionResult<bool> DeleteChecklistPreview(string filename,
           [FromServices] IAuthServices authServices)
        {
            if (!string.IsNullOrEmpty(filename)) filename = HttpUtility.UrlDecode(filename);
            var checklistPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}{filename}";
            if (System.IO.File.Exists(checklistPdfpreviewFilePath))
            {
                System.IO.File.Delete(checklistPdfpreviewFilePath);
            }
            return true;
        }
        private async Task getChecklistDocumentsPdf(string checklistId, string filesLocation)
        {
            string filePath = Path.Combine(filesLocation, Path.GetFileName("Attachments.pdf"));
            if (System.IO.File.Exists(filePath))
            {
                System.IO.File.Delete(filePath);
            }
            string url = $"{_checklistApiConfiguration.Url}api/checklists/get_checklist_documents_as_pdf/{checklistId}";

            using (var httpClient = new HttpClient())
            {
                httpClient.DefaultRequestHeaders.Add("X-AccessToken", await _checklistApiServices.GetChecklistApiAccessToken());
                HttpResponseMessage response = await httpClient.GetAsync(url);
                if (response.IsSuccessStatusCode && response.StatusCode != System.Net.HttpStatusCode.NoContent)
                {
                    byte[] bytes = await response.Content.ReadAsByteArrayAsync();
                    await System.IO.File.WriteAllBytesAsync(filePath, bytes);
                    System.IO.Path.GetFileName(filePath);
                }
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null)
            {
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        // Machine service checklist pdf report
        [HttpPost]
        [Route("generate_pdf_for_machine_service_checklist")]
        public ActionResult<string> GeneratePdf(HtmlContentModel htmlContent, [FromServices] IAuthServices authServices)
        {
            var domain = authServices.GetDomain();
            string pdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), Path.GetFileName(GeneratePdfReport(htmlContent)));
            if (System.IO.File.Exists(pdfPath))
            {
                var fileName = Path.GetFileName(pdfPath);
                if (htmlContent.IsPdfForPrint)
                {
                    var cheklistPdfpreviewFilePath = $"{_configuration["FilesStorageLocation"]}ChecklistPreview/{domain}/";

                    // Delete 2 days before created files
                    CommonHelper.DeleteTempFiles(cheklistPdfpreviewFilePath, DateTime.Now.AddDays(-2), null);

                    if (!Directory.Exists(cheklistPdfpreviewFilePath))
                    {
                        Directory.CreateDirectory(cheklistPdfpreviewFilePath);
                    }
                    cheklistPdfpreviewFilePath = cheklistPdfpreviewFilePath + fileName;

                    if (System.IO.File.Exists(cheklistPdfpreviewFilePath))
                    {
                        System.IO.File.Delete(cheklistPdfpreviewFilePath);
                    }

                    System.IO.File.Copy(pdfPath, cheklistPdfpreviewFilePath, true);
                    var pdfFileName = Path.GetFileName(cheklistPdfpreviewFilePath);
                    fileName = "ChecklistPreview/" + domain + "/" + pdfFileName;
                }
                return fileName;
            }
            else
            {
                throw new Exception("No Pdf File found, something went wrong!");
            }
            
        }

        // Machine service checklist pdf report
        [HttpPost]
        [Route("generate_pdf_for_multiple_machine_service_checklist")] // Machine servicechecklist Pdf for multiple checklists
        public async Task<ActionResult<string>> GeneratePdfForMultiple(MachineServiceMultipleChecklist pdfGenerateModel,
            [FromServices] IPdfMergerServices pdfMergerServices)
        {
            var result = await GeneratePdfForMultipleHtmlContents(pdfGenerateModel, pdfMergerServices);
            return Path.GetFileName(result);
        }

        private async Task<string> GeneratePdfForMultipleHtmlContents(MachineServiceMultipleChecklist pdfGenerateModel, IPdfMergerServices pdfMergerServices)
        {
            var fileName = string.Empty;
            if (pdfGenerateModel != null)
            {
                var domain = _authServices.GetDomain();
                if (pdfGenerateModel.HtmlContents != null && pdfGenerateModel.HtmlContents.Any())
                {
                    var tempPath = CommonHelper.GetTempFolderPath();
                    string filesLocation = tempPath + $"machine_checklist_{Guid.NewGuid()}/";
                    if (!Directory.Exists(filesLocation))
                    {
                        Directory.CreateDirectory(filesLocation);
                    }

                    foreach (var htmlContent in pdfGenerateModel.HtmlContents)
                    {
                        //if (!string.IsNullOrEmpty(htmlContent.PdfTemplatePath))
                        //{
                        //    await getTemplatePDFWithData(filesLocation, htmlContent);
                        //}
                        if (!string.IsNullOrEmpty(htmlContent.PdfTemplatePath))
                        {
                            var checklistModuleInfo = await getChecklistInfo(htmlContent.ModuleName, htmlContent.ModuleChecklistId);

                            // generate field mapped pdf
                            // var domain = authServices.GetDomain();
                            string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
                            if (!Directory.Exists(templatePath))
                            {
                                Directory.CreateDirectory(templatePath);
                            }

                            var filePath = Path.Combine(templatePath, htmlContent.PdfTemplatePath);
                            if (System.IO.File.Exists(filePath))
                            {
                                string destMappedPdfPath = Path.Combine(filesLocation, checklistModuleInfo.ChecklistName + ".pdf");

                                if (htmlContent.ModuleId > 0)
                                {
                                    var moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(checklistModuleInfo.ModuleId, checklistModuleInfo.RecordId, new Dictionary<string, string>());
                                    foreach (var item in moduleFieldValues)
                                    {

                                        var field = new ChecklistPdfTemplateFieldDataSet();
                                        field.Type = getModuleFieldType(item.Key, htmlContent.ModuleId);
                                        field.Name = "{" + item.Key + "}";
                                        field.Value = item.Value;
                                        htmlContent.Fields.Add(field);
                                        // spireDocServices.ReplacePdfPlaceholdersWithValues(destMappedPdfPath, moduleFieldValues);
                                    }
                                }

                                destMappedPdfPath = await _checklistPdfMappingServices.MapChecklistToPdf(filePath, destMappedPdfPath, htmlContent.Fields);
                            }
                        }
                        else
                        {
                            ConvertHtmlContentToPDF(htmlContent, filesLocation);
                        }
                    }
                    var checklistName = CommonHelper.getSafeName(pdfGenerateModel.FileName);
                    if (string.IsNullOrEmpty(checklistName)) 
                    {
                        checklistName = "Inspection checklists report";
                    }
                    checklistName = $"{checklistName}_{DateTime.Now.ToString("dd.MM.yyyy.HH.mm")}.pdf";

                    string pdfPath = Path.Combine(CommonHelper.GetTempFolderPath(), checklistName);
                    pdfPath = pdfMergerServices.MergeDocuments(filesLocation, Path.GetFileName(pdfPath));

                    if (System.IO.File.Exists(pdfPath))
                    {
                        //convert to pdf/a
                        _spireDocServices.ConvertPdfToPdf_A(pdfPath);

                        fileName = Path.GetFileName(pdfPath);
                    }
                    else
                    {
                        throw new Exception("No Pdf File found, something went wrong!");
                    }
                }
            }
            return fileName;
        }

        private async Task getTemplatePDFWithData(string filesLocation, HtmlContent model)
        {
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }

            try
            {
                await getChecklistDocumentsPdf(model.ChecklistPDFTemplateModel.ChecklistApi_ChecklistId, filesLocation);
            }
            catch (Exception ex)
            {
                // will add handling
            }

            // generate field mapped pdf
            var domain = _authServices.GetDomain();
            string templatePath = Path.Combine(_configuration["FilesStorageLocation"], domain, Constants.CHECKLIST_PDF_TEMPALTE_LOCATION);
            if (!Directory.Exists(templatePath))
            {
                Directory.CreateDirectory(templatePath);
            }
            var filePath = Path.Combine(templatePath, model.PDF_Template);
            if (!System.IO.File.Exists(filePath))
            {
                throw new Exception("File not exists!");
            }

            string destMappedPdfPath = Path.Combine(filesLocation, "InspectionPDFTemplate.pdf");

            if (model.ChecklistPDFTemplateModel.ModuleId > 0)
            {
                var moduleFieldValues = await _moduleFolderServices.GetSharepointModuleFieldValues(model.ChecklistPDFTemplateModel.ModuleId, model.ChecklistPDFTemplateModel.RecordId, new Dictionary<string, string>());
                foreach (var item in moduleFieldValues)
                {

                    var field = new ChecklistPdfTemplateFieldDataSet();
                    field.Type = getModuleFieldType(item.Key, model.ChecklistPDFTemplateModel.ModuleId);
                    field.Name = "{" + item.Key + "}";
                    field.Value = item.Value;
                    model.ChecklistPDFTemplateModel.Fields.Add(field);
                }
            }
            await _checklistPdfMappingServices.MapChecklistToPdf(filePath, destMappedPdfPath, model.ChecklistPDFTemplateModel.Fields);
        }

        private void ConvertHtmlContentToPDF(HtmlContent htmlContent, string filesLocation)
        {
            try
            {
                string header = htmlContent.Pdf_Header ?? string.Empty;
                string footer = htmlContent.Pdf_Footer ?? string.Empty;

                string fileName = "report_" + DateTime.Now.ToFileTime() + ".pdf";

                string filePath = Path.Combine(filesLocation, fileName);
                string rawhtmlContent = CommonHelper.Base64Decode(htmlContent.Content);
                var pdfSettings = new PdfConversionSettings
                {
                    Content = rawhtmlContent,
                    OutputPath = filePath,
                    PdfToolPath = _configuration["WkHtmlExePath"]
                };
                if (!string.IsNullOrEmpty(header))
                {
                    pdfSettings.PageHeaderHtml = CommonHelper.Base64Decode(header);
                }
                if (!string.IsNullOrEmpty(footer))
                {
                    pdfSettings.PageFooterHtml = CommonHelper.Base64Decode(footer);
                }
                if (htmlContent.IsLandscape)
                {
                    pdfSettings.Orientation = Shark.PdfConvert.PdfPageOrientation.Landscape;
                }
                PdfConvert.Convert(pdfSettings);
            } catch (Exception) {}
        }

        private string GeneratePdfReport(HtmlContentModel htmlContent)
        {
            string content = htmlContent.Content;
            if (string.IsNullOrEmpty(htmlContent.VisibleFileName))
            {
                htmlContent.VisibleFileName = htmlContent.FileName;
            }
            string fileName = htmlContent.VisibleFileName;

            string header = htmlContent.Pdf_Header ?? string.Empty;
            string footer = htmlContent.Pdf_Footer ?? string.Empty;
            string title = htmlContent.FileName ?? String.Empty;

            // string tempDir = CommonHelper.GetTempFolderPath();
            string filesLocation = CommonHelper.GetTempFolderPath();
            if (!Directory.Exists(filesLocation))
            {
                Directory.CreateDirectory(filesLocation);
            }
            if (string.IsNullOrEmpty(fileName))
            {
                fileName = "report_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            }
            string filePath = Path.Combine(filesLocation, fileName);
            string rawhtmlContent = CommonHelper.Base64Decode(htmlContent.Content);
            var pdfSettings = new PdfConversionSettings
            {
                Title = title,
                Content = rawhtmlContent,
                OutputPath = filePath,
                PdfToolPath = _configuration["WkHtmlExePath"]
            };
            if (htmlContent.IsLandscape)
            {
                pdfSettings.Orientation = Shark.PdfConvert.PdfPageOrientation.Landscape;
            }
            if (!string.IsNullOrEmpty(header))
            {
                pdfSettings.PageHeaderHtml = CommonHelper.Base64Decode(header);
            }
            if (!string.IsNullOrEmpty(footer))
            {
                pdfSettings.PageFooterHtml = CommonHelper.Base64Decode(footer);
            }
            PdfConvert.Convert(pdfSettings);

            //convert to pdf/a
            _spireDocServices.ConvertPdfToPdf_A(filePath);

            return filePath;
        }

        [HttpPost]
        [Route("copy_checklists/{module}")]
        public async Task<bool> CopyChecklists([FromServices] IChecklistServices checklistServices,
            MultipleIntIds ids, int module)
        {
            bool copied = false;
            if (ids != null && ids.ids != null && ids.ids.Any())
            {
                copied = await checklistServices.CopyChecklists(ids.ids, module);
            }
            return copied;
        }

        [HttpPost]
        [Route("copy_checklist_forms")]
        public async Task<List<CheckList>> CopyChecklistsForms([FromServices] IChecklistServices checklistServices,
            MultipleIntIds ids)
        {
            //bool copied = false;
            List <CheckList> listOFChecklist = new List<CheckList>();
            if (ids != null && ids.ids != null && ids.ids.Any())
            {
                listOFChecklist = await checklistServices.CopyChecklistsForms(ids.ids);
            }
            return listOFChecklist;
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> Export([FromServices] IChecklistServices checklistServices,
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            ChecklistPaginationRequest paginationRequest)
        {
            var parameters = await ConstructPaginateParameters(paginationRequest);
            var filePath = await checklistServices.ExportChecklistsAsXlsx(paginationRequest.ChecklistsSelected, await dBProcedureRepository.PaginateModuleChecklists(parameters), paginationRequest.Locale);
            return Path.GetFileName(filePath);
        }

        private async Task<DynamicParameters> ConstructPaginateParameters(ChecklistPaginationRequest paginationRequest)
        {
            int start = 0;
            int length = 10;
            string searchTerm = string.Empty;

            string sortOrder = "ASC";//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = "DESC";
            }

            int rowsPerPage = paginationRequest.rowsPerPage;
            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            start = paginationRequest.page;
            length = rowsPerPage;
            DynamicParameters parameters = new DynamicParameters();
            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }

            parameters.Add("@search", searchTerm);

            if (length <= 0) length = Int32.MaxValue;

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);
            parameters.Add("@user_id", _authServices.GetUserId());

            // Category filter
            var categoryIds = string.Empty;
            if (paginationRequest.CategoryIds != null && paginationRequest.CategoryIds.Any())
            {
                categoryIds = JsonConvert.SerializeObject(paginationRequest.CategoryIds);
            }
            parameters.Add("@categoryIds", categoryIds);

            // Period filter
            var periodIds = string.Empty;
            if (paginationRequest.PeriodIds != null && paginationRequest.PeriodIds.Any())
            {
                periodIds = JsonConvert.SerializeObject(paginationRequest.PeriodIds);
            }
            parameters.Add("@periodIds", periodIds);

            // Created by filter
            var createdByIds = string.Empty;
            if (paginationRequest.Created_By != null && paginationRequest.Created_By.Any())
            {
                createdByIds = JsonConvert.SerializeObject(paginationRequest.Created_By);
            }
            parameters.Add("@createdByIds", createdByIds);

            // Updated by filter
            var updatedByIds = string.Empty;
            if (paginationRequest.Updated_By != null && paginationRequest.Updated_By.Any())
            {
                updatedByIds = JsonConvert.SerializeObject(paginationRequest.Updated_By);
            }
            parameters.Add("@updatedByIds", updatedByIds);

            // Asigned tofilter
            var assignedToIds = string.Empty;
            if (paginationRequest.Assigned_To != null && paginationRequest.Assigned_To.Any())
            {
                assignedToIds = JsonConvert.SerializeObject(paginationRequest.Assigned_To);
            }
            parameters.Add("@assignedToIds", assignedToIds);

            // Date filter: Created on
            parameters.Add("@created_from", paginationRequest.Created_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Created_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@created_till", paginationRequest.Created_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Created_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            // Date filter: Created on
            parameters.Add("@updated_from", paginationRequest.Updated_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Updated_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@updated_till", paginationRequest.Updated_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Updated_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            // Date filter: Created on
            parameters.Add("@deadline_from", paginationRequest.Deadline_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Deadline_From) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MinValue));
            parameters.Add("@deadline_till", paginationRequest.Deadline_Till != null ? CommonHelper.GetSQLDateTime(((DateTime)paginationRequest.Deadline_Till)) : CommonHelper.GetSQLDateTime((DateTime)System.Data.SqlTypes.SqlDateTime.MaxValue));

            var checklistStatus = -1;
            if (paginationRequest.Status > 0)
            {
                checklistStatus = paginationRequest.Status;
            }
            parameters.Add("@status", checklistStatus);

            var inspectionType = -1;
            if (paginationRequest.InspectionType != null && paginationRequest.InspectionType > 0)
            {
                inspectionType = paginationRequest.InspectionType ?? -1;
            }
            parameters.Add("@inspectionType", inspectionType);

            parameters.Add("@customerId", paginationRequest.CustomerId ?? 0);
            
            parameters.Add("@module", paginationRequest.Module);

            // Module Record Id 
            parameters.Add("@module_record_id", paginationRequest.Module_Record_Id);
            parameters.Add("@module_checklist_id", paginationRequest.Module_Checklist_Id ?? 0);

            parameters.Add("@fromCustomerPortal", paginationRequest.From_CustomerPortal == true ? 1 : 0);

            paginationRequest.ActiveUserId = _authServices.GetUserId();
            parameters.Add("@userId", paginationRequest.ActiveUserId);

            // Checklist template based checklist filter
            var checklistTemplateIds = string.Empty;
            if (paginationRequest.ChecklistTemplateIds != null && paginationRequest.ChecklistTemplateIds.Any())
            {
                checklistTemplateIds = JsonConvert.SerializeObject(paginationRequest.ChecklistTemplateIds);
            }
            parameters.Add("@checklistTemplateIds", checklistTemplateIds);

            // Checklist template based checklist filter
            var controlTypeIds = string.Empty;
            if (paginationRequest.ControlTypeIds != null && paginationRequest.ControlTypeIds.Any())
            {
                controlTypeIds = JsonConvert.SerializeObject(paginationRequest.ControlTypeIds);
            }
            parameters.Add("@controlTypeIds", controlTypeIds);

            var inspectionIds = new List<int>();
            var inspectionFilterApplied = false;
            if (paginationRequest.Module == (int)ModuleIdConstants.EQUIPMENT && _inspectionServices.IsInspectionFilterApplied(paginationRequest.InspectionFilters))
            {
                inspectionFilterApplied = true;
                var filterInspections = await _inspectionServices.FilterInspecitons(paginationRequest.InspectionFilters);
                if (paginationRequest.ControlTypeIds != null && paginationRequest.ControlTypeIds.Any())
                {
                    filterInspections = filterInspections.Where(x => paginationRequest.ControlTypeIds.Contains(x.TypeId ?? 0)).ToList();
                }

                inspectionIds = filterInspections.Select(x => x.Id).Where(x => x > 0).ToList();
            }

            var inspectionIdsString = inspectionFilterApplied ? (inspectionIds != null && inspectionIds.Any() ? JsonConvert.SerializeObject(inspectionIds) : "[]") : string.Empty;
            parameters.Add("@inspectionFilterApplied", inspectionFilterApplied ? 1 : 0);
            parameters.Add("@inspectionIds", inspectionIdsString);

            return parameters;
        }
    }
}