using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class SalesAccountsController : ControllerBase
    {
        private readonly IDBRepository<SalesAccount> _commonManipulations;
        private readonly IAuthServices _authServices;
        public SalesAccountsController(IDBRepository<SalesAccount> commonManipulations,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<SalesAccount>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SalesAccount>> Get(int id)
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
            [FromServices] IPDOData<SalesAccount> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<SalesAccount>> Post(SalesAccount obj)
        {
            var allAccounts = await _commonManipulations.GetAll();
            if (allAccounts.Where(x => x.AccountNumber == obj.AccountNumber).Count() <= 0)
            {
                var newObj = await _commonManipulations.Add(obj);
                await UpdateDefaultListItem(newObj);
                return newObj;
            }
            else
            {
                throw new Exception("Account number already exists!");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<SalesAccount>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _commonManipulations.GetById(id);
            if (obj != null)
            {
                var accountNumber = parameters.ContainsKey("accountnumber") ? Convert.ToInt32(parameters["accountnumber"].ToString()) : 0;
                var allAccounts = await _commonManipulations.GetMultiple(x => x.Id != obj.Id);
                var getAccounts = allAccounts.Where(x => x.AccountNumber == accountNumber);
                if (getAccounts.Count() > 0)
                {
                    throw new Exception("Account number already exists!");
                }
                else
                {
                    var newObj = await _commonManipulations.Update(obj, parameters);
                    await UpdateDefaultListItem(newObj);
                    return newObj;
                }
            }
            else
            {
                return NotFound();
            }
        }


        [HttpPost]
        [Route("export")]
        public async Task<ActionResult<string>> Export([FromServices] ISalesAccountServices salesAccountServices, MultipleIntIds ids)
        {
            string filePath = await salesAccountServices.Export(ids.ids);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] ISalesAccountServices salesAccountServices)
        {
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

                        await salesAccountServices.Import(fullPath);
                    }
                }
            }
            else
            {
                throw new Exception("Import file is missing!");
            }
            return true;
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
        private async Task UpdateDefaultListItem(SalesAccount obj)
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
    }
}