using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NLog.Web.LayoutRenderers;
using Microsoft.IdentityModel.Tokens;
using Avalia.Urdal.API.Services;
using System.IO;
using Microsoft.AspNetCore.Hosting;
using HtmlAgilityPack;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DTO;
using AutoMapper;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using System.Net.Http;
using Avalia.Urdal.DAL.DigitoolCommonModels;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenApiController : ControllerBase
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IConnectionStringProvider _connectionStringProvider;

        public OpenApiController(IGraphAPIConfiguration graphAPIConfiguration,
                                IConnectionStringProvider connectionStringProvider,
                                IDBBackgroundActionsManager backgroundActionsManager,
                                IWebHostEnvironment hostingEnvironment)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpGet("tenant_translations/{domain}/{secret}")]
        public async Task<ActionResult<List<DAL.Models.Translation>>> Get(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            string domain, string secret)
        {
            if (secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<DAL.Models.Translation> translationsRepo = new DBRepository<DAL.Models.Translation>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var result = await translationsRepo.GetAll();
            return result.OrderBy(x => x.SectionKey).ToList();
        }


        [HttpPost]
        [Route("schedule_job")]
        public async Task<ActionResult> ScheduleJob(
            [FromServices] IConfiguration configuration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IChecklistBackgroundJobHangfireServices checklistBackgroundJobHangfireServices,
            [FromBody] ChecklistBackgroundJobScheduleModel model)
        {
            //if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            await checklistBackgroundJobHangfireServices.EnqueueBackgroundJob(model, model.UserId ?? 0, tenant.DBName);

            return Ok();
        }

        [HttpPost]
        [Route("cancel_scheduled_job")]
        public async Task<ActionResult> CancelScheduledJob(
             [FromServices] IConfiguration configuration,
             [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IChecklistBackgroundJobHangfireServices checklistBackgroundJobHangfireServices,
            [FromBody] ChecklistBackgroundJobScheduleCanelModel model)//, Query query
        {
            //if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            if (model.Action != null && model.Action.Any())
            {
                await checklistBackgroundJobHangfireServices.DeleteExistingBackgroundJobs(tenant.DBName, model.ChecklistId, model.FieldUniqueId, model.Action);
            }

            return Ok();
        }

        [HttpPost]
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IDigiQuipAppSettings digiQuipAppSettings,
            [FromServices] ILoggerManager _logger,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            [FromServices] IMapper mapper,
            [FromServices] IServiceScopeFactory _serviceScopeFactory,
            [FromServices] ISmtpConfiguration smtpConfiguration,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var result = new OpenApiEquipmentResponseModel();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            IDBRepository<CommonSetting> commonSettingRepo = new DBRepository<CommonSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var commonSetting = await commonSettingRepo.GetSingle(x => x.Id != 0);


            IDBRepository<SystemCertificate> systemCertificateRepo = new DBRepository<SystemCertificate>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var systemCertificate = await systemCertificateRepo.GetSingle(x => x.IsDefault);
            if (systemCertificate == null)
            {
                systemCertificate = await systemCertificateRepo.GetSingle(x => x.Id != 0);
            }

            if (!string.IsNullOrEmpty(model.Barcode))
            {
                IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var equipment = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower() == model.Barcode.ToLower()));
                if (equipment == null) equipment = await equipmentRepository.GetSingle(x => (x.Serial_Number != null && x.Serial_Number.ToLower() == model.Barcode.ToLower()));

                if (equipment != null)
                {
                    IDBRepository<Inspection> inspectionRepository = new DBRepository<Inspection>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(configuration, _connectionStringProvider, tenant);

                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@id", equipment.Id);
                    var record = await dBProcedureRepository.GeEquipmentDetailView(parameters);
                    var equipmentObj = record.FirstOrDefault();

                    if (equipmentObj != null)
                    {
                        result = JsonConvert.DeserializeObject<OpenApiEquipmentResponseModel>(JsonConvert.SerializeObject(equipmentObj));

                        IDBRepository<InspectionControlType> inspectionControlTypeRepository = new DBRepository<InspectionControlType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentInspectionDetail> equipmentInspectionDetailRepository = new DBRepository<EquipmentInspectionDetail>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        IDBRepository<EquipmentDetail> equipmentDetailRepo = new DBRepository<EquipmentDetail>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentDetailType> equipmentDetailTypeRepo = new DBRepository<EquipmentDetailType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<InspectionHistory> inspectionHistoryRepo = new DBRepository<InspectionHistory>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        result.Details = await equipmentDetailRepo.GetAll();
                        result.DetailTypes = await equipmentDetailTypeRepo.GetMultiple(x => x.EquipmentId == equipmentObj.Id);

                        //
                        var inspectionDetails = await dBProcedureRepository.ReadEquipmentInspectionDetails(equipmentObj.Id);
                        result.InspectionDetails = JsonConvert.DeserializeObject<List<EquipmentInspectionDetailViewModelWithLastReportLink>>(JsonConvert.SerializeObject(inspectionDetails));

                        if (commonSetting != null && commonSetting.Show_Last_Inspection_Report_On_QrDetailPage == true)
                        {
                            if (result.InspectionDetails != null && result.InspectionDetails.Any())
                            {
                                var inspectionIds = result.InspectionDetails.Select(x => x.InspectionId).ToList();
                                var allInspectionHistories = await inspectionHistoryRepo.GetMultiple(x => inspectionIds.Contains(x.Inspection_Id));
                                foreach (var item in result.InspectionDetails)
                                {
                                    if (item.InspectionId != null && item.InspectionId > 0)
                                    {
                                        var inspectionHistories = allInspectionHistories.Where(x => x.Inspection_Id == item.InspectionId).ToList();
                                        if (inspectionHistories != null && inspectionHistories.Any())
                                        {
                                            var lastInspectionHistory = inspectionHistories.OrderByDescending(x => x.Id).ToList().FirstOrDefault();
                                            if (lastInspectionHistory != null)
                                            {
                                                item.AzurePath = lastInspectionHistory.AzurePath;
                                                item.SharePointId = lastInspectionHistory.SharePointId;
                                            }
                                        }
                                    }
                                }
                            }
                        }

                        //
                        IDBRepository<RelatedEquipmentParts> relatedEquipmentPartsRepo = new DBRepository<RelatedEquipmentParts>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        result.RelatedParts = await relatedEquipmentPartsRepo.GetMultiple(x => x.EquipmentId == equipmentObj.Id);

                        if (equipmentObj != null && equipmentObj.Type_Id != null && equipmentObj.Type_Id > 0)
                        {
                            IDBRepository<RelatedEquipmentType> relatedEquipmentTypesRepo = new DBRepository<RelatedEquipmentType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            var equipmenttypeid = equipmentObj.Type_Id ?? 0;

                            var allRelatedTypes = await relatedEquipmentTypesRepo.GetAll();

                            result.RelatedTypes = allRelatedTypes.Where(record => record.EquipmentType != null &&
                                             record.EquipmentType.Trim('[', ']')
                                                           .Split(',')
                                                           .Select(s => s.Trim())
                                                           .Select(int.Parse)
                                                           .Contains(equipmenttypeid));
                        }
                    }
                }
            }


            if (systemConfig != null)
            {
                result.Domain_Logo = systemConfig.Logo;
                result.Equipment_As_Machine = systemConfig.Equipment_As_Machine;
            }
            result.NotUsingSharePoint = tenant.NotUsingSharePoint;

            result.HasDocuments = false;

            try
            {
                //
                if (result.NotUsingSharePoint == true)
                {
                    // azure
                    result.HasDocuments = true;
                }
                else
                {
                    // sharepoint
                    IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    IDBRepository<CommonSetting> commonSettingRepository = new DBRepository<CommonSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);
                    var commonSettingObj = await commonSettingRepository.GetSingle(x => x.Id != 0);

                    if (sharePointSetting != null && !string.IsNullOrEmpty(sharePointSetting.AccessToken) && !string.IsNullOrEmpty(result.SharePoint_Id))
                    {
                        var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);
                        var items = await secondarySharePointGraphServices.GetFolderItems(result.SharePoint_Id, accessToken, sharePointSetting);
                        if (items != null && items.Any())
                        {
                            var sharepointIds = items.Select(x => x.Id).ToList();
                            IDBRepository<OpenDocument> openDocumentsRepository = new DBRepository<OpenDocument>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            var openDocuments = await openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId) && x.ShowInPublic == true);
                            var openDocumentSharepointIds = openDocuments.Select(x => x.SharePointId).ToList();
                            items = items.Where(x => openDocumentSharepointIds.Contains(x.Id)).ToList();

                            if (items != null && items.Any())
                            {
                                result.HasDocuments = true;
                            }
                        }
                    }
                }
            }
            catch
            {

            }

            if (systemCertificate != null)
            {
                result.InspectionCompanyName = systemCertificate.CaseBusiness;
                result.CommonSetting_CertificationBody = systemCertificate.CertificationBody;
                result.InspectionCompanyLogo = systemCertificate.CertificateLogo;
            }

            // #26643 - if DigiQuipId is not null and barcode is not null and length of barcode is not 7, then get the qr code from DigiQuip
            result.QrCodeSource = string.Empty;
            if (!string.IsNullOrEmpty(result.DigiQuipId) && !string.IsNullOrEmpty(result.Barcode) && result.Barcode.Length != 7)
            {
                IAzureStorageServices azureStorageServices = new AzureStorageServices(configuration, smtpConfiguration, _connectionStringProvider, _backgroundActionsManager, mapper, _logger, _serviceScopeFactory, tenant);
                IDigiQuipServices digiQuipServices = new DigiQuipServices(configuration, digiQuipAppSettings, _connectionStringProvider, _backgroundActionsManager, _logger, mapper, tenant, secondarySharePointGraphServices, azureStorageServices);
                var digiEquipAsset = await digiQuipServices.GetAsset(result.DigiQuipId);
                if (digiEquipAsset != null && digiEquipAsset.identifiers != null && digiEquipAsset.identifiers.Count > 0)
                {
                    var barcodeIdentifier = digiEquipAsset.identifiers.FirstOrDefault(x => x.source.ToLower() == "digiquip_qr");
                    if (barcodeIdentifier != null && !string.IsNullOrEmpty(barcodeIdentifier.identity))
                    {
                        result.QrCodeSource = barcodeIdentifier.identity;
                    }
                }
            }

            return result;
        }

        [HttpPost]
        [Route("get_invoice/{open_invoice_id}")]
        public async Task<ActionResult<InvoiceHTMLWithHeaderFooter>> GetInvoiceViewModel(
            [FromServices] IAdminDBRepository<OpenInvoiceLink> openInvoiceLinkDBRepository,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ILoggerManager logger,
            string open_invoice_id, OpenApiAuthorizationModel model, string locale = "no")
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var openInvoiceLinkObj = await openInvoiceLinkDBRepository.GetSingle(x => x.ShortenUrl == open_invoice_id);

            if (openInvoiceLinkObj == null)
            {
                return NotFound();
            }

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openInvoiceLinkObj.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            var result = new OpenApiInvoiceResponseModel();

            IDBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InvoiceItem> invoiceItemRepository = new DBRepository<InvoiceItem>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InvoiceActivity> invoiceActivityRepository = new DBRepository<InvoiceActivity>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var invoiceObj = await invoiceRepository.GetSingle(x => x.Id == openInvoiceLinkObj.InvoiceId);
            if (invoiceObj == null)
            {
                return NotFound();
            }


            var invoiceActivityObj = await invoiceActivityRepository.GetSingle(x => x.OpenInvoiceLinkId == openInvoiceLinkObj.Id);
            if (invoiceActivityObj != null && string.IsNullOrEmpty(invoiceActivityObj.MailStatus))
            {
                invoiceActivityObj.MailStatus = "Opened";
                invoiceActivityObj.UpdatedOn = DateTime.Now;

                await invoiceActivityRepository.Update(invoiceActivityObj);
            }

            //var invoiceItems = await invoiceItemRepository.GetMultiple(x => x.Invoice_Id == invoiceObj.Id);

            //var inoviceAndItems = new InvoiceAndInvoiceItems()
            //{
            //    Invoice = invoiceObj,
            //    InvoiceItems = invoiceItems
            //};

            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, _connectionStringProvider, _backgroundActionsManager, logger, adminDBRepository, tenant);

            //var htmlContent = await invoicePdfServices.GenerateInvoiceHtmlContent(invoiceObj.Id, inoviceAndItems, locale);

            string invoiceOrCreditNoteName = (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}";
            if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT) fileName += $"_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";
            var fileWithPath = await invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, null, locale);
            fileWithPath.InvoiceNumber = invoiceObj.Number;

            // Need to modify this because in PDF it works header content from 2nd page!
            HtmlDocument htmlDoc = new HtmlDocument();
            htmlDoc.LoadHtml(fileWithPath.HeaderContent);
            // Get the nodes
            var otherPageNode = htmlDoc.DocumentNode.SelectSingleNode("//*[@id='otherPage']");

            if (otherPageNode != null)
            {
                otherPageNode.SetAttributeValue("style", "display: none;");
            }

            var scriptNodes = htmlDoc.DocumentNode.Descendants("script").ToArray();

            foreach (var scriptNode in scriptNodes)
            {
                // Remove the script node
                scriptNode.Remove();
            }

            var bodyNode = htmlDoc.DocumentNode.SelectSingleNode("//body");
            if (bodyNode != null)
            {
                bodyNode.Attributes.Remove("onload");
            }

            // Get the modified HTML as a string
            string modifiedHtml = htmlDoc.DocumentNode.OuterHtml;

            fileWithPath.HeaderContent = modifiedHtml;

            return fileWithPath;
        }


        [HttpPost]
        [Route("download_invoice/{open_invoice_id}")]
        public async Task<ActionResult<string>> DownloadInvoice(
            [FromServices] IAdminDBRepository<OpenInvoiceLink> openInvoiceLinkDBRepository,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ILoggerManager logger,
            string open_invoice_id, OpenApiAuthorizationModel model, string locale = "no")
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var openInvoiceLinkObj = await openInvoiceLinkDBRepository.GetSingle(x => x.ShortenUrl == open_invoice_id);

            if (openInvoiceLinkObj == null)
            {
                return NotFound();
            }

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == openInvoiceLinkObj.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            var result = new OpenApiInvoiceResponseModel();

            IDBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InvoiceItem> invoiceItemRepository = new DBRepository<InvoiceItem>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InvoiceActivity> invoiceActivityRepository = new DBRepository<InvoiceActivity>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var invoiceObj = await invoiceRepository.GetSingle(x => x.Id == openInvoiceLinkObj.InvoiceId);
            if (invoiceObj == null)
            {
                return NotFound();
            }


            string invoiceOrCreditNoteName = (invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE || invoiceObj.Type == Constants.INVOICE_TYPE_VIPPS_CREDITNOTE) ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}";
            if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT) fileName += $"_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";
            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, _connectionStringProvider, _backgroundActionsManager, logger, adminDBRepository, tenant);
            var fileWithPath = await invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, null, locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null) pdfPath = fileWithPath.FilePath;
            return Path.GetFileName(pdfPath);
        }



        [HttpPost]
        [Route("sharepoint_get_url_from_urlfile/{sharepoint_id}")]
        public async Task<ActionResult<string>> GetUrlFromUrlFile(string sharepoint_id,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromBody] OpenApiAuthorizationModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            var spFilePath = await secondarySharePointGraphServices.DownloadFile(sharepoint_id, accessToken, tenant.Domain, sharePointSetting);
            if (System.IO.File.Exists(spFilePath))
            {
                string[] lines = System.IO.File.ReadAllLines(spFilePath);
                string urlLine = Array.Find(lines, line => line.StartsWith("URL="));

                if (!string.IsNullOrEmpty(urlLine))
                {
                    string url = urlLine.Substring(4); // Skip "URL=" prefix
                    return url;
                }
                else
                {
                    throw new Exception("URL not found in the .url file.");
                }
            }
            else
            {
                throw new Exception("Unable to download the .url file.");
            }
        }

        [HttpPost]
        [Route("sharepoint_get_all_folder_items_and_fields/{id}")]
        public async Task<ActionResult<SharePointItemsAndFields>> GetAllFolderItemsAndFields(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            string id, OpenApiAuthorizationModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            SharePointItemsAndFields result = new SharePointItemsAndFields();
            var items = await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);
            result.Fields = await secondarySharePointGraphServices.GetSelectedFields(accessToken, sharePointSetting);

            if (items != null && items.Any())
            {
                var sharepointIds = items.Select(x => x.Id).ToList();
                IDBRepository<OpenDocument> openDocumentsRepository = new DBRepository<OpenDocument>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var openDocuments = await openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId) && x.ShowInPublic == true);
                var openDocumentSharepointIds = openDocuments.Select(x => x.SharePointId).ToList();

                items = items.Where(x => openDocumentSharepointIds.Contains(x.Id)).ToList();
            }

            result.Items = items;
            return result;
        }

        [HttpPost]
        [Route("sharepoint_get_subfolder_items/{id}")]
        public async Task<ActionResult<List<SharePointItem>>> GetSubfolderFolderItems(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            string id, SharePointParentIdsWithOpenApiAuthorizationModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            var items = await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);

            if (items != null && items.Any())
            {
                var sharepointIds = items.Select(x => x.Id).ToList();

                if (model.ParentIds != null && model.ParentIds.Any())
                {
                    model.ParentIds.Add(id);

                    sharepointIds.AddRange(model.ParentIds);
                }

                IDBRepository<OpenDocument> openDocumentsRepository = new DBRepository<OpenDocument>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var openDocuments = await openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId) && x.ShowInPublic == true);
                var openDocumentSharepointIds = openDocuments.Select(x => x.SharePointId).ToList();

                var accessToParent = model.ParentIds != null && model.ParentIds.Any(id => openDocumentSharepointIds.Contains(id));
                if (!accessToParent)
                {
                    items = items.Where(x => openDocumentSharepointIds.Contains(x.Id)).ToList();
                }
            }

            return items;
        }

        [HttpPost]
        [Route("sharepoint_download/{id}")]
        public async Task<ActionResult<string>> Download(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            string id, OpenApiAuthorizationModel model)//file id
        {

            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

            if (sharePointSetting == null)
            {
                throw new Exception("No sharepoint setting found!");
            }

            if (string.IsNullOrEmpty(sharePointSetting.AccessToken))
            {
                throw new Exception("No super admin sharepoint token found! Please contact the administrator");
            }

            var accessToken = await getSharePointAccessToken(sharePointSetting, _sharePointSettingRepository);

            string filePath = await secondarySharePointGraphServices.DownloadFile(id, accessToken, tenant.Domain, sharePointSetting);

            return Path.GetFileName(filePath);
        }

        private async Task<string> getSharePointAccessToken(SharePointSetting sharePointSetting, IDBRepository<SharePointSetting> _sharePointSettingRepository)
        {
            if (sharePointSetting.AccessTokenExpiresAt <= DateTime.Now)
            {
                string clientId = _graphAPIConfiguration.ClientId;
                string secretKey = _graphAPIConfiguration.SecretKey;
                string callBackUrl = _graphAPIConfiguration.CallbackUrl;
                string scopes = _graphAPIConfiguration.Scopes;
                string url = _graphAPIConfiguration.MSTokenCreationUrl;

                var authResult = await GraphTokenHelper.GetAccessTokenWithRefreshToken(url, clientId, secretKey, sharePointSetting.RefreshToken, callBackUrl, scopes);
                if (authResult != null && !string.IsNullOrEmpty(authResult.AccessToken))
                {

                    var expiresIn = DateTime.Now.AddSeconds(authResult.ExpiresIn).AddMinutes(-5);//adding -5 mins for safety
                    sharePointSetting.AccessToken = authResult.AccessToken;
                    sharePointSetting.RefreshToken = authResult.RefreshToken;
                    sharePointSetting.AccessTokenExpiresAt = expiresIn;
                    await _sharePointSettingRepository.Update(sharePointSetting);

                    return sharePointSetting.AccessToken;
                }
                else
                {
                    throw new Exception("Somethign went wrong while creating authtoken for sharepoint!");
                }
            }
            else
            {
                return sharePointSetting.AccessToken;
            }
        }

        [HttpPost]
        [Route("get_azurestoragesetting")]
        public async Task<ActionResult<AzureStorageSetting>> Get(
            [FromServices] IConfiguration configuration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            OpenApiAuthorizationModel model
            )
        {

            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<AzureStorageSetting> azureStorageSettingRepo = new DBRepository<AzureStorageSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var azureStorageSetting = await azureStorageSettingRepo.GetSingle(x => x.Id != 0);

            return azureStorageSetting;
        }

        [HttpPost]
        [Route("azure_get_folder_items")]
        public async Task<ActionResult<AzureItemsAndCurrentPath>> GetFolderItems(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration _configuration,
            [FromServices] IMapper _mapper,
            string current_folder_path, OpenApiAuthorizationModel model)
        {

            if (model.Secret != _configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            int module_id = (int)ModuleIdConstants.EQUIPMENT;
            //if (string.IsNullOrEmpty(current_folder_path))
            //{
            //   current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            //}
            ISecondaryAzureStorageServices secondaryAzureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            AzureItemsAndCurrentPath result = new AzureItemsAndCurrentPath();
            result.CurrentPath = current_folder_path;
            var items = await secondaryAzureStorageServices.GetItems(tenant.Domain, current_folder_path);

            result.Items = items.Where(x => x.ShowInPublic == true).ToList();

            return result;
        }

        [HttpPost]
        [Route("azure_download_by_fullpath")]
        public async Task<ActionResult<string>> DownloadByFullPath(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration _configuration,
            [FromServices] IMapper _mapper,
            OpenApiAuthorizationModel model,
            string path)//file id
        {

            if (model.Secret != _configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            int module_id = (int)ModuleIdConstants.EQUIPMENT;

            ISecondaryAzureStorageServices secondaryAzureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            string file_name = Path.GetFileName(path);
            string current_folder_path = Path.GetDirectoryName(path);
            string filePath = await secondaryAzureStorageServices.DownloadFile(tenant.Domain, current_folder_path, file_name);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("azure_download")]
        public async Task<ActionResult<string>> Download(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration _configuration,
            [FromServices] IMapper _mapper,
            string current_folder_path, string file_name, OpenApiAuthorizationModel model)//file id
        {
            if (model.Secret != _configuration["OpenApiSecrectKey"]) return Unauthorized();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            int module_id = (int)ModuleIdConstants.EQUIPMENT;

            ISecondaryAzureStorageServices secondaryAzureStorageServices = new SecondaryAzureStorageServices(_mapper, _configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            string filePath = await secondaryAzureStorageServices.DownloadFile(tenant.Domain, current_folder_path, file_name);
            return Path.GetFileName(filePath);
        }

        [HttpPost]
        [Route("data_from_gps_test")]
        public ActionResult<bool> DataFromGpsTest(
            [FromServices] ILoggerManager logger
            )
        {
            logger.LogInfo("DATA FROM GPS IS CALLED!");


            logger.LogInfo("gps data : " + JsonConvert.SerializeObject(Request.Form.AsList()));

            return true;
        }

        [HttpGet]
        [Route("get_all_shift/{domain}/{secret}")]
        public async Task<ActionResult<List<ShiftSetting>>> Get(
            [FromServices] IConfiguration configuration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            string domain, string secret
        )
        {
            if (secret != configuration["OpenApiSecrectKey"]) return Unauthorized();
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<DAL.Models.ShiftSetting> shiftSettingRepo = new DBRepository<DAL.Models.ShiftSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var results = await shiftSettingRepo.GetAll();
            return results.OrderBy(x => x.Name).ToList();
        }

        [HttpPost]
        [Route("saverecord/{domain}/{secret}")]
        public async Task<ActionResult<DAL.Models.ChecklistReading>> Get(
        [FromServices] IConfiguration configuration,
        [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
        string domain, string secret, ChecklistReading payload
        )
        {
            if (secret != configuration["OpenApiSecrectKey"]) return Unauthorized();
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<DAL.Models.ChecklistReading> checklistReadingRepo = new DBRepository<DAL.Models.ChecklistReading>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var results = await checklistReadingRepo.Add(payload);
            return results;
        }


        [HttpPost]
        [Route("get_previous_entry/{shiftid}/{checkpointid}")]
        public async Task<ActionResult<ChecklistReading>> GetLastMonthReadingRecord(
            [FromServices] IConfiguration configuration,
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            OpenApiAuthorizationModel model, int shiftid, string checkpointid
        )
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();
            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<DAL.Models.ChecklistReading> checklistReadingRepo = new DBRepository<DAL.Models.ChecklistReading>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var results = await checklistReadingRepo.GetMultiple(x => x.ShiftId == shiftid && x.CheckpointId == checkpointid);
            return results.OrderByDescending(x => x.CreatedAt).ToList().FirstOrDefault();
        }
        
        [HttpGet]
        [Route("peppol_lookup/{orgNumber}")]
        public async Task<ActionResult<PeppolLookupMatch>> CheckOrganizationExists(
            [FromServices] IDigitoolCommonDBRepository<PeppolOffline> peppolOfflineRepository,
            string orgNumber)
        {
            // First check offline repository
            var offlineRecord = await peppolOfflineRepository.GetSingle(x => x.OrganizationNumber == orgNumber);
            if (offlineRecord != null)
            {
                // Construct response from offline data matching PeppolLookupMatch format
                var offlineMatch = new PeppolLookupMatch
                {
                    participantID = new PeppolLookupParticipantID
                    {
                        scheme = "iso6523-actorid-upis",
                        value = $"0192:{orgNumber}",
                        isoffline = true
                    },
                    docTypes = new List<PeppolLookupDocType>
                    {
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:CreditNote-2::CreditNote##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        },
                        new PeppolLookupDocType
                        {
                            scheme = "busdox-docid-qns",
                            value = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2::Invoice##urn:cen.eu:en16931:2017#compliant#urn:fdc:peppol.eu:2017:poacc:billing:3.0::2.1"
                        }
                    },
                    entities = new List<PeppolLookupEntity>
                    {
                        new PeppolLookupEntity
                        {
                            name = new List<PeppolLookupName>
                            {
                                new PeppolLookupName
                                {
                                    name = offlineRecord.OrganizationName
                                }
                            },
                            countryCode = "NO",
                            regDate = "2021-01-01" // Static valid date since we don't store this
                        }
                    }
                };
                
                return offlineMatch;
            }

            // If not found offline, proceed with live API check
            //var httpClient = new HttpClient();
            //var requestUri = new Uri($"https://directory.peppol.eu/search/1.0/json?q={orgNumber}");

            //var response = await httpClient.GetAsync(requestUri);

            //if (response.IsSuccessStatusCode)
            //{
            //    var result = await response.Content.ReadAsStringAsync();
            //    if (!string.IsNullOrEmpty(result))
            //    {
            //        var responseObj = JsonConvert.DeserializeObject<PeppolLookupModel>(result);
            //        if (responseObj != null && responseObj.matches != null && responseObj.matches.Any())
            //        {
            //            foreach (var matchobj in responseObj.matches)
            //            {
            //                if (matchobj.docTypes != null && matchobj.docTypes.Any())
            //                {
            //                    if (matchobj.docTypes.Any(x => !string.IsNullOrEmpty(x.value) && x.value.ToLower().Contains("poacc:billing")))//if only this term is available in the doctype value, we can consider this.
            //                    {
            //                        var match = responseObj.matches.FirstOrDefault(x => !string.IsNullOrEmpty(x.participantID?.value) &&
            //                                    x.participantID.value.Contains(':') &&
            //                                    x.participantID.value.Split(':').Length == 2 &&
            //                                    x.participantID.value.Split(':')[1] == orgNumber);

            //                        return match;
            //                    }
            //                }
            //            }
            //        }
            //    }
            //}

            return null;
        }
    }
}