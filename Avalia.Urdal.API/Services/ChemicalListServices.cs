using AutoMapper;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.DAL;
using Avalia.Urdal.DAL.AdminModels;
using Avalia.Urdal.DAL.DBBackgroundActions.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Avalia.Urdal.DTO.Projections;
using Dapper;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Services
{
    public class ChemicalListServices : IChemicalListServices
    {
        private readonly IDBRepository<ChemicalListRisk> _chemicalListRisksRepository;
        private readonly IDBRepository<ChemicalListCategory> _chemicalListCategoryRepository;
        private readonly IDBRepository<ChemicalListDanger> _chemicalListDangerRepository;
        private readonly IDBRepository<DAL.Models.Translation> _translationRepository;
        //
        private readonly IDBProcedureRepository _dBProcedureRepository;
        //
        private readonly IConfiguration _configuration;
        private readonly IConnectionStringProvider _connectionStringProvider;
        private readonly IDBBackgroundActionsManager _backgroundActionsManager;

        private readonly string _lang = "no";
        private readonly string _domain;
        public ChemicalListServices(
                                    IDBRepository<ChemicalListRisk> chemicalListRisksRepository,
                                    IDBRepository<ChemicalListCategory> chemicalListCategoryRepository,
                                    IDBRepository<ChemicalListDanger> chemicalListDangerRepository,
                                    IDBRepository<DAL.Models.Translation> translationRepository,

                                    IDBProcedureRepository dBProcedureRepository,
                                    IAuthServices authServices,
                                    
                                    IDBBackgroundActionsManager backgroundActionsManager,
                                    IConnectionStringProvider connectionStringProvider,
                                    IConfiguration configuration)
        {
            _chemicalListRisksRepository = chemicalListRisksRepository;
            _chemicalListCategoryRepository = chemicalListCategoryRepository;
            _chemicalListDangerRepository = chemicalListDangerRepository;
            _translationRepository = translationRepository;
            //
            _dBProcedureRepository = dBProcedureRepository;
            //
            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;

            _lang = authServices.GetSystemLang();
            _domain = authServices.GetDomain();
        }

        public ChemicalListServices(IDBBackgroundActionsManager backgroundActionsManager,
                                    IConnectionStringProvider connectionStringProvider,
                                    IConfiguration configuration,
                                    Tenant tenant)
        {

            _backgroundActionsManager = backgroundActionsManager;
            _connectionStringProvider = connectionStringProvider;
            _configuration = configuration;

            //
            _chemicalListRisksRepository = new DBRepository<ChemicalListRisk>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _chemicalListCategoryRepository = new DBRepository<ChemicalListCategory>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _chemicalListDangerRepository = new DBRepository<ChemicalListDanger>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            _translationRepository = new DBRepository<DAL.Models.Translation>(_configuration, _backgroundActionsManager, _connectionStringProvider, tenant);
            //
            _dBProcedureRepository = new DBProcedureRepository(_configuration, _connectionStringProvider, tenant);

            _domain = tenant.Domain;
        }


        public async Task<string> ConstructXlsx(IEnumerable<ChemicalListPaginationModel> chemicalLists)
        {

            var lang = _lang;
            var translations = await _translationRepository.GetAll();

            string tempDir = CommonHelper.GetTempFolderPath(_domain);
            string filePath = tempDir + "Chemical_Lists_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("ProductSuppliersPrices");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.layout.supplier", lang, translations);
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"B{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.customer.name", lang, translations);
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"C{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.actFra", lang, translations);
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"D{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.actTil", lang, translations);
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"E{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.risks", lang, translations);
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"F{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.event.category", lang, translations);
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"G{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.settings.danger", lang, translations);
                worksheet.Cells[$"G{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"H{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.substitutionAssessment", lang, translations);
                worksheet.Cells[$"H{row}"].Style.Font.Bold = true;
                //
                worksheet.Cells[$"I{row}"].Value = TranslationHelper.GetTextByTranslationKey("message.hse.substitutionAssessmentComment", lang, translations);
                worksheet.Cells[$"I{row}"].Style.Font.Bold = true;


                if (chemicalLists.Any())
                {
                    var allRisks = await _chemicalListRisksRepository.GetAll();
                    var allCategories = await _chemicalListCategoryRepository.GetAll();
                    var allDangers = await _chemicalListDangerRepository.GetAll();

                    foreach (var chemicalList in chemicalLists)
                    {
                        row++;

                        worksheet.Cells[$"A{row}"].Value = chemicalList.Supplier_Name ?? string.Empty;

                        worksheet.Cells[$"B{row}"].Value = chemicalList.Name ?? string.Empty;

                        worksheet.Cells[$"C{row}"].Value = chemicalList.ActFra != null ? chemicalList.ActFra.Value.ToString("dd.MM.yyyy") : string.Empty;

                        worksheet.Cells[$"D{row}"].Value = chemicalList.ActTil != null ? chemicalList.ActTil.Value.ToString("dd.MM.yyyy") : string.Empty;

                        string risk = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Risk_Ids))
                        {
                            var riskIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Risk_Ids);
                            if (riskIds != null && riskIds.Any())
                            {
                                var riskObjs = allRisks.Where(x => riskIds.Contains(x.Id));
                                if (riskObjs != null & riskObjs.Count() > 0)
                                {
                                    risk = String.Join(", ", riskObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"E{row}"].Value = risk;

                        string category = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Category_Ids))
                        {
                            var categoryIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Category_Ids);
                            if (categoryIds != null && categoryIds.Any())
                            {
                                var categoryObjs = allCategories.Where(x => categoryIds.Contains(x.Id));
                                if (categoryObjs != null & categoryObjs.Any())
                                {
                                    category = String.Join(", ", categoryObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"F{row}"].Value = category;

                        string danger = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Danger_Ids))
                        {
                            var dangerIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Danger_Ids);
                            if (dangerIds != null && dangerIds.Any())
                            {
                                var dangerObjs = allDangers.Where(x => dangerIds.Contains(x.Id));
                                if (dangerObjs != null & dangerObjs.Any())
                                {
                                    danger = String.Join(", ", dangerObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"G{row}"].Value = danger;

                        var substitutionState = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.SubstitutionState))
                        {
                            switch (chemicalList.SubstitutionState)
                            {
                                case "assessed":
                                    substitutionState = TranslationHelper.GetTextByTranslationKey("message.hse.assessed", lang, translations);
                                    break;
                                case "not_assessed":
                                    substitutionState = TranslationHelper.GetTextByTranslationKey("message.hse.notAssessed", lang, translations);
                                    break;
                            }
                        }

                        worksheet.Cells[$"H{row}"].Value = substitutionState;
                        worksheet.Cells[$"I{row}"].Value = chemicalList.SubstitutionComment ?? string.Empty;
                    }
                }

                for (int i = 1; i <= 8; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private DynamicParameters GetChemicallistPaginationParams(ChemicalListPaginationRequest paginationRequest)
        {
            string searchTerm = string.Empty;
            int sortOrder = 0;//0 - ASC , 1 - DESC
            if (paginationRequest.descending)
            {
                sortOrder = 1;
            }

            int start = paginationRequest.page;
            int length = paginationRequest.rowsPerPage;

            if (!string.IsNullOrEmpty(paginationRequest.search))
            {
                searchTerm = paginationRequest.search;
            }


            if (length <= 0) length = Int32.MaxValue;
            if (length == 0) length = 1;//for safety

            int offset = (start * length) - length;
            if (offset < 0) offset = 0;
            DynamicParameters parameters = new DynamicParameters();

            parameters.Add("@offset", offset);
            parameters.Add("@limit", length);
            parameters.Add("@search", searchTerm);

            parameters.Add("@sortcolumn", paginationRequest.sortBy);
            parameters.Add("@order", sortOrder);
            parameters.Add("@supplierid", paginationRequest.supplierid);

            parameters.Add("@revision_from", paginationRequest.Revision_From != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Revision_From) : "1950-01-01 00:00:00");//take last 20 years if date is null
            parameters.Add("@revision_to", paginationRequest.Revision_To != null ? CommonHelper.GetSQLDateTime((DateTime)paginationRequest.Revision_To) : "9999-01-01 00:00:00");//"9999-01-01 00:00:00"

            var riskIds = string.Empty;
            if (paginationRequest.Risk_Ids != null && paginationRequest.Risk_Ids.Any())
            {
                riskIds = JsonConvert.SerializeObject(paginationRequest.Risk_Ids);
            }
            parameters.Add("@riskIds", riskIds);

            var dangerIds = string.Empty;
            if (paginationRequest.Danger_Ids != null && paginationRequest.Danger_Ids.Any())
            {
                dangerIds = JsonConvert.SerializeObject(paginationRequest.Danger_Ids);
            }
            parameters.Add("@dangerIds", dangerIds);

            var categoryIds = string.Empty;
            if (paginationRequest.Category_Ids != null && paginationRequest.Category_Ids.Any())
            {
                categoryIds = JsonConvert.SerializeObject(paginationRequest.Category_Ids);
            }
            parameters.Add("@categoryIds", categoryIds);

            parameters.Add("@substitutionStateFilter", paginationRequest.SubstitutionStateFilter ?? string.Empty);

            return parameters;
        }

        public async Task<PaginationResponse<ChemicalListPaginationModel>> PaginateChemicalLists(ChemicalListPaginationRequest paginationRequest)
        {
            var parameters = GetChemicallistPaginationParams(paginationRequest);

            var allResults = await _dBProcedureRepository.PaginateChemicalList(parameters);

            PaginationResponse<ChemicalListPaginationModel> expertisePaginationResult = new PaginationResponse<ChemicalListPaginationModel>();
            expertisePaginationResult.items = allResults;
            expertisePaginationResult.total = allResults != null && allResults.Any() ? allResults.FirstOrDefault().Total : 0;

            return expertisePaginationResult;
        }

        public async Task<bool> CopyChecklistsToAnotherTenant(CopyModelFromTenantToTenant model)
        {
            IAdminDBRepository<Tenant> adminDBRepository = new AdminDBRepository<Tenant>(_configuration);

            var fromTenant = await adminDBRepository.GetSingle(x => x.Domain == model.FromTenantDomain);
            if (fromTenant == null)
            {
                throw new Exception("FROM Tenant is not found");
            }

            var toTenant = await adminDBRepository.GetSingle(x => x.Domain == model.ToTenantDomain);
            if (toTenant == null)
            {
                throw new Exception("TO Tenant is not found");
            }

            IDBRepository<ChemicalList> chemicalListTemplateRepo = new DBRepository<ChemicalList>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);
            IDBRepository<Customer> suppliersTemplateRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, fromTenant);

            IDBRepository<ChemicalList> chemicalListTargetRepo = new DBRepository<ChemicalList>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<Customer> suppliersTargetRepo = new DBRepository<Customer>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<EnabledIntegration> _enabledIntegrationsRepository = new DBRepository<EnabledIntegration>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);
            IDBRepository<AutoGenerateNumber> _autoGenerateNumberRepository = new DBRepository<AutoGenerateNumber>(_configuration, _backgroundActionsManager, _connectionStringProvider, toTenant);

            var allChemicalList = await chemicalListTemplateRepo.GetAll();

            if (model.SpecificIds != null && model.SpecificIds.Any())
            {
                allChemicalList = allChemicalList.Where(x => model.SpecificIds.Contains(x.Id));
            }

            var allSuppliers = await suppliersTemplateRepo.GetAll();

            var allSuppliersFromTargetDBEnum = await suppliersTargetRepo.GetAll();
            var allSuppliersFromTargetDB = allSuppliersFromTargetDBEnum.ToList();
            
            var allSupplierNumbersFromTargetDB = suppliersTargetRepo.GetAllWithProjection<DTO_CustomerSimplifiedModelWithCustomNumber>().Result.ToList();
            var integrationsObj = await _enabledIntegrationsRepository.GetSingle(x => x.Id != 0);
            var _enabledIntegrations = CustomerHelper.GetParsedEnabledIntegrations(integrationsObj);
            var autoGenerateNumberObj = await _autoGenerateNumberRepository.GetSingle(x => x.Id != 0);
            if (autoGenerateNumberObj == null) autoGenerateNumberObj = new AutoGenerateNumber() { LastUsedCustomerNumber = 0 };

            foreach (var chemical in allChemicalList)
            {
                Customer targetSupplier = null;
                var supplierObj = allSuppliers.FirstOrDefault(x => x.Id == chemical.SupplierId);
                if (supplierObj != null)
                {
                    if (!string.IsNullOrEmpty(supplierObj.Name))
                    {
                        targetSupplier = allSuppliersFromTargetDB.FirstOrDefault(x => !string.IsNullOrEmpty(x.Name) && x.Name.ToLower() == supplierObj.Name.ToLower());
                    }

                    if (targetSupplier == null)
                    {
                        var clonedSupplierObj = CommonHelper.Clone(supplierObj);
                        clonedSupplierObj.Id = 0;
                        clonedSupplierObj.SharePoint_Id = null;
                        clonedSupplierObj.SharePoint_Link = null;
                        clonedSupplierObj.AzureSharePath = null;

                        clonedSupplierObj = CustomerHelper.AssignCustomerAndSupplierNumbers(clonedSupplierObj, toTenant.Domain, _enabledIntegrations, allSupplierNumbersFromTargetDB, autoGenerateNumberObj);
                        targetSupplier = await suppliersTargetRepo.Add(clonedSupplierObj);
                        
                        //
                        autoGenerateNumberObj.LastUsedCustomerNumber = targetSupplier.Custom_Number;
                        if (autoGenerateNumberObj.Id == 0) autoGenerateNumberObj = await _autoGenerateNumberRepository.Add(autoGenerateNumberObj);
                        else autoGenerateNumberObj = await _autoGenerateNumberRepository.Update(autoGenerateNumberObj);

                        allSuppliersFromTargetDB.Add(targetSupplier);

                        allSupplierNumbersFromTargetDB.Add(new DTO_CustomerSimplifiedModelWithCustomNumber() { Id = targetSupplier.Id, Custom_Number = targetSupplier.Custom_Number, Supplier_Number = targetSupplier.Supplier_Number });
                    }
                }
                var clonedChemicalList = CommonHelper.Clone(chemical);
                clonedChemicalList.Id = 0;
                if (targetSupplier != null)
                {
                    clonedChemicalList.SupplierId = targetSupplier.Id;
                }
                else
                {
                    clonedChemicalList.SupplierId = 0;
                }
                clonedChemicalList.AzureSharePath = null;
                clonedChemicalList.SharePoint_Id = null;
                clonedChemicalList.SharePoint_Link = null;
                await chemicalListTargetRepo.Add(clonedChemicalList);
            }

            return true;
        }

    }
}
