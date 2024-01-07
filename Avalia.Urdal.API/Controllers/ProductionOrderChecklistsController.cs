using AutoMapper;
using Avalia.Urdal.API.Filters;
using Avalia.Urdal.API.Helpers;
using Avalia.Urdal.API.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Avalia.Urdal.DTO;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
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
    public class ProductionOrderChecklistsController : ControllerBase
    {
        private readonly IDBRepository<ProductionOrderChecklist> _dBRepository;
        private readonly ILoggerManager _logger;
        public ProductionOrderChecklistsController(IDBRepository<ProductionOrderChecklist> dBRepository,
            ILoggerManager logger)
        {
            _dBRepository = dBRepository;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IEnumerable<ProductionOrderChecklist>> Get()
        {
            return await _dBRepository.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProductionOrderChecklist>> Get(int id)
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
            [FromServices] IPDOData<ProductionOrderChecklist> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ProductionOrderChecklist>> PostAsync(ProductionOrderChecklist obj,
             [FromServices] IAuthServices authServices)
        {
            obj.Created_On = DateTime.UtcNow;
            obj.Created_By = authServices.GetUserId();
            obj.Updated_On = DateTime.UtcNow;
            obj.Updated_By = authServices.GetUserId();
            var newObj = await _dBRepository.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ProductionOrderChecklist>> PutAsync(int id, [FromBody] Dictionary<string, object> parameters,
            [FromServices] IAuthServices authServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                if (parameters.ContainsKey("updated_on"))
                {
                    parameters["updated_on"] = DateTime.Now;
                }
                else
                {
                    parameters.Add("updated_on", DateTime.Now);
                }

                if (parameters.ContainsKey("updated_by"))
                {
                    parameters["updated_by"] = authServices.GetUserId();
                }
                else
                {
                    parameters.Add("updated_by", authServices.GetUserId());
                }
                var newObj = await _dBRepository.Update(obj, parameters);
                return newObj;
            }
            else
            {
                return NotFound();
            }
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteAsync(int id,
             [FromServices] IAuthServices authServices)
        {
            var obj = await _dBRepository.GetSingle(x => x.Id == id);
            if (obj != null)
            {
                _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {obj.Id}, name: {obj.Name}");
                return await _dBRepository.Delete(obj);
            }
            else
            {
                return NotFound();
            }
        }

        [HttpDelete]
        [Route("delete_multiple")]
        public async Task<ActionResult<bool>> DeleteMultiple(MultipleIntIds ids,
             [FromServices] IAuthServices authServices)
        {
            if (ids != null && ids.ids != null)
            {
                var checklists = await _dBRepository.GetMultiple(x => ids.ids.Contains(x.Id));
                foreach (var checklist in checklists)
                {
                    _logger.LogInfo($"{authServices.GetUserId()} is deletes checklist id: {checklist.Id}, name: {checklist.Name}");
                    await _dBRepository.Delete(checklist);
                }
                return true;
            }
            else
            {
                return NotFound();
            }
        }

    }
}