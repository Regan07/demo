using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using AutoMapper;
using Avalia.Urdal.DTO;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class WebPagesController : ControllerBase
    {
        private readonly IAdminDBRepository<Tenant> _tenantsRepository;
        private readonly IAuthServices _authServices;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        public WebPagesController(IAdminDBRepository<Tenant> tenantsRepository,
            IAuthServices authServices,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager)
        {
            _tenantsRepository = tenantsRepository;
            _authServices = authServices;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
        }

        private void makeSureSuperAdmin()
        {
            var userName = _authServices.GetUserName();
            if (!Constants.SuperAdmins.Contains(userName))
            {
                throw new Exception("Unauthorized access!");
            }
        }

        [HttpGet("{tenant_id}")]
        public async Task<ActionResult<List<WebPage>>> Get(int tenant_id)
        {
            makeSureSuperAdmin();

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var allRecords = await dBRepository.GetAll();
            return allRecords.OrderBy(x => x.Is_Setting_Page ?? false).OrderBy(x => x.Order_No ?? 0).ToList();
        }

        [HttpPost("{tenant_id}")]
        public async Task<ActionResult<bool>> Post(
            int tenant_id,
            [FromServices] IMapper mapper,
            [FromBody] List<WebPage> models)
        {
            makeSureSuperAdmin();

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            foreach (var item in models)
            {
                if (item.Id != 0)
                {
                    await dBRepository.Update(item);
                }
                else
                {
                    Guid guid = Guid.NewGuid();
                    var uniqueId = guid.ToString();

                    var model = mapper.Map<WebPage>(item);
                    model.ModuleId = "custom-" + uniqueId;
                    model.Is_Custom = true;
                    await dBRepository.Add(model);
                }
            }

            return true;
        }

        [HttpPost]
        [Route("deletemenu/{tenant_id}/{id}")]
        public async Task<ActionResult<bool>> DeleteMenu(
            int tenant_id,
            int id)
        {
            makeSureSuperAdmin();

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var webPageObj = await dBRepository.GetById(id);
            if (webPageObj != null)
            {
                List<WebPage> menusToUpdate = (List<WebPage>)await dBRepository.GetMultiple(x => x.Parent_Id == webPageObj.Id);
                Dictionary<string, object> updateProperty = new Dictionary<string, object>();
                updateProperty.Add("Parent_Id", 0);
                var updatedChecklists = await dBRepository.UpdateMultiple(menusToUpdate, updateProperty);

                await dBRepository.Delete(webPageObj);
                return true;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import/{tenant_id}")]
        public async Task<ActionResult<bool>> ImportExcel(int tenant_id)
        {
            makeSureSuperAdmin();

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

                        await importFromExcel(fullPath, tenant_id);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
        }

        [HttpPost]
        [Route("export/{tenant_id}")]
        public async Task<string> Export(int tenant_id)
        {
            makeSureSuperAdmin();
            var filePath = await generateExcel(tenant_id);
            return Path.GetFileName(filePath);
        }


        private async Task<Tenant> getTenant(int tenantId)
        {
            var tenantObj = await _tenantsRepository.GetById(tenantId);
            if (tenantObj == null)
            {
                throw new Exception("No tenant is found");
            }
            return tenantObj;
        }

        private async Task<string> generateExcel(int tenant_id)
        {
            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var allRecords = await dBRepository.GetAll();
            var menusList = allRecords.OrderBy(x => x.Is_Setting_Page ?? false).OrderBy(x => x.Order_No ?? 0).ToList();

            var menuListGroupedByPWA = menusList.GroupBy(x => x.Is_Mobile_Page == true);

            //var records = await _translationRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + "Web_Menus_Sheet_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            List<string> _defaultLanguages = Constants.DEFAULT_LANGUAGES;

            IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.LanguageOptions))
            {
                _defaultLanguages = JsonConvert.DeserializeObject<List<string>>(systemConfig.LanguageOptions);
            }
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 0;
                var columnIndex = 0;

                row++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Icon";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Path";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Is Mobile Page";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Is Active";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                columnIndex++;
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Position";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;

                if (_defaultLanguages.Contains("en"))
                {
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "En";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                }

                if (_defaultLanguages.Contains("no"))
                {
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "No";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                }

                if (_defaultLanguages.Contains("po"))
                {
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Po";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                }

                if (_defaultLanguages.Contains("sw"))
                {
                    columnIndex++;
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Sw";
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                }

                foreach (var menus in menuListGroupedByPWA)
                {
                    bool isMobilePage = false;
                    var records = menus.ToList();
                    if (records.FirstOrDefault().Is_Mobile_Page == true) isMobilePage = true;


                    foreach (var record in records)
                    {
                        row++;
                        columnIndex = 0;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Id;

                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Icon;

                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Path;

                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = isMobilePage ? true : false;

                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.IsEnabled ? true : false;

                        columnIndex++;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Order_No;

                        if (_defaultLanguages.Contains("en"))
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Name_EN;
                        }

                        if (_defaultLanguages.Contains("no"))
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Name_NO;
                        }

                        if (_defaultLanguages.Contains("po"))
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Name_PO;
                        }
                        if (_defaultLanguages.Contains("sw"))
                        {
                            columnIndex++;
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = record.Name_SW;
                        }

                    }

                }

                for (int i = 2; i <= _defaultLanguages.Count + 5; i++)
                {
                    worksheet.Column(i).Width = 30;
                }

                package.Save(); //Save the workbook.
            }

            return filePath;
        }

        private async Task importFromExcel(string filePath, int tenant_id)
        {
            var webPages = await ExtractDataFromXlsx(filePath, tenant_id);
            await importWebMenus(webPages, tenant_id);
        }

        private async Task<List<WebPage>> ExtractDataFromXlsx(string filePath, int tenant_id)
        {
            List<WebPage> models = new List<WebPage>();
            FileInfo file = new FileInfo(filePath);

            List<string> _defaultLanguages = Constants.DEFAULT_LANGUAGES;

            var tenantObj = await getTenant(tenant_id);
            IDBRepository<SystemConfiguration> systemConfigurationRepository = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);
            var systemConfig = await systemConfigurationRepository.GetSingle(x => x.Id != 0);
            if (systemConfig != null && !string.IsNullOrEmpty(systemConfig.LanguageOptions))
            {
                _defaultLanguages = JsonConvert.DeserializeObject<List<string>>(systemConfig.LanguageOptions);
            }

            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1;//start from the 2nd row



                while (read)
                {
                    row++;
                    WebPage model = new WebPage();
                    var columnIndex = 0;
                    {
                        // Id
                        var id = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        int number = 0;
                        if (int.TryParse(id, out number))
                        {
                            model.Id = number;
                        }
                    }
                    if (model.Id > 0)
                    {
                        columnIndex++;
                        model.Icon = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        
                        columnIndex++;
                        model.Path = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        
                        columnIndex++;
                        model.Is_Mobile_Page = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        
                        columnIndex++;
                        model.IsEnabled = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        
                        columnIndex++;
                        model.Order_No = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        
                        if (_defaultLanguages.Contains("en"))
                        {
                            columnIndex++;
                            model.Name_EN = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        }

                        if (_defaultLanguages.Contains("no"))
                        {
                            columnIndex++;
                            model.Name_NO = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        }

                        if (_defaultLanguages.Contains("po"))
                        {
                            columnIndex++;
                            model.Name_PO = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        }
                        if (_defaultLanguages.Contains("sw"))
                        {
                            columnIndex++;
                            model.Name_SW = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        }
                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                }
            }
            return models;
        }

        private async Task importWebMenus(List<WebPage> webPages, int tenant_id)
        {
            var tenantObj = await getTenant(tenant_id);
            IDBRepository<WebPage> dBRepository = new DBRepository<WebPage>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenantObj);

            var existingObjs = await dBRepository.GetAll();

            foreach (var item in webPages)
            {
                var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                if (existingObj != null)
                {
                    existingObj.Name_EN = item.Name_EN;
                    existingObj.Name_NO = item.Name_NO;
                    existingObj.Name_PO = item.Name_PO;
                    existingObj.Name_SW = item.Name_SW;
                    existingObj.Order_No = item.Order_No;
                    existingObj.IsEnabled = item.IsEnabled;

                    existingObj = await dBRepository.Update(existingObj);
                }
            }
        }



    }
}
