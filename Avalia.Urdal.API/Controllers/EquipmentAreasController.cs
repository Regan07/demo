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
using Avalia.Urdal.DTO.Projections;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using OfficeOpenXml;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Translation = Avalia.Urdal.DAL.Models.Translation;
namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class EquipmentAreasController : ControllerBase
    {
        private readonly IDBRepository<EquipmentArea> _commonManipulations;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<Translation> _translationsRepository;
        private readonly IDBRepository<User> _userRepository;
        public EquipmentAreasController(IDBRepository<EquipmentArea> commonManipulations,
            IAuthServices authServices,
            IDBRepository<Translation> translationsRepository,
            IDBRepository<User> userRepository)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
            _translationsRepository = translationsRepository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentArea>> Get()
        {
            var results = await _commonManipulations.GetAll();
            return results.OrderBy(x => x.Name).ToList();
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentArea>> Get(int id)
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
            [FromServices] IPDOData<EquipmentArea> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }
        [HttpPost]
        public async Task<ActionResult<EquipmentArea>> Post(EquipmentArea obj)
        {
            var newObj = await _commonManipulations.Add(obj);
            await UpdateDefaultListItem(newObj);
            return newObj;
        }
        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentArea>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
        public async Task<ActionResult<bool>> ImportEquipmentTypes(
            [FromServices] IEquipmentHangfireServices _equipmentHangfireServices,
            [FromServices] IAuthServices authServices)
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

                        var equipmentAreas = extractEquipmentAreasFromExcel(fullPath);
                        await importEquipmentAreas(equipmentAreas);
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

            var filePath = await exportEquipmentAreasAsXlsx();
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
        private async Task UpdateDefaultListItem(EquipmentArea obj)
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

        private async Task<string> exportEquipmentAreasAsXlsx()
        {
            string dbName = _authServices.GetDbName();
            int userId = _authServices.GetUserId();
            string lang = _authServices.GetSystemLang();

            var allEquipmentAreas = await _commonManipulations.GetAll();
            var translations = await _translationsRepository.GetAll();
            var users = await _userRepository.GetAllWithProjection<DTO_UserSimplifiedModel>();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentArea_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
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
                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isDefault", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // C
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.responsible", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (allEquipmentAreas != null && allEquipmentAreas.Any())
                {
                    // Populate data rows
                    foreach (var area in allEquipmentAreas)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.Name ?? string.Empty;
                        columnIndex++;

                        // D - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // E - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.IsDefault?.ToString() ?? "False";
                        columnIndex++;

                        // C - Responsible
                        var responsibleIdsStr = area.Responsible ?? string.Empty;
                        var responsiblesNames = string.Empty;
                        if (!string.IsNullOrEmpty(responsibleIdsStr))
                        {
                            var responsibleIds = new List<int>();
                            try
                            {
                                responsibleIds = JsonConvert.DeserializeObject<List<int>>(responsibleIdsStr);
                            } catch
                            {
                                responsibleIds = new List<int>();
                            }

                            if (responsibleIds != null && responsibleIds.Any())
                            {
                                var responsibles = users.Where(x => !string.IsNullOrEmpty(x.Name) && responsibleIds.Contains(x.Id));
                                if (responsibles != null && responsibles.Any())
                                {
                                    responsiblesNames = String.Join(", ", responsibles.Select(x => x.Name));
                                }
                            }
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = responsiblesNames;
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

        private async Task importEquipmentAreas(List<EquipmentArea> equipmentAreas)
        {
            var existingObjs = await _commonManipulations.GetAll();

            foreach (var item in equipmentAreas)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null) existingObj = new EquipmentArea();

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
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Area '{item.Name}': {ex.Message}");
                }
            }
        }



        private List<EquipmentArea> extractEquipmentAreasFromExcel(string filePath)
        {
            List<EquipmentArea> models = new List<EquipmentArea>();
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
                        EquipmentArea model = new EquipmentArea();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);
                        model.Name = name;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"C{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        
                        var responsibleNames = cells[$"E{row}"].Text;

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
    }
}