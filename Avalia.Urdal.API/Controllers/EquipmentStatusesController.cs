using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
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
    public class EquipmentStatusesController : ControllerBase
    {
        private readonly IDBRepository<EquipmentStatusList> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Translation> _translationsRepository;
        public EquipmentStatusesController(IDBRepository<EquipmentStatusList> commonManipulations,
                IAuthServices authServices,
                IDBRepository<Translation> translationsRepository)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
            _translationsRepository = translationsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentStatusList>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result.OrderBy(x => x.Name).ToList();
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentStatusList>> Get(int id)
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

        [HttpPost]
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<EquipmentStatusList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentStatusList>> Post(EquipmentStatusList obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentStatusList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var newObj = await _commonManipulations.Update(obj, parameters);
                await UpdateDefaultListItem(newObj);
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
                    string storagePath = CommonHelper.GetTempFolderPath();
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

                        var equipmentStatusList = extractEquipmentStatusListFromExcel(fullPath);
                        await importEquipmentStatusList(equipmentStatusList);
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
        public async Task<string> ExportXlsx(
            [FromServices] IEquipmentHangfireServices _equipmentHangfireServices,
            [FromServices] IAuthServices authServices)
        {

            var filePath = await exportEquipmentStatusListAsXlsx();
            return Path.GetFileName(filePath);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                return await _commonManipulations.Delete(obj);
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
                return await _commonManipulations.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        private async Task<string> exportEquipmentStatusListAsXlsx()
        {
            string dbName = _authServices.GetDbName();
            int userId = _authServices.GetUserId();
            string lang = _authServices.GetSystemLang();

            var allEquipmentStatuses = await _commonManipulations.GetAll();
            var translations = await _translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentStatusList_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isDefault", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (allEquipmentStatuses != null && allEquipmentStatuses.Any())
                {
                    // Populate data rows
                    foreach (var status in allEquipmentStatuses)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = status.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = status.Name ?? string.Empty;
                        columnIndex++;

                        // C - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = status.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // D - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = status.IsDefault?.ToString() ?? "False";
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

        private async Task UpdateDefaultListItem(EquipmentStatusList obj)
        {
            if (obj.IsDefault != null && (bool)obj.IsDefault)
            {
                var allRecords = await _commonManipulations.GetMultiple(x => x.IsDefault != null && (bool)x.IsDefault);
                foreach (var item in allRecords)
                {
                    if (item.Id != obj.Id)
                    {
                        var param = new Dictionary<string, object>();
                        param.Add(nameof(item.IsDefault).ToLower(), false);
                        await _commonManipulations.Update(item, param);
                    }
                }
            }
        }

        private List<EquipmentStatusList> extractEquipmentStatusListFromExcel(string filePath)
        {
            List<EquipmentStatusList> models = new List<EquipmentStatusList>();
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
                        EquipmentStatusList model = new EquipmentStatusList();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);

                        model.Name = name;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"C{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);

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

        private async Task importEquipmentStatusList(List<EquipmentStatusList> equipmentStatusList)
        {
            var existingObjs = await _commonManipulations.GetAll();

            foreach (var item in equipmentStatusList)
            {
                var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                if (existingObj == null) existingObj = new EquipmentStatusList();
                    
                existingObj.Name = item.Name;
                existingObj.IsActive = item.IsActive;
                existingObj.IsDefault = item.IsDefault;

                if (existingObj == null)
                {
                    var newObj = await _commonManipulations.Add(existingObj);
                    await UpdateDefaultListItem(newObj);
                }
                else
                {
                    var newObj = await _commonManipulations.Update(existingObj);
                    await UpdateDefaultListItem(newObj);
                }
            }
        }
    }
}