using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.HangfireJobs.Interfaces;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Hangfire;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using NuGet.Packaging.Signing;
using OfficeOpenXml;
using Spire.Xls;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Avalia.Urdal.API.Services.HangfireJobs
{
    [System.Diagnostics.CodeAnalysis.ExcludeFromCodeCoverage]
    public class EquipmentHangfireServices : IEquipmentHangfireServices
    {
        private readonly ILoggerManager _logger;
        private readonly ISmtpConfiguration _smtpConfiguration;
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;
        private readonly IMapper _mapper;
        private readonly IDigiQuipAppSettings _digiQuipAppSettings;
        private readonly IServiceScopeFactory _serviceScopeFactory;
        private readonly ISecondarySharePointGraphServices _secondarySharePointGraphServices;

        public EquipmentHangfireServices(ILoggerManager logger,
            ISmtpConfiguration smtpConfiguration,
            IConfiguration configuration,
            IConnectionStringProvider connectionStringProvider,
            IDBBackgroundActionsManager backgroundActionsManager,
            IMapper mapper,
            IDigiQuipAppSettings digiQuipAppSettings,
            IServiceScopeFactory serviceScopeFactory,
            ISecondarySharePointGraphServices secondarySharePointGraphServices)
        {
            _logger = logger;
            _smtpConfiguration = smtpConfiguration;
            _configuration = configuration;
            _connectionStringProvider = connectionStringProvider;
            _backgroundActionsManager = backgroundActionsManager;
            _mapper = mapper;
            _digiQuipAppSettings = digiQuipAppSettings;
            _serviceScopeFactory = serviceScopeFactory;
            _secondarySharePointGraphServices = secondarySharePointGraphServices;
        }

        private async Task<Tenant> getTenantByDbName(string dbName)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);
            var tenantObj = await adminDBRepository.GetSingle(x => x.DBName.ToLower().Trim() == dbName.ToLower().Trim());
            return tenantObj;
        }

        public async Task<string> ExportEquipmentTypesAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentType> equipmentTypesRepository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentCategory> equipmentCategoryRepository = new DBRepository<EquipmentCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CheckList> checklistsRepository = new DBRepository<CheckList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentTypes = await equipmentTypesRepository.GetAll();
            var allEquipmentCategories = await equipmentCategoryRepository.GetAll();
            var translations = await translationsRepository.GetAll();
            var checklists = await checklistsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentType_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                for (int i = 1; i <= 7; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        public async Task<string> ExportEquipmentCategoriesAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentCategory> equipmentCategoryRepository = new DBRepository<EquipmentCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentCategories = await equipmentCategoryRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentCategory_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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

                if (allEquipmentCategories != null && allEquipmentCategories.Any())
                {
                    // Populate data rows
                    foreach (var category in allEquipmentCategories)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = category.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = category.Name ?? string.Empty;
                        columnIndex++;

                        // C - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = category.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // D - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = category.IsDefault?.ToString() ?? "False";
                        columnIndex++;
                    }
                }

                // Auto-fit columns
                for (int i = 1; i <= 4; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        public async Task<string> ExportEquipmentModelsAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentModel> equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentFabricate> equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentModels = await equipmentModelRepository.GetAll();
            var allEquipmentFabricates = await equipmentFabricateRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentModel_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.position", lang, translations);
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

                        // D - Position
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = model.Position?.ToString() ?? string.Empty;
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

        public async Task<string> ExportEquipmentFabricatesAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentFabricate> equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentFabricates = await equipmentFabricateRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentFabricate_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.position", lang, translations);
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

                if (allEquipmentFabricates != null && allEquipmentFabricates.Any())
                {
                    // Populate data rows
                    foreach (var fabricate in allEquipmentFabricates)
                    {
                        row++;
                        columnIndex = 0;

                        // A - Id
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricate.Id;
                        columnIndex++;

                        // B - Name
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricate.Name ?? string.Empty;
                        columnIndex++;

                        // C - Position
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricate.Position?.ToString() ?? string.Empty;
                        columnIndex++;

                        // D - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricate.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // E - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = fabricate.IsDefault?.ToString() ?? "False";
                        columnIndex++;
                    }
                }

                // Auto-fit columns
                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        public async Task<string> ExportEquipmentAreasAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentArea> equipmentAreaRepository = new DBRepository<EquipmentArea>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentAreas = await equipmentAreaRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentArea_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.responsible", lang, translations);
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

                        // C - Responsible
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.Responsible ?? string.Empty;
                        columnIndex++;

                        // D - IsActive
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.IsActive?.ToString() ?? "False";
                        columnIndex++;

                        // E - IsDefault
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = area.IsDefault?.ToString() ?? "False";
                        columnIndex++;
                    }
                }

                // Auto-fit columns
                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        public async Task<string> ExportRefrigerantsAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<Refrigerant> refrigerantRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allRefrigerants = await refrigerantRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"Refrigerant_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.position", lang, translations);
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

                        // D - Position
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigerant.Position?.ToString() ?? string.Empty;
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
                for (int i = 1; i <= 6; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        public async Task<string> ExportEquipmentStatusListAsXlsx(string dbName, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<EquipmentStatusList> equipmentStatusRepository = new DBRepository<EquipmentStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> translationsRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var allEquipmentStatuses = await equipmentStatusRepository.GetAll();
            var translations = await translationsRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"EquipmentStatusList_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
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
                for (int i = 1; i <= 4; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            var fileName = Path.GetFileName(filePath);
            return fileName;
        }

        #region Import Methods

        public async Task ImportEquipmentTypes(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentTypes = ExtractEquipmentTypesFromExcel(filePath);
                await importEquipmentTypes(tenant, equipmentTypes);
            }
        }

        public async Task ImportEquipmentCategories(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentCategories = ExtractEquipmentCategoriesFromExcel(filePath);
                await importEquipmentCategories(tenant, equipmentCategories);
            }
        }

        public async Task ImportEquipmentModels(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentModels = ExtractEquipmentModelsFromExcel(filePath);
                await importEquipmentModels(tenant, equipmentModels);
            }
        }

        public async Task ImportEquipmentFabricates(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentFabricates = ExtractEquipmentFabricatesFromExcel(filePath);
                await importEquipmentFabricates(tenant, equipmentFabricates);
            }
        }

        public async Task ImportEquipmentAreas(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentAreas = ExtractEquipmentAreasFromExcel(filePath);
                await importEquipmentAreas(tenant, equipmentAreas);
            }
        }

        public async Task ImportRefrigerants(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var refrigerants = ExtractRefrigerantsFromExcel(filePath);
                await importRefrigerants(tenant, refrigerants);
            }
        }

        public async Task ImportEquipmentStatusList(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant != null)
            {
                var equipmentStatusList = ExtractEquipmentStatusListFromExcel(filePath);
                await importEquipmentStatusList(tenant, equipmentStatusList);
            }
        }

        private List<EquipmentType> ExtractEquipmentTypesFromExcel(string filePath)
        {
            List<EquipmentType> models = new List<EquipmentType>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentType model = new EquipmentType();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"C{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        model.HasParts = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<EquipmentCategory> ExtractEquipmentCategoriesFromExcel(string filePath)
        {
            List<EquipmentCategory> models = new List<EquipmentCategory>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentCategory model = new EquipmentCategory();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"C{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<EquipmentModel> ExtractEquipmentModelsFromExcel(string filePath)
        {
            List<EquipmentModel> models = new List<EquipmentModel>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentModel model = new EquipmentModel();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        
                        model.Position = CommonHelper.ParseStringToInt(cells[$"C{row}"].Text);

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);

                        // Note: FabricateId would need to be looked up from fabricate name if needed

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<EquipmentFabricate> ExtractEquipmentFabricatesFromExcel(string filePath)
        {
            List<EquipmentFabricate> models = new List<EquipmentFabricate>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentFabricate model = new EquipmentFabricate();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        
                        model.Position = CommonHelper.ParseStringToInt(cells[$"C{row}"].Text);

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<EquipmentArea> ExtractEquipmentAreasFromExcel(string filePath)
        {
            List<EquipmentArea> models = new List<EquipmentArea>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentArea model = new EquipmentArea();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        model.Responsible = cells[$"C{row}"].Text;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<Refrigerant> ExtractRefrigerantsFromExcel(string filePath)
        {
            List<Refrigerant> models = new List<Refrigerant>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        Refrigerant model = new Refrigerant();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        
                        model.GWP = CommonHelper.ParseStringToDecimal(cells[$"C{row}"].Text);

                        model.Position = CommonHelper.ParseStringToInt(cells[$"D{row}"].Text);

                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"E{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"F{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        private List<EquipmentStatusList> ExtractEquipmentStatusListFromExcel(string filePath)
        {
            List<EquipmentStatusList> models = new List<EquipmentStatusList>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2; // Start from row 2 (skip header)

                while (read)
                {
                    var idValue = cells[$"A{row}"].Text;
                    var name = cells[$"B{row}"].Text;

                    if (!string.IsNullOrEmpty(name))
                    {
                        EquipmentStatusList model = new EquipmentStatusList();
                        
                        model.Id = CommonHelper.ParseStringToInt(idValue);

                        model.Name = name;
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"C{row}"].Text);
                        model.IsDefault = CommonHelper.ParseStringToBoolean(cells[$"D{row}"].Text);

                        models.Add(model);
                    }
                    else
                    {
                        read = false;
                    }
                    row++;
                }
            }
            return models;
        }

        #endregion

        #region Import Data Methods

        private async Task importEquipmentTypes(Tenant tenant, List<EquipmentType> equipmentTypes)
        {
            IDBRepository<EquipmentType> repository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentTypes)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentType();
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        existingObj.HasParts = item.HasParts;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        existingObj.HasParts = item.HasParts;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Type '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importEquipmentCategories(Tenant tenant, List<EquipmentCategory> equipmentCategories)
        {
            IDBRepository<EquipmentCategory> repository = new DBRepository<EquipmentCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentCategories)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentCategory();
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Category '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importEquipmentModels(Tenant tenant, List<EquipmentModel> equipmentModels)
        {
            IDBRepository<EquipmentModel> repository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentModels)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentModel();
                        existingObj.Name = item.Name;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        existingObj.FabricateId = item.FabricateId;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        existingObj.FabricateId = item.FabricateId;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Model '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importEquipmentFabricates(Tenant tenant, List<EquipmentFabricate> equipmentFabricates)
        {
            IDBRepository<EquipmentFabricate> repository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentFabricates)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentFabricate();
                        existingObj.Name = item.Name;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Fabricate '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importEquipmentAreas(Tenant tenant, List<EquipmentArea> equipmentAreas)
        {
            IDBRepository<EquipmentArea> repository = new DBRepository<EquipmentArea>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentAreas)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentArea();
                        existingObj.Name = item.Name;
                        existingObj.Responsible = item.Responsible;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.Responsible = item.Responsible;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Area '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importRefrigerants(Tenant tenant, List<Refrigerant> refrigerants)
        {
            IDBRepository<Refrigerant> repository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in refrigerants)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new Refrigerant();
                        existingObj.Name = item.Name;
                        existingObj.GWP = item.GWP;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.GWP = item.GWP;
                        existingObj.Position = item.Position;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Refrigerant '{item.Name}': {ex.Message}");
                }
            }
        }

        private async Task importEquipmentStatusList(Tenant tenant, List<EquipmentStatusList> equipmentStatusList)
        {
            IDBRepository<EquipmentStatusList> repository = new DBRepository<EquipmentStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await repository.GetAll();

            foreach (var item in equipmentStatusList)
            {
                try
                {
                    var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);
                    if (existingObj == null)
                    {
                        existingObj = new EquipmentStatusList();
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Add(existingObj);
                    }
                    else
                    {
                        existingObj.Name = item.Name;
                        existingObj.IsActive = item.IsActive;
                        existingObj.IsDefault = item.IsDefault;
                        await repository.Update(existingObj);
                    }
                }
                catch (Exception ex)
                {
                    throw new Exception($"Error importing Equipment Status '{item.Name}': {ex.Message}");
                }
            }
        }

        #endregion

        public async Task<ProductExportResultModel> ExportEquipmentsAsXlsx(string dbName, EquipmentPaginationRequest paginationRequest, int userId, string lang)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return null;
            }

            IDBRepository<User> _usersRepository = new DBRepository<User>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            ProductExportResultModel resultModel = new ProductExportResultModel();
            var equipments = await getEquipmentsForExport(tenant, paginationRequest, Constants.MAX_EQUIPMENT_EXPORT_LIMIT);
            if (equipments.Count() > 500)
            {
                var userObj = await _usersRepository.GetById(userId);
                if (userObj != null && !string.IsNullOrEmpty(userObj.Email))
                {
                    Hangfire.BackgroundJob.Enqueue(() => ConstructExportFileAndSendInMail(tenant, paginationRequest, userObj.Email, userId, lang));
                }
                else
                {
                    throw new Exception("Vennligst sett epost for bruker. Rapport kan ikke genereres og sendes.");
                }
            }
            else
            {
                resultModel.Action = 1;//download
                string filePath = await ConstructXlsx(tenant, equipments.ToList(), lang);
                resultModel.FileName = Path.GetFileName(filePath);
            }
            return resultModel;
        }

        private async Task<IEnumerable<EquipmentPaginationModel>> getEquipmentsForExport(Tenant tenant, EquipmentPaginationRequest paginationRequest, int equipmentsCount = 0)
        {
            IDBRepository<Product> _productRepository = new DBRepository<Product>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            // to get all the records
            paginationRequest.rowsPerPage = equipmentsCount;
            paginationRequest.page = 1;
            //
            var parameters = await GetPaginateParameters(tenant.DBName, paginationRequest);
            var list = await _dBProcedureRepository.PaginateEquipments(parameters);

            return list;
        }

        public async Task ConstructExportFileAndSendInMail(Tenant tenant, EquipmentPaginationRequest equipmentPaginationRequest, string userEmailAddress, int userId, string lang)
        {
            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);
            try
            {
                //add notification
                await notificationSaverServices.AddNotification("Equipment export request is initiated!", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

                var equipments = await getEquipmentsForExport(tenant, equipmentPaginationRequest);

                var filePath = await ConstructXlsx(tenant, equipments.ToList(), lang);
                string domain = tenant.Domain;
                //copy the file into temp storage
                string tempFolderBasePath = $"TempStore/{tenant.Domain}/";
                var tempFolderPath = $"{_configuration["FilesStorageLocation"]}{tempFolderBasePath}";

                if (!Directory.Exists(tempFolderPath))
                {
                    Directory.CreateDirectory(tempFolderPath);
                }

                string tempFilePath = Path.Combine(tempFolderPath, Path.GetFileName(filePath));

                //copy the file to temppath
                File.Copy(filePath, tempFilePath, true);


                //AttachmentModel attachmentModel = new AttachmentModel();
                //attachmentModel.OriginalFileName = Path.GetFileName(filePath);
                //attachmentModel.PhysicalPath = filePath;

                string fileUrl = $"file/download_from_tempstore?domain={domain}&fileName=" + Path.GetFileName(filePath);
                string downloadUrl = $"{_configuration["WebAPIUrl"]}api/{fileUrl}";


                string body = constructMailBodyForFileShare(downloadUrl);
                MailSender.SendMail(_smtpConfiguration, _smtpConfiguration.From, new List<string> { userEmailAddress }, null, null, "Generert vareliste", body, null);

                //add notification
                await notificationSaverServices.AddNotification("Equipment export is ready for download", userId, 0, 0, Constants.NOTIFICATION_STATUS_DOWNLOAD_READY, fileUrl);
            }
            catch (Exception ex)
            {
                //add notification
                await notificationSaverServices.AddNotification("Equipment export failed", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.Message);
            }
        }


        private string constructMailBodyForFileShare(string downloadUrl)
        {


            string content = @"<!DOCTYPE html>
                                <html>
                                <head>
                                    <meta charset='UTF-8'>
                                    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
                                    <title>Download Your File</title>
                                    <style>
                                        body {
                                            font-family: Arial, sans-serif;
                                            margin: 0;
                                            padding: 0;
                                            background-color: #f4f4f4;
                                        }
                                        .email-container {
                                            max-width: 600px;
                                            margin: 20px auto;
                                            background-color: #ffffff;
                                            border-radius: 8px;
                                            overflow: hidden;
                                            box-shadow: 0 2px 5px rgba(0, 0, 0, 0.1);
                                        }
                                        .content {
                                            padding: 20px;
                                            line-height: 1.6;
                                        }
                                        .button {
                                            display: inline-block;
                                            background-color: #007bff;
                                            color: #ffffff;
                                            text-decoration: none;
                                            padding: 10px 20px;
                                            border-radius: 4px;
                                            margin-top: 20px;
                                        }
                                    </style>
                                </head>
                                <body>
                                    <div class='email-container'>
                                        <div class='content'>
                                            <p>Hi,</p>
                                            <p>Click the button below to download your file.</p>
                                            <a href='{download_link}' class='button'>Download File</a>
                                        </div>
                                    </div>
                                </body>
                                </html>";

            content = content.Replace("{download_link}", downloadUrl);

            return content;
        }

        private async Task<string> ConstructXlsx(Tenant tenant, List<EquipmentPaginationModel> list, string lang)
        {
            //
            IDBRepository<SystemConfiguration> _systemConfgiurationRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository = new DBRepository<EquipmentRefrigerantDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Refrigerant> _equipmentRefrigerentRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetail> _equipmentDetailRepository = new DBRepository<EquipmentDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository = new DBRepository<EquipmentDetailType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentInspectionDetail> _equipmentInspectionTypesRepository = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InspectionControlType> _inspectionTypesRepository = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<FieldCustomization> _fieldCustomizationRepository = new DBRepository<FieldCustomization>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var equipmentFields = await _fieldCustomizationRepository.GetMultiple(x => x.Module == nameof(Equipment).ToLower() && x.Type == "field");
            var activeFieldNames = equipmentFields.Select(x => x.FieldName.ToLower());

            var systemConfig = await _systemConfgiurationRepo.GetSingle(x => x.Id != 0);
            bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true;
            bool hasFacilityAddress = systemConfig != null && systemConfig.ShowFaciltiesAddress == true;

            bool isDefaultInspection = systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION;

            var translations = await _translationRepository.GetAll();
            var equipmentIds = list.Select(x => x.Id).ToList();
            var equipments = await _equipmentRepository.GetMultiple(x => equipmentIds.Contains(x.Id));
            var allEquipmentRefrigerentDetails = await _equipmentRefrigerentDetailRepository.GetMultiple(x => equipmentIds.Contains(x.EquipmentId));
            var allRefrigerents = await _equipmentRefrigerentRepository.GetAll();

            var equipmentDetails = await _equipmentDetailRepository.GetAll();
            equipmentDetails = equipmentDetails.OrderBy(x => x.Name).ToList();

            var equipmentDetailTypes = await _equipmentDetailTypeRepository.GetAll();

            var equipmentInspectionTypes = await _equipmentInspectionTypesRepository.GetAll();
            var inspectionTypes = await _inspectionTypesRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + $"Equipments_Export_{DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss")}.xlsx";
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("Rapport");
                int row = 2;
                int columnIndex = 0;

                //headers
                // A
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = "Id";
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // B
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.offerReport.customerNumber", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // C
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerName", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // D
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerPhone", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                // E
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.customerEmail", lang, translations);
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (hasFacilityAddress)
                {
                    // F
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.facilities.address", lang, translations) + " Id"; // building_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;

                    // G
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.facilities.address", lang, translations); // building_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                // F
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.number", lang, translations); // number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // G
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.machine", lang, translations); // machine
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // H
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentType", lang, translations); // type_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // I
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.producer", lang, translations); // fabricate_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // J
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.products.model", lang, translations); // model_id
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // K
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serialNumber", lang, translations); // serial_number
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // L
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.barcode", lang, translations); // barcode
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;
                // M
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serviceInterval", lang, translations); // serviceinterval
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (activeFieldNames.Contains(nameof(Equipment.Status_Id).ToLower()))
                {
                    // N
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentStatus", lang, translations); // equipment status
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }


                if (activeFieldNames.Contains(nameof(Equipment.IsActive).ToLower()))
                {
                    // O
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.isActive", lang, translations); // isactive
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }


                if (activeFieldNames.Contains(nameof(Equipment.AvailableForRental).ToLower()))
                {
                    // P
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.availableForRental", lang, translations); // availableforrental
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Info).ToLower()))
                {
                    // Q
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentInfo", lang, translations); // info
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Comment).ToLower()))
                {
                    // R
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.comments", lang, translations); // comment
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }


                if (activeFieldNames.Contains(nameof(Equipment.FollowUp).ToLower()))
                {
                    // S
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.followUp", lang, translations); // followup
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Pnr).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.pnr", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.CategoryId).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentCategory", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Model_Details).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.modelDetail", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.EquipmentAreaId).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentarea", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Location).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.location", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.HourMeter).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.hourmeter", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }


                if (activeFieldNames.Contains(nameof(Equipment.Year).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.year", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Swl).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.swl", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.DeactivateNotification).ToLower()))
                {
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.deactivateNotification", lang, translations); // model_details
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (equipmenntAsMachine)
                {
                    //// V
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.pnr", lang, translations); // pnr
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// W
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.equipmentCategory", lang, translations); // categoryid
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// X
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.modelDetail", lang, translations); // model_details
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// Y
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.location", lang, translations); // location
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// Z
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.hourmeter", lang, translations); // hourmeter
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AA
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.common.year", lang, translations); // year
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AB
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.swl", lang, translations); // swl
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AC
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.deactivateNotification", lang, translations); // deactivatenotification
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                }
                else
                {
                    // V
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.refrigerant", lang, translations); // refrigerant_id
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // W
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.refrigerantVolume", lang, translations); // refrigerant_volume
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // X
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.refrigerantPerformance", lang, translations); // cooling_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Y
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.heatPerfromance", lang, translations); // heat_performance
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // Z
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.GWP", lang, translations); // gwp
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AA
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.CO2", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AB
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.refrigerant.LDS", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    // AC
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.refrigerant.HLS", lang, translations); // co2
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                    //// AD
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.warrantyUntil", lang, translations); // warrenty_due
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AE
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.installed", lang, translations); // install_date
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AF
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.leakInterval", lang, translations); // leakinterval
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AG
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.placement", lang, translations); // unit_placement
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AH
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serviceAgreement", lang, translations); // isserviceagreement
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AH
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeSupply", lang, translations); // isserviceagreement
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                    //// AI
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeDeduction", lang, translations); // isserviceagreement
                    //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    //columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Warrenty_Due).ToLower()))
                {
                    // AD
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.warrantyUntil", lang, translations); // warrenty_due
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Install_Date).ToLower()))
                {
                    // AE
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.installed", lang, translations); // install_date
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.LeakInterval).ToLower()))
                {
                    // AF
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.leakInterval", lang, translations); // leakinterval
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.Unit_Placement).ToLower()))
                {
                    // AG
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.placement", lang, translations); // unit_placement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.IsServiceAgreement).ToLower()))
                {
                    // AH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.serviceAgreement", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Supply).ToLower()))
                {
                    // AH
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeSupply", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Deduction).ToLower()))
                {
                    // AI
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.airVolumeDeduction", lang, translations); // isserviceagreement
                    worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                    columnIndex++;
                }

                if (equipmentDetails != null && equipmentDetails.Any())
                {
                    foreach (var equipmentDetail in equipmentDetails)
                    {
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentDetail.Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;
                    }
                }

                // Order rented
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.rentedOutOrder", lang, translations); // serviceinterval
                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                columnIndex++;

                if (inspectionTypes != null && inspectionTypes.Any())
                {

                    foreach (var inspectionType in inspectionTypes)
                    {
                        // add the inspection type at previous row
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row - 1}"].Value = inspectionType.Name;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row - 1}"].Style.Font.Bold = true;
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row - 1}:{Constants.EXCEL_COLUMNS[columnIndex + (isDefaultInspection ? 2 : 1)]}{row - 1}"].Merge = true;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.lastVisit", lang, translations);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;

                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.equipment.nextInspecition", lang, translations);
                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                        columnIndex++;

                        if (isDefaultInspection)
                        {
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.equipmentStatus", lang, translations);
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Style.Font.Bold = true;
                            columnIndex++;
                        }

                    }
                }

                var totalColumncount = columnIndex;

                // loop the equipments
                foreach (var item in list)
                {
                    var equipmentObj = equipments.FirstOrDefault(x => x.Id == item.Id);

                    if (equipmentObj != null)
                    {
                        var equipmentRefrigerentDetails = allEquipmentRefrigerentDetails.Where(x => x.EquipmentId == equipmentObj.Id).ToList();

                        var circleCount = equipmentRefrigerentDetails.Count;

                        var equipmentRowsCount = circleCount > 1 ? circleCount : 1;

                        for (int i = 0; i < equipmentRowsCount; i++)
                        {
                            row++;
                            columnIndex = 0;
                            // A
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Id;
                            columnIndex++;
                            // B
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Custom_Number != null && item.Customer_Custom_Number > 0 ? item.Customer_Custom_Number.ToString() : String.Empty;
                            columnIndex++;
                            // C
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Name ?? String.Empty;
                            columnIndex++;
                            // D
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Phone ?? String.Empty;
                            columnIndex++;
                            // E
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Customer_Email ?? String.Empty;
                            columnIndex++;

                            if (hasFacilityAddress)
                            {
                                // F
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Id;
                                columnIndex++;

                                // G
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Building_Name;
                                columnIndex++;
                            }

                            // F
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Number ?? String.Empty;
                            columnIndex++;
                            // G
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Machine ?? String.Empty;
                            columnIndex++;
                            // H
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Type_Name ?? String.Empty;
                            columnIndex++;
                            // I
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Fabricate_Name ?? String.Empty;
                            columnIndex++;
                            // J
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Model_Name ?? String.Empty;
                            columnIndex++;
                            // K
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Serial_Number ?? String.Empty;
                            columnIndex++;
                            // L
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Barcode ?? String.Empty;
                            columnIndex++;
                            // M
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.ServiceInterval ?? 0;
                            columnIndex++;

                            if (activeFieldNames.Contains(nameof(Equipment.Status_Id).ToLower()))
                            {
                                // N
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Status_Name ?? string.Empty;
                                columnIndex++;
                            }


                            if (activeFieldNames.Contains(nameof(Equipment.IsActive).ToLower()))
                            {
                                // O
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsActive ?? false;
                                columnIndex++;
                            }


                            if (activeFieldNames.Contains(nameof(Equipment.AvailableForRental).ToLower()))
                            {
                                // P
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AvailableForRental;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Info).ToLower()))
                            {
                                // Q
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Info ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Comment).ToLower()))
                            {
                                // R
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Comment ?? String.Empty;
                                columnIndex++;
                            }


                            if (activeFieldNames.Contains(nameof(Equipment.FollowUp).ToLower()))
                            {
                                // S
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.FollowUp != null ? item.FollowUp.Value.ToString("dd.MM.yyyy") : String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Pnr).ToLower()))
                            {
                                // V
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Pnr;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.CategoryId).ToLower()))
                            {
                                // W
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Category_Name ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Model_Details).ToLower()))
                            {
                                // X
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Model_Details ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.EquipmentAreaId).ToLower()))
                            {
                                // Y
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentAreaName ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Location).ToLower()))
                            {
                                // Y
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Location ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.HourMeter).ToLower()))
                            {
                                // Z
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.HourMeter;
                                columnIndex++;
                            }


                            if (activeFieldNames.Contains(nameof(Equipment.Year).ToLower()))
                            {
                                // AA
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Year;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Swl).ToLower()))
                            {
                                // AB
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Swl ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.DeactivateNotification).ToLower()))
                            {
                                // AC
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.DeactivateNotification ?? false;
                                columnIndex++;
                            }

                            if (equipmenntAsMachine)
                            {
                                //// V
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Pnr;
                                //columnIndex++;
                                //// W
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.Category_Name ?? String.Empty;
                                //columnIndex++;
                                //// X
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Model_Details ?? String.Empty;
                                //columnIndex++;
                                //// Y
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = item.EquipmentAreaName ?? String.Empty;
                                //columnIndex++;
                                //// Y
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Location ?? String.Empty;
                                //columnIndex++;
                                //// Z
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.HourMeter;
                                //columnIndex++;
                                //// AA
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Year;
                                //columnIndex++;
                                //// AB
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Swl ?? String.Empty;
                                //columnIndex++;
                                //// AC
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.DeactivateNotification ?? false;
                                //columnIndex++;

                            }
                            else
                            {
                                EquipmentRefrigerantDetail equipmentRefrigerentDetailRow = null;

                                string refrigenrentName = string.Empty;

                                if (equipmentRefrigerentDetails.Any())
                                {
                                    equipmentRefrigerentDetailRow = equipmentRefrigerentDetails[i];
                                    if (equipmentRefrigerentDetailRow != null)
                                    {
                                        var refrigerentObj = allRefrigerents.FirstOrDefault(x => x.Id == equipmentRefrigerentDetailRow.Refrigerant_Id);
                                        if (refrigerentObj != null)
                                        {
                                            refrigenrentName = refrigerentObj.Name;
                                        }
                                    }
                                }

                                // V
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = refrigenrentName;
                                columnIndex++;
                                // W
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = (equipmentRefrigerentDetailRow?.Refrigerant_Volume ?? 0);
                                columnIndex++;
                                // X
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.Cooling_Performance ?? String.Empty;
                                columnIndex++;
                                // Y
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.Heat_Performance ?? String.Empty;
                                columnIndex++;
                                // Z
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.GWP;
                                columnIndex++;
                                // AA
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.CO2;
                                columnIndex++;
                                // AB
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.LDS;
                                columnIndex++;
                                // AC
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentRefrigerentDetailRow?.HLS;
                                columnIndex++;
                                //// AD
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Warrenty_Due != null ? equipmentObj.Warrenty_Due.Value.ToString("dd.MM.yyyy") : String.Empty;
                                //columnIndex++;
                                //// AE
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Install_Date != null ? equipmentObj.Install_Date.Value.ToString("dd.MM.yyyy") : String.Empty;
                                //columnIndex++;
                                //// AF
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.LeakInterval;
                                //columnIndex++;
                                //// AG
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Unit_Placement ?? String.Empty;
                                //columnIndex++;
                                //// AH
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsServiceAgreement ?? false;
                                //columnIndex++;
                                //// AH
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Supply;
                                //columnIndex++;
                                //// AI
                                //worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Deduction;
                                //columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Warrenty_Due).ToLower()))
                            {
                                // AD
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Warrenty_Due != null ? equipmentObj.Warrenty_Due.Value.ToString("dd.MM.yyyy") : String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Install_Date).ToLower()))
                            {
                                // AE
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Install_Date != null ? equipmentObj.Install_Date.Value.ToString("dd.MM.yyyy") : String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.LeakInterval).ToLower()))
                            {
                                // AF
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.LeakInterval;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.Unit_Placement).ToLower()))
                            {
                                // AG
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.Unit_Placement ?? String.Empty;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.IsServiceAgreement).ToLower()))
                            {
                                // AH
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.IsServiceAgreement ?? false;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Supply).ToLower()))
                            {
                                // AH
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Supply;
                                columnIndex++;
                            }

                            if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Deduction).ToLower()))
                            {
                                // AI
                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = equipmentObj.AirVolume_Deduction;
                                columnIndex++;
                            }

                            if (equipmentDetails != null && equipmentDetails.Any())
                            {
                                var currentEquipmentDetailTypes = equipmentDetailTypes.Where(x => x.EquipmentId == equipmentObj.Id);
                                foreach (var equipmentDetail in equipmentDetails)
                                {
                                    var currentEquipmentDetailType = currentEquipmentDetailTypes.FirstOrDefault(x => x.EquipmentDetailId == equipmentDetail.Id);
                                    if (currentEquipmentDetailType != null)
                                    {
                                        var currentEquipmentDetailTypeValue = getEquipmentDetailValue(equipmentDetail, currentEquipmentDetailType);
                                        worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentDetailTypeValue;
                                    }
                                    columnIndex++;
                                }
                            }

                            // Order rented
                            string[] orderRentedText = new string[] { item.RentedOrderNumber > 0 ? $"#{item.RentedOrderNumber}" : "", item.RentedOrderCustomerName, item.RentedOrderYourReference };
                            orderRentedText = orderRentedText.Where(x => !string.IsNullOrEmpty(x)).ToArray();
                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = string.Join(" - ", orderRentedText);
                            columnIndex++;

                            if (inspectionTypes != null && inspectionTypes.Any())
                            {
                                var inspectionDetailsFromPagintion = new List<EquipmentInspectionDetailPaginationViewModel>();
                                try
                                {
                                    inspectionDetailsFromPagintion = JsonConvert.DeserializeObject<List<EquipmentInspectionDetailPaginationViewModel>>(item.InspectionTypes);
                                }
                                catch
                                {
                                    inspectionDetailsFromPagintion = new List<EquipmentInspectionDetailPaginationViewModel>();
                                }

                                if (inspectionDetailsFromPagintion != null && inspectionDetailsFromPagintion.Any())
                                {
                                    foreach (var inspectionType in inspectionTypes)
                                    {
                                        var currentEquipmentInspectionType = inspectionDetailsFromPagintion.FirstOrDefault(x => x.InspectionTypeId == inspectionType.Id);
                                        if (currentEquipmentInspectionType != null)
                                        {
                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.CalculatedLastVisitDate != null ? currentEquipmentInspectionType.CalculatedLastVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                                            columnIndex++;

                                            worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.CalculatedNextVisitDate != null ? currentEquipmentInspectionType.CalculatedNextVisitDate.Value.ToString("dd.MM.yyyy") : String.Empty;
                                            columnIndex++;

                                            if (isDefaultInspection)
                                            {
                                                worksheet.Cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Value = currentEquipmentInspectionType.Status;
                                                columnIndex++;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }

                }

                for (int i = 1; i <= totalColumncount + 1; i++)
                {
                    worksheet.Column(i).AutoFit();
                }

                package.Save();
            }

            return filePath;
        }

        private string getEquipmentDetailValue(EquipmentDetail equipmentDetail, EquipmentDetailType equipmentDetailType)
        {
            var value = string.Empty;

            if (equipmentDetail != null && equipmentDetailType != null)
            {
                if (equipmentDetail.InputType == "text")
                {
                    value = equipmentDetailType.Text ?? string.Empty;
                }
                else if (equipmentDetail.InputType == "number")
                {
                    if (equipmentDetailType.NumericValue != null)
                    {
                        value = equipmentDetailType.NumericValue.ToString();
                    }
                }
                else if (equipmentDetail.InputType == "select")
                {
                    value = equipmentDetailType.OptionValue ?? string.Empty;
                    if (!string.IsNullOrEmpty(value))
                    {
                        var options = new List<EquipmentDetailSelectOption>();
                        try
                        {
                            options = JsonConvert.DeserializeObject<List<EquipmentDetailSelectOption>>(equipmentDetail.Options);
                            if (options != null && options.Any())
                            {
                                var selectedOption = options.FirstOrDefault(x => x.value == value);
                                if (selectedOption != null)
                                {
                                    value = selectedOption.label;
                                }
                                else
                                {
                                    value = string.Empty;
                                }
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }

            return value;
        }


        public async Task ImportEquipments(string dbName, int userId, string filePath)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            Hangfire.BackgroundJob.Enqueue(() => ImportEquipmentsInBackground(tenant, userId, filePath));
        }

        public async Task<DynamicParameters> GetPaginateParameters(string dbName, EquipmentPaginationRequest paginationRequest)
        {
            var tenant = await getTenantByDbName(dbName);

            string searchTerm = string.Empty;
            string sortOrder = paginationRequest.descending ? "DESC" : "ASC";//0 - ASC , 1 - DESC

            int page = paginationRequest.page;
            int rowsPerPage = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }
            DynamicParameters parameters = new DynamicParameters();

            if (rowsPerPage <= 0) rowsPerPage = Int32.MaxValue - 1;

            int offset = (page * rowsPerPage) - rowsPerPage;
            if (offset < 0) offset = 0;

            parameters.Add("@search", searchTerm);
            parameters.Add("@offset", offset);
            parameters.Add("@limit", rowsPerPage + 1);

            if (string.IsNullOrEmpty(paginationRequest.sortBy)) paginationRequest.sortBy = "number";

            int insoectionTypeColumnIdForSort = 0;
            string insoectionTypeColumnNameForSort = "";
            if (paginationRequest.sortBy.StartsWith("inspectionControlType_"))
            {
                var controlTypeSortingInfo = paginationRequest.sortBy.Split("_");
                if (controlTypeSortingInfo.Length == 3)
                {
                    insoectionTypeColumnIdForSort = CommonHelper.ParseStringToInt(controlTypeSortingInfo[1]);
                    insoectionTypeColumnNameForSort = controlTypeSortingInfo[2];
                    paginationRequest.sortBy = "controltype_sort_date";
                }
            }
            parameters.Add("@inspectionTypeColumnIdForSort", insoectionTypeColumnIdForSort);
            parameters.Add("@inspectionTypeColumnNameForSort", insoectionTypeColumnNameForSort);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@sortOrder", sortOrder);

            parameters.Add("@buildingid", paginationRequest.Building_Id ?? 0);
            parameters.Add("@plannedfilter", paginationRequest.PlannedFilter ?? 0);

            parameters.Add("@fromdate", paginationRequest.From_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.From_Date) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@tilldate", paginationRequest.To_Date != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.To_Date) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@lastVisitFromDate", paginationRequest.LastVisitFromDate != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastVisitFromDate) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@lastVisitToDate", paginationRequest.LastVisitToDate != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.LastVisitToDate) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@followupFrom", paginationRequest.Followup_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_From) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@followupTo", paginationRequest.Followup_To != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Followup_To) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            parameters.Add("@zipfrom", paginationRequest.ZipFrom != null && paginationRequest.ZipFrom > 0 ? paginationRequest.ZipFrom : 0);
            parameters.Add("@zipto", paginationRequest.ZipTo != null && paginationRequest.ZipTo > 0 ? paginationRequest.ZipTo : 0);

            parameters.Add("@order_id", paginationRequest.Order_Id ?? 0);

            string customerIdsForCP = string.Empty;
            if (paginationRequest.Customer_Ids_For_CP != null && paginationRequest.Customer_Ids_For_CP.Any())
            {
                paginationRequest.Customer_Id = 0;//if the customer ids are passed from customer portal then customer id filter is not needed
                customerIdsForCP = JsonConvert.SerializeObject(paginationRequest.Customer_Ids_For_CP);
            }

            parameters.Add("@customer_id", paginationRequest.Customer_Id ?? 0);
            parameters.Add("@customer_customfieldid", paginationRequest.Customer_CustomFieldId ?? 0);
            parameters.Add("@customer_ids_for_cp", customerIdsForCP);

            parameters.Add("@offer_id", paginationRequest.Offer_Id ?? 0);
            parameters.Add("@customerpriorityid", paginationRequest.CustomerPriorityId ?? 0);

            parameters.Add("@typeId", paginationRequest.TypeId ?? 0);
            parameters.Add("@fabricateId", paginationRequest.FabricateId ?? 0);
            parameters.Add("@modelId", paginationRequest.ModelId ?? 0);

            bool filterServiceAgreement = (paginationRequest.ServiceAgreement != null && paginationRequest.ServiceAgreement == true);
            parameters.Add("@serviceagreement", filterServiceAgreement); // for now it added only for paginate equipments alone
            parameters.Add("@hasnodefaultchecklistonly", (paginationRequest.HasNoDefaultChecklistOnly != null && paginationRequest.HasNoDefaultChecklistOnly == true)); // for now it added only for paginate equipments alone
            parameters.Add("@districtSearchTerm", paginationRequest.DistrictSearchTerm ?? string.Empty);

            parameters.Add("@orderEquipmentStatusId", paginationRequest.OrderEquipmentStatusId ?? 0);
            parameters.Add("@categoryId", paginationRequest.Category_Id ?? 0);
            parameters.Add("@equipmentareaid", paginationRequest.EquipmentAreaId ?? 0);
            parameters.Add("@servicecontractid", paginationRequest.ServiceContractId ?? 0);
            parameters.Add("@availableForRental", paginationRequest.AvailableForRental);

            parameters.Add("@status", paginationRequest.Status ?? -1);
            parameters.Add("@number", string.IsNullOrEmpty(paginationRequest.Number) ? string.Empty : paginationRequest.Number);


            IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            // InspectionStatuses filter
            var InspectionStatuses = string.Empty;
            if (paginationRequest.InspectionStatuses != null && paginationRequest.InspectionStatuses.Any())
            {
                InspectionStatuses = JsonConvert.SerializeObject(paginationRequest.InspectionStatuses);
            }
            parameters.Add("@inspectionStatuses", InspectionStatuses);

            // OwnStatusIds
            string ownStatusIds = string.Empty;
            if (paginationRequest.OwnStatusIds != null && paginationRequest.OwnStatusIds.Any())
            {
                ownStatusIds = JsonConvert.SerializeObject(paginationRequest.OwnStatusIds);
            }
            parameters.Add("@ownStatusIds", ownStatusIds);

            // TypeIds
            string typeIds = string.Empty;
            if (paginationRequest.TypeIds != null && paginationRequest.TypeIds.Any())
            {
                typeIds = JsonConvert.SerializeObject(paginationRequest.TypeIds);
            }
            parameters.Add("@typeIds", typeIds);

            // FabricateIds
            string fabricateIds = string.Empty;
            if (paginationRequest.FabricateIds != null && paginationRequest.FabricateIds.Any())
            {
                fabricateIds = JsonConvert.SerializeObject(paginationRequest.FabricateIds);
            }
            parameters.Add("@fabricateIds", fabricateIds);

            // ModelIds
            string modelIds = string.Empty;
            if (paginationRequest.ModelIds != null && paginationRequest.ModelIds.Any())
            {
                modelIds = JsonConvert.SerializeObject(paginationRequest.ModelIds);
            }
            parameters.Add("@modelIds", modelIds);

            // LatestBookingStatus
            string latestBookingStatusIds = string.Empty;
            if (paginationRequest.LatestBookingStatus != null && paginationRequest.LatestBookingStatus.Count > 0)
            {
                latestBookingStatusIds = JsonConvert.SerializeObject(paginationRequest.LatestBookingStatus);
            }
            parameters.Add("@latestbookingstatus", latestBookingStatusIds);

            // Add cities filter using the same approach
            string citiesFilterIds = string.Empty;
            if (paginationRequest.CitiesFilter != null && paginationRequest.CitiesFilter.Any())
            {
                citiesFilterIds = JsonConvert.SerializeObject(paginationRequest.CitiesFilter);
            }
            parameters.Add("@citiesfilter", citiesFilterIds);

            // 
            string responsibleIds = string.Empty;
            if (paginationRequest.Responsible_Ids != null && paginationRequest.Responsible_Ids.Any())
            {
                responsibleIds = JsonConvert.SerializeObject(paginationRequest.Responsible_Ids);
            }
            parameters.Add("@responsibleIds", responsibleIds);

            if (paginationRequest.Ids == null)
            {
                paginationRequest.Ids = new List<int>();
            }

            var detailFilterApplied = false;
            var inspectionFilterApplied = false;
            string ids = string.Empty;

            if (paginationRequest.DetailFilters != null && paginationRequest.DetailFilters.Any())
            {
                DynamicParameters parameters1 = new DynamicParameters();
                var detailsFiltersJson = JsonConvert.SerializeObject(paginationRequest.DetailFilters, Formatting.None);

                parameters1.Add("@JsonFilter", detailsFiltersJson);
                var equipmentDetails = await _dBProcedureRepository.GetFilteredEquipmentDetails(parameters1);

                if (equipmentDetails != null && equipmentDetails.Any())
                {
                    var equipmentDetailIds = paginationRequest.DetailFilters.Select(x => x.EquipmentDetailId).Distinct().ToList();
                    equipmentDetails = equipmentDetails.Where(x => equipmentDetailIds.Contains(x.EquipmentDetailId)).ToList();

                    var gropuedByEquipmentId = equipmentDetails.GroupBy(x => x.EquipmentId);

                    foreach (var group in gropuedByEquipmentId)
                    {
                        var allDetailSucceeded = group.ToList().All(x => x.IsFilterSucceed);

                        if (allDetailSucceeded)
                        {
                            paginationRequest.Ids.Add(group.Key);
                        }
                    }
                }

                detailFilterApplied = true;
            }

            // pass the ids param to next filter
            ids = paginationRequest.Ids != null && paginationRequest.Ids.Any() ? JsonConvert.SerializeObject(paginationRequest.Ids) : string.Empty;

            // Optimized approach: Pass inspection filters directly to main pagination procedure
            string inspectionFiltersJson = null;
            if (paginationRequest.InspectionFilters != null && paginationRequest.InspectionFilters.Any())
            {
                var controlTypeFilters = new List<object>();
                foreach (var filter in paginationRequest.InspectionFilters)
                {
                    if ((filter.NextVisitFrom != null || filter.NextVisitTo != null) ||
                        (filter.LastVisitFrom != null || filter.LastVisitTo != null) ||
                        (filter.InspectionStatus != null && filter.InspectionStatus.Any()))
                    {
                        var filterObj = new
                        {
                            InspectionControlTypeId = filter.InspectionControlTypeId ?? 0,
                            NextVisitFrom = filter.NextVisitFrom?.ToString("yyyy-MM-dd") ?? "1950-01-01",
                            NextVisitTo = filter.NextVisitTo?.ToString("yyyy-MM-dd") ?? "9999-01-01",
                            LastVisitFrom = filter.LastVisitFrom?.ToString("yyyy-MM-dd") ?? "1950-01-01",
                            LastVisitTo = filter.LastVisitTo?.ToString("yyyy-MM-dd") ?? "9999-01-01",
                            InspectionStatus = JsonConvert.SerializeObject(filter.InspectionStatus ?? new List<string>())
                        };
                        controlTypeFilters.Add(filterObj);
                        inspectionFilterApplied = true;
                    }
                }
                
                if (controlTypeFilters.Any())
                {
                    inspectionFiltersJson = JsonConvert.SerializeObject(controlTypeFilters);
                }
            }

            parameters.Add("@detailFilterApplied", detailFilterApplied ? 1 : 0);
            parameters.Add("@inspectionFilterApplied", inspectionFilterApplied ? 1 : 0);
            parameters.Add("@inspectionFiltersJson", inspectionFiltersJson ?? string.Empty);

            parameters.Add("@ids", ids);

            return parameters;
        }

        //public async Task<List<int>> filterEquipmentInspecitonDetailsOptimized(Tenant tenant, List<InspectionSettingFilter> filters)
        //{
        //    if (filters == null || !filters.Any())
        //    {
        //        return null;
        //    }

        //    DynamicParameters parameters = new DynamicParameters();

        //    // Build the filter parameters for database-level filtering
        //    var controlTypeFilters = new List<object>();

        //    foreach (var filter in filters)
        //    {
        //        if ((filter.NextVisitFrom != null || filter.NextVisitTo != null) ||
        //            (filter.LastVisitFrom != null || filter.LastVisitTo != null) ||
        //            (filter.InspectionStatus != null && filter.InspectionStatus.Any()))
        //        {
        //            var filterObj = new
        //            {
        //                InspectionControlTypeId = filter.InspectionControlTypeId ?? 0,
        //                NextVisitFrom = filter.NextVisitFrom?.ToString("yyyy-MM-dd") ?? "1950-01-01",
        //                NextVisitTo = filter.NextVisitTo?.ToString("yyyy-MM-dd") ?? "9999-01-01",
        //                LastVisitFrom = filter.LastVisitFrom?.ToString("yyyy-MM-dd") ?? "1950-01-01",
        //                LastVisitTo = filter.LastVisitTo?.ToString("yyyy-MM-dd") ?? "9999-01-01",
        //                InspectionStatus = JsonConvert.SerializeObject(filter.InspectionStatus ?? new List<string>()) // Pass as array for JSON
        //            };
        //            controlTypeFilters.Add(filterObj);
        //        }
        //    }

        //    if (!controlTypeFilters.Any())
        //    {
        //        return null;
        //    }

        //    // Serialize the filters to JSON for the stored procedure
        //    string filtersJson = Newtonsoft.Json.JsonConvert.SerializeObject(controlTypeFilters);
        //    parameters.Add("@filtersJson", filtersJson);

        //    IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);
        //    var equipmentIds = await _dBProcedureRepository.FilterEquipmentInspectionDetails(parameters);

        //    return equipmentIds?.ToList() ?? new List<int>();
        //}

        //private async Task<List<int>> filterInspecitonDetails(Tenant tenant, List<InspectionSettingFilter> filters)
        //{
        //    IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

        //    var allInspectionDetails = await _dBProcedureRepository.ReadEquipmentInspectionDetails(0);

        //    bool controlTypeFilterApplied = false;

        //    var filteredEquipments = new Dictionary<int, List<int>>();
        //    var equipmentIds = new List<int>();
        //    foreach (var filter in filters)
        //    {
        //        var controlTypeRecords = allInspectionDetails.Where(x => x.ControlTypeId == filter.InspectionControlTypeId);
        //        if (controlTypeRecords != null && controlTypeRecords.Any())
        //        {
        //            if (filter.NextVisitFrom != null || filter.NextVisitTo != null)
        //            {
        //                controlTypeFilterApplied = true;
        //                filter.IsFilterApplied = true;
        //                if (filter.NextVisitFrom != null)
        //                {
        //                    controlTypeRecords = controlTypeRecords.Where(x => x.CalculatedNextVisitDate != null
        //                                    && x.CalculatedNextVisitDate.Value.Date >= filter.NextVisitFrom.Value.Date);
        //                }
        //                if (filter.NextVisitTo != null)
        //                {
        //                    controlTypeRecords = controlTypeRecords.Where(x => x.CalculatedNextVisitDate != null
        //                                    && x.CalculatedNextVisitDate.Value.Date <= filter.NextVisitTo.Value.Date);
        //                }
        //            }


        //            if (filter.LastVisitFrom != null || filter.LastVisitTo != null)
        //            {
        //                controlTypeFilterApplied = true;
        //                filter.IsFilterApplied = true;
        //                if (filter.LastVisitFrom != null)
        //                {
        //                    controlTypeRecords = controlTypeRecords.Where(x => x.CalculatedLastVisitDate != null
        //                                    && x.CalculatedLastVisitDate.Value.Date >= filter.LastVisitFrom.Value.Date);
        //                }
        //                if (filter.LastVisitTo != null)
        //                {
        //                    controlTypeRecords = controlTypeRecords.Where(x => x.CalculatedLastVisitDate != null
        //                                    && x.CalculatedLastVisitDate.Value.Date <= filter.LastVisitTo.Value.Date);
        //                }
        //            }

        //            if (filter.InspectionStatus != null && filter.InspectionStatus.Any())
        //            {
        //                controlTypeFilterApplied = true;
        //                filter.IsFilterApplied = true;
        //                controlTypeRecords = controlTypeRecords.Where(x => !string.IsNullOrEmpty(x.Status) && filter.InspectionStatus.Contains(x.Status));
        //            }

        //            if (filter.IsFilterApplied == true && controlTypeRecords != null && controlTypeRecords.Any())
        //            {
        //                // filter.FilteredEquipmentIds = new List<int>() { };
        //                equipmentIds.AddRange(controlTypeRecords.Select(x => x.EquipmentId));
        //            }
        //        }
        //    }

        //    if (controlTypeFilterApplied)
        //    {
        //        return equipmentIds;
        //    }
        //    else
        //    {
        //        return null;
        //    }
        //}

        [AutomaticRetry(Attempts = 0)]
        public async Task ImportEquipmentsInBackground(Tenant tenant, int userId, string filePath)
        {
            IDBRepository<CommonBackgroundJob> commonBackgroundjobRepository = new DBRepository<CommonBackgroundJob>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            NotificationSaverServices notificationSaverServices = new NotificationSaverServices(_configuration, _connectionStringProvider, _backgroundActionsManager, tenant);

            CommonBackgroundJob backgroundJob = new CommonBackgroundJob();
            backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_OPEN;
            backgroundJob.ModuleId = (int)ModuleIdConstants.EQUIPMENT;
            backgroundJob.Description = "";
            backgroundJob.CreatedOn = DateTime.Now;
            backgroundJob.CreatedBy = userId;
            backgroundJob = await commonBackgroundjobRepository.Add(backgroundJob);

            //add the notification
            await notificationSaverServices.AddNotification($"Equipment import started with file {Path.GetFileName(filePath)}", userId, 0, 0, Constants.NOTIFICATION_STATUS_INFO, null);

            try
            {
                //
                IDBRepository<SystemConfiguration> _systemConfgiurationRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<DAL.Models.Translation> _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository = new DBRepository<EquipmentRefrigerantDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<Refrigerant> _equipmentRefrigerentRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentDetail> _equipmentDetailRepository = new DBRepository<EquipmentDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository = new DBRepository<EquipmentDetailType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentInspectionDetail> _equipmentInspectionTypesRepository = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<InspectionControlType> _inspectionTypesRepository = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var systemConfig = await _systemConfgiurationRepo.GetSingle(x => x.Id != 0);
                bool equipmenntAsMachine = systemConfig != null && systemConfig.Equipment_As_Machine == true;
                bool hasFacilityAddress = systemConfig != null && systemConfig.ShowFaciltiesAddress == true;
                bool isDefaultInspection = systemConfig != null && systemConfig.InspectionBy == Constants.EQUIPMENT_DEFAULT_INSPECTION;

                var allEquipmentDetails = await _equipmentDetailRepository.GetAll();
                allEquipmentDetails = allEquipmentDetails.OrderBy(x => x.Name).ToList();
                var allEquipmentDetailTypes = await _equipmentDetailTypeRepository.GetAll();

                var allEquipmentInspectionTypes = await _equipmentInspectionTypesRepository.GetAll();
                var allInspectionTypes = await _inspectionTypesRepository.GetAll();

                var equipments = await ExtractDataFromXlsx(tenant, filePath, allEquipmentDetails, allInspectionTypes, equipmenntAsMachine, hasFacilityAddress, isDefaultInspection);

                await importEquipments(tenant, equipments, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes, equipmenntAsMachine, hasFacilityAddress);

                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_COMPLETED;
                await commonBackgroundjobRepository.Update(backgroundJob);

                await notificationSaverServices.AddNotification($"Equipment import completed with file {Path.GetFileName(filePath)}", userId, 0, 0, Constants.NOTIFICATION_STATUS_SUCCESS, null);

            }
            catch (Exception ex)
            {
                backgroundJob.CompletedOn = DateTime.Now;
                backgroundJob.Status = Constants.COMMON_BACKGROUND_JOB_STATUS_ERROR;
                backgroundJob.Description = ex.ToString();
                await commonBackgroundjobRepository.Update(backgroundJob);

                //add the notification
                await notificationSaverServices.AddNotification("Equipment import failed with error!", userId, 0, 0, Constants.NOTIFICATION_STATUS_ERROR, ex.ToString());
            }
        }

        private async Task importEquipments(Tenant tenant, List<EquipmentWithRefrigerentDetail> equipments,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<EquipmentDetailType> allEquipmentDetailTypes,
            IEnumerable<EquipmentInspectionDetail> allEquipmentInspectionTypes,
            IEnumerable<InspectionControlType> allInspectionTypes,
            bool equipmenntAsMachine, bool hasFacilityAddress)
        {
            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var existingObjs = await _equipmentRepository.GetAll();

            var equipmentsWithIds = equipments.Where(x => x.Id > 0);
            var equipmentsWithNoIds = equipments.Where(x => x.Id == 0);

            List<int> addedOrUpdatedEquipmentIds = new List<int>();
            if (equipmentsWithIds != null && equipmentsWithIds.Any())
            {
                var equipmentsGroupById = equipments.GroupBy(x => x.Id);

                foreach (var equipmentGroupById in equipmentsGroupById)
                {
                    var items = equipmentGroupById.ToList();

                    var item = items.FirstOrDefault();

                    var newEquipmentObj = await constructEquipmentList(tenant, existingObjs, item, items, equipmenntAsMachine, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes);
                    if (newEquipmentObj != null && newEquipmentObj.Id != 0)
                    {
                        addedOrUpdatedEquipmentIds.Add(newEquipmentObj.Id);
                    }
                }
            }

            if (equipmentsWithNoIds != null && equipmentsWithNoIds.Any())
            {
                foreach (var item in equipmentsWithNoIds)
                {
                    var items = new List<EquipmentWithRefrigerentDetail>() { item };
                    var newEquipmentObj = await constructEquipmentList(tenant, existingObjs, item, items, equipmenntAsMachine, allEquipmentDetails, allEquipmentDetailTypes, allEquipmentInspectionTypes, allInspectionTypes);
                    if (newEquipmentObj != null && newEquipmentObj.Id != 0)
                    {
                        addedOrUpdatedEquipmentIds.Add(newEquipmentObj.Id);
                    }
                }
            }

            if (addedOrUpdatedEquipmentIds != null && addedOrUpdatedEquipmentIds.Count > 0)
            {
                await Hangfire_InsertChangeLogAndRunProcedureToUpdateEquipmentPaginationView(tenant.DBName, addedOrUpdatedEquipmentIds);

                //sync to erp
                await SyncEquipmentsToErp(tenant.DBName, addedOrUpdatedEquipmentIds);
            }
        }

        private async Task<Equipment> constructEquipmentList(
            Tenant tenant,
            IEnumerable<Equipment> existingObjs,
            EquipmentWithRefrigerentDetail item,
            List<EquipmentWithRefrigerentDetail> items,
            bool equipmenntAsMachine,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<EquipmentDetailType> allEquipmentDetailTypes,
            IEnumerable<EquipmentInspectionDetail> allEquipmentInspectionTypes,
            IEnumerable<InspectionControlType> allInspectionTypes)
        {
            //
            IDBRepository<SystemConfiguration> _systemConfgiurationRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository = new DBRepository<EquipmentRefrigerantDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Refrigerant> _equipmentRefrigerentRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetail> _equipmentDetailRepository = new DBRepository<EquipmentDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository = new DBRepository<EquipmentDetailType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentInspectionDetail> _equipmentInspectionTypesRepository = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InspectionControlType> _inspectionTypesRepository = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);


            var existingObj = existingObjs.FirstOrDefault(x => x.Id == item.Id);

            if (existingObj == null) existingObj = new Equipment();

            existingObj.Customer_Id = item.Customer_Id;
            existingObj.Building_Id = item.Building_Id;
            existingObj.Number = item.Number;
            existingObj.Machine = item.Machine;
            existingObj.Type_Id = item.Type_Id;
            existingObj.Fabricate_Id = item.Fabricate_Id;
            existingObj.Model_Id = item.Model_Id;
            existingObj.Serial_Number = item.Serial_Number;
            existingObj.Barcode = item.Barcode;
            existingObj.ServiceInterval = item.ServiceInterval;
            existingObj.Status_Id = item.Status_Id;
            existingObj.IsActive = item.IsActive;
            existingObj.AvailableForRental = item.AvailableForRental;
            existingObj.Info = item.Info;
            existingObj.Comment = item.Comment;
            existingObj.FollowUp = item.FollowUp;
            existingObj.CalculatedNextVisitDate = item.CalculatedNextVisitDate;

            existingObj.Pnr = item.Pnr;
            existingObj.CategoryId = item.CategoryId;
            existingObj.Model_Details = item.Model_Details;
            existingObj.EquipmentAreaId = item.EquipmentAreaId;
            existingObj.Location = item.Location;
            existingObj.HourMeter = item.HourMeter;
            existingObj.Year = item.Year;
            existingObj.Swl = item.Swl;
            existingObj.DeactivateNotification = item.DeactivateNotification;

            existingObj.Warrenty_Due = item.Warrenty_Due;
            existingObj.Install_Date = item.Install_Date;
            existingObj.LeakInterval = item.LeakInterval;
            existingObj.Unit_Placement = item.Unit_Placement;
            existingObj.IsServiceAgreement = item.IsServiceAgreement;
            existingObj.AirVolume_Supply = item.AirVolume_Supply;
            existingObj.AirVolume_Deduction = item.AirVolume_Deduction;
            //if (equipmenntAsMachine)
            //{
            //}
            //else
            //{
            //}


            if (existingObj.Id == 0)
            {
                // existingObj.IsActive = true;
                existingObj = await _equipmentRepository.Add(existingObj, true);
            }
            else
            {
                existingObj = await _equipmentRepository.Update(existingObj, true);
            }

            if (item.DetailVales != null && item.DetailVales.Any())
            {
                var exisitngEquipmentDetailTypes = allEquipmentDetailTypes.Where(x => x.EquipmentId == existingObj.Id);
                foreach (var equipmentDetail in allEquipmentDetails)
                {
                    if (item.DetailVales.ContainsKey(equipmentDetail.Name) && !string.IsNullOrEmpty(item.DetailVales[equipmentDetail.Name]))
                    {
                        var equipmentDetailTypeValue = item.DetailVales[equipmentDetail.Name];

                        var exisitngEquipmentDetailType = exisitngEquipmentDetailTypes.FirstOrDefault(x => x.EquipmentDetailId == equipmentDetail.Id);
                        bool valueExists = false;
                        if (exisitngEquipmentDetailType == null)
                        {
                            exisitngEquipmentDetailType = new EquipmentDetailType()
                            {
                                EquipmentDetailId = equipmentDetail.Id,
                                EquipmentId = existingObj.Id,
                            };
                        }

                        if (equipmentDetail.InputType == "text")
                        {
                            exisitngEquipmentDetailType.Text = equipmentDetailTypeValue;
                            if (!string.IsNullOrEmpty(exisitngEquipmentDetailType.Text))
                            {
                                valueExists = true;
                            }
                        }
                        else if (equipmentDetail.InputType == "number")
                        {
                            exisitngEquipmentDetailType.NumericValue = CommonHelper.ParseStringToDecimal(equipmentDetailTypeValue);
                            if (exisitngEquipmentDetailType.NumericValue != null)
                            {
                                valueExists = true;
                            }
                        }
                        else if (equipmentDetail.InputType == "select")
                        {
                            //exisitngEquipmentDetailType.OptionValue = equipmentDetailTypeValue;
                            var selectedOptionText = equipmentDetailTypeValue;
                            if (!string.IsNullOrEmpty(selectedOptionText))
                            {
                                var options = new List<EquipmentDetailSelectOption>();
                                try
                                {
                                    options = JsonConvert.DeserializeObject<List<EquipmentDetailSelectOption>>(equipmentDetail.Options);
                                    if (options != null && options.Any())
                                    {
                                        var selectedOption = options.FirstOrDefault(x => x.label == selectedOptionText);
                                        if (selectedOption != null)
                                        {
                                            exisitngEquipmentDetailType.OptionValue = selectedOption.value;
                                            valueExists = true;
                                        }
                                    }
                                }
                                catch
                                {

                                }
                            }
                        }

                        if (exisitngEquipmentDetailType.Id == 0)
                        {
                            if (valueExists)
                            {
                                exisitngEquipmentDetailType = await _equipmentDetailTypeRepository.Add(exisitngEquipmentDetailType);
                            }
                        }
                        else
                        {
                            exisitngEquipmentDetailType = await _equipmentDetailTypeRepository.Update(exisitngEquipmentDetailType);
                        }
                    }
                }
            }

            if (item.InspectionTypes != null && item.InspectionTypes.Any())
            {
                var exisitngEquipmentInspectionTypes = allEquipmentInspectionTypes.Where(x => x.EquipmentId == existingObj.Id);
                foreach (var inspectionType in allInspectionTypes)
                {
                    if (item.InspectionTypes.ContainsKey(inspectionType.Name))
                    {
                        var equipmentInspectionValue = item.InspectionTypes[inspectionType.Name];
                        var exisitngEquipmentInspectionType = exisitngEquipmentInspectionTypes.FirstOrDefault(x => x.ControlTypeId == inspectionType.Id);

                        bool valueExists = true;

                        if (exisitngEquipmentInspectionType == null)
                        {
                            exisitngEquipmentInspectionType = new EquipmentInspectionDetail()
                            {
                                ControlTypeId = inspectionType.Id,
                                EquipmentId = existingObj.Id,
                                ServiceInterval = inspectionType.Interval
                            };
                        }

                        if (equipmentInspectionValue != null)
                        {
                            if (equipmentInspectionValue.CalculatedLastVisitDate != null || equipmentInspectionValue.CalculatedNextVisitDate != null)
                            {
                                exisitngEquipmentInspectionType.CalculatedLastVisitDate = equipmentInspectionValue.CalculatedLastVisitDate;
                                exisitngEquipmentInspectionType.CalculatedNextVisitDate = equipmentInspectionValue.CalculatedNextVisitDate;

                                valueExists = true;
                            }
                        }

                        if (exisitngEquipmentInspectionType.Id == 0)
                        {
                            if (valueExists)
                            {
                                exisitngEquipmentInspectionType = await _equipmentInspectionTypesRepository.Add(exisitngEquipmentInspectionType);
                            }
                        }
                        else
                        {
                            exisitngEquipmentInspectionType = await _equipmentInspectionTypesRepository.Update(exisitngEquipmentInspectionType);
                        }
                    }
                }
            }

            if (items.Any(x => x.Refrigerant_Id != null && x.Refrigerant_Id > 0))
            {
                var newRefrigerentDetails = new List<EquipmentRefrigerantDetail>();
                int circleNo = 0;
                foreach (var equipmentRow in items)
                {
                    if (item.Refrigerant_Id != null && item.Refrigerant_Id > 0)
                    {
                        circleNo++;

                        var newRefrigerentDetail = new EquipmentRefrigerantDetail()
                        {
                            EquipmentId = existingObj.Id,
                            Refrigerant_Id = equipmentRow.Refrigerant_Id,
                            Refrigerant_Volume = equipmentRow.Refrigerant_Volume,
                            Cooling_Performance = equipmentRow.Cooling_Performance,
                            Heat_Performance = equipmentRow.Heat_Performance,
                            CO2 = equipmentRow.CO2,
                            GWP = equipmentRow.GWP,
                            LDS = equipmentRow.LDS,
                            HLS = equipmentRow.HLS,
                            CircleNo = circleNo
                        };

                        newRefrigerentDetails.Add(newRefrigerentDetail);
                    }
                }

                await _equipmentRefrigerentDetailRepository.DeleteMultiple(x => x.EquipmentId == existingObj.Id, true);
                await _equipmentRefrigerentDetailRepository.AddMultiple(newRefrigerentDetails, true);

            }

            return existingObj;
        }

        private async Task<List<EquipmentWithRefrigerentDetail>> ExtractDataFromXlsx(Tenant tenant, string filePath,
            IEnumerable<EquipmentDetail> allEquipmentDetails,
            IEnumerable<InspectionControlType> allInspectionTypes,
            bool equipmenntAsMachine,
            bool hasFacilityAddress,
            bool isDefaultInspection)
        {
            //
            IDBRepository<SystemConfiguration> _systemConfgiurationRepo = new DBRepository<SystemConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<DAL.Models.Translation> _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentRefrigerantDetail> _equipmentRefrigerentDetailRepository = new DBRepository<EquipmentRefrigerantDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<Refrigerant> _equipmentRefrigerentRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetail> _equipmentDetailRepository = new DBRepository<EquipmentDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentDetailType> _equipmentDetailTypeRepository = new DBRepository<EquipmentDetailType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentInspectionDetail> _equipmentInspectionTypesRepository = new DBRepository<EquipmentInspectionDetail>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<InspectionControlType> _inspectionTypesRepository = new DBRepository<InspectionControlType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Customer> _customerRepository = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentType> _equipmentTypeRepository = new DBRepository<EquipmentType>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentFabricate> _equipmentFabricateRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentModel> _equipmentModelRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Refrigerant> _refrigerantRepository = new DBRepository<Refrigerant>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentCategory> _equipmentCategoriesRepository = new DBRepository<EquipmentCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentArea> _equipmentAreaRepository = new DBRepository<EquipmentArea>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<EquipmentOwnStatusList> _equipmentOwnStatusRepository = new DBRepository<EquipmentOwnStatusList>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<FieldCustomization> _fieldCustomizationRepository = new DBRepository<FieldCustomization>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            IDBRepository<Building> buildingRepository = new DBRepository<Building>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<CustomerBuilding> customerBuildingRepository = new DBRepository<CustomerBuilding>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            var equipmentFields = await _fieldCustomizationRepository.GetMultiple(x => x.Module == nameof(Equipment).ToLower() && x.Type == "field");
            var activeFieldNames = equipmentFields.Select(x => x.FieldName.ToLower());


            List<EquipmentWithRefrigerentDetail> models = new List<EquipmentWithRefrigerentDetail>();
            FileInfo file = new FileInfo(filePath);
            using (ExcelPackage package = new ExcelPackage(file))
            {
                var workSheet = package.Workbook.Worksheets[0];
                var cells = workSheet.Cells;
                bool read = true;
                int row = 2;//start from the 2nd row. first row inspection type header, equipment headers

                var allCustomers = await _customerRepository.GetAllWithProjection<DTO_CustomerSimplifiedModelWithNameAndCustomNumber>();
                // var allEquipments = await _equipmentRepository.GetAll();
                var allEquipmentTypes = await _equipmentTypeRepository.GetAll();

                var allEquipmentFabricates = await _equipmentFabricateRepository.GetAll();
                var allEquipmentFabricatesList = allEquipmentFabricates.ToList();

                var allEquipmentModels = await _equipmentModelRepository.GetAll();
                var allEquipmentModelsList = allEquipmentModels.ToList();

                var allRefrigerants = await _refrigerantRepository.GetAll();
                var allEquipmentCategories = await _equipmentCategoriesRepository.GetAll();
                var allEquipmentAreas = await _equipmentAreaRepository.GetAll();

                var allStatus = await _equipmentOwnStatusRepository.GetAll();


                while (read)
                {
                    row++;
                    var columnIndex = 0;
                    EquipmentWithRefrigerentDetail model = new EquipmentWithRefrigerentDetail();

                    // A
                    // Id
                    model.Id = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text); ;
                    columnIndex++;

                    // B
                    {
                        // Name
                        var customerNumber = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        if (customerNumber > 0)
                        {
                            var customerObj = allCustomers.FirstOrDefault(x => x.Custom_Number == customerNumber);
                            model.Customer_Id = customerObj?.Id;
                        }
                        columnIndex++;
                    }

                    // C
                    {
                        // Name
                        if ((model.Customer_Id == null || model.Customer_Id == 0))
                        {
                            var customerName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(customerName))
                            {
                                var customerObj = allCustomers.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == customerName.ToLower());
                                model.Customer_Id = customerObj?.Id;
                            }
                        }
                        columnIndex++;
                    }

                    // D
                    var customerPhone = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // E
                    var customerEmail = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    if (hasFacilityAddress)
                    {
                        // F
                        var buildingId = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        if (buildingId > 0)
                        {
                            model.Building_Id = buildingId;
                        }
                        columnIndex++;

                        // G
                        var buildingName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(buildingName) && !string.IsNullOrWhiteSpace(buildingName) && model.Customer_Id != null && model.Customer_Id > 0)
                        {
                            string address = buildingName;
                            string shortName = buildingName;

                            if (buildingName.Contains(","))
                            {
                                var addressParts = buildingName.Split(',');
                                if (addressParts != null && addressParts.Length > 0)
                                {
                                    shortName = addressParts[0];
                                    address = addressParts[1];
                                }
                            }

                            if (model.Building_Id == null || model.Building_Id == 0)
                            {
                                var relatedCustomerBuildings = await customerBuildingRepository.GetMultiple(x => x.Customer_Id == model.Customer_Id);
                                if (relatedCustomerBuildings != null && relatedCustomerBuildings.Count() > 0)
                                {
                                    var relatedCustomerBuildingIds = relatedCustomerBuildings.Select(x => x.Building_Id).Distinct().ToList();
                                    if (relatedCustomerBuildingIds != null)
                                    {
                                        var relatedBuildings = await buildingRepository.GetMultiple(x => relatedCustomerBuildingIds.Contains(x.Id));
                                        var relatedBuilding = relatedBuildings.FirstOrDefault(x => (x.Address != null && x.Address.ToLower() == address.ToLower())
                                                                            || (x.Short_Name != null && x.Short_Name.ToLower() == shortName.ToLower()));
                                        if (relatedBuilding != null)
                                        {
                                            model.Building_Id = relatedBuilding.Id;
                                        }
                                    }
                                }
                            }

                            if (model.Building_Id == null || model.Building_Id == 0)
                            {
                                Building building = new Building();
                                building.Address = address;
                                building.Short_Name = shortName;
                                building = await buildingRepository.Add(building);

                                CustomerBuilding customerBuilding = new CustomerBuilding();
                                customerBuilding.Customer_Id = (int)model.Customer_Id;
                                customerBuilding.Building_Id = building.Id;
                                customerBuilding = await customerBuildingRepository.Add(customerBuilding);

                                model.Building_Id = building.Id;
                            }
                        }
                        columnIndex++;
                    }

                    // F
                    // Number
                    model.Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // G
                    // Machine
                    model.Machine = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // H
                    {
                        // Type
                        var typeName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(typeName))
                        {
                            var typeObj = allEquipmentTypes.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == typeName.ToLower());
                            model.Type_Id = typeObj?.Id;
                        }
                        columnIndex++;
                    }

                    // I
                    {
                        // Fabricate_Id
                        var fabricateName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(fabricateName))
                        {
                            var fabricateObj = allEquipmentFabricatesList.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Trim() == fabricateName.ToLower().Trim());
                            if (fabricateObj == null)
                            {
                                fabricateObj = new EquipmentFabricate()
                                {
                                    Name = fabricateName,
                                    IsActive = true
                                };

                                fabricateObj = await _equipmentFabricateRepository.Add(fabricateObj, true);

                                allEquipmentFabricatesList.Add(fabricateObj);
                            }
                            model.Fabricate_Id = fabricateObj.Id;
                        }

                        columnIndex++;
                    }

                    // J
                    {
                        // Model_Id
                        var modelName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(modelName))
                        {
                            var modelObj = allEquipmentModelsList.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower().Trim() == modelName.ToLower().Trim());
                            if (modelObj == null)
                            {
                                modelObj = new EquipmentModel()
                                {
                                    Name = modelName,
                                    IsActive = true
                                };

                                if (model.Fabricate_Id != null && model.Fabricate_Id > 0)
                                {
                                    modelObj.FabricateId = model.Fabricate_Id;
                                }

                                modelObj = await _equipmentModelRepository.Add(modelObj, true);

                                allEquipmentModelsList.Add(modelObj);
                            }

                            model.Model_Id = modelObj?.Id;
                        }
                        columnIndex++;
                    }

                    // K
                    // Serial_Number
                    model.Serial_Number = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // L
                    // Barcode
                    model.Barcode = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                    columnIndex++;

                    // M
                    // ServiceInterval
                    model.ServiceInterval = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                    columnIndex++;



                    if (activeFieldNames.Contains(nameof(Equipment.Status_Id).ToLower()))
                    {
                        // Status
                        var statusName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(statusName))
                        {
                            var statusObj = allStatus.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == statusName.ToLower());
                            model.Status_Id = statusObj?.Id;
                        }
                        columnIndex++;
                    }


                    if (activeFieldNames.Contains(nameof(Equipment.IsActive).ToLower()))
                    {
                        // O
                        model.IsActive = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }


                    if (activeFieldNames.Contains(nameof(Equipment.AvailableForRental).ToLower()))
                    {
                        // P
                        model.AvailableForRental = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Info).ToLower()))
                    {
                        // Q
                        model.Info = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Comment).ToLower()))
                    {
                        // R
                        model.Comment = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }


                    if (activeFieldNames.Contains(nameof(Equipment.FollowUp).ToLower()))
                    {
                        // S
                        model.FollowUp = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Pnr).ToLower()))
                    {
                        // V
                        model.Pnr = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.CategoryId).ToLower()))
                    {
                        // Category_Id
                        var categoryName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(categoryName))
                        {
                            var categoryObj = allEquipmentCategories.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == categoryName.ToLower());
                            model.CategoryId = categoryObj?.Id;
                        }
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Model_Details).ToLower()))
                    {
                        // X
                        model.Model_Details = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.EquipmentAreaId).ToLower()))
                    {
                        // Category_Id
                        var areaName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            var areaObj = allEquipmentAreas.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == areaName.ToLower());
                            model.EquipmentAreaId = areaObj?.Id;
                        }
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Location).ToLower()))
                    {
                        // Y
                        model.Location = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.HourMeter).ToLower()))
                    {
                        // Z
                        model.HourMeter = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }


                    if (activeFieldNames.Contains(nameof(Equipment.Year).ToLower()))
                    {
                        // AA
                        model.Year = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Swl).ToLower()))
                    {
                        // AB
                        model.Swl = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.DeactivateNotification).ToLower()))
                    {
                        // AC
                        model.DeactivateNotification = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (equipmenntAsMachine)
                    {
                        //
                    }
                    else
                    {
                        // V
                        {
                            // Refrigerant_Id
                            var refrigerantName = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!string.IsNullOrEmpty(refrigerantName))
                            {
                                var refrigerantObj = allRefrigerants.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == refrigerantName.ToLower());
                                model.Refrigerant_Id = refrigerantObj?.Id;
                            }
                            columnIndex++;
                        }

                        // W
                        model.Refrigerant_Volume = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // X
                        model.Cooling_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Y
                        model.Heat_Performance = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;

                        // Z
                        model.GWP = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AA
                        model.CO2 = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AB
                        model.LDS = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;

                        // AC
                        model.HLS = CommonHelper.ParseStringToDecimal(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Warrenty_Due).ToLower()))
                    {
                        // AD
                        model.Warrenty_Due = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Install_Date).ToLower()))
                    {
                        // AE
                        model.Install_Date = CommonHelper.ParseStringToDate(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.LeakInterval).ToLower()))
                    {
                        // AF
                        model.LeakInterval = CommonHelper.ParseStringToInt(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.Unit_Placement).ToLower()))
                    {
                        // AG
                        model.Unit_Placement = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.IsServiceAgreement).ToLower()))
                    {
                        // AH
                        model.IsServiceAgreement = CommonHelper.ParseStringToBoolean(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Supply).ToLower()))
                    {
                        // AH
                        model.AirVolume_Supply = CommonHelper.ParseStringToLong(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    if (activeFieldNames.Contains(nameof(Equipment.AirVolume_Deduction).ToLower()))
                    {
                        // AI
                        model.AirVolume_Deduction = CommonHelper.ParseStringToLong(cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text);
                        columnIndex++;
                    }

                    model.DetailVales = new Dictionary<string, string>();
                    if (allEquipmentDetails != null && allEquipmentDetails.Any())
                    {
                        foreach (var equipmentDetail in allEquipmentDetails)
                        {
                            var strValue = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            if (!model.DetailVales.ContainsKey(equipmentDetail.Name))
                            {
                                model.DetailVales.Add(equipmentDetail.Name, strValue);
                            }
                            columnIndex++;
                        }
                    }

                    {
                        var rentedOrderText = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                        columnIndex++;
                    }

                    model.InspectionTypes = new Dictionary<string, EquipmentInspectionDetail>();
                    if (allInspectionTypes != null && allInspectionTypes.Any())
                    {
                        foreach (var inspectionType in allInspectionTypes)
                        {
                            var lastVisit = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;
                            var nextVisit = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                            columnIndex++;

                            if (isDefaultInspection)
                            {
                                var status = cells[$"{Constants.EXCEL_COLUMNS[columnIndex]}{row}"].Text;
                                columnIndex++;
                            }

                            if (!model.InspectionTypes.ContainsKey(inspectionType.Name))
                            {
                                model.InspectionTypes.Add(inspectionType.Name, new EquipmentInspectionDetail()
                                {
                                    CalculatedLastVisitDate = CommonHelper.ParseStringToDate(lastVisit),
                                    CalculatedNextVisitDate = CommonHelper.ParseStringToDate(nextVisit)
                                });
                            }
                        }
                    }


                    if (string.IsNullOrEmpty(model.Number) && string.IsNullOrEmpty(model.Machine) && string.IsNullOrEmpty(model.Serial_Number))
                    {
                        read = false;
                    }
                    else
                    {
                        models.Add(model);
                    }

                }
            }
            return models;
        }

        /// <summary>
        /// Method to import all change log for all/passed equipments, and update equipment view table
        /// </summary>
        /// <param name="dbName">The recipient's email address.</param>
        /// <param name="equipmentIds">Pass the list of equipment ids for which you want to update the view table, IF None passed, then ALL equipment will be considered</param>
        public async Task Hangfire_InsertChangeLogAndRunProcedureToUpdateEquipmentPaginationView(string dbName, List<int> equipmentIds)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            IDBRepository<Equipment> _equipmentRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<ChangeLog> _changeLogRepository = new DBRepository<ChangeLog>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBProcedureRepository _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            if (equipmentIds == null || equipmentIds.Count == 0)
            {
                var allEqs = await _equipmentRepository.GetAllWithProjection<DTO_EquipmentSimplifiedModel>();
                if (allEqs != null)
                {
                    equipmentIds = allEqs.Select(x => x.Id).ToList();
                }
            }

            if (equipmentIds != null && equipmentIds.Count > 0)
            {
                foreach (var equipmentId in equipmentIds)
                {
                    ChangeLog changeLog = new ChangeLog();
                    changeLog.PrimaryKeyValue = equipmentId;
                    changeLog.TableName = "Equipment";
                    changeLog.OperationType = 'U';
                    changeLog.ChangeTimestamp = DateTime.Now;
                    changeLog.Processed = false;
                    changeLog.Purpose = "equipment_pagination";
                    await _changeLogRepository.Add(changeLog);
                }

                await _dBProcedureRepository.UpdateEquipmentPaginationView();
            }
        }


        #region Equipment_ERP_Syncing
        [AutomaticRetry(Attempts = 0)]
        public async Task BulkSyncAllEquipmentToErp(string dbName, bool sync_only_failed)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }
            IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            // IDBRepository<Inspection> _inspectionsRepository = new DBRepository<Inspection>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

            // var notApprovedInspections = await _inspectionsRepository.GetMultiple(x => x.Status == Constants.INSPECTION_STATUS_NOT_APPROVED);
            // var notApprovedInspectionsEquipmentIds = notApprovedInspections.Where(x => x.EquipmentId != null && x.EquipmentId != 0).Select(x => x.EquipmentId);
            var allEquipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModel>(x => !string.IsNullOrEmpty(x.Barcode)
                                                                                                                            && x.SensorId == null);
            if (sync_only_failed)
            {
                allEquipments = await _equipmentsRepository.GetMultipleWithProjection<DTO_EquipmentSimplifiedModel>(x => !string.IsNullOrEmpty(x.Barcode)
                                                                                                                            && !string.IsNullOrEmpty(x.IntegrationErrorMessage));
            }
            var allEquipmentIds = allEquipments.Where(x => !string.IsNullOrEmpty(x.Barcode) && x.Barcode.Length == 7).Select(x => x.Id).ToList();

            var allEquipmentDbModels = await _equipmentsRepository.GetMultiple(x => x.Id != 0 && allEquipmentIds.Contains(x.Id));

                //await SyncEquipmentsToErp(dbName, currentIds);
            IDBRepository<EquipmentModel> _equipmentModelsRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            IDBRepository<EquipmentFabricate> _equipmentFabricatesRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var allModels = await _equipmentModelsRepository.GetAll();
            var allFabricates = await _equipmentFabricatesRepository.GetAll();

            if (allEquipmentDbModels.Any())
            {
                IAzureStorageServices azureStorageServices = new AzureStorageServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, _logger, _serviceScopeFactory, tenant);
                DigiQuipServices digiQuipServices = new DigiQuipServices(_configuration, _digiQuipAppSettings, _connectionStringProvider, _backgroundActionsManager, _logger, _mapper, tenant, _secondarySharePointGraphServices, azureStorageServices);

                int count = 0;
                foreach (var equipment in allEquipmentDbModels)
                {
                    try
                    {
                        EquipmentModel equipmentModel = null;
                        if (equipment.Model_Id != null && equipment.Model_Id != 0)
                        {
                            equipmentModel = allModels.FirstOrDefault(x => x.Id == (int)equipment.Model_Id);
                        }
                        EquipmentFabricate fabricateModel = null;
                        if (equipment.Fabricate_Id != null && equipment.Fabricate_Id != 0)
                        {
                            fabricateModel = allFabricates.FirstOrDefault(x => x.Id == (int)equipment.Fabricate_Id);
                        }

                        await digiQuipServices.SyncEquipment(tenant.Domain, equipment, equipmentModel, fabricateModel);
                        count++;
                    }
                    catch (Exception ex)
                    {
                        equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                        await _equipmentsRepository.Update(equipment);
                    }
                    await Task.Delay(1000); // Sleep for 1000 ms = 1 second
                }
            }
            
        }

        public async Task SyncEquipmentsToErp(string dbName, List<int> equipment_ids)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            IDBRepository<EnabledIntegration> _enabledIntegrationRepo = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            var _enabledIntegration = await _enabledIntegrationRepo.GetSingle(x => x.Id != 0);
            if (_enabledIntegration != null && !string.IsNullOrEmpty(_enabledIntegration.Integrations))
            {
                var integrations = JsonConvert.DeserializeObject<List<string>>(_enabledIntegration.Integrations);

                //20-12-2024 - COMMENTING THIS OUT UNTIL KENT CONFIRMS


                if (integrations.Contains(Integrations.VISMA_BUSINESS))
                {
                    if (equipment_ids != null && equipment_ids.Count == 0)
                    {
                        if (equipment_ids.Count == 1)
                        {
                            //if it is just 1 record, do it directly
                            IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<EquipmentModel> _equipmentModelsRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            VismaBusinessServices vismaBusinessServices = new VismaBusinessServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);

                            int equipmentId = equipment_ids.FirstOrDefault();
                            var equipment = await _equipmentsRepository.GetById(equipmentId);
                            if (equipment != null)
                            {
                                string equipmentNameFromModel = string.Empty;
                                if (equipment.Model_Id != null && equipment.Model_Id != 0)
                                {
                                    var equipmentModel = await _equipmentModelsRepository.GetSingle(x => x.Id == equipment.Model_Id);
                                    if (equipmentModel != null)
                                    {
                                        equipmentNameFromModel = equipmentModel.Name;
                                    }
                                }

                                if (string.IsNullOrEmpty(equipmentNameFromModel))
                                {
                                    equipmentNameFromModel = equipment.Model_Details;
                                }
                                try
                                {
                                    await vismaBusinessServices.Sync_EquipmentSerialNumberOn_Orgnum7(equipment.Serial_Number, equipmentNameFromModel, true);
                                }
                                catch (Exception ex)
                                {
                                    equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                                    await _equipmentsRepository.Update(equipment);
                                    throw;
                                }
                            }
                        }
                        else
                        {
                            //if multiple, then run it under hangfire
                            Hangfire.BackgroundJob.Enqueue(() => Hangfire_SyncEquipmentsToVismaBusiness(dbName, equipment_ids));
                        }
                    }
                }

                //DigiQuip
                if (integrations.Contains(Integrations.DIGIQUIP))
                {
                    if (equipment_ids != null && equipment_ids.Count > 0)
                    {
                        if (equipment_ids.Count == 1)
                        {
                            IAzureStorageServices azureStorageServices = new AzureStorageServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, _logger, _serviceScopeFactory, tenant);
                            DigiQuipServices digiQuipServices = new DigiQuipServices(_configuration, _digiQuipAppSettings, _connectionStringProvider, _backgroundActionsManager, _logger, _mapper, tenant, _secondarySharePointGraphServices, azureStorageServices);
                            IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<EquipmentModel> _equipmentModelsRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<EquipmentFabricate> _equipmentFabricatesRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            int equipmentId = equipment_ids.FirstOrDefault();
                            var equipment = await _equipmentsRepository.GetById(equipmentId);
                            if (equipment != null)
                            {
                                EquipmentModel equipmentModel = null;
                                if (equipment.Model_Id != null && equipment.Model_Id != 0)
                                {
                                    equipmentModel = await _equipmentModelsRepository.GetById((int)equipment.Model_Id);
                                }

                                EquipmentFabricate fabricateModel = null;
                                if (equipment.Fabricate_Id != null && equipment.Fabricate_Id != 0)
                                {
                                    fabricateModel = await _equipmentFabricatesRepository.GetById((int)equipment.Fabricate_Id);
                                }
                                try
                                {
                                    await digiQuipServices.SyncEquipment(tenant.Domain, equipment, equipmentModel, fabricateModel);
                                }
                                catch (Exception ex)
                                {
                                    equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                                    await _equipmentsRepository.Update(equipment);
                                }
                            }
                        }
                        else
                        {
                            //if multiple, then run it under hangfire
                            Hangfire.BackgroundJob.Enqueue(() => Hangfire_SyncEquipmentsToDigiQuip(dbName, equipment_ids));
                        }
                    }
                }

                if (integrations.Contains(Integrations.POWEROFFICE))
                {
                    if (equipment_ids != null && equipment_ids.Count > 0)
                    {
                        if (equipment_ids.Count == 1)
                        {
                            PowerOfficeServices powerOfficeServices = new PowerOfficeServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);
                            IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                            IDBRepository<PowerOfficeConfiguration> _powerOfficeConfigRepository = new DBRepository<PowerOfficeConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                            int equipmentId = equipment_ids.FirstOrDefault();
                            var equipment = await _equipmentsRepository.GetById(equipmentId);
                            if (equipment != null)
                            {
                                if (equipment.SyncToPO != null && equipment.SyncToPO == true)
                                {
                                    try
                                    {
                                        var poId = await powerOfficeServices.CreateOrUpdateProjectFromEquipment(equipment);
                                        if (!string.IsNullOrEmpty(poId))
                                        {
                                            equipment.PowerOfficeProjectId = poId;
                                            await _equipmentsRepository.Update(equipment);
                                        }
                                    }
                                    catch (Exception ex)
                                    {
                                        equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                                        await _equipmentsRepository.Update(equipment);
                                    }
                                }

                                try
                                {
                                    //DO the DIM sync on Equipment creation/update
                                    var powerofficeconfig = await _powerOfficeConfigRepository.GetSingle(x => x.Id > 0);
                                    if (powerofficeconfig != null && powerofficeconfig.SyncEQDimOnCreation != null && powerofficeconfig.SyncEQDimOnCreation == true
                                            && (equipment.PowerOffice_Dimension_Id == null || equipment.PowerOffice_Dimension_Id == 0))
                                    {
                                        await powerOfficeServices.MakSureCustomDimensionExists(equipment, null);
                                    }
                                }
                                catch (Exception ex)
                                {
                                    equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                                    await _equipmentsRepository.Update(equipment);
                                }
                            }
                        }
                        else
                        {
                            //if multiple, then run it under hangfire
                            Hangfire.BackgroundJob.Enqueue(() => Hangfire_SyncEquipmentsToPowerOffice(dbName, equipment_ids));
                        }
                    }
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task Hangfire_SyncEquipmentsToPowerOffice(string dbName, List<int> equipment_ids)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            if (equipment_ids != null && equipment_ids.Count > 0)
            {
                IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<PowerOfficeConfiguration> _powerOfficeConfigRepository = new DBRepository<PowerOfficeConfiguration>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var powerofficeconfig = await _powerOfficeConfigRepository.GetSingle(x => x.Id > 0);

                var allEquipments = await _equipmentsRepository.GetMultiple(x => equipment_ids.Contains(x.Id));

                if (allEquipments.Any())
                {
                    PowerOfficeServices powerOfficeServices = new PowerOfficeServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);

                    int count = 0;
                    foreach (var equipment in allEquipments)
                    {
                        try
                        {
                            if (equipment.SyncToPO != null && equipment.SyncToPO == true)
                            {
                                var poId = await powerOfficeServices.CreateOrUpdateProjectFromEquipment(equipment);
                                if (!string.IsNullOrEmpty(poId))
                                {
                                    equipment.PowerOfficeProjectId = poId;
                                    await _equipmentsRepository.Update(equipment);
                                }
                                count++;
                            }

                        }
                        catch (Exception ex)
                        {
                            equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                            await _equipmentsRepository.Update(equipment);
                        }

                        try
                        {
                            //DO the DIM sync on Equipment creation/update
                            if (powerofficeconfig != null && powerofficeconfig.SyncEQDimOnCreation != null && powerofficeconfig.SyncEQDimOnCreation == true
                                    && (equipment.PowerOffice_Dimension_Id == null || equipment.PowerOffice_Dimension_Id == 0))
                            {
                                await powerOfficeServices.MakSureCustomDimensionExists(equipment, null);
                                count++;
                            }
                        }
                        catch (Exception ex)
                        {
                            equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                            await _equipmentsRepository.Update(equipment);
                        }

                        if (count % 3 == 0)
                        {
                            await Task.Delay(1000); // Sleep for 1000 ms = 1 second
                        }
                    }
                }
            }
        }

        [AutomaticRetry(Attempts = 0)]
        public async Task Hangfire_SyncEquipmentsToDigiQuip(string dbName, List<int> equipment_ids)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            if (equipment_ids != null && equipment_ids.Count > 0)
            {
                IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentModel> _equipmentModelsRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentFabricate> _equipmentFabricatesRepository = new DBRepository<EquipmentFabricate>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var allEquipments = await _equipmentsRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                var allModels = await _equipmentModelsRepository.GetAll();
                var allFabricates = await _equipmentFabricatesRepository.GetAll();

                if (allEquipments.Any())
                {
                    IAzureStorageServices azureStorageServices = new AzureStorageServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _mapper, _logger, _serviceScopeFactory, tenant);
                    DigiQuipServices digiQuipServices = new DigiQuipServices(_configuration, _digiQuipAppSettings, _connectionStringProvider, _backgroundActionsManager, _logger, _mapper, tenant, _secondarySharePointGraphServices, azureStorageServices);

                    int count = 0;
                    foreach (var equipment in allEquipments)
                    {
                        try
                        {
                            EquipmentModel equipmentModel = null;
                            if (equipment.Model_Id != null && equipment.Model_Id != 0)
                            {
                                equipmentModel = allModels.FirstOrDefault(x => x.Id == (int)equipment.Model_Id);
                            }
                            EquipmentFabricate fabricateModel = null;
                            if (equipment.Fabricate_Id != null && equipment.Fabricate_Id != 0)
                            {
                                fabricateModel = allFabricates.FirstOrDefault(x => x.Id == (int)equipment.Fabricate_Id);
                            }

                            await digiQuipServices.SyncEquipment(tenant.Domain, equipment, equipmentModel, fabricateModel);
                            count++;
                        }
                        catch (Exception ex)
                        {
                            equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                            await _equipmentsRepository.Update(equipment);
                        }
                        if (count % 3 == 0)
                        {
                            await Task.Delay(1000); // Sleep for 1000 ms = 1 second
                        }
                    }
                }
            }
        }


        [AutomaticRetry(Attempts = 0)]
        public async Task Hangfire_SyncEquipmentsToVismaBusiness(string dbName, List<int> equipment_ids)
        {
            var tenant = await getTenantByDbName(dbName);
            if (tenant == null)
            {
                return;
            }

            if (equipment_ids != null && equipment_ids.Count > 0)
            {
                IDBRepository<Equipment> _equipmentsRepository = new DBRepository<Equipment>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
                IDBRepository<EquipmentModel> _equipmentModelsRepository = new DBRepository<EquipmentModel>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);

                var allEquipments = await _equipmentsRepository.GetMultiple(x => equipment_ids.Contains(x.Id));
                var allModels = await _equipmentModelsRepository.GetAll();

                if (allEquipments.Any())
                {
                    VismaBusinessServices vismaBusinessServices = new VismaBusinessServices(_configuration, _connectionStringProvider, _backgroundActionsManager, _logger, tenant);
                    var existingVismaEqList = await vismaBusinessServices.GetAllOrgUnit7Values();

                    foreach (var equipment in allEquipments)
                    {
                        try
                        {
                            string equipmentNameFromModel = string.Empty;
                            if (equipment.Model_Id != null && equipment.Model_Id != 0)
                            {
                                var equipmentModel = allModels.FirstOrDefault(x => x.Id == equipment.Model_Id);
                                if (equipmentModel != null)
                                {
                                    equipmentNameFromModel = equipmentModel.Name;
                                }
                            }

                            if (string.IsNullOrEmpty(equipmentNameFromModel))
                            {
                                equipmentNameFromModel = equipment.Model_Details;
                            }

                            if (!string.IsNullOrEmpty(equipment.Serial_Number) && !string.IsNullOrEmpty(equipmentNameFromModel))
                            {
                                if (existingVismaEqList.Any(x => x.id == equipment.Serial_Number))
                                {
                                    continue;
                                }

                                await vismaBusinessServices.Sync_EquipmentSerialNumberOn_Orgnum7(equipment.Serial_Number, equipmentNameFromModel, false);
                            }
                        }
                        catch (Exception ex)
                        {
                            equipment.IntegrationErrorMessage = CommonHelper.LimitString(ex.Message, 2000);
                            await _equipmentsRepository.Update(equipment);
                        }
                    }
                }
            }
        }


        #endregion
    }
}
