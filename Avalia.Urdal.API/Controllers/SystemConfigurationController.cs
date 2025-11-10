using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using System.Collections.Generic;
using Avalia.Urdal.DAL;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class SystemConfigurationController : ControllerBase
    {
        private readonly IDBRepository<SystemConfiguration> _dbRepository;

        public SystemConfigurationController(IDBRepository<SystemConfiguration> dbRepository)
        {
            _dbRepository = dbRepository;
        }

        [HttpGet]
        public async Task<ActionResult<SystemConfigViewModel>> Get(
            [FromServices] IAdminDBRepository<Tenant> adminDBRepository,
            [FromServices] IDBRepository<InvoiceSetting> invoiceSettingsRepository,
            [FromServices] IAuthServices authServices,
            [FromServices] IMapper mapper
            )
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);
            if (record == null)
            {
                record = new SystemConfiguration();
            }

            var viewModel = mapper.Map<SystemConfigViewModel>(record);

            var domain = authServices.GetDomain();
            var tenantObj = await adminDBRepository.GetSingle(x => x.Domain == domain);
            if (tenantObj != null)
            {
                viewModel.NotUsingSharePoint = tenantObj.NotUsingSharePoint;
                viewModel.HaveOutlookEventSync = tenantObj.HaveOutlookEventSync;
            }

            var invoiceSettingObj = await invoiceSettingsRepository.GetSingle(x => x.Id != 0);
            if (invoiceSettingObj != null)
            {
                viewModel.DefaultPaymentTerm = invoiceSettingObj.DefaultPaymentTerm;
            }
            return viewModel;
        }

        [HttpPost]
        public async Task<ActionResult<SystemConfiguration>> Post(SystemConfiguration model)
        {
            var record = await _dbRepository.GetSingle(x => x.Id != 0);

            if (record == null)
            {
                record = model;
                return await _dbRepository.Add(record);
            }
            else
            {
                model.Id = record.Id;
                return await _dbRepository.Update(model);
            }
        }

        [HttpPost]
        [Route("partial_update")]
        public async Task<ActionResult<SystemConfiguration>> Patch([FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dbRepository.GetSingle(x => x.Id != 0);

            if (obj == null)
            {
                return NotFound();
            }

            var newObj = await _dbRepository.Update(obj, parameters);
            return newObj;
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("upload_logo")]
        public async Task<ActionResult<SystemConfiguration>> Upload(
            [FromServices] IConfiguration _configuration)//user id
        {
            string filePath = null;
            var files = Request.Form.Files;
            var existingObj = await _dbRepository.GetSingle(x => x.Id != 0);
            if (existingObj == null) existingObj = new SystemConfiguration();

            if (files != null && files.Count > 0)
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string folderName = Constants.TENANT_LOGOS_PATH;
                    string webRootPath = _configuration["FilesStorageLocation"];
                    string newPath = Path.Combine(webRootPath, folderName);
                    if (!Directory.Exists(newPath))
                    {
                        Directory.CreateDirectory(newPath);
                    }
                    if (file.Length > 0)
                    {
                        string fileName = ContentDispositionHeaderValue.Parse(file.ContentDisposition).FileName.Trim('"');
                        string newFileName = Guid.NewGuid() + Path.GetExtension(fileName);
                        string fullPath = Path.Combine(newPath, newFileName);
                        using (var stream = new FileStream(fullPath, FileMode.Create))
                        {
                            await file.CopyToAsync(stream);
                        }
                        filePath = $"{folderName}/{newFileName}";
                        if (file.Name.StartsWith("app_logo"))
                        {
                            existingObj.Logo = filePath;
                        }
                        //else if (file.Name.StartsWith("certification_logo"))
                        //{
                        //    existingObj.Certification_Logo = filePath;
                        //}
                        else if (file.Name.StartsWith("membership_logo"))
                        {
                            existingObj.Membership_Logo = filePath;
                        }
                    }
                }
            }
            if (existingObj.Id > 0)
            {
                return await _dbRepository.Update(existingObj);
            }
            else
            {
                return await _dbRepository.Add(existingObj);
            }
        }

        [HttpGet]
        [Route("get_all_time_zones")]
        public ActionResult<List<TimeZoneModel>> GetTimeZones()
        {
            List<TimeZoneModel> result = new List<TimeZoneModel>();
            var timeZones = TimeZoneInfo.GetSystemTimeZones();
            foreach (var item in timeZones)
            {
                TimeZoneModel timeZoneModel = new TimeZoneModel();
                timeZoneModel.StandardName = item.StandardName;
                timeZoneModel.DisplayName = item.DisplayName;
                result.Add(timeZoneModel);
            }
            return result;
        }

    }
}
