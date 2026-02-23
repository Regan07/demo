using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Translation = Avalia.Urdal.DAL.Models.Translation;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class RefrigerantsController : ControllerBase
    {
        private readonly IRefrigerantServices _services;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Translation> _translationsRepository;
        public RefrigerantsController(
            IRefrigerantServices services,
            IAuthServices authServices,
            IDBRepository<Translation> translationsRepository)
        {
            _services = services;
            _authServices = authServices;
            _translationsRepository = translationsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<Refrigerant>> Get()
        {
            var result = await _services.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Refrigerant>> Get(int id)
        {
            var obj = await _services.GetById(id);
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
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<Refrigerant> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<Refrigerant>> GetActive(MultipleIntIds ids)
        {
            return await _services.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<Refrigerant>> Post(Refrigerant obj)
        {
            var newObj = await _services.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Refrigerant>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _services.GetById(id);
            if (obj != null)
            {
                var newObj = await _services.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import")]
        public async Task<ActionResult<bool>> ImportEquipmentTypes()
        {
            var files = Request.Form.Files;
            if (files != null && files.Any())
            {
                for (int i = 0; i < files.Count; i++)
                {
                    var file = files[i];
                    string storagePath = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
                    if (!System.IO.Directory.Exists(storagePath))
                    {
                        System.IO.Directory.CreateDirectory(storagePath);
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

                        var refrigerants = extractRefrigerantsFromExcel(fullPath);
                        await importRefrigerants(refrigerants);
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
        [Route("export")]
        public async Task<string> ExportXlsx()
        {

            var filePath = await exportRefrigerantsAsXlsx();
            return Path.GetFileName(filePath);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _services.GetById(id);
            if (obj != null)
            {
                return await _services.Delete(obj);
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
                return await _services.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<string> exportRefrigerantsAsXlsx()
        {
            string dbName = _authServices.GetDbName();
            int userId = _authServices.GetUserId();
            string lang = _authServices.GetSystemLang();

            var allRefrigerants = await _services.GetAll();
            var translations = await _translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath(_authServices.GetDomain());
            string filePath = tempDir + $"Refrigerant_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 1;
                int columnIndex = 0;

                //headers
                // A
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // B
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.name", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // C
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.GWP", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // F
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isDefault", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (allRefrigerants != null && allRefrigerants.Any())
                {
                    // Populate data rows
                    foreach (var refrigerant in allRefrigerants)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.Name ?? string.Empty;
                        columnIndex++;

                        // C - GWP
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.GWP?.ToString() ?? string.Empty;
                        columnIndex++;

                        // E - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // F - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.IsDefault?.ToString() ?? "False";
                        columnIndex++;
                    }
                }

                // Auto-fit columns
                for (int i = 1; i <= columnIndex; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        private List<Refrigerant> extractRefrigerantsFromExcel(string filePath)
        {
            List<Refrigerant> models = new List<Refrigerant>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 1; // Start from row 2 (skip header)

                while (read)
                {
                    row++;
                    var name = cells[$"B{row}"].Text;
                    if (!string.IsNullOrEmpty(name))
                    {
                        Refrigerant model = new Refrigerant();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);

                        model.Name = name;

                        model.GWP = CommonHelper.ParseStringToDecimal(cells[$"C{row}"].Text);

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);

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

        private async Task importRefrigerants(List<Refrigerant> refrigerants)
        {
            var existingObjs = await _services.GetAll();

            foreach (var item in refrigerants)
            {
                var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                if (existingObj == null) existingObj = new Refrigerant();
                    
                existingObj.Name = item.Name;
                existingObj.GWP = item.GWP;
                existingObj.IsActive = item.IsActive;
                existingObj.IsDefault = item.IsDefault;
                    
                if (existingObj.Id == 0)
                {
                    await _services.Add(existingObj);
                }
                else
                {
                    await _services.Update(existingObj);
                }
            }
        }

    }
}