using Avalia.Urdal.API.Filters;
using Avalia.Urdal.BLL.Models;
using Avalia.Urdal.API.Services.Interfaces;
using Avalia.Urdal.DAL.Interfaces;
using Avalia.Urdal.DAL.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProcessDrive.Libs.PDOData;
using ProcessDrive.Libs.PDOData.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using Avalia.Urdal.DTO;
using System.Linq;

namespace Avalia.Urdal.API.Controllers
{
    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [ServiceFilter(typeof(WebVersionCheckingFilter))]
    [Route("api/[controller]")]
    [ApiController]
    public class DefaultSmsContentsController : ControllerBase
    {
        private readonly IDBRepository<DefaultSmsContent> _commonManipulations;
        private readonly IDefaultMailContentServices _defaultMailContentServices;
        public DefaultSmsContentsController(IDBRepository<DefaultSmsContent> commonManipulations,
            IDefaultMailContentServices defaultMailContentServices
            )
        {
            _commonManipulations = commonManipulations;
            _defaultMailContentServices = defaultMailContentServices;

        }

        [HttpGet]
        public async Task<IEnumerable<DefaultSmsContent>> Get()
        {
            var result = await _commonManipulations.GetAll();
            return result;
        }

        [HttpGet("{action}")]
        public async Task<ActionResult<DefaultSmsContent>> Get(string action)
        {
            var obj = await _commonManipulations.GetSingle(x => x.Action.Equals(action));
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
            [FromServices] IPDOData<DefaultSmsContent> pDOData, PDOQuery query)//, Query query
        {
            var result = await Task.Run(() => pDOData.Run(tenantProvider.GetDBName(), tenantProvider.GetConnectionStringId(), query));
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<DefaultSmsContent>> Post(DefaultSmsContent obj)
        {
            var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
            if (existingObj != null)
            {
                obj.Id = existingObj.Id;
                return await _commonManipulations.Update(obj);
            }
            else
            {
                var newObj = await _commonManipulations.Add(obj);
                return newObj;
            }
        }

        [HttpPost]
        [Route("bulk_update")]
        public async Task<ActionResult<bool>> BulkUpdate(List<DefaultSmsContent> defaultMailContents)
        {
            var updated = false;
            if (defaultMailContents != null && defaultMailContents.Any())
            {
                foreach (var obj in defaultMailContents)
                {
                    var existingObj = await _commonManipulations.GetSingle(x => x.Action.Equals(obj.Action));
                    if (existingObj != null)
                    {
                        obj.Id = existingObj.Id;
                        await _commonManipulations.Update(obj);
                    }
                    else
                    {
                        var newObj = await _commonManipulations.Add(obj);
                    }
                }
                updated = true;
            }
            return updated;
        }

        [HttpPost]
        [Route("get_body_content")]
        public async Task<ActionResult<string>> GetBodyContent(MailContentGetModel obj)
        {
            if (obj != null) return await _defaultMailContentServices.GetSmsBodyContent(obj);
            else return NotFound();
        }

    }
}
