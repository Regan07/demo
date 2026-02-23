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
        private readonly IAuthServices _authServices;
        public CertificatesController(IDBRepository<Certificate> dbRepository,
            IDBRepository<Customer> customerRepository,
            IDBRepository<Order> orderRepository,
            IConfiguration configuration,
            IAuthServices authServices)
        {
            _dbRepository = dbRepository;
            _customerRepository = customerRepository;
            _orderRepository = orderRepository;
            _configuration = configuration;
            _authServices = authServices;
        }

        [HttpGet("{id}")] //order id
        public async Task<ActionResult<CertificateViewModel>> Get(int id,
            [FromServices] ICertificateServices certificateServices)
        {
            return await certificateServices.GetCertificateData(id);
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

            model = await certificateServices.GetOrderDataOnCertificate(certObj.OrderId, model);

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
            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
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
        public async Task<ActionResult<string>> GeneratePdf(int order_id,
            [FromBody] List<CertificateProductViewModel> products,
            [FromServices] ICertificateServices certificateServices)
        {
            var getOrder = await _orderRepository.GetSingle(x => x.Id == order_id);
            string orderNumber = string.Empty;
            if (getOrder != null) orderNumber = getOrder.Number.ToString();

            string htmlContent = await certificateServices.GenerateCertificateContent(order_id, "no", products);
            return Path.GetFileName(certificateServices.GeneratePdfReport(htmlContent, orderNumber));
        }

        [HttpPost]
        [Route("share/{order_id}")]
        public async Task<ActionResult<bool>> Share(int order_id, ShareCertificate share,
            [FromServices] ICertificateServices certificateServices)
        {
            return await certificateServices.ShareCertificate(order_id, share);
        }
    }
}
