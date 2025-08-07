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
    public class EquipmentTypesController : ControllerBase
    {
        private readonly IEquipmentTypeServices _services;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<EquipmentCategory> _categoryRepository;
        private readonly IDBRepository<CheckList> _checklistRepository;
        private readonly IDBRepository<Translation> _translationsRepository;
        public EquipmentTypesController(
            IEquipmentTypeServices services,
            IAuthServices authServices,
            IDBRepository<EquipmentCategory> categoryRepository,
            IDBRepository<CheckList> checklistRepository,
            IDBRepository<Translation> translationsRepository)
        {
            _services = services;
            _authServices = authServices;
            _categoryRepository = categoryRepository;
            _checklistRepository = checklistRepository;
            _translationsRepository = translationsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentType>> Get()
        {
            var result = await _services.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentType>> Get(int id)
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
            [FromServices] IPDOData<EquipmentType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<EquipmentType>> GetActive(MultipleIntIds ids)
        {
            return await _services.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentType>> Post(EquipmentType obj)
        {
            var newObj = await _services.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

                        var equipmentTypes = await extractEquipmentTypesFromExcel(fullPath);
                        await importEquipmentTypes(equipmentTypes);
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

            var filePath = await exportEquipmentTypesAsXlsx();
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

        private async Task<string> exportEquipmentTypesAsXlsx()
        {
            string dbName = _authServices.GetDbName();
            int userId = _authServices.GetUserId();
            string lang = _authServices.GetSystemLang();
            var allEquipmentTypes = await _services.GetAll();
            var allEquipmentCategories = await _categoryRepository.GetAll();
            var translations = await _translationsRepository.GetAll();
            var checklists = await _checklistRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentType_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.order.category", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.checklist", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isDefault", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.hasRelatedEquipment", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (allEquipmentTypes != null && allEquipmentTypes.Any())
                {
                    // Populate data rows
                    foreach (var equipmentType in allEquipmentTypes)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType.Name ?? string.Empty;
                        columnIndex++;

                        // C - Category
                        var categoryName = string.Empty;
                        if (equipmentType.CategoryId.HasValue)
                        {
                            var category = allEquipmentCategories.FirstOrDefault(x => x.Id == equipmentType.CategoryId.Value);
                            categoryName = category?.Name ?? string.Empty;
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = categoryName;
                        columnIndex++;

                        // D - Checklist
                        var checklistName = string.Empty;
                        if (equipmentType.DefaultChecklistId.HasValue)
                        {
                            var checklist = checklists.FirstOrDefault(x => x.Id == equipmentType.DefaultChecklistId.Value);
                            checklistName = checklist?.Name ?? string.Empty;
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = checklistName;
                        columnIndex++;

                        // E - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // F - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType.IsDefault?.ToString() ?? "False";
                        columnIndex++;

                        // G - HasParts
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentType.HasParts?.ToString() ?? "False";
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

        private async Task<List<EquipmentType>> extractEquipmentTypesFromExcel(string filePath)
        {
            List<EquipmentType> models = new List<EquipmentType>();
            var allCategories = await _categoryRepository.GetAll();
            var allChecklists = await _checklistRepository.GetAll();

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
                        EquipmentType model = new EquipmentType();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);

                        model.Name = name;
                        // category
                        var categoryName = cells[$"C{row}"].Text;
                        var categoryId = 0;
                        if (!string.IsNullOrEmpty(categoryName))
                        {
                            var categoryObj = allCategories.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == categoryName);
                            if (categoryObj != null)
                            {
                                categoryId = categoryObj.Id;
                            }
                        }
                        model.CategoryId = categoryId;

                        // checklist
                        var checklistName = cells[$"D{row}"].Text;
                        var checklistId = 0;
                        if (!string.IsNullOrEmpty(checklistName))
                        {
                            var checklistObj = allChecklists.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == checklistName);
                            if (checklistObj != null)
                            {
                                checklistId = checklistObj.Id;
                            }
                        }
                        model.DefaultChecklistId = checklistId;

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"F{row}"].Text);
                        model.HasParts = CommonHelper.ParseStringToBoolean(cells[$"G{row}"].Text);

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

        private async Task importEquipmentTypes(List<EquipmentType> equipmentTypes)
        {
            //IDBRepository<EquipmentType> repository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await _services.GetAll();

            foreach (var item in equipmentTypes)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null) existingObj = new EquipmentType();

                    existingObj.Name = item.Name;
                    existingObj.CategoryId = item.CategoryId;
                    existingObj.IsActive = item.IsActive;

                    existingObj.IsDefault = item.IsDefault;
                    existingObj.HasParts = item.HasParts;
                    existingObj.DefaultChecklistId = item.DefaultChecklistId;

                    if (existingObj.Id == 0)
                    {
                        await _services.Add(existingObj);
                    }
                    else
                    {
                        await _services.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Type '{item.Name}': {ex.Message}");
                }
            }
        }
    }
}