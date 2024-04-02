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

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class OpenApiController : ControllerBase
    {
        private readonly IGraphAPIConfiguration _graphAPIConfiguration;
        private readonly IWebHostEnvironment _hostingEnvironment;
        public OpenApiController(IGraphAPIConfiguration graphAPIConfiguration,
                                IWebHostEnvironment hostingEnvironment)
        {
            _graphAPIConfiguration = graphAPIConfiguration;
            _hostingEnvironment = hostingEnvironment;
        }

        [HttpPost]
        [Route("get_equipment_info")]
        public async Task<ActionResult<OpenApiEquipmentResponseModel>> GetEquipmentInfo(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IConfiguration configuration,
            OpenApiEquipmentRequestModel model)
        {
            if (model.Secret != configuration["OpenApiSecrectKey"]) return Unauthorized();

            var result = new OpenApiEquipmentResponseModel();

            var tenant = await adminDBRepository.GetSingle(x => x.Domain.ToLower() == model.Domain.ToLower());
            if (tenant == null) return Unauthorized();

            IDBRepository<SystemConfiguration> systemConfigRepo = new DBRepository<SystemConfiguration>(configuration, tenant.DBName);
            var systemConfig = await systemConfigRepo.GetSingle(x => x.Id != 0);

            if (!string.IsNullOrEmpty(model.Barcode))
            {
                IDBRepository<Equipment> equipmentRepository = new DBRepository<Equipment>(configuration, tenant.DBName);
                var equipment = await equipmentRepository.GetSingle(x => (x.Barcode != null && x.Barcode.ToLower() == model.Barcode.ToLower()));
                if (equipment == null) equipment = await equipmentRepository.GetSingle(x => (x.Serial_Number != null && x.Serial_Number.ToLower() == model.Barcode.ToLower()));


                if (equipment != null)
                {
                    IDBRepository<Inspection> inspectionRepository = new DBRepository<Inspection>(configuration, tenant.DBName);
                    IDBProcedureRepository dBProcedureRepository = new DBProcedureRepository(configuration, tenant.DBName);
                    
                    DynamicParameters parameters = new DynamicParameters();
                    parameters.Add("@id", equipment.Id);
                    var record = await dBProcedureRepository.GeEquipmentDetailView(parameters);
                    var equipmentObj = record.FirstOrDefault();
                    
                    if (equipmentObj != null)
                    {
                        result = JsonConvert.DeserializeObject<OpenApiEquipmentResponseModel>(JsonConvert.SerializeObject(equipmentObj));

                        // next visit and last visit calculation logic, later try to move in service
                        var validOrdersForLastVisit = new List<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>();
                        var validOrdersForNextVisit = new List<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>();
                        IDBRepository<OrderEquipment> orderEquipmentRepository = new DBRepository<OrderEquipment>(configuration, tenant.DBName);
                        var allOrderEquipments = await orderEquipmentRepository.GetMultiple(x => x.Equipment_Id == equipmentObj.Id);
                        if (allOrderEquipments != null && allOrderEquipments.Any())
                        {
                            var allOrderEquipmentOrderIds = allOrderEquipments.Select(x => x.Order_Id).ToList();
                            IDBRepository<OrderType> orderTypeRepository = new DBRepository<OrderType>(configuration, tenant.DBName);
                            IDBRepository<Order> orderRepository = new DBRepository<Order>(configuration, tenant.DBName);
                            var serviceOrderTypes = await orderTypeRepository.GetMultiple(x => x.IsServiceType == true);
                            var serviceOrderTypeIds = serviceOrderTypes.Select(x => x.Id);
                            var allOrders = await orderRepository.GetMultipleWithProjection<DTO_OrderSimplifiedModelWithParticipantsAndSharePointIdAndTypeIdAndStartDate>(x => allOrderEquipmentOrderIds.Contains(x.Id) && x.StartDate != null);
                            foreach (var order in allOrders)
                            {
                                if (serviceOrderTypeIds.Contains(order.Type_Id ?? 0))
                                {
                                    if (order.Status == 3 || order.Status == 4 || order.Status == 5)
                                    {
                                        validOrdersForLastVisit.Add(order);
                                    }

                                    if (order.Status != 3 && order.Status != 4 && order.Status != 5)
                                    {
                                        validOrdersForNextVisit.Add(order);
                                    }
                                }
                            }
                        }

                        DateTime? Last_Visit = null;
                        DateTime? Next_Visit = null;
                        if (validOrdersForLastVisit.Count > 0)
                        {
                            validOrdersForLastVisit = validOrdersForLastVisit.OrderByDescending(x => x.StartDate).ToList();
                            Last_Visit = validOrdersForLastVisit.First().StartDate;
                        }

                        if (validOrdersForNextVisit.Count > 0)
                        {
                            validOrdersForNextVisit = validOrdersForNextVisit.OrderBy(x => x.StartDate).ToList();
                            Next_Visit = validOrdersForNextVisit.First().StartDate;
                        }

                        result.Last_Visit = Last_Visit == null ? result.LastService : Last_Visit;
                        if (Next_Visit == null)
                        {
                            result.Next_Visit = Last_Visit == null ? Next_Visit : Last_Visit.Value.AddMonths(result.ServiceInterval ?? 0);
                        }
                        else
                        {
                            result.Next_Visit = Next_Visit;
                        }

                        // checklist is approved flag logics
                        IDBRepository<EquipmentChecklist> equipmentChecklistRepository = new DBRepository<EquipmentChecklist>(configuration, tenant.DBName);
                        var equipmentChecklists = await equipmentChecklistRepository.GetMultiple(x => x.Equipment_Id == result.Id && x.Is_Approved == true);
                        if (equipmentChecklists != null && equipmentChecklists.Any())
                        {
                            var equipmentChecklistsTemplateIds = equipmentChecklists.Select(x => x.Checklist_Template_Id ?? 0).ToList().Distinct();
                            IDBRepository<CheckList> checklistRepository = new DBRepository<CheckList>(configuration, tenant.DBName);
                            var checklistObj = checklistRepository.GetSingle(x => equipmentChecklistsTemplateIds.Contains(x.Id) && x.IsMachineServiceChecklist == true);
                            if (checklistObj != null)
                            {
                                result.Is_Approved = true;
                            }
                        }

                        // If Inspection By Order
                        if (systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION)
                        {
                            // Get Equipment inspection status
                            var allInspections = await inspectionRepository.GetMultiple(x => x.EquipmentId == equipmentObj.Id && x.Date != null);
                            if (allInspections != null && allInspections.Count() > 0)
                            {
                                var inspectionForStatus = new Inspection();

                                var notApprovedInspection = allInspections.FirstOrDefault(x => x.Status == "not_approved");
                                if (notApprovedInspection != null) inspectionForStatus = notApprovedInspection;
                                else
                                {
                                    var notControlledInspection = allInspections.FirstOrDefault(x => x.Status == "not_controlled");
                                    if (notControlledInspection != null) inspectionForStatus = notControlledInspection;
                                    else // Find last completed inspection status and set, it can be either approved or repaired_approved
                                    {
                                        var lastCompletedInspection = allInspections.OrderByDescending(x => x.Date).FirstOrDefault();
                                        if (lastCompletedInspection != null) inspectionForStatus = lastCompletedInspection;
                                    }
                                }
                                if (inspectionForStatus != null)
                                {
                                    result.EquipmentInspectionStatus = inspectionForStatus.Status;
                                    result.EquipmentInspectionId = inspectionForStatus.Id;
                                }
                            }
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

            IDBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(configuration, tenant.DBName);
            IDBRepository<InvoiceItem> invoiceItemRepository = new DBRepository<InvoiceItem>(configuration, tenant.DBName);
            IDBRepository<InvoiceActivity> invoiceActivityRepository = new DBRepository<InvoiceActivity>(configuration, tenant.DBName);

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

            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, logger, tenant.DBName);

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

            IDBRepository<Invoice> invoiceRepository = new DBRepository<Invoice>(configuration, tenant.DBName);
            IDBRepository<InvoiceItem> invoiceItemRepository = new DBRepository<InvoiceItem>(configuration, tenant.DBName);
            IDBRepository<InvoiceActivity> invoiceActivityRepository = new DBRepository<InvoiceActivity>(configuration, tenant.DBName);

            var invoiceObj = await invoiceRepository.GetSingle(x => x.Id == openInvoiceLinkObj.InvoiceId);
            if (invoiceObj == null)
            {
                return NotFound();
            }


            string invoiceOrCreditNoteName = invoiceObj.Type == Constants.INVOICE_TYPE_CREDITNOTE ? "kreditnota" : "faktura";
            string fileName = $"{invoiceOrCreditNoteName}{(invoiceObj.Number != null ? ("_" + invoiceObj.Number) : string.Empty)}";
            if (invoiceObj.Status == Constants.INVOICE_STATUS_DRAFT) fileName += $"_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}";
            fileName += ".pdf";
            IInvoicePdfServices invoicePdfServices = new InvoicePdfServices(_hostingEnvironment, configuration, logger, tenant.DBName);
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

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, tenant.DBName);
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
            result.Items = await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);
            result.Fields = await secondarySharePointGraphServices.GetSelectedFields(accessToken, sharePointSetting);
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

            IDBRepository<SharePointSetting> _sharePointSettingRepository = new DBRepository<SharePointSetting>(configuration, tenant.DBName);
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

            return await secondarySharePointGraphServices.GetFolderItems(id, accessToken, sharePointSetting);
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

        //[HttpPost]
        //[Route("create_invoice_from_order/{order_id}")]
        //public async Task<ActionResult<Invoice>> Create_Invoice(int order_id, bool include_hours_and_products, List<int> listOfOverviewIds,
        //    [FromServices] IInvoiceServices _invoiceServices)
        //{
        //    var invoice = await _invoiceServices.CreateInvoiceFromOrderOverview(order_id, include_hours_and_products, listOfOverviewIds);
        //    return invoice;
        //}

        //[HttpPost]
        //[Route("bulk_update_invoice_items/{id}")]
        //public async Task<ActionResult<InvoiceAndInvoiceItems>> BulkSave(
        //    [FromServices] IInvoiceServices invoiceServices,
        //    int id, InvoiceItemBulkSave items)
        //{
        //    return await invoiceServices.AddOrUpdateInvoiceItems(id, items);
        //}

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