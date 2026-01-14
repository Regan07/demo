using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DAL.ViewModels;
using Avalia.Urdal.DTO;
using Dapper;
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
using System.Threading.Tasks;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class ChemicalListController : ControllerBase
    {
        private readonly IDBRepository<ChemicalList> _dBRepository;
        private readonly IDocumentManagementServices _documentManagementServices;
        private readonly IModuleFolderServices _sharePointFolderServices;
        private readonly IChemicalListServices _chemicalListServices;
        public ChemicalListController(
            IDBRepository<ChemicalList> dBRepository,
            IDocumentManagementServices documentManagementServices,
            IModuleFolderServices sharePointFolderServices,
            IChemicalListServices chemicalListServices)
        {
            _dBRepository = dBRepository;
            _documentManagementServices = documentManagementServices;
            _sharePointFolderServices = sharePointFolderServices;
            _chemicalListServices = chemicalListServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ChemicalList>> Get()
        {
            var result = await _dBRepository.GetAll();
            return result.ToList();
            ;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ChemicalList>> Get(int id)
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
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        [Route("paginate_filter")]
        public async Task<ActionResult<PaginationResponse<ChemicalListPaginationModel>>> PaginateAndFilter(ChemicalListPaginationRequest paginationRequest)
        {
            return await _chemicalListServices.PaginateChemicalLists(paginationRequest);
        }


        [HttpPost]
        public async Task<ActionResult<ChemicalList>> Post(ChemicalList obj)
        {
            //sync to sharepoint
            obj = await _sharePointFolderServices.SyncChemicalListFolder(obj);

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
            if (ids != null && ids.ids != null  && ids.ids.Any())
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
            var chemicalLists = await _chemicalListServices.PaginateChemicalLists(paginationRequest);
            var filePath = await _chemicalListServices.ConstructXlsx(chemicalLists.items);
            return Path.GetFileName(filePath);
        }
    }
}
