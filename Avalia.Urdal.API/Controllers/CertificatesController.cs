using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Shark.PdfConvert;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class CertificatesController : ControllerBase
    {
        private readonly IDBRepository<Certificate> _dbRepository;
        private readonly IDBRepository<Customer> _customerRepository;
        private readonly IDBRepository<Order> _orderRepository;
        private readonly IConfiguration _configuration;
        public CertificatesController(IDBRepository<Certificate> dbRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration)
        {
            _dbRepository = dbRepository;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _configuration = configuration;
        }

        [HttpGet("{id}")] //order id
        public async Task<ActionResult<CertificateViewModel>> Get(int id,
            [FromServices] ICertificateServices certificateServices)
        {
            var certObj = await _dbRepository.GetSingle(x => x.OrderId == id);
            if (certObj == null)
            {
                return new CertificateViewModel();
            }
            CertificateViewModel model = new CertificateViewModel();
            model.Date = certObj.Date;
            model.Id = certObj.Id;
            model.OrderId = certObj.OrderId;
            model.Supplier = certObj.Supplier;

            var getOrder = await _orderRepository.GetSingle(x => x.Id == certObj.OrderId);
            if (getOrder != null)
            {
                model.OrderNumber = getOrder.Number.ToString();
                var getCustomer = await _customerRepository.GetSingle(x => x.Id == getOrder.CustomerId);
                if (getCustomer != null)
                {
                    model.CustomerName = getCustomer.Name;
                    model.CustomerLang = getCustomer.Language;
                }
            }

            if (certObj.Number == null)
            {
                certObj.Number = await certificateServices.CreateCertNumber();
                await _dbRepository.Update(certObj);
            }
            model.Number = certObj.Number;
            return model;
        }

        [HttpPost]
        [Route("recreate/{id}")]
        public async Task<ActionResult<CertificateViewModel>> Recreate(
            [FromServices] ICertificateServices certificateServices,
            [FromServices] IDBRepository<CertificateProduct> certProductRepo,
            int id)//order id
        {
            //delete the current cert and lines
            var certObj = await _dbRepository.GetSingle(x => x.OrderId == id);
            if (certObj != null)
            {
                var certLines = await certProductRepo.GetMultiple(x => x.CertificateId == certObj.Id);
                foreach (var item in certLines)
                {
                    await certProductRepo.Delete(item);
                }
                await _dbRepository.Delete(certObj);
            }

            //create new one
            certObj = await certificateServices.CreateNew(id);

            CertificateViewModel model = new CertificateViewModel();
            model.Date = certObj.Date;
            model.Id = certObj.Id;
            model.OrderId = certObj.OrderId;
            model.Supplier = certObj.Supplier;
            model.Number = certObj.Number;

            var getOrder = await _orderRepository.GetSingle(x => x.Id == certObj.OrderId);
            if (getOrder != null)
            {
                model.OrderNumber = getOrder.Number.ToString();
                var getCustomer = await _customerRepository.GetSingle(x => x.Id == getOrder.CustomerId);
                if (getCustomer != null)
                {
                    model.CustomerName = getCustomer.Name;
                    model.CustomerLang = getCustomer.Language;
                }
            }
            return model;
        }


        [HttpPut("{id}")]
        public async Task<ActionResult<Certificate>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dbRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                var newObj = await _dbRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpGet]
        [Route("download")]
        public async Task<IActionResult> Download(string fileName)//file name
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + fileName;
            if (!System.IO.File.Exists(filePath))
            {
                return Content("File not exists!");
            }

            var memory = new MemoryStream();
            using (var stream = new FileStream(filePath, FileMode.Open))
            {
                await stream.CopyToAsync(memory);
            }
            memory.Position = 0;
            string mimeType = MimeTypeMap.GetMimeType(Path.GetExtension(filePath));
            return File(memory, mimeType, Path.GetFileName(filePath));
        }

        [HttpPost]
        [Route("generate_pdf/{order_id}")]
        public async Task<ActionResult<string>> GeneratePdf(HtmlContentModel htmlContent, int order_id)
        {
            var getOrder = await _orderRepository.GetSingle(x => x.Id == order_id);
            string orderNumber = string.Empty;
            if (getOrder != null) orderNumber = getOrder.Number.ToString();
            return Path.GetFileName(GeneratePdfReport(htmlContent.Content, orderNumber));
        }

        [HttpPost]
        [Route("share/{order_id}")]
        public async Task<ActionResult<bool>> Share([FromServices] ISmtpConfiguration _smtpConfiguration,
            [FromServices] IDBRepository<Order> orderRepo,
            [FromServices] IDBRepository<Contact> contactsRepo,
            int order_id,
            ShareCertificate share)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + share.FileName;
            if (!System.IO.File.Exists(filePath))
            {
                return false;
            }
            List<AttachmentModel> attachments = new List<AttachmentModel>();
            AttachmentModel attachment = new AttachmentModel();
            attachment.OriginalFileName = Path.GetFileName(filePath);
            if (!string.IsNullOrEmpty(share.VisibleFileName))
            {
                attachment.OriginalFileName = share.VisibleFileName;
            }

            attachment.PhysicalPath = filePath;
            attachments.Add(attachment);
            string body = string.Empty;
            if (!string.IsNullOrEmpty(share.Body))
            {
                body = share.Body;
            }

            if (share.Share_To_Defined_Customers)
            {
                var orderObj = await orderRepo.GetSingle(x => x.Id == order_id);
                if (orderObj != null)
                {
                    var contacts = await contactsRepo.GetMultiple(x => x.Customer_Id == orderObj.CustomerId && x.Email != null
                                    && x.Receive_Certificate != null && (bool)x.Receive_Certificate);
                    if (contacts != null)
                    {
                        share.To = new List<string>();
                        share.Bcc = new List<string>();
                        share.Cc = new List<string>();
                        foreach (var item in contacts)
                        {
                            if (!string.IsNullOrEmpty(item.Email))
                            {
                                share.To.Add(item.Email);
                            }
                        }
                    }
                }
            }

            MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, share.To, share.Cc, share.Bcc, share.Subject, body, attachments);
            return true;
        }

        private string GeneratePdfReport(string content, string orderNumber)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"certificate_{orderNumber}.pdf";

            string htmlContent = CommonHelper.Base64Decode(content);
            PdfConvert.Convert(new PdfConversionSettings
            {
                // Title = $"{_configuration["SystemName"]} Rapport",
                Title = Path.GetFileNameWithoutExtension(filePath),
                Content = htmlContent,
                OutputPath = filePath,
                Margins = new PdfPageMargins() { Top = 18 },
                PdfToolPath = _configuration["WkHtmlExePath"]
            });

            return filePath;
        }
    }
}
