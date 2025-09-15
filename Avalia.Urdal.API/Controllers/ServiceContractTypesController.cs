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
using Avalia.Urdal.BLL;
using Avalia.Urdal.BLL.Interfaces;

namespace Avalia.Urdal.API.Controllers
{
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [Route("api/[controller]")]
    [ApiController]
    public class ServiceContractTypesController : ControllerBase
    {
        private readonly IServiceContractTypeServices _serviceContractTypeServices;
        public ServiceContractTypesController(IServiceContractTypeServices serviceContractTypeServices)
        {
            _serviceContractTypeServices = serviceContractTypeServices;
        }

        [HttpGet]
        public async Task<IEnumerable<ServiceContractType>> Get()
        {
            return await _serviceContractTypeServices.GetAll();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ServiceContractType>> Get(int id)
        {
            var obj = await _serviceContractTypeServices.GetById(id);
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
            [FromServices] IPDOData<ServiceContractType> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<ServiceContractType>> Post(ServiceContractType obj)
        {
            var newObj = await _serviceContractTypeServices.Add(obj);
            return newObj;
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ServiceContractType>> Put(int id, [FromBody] Dictionary<string, object> parameters)
        {
            var obj = await _serviceContractTypeServices.GetById(id);
            if (obj != null)
            {
                var newObj = await _serviceContractTypeServices.Update(obj, parameters);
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
            var obj = await _serviceContractTypeServices.GetById(id);
            if (obj != null)
            {
                return await _serviceContractTypeServices.Delete(obj);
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
                return await _serviceContractTypeServices.DeleteMultiple(ids);
            }
            else
            {
                return NotFound();
            }
        }
    }
}
