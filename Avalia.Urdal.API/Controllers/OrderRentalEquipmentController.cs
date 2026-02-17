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
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Shark.PdfConvert;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class OrderRentalEquipmentController : ControllerBase
    {
        private readonly IConfiguration _configuration;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<OrderRentalEquipment> _commonManipulations;
        private readonly IDBRepository<OrderEquipment> _orderEquipmentManipulations;
        private readonly IDBRepository<RentalPauseAndResume> _rentalResumeAndPauseRepository;
        private readonly IDBRepository<Translation> _translationRepository;
        private readonly IDBRepository<CommonSetting> _commonSettingRepository;
        private readonly IOrderRentalEquipmentServices _orderRentalEquipmentServices;
        public OrderRentalEquipmentController(
            IConfiguration configuration,
            IAuthServices authServices,
            IDBRepository<OrderRentalEquipment> commonManipulations,
            IDBRepository<OrderEquipment> orderEquipmentManipulations,
            IDBRepository<RentalPauseAndResume> rentalResumeAndPauseRepository,
            IDBRepository<Translation> translationRepository,
            IDBRepository<CommonSetting> commonSettingRepository,
            IOrderRentalEquipmentServices orderRentalEquipmentServices)
        {
            _configuration = configuration;
            _authServices = authServices;
            _commonManipulations = commonManipulations;
            _orderEquipmentManipulations = orderEquipmentManipulations;
            _rentalResumeAndPauseRepository = rentalResumeAndPauseRepository;
            _translationRepository = translationRepository;
            _commonSettingRepository = commonSettingRepository;
            _orderRentalEquipmentServices = orderRentalEquipmentServices;
        }

        [HttpGet]
        public async Task<IEnumerable<OrderRentalEquipment>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Get(int id)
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
        [Route("is_rental_having_pending_approval/{id}")]
        public async Task<ActionResult<bool>> IsRentalHavingPendingApproval(
            [FromServices] IDBRepository<OrderRentalApproval> orderRentalApprovalRepository,
            int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var approvalObjOfCurrentEquipment = await orderRentalApprovalRepository.GetSingle(x => x.OrderRentalEquipmentId == obj.Id && !x.IsApproved);
                if (approvalObjOfCurrentEquipment != null)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }

        [HttpPost]
        [Route("is_rental_having_invoiced_orderlines")]
        public async Task<ActionResult<bool>> IsHavingInvoicedOrderlines(
            [FromServices] IDBRepository<OrderOverview> orderOverviewRepository,
            MultipleIntIds ids)
        {
            if (ids != null && ids.ids != null && ids.ids.Count > 0)
            {
                ids.ids = ids.ids.Where(x => x != 0).ToList();
                var invoicedRowsCount = await orderOverviewRepository.GetTotalCount(x => ids.ids.Contains(x.EquipmentRentalId ?? 0) && x.Invoice_Id != null && x.Invoice_Id > 0);
                if (invoicedRowsCount > 0)
                {
                    return true;
                }
            }
            return false;
        }

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<OrderRentalEquipment> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<OrderRentalEquipment>> Post(OrderRentalEquipment obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            return newObj;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<OrderEquipmentRental>>> PaginateAndFilter(
            [FromServices] IDBProcedureRepository dBProcedureRepository,
            OrderEquipmentRentalPaginationRequest paginationRequest)
        {
            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;
            if (length <= 0) length = Int32.MaxValue;
            int offset = (start * length) - length;
            if (offset < 0)
            {
                offset = 0;
            }

            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@search", paginationRequest.search);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", paginationRequest.rowsPerPage);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", paginationRequest.descending);
            parameters.Add("@orderid", paginationRequest.OrderId);

            parameters.Add("@rentstart_from", paginationRequest.RentStart_From);
            parameters.Add("@rentstart_till", paginationRequest.RentStart_Till);

            parameters.Add("@rentend_from", paginationRequest.RentEnd_From);
            parameters.Add("@rentend_till", paginationRequest.RentEnd_Till);

            parameters.Add("@rentalinvoicetype", paginationRequest.RentalInvoiceType);

            PaginationResponse<OrderEquipmentRental> todoPaginationResult = new PaginationResponse<OrderEquipmentRental>();
            todoPaginationResult.items = await dBProcedureRepository.PaginateOrderEquipmentRental(parameters);
            todoPaginationResult.total = todoPaginationResult.items != null && todoPaginationResult.items.Count() > 0 ? (int)todoPaginationResult.items.FirstOrDefault().Total : 0;
            return todoPaginationResult;
        }

        [HttpPost]
        [Route("rental_with_products")]
        public async Task<ActionResult<OrderRentalEquipment>> BulkSave(OrderRentalEquipment obj)
        {
            if (obj == null) return null;
            return await _orderRentalEquipmentServices.SaveRentalWithRentalProducts(obj);
        }

        [HttpPost]
        [Route("get_rental_report")]
        public async Task<IEnumerable<OrderRentalEquipmentReportResult>> GetReport(OrderRentalEquipmentReportFilter filter)
        {
            return await _orderRentalEquipmentServices.GetReport(filter);
        }

        [HttpPost]
        [Route("get_rental_excel_report")]
        public async Task<ActionResult<string>> GenerateXlsxReport(OrderRentalEquipmentReportFilter filter)
        {
            var results = await _orderRentalEquipmentServices.GetReport(filter);
            return Path.GetFileName(await GenerateReportExcel(results));
        }

        [HttpPost]
        [Route("share_rental_report")]
        public async Task<ActionResult<bool>> ShareReport(
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            OrderRentalEquipmentReportsShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();

            string pdfFileName = "Utleierapport_" + DateTime.Now.ToString("dd.MM.yyyy.HH.mm.ss") + ".pdf";
            string pdfTitle = $"{_configuration["SystemName"]} Utleierapport";

            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                var results = await _orderRentalEquipmentServices.GetReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = CommonHelper.GeneratePdf(_configuration, shareReportModel.Content, _authServices.GetDomain(), shareReportModel.IsLandscape, pdfFileName, pdfTitle);
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                var results = await _orderRentalEquipmentServices.GetReport(shareReportModel);
                string xlsxFile = await GenerateReportExcel(results);
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();

            string body = string.Empty;
            string subject = $"{_configuration["SystemName"]} Utleierapport";
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, subject, body, attachments);
            return true;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<OrderRentalEquipment>> Put(
            int id, [FromBody] Dictionary<string, object> parameters, bool shouldRecreateApproval = false)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);

                await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(newObj, shouldRecreateApproval);

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("pause/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Pause(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id, DateTime? PausedOn)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.IsPaused = true;
                await _commonManipulations.Update(obj);
                RentalPauseAndResume rentalPauseAndResume = new RentalPauseAndResume();
                rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                if (PausedOn != null)
                {
                    rentalPauseAndResume.PausedOn = (DateTime)PausedOn;
                }
                else
                {
                    rentalPauseAndResume.PausedOn = DateTime.Now;
                }
                rentalPauseAndResume.PausedBy = authServices.GetUserId();
                return await rentalPauseAndResumeRepository.Add(rentalPauseAndResume);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("resume/{id}")]
        public async Task<ActionResult<RentalPauseAndResume>> Resume(
            [FromServices] IDBRepository<RentalPauseAndResume> rentalPauseAndResumeRepository,
            [FromServices] IAuthServices authServices,
            int id, DateTime? ResumedOn)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                obj.IsPaused = false;
                await _commonManipulations.Update(obj);
                RentalPauseAndResume rentalPauseAndResume = await rentalPauseAndResumeRepository.GetSingle(x => x.OrderRentalEquipmentId == obj.Id && x.ResumedOn == null);
                if (rentalPauseAndResume != null)
                {
                    rentalPauseAndResume.OrderRentalEquipmentId = obj.Id;
                    if (ResumedOn != null)
                    {
                        rentalPauseAndResume.ResumedOn = (DateTime)ResumedOn;
                    }
                    else
                    {
                        rentalPauseAndResume.ResumedOn = DateTime.Now;
                    }
                    rentalPauseAndResume.ResumedBy = authServices.GetUserId();
                    return await rentalPauseAndResumeRepository.Update(rentalPauseAndResume);
                }
                else
                {
                    return NotFound();
                }
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                await _commonManipulations.Delete(obj);

                await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(obj, true);
                return true;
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
                var allEquipments = await _orderEquipmentManipulations.GetAll();
                // Delete it's OrderEquipment Relation
                foreach (var id in ids.ids)
                {
                    var orderRentalEquipment = await _commonManipulations.GetById(id);
                    if (orderRentalEquipment != null)
                    {
                        await _orderRentalEquipmentServices.DeleteApprovalAndOrderoverviews(orderRentalEquipment, true);

                        await _commonManipulations.Delete(orderRentalEquipment);

                        //check if there is same equipment on the rental of this order, if yes, then dont delete the relation
                        var otherRentalRecordsForSameEquipment = await _commonManipulations.GetMultiple(x => x.OrderId == orderRentalEquipment.OrderId && x.EquipmentId == orderRentalEquipment.EquipmentId);
                        if (otherRentalRecordsForSameEquipment == null || otherRentalRecordsForSameEquipment.Count() == 0)
                        {
                            var orderEquipments = allEquipments.Where(x => x.Equipment_Id == orderRentalEquipment.EquipmentId && x.Order_Id == orderRentalEquipment.OrderId);
                            if (orderEquipments != null)
                            {
                                var orderEquipmentIds = orderEquipments.Select(x => x.Id).ToList();
                                if (orderEquipmentIds == null) orderEquipmentIds = new List<int>();
                                await _orderEquipmentManipulations.DeleteMultiple(x => orderEquipmentIds.Contains(x.Id));
                            }
                        }
                    }
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<string> GenerateReportExcel(IEnumerable<OrderRentalEquipmentReportResult> records)
        {
            string reportName = "Utleierapport_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + reportName;//
            FileInfo file = new FileInfo(filePath);

            var lang = _authServices.GetSystemLang();


            var translations = await _translationRepository.GetAll();

            var commonSetting = await _commonSettingRepository.GetSingle(x => x.Id > 0);
            var reportLogoUrl = string.Empty;
            if (commonSetting != null && !string.IsNullOrEmpty(commonSetting.Report_Logo))
            {
                reportLogoUrl = commonSetting.Report_Logo;
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;

                if (!string.IsNullOrEmpty(reportLogoUrl))
                {
                    var imagePath = await CommonHelper.SaveImageFromUrl(reportLogoUrl, _authServices.GetDomain());
                    if (System.IO.File.Exists(imagePath))
                    {
                        var fileInfo = new FileInfo(imagePath);
                        Image img = Image.FromFile(imagePath);

                        decimal height = 100;
                        decimal width = (img.Width / img.Height) * height;
                        ExcelPicture pic = worksheet.Drawings.AddPicture("img", fileInfo);

                        pic.AdjustPositionAndSize();
                        pic.SetPosition(1, 1);
                        pic.SetSize((int)width, (int)height);
                        row = 5;
                    }
                }

                row++;
                var columnIndex = 0;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.sno", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex = columnIndex + 1;

                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.fabricate", lang, translations) + " / " + TranslationHelper.GetTextByTranslationKey("message.equipment.model", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.type", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.layout.order", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.customer", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.rentStart", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.rentEnd", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.rental.rentalPeriod", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.rentalInvoiceType", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.invoice.days", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.price", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.priceOnTime", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex = columnIndex + 1;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.total", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                foreach (var item in records)
                {
                    row++;
                    columnIndex = 0;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_Serial_Number;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_Machine;

                    columnIndex += 1;
                    var equipmentFabircateValues = new List<string>() { item.Equipment_Fabricate, item.Equipment_Model };
                    var equipmentFabircateValuesString = string.Join(" / ", equipmentFabircateValues.Where(x => !string.IsNullOrEmpty(x)).Select(x => x.ToString()));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentFabircateValuesString;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Equipment_Type;

                    columnIndex += 1;
                    var orderValues = new List<string>() { item.Order_Number != null && item.Order_Number > 0 ? item.Order_Number.ToString() : string.Empty, item.Order_Name };
                    var orderValuesString = string.Join(" - ", orderValues.Where(x => !string.IsNullOrEmpty(x)).Select(x => x.ToString()));
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = orderValuesString;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ReportStartDate != null ? item.ReportStartDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.ReportEndDate != null ? item.ReportEndDate.Value.ToString("dd.MM.yyyy") : string.Empty;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.RentalPeriod != null ? item.RentalPeriod : string.Empty;

                    columnIndex += 1;
                    var rentalInvoiceTypeText = string.Empty;
                    if (!string.IsNullOrEmpty(item.RentalInvoiceType))
                    {
                        if (item.RentalInvoiceType == "advance_invoicing")
                        {
                            rentalInvoiceTypeText = "Forskuddsfakturering";
                        }
                        else if (item.RentalInvoiceType == "post_payment_invoicing")
                        {
                            rentalInvoiceTypeText = "Etterskuddsvis fakturering";
                        }
                    }
                    else
                    {
                        rentalInvoiceTypeText = "Etterskuddsvis fakturering"; // Default to post_payment_invoicing
                    }
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = rentalInvoiceTypeText;

                    columnIndex += 1;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.RentalDays != null ? item.RentalDays : string.Empty;


                    columnIndex += 1;
                    {
                        var value = Math.Round(item.PricePerRental ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.PriceOneTime ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }

                    columnIndex += 1;
                    {
                        var value = Math.Round(item.Total ?? 0, 2, MidpointRounding.AwayFromZero);
                        if (value != 0)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = value;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Numberformat.Format = "# ###.00";
                        }
                    }
                }

                row++;
                var sumCell = worksheet.Cells[$"A{row}:{Constants.EXCEL_COLUMNS[columnIndex]}{row}"];
                Color colFromHexForSum = ColorTranslator.FromHtml("#ffbac0");//#40e0d0
                sumCell.Style.Fill.PatternType = ExcelFillStyle.Solid;
                sumCell.Style.Fill.BackgroundColor.SetColor(colFromHexForSum);
                sumCell.Style.Font.Bold = true;
                
                worksheet.Cells[$"L{row}"].Value = records.Sum(x => x.PricePerRental ?? 0);
                worksheet.Cells[$"L{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"M{row}"].Value = records.Sum(x => x.PriceOneTime ?? 0);
                worksheet.Cells[$"M{row}"].Style.Numberformat.Format = "# ###.00";

                worksheet.Cells[$"N{row}"].Value = records.Sum(x => x.Total ?? 0);
                worksheet.Cells[$"N{row}"].Style.Numberformat.Format = "# ###.00";

                for (int i = 1; i <= columnIndex + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }


                package.Save();
            }
            return filePath;
        }
    }
}
