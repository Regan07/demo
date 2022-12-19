using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Headers;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Avalia.Urdal.DAL.ViewModels;
using Dapper;
using Newtonsoft.Json;
using OfficeOpenXml;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChemicalListController : ControllerBase
    {
        private readonly IDBRepository<ChemicalList> _dBRepository;
        private readonly IDBRepository<ChemicalListRisk> _chemicalListRisksRepository;
        private readonly IDBRepository<ChemicalListCategory> _chemicalListCategoryRepository;
        private readonly IDBRepository<ChemicalListDanger> _chemicalListDangerRepository;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IDBProcedureRepository _dBProcedureRepository;
        private readonly IModuleFolderServices _sharePointFolderServices;
        public ChemicalListController(IDBRepository<ChemicalList> dBRepository,
            IDBRepository<ChemicalListRisk> chemicalListRisksRepository,
            IDBRepository<ChemicalListCategory> chemicalListCategoryRepository,
            IDBRepository<ChemicalListDanger> chemicalListDangerRepository,
            IDocumentManagementServices documentManagementServices,
            IDBProcedureRepository dBProcedureRepository,
            IModuleFolderServices sharePointFolderServices)
        {
            _dBRepository = dBRepository;
            _chemicalListRisksRepository = chemicalListRisksRepository;
            _chemicalListCategoryRepository = chemicalListCategoryRepository;
            _chemicalListDangerRepository = chemicalListDangerRepository;
            _dBProcedureRepository = dBProcedureRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ChemicalList>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.ToList();
            ;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChemicalList>> Get([FromServices] IModuleFolderServices sharePointFolderServices, int id)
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
        [Route("query")]
        public async Task<ActionResult<dynamic>> Query(
            [FromServices] ITenantProvider tenantProvider,
            [FromServices] IPDOData<ChemicalList> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ChemicalListPaginationModel>>> PaginateAndFilter(ChemicalListPaginationRequest paginationRequest)
        {
            return await PaginateChemicalLists(paginationRequest);
        }


        [HttpPost]
        public async Task<ActionResult<ChemicalList>> Post([FromServices] IModuleFolderServices sharePointFolderServices, ChemicalList obj)
        {
            //sync to sharepoint
            obj = await sharePointFolderServices.SyncChemicalListFolder(obj);

            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ChemicalList>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                string oldTitle = obj.Name;
                var newObj = await _dBRepository.Update(obj, parameters);

                newObj = await _sharePointFolderServices.SyncChemicalListFolder(newObj);

                if (oldTitle != newObj.Name)
                {
                    await _documentManagementServices.RenameFolder(newObj.SharePoint_Id, newObj.AzureSharePath, oldTitle, newObj.Name);
                }

                return newObj;
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> Delete(int id)
        {
            var obj = await _dBRepository.GetById(id);
            if (obj != null)
            {
                return await _dBRepository.Delete(obj);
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
                return await _dBRepository.DeleteMultiple(x => ids.ids.Contains(x.Id));
            }
            else
            {
                return NotFound();
            }
        }

        [HttpPost]
        [Route("export")]
        public async Task<string> ExportXlsx(ChemicalListPaginationRequest paginationRequest)
        {
            var chemicalLists = await PaginateChemicalLists(paginationRequest);
            var filePath = await ConstructXlsx(chemicalLists.items);
            return Path.GetFileName(filePath);
        }


        private async Task<string> ConstructXlsx(IEnumerable<ChemicalListPaginationModel> chemicalLists)
        {
            string tempDir = CommonHelper.GetTempFolderPath();
            string filePath = tempDir + "Chemical_Lists_Report_" + DateTime.Now.ToString("dd.MM.yyyy.h.mm.ss") + ".xlsx";
            FileInfo file = new FileInfo(filePath);

            using (ExcelPackage package = new ExcelPackage(file))
            {
                // add a new worksheet to the empty workbook
                ExcelWorksheet worksheet = package.Workbook.Worksheets.Add("ProductSuppliersPrices");
                int row = 0;
                //Headers
                row++;
                worksheet.Cells[$"A{row}"].Value = "Supplier";
                worksheet.Cells[$"A{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"B{row}"].Value = "Name";
                worksheet.Cells[$"B{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"C{row}"].Value = "Revised Date";
                worksheet.Cells[$"C{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"D{row}"].Value = "Risks";
                worksheet.Cells[$"D{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"E{row}"].Value = "Category";
                worksheet.Cells[$"E{row}"].Style.Font.Bold = true;
                worksheet.Cells[$"F{row}"].Value = "Danger";
                worksheet.Cells[$"F{row}"].Style.Font.Bold = true;


                if (chemicalLists.Count() > 0)
                {
                    var allRisks = await _chemicalListRisksRepository.GetAll();
                    var allCategories = await _chemicalListCategoryRepository.GetAll();
                    var allDangers = await _chemicalListDangerRepository.GetAll();

                    foreach (var chemicalList in chemicalLists)
                    {
                        row++;

                        if (!string.IsNullOrEmpty(chemicalList.Supplier_Name))
                        {
                            worksheet.Cells[$"A{row}"].Value = chemicalList.Supplier_Name;
                        }

                        worksheet.Cells[$"B{row}"].Value = chemicalList.Name;

                        if (chemicalList.ActFra != null)
                        {
                            worksheet.Cells[$"C{row}"].Value = chemicalList.ActFra.Value.ToString("dd.MM.yyyy");
                        }

                        string risk = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Category_Ids))
                        {
                            var riskIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Risk_Ids);
                            if (riskIds != null && riskIds.Count > 0)
                            {
                                var riskObjs = allRisks.Where(x => riskIds.Contains(x.Id));
                                if (riskObjs != null & riskObjs.Count() > 0)
                                {
                                    risk = String.Join(", ", riskObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"D{row}"].Value = risk;

                        string category = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Category_Ids))
                        {
                            var categoryIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Category_Ids);
                            if (categoryIds != null && categoryIds.Count > 0)
                            {
                                var categoryObjs = allCategories.Where(x => categoryIds.Contains(x.Id));
                                if (categoryObjs != null & categoryObjs.Count() > 0)
                                {
                                    category = String.Join(", ", categoryObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"E{row}"].Value = category;

                        string danger = string.Empty;
                        if (!string.IsNullOrEmpty(chemicalList.Category_Ids))
                        {
                            var dangerIds = JsonConvert.DeserializeObject<List<int>>(chemicalList.Risk_Ids);
                            if (dangerIds != null && dangerIds.Count > 0)
                            {
                                var dangerObjs = allRisks.Where(x => dangerIds.Contains(x.Id));
                                if (dangerObjs != null & dangerObjs.Count() > 0)
                                {
                                    danger = String.Join(", ", dangerObjs.Select(x => x.Name).ToArray());
                                }
                            }
                        }

                        worksheet.Cells[$"E{row}"].Value = danger;
                    }
                }

                for (int i = 1; i <= 5; i++)
                {
                    worksheet.Column(i).AutoFit();
                }
                package.Save(); //Save the workbook.
            }
            return filePath;
        }

        private async Task<PaginationResponse<ChemicalListPaginationModel>> PaginateChemicalLists(ChemicalListPaginationRequest paginationRequest)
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

            PaginationResponse<ChemicalListPaginationModel> expertisePaginationResult = new PaginationResponse<ChemicalListPaginationModel>();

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

            // parameters.Add("@contacttype", paginationRequest.ContactType);
            // parameters.Add("@status", paginationRequest.Status);
            var allResults = await _dBProcedureRepository.PaginateChemicalList(parameters);

            if (paginationRequest.Danger_Ids != null && paginationRequest.Danger_Ids.Count > 0)
            {
                allResults = allResults.Where(x => !string.IsNullOrEmpty(x.Danger_Ids) && JsonConvert.DeserializeObject<List<int>>(x.Danger_Ids).Any(x => paginationRequest.Danger_Ids.Contains(x)));
            }

            if (paginationRequest.Category_Ids != null && paginationRequest.Category_Ids.Count > 0)
            {
                allResults = allResults.Where(x => !string.IsNullOrEmpty(x.Category_Ids) && JsonConvert.DeserializeObject<List<int>>(x.Category_Ids).Any(x => paginationRequest.Category_Ids.Contains(x)));
            }

            if (paginationRequest.Risk_Ids != null && paginationRequest.Risk_Ids.Count > 0)
            {
                allResults = allResults.Where(x => !string.IsNullOrEmpty(x.Risk_Ids) && JsonConvert.DeserializeObject<List<int>>(x.Risk_Ids).Any(x => paginationRequest.Risk_Ids.Contains(x)));
            }

            expertisePaginationResult.items = allResults.Skip(offset).Take(length);
            expertisePaginationResult.total = allResults.Count();
            return expertisePaginationResult;
        }
    }
}
