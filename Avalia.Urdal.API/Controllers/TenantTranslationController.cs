using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.ReportServices.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class TenantTranslationController : ControllerBase
    {
        private readonly IDBRepository<Avalia.Urdal.DAL.Models.Translation> _dBRepository;
        private readonly IAuthServices _authServices;
        public TenantTranslationController(IDBRepository<Avalia.Urdal.DAL.Models.Translation> dBRepository,
            IAuthServices authServices)
        {
            _dBRepository = dBRepository;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<Avalia.Urdal.DAL.Models.Translation>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.OrderBy(x => x.SectionKey);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Avalia.Urdal.DAL.Models.Translation>> Get(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return obj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("bulk_save")]
        public async Task<ActionResult<bool>> BulkUpdate([FromBody] List<Avalia.Urdal.DAL.Models.Translation> list)
        {
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                {
                    if (list[i].Id != 0)
                    {
                        await _dBRepository.Update(list[i]);
                    }
                    else
                    {
                        await _dBRepository.Add(list[i]);
                    }
                }
            }
            return true;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] ITranslationsReportServices translationsReportServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!Directory.Exists(storagePath))
                    {
                        Directory.CreateDirectory(storagePath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(storagePath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }


                        await translationsReportServices.ImportTranslations(fullPath);
                    }
                }
            }
            return true;
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> Export([FromServices] ITranslationsReportServices translationsReportServices)
        {
            var filePath = await translationsReportServices.GenerateExcel();
            return Path.GetFileName(filePath);
        }
    }
}
