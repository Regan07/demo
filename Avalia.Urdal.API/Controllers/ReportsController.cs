using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ReportsController : ControllerBase
    {

        private readonly IUserStatusReportServices _userStatusReportServices;
        private readonly IAuthServices _authServices;
        public ReportsController(IUserStatusReportServices userStatusReportServices, IAuthServices authServices)
        {
            _userStatusReportServices = userStatusReportServices;
            _authServices = authServices;
        }


        [HttpPost]
        [Route("get_employee_status_report")]
        public async Task<IEnumerable<EmployeeStatusReportResult>> GetEmployeeStatusReport(
            EmployeeStatusReportFilter filter)
        {
            return await _userStatusReportServices.GetReport(filter);
        }

        [HttpPost]
        [Route("generate_xlsx_employee_status_report")]
        public async Task<ActionResult<string>> GetEmployeeStatusReportExcel(
            EmployeeStatusReportFilter filter)
        {

            string fileName = $"Rapport_Timeføring_{filter.StartDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{filter.TillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            return Path.GetFileName(await _userStatusReportServices.GenerateExcel(filter, fileName, _authServices.GetDomain()));
        }

        [HttpPost]
        [Route("share")]
        public async Task<bool> ShareReport(
            [FromServices] IConfiguration configuration,
            [FromServices] ISmtpMailboxServices smtpMailboxServices,
            [FromServices] IMailServices mailServices,
            [FromServices] IHtmlToPdfConverter htmlToPdfConverter,
            EmployeeStatusReportShareModel shareReportModel)
        {
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            string fileName = $"Rapport_Timeføring_{shareReportModel.StartDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}-{shareReportModel.TillDate.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture)}";
            if (shareReportModel.FileSendType == 1)//pdf only
            {
                string pdfFile = await htmlToPdfConverter.GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape, fileName, _authServices.GetDomain());
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 2)//only xlsx
            {
                string xlsxFile = await _userStatusReportServices.GenerateExcel(shareReportModel, fileName, _authServices.GetDomain());
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment.PhysicalPath = xlsxFile;
                attachments.Add(attachment);
            }
            else if (shareReportModel.FileSendType == 3)//both
            {
                string pdfFile = await htmlToPdfConverter.GeneratePdfReport(shareReportModel.Content, shareReportModel.IsLandscape, fileName, _authServices.GetDomain());
                AttachmentModel attachment = new AttachmentModel();
                attachment.OriginalFileName = Path.GetFileName(pdfFile);
                attachment.PhysicalPath = pdfFile;
                attachments.Add(attachment);
                string xlsxFile = await _userStatusReportServices.GenerateExcel(shareReportModel, fileName, _authServices.GetDomain());
                AttachmentModel attachment2 = new AttachmentModel();
                attachment2.OriginalFileName = Path.GetFileName(xlsxFile);
                attachment2.PhysicalPath = xlsxFile;
                attachments.Add(attachment2);
            }
            var _smtpConfiguration = await smtpMailboxServices.GetSmtpConfiguration();
            await mailServices.SendMail(_smtpConfiguration, _smtpConfiguration.From, shareReportModel.To, null, null, $"{configuration["SystemName"]} Timerrapport", string.Empty, attachments);
            return true;
        }

        [HttpPost]
        [Route("upload_report_to_dms/{order_id}")]
        public async Task<ActionResult<bool>> UploadRepotToDMS(
            [FromServices] IHtmlToPdfConverter htmlToPdfConverter,
            [FromServices] IDBRepository<Order> ordersRepository,
            [FromServices] IDocumentManagementServices documentManagementServices,
            int order_id, HtmlContentModel htmlContent)
        {
            var orderObj = await ordersRepository.GetById(order_id);
            if (orderObj == null)
            {
                return null;
            }
            string pdfFile = await htmlToPdfConverter.GeneratePdfReport(htmlContent.Content, htmlContent.IsLandscape, htmlContent.FileName, _authServices.GetDomain());
            var pathOrSharePointId = orderObj.SharePoint_Id;
            if (string.IsNullOrEmpty(pathOrSharePointId))
            {
                pathOrSharePointId = orderObj.AzureSharePath;
            }
            if (!string.IsNullOrEmpty(pathOrSharePointId))
            {
                await documentManagementServices.UploadFile(pathOrSharePointId, pdfFile, new Dictionary<string, object>());
            }

            return true;
        }


    }
}