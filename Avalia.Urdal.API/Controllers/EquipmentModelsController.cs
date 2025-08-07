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
using Spire.Xls;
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
    public class EquipmentModelsController : ControllerBase
    {
        private readonly IEquipmentModelServices _services;
        private readonly IAuthServices _authServices;
        private readonly IDBRepository<EquipmentFabricate> _equipmentFabricateRepository;
        private readonly IDBRepository<Translation> _translationsRepository;
        public EquipmentModelsController(
            IEquipmentModelServices services,
            IAuthServices authServices,
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository,
            IDBRepository<Translation> translationsRepository)
        {
            _services = services;
            _authServices = authServices;
            _equipmentFabricateRepository = equipmentFabricateRepository;
            _translationsRepository = translationsRepository;
        }

        [HttpGet]
        public async Task<IEnumerable<EquipmentModel>> Get()
        {
            var result = await _services.GetAll();
            return result;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentModel>> Get(int id)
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
            [FromServices] IPDOData<EquipmentModel> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("get_active")]
        public async Task<IEnumerable<EquipmentModel>> GetActive(MultipleIntIds ids)
        {
            return await _services.GetActive(ids);
        }

        [HttpPost]
        public async Task<ActionResult<EquipmentModel>> Post(EquipmentModel obj)
        {
            var newObj = await _services.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<EquipmentModel>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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

                        var equipmentModels = await extractEquipmentModelsFromExcel(fullPath);
                        await importEquipmentModels(equipmentModels);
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

            var filePath = await exportEquipmentModelsAsXlsx();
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

        private async Task<List<EquipmentModel>> extractEquipmentModelsFromExcel(string filePath)
        {
            var allFabricates = await _equipmentFabricateRepository.GetAll();
            List<EquipmentModel> models = new List<EquipmentModel>();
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
                        EquipmentModel model = new EquipmentModel();

                        model.Id = CommonHelper.ParseStringToInt(cells[$"A{row}"].Text);

                        model.Name = name;

                        // category
                        var fabricateName = cells[$"C{row}"].Text;
                        var fabricateId = 0;
                        if (!string.IsNullOrEmpty(fabricateName))
                        {
                            var fabricateObj = allFabricates.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name == fabricateName);
                            if (fabricateObj != null)
                            {
                                fabricateId = fabricateObj.Id;
                            }
                        }
                        model.FabricateId = fabricateId;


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

        private async Task importEquipmentModels(List<EquipmentModel> equipmentModels)
        {
            var existingObjs = await _services.GetAll();

            foreach (var item in equipmentModels)
            {
                var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                if (existingObj == null)
                { 
                    existingObj = new EquipmentModel();
                }
                    
                existingObj.Name = item.Name;
                existingObj.IsActive = item.IsActive;
                existingObj.IsDefault = item.IsDefault;
                existingObj.FabricateId = item.FabricateId;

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


        private async Task<string> exportEquipmentModelsAsXlsx()
        {
            string dbName = _authServices.GetDbName();
            int userId = _authServices.GetUserId();
            string lang = _authServices.GetSystemLang();

            var allEquipmentModels = await _services.GetAll();
            var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
            var translations = await _translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentModel_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.producer", lang, translations);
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

                if (allEquipmentModels != null && allEquipmentModels.Any())
                {
                    // Populate data rows
                    foreach (var model in allEquipmentModels)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = model.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = model.Name ?? string.Empty;
                        columnIndex++;

                        // C - Fabricate
                        var fabricateName = string.Empty;
                        if (model.FabricateId.HasValue)
                        {
                            var fabricate = allEquipmentFabricates.FirstOrDefault(x => x.Id == model.FabricateId.Value);
                            fabricateName = fabricate?.Name ?? string.Empty;
                        }
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricateName;
                        columnIndex++;

                        // E - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = model.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // F - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = model.IsDefault?.ToString() ?? "False";
                        columnIndex++;
                    }
                }

                // Auto-fit columns
                for (int i = 1; i <= 6; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

    }
}