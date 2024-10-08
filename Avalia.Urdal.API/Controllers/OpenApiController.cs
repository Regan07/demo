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
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            [FromServices] ISecondarySharePointGraphServices secondarySharePointGraphServices,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var result = new OpenApiEquipmentResponseModel();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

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

                        var defaultControlType = await inspectionControlTypeRepository.GetSingle(x => x.IsDefault == true);
                        if (defaultControlType != null)
                        {
                            var equipmentInspectionDetail = await equipmentInspectionDetailRepository.GetSingle(x => x.ControlTypeId == defaultControlType.Id);
                            if (equipmentInspectionDetail != null)
                            {

                                // equipmentInspectionDetail.CalculatedLastVisitDate = equipmentInspectionDetail.CalculatedLastVisitDate;
                                if (equipmentInspectionDetail.CalculatedNextVisitDate == null && equipmentInspectionDetail.CalculatedLastVisitDate != null)
                                {
                                    equipmentInspectionDetail.CalculatedNextVisitDate = equipmentInspectionDetail.CalculatedLastVisitDate.Value.AddMonths(equipmentInspectionDetail.ServiceInterval ?? 0);
                                }

                                result.CalculatedLastVisitDate = equipmentInspectionDetail.CalculatedLastVisitDate;
                                result.CalculatedNextVisitDate = equipmentInspectionDetail.CalculatedNextVisitDate;

                                result.Next_Visit = equipmentInspectionDetail.CalculatedNextVisitDate;
                                result.Last_Visit = equipmentInspectionDetail.CalculatedLastVisitDate;
                            }
                        }

                        // COMMNENTED THIS SINCE IT IS ASKED TO REMOVE HERE: #23100
                        // checklist is approved flag logics
                        //IDBRepository<EquipmentChecklist> equipmentChecklistRepository = new DBRepository<EquipmentChecklist>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        //var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == result.Id && x.Is_Approved == true);
                        //if (equipmentChecklists != null && equipmentChecklists.Any())
                        //{
                        //    var equipmentChecklistsTemplateIds = equipmentChecklists.Select(x => x.Checklist_Template_Id ?? 0).ToList().Distinct();
                        //    IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        //    var checklistObj = checklistRepository.GetSingle(x => equipmentChecklistsTemplateIds.Contains(x.Id) && x.IsMachineServiceChecklist == true);
                        //    if (checklistObj != null)
                        //    {
                        //        result.Is_Approved = true;
                        //    }
                        //}

                        IDBRepository<EquipmentDetail> equipmentDetailRepo = new DBRepository<EquipmentDetail>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                        IDBRepository<EquipmentDetailType> equipmentDetailTypeRepo = new DBRepository<EquipmentDetailType>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                        result.Details = await equipmentDetailRepo.GetAll();
                        result.DetailTypes = await equipmentDetailTypeRepo.GetMultiple(x => x.EquipmentId == equipmentObj.Id);


                        // If Inspection By Order
                        if (systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION)
                        {
                            // Check if Equipment next inspection date is in past days, then set status to overdue
                            if (result.CalculatedNextVisitDate != null && result.CalculatedNextVisitDate < DateTime.Today)
                            {
                                result.EquipmentInspectionStatus = Constants.INSPECTION_STATUS_OVERDUE;
                                result.EquipmentInspectionId = 0; // Do I need to set Upcoming first inspection record id ?, and should I need to show Scheduled date in the detail page
                            }

                            if (result.Last_Visit != null)
                            {
                                if (defaultControlType != null)
                                {
                                    var allInspections = await inspectionRepository.GetMultiple(x =>
                                        x.EquipmentId == equipmentObj.Id
                                        && x.TypeId == defaultControlType.Id
                                        && (x.Status == Constants.INSPECTION_STATUS_APPROVED
                                        || x.Status == Constants.INSPECTION_STATUS_NOT_APPROVED
                                        || x.Status == Constants.INSPECTION_STATUS_REPAIRED_APPROVED));

                                    if (allInspections != null && allInspections.Any())
                                    {
                                        var lastInspectedBy = allInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                                        if (lastInspectedBy != null && lastInspectedBy.InspectedBy != null)
                                        {
                                            result.Last_Visit_By = lastInspectedBy.InspectedBy;
                                            IDBRepository<User> usersRepository = new DBRepository<User>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                                            var inspectedUser = await usersRepository.GetSingle(x => x.Id == lastInspectedBy.InspectedBy);
                                            if (inspectedUser != null)
                                            {
                                                result.Last_Visit_By_Name = inspectedUser.Name;
                                            }
                                        }
                                    }
                                }
                            }

                            // COMMNENTED THIS SINCE IT IS ASKED TO REMOVE HERE: #23100
                            // Get Equipment inspection status
                            //var allInspections = await inspectionRepository.GetMultiple(x => x.EquipmentId == equipmentObj.Id && x.Date != null);
                            //if (allInspections != null && allInspections.Any())
                            //{

                            //    if (result.Is_Approved != true && result.EquipmentInspectionId > 0)
                            //    {
                            //        // check with inspections checklists
                            //        IDBRepository<InspectionChecklist> inspectionChecklistRepository = new DBRepository<InspectionChecklist>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            //        var inspectionChecklists = await inspectionChecklistRepository.GetMultiple(x => x.Inspection_Id == result.EquipmentInspectionId && x.Is_Approved == true); 
                            //        if (inspectionChecklists != null && inspectionChecklists.Any())
                            //        {
                            //            var inspectionChecklistsTemplateIds = inspectionChecklists.Select(x => x.Checklist_Template_Id).ToList().Distinct();
                            //            IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            //            var checklistObj = checklistRepository.GetSingle(x => inspectionChecklistsTemplateIds.Contains(x.Id) && x.IsMachineServiceChecklist == true);
                            //            if (checklistObj != null)
                            //            {
                            //                result.Is_Approved = true;
                            //            }
                            //        }
                            //    }

                            //    // now this will returned from the proc
                            //    //var inspectionForStatus = new Inspection();

                            //    //var notApprovedInspection = allInspections.FirstOrDefault(x => x.Status == "not_approved");
                            //    //if (notApprovedInspection != null) inspectionForStatus = notApprovedInspection;
                            //    //else
                            //    //{
                            //    //    var notControlledInspection = allInspections.FirstOrDefault(x => x.Status == "not_controlled");
                            //    //    if (notControlledInspection != null) inspectionForStatus = notControlledInspection;
                            //    //    else // Find last completed inspection status and set, it can be either approved or repaired_approved
                            //    //    {
                            //    //        var lastCompletedInspection = allInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                            //    //        if (lastCompletedInspection != null) inspectionForStatus = lastCompletedInspection;
                            //    //    }
                            //    //}
                            //    //if (inspectionForStatus != null)
                            //    //{
                            //    //    result.EquipmentInspectionStatus = inspectionForStatus.Status;
                            //    //    result.EquipmentInspectionId = inspectionForStatus.Id;
                            //    //}
                            //}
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
                }
                else
                {
                    // sharepoint
                    IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                    var sharePointSetting = await _sharePointSettingRepository.GetSingle(x => x.Id != 0);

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
            } catch
            {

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

            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, _connectionStringProvider, _backgroundActionsManager, logger, tenant);

            //var htmlContent = await invoicePdfServices.GenerateInvoiceHtmlContent(invoiceObj.Id, inoviceAndItems, locale);

            string invoiceOrCreditNoteName = invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE ? "kreditnota" : "faktura";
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


            string invoiceOrCreditNoteName = invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}";
            if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT) fileName += $"_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";
            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, _connectionStringProvider, _backgroundActionsManager, logger, tenant);
            var fileWithPath = await invoicePdfServices.GenerateInvoicePdf(invoiceObj, fileName, null, locale);
            string pdfPath = string.Empty;
            if (fileWithPath != null) pdfPath = fileWithPath.FilePath;
            return Path.GetFileName(pdfPath);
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
        public async Task<ActionResult<List<SharePointItem>>> GetSubfolderFolderItems([FromServices] IAdminDBRepository<Tenant> adminDBRepository,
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

            var items = await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);

            if (items != null && items.Any())
            {
                var sharepointIds = items.Select(x => x.Id).ToList();
                IDBRepository<OpenDocument> openDocumentsRepository = new DBRepository<OpenDocument>(configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                var openDocuments = await openDocumentsRepository.GetMultiple(x => !string.IsNullOrEmpty(x.SharePointId) && sharepointIds.Contains(x.SharePointId) && x.ShowInPublic == true);
                var openDocumentSharepointIds = openDocuments.Select(x => x.SharePointId).ToList();

                items = items.Where(x => openDocumentSharepointIds.Contains(x.Id)).ToList();
            }

            return items;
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
        [Route("azure_get_folder_items/{equipment_id}")]
        public ActionResult<AzureItemsAndCurrentPath> GetFolderItems(
            int id, OpenApiAuthorizationModel model)
        {
            // int module_id = (int)ModuleIdConstants.EQUIPMENT;
            //if (string.IsNullOrEmpty(current_folder_path))
            //{
            //    //  current_folder_path = await _azureFolderServices.GetRecordsFolderPath(module_id, id);
            //}

            AzureItemsAndCurrentPath result = new AzureItemsAndCurrentPath();
            // result.CurrentPath = current_folder_path;
            //result.Items = await _azureStorageServices.GetItems(current_folder_path);
            return result;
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
    }
}