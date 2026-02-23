using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Services;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData.Models;
using ProcessDrive.Libs.PDOData;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System;
using System.Linq;
using System.Net.Http.Headers;
using Avalia.Urdal.API.Services.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class CostAccountsController : ControllerBase
    {
        private readonly IDBRepository<CostAccount> _commonManipulations;
        private readonly ICostAccountServices _costAccountServices;
        private readonly IAuthServices _authServices;
        public CostAccountsController(IDBRepository<CostAccount> commonManipulations,
            ICostAccountServices costAccountServices,
            IAuthServices authServices)
        {
            _commonManipulations = commonManipulations;
            _costAccountServices = costAccountServices;
            _authServices = authServices;
        }

        [HttpGet]
        public async Task<IEnumerable<CostAccount>> Get()
        {
            return await _commonManipulations.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CostAccount>> Get(int id)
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
            [FromServices] IPDOData<CostAccount> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<CostAccount>> Post(CostAccount obj)
        {
            var allAccounts = await _commonManipulations.GetAll();
            if (allAccounts.Where(x => x.AccountNumber == obj.AccountNumber).Count() <= 0)
            {
                var newObj = await _commonManipulations.Add(obj);
                await _costAccountServices.UpdateDefaultListItem(newObj);
                return newObj;
            }
            else
            {
                throw new Exception("Account number already exists!");
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<CostAccount>> Put(int id, [FromBody] Dictionary<string, object> parameters)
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
                    await _costAccountServices.UpdateDefaultListItem(newObj);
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
        public async Task<ActionResult<string>> Export([FromServices] ICostAccountServices costAccountServices, MultipleIntIds ids)
        {
            string filePath = await costAccountServices.Export(ids.ids);
            return Path.GetFileName(filePath);
        }

        [HttpPost, DisableRequestSizeLimit]
        [Route("import_from_excel")]
        public async Task<ActionResult<bool>> ImportExcel([FromServices] ICostAccountServices costAccountServices)
        {
            var files = Request.Form.Files;
            if (files != null && files.Any())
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

                        await costAccountServices.Import(fullPath);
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
    }
}
